using System.Collections.Generic;
//using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UIElements;

public class IdleBackGroundMoving : MonoBehaviour
{
    [SerializeField] private List<Sprite> backgrounds;
    [SerializeField] private float switchInterval = 1f;
    [SerializeField] int currentIndex = 0;
    private UnityEngine.UI.Image imageComponent;
    float timeElapsed = 0;

    void Start()
    {
        imageComponent = GetComponent<UnityEngine.UI.Image>();
    }
    void Update()
    {

        if (backgrounds.Count == 0) return;


        timeElapsed += Time.deltaTime;
        if(timeElapsed >= switchInterval)
        {
            currentIndex = (currentIndex + 1) % backgrounds.Count;
            timeElapsed = 0f;
        }

        imageComponent.sprite = backgrounds[currentIndex];
    }

    private void SwitchBackground()
    {
    }
}
