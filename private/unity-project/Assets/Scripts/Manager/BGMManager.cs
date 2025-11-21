using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance;
    public AudioSource audioSource;
    public AudioClip mainBGM;
    public AudioClip gameBGM;
    [Range(0f, 1f)] public float volume = 0.6f;
    [Range(0f, 2f)] public float fadeTime = 0.5f;

    private string currentScene = "";
    private AudioClip currentClip = null;
    private float volumeBeforeMute = 0f;
    private bool isMuted = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.volume = volume;
    }

    private void Start()
    {
        if (PlayerPrefs.GetInt("", 1) == 0)
        {
            //SetVolume(0f);
        }
        SceneManager.sceneLoaded += OnSceneLoaded;
        StartCoroutine(DelayedInit());
    }
    
    public void BGStart()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        StartCoroutine(DelayedInit());
    }

    public IEnumerator DelayedInit()
    {
        yield return null;
        PlayBGMForScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(PlayBGM_Delayed(scene.name));
    }

    private IEnumerator PlayBGM_Delayed(string sceneName)
    {
        yield return null;
        PlayBGMForScene(sceneName);
    }

    public void PlayBGMForScene(string sceneName)
    {
        if (sceneName == currentScene) return;
        currentScene = sceneName;

        AudioClip nextClip = null;
        if (sceneName == "StartingScene" || sceneName == "StoreScene" || sceneName == "Store")
        {
            nextClip = mainBGM;
        }
        else if (sceneName == "Game")
        {
            nextClip = gameBGM;
        }

        if (nextClip == null)
        {
            StopBGM();
            return;
        }

        if (currentClip == nextClip) return;
        StartCoroutine(FadeAndSwitchBGM(nextClip));
    }

    private IEnumerator FadeAndSwitchBGM(AudioClip newClip)
    {
        float startVolume = audioSource.volume;
        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            audioSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeTime);
            yield return null;
        }

        audioSource.clip = newClip;
        currentClip = newClip;
        audioSource.Play();

        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            audioSource.volume = Mathf.Lerp(0f, volume, t / fadeTime);
            yield return null;
        }

        audioSource.volume = volume;
    }

    public void StopBGM()
    {
        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();
    }

    public void SetVolume(float value)
    {
        volume = Mathf.Clamp01(value);
        if (audioSource != null && !isMuted)
        {
            audioSource.volume = volume;
        }
    }

    // Methods for background audio control
    public void MuteAudio()
    {
        if (audioSource != null && !isMuted)
        {
            volumeBeforeMute = audioSource.volume;
            audioSource.volume = 0f;
            isMuted = true;
        }
    }

    public void UnmuteAudio()
    {
        if (audioSource != null && isMuted)
        {
            // Restore to the volume field (which may have been updated while muted)
            audioSource.volume = volume;
            isMuted = false;
        }
    }
}
