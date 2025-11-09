using UnityEngine;

public class CoinPopupManager : MonoBehaviour
{
    public static CoinPopupManager Instance;
    public GameObject coinPopupPrefab;
    public Canvas popupCanvas; // Screen Space Canvas

    void Awake()
    {
        Instance = this;
    }

    public void ShowCoinPopup(int gold, Vector3 worldPos)
    {
        // 월드 → 화면 좌표 변환
        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);
        GameObject popup = Instantiate(coinPopupPrefab, popupCanvas.transform);
        popup.transform.position = screenPos;

        popup.GetComponent<CoinPopup>().Show(gold);
    }
}
