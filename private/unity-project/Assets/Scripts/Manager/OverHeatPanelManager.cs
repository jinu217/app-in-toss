using UnityEngine;
using System.Collections;

public class OverHeatPanelManager : MonoBehaviour
{
    public static OverHeatPanelManager Instance;
    public CanvasGroup canvasGroup;
    public float fadeDuration = 1f;
    public float stayDuration = 0.5f;

    private Coroutine fadeCoroutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }
    }
    public void StartLoop()
    {
        if (fadeCoroutine != null) return;
        fadeCoroutine = StartCoroutine(FadeLoop());
    }
    public void StopLoop()
{
    if (fadeCoroutine != null)
    {
        StopCoroutine(fadeCoroutine);
        fadeCoroutine = null;
    }
    StopAllCoroutines();
    
    if (canvasGroup != null)
        canvasGroup.alpha = 0f;
}

    private IEnumerator FadeLoop()
    {
        while (true)
        {
            yield return StartCoroutine(Fade(0f, 1f));
            yield return new WaitForSeconds(stayDuration);

            yield return StartCoroutine(Fade(1f, 0f));
            yield return new WaitForSeconds(stayDuration);
        }
    }

    private IEnumerator Fade(float start, float end)
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(start, end, elapsed / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = end;
    }
}