using UnityEngine;
using DG.Tweening;
using System.Collections;

public class BossTree : Tree_
{
    [Header("Boss Info (Config에서 세팅됨)")]
    [SerializeField] private int bossIndex = 0;
    [SerializeField] private int bossScoreReward = 5;
    [SerializeField] private int bossGoldReward = 5;

    //private bool configuredByManager = false;
 
    /// <summary>
    /// BossTreeManager가 소환 직후 Config를 넣어주는 함수
    /// </summary>
    public void Configure(BossTreeConfig.BossEntry data, int index)
    {
        bossIndex = index;

        if (data != null)
        {
            // HP / 보상 / 스프라이트 설정
            maxHealth       = Mathf.Max(1f, data.health);
            bossScoreReward = data.score;
            bossGoldReward  = data.gold;

            var sr = GetComponent<SpriteRenderer>();
            if (sr != null && data.sprite != null)
                sr.sprite = data.sprite;
        }

        // 🔥 HP 실제값(currentHealth)도 다시 채워줘야 한 방에 안 죽는다
        currentHealth = maxHealth;
        isAlive       = true;

        // 쓰러질 때 발사 연출을 쓰므로 releaseDelay 최소 보장
        releaseDelay = Mathf.Max(releaseDelay, launchDuration);

        //configuredByManager = true;
    }

    // OnEnable은 Tree_의 기본 로직을 그대로 사용한다.
    // (BossTree 프리팹에서 healthBar를 비워두면 HP바는 아예 안 나온다.)

    /// <summary>
    /// Boss가 체력 0 이하로 쓰러질 때 호출되는 로직 (보상/연출 전부 여기서 처리)
    /// </summary>
    protected override void OnFelled()
    {
        // 진동
        Vibration.Vibrate(vibrationDurationMs);

        transform.DOKill();

        // ✅ 점수 / 골드 보상 (보스 전용 값 사용)
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(bossScoreReward);
            GameManager.Instance.AddInGameCoin(bossGoldReward);
        }

        if (CounterManager.Instance != null)
        {
            CounterManager.Instance.CounterAdd(bossScoreReward);
        }

        // ✅ Tree_와 동일한 발사/회전/축소 연출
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

        // healthBar는 Boss 프리팹에서 비워둘 거라 따로 페이드 처리 안 함
        releaseDelay = Mathf.Max(releaseDelay, launchDuration);

        // ✅ GameOver 화면 누적 값도 보스 보상 기준으로
        if (GameOverManager.Instance != null)
        {
            GameOverManager.Instance.GameOverScoreAdd(bossScoreReward);
            GameOverManager.Instance.GameOverGoldAdd(bossGoldReward);
        }

        // ✅ 일반 트리 카운터는 증가시키지 않음 (보스는 별도 취급)
        // CounterManager.Instance.CounterAdd(1);

        // ✅ 코인 팝업
        if (CoinPopupManager.Instance != null)
            CoinPopupManager.Instance.ShowCoinPopup(bossGoldReward, transform.position);

        // ✅ TreeGenerator / BossTreeManager에 정리 콜백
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
