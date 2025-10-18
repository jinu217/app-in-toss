using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class puaseManager : MonoBehaviour
{
    public Button pauseButton;
    public GameObject pausePanel;
    public Button continueButton;
    public Button quitButton;
    public Image darkBackground;

   void Start()
    {
        pauseButton.onClick.AddListener(TogglePause);
        continueButton.onClick.AddListener(ResumeGame);
        quitButton.onClick.AddListener(QuitGame);
        darkBackground.gameObject.SetActive(false);
        pausePanel.SetActive(false);
    }

    void TogglePause()
    {
        PauseGame();
        
    }

    void PauseGame()
    {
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
        SceneManager.LoadScene("StartingScene");
    }
}
