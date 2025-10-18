using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class ChainsawAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("Target")]
    public Image targetImage;          // UI 이미지 (전기톱)

    [Header("Animation Frames")]
    public Sprite[] frames;            // 회전용 프레임들 (2장 이상)
    public float switchInterval = 0.08f; // 프레임 교체 속도 (초 단위)

    [Header("Scale Settings")]
    public float hoverScale = 1.05f;     // 마우스 올릴 때 크기
    public float clickScale = 1.15f;     // 클릭 시 커지는 크기
    public float scaleDuration = 0.15f;  // 클릭 확대/복귀 속도

    private bool isHovering = false;
    private Coroutine animCo;
    private Coroutine scaleCo;
    private Vector3 originalScale;

    void Start()
    {
        if (targetImage == null)
            targetImage = GetComponent<Image>();

        originalScale = targetImage.rectTransform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;

        // 회전 애니메이션 시작
        if (animCo == null && frames != null && frames.Length > 0)
            animCo = StartCoroutine(AnimateChainsaw());

        // 살짝 커지기
        if (scaleCo != null) StopCoroutine(scaleCo);
        scaleCo = StartCoroutine(ScaleTo(targetImage.rectTransform, originalScale * hoverScale, 0.15f));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;

        // 회전 정지
        if (animCo != null)
        {
            StopCoroutine(animCo);
            animCo = null;
        }

        // 첫 프레임으로 복귀
        if (frames != null && frames.Length > 0)
            targetImage.sprite = frames[0];

        // 크기 원복
        if (scaleCo != null) StopCoroutine(scaleCo);
        scaleCo = StartCoroutine(ScaleTo(targetImage.rectTransform, originalScale, 0.15f));
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (scaleCo != null) StopCoroutine(scaleCo);
        scaleCo = StartCoroutine(ClickScaleEffect());
    }

    private IEnumerator AnimateChainsaw()
    {
        int i = 0;
        while (isHovering)
        {
            targetImage.sprite = frames[i];
            i = (i + 1) % frames.Length;
            yield return new WaitForSecondsRealtime(switchInterval);
        }
    }

    private IEnumerator ClickScaleEffect()
    {
        RectTransform rt = targetImage.rectTransform;
        Vector3 targetUp = originalScale * clickScale;
        Vector3 targetDown = isHovering ? originalScale * hoverScale : originalScale;
        float time = 0f;

        // 커지기
        while (time < scaleDuration)
        {
            time += Time.unscaledDeltaTime;
            rt.localScale = Vector3.Lerp(rt.localScale, targetUp, time / scaleDuration);
            yield return null;
        }

        // 돌아오기
        time = 0f;
        while (time < scaleDuration)
        {
            time += Time.unscaledDeltaTime;
            rt.localScale = Vector3.Lerp(rt.localScale, targetDown, time / scaleDuration);
            yield return null;
        }

        rt.localScale = targetDown;
    }

    private IEnumerator ScaleTo(RectTransform rt, Vector3 targetScale, float duration)
    {
        Vector3 startScale = rt.localScale;
        float time = 0f;
        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            rt.localScale = Vector3.Lerp(startScale, targetScale, time / duration);
            yield return null;
        }
        rt.localScale = targetScale;
    }

    private void OnDisable()
    {
        isHovering = false;
        if (animCo != null)
        {
            StopCoroutine(animCo);
            animCo = null;
        }
        targetImage.rectTransform.localScale = originalScale;
    }
}
