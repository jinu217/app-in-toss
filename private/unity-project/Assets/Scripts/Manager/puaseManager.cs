using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class puaseManager : MonoBehaviour
{
    [Header("버튼 설정")]
    public Button pauseButton;
    public GameObject pausePanel;
    public Button continueButton;
    public Button quitButton;
    public Button quitButton1;
    public Image darkBackground;

    [Header("사운드 설정")]
    public AudioSource audioSource;    // 공용 오디오 소스
    public AudioClip clickSound;       // 버튼 클릭 사운드

    void Start()
    {
        pauseButton.onClick.AddListener(() => PlayClickSoundAnd(PauseGame));
        continueButton.onClick.AddListener(() => PlayClickSoundAnd(ResumeGame));
        quitButton.onClick.AddListener(() => StartCoroutine(PlayClickAndQuit()));
        quitButton1.onClick.AddListener(() => StartCoroutine(PlayClickAndQuit()));
        darkBackground.gameObject.SetActive(false);
        pausePanel.SetActive(false);
    }

    // ✅ 일반 버튼 클릭 시 클릭 사운드 재생 후 즉시 함수 실행
    void PlayClickSoundAnd(System.Action action)
    {
        if (audioSource != null && clickSound != null)
            audioSource.PlayOneShot(clickSound);

        action?.Invoke();
    }

    // ✅ Quit 버튼은 클릭음이 끝난 후 씬 로드
    IEnumerator PlayClickAndQuit()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
            yield return new WaitForSecondsRealtime(clickSound.length);
        }

        Time.timeScale = 1f;
        //SceneManager.LoadScene("StartingScene");
        GameManager.Instance.LoadSceneAsyncWithDelay("StartingScene");
    }

    void TogglePause()
    {
        PauseGame();
    }

    void PauseGame()
    {
        if (ChainSaw_Move.Instance != null)
        ChainSaw_Move.Instance.StopChainsawSounds();
        
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        darkBackground.gameObject.SetActive(true);
    }

    void ResumeGame()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        darkBackground.gameObject.SetActive(false);
    }

    void QuitGame()
    {
        Time.timeScale = 1f;
        //SceneManager.LoadScene("StartingScene");
        GameManager.Instance.LoadSceneAsyncWithDelay("StartingScene");
    }
}
