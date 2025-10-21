using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;  // ✅ 다른 스크립트에서 접근 가능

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
        // ✅ 싱글톤 등록
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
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
        if (isGameOver) return;
        isGameOver = true;

        // 게임 멈춤
        Time.timeScale = 0f;

        // UI 표시
        blackBackground.gameObject.SetActive(true);
        gameOverPanel.SetActive(true);
        
        scoreText.text = score.ToString();
        goldText.text = "획득코인 : " + gold.ToString();

        if (audioSource != null && gameOverSound != null)
        {
            audioSource.PlayOneShot(gameOverSound);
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