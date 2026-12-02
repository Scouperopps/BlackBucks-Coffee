using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class ColorblindManager : Singleton<ColorblindManager>
{
    public const string ModePreferenceKey = "ColorblindMode";

    private const string ShaderTypePropertyName = "_Type";

    [FormerlySerializedAs("colorblindMaterial")]
    [SerializeField] private Material _colorblindMaterial;
    [FormerlySerializedAs("modeDropdown")]
    [SerializeField] private TMP_Dropdown _modeDropdown;

    public int CurrentMode { get; private set; }

    public event Action<int> OnModeChanged;

    protected override bool PersistAcrossScenes => true;

    private void Start()
    {
        int savedModeIndex = PlayerPrefs.GetInt(ModePreferenceKey, 0);

        if (_modeDropdown != null)
        {
            _modeDropdown.value = savedModeIndex;
            _modeDropdown.onValueChanged.AddListener(SetColorblindMode);
        }

        SetColorblindMode(savedModeIndex);
    }

    public void SetColorblindMode(int modeIndex)
    {
        if (_colorblindMaterial != null)
        {
            _colorblindMaterial.SetInt(ShaderTypePropertyName, modeIndex);
        }
        else
        {
            Debug.LogError("[ColorblindManager] The colorblindMaterial reference is missing in the Inspector.");
        }

        bool hasModeChanged = CurrentMode != modeIndex;
        CurrentMode = modeIndex;

        if (PlayerPrefs.GetInt(ModePreferenceKey, 0) != modeIndex)
        {
            PlayerPrefs.SetInt(ModePreferenceKey, modeIndex);
            PlayerPrefs.Save();
        }

        if (hasModeChanged)
        {
            OnModeChanged?.Invoke(modeIndex);
        }
    }
}
