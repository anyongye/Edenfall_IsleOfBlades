
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class SettingsUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;

    [Header("Sliders")]
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Percentage Labels")]
    public TMP_Text musicValueText;
    public TMP_Text sfxValueText;

    private const float DefaultMusicVolume = 0.35f;
    private const float DefaultSFXVolume = 0.65f;

    void Start()
    {
        settingsPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayUIClick();
        }

        float musicVolume = PlayerPrefs.GetFloat(
            "MusicVolume",
            DefaultMusicVolume
        );

        float sfxVolume = PlayerPrefs.GetFloat(
            "SFXVolume",
            DefaultSFXVolume
        );

        musicSlider.SetValueWithoutNotify(
            musicVolume
        );

        sfxSlider.SetValueWithoutNotify(
            sfxVolume
        );

        UpdateMusicLabel(musicVolume);
        UpdateSFXLabel(sfxVolume);

        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
        }

        settingsPanel.SetActive(true);
    }

    public void OnMusicVolumeChanged(float value)
    {
        value = Mathf.Clamp01(value);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(
                value
            );
        }

        PlayerPrefs.SetFloat(
            "MusicVolume",
            value
        );

        UpdateMusicLabel(value);
    }

    public void OnSFXVolumeChanged(float value)
    {
        value = Mathf.Clamp01(value);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXVolume(
                value
            );
        }

        PlayerPrefs.SetFloat(
            "SFXVolume",
            value
        );

        UpdateSFXLabel(value);
    }

    void UpdateMusicLabel(float value)
    {
        if (musicValueText != null)
        {
            musicValueText.text =
                Mathf.RoundToInt(value * 100f)
                + "%";
        }
    }

    void UpdateSFXLabel(float value)
    {
        if (sfxValueText != null)
        {
            sfxValueText.text =
                Mathf.RoundToInt(value * 100f)
                + "%";
        }
    }

    public void CloseSettings()
    {
        PlayerPrefs.Save();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayUIClick();
        }

        settingsPanel.SetActive(false);

        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            PlayerPrefs.Save();
        }
    }

    void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}
