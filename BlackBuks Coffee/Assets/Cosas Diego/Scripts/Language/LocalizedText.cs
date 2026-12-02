using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LocalizedText : MonoBehaviour
{
    [SerializeField] private string _localizationKey;

    private Text _uiText;
    private TMP_Text _tmpText;
    private string _defaultText;

    private void Awake()
    {
        _uiText = GetComponent<Text>();
        _tmpText = GetComponent<TMP_Text>();

        if (_uiText != null) _defaultText = _uiText.text;
        if (_tmpText != null) _defaultText = _tmpText.text;
    }

    private void OnEnable()
    {
        if (LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged += RefreshText;
            RefreshText();
        }
    }

    private void Start()
    {
        RefreshText();
    }

    private void OnDisable()
    {
        if (LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged -= RefreshText;
        }
    }

    public void RefreshText()
    {
        ApplyText(ResolveText());
    }

    public void SetLocalizationKey(string newKey, string fallbackText = "")
    {
        _localizationKey = newKey;

        if (!string.IsNullOrEmpty(fallbackText))
        {
            _defaultText = fallbackText;
        }

        RefreshText();
    }

    private string ResolveText()
    {
        if (LocalizationManager.Instance == null || string.IsNullOrEmpty(_localizationKey))
            return _defaultText;

        string translatedText = LocalizationManager.Instance.GetLocalizedText(_localizationKey);
        bool isTranslationMissing = string.IsNullOrEmpty(translatedText) || translatedText == _localizationKey;

        return isTranslationMissing ? _defaultText : translatedText;
    }

    private void ApplyText(string text)
    {
        if (_uiText != null)
        {
            _uiText.text = text;
        }

        if (_tmpText != null)
        {
            _tmpText.text = text;
        }
    }
}
