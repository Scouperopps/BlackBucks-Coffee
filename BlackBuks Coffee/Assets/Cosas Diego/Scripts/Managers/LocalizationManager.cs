using System;
using System.Collections.Generic;
using UnityEngine;

public class LocalizationManager : Singleton<LocalizationManager>
{
    private const string TranslationsResourceName = "localization";

    private static readonly int LanguageCount = Enum.GetValues(typeof(Language)).Length;

    private readonly Dictionary<string, string[]> _translationsByKey = new Dictionary<string, string[]>();
    private readonly List<string> _columnBuffer = new List<string>(16);

    private Language _currentLanguage = Language.Spanish;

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
        if (key != null && _translationsByKey.TryGetValue(key, out string[] translations))
        {
            string localizedText = translations[(int)_currentLanguage];

            if (localizedText != null)
                return localizedText;
        }

        return key;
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
