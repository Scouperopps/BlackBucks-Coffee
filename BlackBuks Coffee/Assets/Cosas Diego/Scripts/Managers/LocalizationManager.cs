using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public class LocalizationManager : Singleton<LocalizationManager>
{
    private const string TranslationsResourceName = "localization";
    private const string CsvSplitPattern = ",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)";

    private Language _currentLanguage = Language.Spanish;
    private readonly Dictionary<string, Dictionary<Language, string>> _translationsByKey =
        new Dictionary<string, Dictionary<Language, string>>();

    public Language CurrentLanguage => _currentLanguage;

    public event Action OnLanguageChanged;

    protected override void OnSingletonAwake()
    {
        LoadTranslationsFromCsv();
    }

    public void SetLanguage(Language language)
    {
        if (_currentLanguage == language)
            return;

        _currentLanguage = language;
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
        if (_translationsByKey.TryGetValue(key, out Dictionary<Language, string> translations) &&
            translations.TryGetValue(_currentLanguage, out string localizedText))
        {
            return localizedText;
        }

        return key;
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

        string[] headers = SplitCsvLine(lines[0]);

        for (int lineIndex = 1; lineIndex < lines.Length; lineIndex++)
        {
            if (string.IsNullOrWhiteSpace(lines[lineIndex]))
                continue;

            string[] columns = SplitCsvLine(lines[lineIndex]);

            if (columns.Length == 0)
                continue;

            string key = columns[0];

            if (!_translationsByKey.ContainsKey(key))
            {
                _translationsByKey[key] = new Dictionary<Language, string>();
            }

            for (int columnIndex = 1; columnIndex < columns.Length && columnIndex < headers.Length; columnIndex++)
            {
                if (Enum.TryParse(headers[columnIndex], true, out Language language))
                {
                    _translationsByKey[key][language] = columns[columnIndex];
                }
            }
        }
    }

    private string[] SplitCsvLine(string line)
    {
        string[] fields = Regex.Split(line.Trim(), CsvSplitPattern);

        for (int i = 0; i < fields.Length; i++)
        {
            fields[i] = fields[i].Trim(' ', '"', '\r');
        }

        return fields;
    }
}
