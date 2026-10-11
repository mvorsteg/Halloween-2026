using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField]
    private Slider masterVolSlider, sfxVolSlider, musicVolSlider;
    [SerializeField]
    private AudioMixer mixer;

    /// <summary>
    /// Awake is called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    {
        masterVolSlider.value = PlayerPrefs.GetFloat(PlayerPrefsKeys.MASTER_VOL, 1f);
        sfxVolSlider.value = PlayerPrefs.GetFloat(PlayerPrefsKeys.SOUNDS_VOL, 1f);
        musicVolSlider.value = PlayerPrefs.GetFloat(PlayerPrefsKeys.MUSIC_VOL, 1f);
    }

    void Start()
    {
        mixer.SetFloat("masterVol", PlayerPrefs.GetFloat(PlayerPrefsKeys.MASTER_VOL, SldierValToDB(1f)));
        mixer.SetFloat("sfxVol", PlayerPrefs.GetFloat(PlayerPrefsKeys.SOUNDS_VOL, SldierValToDB(1f)));
        mixer.SetFloat("musicVol", PlayerPrefs.GetFloat(PlayerPrefsKeys.MUSIC_VOL, SldierValToDB(1f)));
    }

    public void OnMasterVolChanged()
    {
        PlayerPrefs.SetFloat(PlayerPrefsKeys.MASTER_VOL, masterVolSlider.value);
        mixer.SetFloat("masterVol", SldierValToDB(masterVolSlider.value));
    }

    public void OnSFXVolChanged()
    {
        PlayerPrefs.SetFloat(PlayerPrefsKeys.SOUNDS_VOL, sfxVolSlider.value);
        mixer.SetFloat("sfxVol", SldierValToDB(sfxVolSlider.value));
    }

    public void OnMusicVolChanged()
    {
        PlayerPrefs.SetFloat(PlayerPrefsKeys.MUSIC_VOL, musicVolSlider.value);
        mixer.SetFloat("musicVol", SldierValToDB(musicVolSlider.value));
    }

    private float SldierValToDB(float val)
    {
        return Mathf.Log10(val) * 20f;
    }
}