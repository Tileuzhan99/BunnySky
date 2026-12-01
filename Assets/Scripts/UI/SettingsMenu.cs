using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    public Slider musicSlider;
    public Slider soundSlider;
    public TextMeshProUGUI effectsLabel;

    void OnEnable()
    {
        musicSlider.SetValueWithoutNotify(SaveSystem.Data.musicVolume);
        soundSlider.SetValueWithoutNotify(SaveSystem.Data.soundVolume);
        ShowEffects();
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
        ShowEffects();
        if (GameFeel.instance != null) GameFeel.instance.ApplyPostProcessing();
    }

    void ShowEffects()
    {
        if (SaveSystem.Data.effectsOn) effectsLabel.text = "EFFECTS: ON";
        else effectsLabel.text = "EFFECTS: OFF";
    }
}
