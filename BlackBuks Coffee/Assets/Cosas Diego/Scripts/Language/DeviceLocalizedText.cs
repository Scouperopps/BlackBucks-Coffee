using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeviceLocalizedText : MonoBehaviour
{
    [SerializeField] private string _keyboardLocalizationKey;
    [SerializeField] private string _gamepadLocalizationKey;

    private Text _uiText;
    private TMP_Text _tmpText;
    private bool _isSubscribedToLanguage;
    private bool _isSubscribedToDevice;

    private void Awake()
    {
        _uiText = GetComponent<Text>();
        _tmpText = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        Subscribe();
        RefreshText();
    }

    private void Start()
    {
        Subscribe();
        RefreshText();
    }

    private void OnDisable()
    {
        if (_isSubscribedToLanguage && LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged -= RefreshText;
        }

        if (_isSubscribedToDevice && InputDeviceDetector.Instance != null)
        {
            InputDeviceDetector.Instance.OnDeviceChanged -= HandleDeviceChanged;
        }

        _isSubscribedToLanguage = false;
        _isSubscribedToDevice = false;
    }

    public void RefreshText()
    {
        if (LocalizationManager.Instance == null)
            return;

        bool isUsingGamepad = InputDeviceDetector.Instance != null && InputDeviceDetector.Instance.IsUsingGamepad;
        string localizationKey = isUsingGamepad ? _gamepadLocalizationKey : _keyboardLocalizationKey;
        string localizedText = LocalizationManager.Instance.GetLocalizedText(localizationKey);

        if (_uiText != null) _uiText.text = localizedText;
        if (_tmpText != null) _tmpText.text = localizedText;
    }

    private void HandleDeviceChanged(bool isUsingGamepad)
    {
        RefreshText();
    }

    private void Subscribe()
    {
        if (!_isSubscribedToLanguage && LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged += RefreshText;
            _isSubscribedToLanguage = true;
        }

        if (!_isSubscribedToDevice && InputDeviceDetector.Instance != null)
        {
            InputDeviceDetector.Instance.OnDeviceChanged += HandleDeviceChanged;
            _isSubscribedToDevice = true;
        }
    }
}
