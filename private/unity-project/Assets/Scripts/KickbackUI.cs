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

    private void Reset()
    {
        target = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        if (target == null) target = transform as RectTransform;
        StartCoroutine(Play());
    }

    private IEnumerator Play()
    {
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
