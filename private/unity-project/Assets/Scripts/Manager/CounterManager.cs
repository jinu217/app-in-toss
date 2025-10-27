using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CounterManager : Singleton<CounterManager>
{
    override protected bool useDontDestroyOnLoad
    {
        get { return false; }
    }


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