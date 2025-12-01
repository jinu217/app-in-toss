using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ChainSaw_Move : MonoBehaviour
{
    public static ChainSaw_Move Instance;

    void Awake()
    {
        Instance = this;
    }

    [Header("이동 목표 위치")]
    public Vector3 left = new Vector3(-5f, -1f, 0f);
    public Vector3 right = new Vector3(4f, -1f, 0f);

    [Header("이동 속도")]
    public float moveSpeed = 7f;

    [Header("공격 설정")]
    public float damage = 100f;
    public float attackspeed = 0.5f;
    private float damageTimer = 0f;

    private Vector3 originPos;
    private readonly List<Tree_> contacts = new List<Tree_>();
    private Tree_ currentTarget = null;

    [Header("오버히트 설정")]
    public float overhit = 0f;
    public float overhitRate = 5f;
    public float maxOverhit = 20f;
    public float coolRate = 6f;
    public float coolTime = 5f;
    private float coolTimer = 0f;
    private bool isOverhited = false;

    private float lastHoldDuration = 0f;


    [Header("퀵탭 보정(연타 지원)")]
    [SerializeField] private float quickTapWindow = 0.5f;     
    [SerializeField] private float quickTapMultiplier = 2f;    
    [SerializeField] private float quickTapFlatBonus = 1.0f;   
    [SerializeField] private float quickTapcoolDelay = 0.2f;      
    [SerializeField] private float quickTapcoolRate = 6f;   

    private float holdElapsed = 0f;        
    private bool  wasHolding = false;      
    private float timeSinceRelease = 0f;   

    [Header("킥백 설정")]
    public float kickback = 100f;
    public float kickbackForce = 3f;
    public float gameOverDelay = 1.5f;
    private bool isGameOver = false;

    [Header("게임 매니저")]
    public GameManager gameManager;

    private SpriteRenderer spriteRenderer;
    private BoxCollider2D col;

    [Header("애니메이터")]
    [SerializeField] private Animator bgAnimator;
    [SerializeField] private Animator chainsawAnimator;

    [Header("등급별 애니메이션 (0~14)")]
    [SerializeField] private AnimationClip[] idleByGrade = new AnimationClip[15];
    [SerializeField] private AnimationClip[] runByGrade  = new AnimationClip[15];

    private AnimatorOverrideController aoc;
    private int appliedGrade = -1;

    private AnimationClip idleKey;
    private AnimationClip runKey;

    private static readonly int ClickedHash = Animator.StringToHash("clicked");

    private int fastHitGrants = 0;
    private Coroutine firstHitCo;

    [SerializeField] private KickbackUI kickbackUI;

    [Header("Overheat Smoke FX")]
    [SerializeField] private GameObject smokePrefab;
    [SerializeField] private Transform smokeAnchor;
    [SerializeField] private Vector3 smokeLocalOffset = new Vector3(0f, 0f, 0f);
    [SerializeField] private bool smokeFollow = true;
    private GameObject currentSmoke;
    private ParticleSystem currentSmokePS;
    private GameObject secondSmoke;
    private ParticleSystem secondSmokePS;
    private bool smokeSpawned;

    [Header("사운드 설정")]
    public AudioSource audioSource;
    public AudioClip ChainsawLoadingSound;
    public AudioClip ChainsawButtonUpSound;
    public AudioClip KickBackSound;
    private bool isPlayingChainsawSound = false;

    [Header("나무 파티클 이펙트")]
    [SerializeField] private Transform leftTreePos;
    [SerializeField] private Transform rightTreePos;
    [SerializeField] private List<Sprite> treeHitParticles;
    [SerializeField] private GameObject currTreeHitParticle;
    [SerializeField] private float treeEffectChangeDelay = 0.2f;

    double timer = 0;
    int treeEffectIndex = 0;

    void Start()
    {
        originPos = transform.position;
        gameManager = GameManager.Instance;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (chainsawAnimator == null) chainsawAnimator = GetComponent<Animator>();
        ApplyBonusesFromGameManager();

        if (gameManager && gameManager.currentSkin && spriteRenderer)
            spriteRenderer.sprite = gameManager.currentSkin;

        InitOverrideKeys();

        int g = 0;
        if (gameManager && gameManager.currentSkin)
            g = ParseGradeFromName(gameManager.currentSkin.name);

        ApplyGrade(g);
    }

    void ApplyBonusesFromGameManager()
    {
    kickback -= gameManager.kickbackBonus;

    float basedamage = damage;
    float bonusDG = damage * (gameManager.damageBonus / 100f);
    damage = basedamage + bonusDG;

    float baseOverhit = maxOverhit;
    float bonusOH   =  baseOverhit * (gameManager.overhitBonus / 100f);
    maxOverhit = baseOverhit + bonusOH;

    float baseAttackSpeed = attackspeed;                          
    float bonusAS        = attackspeed * (gameManager.attackSpeedBonus / 100f); 
    attackspeed = baseAttackSpeed - bonusAS;

    attackspeed = Mathf.Max(0.01f, attackspeed);
    maxOverhit  = Mathf.Max(0f, maxOverhit);
    kickback    = Mathf.Clamp(kickback, 0f, 100f);
    }

    void ActivateTreeEffect(bool ISHOLDING, bool goRight)
    {
        if (ISHOLDING)
        {
            Vector3 spawnPos = goRight ? rightTreePos.position : leftTreePos.position;
            if (treeHitParticles != null && treeHitParticles.Count > 0 && currTreeHitParticle != null)
            {
                currTreeHitParticle.transform.position = spawnPos;
                currTreeHitParticle.SetActive(true);
                timer += Time.deltaTime;
                if (timer >= treeEffectChangeDelay)
                {
                    Sprite cur = treeHitParticles[treeEffectIndex];
                    treeEffectIndex = (treeEffectIndex + 1) % treeHitParticles.Count;
                    currTreeHitParticle.GetComponent<SpriteRenderer>().sprite = cur;
                    timer = 0;
                }
            }
        }
        else
        {
            timer = 0;
            if (currTreeHitParticle != null)
            {
                currTreeHitParticle.SetActive(false);
            }
        }
    }

    void Update()
    {
        if (isGameOver)
        {
            BackgroundManager.Instance.UpdateBackgroundState(false);
            return;
        }
        if (Time.timeScale == 0f) return;
        if (GameOverManager.Instance != null && GameOverManager.Instance.gameOverPanel.activeSelf)
            return;

        float overheatRatio = maxOverhit <= 0f ? 0f : Mathf.Clamp01(overhit / maxOverhit);
        float heatBlend = Mathf.Clamp01((overheatRatio - 0.5f) / 0.5f);
        if (spriteRenderer) spriteRenderer.color = Color.Lerp(Color.white, Color.red, heatBlend);

        if (isOverhited)
        {
            OverHeatPanelManager.Instance.StartLoop();
            if (currentSmoke == null) ShowSmoke();
            transform.position = Vector3.MoveTowards(transform.position, originPos, moveSpeed * Time.deltaTime);
            SetClicked(false);
            coolTimer += Time.deltaTime;
            if (coolTimer >= coolTime)
            {
                OverHeatPanelManager.Instance.StopLoop();
                isOverhited = false;
                BackgroundManager.Instance.SetOverheat(false); // 복귀
                coolTimer = 0f;
                overhit = 0f;
                HideSmoke();
            }
            return;
        }

        bool holding = false;
        bool goRight = false;

        if (Input.touchCount > 0)
        {
            var t = Input.GetTouch(0);
            holding = (t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled);
            goRight = t.position.x >= Screen.width * 0.5f;
        }
        else if (Input.GetMouseButton(0))
        {
            float allowedHeight = Screen.height * 0.8f;
            if (Input.mousePosition.y <= allowedHeight)
            {
                holding = true;
                goRight = Input.mousePosition.x >= Screen.width * 0.5f;
            }
        }

        if (holding)
        {
            timeSinceRelease = 0f;

            if (!isPlayingChainsawSound && ChainsawLoadingSound != null && audioSource != null)
            {
                audioSource.clip = ChainsawLoadingSound;
                audioSource.volume = 0.6f;
                audioSource.loop = true;
                audioSource.Play();
                isPlayingChainsawSound = true;
            }
        }
        else
        {
            timeSinceRelease += Time.deltaTime;

            if (isPlayingChainsawSound && audioSource != null)
            {
                audioSource.Stop();
                isPlayingChainsawSound = false;
            }
        }

        SetClicked(holding);

        if (holding)
        {
            holdElapsed += Time.deltaTime;

            overhit += overhitRate * Time.deltaTime;
            overhit = Mathf.Min(overhit, maxOverhit);

            if (overhit >= maxOverhit)
            {
                isOverhited = true;
                BackgroundManager.Instance.SetOverheat(true);
                SetClicked(false);
                ShowSmoke();
                if (currTreeHitParticle) currTreeHitParticle.SetActive(false);
                wasHolding = holding;
                return;
            }
        }
        else
        {
            BackgroundManager.Instance.UpdateBackgroundState(false);

            if (wasHolding && holdElapsed > 0f)
            {
                if (holdElapsed <= quickTapWindow)
                {
                    float baseAdded = overhitRate * holdElapsed;
                    float desiredTotal = baseAdded * Mathf.Max(1f, quickTapMultiplier);
                    float extra = Mathf.Max(0f, desiredTotal - baseAdded);

                    overhit += extra + quickTapFlatBonus;

                    if (overhit + 1e-4f >= maxOverhit)
                    {
                        overhit = maxOverhit;
                        isOverhited = true;
                        SetClicked(false);
                        ShowSmoke();
                        if (currTreeHitParticle) currTreeHitParticle.SetActive(false);
                        wasHolding = false;
                        holdElapsed = 0f;
                        return;
                    }
                }

                lastHoldDuration = holdElapsed;
                holdElapsed = 0f;
            }

            if (timeSinceRelease > quickTapcoolDelay)
            {
                if (lastHoldDuration > quickTapWindow)
                {
                    overhit -= Time.deltaTime * coolRate;
                }
                else
                {
                    overhit -= Time.deltaTime * quickTapcoolRate;
                }

                overhit = Mathf.Max(overhit, 0f);
            }
        }

        Vector3 target = holding ? (goRight ? right : left) : originPos;
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        CleanContacts();
        Tree_ nearest = GetNearestTree();

        if (nearest != currentTarget)
        {
            currentTarget = nearest;

            if (currentTarget != null && holding)
            {
                TreeHPUIManager.Instance?.SetTarget(currentTarget);
            }
            else
            {
                TreeHPUIManager.Instance?.SetTarget(null);
            }       

            if (firstHitCo != null) { StopCoroutine(firstHitCo); firstHitCo = null; }

            if (currentTarget != null)
            {
                if (fastHitGrants > 0)
                {
                    firstHitCo = StartCoroutine(FirstHitWhenReady(currentTarget));
                }
                else
                {
                    damageTimer = 0f;
                }
            }
        }

        if (holding && currentTarget != null)
        {
            TreeHPUIManager.Instance?.SetTarget(currentTarget);
            damageTimer += Time.deltaTime;
            if (damageTimer >= attackspeed)
            {
                currentTarget.ApplyChainsawDamage(damage);

                if (currentTarget != null && !currentTarget.IsAlive)
                    fastHitGrants++;

                damageTimer = 0f;
            }
        }
        else
        {
            TreeHPUIManager.Instance?.SetTarget(null);
            damageTimer = 0f;
        }

        wasHolding = holding;

        ActivateTreeEffect(holding, goRight);
    }

    private IEnumerator FirstHitWhenReady(Tree_ t)
    {
        while (t != null
               && t.IsAlive
               && currentTarget == t
               && TreeGenerator.Instance != null
               && TreeGenerator.Instance.IsPulling)
        {
            yield return null;
        }

        if (t != null && t.IsAlive && currentTarget == t)
        {
            if (fastHitGrants > 0) fastHitGrants--;

            t.ApplyChainsawDamage(damage);

            if (!t.IsAlive)
                fastHitGrants++;

            damageTimer = 0f;
        }

        firstHitCo = null;
    }

    private void InitOverrideKeys()
    {
        idleKey = null;
        runKey = null;

        var ctrl = chainsawAnimator ? chainsawAnimator.runtimeAnimatorController : null;
        if (ctrl == null) return;

        var clips = ctrl.animationClips;
        for (int i = 0; i < clips.Length; i++)
        {
            var name = clips[i].name.ToLowerInvariant();
            if (idleKey == null && (name.Contains("idle") || name.Contains("idel")))
                idleKey = clips[i];
            else if (runKey == null && (name.Contains("run") || name.Contains("running")))
                runKey = clips[i];
        }

        if ((idleKey == null || runKey == null) && clips.Length == 2)
        {
            if (clips[0].length <= clips[1].length) { idleKey = clips[0]; runKey = clips[1]; }
            else { idleKey = clips[1]; runKey = clips[0]; }
        }
    }

private static int ParseGradeFromName(string n)
{
    if (string.IsNullOrEmpty(n)) return 0;

    // ex) "Chainsaw_Idle_G12_0" → G12
    var matches = Regex.Matches(n, @"G(\d{1,2})");
    int best = -1;
    foreach (Match m in matches)
    {
        if (int.TryParse(m.Groups[1].Value, out int v))
            best = Mathf.Max(best, v);
    }

    // 보조 패턴: 맨 끝쪽 _숫자 도 허용 (예: _12)
    var m2 = Regex.Match(n, @"_(\d{1,2})(?:\D|$)");
    if (m2.Success && int.TryParse(m2.Groups[1].Value, out int tail))
        best = Mathf.Max(best, tail);

    return Mathf.Clamp(best < 0 ? 0 : best, 0, 14);
}


    public void ApplyGrade(int grade)
    {
        if (!chainsawAnimator) return;

        grade = Mathf.Clamp(grade, 0, 14);
        if (grade == appliedGrade) return;

        var idleClip = (idleByGrade.Length > grade) ? idleByGrade[grade] : null;
        var runClip  = (runByGrade.Length  > grade) ? runByGrade[grade]  : null;
        if (idleClip == null && runClip == null) return;

        if (aoc == null || chainsawAnimator.runtimeAnimatorController != aoc)
            aoc = new AnimatorOverrideController(chainsawAnimator.runtimeAnimatorController);

        var overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
        aoc.GetOverrides(overrides);

        for (int i = 0; i < overrides.Count; i++)
        {
            var src = overrides[i].Key;
            var name = src != null ? src.name.ToLowerInvariant() : string.Empty;

            if (runClip != null && (name.Contains("run") || name.Contains("running")))
            {
                overrides[i] = new KeyValuePair<AnimationClip, AnimationClip>(src, runClip);
                continue;
            }

            if (idleClip != null && (name.Contains("idle") || name.Contains("idel")))
            {
                overrides[i] = new KeyValuePair<AnimationClip, AnimationClip>(src, idleClip);
                continue;
            }
        }

        aoc.ApplyOverrides(overrides);
        chainsawAnimator.runtimeAnimatorController = aoc;
        appliedGrade = grade;
    }

    private void NormalizeAnimSpeeds(AnimationClip idleClip, AnimationClip runClip, float targetIdleSec = 0.8f, float targetRunSec = 0.7f)
    {
        if (!chainsawAnimator) return;
        float idleMul = (idleClip && idleClip.length > 0f) ? targetIdleSec / idleClip.length : 1f;
        float runMul  = (runClip  && runClip.length  > 0f) ? targetRunSec  / runClip.length  : 1f;
        chainsawAnimator.SetFloat("IdleSpeed", idleMul);
        chainsawAnimator.SetFloat("RunSpeed",  runMul);
    }

    private void SetClicked(bool v)
    {
        if (bgAnimator) bgAnimator.SetBool(ClickedHash, v);
        if (chainsawAnimator) chainsawAnimator.SetBool(ClickedHash, v);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var tree = other.GetComponent<Tree_>();
        if (tree != null && !contacts.Contains(tree))
            contacts.Add(tree);

        if (other.CompareTag("Rock") && !isGameOver)
        {
            float roll = Random.Range(0f, 100f);
            if (roll < Mathf.Clamp(kickback, 0f, 100f))
            {
                if (kickbackUI != null)
                {
                    kickbackUI.Show();
                }
                Vector3 dir = (transform.position - other.transform.position).normalized;
                StartCoroutine(DoKickbackAndGameOver(dir));
            }
            else
            {
                TriggerOverhit();
            }
        }
    }

    private IEnumerator DoKickbackAndGameOver(Vector3 direction)
    {
        isGameOver = true;
        SetClicked(false);

        if (currTreeHitParticle) currTreeHitParticle.SetActive(false);

        if (isPlayingChainsawSound && audioSource != null)
        {
            audioSource.Stop();
            isPlayingChainsawSound = false;
        }
        if (KickBackSound != null && audioSource != null)
            audioSource.PlayOneShot(KickBackSound);

        float timer = 0f;
        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + direction * kickbackForce;

        while (timer < 0.3f)
        {
            transform.position = Vector3.Lerp(startPos, targetPos, timer / 0.3f);
            timer += Time.deltaTime;
            yield return null;
        }

        GameOverManager.Instance.TriggerGameOver();
    }

    void TriggerOverhit()
    {
        if (isOverhited) return;
        overhit = maxOverhit;
        isOverhited = true;
        coolTimer = 0f;
        SetClicked(false);
        ShowSmoke();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        var tree = other.GetComponent<Tree_>();
        if (tree != null)
        {
            contacts.Remove(tree);
            if (currentTarget == tree)
            {
                currentTarget = null;
                damageTimer = 0f;
            }
        }
    }

    void CleanContacts()
    {
        for (int i = contacts.Count - 1; i >= 0; i--)
        {
            if (contacts[i] == null || !contacts[i].gameObject.activeInHierarchy)
                contacts.RemoveAt(i);
        }
    }

    Tree_ GetNearestTree()
    {
        Tree_ best = null;
        float bestSqr = float.PositiveInfinity;
        Vector3 p = transform.position;

        foreach (var t in contacts)
        {
            if (t == null) continue;
            float d2 = (t.transform.position - p).sqrMagnitude;
            if (d2 < bestSqr)
            {
                bestSqr = d2;
                best = t;
            }
        }
        return best;
    }

    private void OnDisable()
    {
        SetClicked(false);
        if (firstHitCo != null) { StopCoroutine(firstHitCo); firstHitCo = null; }
        HideSmoke();
    }

    private void ShowSmoke()
    {
        if (smokeSpawned) return;
        smokeSpawned = true;
        if (smokePrefab == null) return;

        if (currentSmoke != null || secondSmoke != null) return;

        Transform anchor = smokeAnchor != null ? smokeAnchor : transform;
        Vector3 worldPos = smokeFollow
            ? anchor.TransformPoint(smokeLocalOffset)
            : anchor.position + smokeLocalOffset;

        currentSmoke = Instantiate(smokePrefab, worldPos, Quaternion.identity);
        if (smokeFollow)
            currentSmoke.transform.SetParent(anchor, worldPositionStays: true);

        Vector3 secondOffset = smokeLocalOffset + new Vector3(-1.3f, 1.5f, 0f);
        Vector3 secondPos = smokeFollow
            ? anchor.TransformPoint(secondOffset)
            : anchor.position + secondOffset;

        secondSmoke = Instantiate(smokePrefab, secondPos, Quaternion.identity);
        if (smokeFollow)
            secondSmoke.transform.SetParent(anchor, worldPositionStays: true);

        currentSmokePS = currentSmoke.GetComponentInChildren<ParticleSystem>();
        if (currentSmokePS != null) currentSmokePS.Play();

        secondSmokePS = secondSmoke.GetComponentInChildren<ParticleSystem>();
        if (secondSmokePS != null) secondSmokePS.Play();
    }

    public void StopChainsawSounds()
{
    if (audioSource != null)
    {
        audioSource.Stop();
        audioSource.loop = false;
        audioSource.clip = null;
    }

    isPlayingChainsawSound = false;
}


    private void HideSmoke()
    {
        if (currentSmokePS != null)
            currentSmokePS.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        if (currentSmoke != null)
            Destroy(currentSmoke);

        if (secondSmokePS != null)
            secondSmokePS.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        if (secondSmoke != null)
            Destroy(secondSmoke);

        currentSmoke = null;
        secondSmoke = null;
        currentSmokePS = null;
        secondSmokePS = null;
        smokeSpawned = false;
    }
}
