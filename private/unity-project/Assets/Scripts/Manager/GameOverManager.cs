using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;

    [Header("UI Components")]
    public GameObject gameOverPanel;   // 전체 패널
    public Image blackBackground;      // 어두운 배경 (불투명)
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI goldText;
    public AudioSource audioSource;
    public AudioClip gameOverSound;

    private bool isGameOver = false;

    int score;
    int gold;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        gameOverPanel.SetActive(false);
        blackBackground.gameObject.SetActive(false);
        score = 0;
        gold = 0;
    }

    public void TriggerGameOver()
    {
        TriggerGameOver(2f);
    }

    public void TriggerGameOver(float delaySeconds)
    {
        if (isGameOver) return;
        isGameOver = true;

        Time.timeScale = 0f;

        StartCoroutine(ShowGameOverAfterDelay(delaySeconds));
    }

    private System.Collections.IEnumerator ShowGameOverAfterDelay(float delaySeconds)
    {
        yield return new WaitForSecondsRealtime(delaySeconds);

        // 🔹 게임오버 UI 활성화
        blackBackground.gameObject.SetActive(true);
        gameOverPanel.SetActive(true);
        
        scoreText.text = score.ToString();
        goldText.text = "획득코인 : " + gold.ToString();

        if (audioSource != null && gameOverSound != null)
            audioSource.PlayOneShot(gameOverSound);

        // ✅ 추가 부분: Pause 관련 UI 비활성화
        puaseManager pm = FindObjectOfType<puaseManager>();
        if (pm != null)
        {
            if (pm.pausePanel != null)
                pm.pausePanel.SetActive(false); // 일시정지 패널 숨김

            if (pm.pauseButton != null)
                pm.pauseButton.interactable = false; // 일시정지 버튼 비활성화
        }
    }

    public void GameOverGoldAdd(int amount)
    {
        gold += amount;
    }

    public void GameOverScoreAdd(int amount)
    {
        score += amount;
    }
}
