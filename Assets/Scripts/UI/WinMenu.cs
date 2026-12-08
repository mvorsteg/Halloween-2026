using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WinMenu : MonoBehaviour
{
    public GameObject screen;
    public Image blackPanel;
    float fadeToBlackTime = 5f;

    void Awake()
    {
        screen.SetActive(false);
        blackPanel.color = new Color(blackPanel.color.r, blackPanel.color.g, blackPanel.color.b, 0f);;
    }

    public void Activate()
    {
        StartCoroutine(fadeToBlack());
    }

    IEnumerator fadeToBlack()
    {
        Car car = FindAnyObjectByType<Car>();
        AudioSource annoyingAudioSource = car.GetComponent<AudioSource>();
        float elapsedTime = 0f;
        Color colorOpaque = new Color(blackPanel.color.r, blackPanel.color.g, blackPanel.color.b, 1f);
        Color colorTransparent = new Color(blackPanel.color.r, blackPanel.color.g, blackPanel.color.b, 0f);
        float startingVol = annoyingAudioSource.volume;
        while (elapsedTime < fadeToBlackTime)
        {
            elapsedTime += Time.deltaTime;
            blackPanel.color = Color.Lerp(colorTransparent, colorOpaque, elapsedTime / fadeToBlackTime);
            annoyingAudioSource.volume = Mathf.Lerp(startingVol, 0, elapsedTime / fadeToBlackTime);
            yield return null;
        }
        blackPanel.color = colorOpaque;
        screen.SetActive(true);
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }
}