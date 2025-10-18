using UnityEngine;

public class SkinManager : MonoBehaviour
{
    [SerializeField] string currentSkin = "Default";

    public string GetCurrentSkin()
    {
        return currentSkin;
    }

    public void SetCurrentSkin(string skinName)
    {
        currentSkin = skinName;
    }
}
