using UnityEngine;
using DG.Tweening;
using System.Collections;

public class BossTree : Tree_
{
    [Header("Boss Info (Config에서 세팅됨)")]
    [SerializeField] private int bossIndex = 0;
    [SerializeField] private int bossScoreReward = 5;
    [SerializeField] private int bossGoldReward = 5;

    // 히트 플래시용 런타임 필드들
    private SpriteRenderer spriteRenderer;
    private Sprite normalSprite;
    private Sprite hitSprite;
    private Coroutine flashRoutine;

    protected override void Awake()
    {
        base.Awake();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Configure(BossTreeConfig.BossEntry data, int index)
    {
        bossIndex = index;

        if (data != null)
        {
            // HP / 보상
            maxHealth       = Mathf.Max(1f, data.health);
            bossScoreReward = data.score;
            bossGoldReward  = data.gold;

            // 스프라이트 설정 (컨피그 기반)
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();

            normalSprite = data.sprite;
            hitSprite    = data.hitSprite;

            if (spriteRenderer != null && normalSprite != null)
                spriteRenderer.sprite = normalSprite;
        }

        currentHealth = maxHealth;
        isAlive       = true;

        // Tree_의 발사 연출용 딜레이와 충돌 안 나게
        releaseDelay = Mathf.Max(releaseDelay, launchDuration);

        // 혹시 이전에 남은 코루틴/상태 초기화
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }
    }

    // 데미지 받을 때마다 깜빡이는 로직
    public override void ApplyDamage(float amount)
    {
        if (!IsAlive || amount <= 0f)
            return;

        // 체력 감소 + 죽으면 OnFelled 호출
        base.ApplyDamage(amount);

        // 죽지 않고 살아있으면 히트 플래시
        if (IsAlive)
        {
            StartHitFlash();
        }
    }

    private void StartHitFlash()
    {
        if (spriteRenderer == null || hitSprite == null || normalSprite == null)
            return;

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(HitFlashCoroutine());
    }

    private IEnumerator HitFlashCoroutine()
    {
        if (spriteRenderer == null)
            yield break;

        // 총 깜빡임 시간 = 체인소 공격속도
        float attackSpeed = ChainSaw_Move.Instance.attackspeed;
        
        // 회수 = 1회이므로 hit ↔ normal 각각 절반
        float half = attackSpeed * 0.5f;

        // hit 상태
        spriteRenderer.sprite = hitSprite;
        yield return new WaitForSeconds(half);

        // normal 상태 복귀
        spriteRenderer.sprite = normalSprite;
        yield return new WaitForSeconds(half);

        flashRoutine = null;
    }
    /// Boss가 체력 0 이하로 쓰러질 때 호출되는 로직 (보상/연출 전부 여기서 처리)
    protected override void OnFelled()
    {
        // 히트 플래시 돌고 있으면 정리
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }
        if (spriteRenderer != null && normalSprite != null)
            spriteRenderer.sprite = normalSprite;

        Vibration.Vibrate(vibrationDurationMs);

        transform.DOKill();

        // 점수 / 골드 보상 (보스 전용 값 사용)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(bossScoreReward);
            GameManager.Instance.AddInGameCoin(bossGoldReward);
        }

        if (CounterManager.Instance != null)
        {
            CounterManager.Instance.CounterAdd(bossScoreReward);
        }

        // Tree_와 동일한 발사/회전/축소 연출
        float duration = Mathf.Max(0.05f, launchDuration);
        float distance = Random.Range(minLaunchDistance, maxLaunchDistance);
        float angle    = Random.Range(-launchSpreadAngle, launchSpreadAngle);
        Vector3 direction      = Quaternion.Euler(0f, 0f, angle) * Vector3.up;
        Vector3 targetPosition = transform.position + direction.normalized * distance;

        transform.DOMove(targetPosition, duration)
                 .SetEase(launchEase)
                 .SetLink(gameObject);

        float spinSign = Random.value > 0.5f ? 1f : -1f;
        transform.DORotate(transform.eulerAngles + (Vector3.forward * spinDegrees * spinSign),
                           duration, RotateMode.FastBeyond360)
                 .SetEase(spinEase)
                 .SetLink(gameObject);

        if (shrinkOnLaunch)
            transform.DOScale(Vector3.zero, duration)
                     .SetEase(shrinkEase)
                     .SetLink(gameObject);

        releaseDelay = Mathf.Max(releaseDelay, launchDuration);

        // GameOver 화면 누적 값도 보스 보상 기준으로
        if (GameOverManager.Instance != null)
        {
            GameOverManager.Instance.GameOverScoreAdd(bossScoreReward);
            GameOverManager.Instance.GameOverGoldAdd(bossGoldReward);
        }

        // 코인 팝업
        if (CoinPopupManager.Instance != null)
            CoinPopupManager.Instance.ShowCoinPopup(bossGoldReward, transform.position);

        // TreeGenerator / BossTreeManager에 정리 콜백
        if (TreeGenerator.Instance != null)
            TreeGenerator.Instance.UnregisterTree(gameObject);

        if (BossTreeManager.Instance != null)
            BossTreeManager.Instance.OnBossFelled(this);

        // 게임 멈춰도 확실히 끄기 위한 언스케일드 타이머
        StartCoroutine(DeactivateAfterRealtime(duration + 0.15f));
    }

    private IEnumerator DeactivateAfterRealtime(float sec)
    {
        yield return new WaitForSecondsRealtime(sec);
        if (gameObject != null)
            gameObject.SetActive(false);
    }
}
