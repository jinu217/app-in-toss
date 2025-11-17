using UnityEngine;

public class CoinPopupManager : MonoBehaviour
{
    public static CoinPopupManager Instance;

    [Header("Popup Settings")]
    public GameObject coinPopupPrefab;
    public Canvas popupCanvas; // Screen Space Canvas

    [Header("Sound Settings")]
    public AudioClip popupSound;        // mp3 or wav 파일
    private AudioSource audioSource;    // 자동 생성됨

    void Awake()
    {
        Instance = this;

        // 🔥 오디오 소스 자동 추가
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = 1.0f;  // 필요하면 조절 가능
    }

    public void ShowCoinPopup(int gold, Vector3 worldPos)
    {
        // 월드 -> 화면 좌표
        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);

        // 팝업 생성
        GameObject popup = Instantiate(coinPopupPrefab, popupCanvas.transform);
        popup.transform.position = screenPos;

        // 🔥 팝업 효과음 재생
        PlayPopupSound();

        // 팝업 애니메이션 실행
        popup.GetComponent<CoinPopup>().Show(gold);
    }

    private void PlayPopupSound()
    {
        if (popupSound != null)
        {
            audioSource.PlayOneShot(popupSound);
        }
        else
        {
            Debug.LogWarning("CoinPopupManager: popupSound가 설정되지 않음!");
        }
    }
}
