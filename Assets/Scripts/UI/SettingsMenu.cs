using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    public Slider musicSlider;
    public Slider soundSlider;
    public TextMeshProUGUI effectsLabel;
    public TextMeshProUGUI languageLabel;
    public TextMeshProUGUI poolingLabel;

    void OnEnable()
    {
        musicSlider.SetValueWithoutNotify(SaveSystem.Data.musicVolume);
        soundSlider.SetValueWithoutNotify(SaveSystem.Data.soundVolume);
        ShowLabels();
    }

    public void SetMusic(float value)
    {
        SaveSystem.Data.musicVolume = value;
        SoundManager.instance.SetVolume("MusicVolume", value);
        SaveSystem.Save();
    }

    public void SetSound(float value)
    {
        SaveSystem.Data.soundVolume = value;
        SoundManager.instance.SetVolume("SFXVolume", value);
        SaveSystem.Save();
    }

    public void ToggleEffects()
    {
        SaveSystem.Data.effectsOn = !SaveSystem.Data.effectsOn;
        SaveSystem.Save();
        ShowLabels();
        if (GameFeel.instance != null) GameFeel.instance.ApplyPostProcessing();
    }

    public void ChangeLanguage()
    {
        Localization.NextLanguage();
        ShowLabels();
    }

    public void TogglePooling()
    {
        Pool.usePooling = !Pool.usePooling;
        ShowLabels();
    }

    void ShowLabels()
    {
        if (SaveSystem.Data.effectsOn) effectsLabel.text = Localization.Get("effects_on");
        else effectsLabel.text = Localization.Get("effects_off");

        languageLabel.text = Localization.Get("language");

        if (Pool.usePooling) poolingLabel.text = Localization.Get("pooling_on");
        else poolingLabel.text = Localization.Get("pooling_off");
    }
}
