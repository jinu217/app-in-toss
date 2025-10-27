using UnityEngine;
using DG.Tweening;
using System.Collections;

public class Tree_ : InteractableObject
{
    [SerializeField] private SpriteRenderer healthBar;
    [SerializeField] private float healthBarWidth = 30f;

    [Header("Launch Settings")]
    [SerializeField] private float minLaunchDistance = 2f;
    [SerializeField] private float maxLaunchDistance = 4f;
    [SerializeField] private float launchDuration = 1f;
    [SerializeField, Range(0f, 90f)] private float launchSpreadAngle = 30f;
    [SerializeField] private float spinDegrees = 540f;
    [SerializeField] private Ease launchEase = Ease.OutQuad;
    [SerializeField] private Ease spinEase = Ease.OutCubic;
    [SerializeField] private bool shrinkOnLaunch = true;
    [SerializeField] private Ease shrinkEase = Ease.InBack;

    [Header("Vibration Settings")]
    [Tooltip("트리가 쓰러질 때 진동 지속 시간 (ms 단위)")]
    [SerializeField] private int vibrationDurationMs = 500;

    private int gold;
    private float cachedReleaseDelay;
    private Vector2 healthBarInitialSize;
    private Color healthBarInitialColor;

    protected override void Awake()
    {
        base.Awake();
        cachedReleaseDelay = releaseDelay;

        if (healthBar != null)
        {
            healthBarInitialSize = healthBar.size;
            healthBarInitialColor = healthBar.color;
            if (healthBarWidth <= 0f)
                healthBarWidth = healthBarInitialSize.x;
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
        if (healthBar != null) healthBar.DOKill();
    }

    public void ApplyChainsawDamage(float amount)
    {
        if (TreeGenerator.Instance != null && TreeGenerator.Instance.IsPulling)
            return;

        ApplyDamage(amount);
    }

    protected override void OnFelled()
    {
        // ✅ 트리 쓰러질 때 진동
        Vibration.Vibrate(vibrationDurationMs);
        Debug.Log($"[Tree] Vibrate {vibrationDurationMs}ms triggered");

        transform.DOKill();
        if (healthBar != null) healthBar.DOKill();

        
        // 즉시 반영하면 최적화 측면에서 불리할듯. 게임 종료시에 한꺼번에 전체 골드에 반영하고 playerprefs로 저장함.
        // GameManager의 inGameCoin을 사용. 게임 로드시 coin에 더해지도록.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(1);
            GameManager.Instance.AddInGameCoin(gold);
        }

        float duration = Mathf.Max(0.05f, launchDuration);
        float distance = Random.Range(minLaunchDistance, maxLaunchDistance);
        float angle = Random.Range(-launchSpreadAngle, launchSpreadAngle);
        Vector3 direction = Quaternion.Euler(0f, 0f, angle) * Vector3.up;
        Vector3 targetPosition = transform.position + direction.normalized * distance;

        // ✅ 이동/회전/축소 연출
        transform.DOMove(targetPosition, duration).SetEase(launchEase).SetLink(gameObject);
        float spinSign = Random.value > 0.5f ? 1f : -1f;
        transform.DORotate(transform.eulerAngles + (Vector3.forward * spinDegrees * spinSign),
                           duration, RotateMode.FastBeyond360)
                 .SetEase(spinEase).SetLink(gameObject);

        if (shrinkOnLaunch)
            transform.DOScale(Vector3.zero, duration).SetEase(shrinkEase).SetLink(gameObject);

        if (healthBar != null)
            healthBar.DOFade(0f, duration).SetEase(Ease.OutQuad).SetLink(healthBar.gameObject);

        releaseDelay = Mathf.Max(releaseDelay, launchDuration);

        // ✅ GameOverManager와 연동
        if (GameOverManager.Instance != null)
        {
            GameOverManager.Instance.GameOverScoreAdd(1);
            GameOverManager.Instance.GameOverGoldAdd(gold);
        }

        CounterManager.Instance.CounterAdd(1);

        base.OnFelled();

        // ✅ 언스케일드 비활성 처리 (게임 멈춰도 확실히 사라짐)
        StartCoroutine(DeactivateAfterRealtime(duration + 0.15f));
    }

    private IEnumerator DeactivateAfterRealtime(float sec)
    {
        yield return new WaitForSecondsRealtime(sec);
        if (gameObject != null) gameObject.SetActive(false);
    }

    private void Update()
    {
        if (healthBar == null || maxHealth <= 0f)
            return;

        float healthRatio = Mathf.Clamp01(currentHealth / maxHealth);
        Vector2 size = healthBar.size;
        float width = healthBarWidth > 0f ? healthBarWidth :
                      (healthBarInitialSize.x > 0f ? healthBarInitialSize.x : size.x);
        size.x = width * healthRatio;
        healthBar.size = size;
    }
}
