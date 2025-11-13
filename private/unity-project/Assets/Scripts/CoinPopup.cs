using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CoinPopup : MonoBehaviour
{
    [Header("UI References")]
    public Image coinImage;
    public TextMeshProUGUI goldText;

    [Header("Animation Settings")]
    public float moveUpDistance = 200f;
    public float duration = 0.7f;
    [Tooltip("시작할 때 좌우로 퍼지는 범위(px)")]
    public float horizontalSpread = 100f;

    private CanvasGroup canvasGroup;
    private Vector3 startPos;
    private Vector3 targetPos;
    private float timer = 0f;
    private bool isAnimating = false;

    void Awake()
    {
        // CanvasGroup 없으면 자동 추가
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        canvasGroup.alpha = 1f;
    }

    public void Show(int goldAmount)
    {
        goldText.text = $"+{goldAmount}";

        transform.SetAsFirstSibling();
        
        // 부모(캔버스 기준)에서 랜덤 좌우로 시작 위치 살짝 흩뿌리기
        Vector3 basePos = transform.localPosition;
        float randomX = Random.Range(-horizontalSpread, horizontalSpread);
        transform.localPosition = basePos + new Vector3(randomX, 0f, 0f);

        // 새로 지정된 위치 기준으로 위로 올라가기
        startPos = transform.localPosition;
        targetPos = startPos + Vector3.up * moveUpDistance;

        timer = 0f;
        canvasGroup.alpha = 1f;
        isAnimating = true;
    }

    void Update()
    {
        if (!isAnimating) return;

        timer += Time.deltaTime;
        float t = timer / duration;
        if (t > 1f) t = 1f;

        // 위로 이동 (Ease Out)
        float easedT = 1f - Mathf.Pow(1f - t, 2f);
        transform.localPosition = Vector3.Lerp(startPos, targetPos, easedT);

        // 페이드 아웃
        canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);

        // 끝나면 제거
        if (t >= 1f)
        {
            isAnimating = false;
            Destroy(gameObject);
        }
    }
}
