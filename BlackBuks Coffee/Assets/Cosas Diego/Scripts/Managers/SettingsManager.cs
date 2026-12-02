using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsManager : Singleton<SettingsManager>
{
    private const string RefreshRatePreferenceKey = "TargetRefreshRate";
    private const string ResolutionPreferenceKey = "ResolutionIndex";
    private const string ScreenModePreferenceKey = "ScreenModeIndex";
    private const string LanguagePreferenceKey = "LanguageIndex";
    private const string MasterVolumePreferenceKey = "MasterVolume";
    private const string MasterVolumeMixerParameter = "MasterVolumeParam";
    private const float MinimumVolume = 0.0001f;
    private const int DefaultRefreshRateIndex = 1;
    private const float DefaultMasterVolume = 0.8f;
    private const int ConsoleTargetFrameRate = 60;

    [SerializeField] private AudioMixer _mainAudioMixer;
    [SerializeField] private TMP_Dropdown _refreshRateDropdown;
    [SerializeField] private TMP_Dropdown _resolutionDropdown;
    [SerializeField] private TMP_Dropdown _screenModeDropdown;
    [SerializeField] private TMP_Dropdown _languageDropdown;
    [SerializeField] private Slider _volumeSlider;

    private readonly List<int> _availableRefreshRates = new List<int> { 30, 60, 120, 144, 240 };
    private Resolution[] _availableResolutions;

    private void Start()
    {
        PopulateRefreshRateDropdown();
        PopulateResolutionDropdown();
        PopulateScreenModeDropdown();
        ApplySavedSettings();
    }

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
        {
            PlayerPrefs.Save();
        }
    }

    public void SetRefreshRate(int refreshRateIndex)
    {
        if (refreshRateIndex < 0 || refreshRateIndex >= _availableRefreshRates.Count)
            return;

        int targetFrameRate = _availableRefreshRates[refreshRateIndex];
        Application.targetFrameRate = Application.isConsolePlatform
            ? Mathf.Min(targetFrameRate, ConsoleTargetFrameRate)
            : targetFrameRate;

        PlayerPrefs.SetInt(RefreshRatePreferenceKey, refreshRateIndex);
    }

    public void SetResolution(int resolutionIndex)
    {
        if (Application.isConsolePlatform)
            return;

        if (_availableResolutions == null || resolutionIndex < 0 || resolutionIndex >= _availableResolutions.Length)
            return;

        Resolution selectedResolution = _availableResolutions[resolutionIndex];
        Screen.SetResolution(selectedResolution.width, selectedResolution.height, Screen.fullScreenMode);
        PlayerPrefs.SetInt(ResolutionPreferenceKey, resolutionIndex);
    }

    public void SetScreenMode(int screenModeIndex)
    {
        if (Application.isConsolePlatform)
            return;

        switch (screenModeIndex)
        {
            case 0:
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                break;
            case 1:
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
            case 2:
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;
        }

        PlayerPrefs.SetInt(ScreenModePreferenceKey, screenModeIndex);
    }

    public void SetLanguage(int languageIndex)
    {
        PlayerPrefs.SetInt(LanguagePreferenceKey, languageIndex);

        if (LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.SetLanguageByIndex(languageIndex);
        }
    }

    public void SetMasterVolume(float volume)
    {
        float volumeInDecibels = Mathf.Log10(Mathf.Clamp(volume, MinimumVolume, 1f)) * 20f;

        if (_mainAudioMixer != null)
        {
            _mainAudioMixer.SetFloat(MasterVolumeMixerParameter, volumeInDecibels);
        }

        PlayerPrefs.SetFloat(MasterVolumePreferenceKey, volume);
    }

    private void PopulateRefreshRateDropdown()
    {
        if (_refreshRateDropdown == null)
            return;

        _refreshRateDropdown.ClearOptions();

        List<string> optionLabels = new List<string>();

        foreach (int refreshRate in _availableRefreshRates)
        {
            optionLabels.Add($"{refreshRate}Hz");
        }

        _refreshRateDropdown.AddOptions(optionLabels);
    }

    private void PopulateResolutionDropdown()
    {
        if (_resolutionDropdown == null || Application.isConsolePlatform)
            return;

        _availableResolutions = Screen.resolutions;
        _resolutionDropdown.ClearOptions();

        int currentResolutionIndex = 0;
        List<string> optionLabels = new List<string>();

        for (int i = 0; i < _availableResolutions.Length; i++)
        {
            Resolution resolution = _availableResolutions[i];
            optionLabels.Add($"{resolution.width}x{resolution.height}");

            if (resolution.width == Screen.currentResolution.width &&
                resolution.height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }

        _resolutionDropdown.AddOptions(optionLabels);
        _resolutionDropdown.value = PlayerPrefs.GetInt(ResolutionPreferenceKey, currentResolutionIndex);
        _resolutionDropdown.RefreshShownValue();
    }

    private void PopulateScreenModeDropdown()
    {
        if (_screenModeDropdown == null)
            return;

        _screenModeDropdown.ClearOptions();
        _screenModeDropdown.AddOptions(new List<string> { "Full Screen", "Windowed", "Borderless" });
    }

    private void ApplySavedSettings()
    {
        int savedRefreshRateIndex = PlayerPrefs.GetInt(RefreshRatePreferenceKey, DefaultRefreshRateIndex);
        int savedScreenModeIndex = PlayerPrefs.GetInt(ScreenModePreferenceKey, 0);
        int savedLanguageIndex = PlayerPrefs.GetInt(LanguagePreferenceKey, 0);
        float savedVolume = PlayerPrefs.GetFloat(MasterVolumePreferenceKey, DefaultMasterVolume);

        if (_refreshRateDropdown != null) _refreshRateDropdown.value = savedRefreshRateIndex;
        if (_screenModeDropdown != null) _screenModeDropdown.value = savedScreenModeIndex;
        if (_languageDropdown != null) _languageDropdown.value = savedLanguageIndex;
        if (_volumeSlider != null) _volumeSlider.value = savedVolume;

        SetRefreshRate(savedRefreshRateIndex);
        SetScreenMode(savedScreenModeIndex);
        SetLanguage(savedLanguageIndex);
        SetMasterVolume(savedVolume);
    }
}
