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

private int lastBonusCount = 0;

void Update()
{
    if (!timerIsRun) return;

    if (time > 0)
    {
        // ★ 80부터 20 단위로 5초 추가
        if (Count >= 80)
        {
            // Count가 20 단위 & lastBonusCount와 다르면 보너스 지급
            if (Count % 20 == 0 && Count != lastBonusCount)
            {
                time += 5f;
                if (time > maxTime) time = maxTime;

                lastBonusCount = Count;

                DisplayTimeAdd(5);
                PlayFadeEffect();
            }
        }

        // 시간 감소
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
