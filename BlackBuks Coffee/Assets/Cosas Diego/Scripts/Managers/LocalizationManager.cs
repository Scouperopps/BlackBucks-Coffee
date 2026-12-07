using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class LocalizationManager : Singleton<LocalizationManager>
{
    private const string TranslationsResourceName = "localization";

    private static readonly string[] ScreenModeOptionKeys = { "opt_screen_fullscreen", "opt_screen_windowed", "opt_screen_borderless" };
    private static readonly string[] QualityOptionKeys = { "opt_quality_low", "opt_quality_medium", "opt_quality_high" };
    private static readonly string[] ColorblindOptionKeys = { "opt_cb_normal", "opt_cb_protanopia", "opt_cb_deuteranopia", "opt_cb_tritanopia" };

    private static readonly int LanguageCount = Enum.GetValues(typeof(Language)).Length;

    private struct TextSlot
    {
        public readonly string key;
        public readonly TMP_Text[] targets;

        public TextSlot(string key, TMP_Text[] targets)
        {
            this.key = key;
            this.targets = targets;
        }
    }

    [SerializeField] private TMP_Text[] _btnPlay;
    [SerializeField] private TMP_Text[] _btnResume;
    [SerializeField] private TMP_Text[] _btnRestart;
    [SerializeField] private TMP_Text[] _btnMainMenu;
    [SerializeField] private TMP_Text[] _btnSettings;
    [SerializeField] private TMP_Text[] _btnSave;
    [SerializeField] private TMP_Text[] _btnCredits;
    [SerializeField] private TMP_Text[] _btnAchievements;
    [SerializeField] private TMP_Text[] _btnTutorial;
    [SerializeField] private TMP_Text[] _btnQuit;
    [SerializeField] private TMP_Text[] _btnBack;
    [SerializeField] private TMP_Text[] _btnSkip;
    [SerializeField] private TMP_Text[] _btnConfirm;
    [SerializeField] private TMP_Text[] _btnDelete;
    [SerializeField] private TMP_Text[] _btnSaveGame;
    [SerializeField] private TMP_Text[] _btnControls;
    [SerializeField] private TMP_Text[] _btnRetry;
    [SerializeField] private TMP_Text[] _btnNextLevel;
    [SerializeField] private TMP_Text[] _btnLevel1;
    [SerializeField] private TMP_Text[] _btnLevel2;
    [SerializeField] private TMP_Text[] _btnLevel3;

    [SerializeField] private TMP_Text[] _txtVictory;
    [SerializeField] private TMP_Text[] _txtDefeat;
    [SerializeField] private TMP_Text[] _txtPauseTitle;
    [SerializeField] private TMP_Text[] _txtSettingsTitle;
    [SerializeField] private TMP_Text[] _txtLevelsTitle;
    [SerializeField] private TMP_Text[] _txtSaveTitle;
    [SerializeField] private TMP_Text[] _txtAchievementsTitle;
    [SerializeField] private TMP_Text[] _txtCreditsTitle;
    [SerializeField] private TMP_Text[] _txtControlsTitle;
    [SerializeField] private TMP_Text[] _txtTitle;
    [SerializeField] private TMP_Text[] _txtLoading;
    [SerializeField] private TMP_Text[] _txtPressStart;
    [SerializeField] private TMP_Text[] _txtPressAnyKey;

    [SerializeField] private TMP_Text[] _lblLanguage;
    [SerializeField] private TMP_Text[] _lblResolution;
    [SerializeField] private TMP_Text[] _lblScreenMode;
    [SerializeField] private TMP_Text[] _lblRefreshRate;
    [SerializeField] private TMP_Text[] _lblQuality;
    [SerializeField] private TMP_Text[] _lblColorblindFilter;
    [SerializeField] private TMP_Text[] _lblMasterVolume;
    [SerializeField] private TMP_Text[] _lblMusicVolume;
    [SerializeField] private TMP_Text[] _lblSfxVolume;

    [SerializeField] private TMP_Text[] _credDevelopedBy;
    [SerializeField] private TMP_Text[] _credRoleBoth;
    [SerializeField] private TMP_Text[] _credRoleOmar;
    [SerializeField] private TMP_Text[] _credRoleDiego;
    [SerializeField] private TMP_Text[] _credThanks;
    [SerializeField] private TMP_Text[] _credAssetsNote;

    [SerializeField] private TMP_Text[] _hudReputation;
    [SerializeField] private TMP_Text[] _hudCustomerName;
    [SerializeField] private TMP_Text[] _hudScore;

    [SerializeField] private TMP_Dropdown _screenModeDropdown;
    [SerializeField] private TMP_Dropdown _qualityDropdown;
    [SerializeField] private TMP_Dropdown _colorblindDropdown;

    private readonly Dictionary<string, string[]> _translationsByKey = new Dictionary<string, string[]>();
    private readonly List<string> _columnBuffer = new List<string>(16);

    private Language _currentLanguage = Language.Spanish;

    public Language CurrentLanguage => _currentLanguage;

    public event Action OnLanguageChanged;

    protected override void OnSingletonAwake()
    {
        EnsureTranslationsLoaded();
    }

    private void Start()
    {
        if (Instance != this)
            return;

        ApplyAllBindings();
    }

    public void SetLanguage(Language language)
    {
        if (_currentLanguage == language)
            return;

        _currentLanguage = language;
        ApplyAllBindings();
        OnLanguageChanged?.Invoke();
    }

    public void SetLanguageByIndex(int languageIndex)
    {
        if (Enum.IsDefined(typeof(Language), languageIndex))
        {
            SetLanguage((Language)languageIndex);
        }
    }

    public string GetLocalizedText(string key)
    {
        return TryGetTranslation(key, out string localizedText) ? localizedText : key;
    }

    public string GetLocalizedTextOrDefault(string key, string fallbackText)
    {
        string localizedText = GetLocalizedText(key);

        return string.IsNullOrEmpty(localizedText) || localizedText == key ? fallbackText : localizedText;
    }

    public string GetFormattedText(string key, string fallbackText, params object[] arguments)
    {
        string template = GetLocalizedTextOrDefault(key, fallbackText);

        try
        {
            return string.Format(template, arguments);
        }
        catch (FormatException)
        {
            return template;
        }
    }

    public bool TryGetTranslation(string key, out string localizedText)
    {
        localizedText = null;

        if (string.IsNullOrEmpty(key) || !_translationsByKey.TryGetValue(key, out string[] translations))
            return false;

        localizedText = translations[(int)_currentLanguage];
        return localizedText != null;
    }

    public void ApplyAllBindings()
    {
        foreach (TextSlot slot in BuildTextSlots())
        {
            if (slot.targets == null || !TryGetTranslation(slot.key, out string localizedText))
                continue;

            foreach (TMP_Text target in slot.targets)
            {
                if (target != null)
                {
                    target.text = localizedText;
                }
            }
        }

        ApplyDropdownOptions(_screenModeDropdown, ScreenModeOptionKeys);
        ApplyDropdownOptions(_qualityDropdown, QualityOptionKeys);
        ApplyDropdownOptions(_colorblindDropdown, ColorblindOptionKeys);
    }

    private TextSlot[] BuildTextSlots()
    {
        return new[]
        {
            new TextSlot("btn_play", _btnPlay),
            new TextSlot("btn_resume", _btnResume),
            new TextSlot("btn_restart", _btnRestart),
            new TextSlot("btn_main_menu", _btnMainMenu),
            new TextSlot("btn_settings", _btnSettings),
            new TextSlot("btn_save", _btnSave),
            new TextSlot("btn_credits", _btnCredits),
            new TextSlot("btn_achievements", _btnAchievements),
            new TextSlot("btn_tutorial", _btnTutorial),
            new TextSlot("btn_quit", _btnQuit),
            new TextSlot("btn_back", _btnBack),
            new TextSlot("btn_skip", _btnSkip),
            new TextSlot("btn_confirm", _btnConfirm),
            new TextSlot("btn_delete", _btnDelete),
            new TextSlot("btn_save_game", _btnSaveGame),
            new TextSlot("btn_controls", _btnControls),
            new TextSlot("btn_retry", _btnRetry),
            new TextSlot("btn_next_level", _btnNextLevel),
            new TextSlot("btn_level_1", _btnLevel1),
            new TextSlot("btn_level_2", _btnLevel2),
            new TextSlot("btn_level_3", _btnLevel3),
            new TextSlot("txt_victory", _txtVictory),
            new TextSlot("txt_defeat", _txtDefeat),
            new TextSlot("txt_pause_title", _txtPauseTitle),
            new TextSlot("txt_settings_title", _txtSettingsTitle),
            new TextSlot("txt_levels_title", _txtLevelsTitle),
            new TextSlot("txt_save_title", _txtSaveTitle),
            new TextSlot("txt_achievements_title", _txtAchievementsTitle),
            new TextSlot("txt_credits_title", _txtCreditsTitle),
            new TextSlot("txt_controls_title", _txtControlsTitle),
            new TextSlot("txt_title", _txtTitle),
            new TextSlot("txt_loading", _txtLoading),
            new TextSlot("txt_press_start", _txtPressStart),
            new TextSlot("txt_press_any_key", _txtPressAnyKey),
            new TextSlot("lbl_language", _lblLanguage),
            new TextSlot("lbl_resolution", _lblResolution),
            new TextSlot("lbl_screen_mode", _lblScreenMode),
            new TextSlot("lbl_refresh_rate", _lblRefreshRate),
            new TextSlot("lbl_quality", _lblQuality),
            new TextSlot("lbl_colorblind_filter", _lblColorblindFilter),
            new TextSlot("lbl_master_volume", _lblMasterVolume),
            new TextSlot("lbl_music_volume", _lblMusicVolume),
            new TextSlot("lbl_sfx_volume", _lblSfxVolume),
            new TextSlot("cred_developed_by", _credDevelopedBy),
            new TextSlot("cred_role_both", _credRoleBoth),
            new TextSlot("cred_role_omar", _credRoleOmar),
            new TextSlot("cred_role_diego", _credRoleDiego),
            new TextSlot("cred_thanks", _credThanks),
            new TextSlot("cred_assets_note", _credAssetsNote),
            new TextSlot("hud_reputation", _hudReputation),
            new TextSlot("hud_customer_name", _hudCustomerName),
            new TextSlot("hud_score", _hudScore),
        };
    }

    private void ApplyDropdownOptions(TMP_Dropdown dropdown, string[] optionKeys)
    {
        if (dropdown == null)
            return;

        int previousValue = dropdown.value;

        dropdown.options.Clear();

        foreach (string optionKey in optionKeys)
        {
            dropdown.options.Add(new TMP_Dropdown.OptionData(GetLocalizedText(optionKey)));
        }

        dropdown.SetValueWithoutNotify(Mathf.Clamp(previousValue, 0, optionKeys.Length - 1));
        dropdown.RefreshShownValue();
    }

    private void EnsureTranslationsLoaded()
    {
        if (_translationsByKey.Count == 0)
        {
            LoadTranslationsFromCsv();
        }
    }

    [ContextMenu("Validate Bindings")]
    private void ValidateBindings()
    {
        EnsureTranslationsLoaded();

        int unassignedCount = 0;
        int missingKeyCount = 0;
        StringBuilder report = new StringBuilder();

        foreach (TextSlot slot in BuildTextSlots())
        {
            if (!_translationsByKey.ContainsKey(slot.key))
            {
                report.AppendLine($"Key '{slot.key}' is not in the CSV.");
                missingKeyCount++;
            }

            bool hasTarget = false;

            if (slot.targets != null)
            {
                foreach (TMP_Text target in slot.targets)
                {
                    hasTarget |= target != null;
                }
            }

            if (!hasTarget)
            {
                report.AppendLine($"Key '{slot.key}' has no text assigned.");
                unassignedCount++;
            }
        }

        ReportDropdown("Screen mode dropdown", _screenModeDropdown, ScreenModeOptionKeys, report, ref unassignedCount, ref missingKeyCount);
        ReportDropdown("Quality dropdown", _qualityDropdown, QualityOptionKeys, report, ref unassignedCount, ref missingKeyCount);
        ReportDropdown("Colorblind dropdown", _colorblindDropdown, ColorblindOptionKeys, report, ref unassignedCount, ref missingKeyCount);

        string summary = $"[Localization] {unassignedCount} unassigned, {missingKeyCount} keys missing from the CSV.";

        if (unassignedCount == 0 && missingKeyCount == 0)
        {
            Debug.Log(summary);
        }
        else
        {
            Debug.LogWarning(summary + "\n" + report);
        }
    }

    private void ReportDropdown(string label, TMP_Dropdown dropdown, string[] optionKeys, StringBuilder report, ref int unassignedCount, ref int missingKeyCount)
    {
        if (dropdown == null)
        {
            report.AppendLine($"{label} is not assigned.");
            unassignedCount++;
            return;
        }

        if (dropdown.options.Count != optionKeys.Length)
        {
            report.AppendLine($"{label} has {dropdown.options.Count} options but expects {optionKeys.Length}.");
            unassignedCount++;
        }

        foreach (string optionKey in optionKeys)
        {
            if (!_translationsByKey.ContainsKey(optionKey))
            {
                report.AppendLine($"Key '{optionKey}' is not in the CSV.");
                missingKeyCount++;
            }
        }
    }

        private void LoadTranslationsFromCsv()
    {
        TextAsset csvFile = Resources.Load<TextAsset>(TranslationsResourceName);

        if (csvFile == null)
        {
            Debug.LogError("The localization.csv file was not found in Resources.");
            return;
        }

        string[] lines = csvFile.text.Split('\n');

        if (lines.Length <= 1)
            return;

        int[] languageByColumn = ParseHeaderLanguages(lines[0]);

        for (int lineIndex = 1; lineIndex < lines.Length; lineIndex++)
        {
            if (string.IsNullOrWhiteSpace(lines[lineIndex]))
                continue;

            SplitCsvLine(lines[lineIndex], _columnBuffer);

            if (_columnBuffer.Count == 0)
                continue;

            string key = _columnBuffer[0];

            if (!_translationsByKey.TryGetValue(key, out string[] translations))
            {
                translations = new string[LanguageCount];
                _translationsByKey[key] = translations;
            }

            int columnLimit = Math.Min(_columnBuffer.Count, languageByColumn.Length);

            for (int columnIndex = 1; columnIndex < columnLimit; columnIndex++)
            {
                int languageIndex = languageByColumn[columnIndex];

                if (languageIndex >= 0)
                {
                    translations[languageIndex] = _columnBuffer[columnIndex];
                }
            }
        }
    }

    private int[] ParseHeaderLanguages(string headerLine)
    {
        SplitCsvLine(headerLine, _columnBuffer);

        int[] languageByColumn = new int[_columnBuffer.Count];

        for (int i = 0; i < languageByColumn.Length; i++)
        {
            languageByColumn[i] = Enum.TryParse(_columnBuffer[i], true, out Language language) ? (int)language : -1;
        }

        return languageByColumn;
    }

    private static void SplitCsvLine(string line, List<string> fields)
    {
        fields.Clear();

        string trimmedLine = line.Trim();
        bool isInsideQuotes = false;
        int fieldStart = 0;

        for (int i = 0; i < trimmedLine.Length; i++)
        {
            char character = trimmedLine[i];

            if (character == '"')
            {
                isInsideQuotes = !isInsideQuotes;
            }
            else if (character == ',' && !isInsideQuotes)
            {
                fields.Add(trimmedLine.Substring(fieldStart, i - fieldStart).Trim(' ', '"', '\r'));
                fieldStart = i + 1;
            }
        }

        fields.Add(trimmedLine.Substring(fieldStart).Trim(' ', '"', '\r'));
    }
}