using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MainScene_Manager : MonoBehaviour
{
    [Header("UI Components")]
    public Button startButton;
    public Button storeButton;
    public Button soundButton;
    public Image soundIcon;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI maxScoreText;
    public TextMeshProUGUI soundText;

    [Header("Sprites")]
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    [Header("Player Data")]
    public int coinAmount = 0;
    public int highScore = 0;
    private bool isSoundOn = true;

    void Start()
    {
        coinAmount = GameManager.Instance.coin;
        highScore = GameManager.Instance.maxScore;
        isSoundOn = PlayerPrefs.GetInt("SoundOn", 1) == 1;

        startButton.onClick.AddListener(GoToStartScene);
        storeButton.onClick.AddListener(GoToStoreScene);
        soundButton.onClick.AddListener(ToggleSound);

        UpdateCoinUI();
        UpdateSoundUI();
        maxScoreText.text = "Best: " + highScore.ToString();
    }

    void GoToStartScene()
    {
        SceneManager.LoadScene("Game");
    }

    void GoToStoreScene()
    {
        SceneManager.LoadScene("StoreScene");
    }

    public void AddCoin(int amount)
    {
        coinAmount += amount;
        PlayerPrefs.SetInt("Coin",coinAmount);
        UpdateCoinUI();
    }

    void ToggleSound()
    {
        isSoundOn = !isSoundOn;
        AudioListener.pause = !isSoundOn;
        PlayerPrefs.SetInt("SoundOn", isSoundOn ? 1 : 0);
        UpdateSoundUI();
    }

    void UpdateCoinUI()
    {
        coinText.text = coinAmount.ToString();
    }

    void UpdateSoundUI()
    {
        soundIcon.sprite = isSoundOn ? soundOnSprite : soundOffSprite;
    }
}
