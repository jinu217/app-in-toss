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
    public TextMeshProUGUI scoreText;  // 점수 TMP 텍스트
    public AudioSource audioSource;
    public AudioClip gameOverSound;
    private bool isGameOver = false;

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
        // 시작 시 UI 비활성화
        gameOverPanel.SetActive(false);
        blackBackground.gameObject.SetActive(false);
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
        
        scoreText.text = "100";

        if (audioSource != null && gameOverSound != null)
        {
            audioSource.PlayOneShot(gameOverSound);
        }
    }
}