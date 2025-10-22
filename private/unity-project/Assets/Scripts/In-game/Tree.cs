using UnityEngine;
using DG.Tweening;
using System.Runtime.Versioning;
using System.Collections;

public class Tree_ : InteractableObject
{
    [SerializeField]
    private SpriteRenderer healthBar;

    [SerializeField]
    private float healthBarWidth = 30f;

    [Header("Launch Settings")]
    [SerializeField]
    private float minLaunchDistance = 2f;

    [SerializeField]
    private float maxLaunchDistance = 4f;

    [SerializeField]
    private float launchDuration = 1f;

    [SerializeField, Range(0f, 90f)]
    private float launchSpreadAngle = 30f;

    [SerializeField]
    private float spinDegrees = 540f;

    [SerializeField]
    private Ease launchEase = Ease.OutQuad;

    [SerializeField]
    private Ease spinEase = Ease.OutCubic;

    [SerializeField]
    private bool shrinkOnLaunch = true;

    [SerializeField]
    private Ease shrinkEase = Ease.InBack;
    private int gold;
    private float cachedReleaseDelay;
    private Vector2 healthBarInitialSize;
    private Color healthBarInitialColor;

/*
    /// <summary>
    /// 이펙트 코드
    /// </summary>

    [Header("Debris FX (Tree hit)")]
    [SerializeField] private GameObject debrisPrefab;
    [SerializeField] private float debrisLifetime = 0.75f;
    [SerializeField] private float moveUpSpeed = 0.1f;
    [SerializeField] private Vector3 debrisOffset = Vector3.zero;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsChainsaw(other)) return;
        SpawnDebris();
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (!IsChainsaw(col.collider)) return;
        SpawnDebris();
    }

    private bool IsChainsaw(Collider2D col)
    {
        return col.GetComponentInParent<ChainSaw_Move>() != null;
    }

    private void SpawnDebris()
    {
        if (debrisPrefab == null) return;

        GameObject debris = Instantiate(debrisPrefab, transform.position + debrisOffset, Quaternion.identity);

        StartCoroutine(MoveUpAndDestroy(debris));
    }

    private IEnumerator MoveUpAndDestroy(GameObject debris)
    {
        float elapsed = 0f;
        Vector3 startPos = debris.transform.position;

        while (elapsed < debrisLifetime)
        {
            debris.transform.position = startPos + Vector3.up * (moveUpSpeed * elapsed);
            elapsed += Time.deltaTime;
            yield return null;
        }

        Destroy(debris);
    }
*/

    /// <summary>
    /// 메인 코드
    /// </summary>

    protected override void Awake()
    {
        base.Awake();
        cachedReleaseDelay = releaseDelay;

        if (healthBar != null)
        {
            healthBarInitialSize = healthBar.size;
            healthBarInitialColor = healthBar.color;
            if (healthBarWidth <= 0f)
            {
                healthBarWidth = healthBarInitialSize.x;
            }
        }
    }

    protected override void OnEnable()
    {
        transform.DOKill();
        if (healthBar != null)
        {
            healthBar.DOKill();
            healthBar.color = healthBarInitialColor;
            Vector2 size = healthBar.size;
            size.x = healthBarWidth > 0f ? healthBarWidth : healthBarInitialSize.x;
            healthBar.size = size;
        }

        releaseDelay = Mathf.Max(cachedReleaseDelay, launchDuration);
        int score = GameManager.Instance.score;
        int grade = TreeStats.Instance.GetGradeByScore(score);
        Debug.Log($"Tree enabled → score: {score}, grade: {grade}, gold: {gold}, totalCoin: {GameManager.Instance.coin}");
        LoadData(grade);
        base.OnEnable();

    }

    private void LoadData(int grade)
    {
        TreeSO treeSO = Resources.Load<TreeSO>($"ScriptableObjects/Trees/Tree_{grade}");
        if (treeSO != null)
        {
            maxHealth = treeSO.health;
            grade = treeSO.grade;
            GetComponent<SpriteRenderer>().sprite = treeSO.treeSprite;
            gold = treeSO.gold;
        }
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        transform.DOKill();
        if (healthBar != null)
        {
            healthBar.DOKill();
        }
    }

    public void ApplyChainsawDamage(float amount)
    {
        if (TreeGenerator.Instance != null && TreeGenerator.Instance.IsPulling)
        {
            return;
        }

        ApplyDamage(amount);
    }

    protected override void OnFelled()
    {
        transform.DOKill();
        if (healthBar != null)
        {
            healthBar.DOKill();
        }

        float duration = Mathf.Max(0.05f, launchDuration);
        float distance = Random.Range(minLaunchDistance, maxLaunchDistance);
        float angle = Random.Range(-launchSpreadAngle, launchSpreadAngle);
        Vector3 direction = Quaternion.Euler(0f, 0f, angle) * Vector3.up;
        Vector3 targetPosition = transform.position + direction.normalized * distance;

        transform.DOMove(targetPosition, duration)
                 .SetEase(launchEase)
                 .SetLink(gameObject);

        float spinSign = Random.value > 0.5f ? 1f : -1f;
        transform.DORotate(transform.eulerAngles + (Vector3.forward * spinDegrees * spinSign), duration, RotateMode.FastBeyond360)
                 .SetEase(spinEase)
                 .SetLink(gameObject);

        if (shrinkOnLaunch)
        {
            transform.DOScale(Vector3.zero, duration)
                     .SetEase(shrinkEase)
                     .SetLink(gameObject);
        }

        if (healthBar != null)
        {
            healthBar.DOFade(0f, duration)
                     .SetEase(Ease.OutQuad)
                     .SetLink(healthBar.gameObject);
        }

        releaseDelay = Mathf.Max(releaseDelay, launchDuration);

        CounterManager.Instance.CounterAdd(1);

        GameOverManager.Instance.GameOverScoreAdd(1);
        GameOverManager.Instance.GameOverGoldAdd(gold);

        GameManager.Instance.AddScore(1);
        GameManager.Instance.AddCoin(gold);
        base.OnFelled();
    }

    private void Update()
    {
        if (healthBar == null || maxHealth <= 0f)
        {
            return;
        }

        float healthRatio = Mathf.Clamp01(currentHealth / maxHealth);
        Vector2 size = healthBar.size;
        float width = healthBarWidth > 0f ? healthBarWidth : (healthBarInitialSize.x > 0f ? healthBarInitialSize.x : size.x);
        size.x = width * healthRatio;
        healthBar.size = size;
    }
}
