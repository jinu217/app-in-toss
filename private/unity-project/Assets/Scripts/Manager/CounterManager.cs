using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CounterManager : MonoBehaviour
{
    public static CounterManager Instance;

    int count;

    public TextMeshProUGUI Score;

    void Start()
    {
        count = 0;
    }

    
    public void CounterAdd(int amount)
    {
        count += amount;
        Score.text = count.ToString();
    }
}