using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class TimerManager : MonoBehaviour
{
    public static TimerManager Instance;

    [Header("Timer Settings")]
    public float time = 60f;
    public float maxTime = 60f;
    public bool timerIsRun = false;

    [Header("UI References")]
    public Image timeGauge;   
    public TextMeshProUGUI timerAdd;  
    public CanvasGroup timerAddGroup;  

    [Header("Fade Settings")]
    public float fadeDuration = 0.3f;
    public float stayDuration = 0.5f;

    private int Count = 0;
    private Coroutine fadeRoutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
    }

    void Start()
    {
        timerIsRun = true;

        if (timerAddGroup != null)
            timerAddGroup.alpha = 0f;

        if (timeGauge != null)
            timeGauge.fillAmount = 1f;
    }

    public void CountOnFelled()
    {
        Count++;
    }

    void Update()
    {
        if (!timerIsRun) return;

        if (time > 0)
        {
            if (Count >= 20)
            {
                time += 10;
                if (time > maxTime) time = maxTime;

                Count = 0;

                DisplayTimeAdd(10);
                PlayFadeEffect();
            }

            time -= Time.deltaTime;
            UpdateGauge();
        }
        else
        {
            time = 0;
            timerIsRun = false;

            if (GameOverManager.Instance != null)
                GameOverManager.Instance.TriggerGameOver();
        }
    }

    void UpdateGauge()
    {
        if (timeGauge != null)
            timeGauge.fillAmount = time / maxTime;
    }

    void DisplayTimeAdd(int timeToDisplay)
    {
        if (timerAdd != null)
            timerAdd.text = "+" + timeToDisplay.ToString();
    }

    void PlayFadeEffect()
    {
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeSequence());
    }

    IEnumerator FadeSequence()
    {
        yield return StartCoroutine(Fade(0f, 1f, fadeDuration));
        yield return new WaitForSeconds(stayDuration);
        yield return StartCoroutine(Fade(1f, 0f, fadeDuration));
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            if (timerAddGroup != null)
                timerAddGroup.alpha = Mathf.Lerp(from, to, t / duration);

            yield return null;
        }

        if (timerAddGroup != null)
            timerAddGroup.alpha = to;
    }
}
