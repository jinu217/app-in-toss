using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

[DisallowMultipleComponent]
public class UIPanelSmoothPop : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void GameNotice_Show();
#endif

    [Header("Target (없으면 자기 RectTransform)")]
    [SerializeField] private RectTransform target;

    [Header("Scale Settings")]
    [SerializeField] private float fromScale = 0f;
    [SerializeField] private float toScale = 1.5f;
    [SerializeField] private float duration = 1.0f;
    [SerializeField] private bool unscaledTime = true;

    [Header("Auto Hide Settings")]
    [SerializeField] private float staySeconds = 3.0f;
    [SerializeField] private float fadeOutDuration = 0.8f;

    [Header("Render Options")]
    [SerializeField] private bool bringToFront = true;

    private CanvasGroup canvasGroup;        
    private CanvasGroup parentCanvasGroup;  
    private Coroutine flow;

    private static HashSet<string> shownPanels = new();

    private void Awake()
    {
        if (target == null)
            target = transform as RectTransform;

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (transform.parent != null)
        {
            parentCanvasGroup = transform.parent.GetComponent<CanvasGroup>();
            if (parentCanvasGroup == null)
                parentCanvasGroup = transform.parent.gameObject.AddComponent<CanvasGroup>();
        }
    }

    private void Start()
    {
        string panelName = transform.parent ? transform.parent.name : gameObject.name;

        if (shownPanels.Contains(panelName))
        {
            if (transform.parent != null)
                transform.parent.gameObject.SetActive(false);
            gameObject.SetActive(false);
            return;
        }

        shownPanels.Add(panelName);

        if (flow != null)
            StopCoroutine(flow);

        flow = StartCoroutine(MainFlow());
    }

    private void OnDisable()
    {
        if (flow != null)
        {
            StopCoroutine(flow);
            flow = null;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        GameNotice_Show();
#endif
    }

    private IEnumerator MainFlow()
    {
        if (bringToFront)
            transform.SetAsLastSibling();

        target.localScale = Vector3.one * fromScale;
        canvasGroup.alpha = 1f;
        if (parentCanvasGroup != null)
            parentCanvasGroup.alpha = 1f;

        yield return PlaySmoothScaleUp();

        yield return new WaitForSecondsRealtime(staySeconds);

        yield return FadeOutBoth();

        gameObject.SetActive(false);
        if (transform.parent != null)
            transform.parent.gameObject.SetActive(false);
    }

    private IEnumerator PlaySmoothScaleUp()
    {
        float t = 0f;
        Vector3 currentScale = Vector3.one * fromScale;
        Vector3 velocity = Vector3.zero;

        while (t < duration)
        {
            t += unscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            float deltaTime = unscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;

            currentScale = Vector3.SmoothDamp(currentScale, Vector3.one * toScale, ref velocity, duration / 3f, Mathf.Infinity, deltaTime);
            target.localScale = currentScale;

            yield return null;
        }

        target.localScale = Vector3.one * toScale;
    }

    private IEnumerator FadeOutBoth()
    {
        float t = 0f;
        float startAlpha = canvasGroup.alpha;
        float parentStartAlpha = parentCanvasGroup ? parentCanvasGroup.alpha : 1f;

        while (t < fadeOutDuration)
        {
            t += unscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            float p = Mathf.Clamp01(t / fadeOutDuration);

            float eased = 1f - Mathf.Pow(1f - p, 3f);

            float newAlpha = Mathf.Lerp(startAlpha, 0f, eased);
            canvasGroup.alpha = newAlpha;
            if (parentCanvasGroup != null)
                parentCanvasGroup.alpha = Mathf.Lerp(parentStartAlpha, 0f, eased);

            yield return null;
        }

        canvasGroup.alpha = 0f;
        if (parentCanvasGroup != null)
            parentCanvasGroup.alpha = 0f;
    }
}
