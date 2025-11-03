using UnityEngine;
using UnityEngine.UI;

public class VibratorButton : MonoBehaviour
{
    public Button vibrationButton;
    public Image vibrationIcon;

    public Sprite vibrationOn;
    public Sprite vibrationOff;

    public static bool isvibrationOn;

    void Start()
    {
        isvibrationOn = true;

        vibrationButton.onClick.AddListener(ToggleVibration);
    }

    void ToggleVibration()
    {
        isvibrationOn = !isvibrationOn;

        UpdateVibrationUI();

        if (isvibrationOn)
        {
            Haptics.Generate("tickWeak");
        }
    }

    void UpdateVibrationUI()
    {
        if (vibrationIcon != null)
        {
            vibrationIcon.sprite = isvibrationOn ? vibrationOn : vibrationOff;
        }
    }
}
