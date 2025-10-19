using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class ChainSaw_Move : MonoBehaviour
{
    [Header("이동 목표 위치")]
    public Vector3 left = new Vector3(-5f, -1f, 0f);
    public Vector3 right = new Vector3(4f, -1f, 0f);

    [Header("이동 속도")]
    public float moveSpeed = 7f;

    [Header("공격 설정")]
    public float damage = 120f;
    public float attackspeed = 0.5f;
    private float damageTimer = 0f;

    private Vector3 originPos;
    private readonly List<Tree_> contacts = new List<Tree_>();
    private Tree_ currentTarget = null;

    [Header("오버히트 설정")]
    public float overhit = 0f;
    public float overhitRate = 5f;
    public float maxOverhit = 20f;
    public float coolTime = 5f;
    private float coolTimer = 0f;
    private bool isOverhited = false;

    [Header("킥백 설정")]
    public float kickback = 100f;
    public float kickbackForce = 3f;
    public float gameOverDelay = 1.5f;
    private bool isGameOver = false;

    [Header("게임 매니저")]
    public GameManager gameManager;

    private SpriteRenderer spriteRenderer;

    [Header("애니메이터")]
    [SerializeField] private Animator bgAnimator;
    [SerializeField] private Animator chainsawAnimator;

    [Header("등급별 애니메이션 (0~7)")]
    [SerializeField] private AnimationClip[] idleByGrade = new AnimationClip[8];
    [SerializeField] private AnimationClip[] runByGrade  = new AnimationClip[8];

    private AnimatorOverrideController aoc;
    private int appliedGrade = -1;
    private AnimationClip idleKey;
    private AnimationClip runKey;
    private static readonly int ClickedHash = Animator.StringToHash("clicked");
    private bool grantFirstHitNextTree = false;
    private Coroutine firstHitCo;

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
        if (!gameManager) return;
        damage      += gameManager.damageBonus;
        attackspeed -= gameManager.attackSpeedBonus;
        maxOverhit  += gameManager.overhitBonus;
        kickback    -= gameManager.kickbackBonus;

        attackspeed = Mathf.Max(0.01f, attackspeed);
        maxOverhit  = Mathf.Max(0f, maxOverhit);
        kickback    = Mathf.Clamp(kickback, 0f, 100f);
    }

    void Update()
    {
        if (isGameOver) return;

        float overheatRatio = maxOverhit <= 0f ? 0f : Mathf.Clamp01(overhit / maxOverhit);
        float heatBlend = Mathf.Clamp01((overheatRatio - 0.5f) / 0.5f);
        if (spriteRenderer) spriteRenderer.color = Color.Lerp(Color.white, Color.red, heatBlend);

        if (isOverhited)
        {
            transform.position = Vector3.MoveTowards(transform.position, originPos, moveSpeed * Time.deltaTime);
            SetClicked(false);
            coolTimer += Time.deltaTime;
            if (coolTimer >= coolTime)
            {
                isOverhited = false;
                coolTimer = 0f;
                overhit = 0f;
            }
            return;
        }

        bool holding = false;
        bool goRight = false;

        if (Input.touchCount > 0)
        {
            var t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
            {
                holding = true;
                goRight = t.position.x >= Screen.width * 0.5f;
            }
        }
        else if (Input.GetMouseButton(0))
        {
            holding = true;
            goRight = Input.mousePosition.x >= Screen.width * 0.5f;
        }

        SetClicked(holding);

        if (holding)
        {
            overhit += overhitRate * Time.deltaTime * 2f;
            overhit = Mathf.Min(overhit, maxOverhit);
            if (overhit >= maxOverhit)
            {
                isOverhited = true;
                SetClicked(false);
                return;
            }
        }
        else
        {
            overhit -= overhitRate * Time.deltaTime * 1.5f;
            overhit = Mathf.Max(overhit, 0f);
        }

        Vector3 target = holding ? (goRight ? right : left) : originPos;
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        CleanContacts();
        Tree_ nearest = GetNearestTree();

        if (nearest != currentTarget)
        {
            currentTarget = nearest;

            if (firstHitCo != null) { StopCoroutine(firstHitCo); firstHitCo = null; }

            if (currentTarget != null)
            {
                if (grantFirstHitNextTree)
                {
                    firstHitCo = StartCoroutine(FirstHitWhenReady(currentTarget));
                    grantFirstHitNextTree = false;
                }
                else
                {
                    damageTimer = 0f;
                }
            }
        }

        if (currentTarget != null)
        {
            damageTimer += Time.deltaTime;
            if (damageTimer >= attackspeed)
            {
                currentTarget.ApplyChainsawDamage(damage);
                if (currentTarget != null && !currentTarget.IsAlive)
                    grantFirstHitNextTree = true;

                damageTimer = 0f;
            }
        }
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
            t.ApplyChainsawDamage(damage);

            if (!t.IsAlive)
                grantFirstHitNextTree = true;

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

        var m = Regex.Match(n, @"G(\d)");
        if (m.Success && int.TryParse(m.Groups[1].Value, out int g1))
            return Mathf.Clamp(g1, 0, 7);

        m = Regex.Match(n, @"_(\d{1,2})(?:\D|$)");
        if (m.Success && int.TryParse(m.Groups[1].Value, out int g2))
            return Mathf.Clamp(g2, 0, 7);

        return 0;
    }

    public void ApplyGrade(int grade)
    {
        if (!chainsawAnimator) return;

        grade = Mathf.Clamp(grade, 0, 7);
        if (grade == appliedGrade) return;

        if (idleKey == null || runKey == null) InitOverrideKeys();
        if (idleKey == null || runKey == null) return;

        if (aoc == null || chainsawAnimator.runtimeAnimatorController != aoc)
            aoc = new AnimatorOverrideController(chainsawAnimator.runtimeAnimatorController);

        var idleClip = (idleByGrade.Length > grade) ? idleByGrade[grade] : null;
        var runClip  = (runByGrade.Length  > grade) ? runByGrade[grade]  : null;

        if (idleClip != null) aoc[idleKey] = idleClip;
        if (runClip  != null) aoc[runKey]  = runClip;

        chainsawAnimator.runtimeAnimatorController = aoc;
        appliedGrade = grade;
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

        float timer = 0f;
        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + direction * kickbackForce;

        while (timer < 0.3f)
        {
            transform.position = Vector3.Lerp(startPos, targetPos, timer / 0.3f);
            timer += Time.deltaTime;
            yield return null;
        }

        Debug.Log("GAME OVER");
        yield return new WaitForSeconds(gameOverDelay);
    }

    void TriggerOverhit()
    {
        overhit = maxOverhit;
        isOverhited = true;
        coolTimer = 0f;
        SetClicked(false);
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
    }
}
