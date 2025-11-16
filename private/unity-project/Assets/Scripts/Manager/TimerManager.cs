using UnityEngine;
using TMPro;
using System.Collections;

public class TimerManager : MonoBehaviour
{
    public static TimerManager Instance;

    [Header("Timer Settings")]
    public float time = 60f;
    public bool timerIsRun = false;

    [Header("UI References")]
    public TextMeshProUGUI timerText;      // 01:00 표시
    public TextMeshProUGUI timerAdd;       // "+10" 표시
    public CanvasGroup timerAddGroup;      // 페이드용 CanvasGroup

    [Header("Fade Settings")]
    public float fadeDuration = 0.3f;
    public float stayDuration = 0.5f;

    private int Count = 0;
    private Coroutine fadeRoutine;

    void Awake()
    {
        // 싱글톤 중복 방지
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

        // 시작 시 +10 텍스트 숨기기
        if (timerAddGroup != null)
            timerAddGroup.alpha = 0f;
    }

    // 트리가 베일 때 Count 증가
    public void CountOnFelled()
    {
        Count++;
    }

    void Update()
    {
        if (!timerIsRun) return;

        if (time > 0)
        {
            // 20개 베었을 때
            if (Count >= 20)
            {
                time += 10;
                Count = 0;

                DisplayTimeAdd(10);
                PlayFadeEffect();
            }

            time -= Time.deltaTime;
            DisplayTime(time);
        }
        else
        {
            time = 0;
            timerIsRun = false;

            // 게임오버 매니저가 있다면 실행
            if (GameOverManager.Instance != null)
                GameOverManager.Instance.TriggerGameOver();
        }
    }

    // 메인 타이머 UI 표시
    void DisplayTime(float timeToDisplay)
    {
        timeToDisplay += 1;
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);

        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    // +10 텍스트 표시
    void DisplayTimeAdd(int timeToDisplay)
    {
        if (timerAdd != null)
            timerAdd.text = "+" + timeToDisplay.ToString();
    }

    // 페이드 애니메이션 시작
    void PlayFadeEffect()
    {
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeSequence());
    }

    // Fade In → 대기 → Fade Out
    IEnumerator FadeSequence()
    {
        yield return StartCoroutine(Fade(0f, 1f, fadeDuration));
        yield return new WaitForSeconds(stayDuration);
        yield return StartCoroutine(Fade(1f, 0f, fadeDuration));
    }

    // 일반적인 알파 보간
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
