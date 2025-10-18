using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public struct SkinData
{
    public SkinType skinType;
    public Sprite skinSprite;
}
[System.Serializable]
 public enum SkinType//임시로 15개
{
    Default,
    Ninja,
    Pirate,
    Robot,
    Alien,
    Knight,
    Samurai,
    Cowboy,
    Vampire,
    Zombie,
    Fairy,
    Wizard,
}
public class SkinManager : MonoBehaviour
{
    
    [SerializeField] List<SkinData> skinDataList;

   
    [SerializeField] SkinType currentSkin = SkinType.Default;



    public Sprite GetCurrentSkin()
    {
        return skinDataList.FirstOrDefault(skin => skin.skinType == currentSkin).skinSprite;
    }

    public void SetCurrentSkin(int skinName)
    {
        currentSkin = (SkinType)skinName;
        //임시로 간단하게 입력과 동시에 게임매니저에 전달
        GameManager.Instance.SetCurrentSkin(GetCurrentSkin());
    }
}
