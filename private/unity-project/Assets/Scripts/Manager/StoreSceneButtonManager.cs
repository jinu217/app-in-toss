using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class StoreSceneButtonManager : MonoBehaviour
{
    public Button HomeButton;
    public Button OverHeatingUpgrade;
    public Button KickBack;
    public Button Power;
    public Button AttackSpeed;

     public TextMeshProUGUI OverHeatLevelText;
    public TextMeshProUGUI PowerLevelText;
    public TextMeshProUGUI KickBackLevelText;
    public TextMeshProUGUI AttackSpeedLevelText;

    public TextMeshProUGUI CoinText;

    public AudioSource audioSource;
    public AudioClip clickSound;

    void Start()
    {
        HomeButton.onClick.AddListener(() => StartCoroutine(GoToHomeWithSound()));
        //HomeButton.onClick.AddListener(() => {PlayClickSound();GoToHome();});
        //HomeButton.onClick.AddListener(GoToHome);
        OverHeatingUpgrade.onClick.AddListener(() => {PlayClickSound();OverHeatingUp();});
        KickBack.onClick.AddListener(() => {PlayClickSound();KickBackUp();});
        Power.onClick.AddListener(() => {PlayClickSound();PowerUp();});
        AttackSpeed.onClick.AddListener(() => {PlayClickSound();SpeedUp();});
        CoinUpdate();
        UpdateUpgradeButtonText(OverHeatingUpgrade, overheatUpgradeCostTable, GameManager.Instance.overHeatLevel);
        UpdateUpgradeButtonText(KickBack, kickbackUpgradeCostTable, GameManager.Instance.kickbackLevel);
        UpdateUpgradeButtonText(Power, powerUpgradeCostTable, GameManager.Instance.damageLevel);
        UpdateUpgradeButtonText(AttackSpeed, speedUpgradeCostTable, GameManager.Instance.attackSpeedLevel);

        ReloadTexts();
        SkinManager.Instance.RefreshSkinButtons();

    }
    
    void PlayClickSound()
    {
        if (audioSource != null && clickSound != null)
            audioSource.PlayOneShot(clickSound);
    }

    void CoinUpdate()
    {
        CoinText.text = GameManager.Instance.coin.ToString();
    }

    IEnumerator GoToHomeWithSound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
            yield return new WaitForSeconds(clickSound.length - 0.05f);
        }

        //SceneManager.LoadScene("StartingScene");
        GameManager.Instance.LoadSceneAsyncWithDelay("StartingScene");
    }   

    // void GoToHome()
    // {
    //     SceneManager.LoadScene("StartingScene");
    // }

        // OverHeat 강화 비용 매핑 배열
    private static readonly int[] overheatUpgradeCostTable = new int[]
    {
        100, 150, 200, 250, 300, 350, 400, 450, 500, 600,
        700, 800, 900, 1000, 1100, 1200, 1300, 1400, 1500, 1600,
        1700, 1800, 1900, 2000, 2100, 2200, 2300, 2400, 2500, 2600,
        2700, 2800, 2900, 3000, 3200, 3400, 3600, 3800, 4000, 4200,
        4400, 4600, 4800, 5000, 5200, 5400, 5600, 5800, 6000
    };
    void OverHeatingUp()
    {
        if (!GameManager.Instance.MinusCoin(overheatUpgradeCostTable[GameManager.Instance.overHeatLevel]))
        {
            Debug.Log("Not enough coins for OverHeat Upgrade.");
            return;
        }
        GameManager.Instance.enhanceOverHeatLevel();
        UpdateUpgradeButtonText(OverHeatingUpgrade, overheatUpgradeCostTable, GameManager.Instance.overHeatLevel);
        CoinUpdate();
        Debug.Log("OverHeat Level: " + GameManager.Instance.overHeatLevel);
    }


    // KickBack 강화 비용 매핑 배열
    private static readonly int[] kickbackUpgradeCostTable = new int[]
    {
        100, 120, 140, 160, 180, 200, 220, 240, 260, 280,
        300, 330, 360, 390, 420, 450, 480, 510, 540, 570,
        600, 650, 700, 750, 800, 850, 900, 950, 1000, 1050,
        1100, 1200, 1300, 1400, 1500, 1600, 1700, 1800, 1900, 2000,
        2200, 2300, 2400, 2500, 2700, 2900, 3100, 3300, 3500
    };
    void KickBackUp()
    {
        if (!GameManager.Instance.MinusCoin(kickbackUpgradeCostTable[GameManager.Instance.kickbackLevel]))
        {
            Debug.Log("Not enough coins for KickBack Upgrade.");
            return;
        }
        GameManager.Instance.enhanceKickbackLevel();
        UpdateUpgradeButtonText(KickBack, kickbackUpgradeCostTable, GameManager.Instance.kickbackLevel);
        CoinUpdate();
        Debug.Log("KickBack Level: " + GameManager.Instance.kickbackLevel);
    }


    // Power 강화 비용 매핑 배열
    private static readonly int[] powerUpgradeCostTable = new int[]
    {
        50, 100, 150, 200, 300, 400, 500, 650, 800, 1000,
        1200, 1400, 1600, 1800, 2000, 2300, 2600, 3000, 3400, 3800,
        4200, 4600, 5100, 5600, 6200, 6800, 7500, 8200, 9000, 9800,
        10700, 11700, 12800, 14000, 15300, 16700, 18200, 19800, 21500, 23300,
        25200, 27200, 29300, 31500, 33800, 36200, 38700, 41300, 44000, 47000
    };
    void PowerUp()
    {
        if (!GameManager.Instance.MinusCoin(powerUpgradeCostTable[GameManager.Instance.damageLevel]))
        {
            Debug.Log("Not enough coins for Power Upgrade.");
            return;
        }
        GameManager.Instance.enhanceDamageLevel();
        UpdateUpgradeButtonText(Power, powerUpgradeCostTable, GameManager.Instance.damageLevel);
        Debug.Log("Power Level: " + GameManager.Instance.damageLevel);
        SkinManager.Instance.RefreshSkinButtons();
        CoinUpdate();
    }


    // SpeedUp 강화 비용 매핑 배열
    private static readonly int[] speedUpgradeCostTable = new int[]
    {
        30000, 60000, 100000, 150000, 220000, 300000, 400000, 520000, 680000, 900000,
        1200000, 1600000, 2100000, 2700000, 3500000, 4500000, 5800000, 7400000, 9500000, 12000000
    };
    void SpeedUp()
    {
        if (!GameManager.Instance.MinusCoin(speedUpgradeCostTable[GameManager.Instance.attackSpeedLevel]))
        {
            Debug.Log("Not enough coins for Speed Upgrade.");
            return;
        }
        GameManager.Instance.enhanceAttackSpeedLevel();
        UpdateUpgradeButtonText(AttackSpeed, speedUpgradeCostTable, GameManager.Instance.attackSpeedLevel);
        Debug.Log("Attack Speed Level: " + GameManager.Instance.attackSpeedLevel);
        CoinUpdate();
    }

    // 버튼 텍스트 업데이트 함수
    void UpdateUpgradeButtonText(Button button, int[] costTable, int level)
    {
        if (button == null || costTable == null) return;
        if (level >= costTable.Length)
        {
            button.transform.GetChild(0).GetComponent<TMPro.TextMeshProUGUI>().text = "MAX";
            button.interactable = false;
            ReloadTexts();
            return;
        }
        int idx = Mathf.Clamp(level, 0, costTable.Length - 1);
        var textComp = button.transform.GetChild(0).GetComponent<TMPro.TextMeshProUGUI>();
        if (textComp != null)
            textComp.text = costTable[idx].ToString() + "G";

        ReloadTexts();
    }

    void ReloadTexts()
    {
        if (OverHeatLevelText != null)
        {
            OverHeatLevelText.text = "과열 방지";
            OverHeatLevelText.gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text
             = GameManager.Instance.overHeatLevel + "강 " + (GameManager.Instance.overhitBonus + 100) + "%";
        }
        if (KickBackLevelText != null)
        {
            KickBackLevelText.text = "킥백 방지";
            KickBackLevelText.gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text
             = GameManager.Instance.kickbackLevel + "강 " + (GameManager.Instance.kickbackBonus + 100) + "%";
        }
        if (PowerLevelText != null)
        {
            PowerLevelText.text = "전기톱 위력강화";
            PowerLevelText.gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text
             = GameManager.Instance.damageLevel + "강 " + (GameManager.Instance.damageBonus + 100) + "%";
        }
        if (AttackSpeedLevelText != null)
        {
            AttackSpeedLevelText.text = "공속 증가";
            AttackSpeedLevelText.gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text
             = GameManager.Instance.attackSpeedLevel + "강 " + (GameManager.Instance.attackSpeedBonus + 100) + "%";
        }
    }

}
