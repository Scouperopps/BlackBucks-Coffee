using TMPro;
using UnityEngine;

public class LocalizedDropdown : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown _dropdown;
    [SerializeField] private string[] _optionLocalizationKeys;

    private bool _isSubscribed;

    private void Awake()
    {
        if (_dropdown == null)
        {
            _dropdown = GetComponent<TMP_Dropdown>();
        }
    }

    private void OnEnable()
    {
        SubscribeToLanguageChanges();
        RefreshOptions();
    }

    private void Start()
    {
        SubscribeToLanguageChanges();
        RefreshOptions();
    }

    private void OnDisable()
    {
        if (_isSubscribed && LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged -= RefreshOptions;
        }

        _isSubscribed = false;
    }

    public void RefreshOptions()
    {
        if (_dropdown == null || _optionLocalizationKeys == null || _optionLocalizationKeys.Length == 0)
            return;

        if (LocalizationManager.Instance == null)
            return;

        int previousValue = _dropdown.value;

        _dropdown.ClearOptions();

        foreach (string optionKey in _optionLocalizationKeys)
        {
            _dropdown.options.Add(new TMP_Dropdown.OptionData(LocalizationManager.Instance.GetLocalizedText(optionKey)));
        }

        _dropdown.SetValueWithoutNotify(Mathf.Clamp(previousValue, 0, _optionLocalizationKeys.Length - 1));
        _dropdown.RefreshShownValue();
    }

    private void SubscribeToLanguageChanges()
    {
        if (_isSubscribed || LocalizationManager.Instance == null)
            return;

        LocalizationManager.Instance.OnLanguageChanged += RefreshOptions;
        _isSubscribed = true;
    }
}
