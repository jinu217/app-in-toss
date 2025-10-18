using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StoreSceneButtonManager : MonoBehaviour
{
    public Button HomeButton;
    void Start()
    {
        HomeButton.onClick.AddListener(GoToHome);
    }

    void GoToHome()
    {
        SceneManager.LoadScene("StartingScene");
    }

    void Update()
    {
        
    }
}
