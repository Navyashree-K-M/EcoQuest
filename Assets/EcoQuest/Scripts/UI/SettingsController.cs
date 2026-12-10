
using UnityEngine;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    [Header("Settings UI")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider soundSlider;
    [SerializeField] private Toggle vibrationToggle;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource soundSource;

    private const string MusicKey = "MusicVolume";
    private const string SoundKey = "SoundVolume";
    private const string VibrationKey = "VibrationEnabled";

    private void Awake()
    {
        float music = PlayerPrefs.GetFloat(MusicKey, 0.7f);
        float sound = PlayerPrefs.GetFloat(SoundKey, 0.85f);
        bool vibration = PlayerPrefs.GetInt(VibrationKey, 1) == 1;

        musicSlider.SetValueWithoutNotify(music);
        soundSlider.SetValueWithoutNotify(sound);
        vibrationToggle.SetIsOnWithoutNotify(vibration);

        ApplyMusicVolume(music);
        ApplySoundVolume(sound);
    }

    public void OnMusicVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat(MusicKey, value);
        ApplyMusicVolume(value);
    }

    public void OnSoundVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat(SoundKey, value);
        ApplySoundVolume(value);
    }

    public void OnVibrationChanged(bool enabled)
    {
        PlayerPrefs.SetInt(VibrationKey, enabled ? 1 : 0);
    }

    private void ApplyMusicVolume(float value)
    {
        if (musicSource != null)
            musicSource.volume = value;
    }

    private void ApplySoundVolume(float value)
    {
        if (soundSource != null)
            soundSource.volume = value;
    }

    public void SaveSettings()
    {
        PlayerPrefs.Save();
        Debug.Log("EcoQuest settings saved!");
    }
}
