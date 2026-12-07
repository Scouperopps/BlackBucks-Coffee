using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class LocalizedTextBinding
{
    public string key;
    public TMP_Text tmpText;
    public Text legacyText;

    public bool HasTarget => tmpText != null || legacyText != null;

    public string TargetName
    {
        get
        {
            if (tmpText != null) return tmpText.name;
            if (legacyText != null) return legacyText.name;
            return "(no target)";
        }
    }

    public void SetText(string text)
    {
        if (tmpText != null) tmpText.text = text;
        if (legacyText != null) legacyText.text = text;
    }
}
