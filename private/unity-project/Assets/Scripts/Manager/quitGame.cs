using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class quitGame : MonoBehaviour
{
    public Button quitGameButton;

    public AudioSource audioSource;
    public AudioClip ClickSound;

    void Start()
    {
        quitGameButton.onClick.AddListener(() => { PlaySound(ClickSound); ExitButton(); });
    }

    public void ExitButton()
    {
        Application.Quit();
        Debug.Log("게임 종료");
    }
    void PlaySound(AudioClip clip)
    {
        if (audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

}