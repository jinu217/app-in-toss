using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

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
    private BoxCollider2D col;

    [Header("사운드 설정")]
    public AudioSource audioSource;              
    public AudioClip ChainsawLoadingSound;      
    public AudioClip ChainsawButtonUpSound;       
    public AudioClip KickBackSound;           
    private bool isPlayingChainsawSound = false;

     

    void Start()
    {
        originPos = transform.position;
        gameManager = GameManager.Instance;
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();
        ApplyBonusesFromGameManager();

        
        
    }

    void ApplyBonusesFromGameManager()
    {
        if (gameManager == null)
        {
            return;
        }

        damage += gameManager.damageBonus;
        attackspeed -= gameManager.attackSpeedBonus;
        maxOverhit += gameManager.overhitBonus;
        kickback -= gameManager.kickbackBonus;

        attackspeed = Mathf.Max(0.01f, attackspeed);
        maxOverhit = Mathf.Max(0f, maxOverhit);
        kickback = Mathf.Clamp(kickback, 0f, 100f);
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
        Color color = Color.Lerp(Color.white, Color.red, heatBlend);
        spriteRenderer.color = color;
        if (isOverhited)
        {
            transform.position = Vector3.MoveTowards(transform.position, originPos, moveSpeed * Time.deltaTime);

            coolTimer += Time.deltaTime;
            if (coolTimer >= coolTime)
            {
                isOverhited = false;
                coolTimer = 0f;
                overhit = 0f;
                Debug.Log("다시 작동 시작");
            }
            return;
        }

        bool holding = false;
        bool goRight = false;

        if (Input.touchCount > 0)
        {
            var t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary && !isOverhited)
            {
                holding = true;
                goRight = t.position.x >= Screen.width * 0.5f;
            }
        }
        else if (Input.GetMouseButton(0) && !isOverhited)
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
            if (!isPlayingChainsawSound && ChainsawLoadingSound != null && audioSource != null)
            {
                audioSource.clip = ChainsawLoadingSound;
                audioSource.loop = true;
                audioSource.Play();
                isPlayingChainsawSound = true;
            }
        }
        else
        {
            if (isPlayingChainsawSound && audioSource != null)
            {
                audioSource.Stop();
                isPlayingChainsawSound = false;
                if (ChainsawButtonUpSound != null)
                    audioSource.PlayOneShot(ChainsawButtonUpSound);
            }
        }
        col.enabled = holding;
        if (holding)
        {
            overhit += overhitRate * Time.deltaTime * 2f;
            overhit = Mathf.Min(overhit, maxOverhit);
            //UpdateBackgroundState(true);

            if (overhit >= maxOverhit)
            {
                isOverhited = true;
                //UpdateBackgroundState(false);
                Debug.Log("오버히트로 3초간 정지!");
                return;
            }
        }
        else
        {
            BackgroundManager.Instance.UpdateBackgroundState(false);
            overhit -= overhitRate * Time.deltaTime * 6f;
            overhit = Mathf.Max(overhit, 0f);
        }

        Vector3 target = holding ? (goRight ? right : left) : originPos;
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        CleanContacts();
        Tree_ nearest = GetNearestTree();
        if (nearest != currentTarget)
        {
            currentTarget = nearest;
            damageTimer = 0f;
        }

        if (currentTarget != null)
        {
            damageTimer += Time.deltaTime;
            if (damageTimer >= attackspeed)
            {
                currentTarget.ApplyChainsawDamage(damage);
                damageTimer = 0f;
            }
        }
    }
    
    

    private System.Collections.IEnumerator DoKickbackAndGameOver(Vector3 direction)
    {
        isGameOver = true;

        if (isPlayingChainsawSound && audioSource != null)
        {
        audioSource.Stop();              // 전기톱 사운드 완전히 중지
        isPlayingChainsawSound = false;  // 상태 초기화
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

    void OnTriggerEnter2D(Collider2D other)
    {
        var tree = other.GetComponent<Tree_>();
        if (tree != null && !contacts.Contains(tree))
            contacts.Add(tree);

        if (other.CompareTag("Rock") && !isGameOver)
        {
            float finalKickbackChance = Mathf.Clamp(kickback, 0f, 100f); // GameManager에서 이미 가공했다고 가정
            if (finalKickbackChance <= 0f)
            {
                TriggerOverhit();
                return;
            }

            float roll = Random.Range(0f, 100f);
            if (roll < finalKickbackChance)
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

    void TriggerOverhit()
    {
        overhit = maxOverhit;
        isOverhited = true;
        coolTimer = 0f;
        Debug.Log("킥백 회피, overhit");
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
}
