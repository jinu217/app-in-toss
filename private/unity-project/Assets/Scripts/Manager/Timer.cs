using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public float time = 0.1f;
    public bool timerIsRun = false;
    public TextMeshProUGUI timerText;

    void Start()
    {
        timerIsRun = true;
    }

    void Update()
    {
        if (timerIsRun)
        {
            
            if (time > 0)
            {
                time -= Time.deltaTime;
                DisplayTime(time);
            }
            else
            {
                time = 0;
                timerIsRun = false;

                if (GameOverManager.Instance != null)
                    GameOverManager.Instance.TriggerGameOver();
            }
        }
    }

    void DisplayTime(float timeToDisplay)
    {
        timeToDisplay += 1;
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
