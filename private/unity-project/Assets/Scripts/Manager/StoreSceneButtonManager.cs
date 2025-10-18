using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StoreSceneButtonManager : MonoBehaviour
{
    public Button HomeButton;
    public Button OverHeatingUpgrade;
    public Button KickBack;
    public Button Power;
    public Button AttackSpeed;

    void Start()
    {
        HomeButton.onClick.AddListener(GoToHome);
        OverHeatingUpgrade.onClick.AddListener(OverHeatingUp);
        KickBack.onClick.AddListener(KickBackUp);
        Power.onClick.AddListener(PowerUp);
        AttackSpeed.onClick.AddListener(SpeedUp);

        
    }

    void GoToHome()
    {
        SceneManager.LoadScene("StartingScene");
    }

    void OverHeatingUp()
    {

    }

    void KickBackUp()
    {

    }

    void PowerUp()
    {

    }

    void SpeedUp()
    {
        
    }

    void Update()
    {
        
    }
}
