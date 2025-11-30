using UnityEngine;
using System.Collections;

public class GameStartUI : MonoBehaviour
{
    public GameObject startPanel;      

    [Header("펄싱 설정")]
    public float pulseSpeed = 4f;      
    public float pulseAmount = 0.1f;  

    private bool closed = false;
    private Vector3 baseScale;

    void Start()
    {
        if (startPanel != null)
            baseScale = startPanel.transform.localScale;
        else
            baseScale = Vector3.one;

        StartCoroutine(ShowAndDisappear());
    }

    IEnumerator ShowAndDisappear()
    {
        startPanel.SetActive(true);
        float timer = 0f;

        while (timer < 3f && !closed)
        {
            timer += Time.deltaTime;

            float pulse = 1f + Mathf.Sin(timer * pulseSpeed) * pulseAmount;
            startPanel.transform.localScale = baseScale * pulse;
            yield return null;
        }

        HidePanel();
    }

    void HidePanel()
    {
        if (closed) return;
        closed = true;

        startPanel.transform.localScale = baseScale;
        startPanel.SetActive(false);
    }
}
