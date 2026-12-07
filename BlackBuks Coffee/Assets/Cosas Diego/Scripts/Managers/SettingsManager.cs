using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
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
    private const string MusicVolumePreferenceKey = "MusicVolume";
    private const string MusicVolumeMixerParameter = "MusicVolumeParam";
    private const string SfxVolumePreferenceKey = "SfxVolume";
    private const string SfxVolumeMixerParameter = "SfxVolumeParam";
    private const string QualityPreferenceKey = "GraphicsQualityIndex";
    private const float MinimumVolume = 0.0001f;
    private const int DefaultRefreshRateIndex = 1;
    private const float DefaultMasterVolume = 0.8f;
    private const float DefaultMusicVolume = 0.8f;
    private const float DefaultSfxVolume = 0.8f;
    private const int LowQualityIndex = 0;
    private const int MediumQualityIndex = 1;
    private const int HighQualityIndex = 2;
    private const int ConsoleTargetFrameRate = 60;

    [SerializeField] private AudioMixer _mainAudioMixer;
    [SerializeField] private TMP_Dropdown _refreshRateDropdown;
    [SerializeField] private TMP_Dropdown _resolutionDropdown;
    [SerializeField] private TMP_Dropdown _screenModeDropdown;
    [SerializeField] private TMP_Dropdown _languageDropdown;
    [SerializeField] private Slider _volumeSlider;
    [SerializeField] private Slider _musicVolumeSlider;
    [SerializeField] private Slider _sfxVolumeSlider;
    [SerializeField] private TMP_Dropdown _qualityDropdown;

    private readonly List<int> _availableRefreshRates = new List<int> { 30, 60, 120, 144, 240 };
    private Resolution[] _availableResolutions;

    private void Start()
    {
        PopulateRefreshRateDropdown();
        PopulateResolutionDropdown();
        PopulateScreenModeDropdown();
        PopulateQualityDropdown();
        ApplySavedSettings();
        RegisterControlListeners();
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
        ApplyMixerVolume(MasterVolumeMixerParameter, volume);
        PlayerPrefs.SetFloat(MasterVolumePreferenceKey, volume);
    }

    public void SetMusicVolume(float volume)
    {
        ApplyMixerVolume(MusicVolumeMixerParameter, volume);
        PlayerPrefs.SetFloat(MusicVolumePreferenceKey, volume);
    }

    public void SetSfxVolume(float volume)
    {
        ApplyMixerVolume(SfxVolumeMixerParameter, volume);
        PlayerPrefs.SetFloat(SfxVolumePreferenceKey, volume);
    }

    public void SetGraphicsQuality(int qualityIndex)
    {
        if (qualityIndex < LowQualityIndex || qualityIndex > HighQualityIndex)
            return;

        ApplyRenderPipelineQuality(qualityIndex);

        QualitySettings.anisotropicFiltering = qualityIndex == LowQualityIndex
            ? AnisotropicFiltering.Disable
            : AnisotropicFiltering.Enable;

        PlayerPrefs.SetInt(QualityPreferenceKey, qualityIndex);
    }

    private void ApplyRenderPipelineQuality(int qualityIndex)
    {
        UniversalRenderPipelineAsset pipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

        if (pipelineAsset == null)
        {
            GameLog.Warning("[SettingsManager] The active render pipeline is not URP, so the quality preset was not applied.");
            return;
        }

        switch (qualityIndex)
        {
            case LowQualityIndex:
                pipelineAsset.msaaSampleCount = 1;
                pipelineAsset.renderScale = 0.85f;
                pipelineAsset.shadowDistance = 20f;
                break;
            case MediumQualityIndex:
                pipelineAsset.msaaSampleCount = 2;
                pipelineAsset.renderScale = 1f;
                pipelineAsset.shadowDistance = 35f;
                break;
            case HighQualityIndex:
                pipelineAsset.msaaSampleCount = 4;
                pipelineAsset.renderScale = 1f;
                pipelineAsset.shadowDistance = 60f;
                break;
        }
    }

    private void ApplyMixerVolume(string mixerParameter, float volume)
    {
        if (_mainAudioMixer == null)
            return;

        float volumeInDecibels = Mathf.Log10(Mathf.Clamp(volume, MinimumVolume, 1f)) * 20f;
        _mainAudioMixer.SetFloat(mixerParameter, volumeInDecibels);
    }

    private void RegisterControlListeners()
    {
        if (_musicVolumeSlider != null)
        {
            _musicVolumeSlider.onValueChanged.RemoveListener(SetMusicVolume);
            _musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (_sfxVolumeSlider != null)
        {
            _sfxVolumeSlider.onValueChanged.RemoveListener(SetSfxVolume);
            _sfxVolumeSlider.onValueChanged.AddListener(SetSfxVolume);
        }

        if (_qualityDropdown != null)
        {
            _qualityDropdown.onValueChanged.RemoveListener(SetGraphicsQuality);
            _qualityDropdown.onValueChanged.AddListener(SetGraphicsQuality);
        }
    }

    private void PopulateQualityDropdown()
    {
        if (_qualityDropdown == null || _qualityDropdown.options.Count > 0)
            return;

        _qualityDropdown.AddOptions(new List<string> { "Low", "Medium", "High" });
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
        if (_screenModeDropdown == null || _screenModeDropdown.options.Count > 0)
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
        float savedMusicVolume = PlayerPrefs.GetFloat(MusicVolumePreferenceKey, DefaultMusicVolume);
        float savedSfxVolume = PlayerPrefs.GetFloat(SfxVolumePreferenceKey, DefaultSfxVolume);
        int defaultQualityIndex = Application.isConsolePlatform ? MediumQualityIndex : HighQualityIndex;
        int savedQualityIndex = PlayerPrefs.GetInt(QualityPreferenceKey, defaultQualityIndex);

        if (_refreshRateDropdown != null) _refreshRateDropdown.value = savedRefreshRateIndex;
        if (_screenModeDropdown != null) _screenModeDropdown.value = savedScreenModeIndex;
        if (_languageDropdown != null) _languageDropdown.value = savedLanguageIndex;
        if (_volumeSlider != null) _volumeSlider.value = savedVolume;
        if (_musicVolumeSlider != null) _musicVolumeSlider.SetValueWithoutNotify(savedMusicVolume);
        if (_sfxVolumeSlider != null) _sfxVolumeSlider.SetValueWithoutNotify(savedSfxVolume);
        if (_qualityDropdown != null) _qualityDropdown.SetValueWithoutNotify(savedQualityIndex);

        SetRefreshRate(savedRefreshRateIndex);
        SetScreenMode(savedScreenModeIndex);
        SetLanguage(savedLanguageIndex);
        SetMasterVolume(savedVolume);
        SetMusicVolume(savedMusicVolume);
        SetSfxVolume(savedSfxVolume);
        SetGraphicsQuality(savedQualityIndex);
    }
}