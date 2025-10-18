using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class puaseManager : MonoBehaviour
{
    public Button pauseButton;
    public GameObject pausePanel;
    public Button continueButton;
    //public Button quitButton;
    private bool isPaused = false;

   void Start()
    {
        pauseButton.onClick.AddListener(TogglePause);
        continueButton.onClick.AddListener(ResumeGame);
        // quitButton.onClick.AddListener(QuitGame);

        pausePanel.SetActive(false);
    }

    void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    void PauseGame()
    {
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        isPaused = true;
    }

    void ResumeGame()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        isPaused = false;
    }

    // void QuitGame()
    // {
    //     Time.timeScale = 1f;
    //     SceneManager.LoadScene("")
    // }
}
