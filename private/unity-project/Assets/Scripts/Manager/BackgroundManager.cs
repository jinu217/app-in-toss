using System;
using UnityEngine;
using System.Collections.Generic;

public class BackgroundManager : Singleton<BackgroundManager>
{
    override protected bool useDontDestroyOnLoad
    {
        get { return false; }
    }

    [Header("배경 전환")]
    [SerializeField] private SpriteRenderer backgroundRenderer;
    [SerializeField] private List<Sprite> backgroundSprites = new();
    //[SerializeField] private float backgroundSwapInterval = 0.5f;
    [SerializeField] private int backgroundSpriteIndex;
    [SerializeField] private float backgroundSwapTimer;


    [SerializeField] private SpriteRenderer speedEffectRenderer;
    [SerializeField] private List<Sprite> speedEffectSprites = new();
    [SerializeField] private int speedEffectSpriteIndex;


    private bool BMisHolding = false;

    private void Start()
    {
        if (backgroundRenderer != null && backgroundSprites.Count > 0)
        {
            backgroundSpriteIndex = 0;
            backgroundRenderer.sprite = backgroundSprites[backgroundSpriteIndex];
            speedEffectSpriteIndex = 0;
            speedEffectRenderer.sprite = speedEffectSprites[speedEffectSpriteIndex];
        }
    }

    private bool isOverheated = false;

    public void SetOverheat(bool value)
    {
        isOverheated = value;

        if (isOverheated)
        {
            // 오버히트 시작 → 이펙트 모두 OFF
            speedEffectRenderer.gameObject.SetActive(false);
        }
    }


    public void UpdateBackgroundState(bool isHolding)//tree가 쓰러질 때와 체인쏘가 홀딩이 아닐때 호출
    {

        if (isOverheated) 
        {
            speedEffectRenderer.gameObject.SetActive(false);
            return;
        }

        BMisHolding = isHolding;//트리가 쓰러진 상태고, 체인쏘가 홀딩인 상태면 true, 홀딩이 아니면 false
        //=>즉 true이면 계속 speedEffect가 전환됨. true로 바뀔때만 길 배경화면이 움직이는거고.

        if (backgroundRenderer == null || backgroundSprites.Count == 0)
        {
            return;
        }

        if (!isHolding)
        {
            //backgroundSwapTimer = 0f;//타이머 필요없이 tree가 쓰러질 때 바로 다음 배경으로 전환됨.
            speedEffectRenderer.gameObject.SetActive(false);
            return;
        }

        //backgroundSwapTimer += Time.deltaTime;
        //if (backgroundSwapTimer < backgroundSwapInterval)
        //{
        //    return;
        //}
        speedEffectRenderer.gameObject.SetActive(true);//홀딩이 아닌 상황에서는 이 코드가 실행될 수 없음.
        //backgroundSwapTimer = 0f;
        backgroundSpriteIndex = (backgroundSpriteIndex + 1) % backgroundSprites.Count;
        backgroundRenderer.sprite = backgroundSprites[backgroundSpriteIndex];
        //speedEffectSpriteIndex = (speedEffectSpriteIndex + 1) % speedEffectSprites.Count;
        //speedEffectRenderer.sprite = speedEffectSprites[speedEffectSpriteIndex];
    }

    void FixedUpdate()
    {
        if (isOverheated) return;
        if (!BMisHolding)//어짜피 비활성화 상태로 관리할 수 있지만, 효율을 위함
        {
            return;
        }
        speedEffectSpriteIndex = (speedEffectSpriteIndex + 1) % speedEffectSprites.Count;
        speedEffectRenderer.sprite = speedEffectSprites[speedEffectSpriteIndex];
    }
}
