using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;

    [Header("UI Components")]
    public GameObject gameOverPanel;   
    public Image blackBackground;      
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

        blackBackground.gameObject.SetActive(true);
        gameOverPanel.SetActive(true);
        
        scoreText.text = score.ToString();
        goldText.text = "획득코인 : " + gold.ToString();

        if (audioSource != null && gameOverSound != null)
            audioSource.PlayOneShot(gameOverSound);

        puaseManager pm = Object.FindAnyObjectByType<puaseManager>();

        if (pm != null)
        {
            if (pm.pausePanel != null)
                pm.pausePanel.SetActive(false); 

            if (pm.pauseButton != null)
                pm.pauseButton.interactable = false; 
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
