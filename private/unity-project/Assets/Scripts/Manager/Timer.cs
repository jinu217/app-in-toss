using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public float time = 60f;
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
                Debug.Log("타이머 종료");
                time = 0;
                timerIsRun = false;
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
