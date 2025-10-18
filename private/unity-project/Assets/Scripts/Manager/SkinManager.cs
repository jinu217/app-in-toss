using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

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
    //버튼 리스트
    [SerializeField] List<Button> skinButtonList;

    [SerializeField] SkinType currentSkin = SkinType.Default;

    void Awake()
    {
        for (int i = 0; i < skinButtonList.Count; i++)
        {
            if (GameManager.Instance.damageLevel / 5 < i)
            {
                skinButtonList[i].interactable = false;
                continue;
            }
            else
            {
                skinButtonList[i].interactable = true;
            }
            int index = i; // 로컬 복사본 생성
            skinButtonList[i].GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() =>
            {
                SetCurrentSkin(index);
            });
        }
    }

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
