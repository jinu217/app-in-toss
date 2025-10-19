using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

[System.Serializable]
public struct SkinData
{
    public int skinType;
    public Sprite skinSprite;
}
public class SkinManager : Singleton<SkinManager>
{
    override protected bool useDontDestroyOnLoad
    {
        get { return false; }
    }

    [SerializeField] List<SkinData> skinDataList;
    //버튼 리스트
    [SerializeField] List<Button> skinButtonList;

    [SerializeField] int currentSkin = 0;

    void Awake()
    {
        for (int i = 0; i < skinButtonList.Count; i++)
        {
            int index = i; // 로컬 복사본 생성
            skinButtonList[i].GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() =>
            {
                SetCurrentSkin(index);
            });
        }
    }

    void Start()
    {
        RefreshSkinButtons();
    }

    public void RefreshSkinButtons()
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
        }
    }

    public Sprite GetCurrentSkin()
    {
        return skinDataList.FirstOrDefault(skin => skin.skinType == currentSkin).skinSprite;
    }

    public void SetCurrentSkin(int skinName)
    {
        currentSkin = skinName;
        //임시로 간단하게 입력과 동시에 게임매니저에 전달
        GameManager.Instance.SetCurrentSkin(GetCurrentSkin());
    }
}
