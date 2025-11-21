using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Runtime.InteropServices;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void Leaderboard_SubmitScore(string score);
#endif

    [Header("UI Components")]
    public GameObject gameOverPanel;   // 전체 패널
    //public GameObject RewardButtonGO;
    public Image blackBackground;      // 어두운 배경
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI goldText;
    public AudioSource audioSource;
    public AudioClip gameOverSound;
    public AudioClip clickSound;
    public Button RewardButton;

    private bool isGameOver = false;
    private Coroutine rewardPulseCoroutine;
    // (선택) 트리에서 개별적으로 더해주는 임시 누적치.
    // 최종 표시는 GameManager 값을 사용한다.
    int score;
    int gold;
    public static int rewardgold;
    //bool isRewardOn = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        RewardButton.onClick.AddListener(() => PlayClickSoundAnd(GoldReward));
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (blackBackground) blackBackground.gameObject.SetActive(false);
        score = 0;
        gold  = 0;
        rewardgold = 0;
        //isRewardOn = true;
    }

    // void Update()
    // {
    //     if (isRewardOn == false)
    //     {
    //         RewardButtonGO.SetActive(false);
    //     }
    // }
    void PlayClickSoundAnd(System.Action action)
    {
        if (audioSource != null && clickSound != null)
            audioSource.PlayOneShot(clickSound);

        action?.Invoke();
    }

    public void GoldReward()
    {
        if (GoogleAdsManager.Instance != null)
        {
            GoogleAdsManager.Instance.ShowAds();
        }
        //isRewardOn = false;
    }
    
    public void TriggerGameOver()
    {
        TriggerGameOver(2f);
    }

    public void TriggerGameOver(float delaySeconds)
    {
        if (RewardButton != null)
        {
            rewardPulseCoroutine = StartCoroutine(PulseButton(RewardButton.transform, 1.1f, 1f, 1f));
        }
        if (isGameOver) return;
        isGameOver = true;

        // ⛔ 바로 timeScale=0 하지 않는다. (연출/진동/코루틴 멈춤 방지)
        StartCoroutine(GameOverFlow(delaySeconds));
    }

    private IEnumerator GameOverFlow(float delaySeconds)
    {
        // 언스케일드 지연 (게임 멈춰도 기다림)
        if (delaySeconds > 0f)
        {
            yield return new WaitForSecondsRealtime(delaySeconds);
        }

        if (ChainSaw_Move.Instance != null)
        {
            ChainSaw_Move.Instance.StopChainsawSounds();
        }

        // 패널/배경 표시
        if (blackBackground) blackBackground.gameObject.SetActive(true);
        if (gameOverPanel) gameOverPanel.SetActive(true);

        // UI 텍스트는 GameManager의 실제 누적 값 사용
        // 골드는 게임 획득한 골드만을 표시함.
        int finalScore = (GameManager.Instance != null) ? GameManager.Instance.score : score;
        //int finalGold  = (GameManager.Instance != null) ? GameManager.Instance.coin  : gold;
        int finalGold = (GameManager.Instance != null) ? GameManager.Instance.inGameCoin : gold;

        // Submit score to leaderboard
        if (GameManager.Instance != null)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            Leaderboard_SubmitScore(finalScore.ToString());
#else
            Debug.Log($"[Leaderboard] Would submit score: {finalScore}");
#endif
        }

        if (scoreText) scoreText.text = $"{finalScore}";
        if (goldText)  goldText.text  = $"얻은골드 : {finalGold}";

        // 효과음
        if (audioSource != null && gameOverSound != null)
            audioSource.PlayOneShot(gameOverSound);

        // 일시정지 UI 비활성
        var pm = Object.FindAnyObjectByType<puaseManager>();
        if (pm != null)
        {
            if (pm.pausePanel) pm.pausePanel.SetActive(false);
            if (pm.pauseButton) pm.pauseButton.interactable = false;
        }

        // (선택) 저장 보강
        //PlayerPrefs.Save();

        // 🔒 이제 게임 멈추기
        Time.timeScale = 0f;
    }

    // 트리에서 호출하는 누적 메서드 (내부 카운터만 증가)
    public void GameOverGoldAdd(int amount)
    {
        gold += amount;
        rewardgold += amount;
        // 여기서 GameManager에 다시 더하면 중복될 수 있으니 건드리지 않는다.
    }

    public void GameOverScoreAdd(int amount)
    {
        score += amount;
        // 여기서 GameManager에 다시 더하면 중복될 수 있으니 건드리지 않는다.
    }

    private IEnumerator PulseButton(Transform target, float maxScale, float minScale, float speed)
    {
        Vector3 originalScale = target.localScale;

        while (true)
        {
            // 커지기
            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime * speed;
                float scale = Mathf.Lerp(minScale, maxScale, t);
                target.localScale = originalScale * scale;
                yield return null;
            }

            // 작아지기
            t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime * speed;
                float scale = Mathf.Lerp(maxScale, minScale, t);
                target.localScale = originalScale * scale;
                yield return null;
            }
        }
    }
}
