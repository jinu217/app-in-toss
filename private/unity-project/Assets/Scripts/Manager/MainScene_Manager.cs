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
    public Button RulePanelButton;
    public Button noticeButton;
    public GameObject RulePanel;
    public Image soundIcon;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI maxScoreText;
    public TextMeshProUGUI soundText;

    private Coroutine ruleButtonPulseCoroutine;

    [Header("Sprites")]
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    [Header("Player Data")]
    //public int coinAmount = 0;
    //public int highScore = 0;
    private bool isSoundOn;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip ChainsawButtonSound;
    public AudioClip ClickButton;

    void Start()
    {
        Debug.Log("SoundOn: " + PlayerPrefs.GetInt("SoundOn", 1));
        //coinAmount = GameManager.Instance.coin;
        //highScore = GameManager.Instance.maxScore;
        isSoundOn = PlayerPrefs.GetInt("SoundOn", 1) == 1;
        noticeButton.onClick.AddListener(() => GameManager.Instance.ShowGameNotice());
        startButton.onClick.AddListener(() => StartCoroutine(LoadSceneAfterSound("Game", ChainsawButtonSound)));
        storeButton.onClick.AddListener(() => StartCoroutine(LoadSceneAfterSound("StoreScene", ChainsawButtonSound)));
        soundButton.onClick.AddListener(() => { PlaySound(ClickButton); ToggleSound(); });
        if (RulePanelButton != null)
            RulePanelButton.onClick.AddListener(opneRulePanel);

        if (RulePanelButton != null)
        {
            ruleButtonPulseCoroutine = StartCoroutine(PulseButton(RulePanelButton.transform, 1.1f, 0.99f, 1f));
        }

        if (RulePanel != null)
            RulePanel.SetActive(false);
        UpdateCoinUI();
        UpdateSoundUI();

        EntireSoundToggle(isSoundOn);
        maxScoreText.text = GameManager.Instance.maxScore.ToString();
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


    void ToggleSound()
    {
        isSoundOn = PlayerPrefs.GetInt("SoundOn", 1) == 1;
        isSoundOn = !isSoundOn;
        Debug.Log("Toggling sound. isSoundOn: " + isSoundOn);
        AudioListener.pause = !isSoundOn;
        PlayerPrefs.SetInt("SoundOn", isSoundOn ? 1 : 0);
        BGMManager.Instance.PlayBGMForScene(SceneManager.GetActiveScene().name);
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
        coinText.text = GameManager.Instance.coin.ToString();
    }

    void UpdateSoundUI()
    {
        soundIcon.sprite = isSoundOn ? soundOnSprite : soundOffSprite;
    }

    void opneRulePanel()
    {
        if (audioSource != null && ClickButton != null)
            audioSource.PlayOneShot(ClickButton);

        if (RulePanel != null)
            RulePanel.SetActive(true);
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
