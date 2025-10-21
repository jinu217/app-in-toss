using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class KickbackUI : MonoBehaviour
{
    [Header("Target (없으면 자기 RectTransform)")]
    [SerializeField] private RectTransform target;

    [Header("Scale In Settings")]
    [SerializeField] private float fromScale = 0.1f;
    [SerializeField] private float toScale   = 1.5f;
    [SerializeField] private float duration  = 0.5f;
    [SerializeField] private bool  unscaledTime = true;

    [Header("Show Options")]
    [Tooltip("킥백 판정 후 표시까지 지연(초)")]
    [SerializeField] private float showDelay = 0.2f;
    [Tooltip("표시 후 자동으로 숨길 시간(초). 0이면 자동 숨김 없음")]
    [SerializeField] private float autoHideSeconds = 2.0f;
    [Tooltip("보일 때 Canvas 내 최상단으로 올릴지 여부")]
    [SerializeField] private bool bringToFront = true;

    private Coroutine flow;

    private void Reset()
    {
        target = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        if (target == null) target = transform as RectTransform;

        // ✅ 활성화되자마자 작은 상태로 고정 (렌더 전에 적용되어 '원본 크기'가 비치지 않음)
        if (target != null)
            target.localScale = Vector3.one * fromScale;

        // 활성화될 때마다 전체 플로우 수행
        if (flow != null) StopCoroutine(flow);
        flow = StartCoroutine(MainFlow());
    }

    private void OnDisable()
    {
        if (flow != null) { StopCoroutine(flow); flow = null; }
    }

    /// <summary>
    /// 외부에서 호출: 팝업을 표시한다. keepSeconds >= 0이면 자동숨김 시간을 덮어쓴다.
    /// </summary>
    public void Show(float keepSeconds = -1f)
    {
        if (keepSeconds >= 0f) autoHideSeconds = keepSeconds;

        // 이미 켜져 있더라도 애니메이션을 다시 시작하고 싶으면 재시동
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true); // OnEnable → MainFlow
        }
        else
        {
            if (flow != null) StopCoroutine(flow);
            flow = StartCoroutine(MainFlow());
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private IEnumerator MainFlow()
    {
        if (bringToFront) transform.SetAsLastSibling();

        // ✅ 지연 동안에도 항상 축소 상태 유지
        if (target != null)
            target.localScale = Vector3.one * fromScale;

        // 지연
        if (showDelay > 0f)
        {
            float d = 0f;
            while (d < showDelay)
            {
                d += unscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
                yield return null;
            }
        }

        // 스케일 인 연출
        yield return Play();

        // 자동 숨김
        if (autoHideSeconds > 0f)
        {
            float t = 0f;
            while (t < autoHideSeconds)
            {
                t += unscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
                yield return null;
            }
            gameObject.SetActive(false);
        }

        flow = null;
    }

    // ===== 스케일 인 애니메이션 =====
    private IEnumerator Play()
    {
        if (target == null) yield break;

        Vector3 start = Vector3.one * fromScale;
        Vector3 end   = Vector3.one * toScale;

        target.localScale = start;

        float t = 0f;
        while (t < duration)
        {
            t += unscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);

            float eased = EaseOutBack(p);
            target.localScale = Vector3.LerpUnclamped(start, end, eased);
            yield return null;
        }

        target.localScale = end;
    }

    private float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float t = x - 1f;
        return 1f + c3 * (t * t * t) + c1 * (t * t);
    }
}
