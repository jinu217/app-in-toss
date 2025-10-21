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
    public AudioSource audioSource;
    public AudioClip gameOverSound;

    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        gameOverPanel.SetActive(false);
        blackBackground.gameObject.SetActive(false);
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

        if (GameManager.Instance != null)
            scoreText.text = $"{GameManager.Instance.score}";
        else
            scoreText.text = "0"; 

        if (audioSource != null && gameOverSound != null)
            audioSource.PlayOneShot(gameOverSound);
    }
}
