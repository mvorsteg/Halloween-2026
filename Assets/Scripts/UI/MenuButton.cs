using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class MenuButton : MonoBehaviour
{
    private enum MenuButtonMode
    {
        Recolor,
        Glow
    }

    private TextMeshProUGUI tmp;
    private AudioSource audioSource;
    private static float nextAllowedPlayTime;   // used so buttons cannot play too close to each other
    private static TextMeshProUGUI selectedText;
    [SerializeField]
    private UnityEvent callback;

    [SerializeField]
    private MenuButtonMode mode; 
    [SerializeField]
    private AudioClip selectedSound;

    [SerializeField]
    private Color unselectedColor = Color.white, selectedColor = Color.blue, clickedColor = Color.green;

    [SerializeField]
    private float unselectedGlowAmount = 0.125f, selectedGlowAmount = 0.65f, clickedGlowAmount = 1.0f;

    private bool selected = false;
    private bool clicked = false;

    // Start is called before the first frame update
    private void Awake()
    {
        tmp = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        // audioSource = transform.GetComponent<AudioSource>();
        audioSource = GetComponentInParent<AudioSource>();
    }

    void OnDisable()
    {
        switch (mode)
        {
            case MenuButtonMode.Recolor:
                {
                    tmp.color = unselectedColor;
                }
                break;
            case MenuButtonMode.Glow:
                {
                    tmp.fontMaterial.SetFloat(ShaderUtilities.ID_GlowPower, unselectedGlowAmount);
                    tmp.UpdateMeshPadding();
                }
                break;
        }
    }

    public void ButtonEnter()
    {
        selected = true;
        if (!clicked)
        {
            
            switch (mode)
            {
                case MenuButtonMode.Recolor:
                    {
                        tmp.color = selectedColor;
                    }
                    break;
                case MenuButtonMode.Glow:
                    {
                        tmp.fontMaterial.SetFloat(ShaderUtilities.ID_GlowPower, selectedGlowAmount);
                        tmp.UpdateMeshPadding();
                    }
                    break;
            }
            PlaySound(selectedSound);
        }
    }

    public void ButtonExit()
    {
        selected = false;
        if (!clicked)
        {
            switch (mode)
            {
                case MenuButtonMode.Recolor:
                    {
                        tmp.color = unselectedColor;
                    }
                    break;
                case MenuButtonMode.Glow:
                    {
                        tmp.fontMaterial.SetFloat(ShaderUtilities.ID_GlowPower, unselectedGlowAmount);
                        tmp.UpdateMeshPadding();
                    }
                    break;
            }
        }
    }

    public void ButtonDown()
    {
        clicked = true;
        switch (mode)
        {
            case MenuButtonMode.Recolor:
                {
                    tmp.color = clickedColor;
                }
                break;
            case MenuButtonMode.Glow:
                {
                    tmp.fontMaterial.SetFloat(ShaderUtilities.ID_GlowPower, clickedGlowAmount);
                    tmp.UpdateMeshPadding();
                }
                break;
        }
    }

    public void ButtonUp()
    {
        clicked = false;
        switch (mode)
        {
            case MenuButtonMode.Recolor:
                {
                    if (selected)
                    {
                        tmp.color = selectedColor;
                    }
                    else
                    {
                        tmp.color = unselectedColor;
                    }
                    tmp.color = clickedColor;
                }
                break;
            case MenuButtonMode.Glow:
                {
                    if (selected)
                    {
                        tmp.fontMaterial.SetFloat(ShaderUtilities.ID_GlowPower, selectedGlowAmount);
                    }
                    else
                    {
                        tmp.fontMaterial.SetFloat(ShaderUtilities.ID_GlowPower, unselectedGlowAmount);
                    }
                    tmp.UpdateMeshPadding();
                }
                break;
        }
        if (selected && callback != null)
        {
            callback.Invoke();
        }
    }

    private void PlaySound(AudioClip sound)
    {
        if (selectedSound != null)
        {
            if (Time.unscaledTime >= nextAllowedPlayTime)
            {
                audioSource.PlayOneShot(sound);
                nextAllowedPlayTime = Time.unscaledTime + sound.length;
            }
        }
    }
}
