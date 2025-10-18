using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StoreSceneButtonManager : MonoBehaviour
{
    public Button HomeButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HomeButton.onClick.AddListener(GoToHome);
    }

    void GoToHome()
    {
        SceneManager.LoadScene("StartingScene");
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
