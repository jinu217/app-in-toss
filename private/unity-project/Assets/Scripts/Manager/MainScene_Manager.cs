using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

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

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip ChainsawButtonSound;  
    public AudioClip ClickButton;

    void Start()
    {
        coinAmount = GameManager.Instance.coin;
        highScore = GameManager.Instance.maxScore;
        isSoundOn = PlayerPrefs.GetInt("SoundOn", 1) == 1;

        startButton.onClick.AddListener(() => StartCoroutine(LoadSceneAfterSound("Game", ChainsawButtonSound)));
        storeButton.onClick.AddListener(() => StartCoroutine(LoadSceneAfterSound("StoreScene", ChainsawButtonSound)));
        soundButton.onClick.AddListener(() => { PlaySound(ClickButton); ToggleSound(); });

        UpdateCoinUI();
        UpdateSoundUI();
        EntireSoundToggle(isSoundOn);
        maxScoreText.text = "Best: " + highScore.ToString();
    }

    IEnumerator LoadSceneAfterSound(string sceneName, AudioClip clip)
    {
        if (isSoundOn && clip != null && audioSource != null)
        {
            Debug.Log("Playing sound before scene load: " + clip.name);
            audioSource.PlayOneShot(clip);
            yield return new WaitForSeconds(clip.length); // 🎧 소리 길이만큼 대기
        }
        //SceneManager.LoadScene(sceneName);
        GameManager.Instance.LoadSceneAsyncWithDelay(sceneName);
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
        EntireSoundToggle(isSoundOn);
        UpdateSoundUI();
    }
    
    void EntireSoundToggle(bool soundState)
    {
        if (!soundState)
        {
            AudioListener.volume = 0f;
        }
        else
        {
            AudioListener.volume = 1f;
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (isSoundOn && clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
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
