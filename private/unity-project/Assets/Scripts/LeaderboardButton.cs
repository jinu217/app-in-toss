using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardButton : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void Leaderboard_Open();
#endif

    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OpenLeaderboard);
        }
    }

    public void OpenLeaderboard()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Leaderboard_Open();
#else
        Debug.Log("[Leaderboard] Would open leaderboard");
#endif
    }
}
