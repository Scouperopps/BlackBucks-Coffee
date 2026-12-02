using UnityEngine;
using UnityEngine.Serialization;

[ExecuteInEditMode]
public class ColorblindCameraEffect : MonoBehaviour
{
    private const string ShaderModePropertyName = "_Mode";

    [FormerlySerializedAs("colorblindMaterial")]
    [SerializeField] private Material _colorblindMaterial;

    private int _colorblindMode;
    private bool _isSubscribed;
    private bool _hasStarted;

    private void Awake()
    {
        ApplyMode(PlayerPrefs.GetInt(ColorblindManager.ModePreferenceKey, 0));
    }

    private void Start()
    {
        if (!Application.isPlaying)
            return;

        _hasStarted = true;
        SubscribeToManager();
        ApplyMode(ColorblindManager.Instance != null
            ? ColorblindManager.Instance.CurrentMode
            : PlayerPrefs.GetInt(ColorblindManager.ModePreferenceKey, 0));
    }

    private void OnDestroy()
    {
        if (_isSubscribed && ColorblindManager.Instance != null)
        {
            ColorblindManager.Instance.OnModeChanged -= ApplyMode;
        }
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        if (_colorblindMaterial != null && _colorblindMode > 0)
        {
            Graphics.Blit(source, destination, _colorblindMaterial);
        }
        else
        {
            Graphics.Blit(source, destination);
        }
    }

    private void SubscribeToManager()
    {
        if (_isSubscribed || ColorblindManager.Instance == null)
            return;

        ColorblindManager.Instance.OnModeChanged += ApplyMode;
        _isSubscribed = true;
    }

    private void ApplyMode(int modeIndex)
    {
        _colorblindMode = modeIndex;

        if (_colorblindMaterial != null && modeIndex > 0)
        {
            _colorblindMaterial.SetInt(ShaderModePropertyName, modeIndex);
        }

        if (_hasStarted)
        {
            enabled = modeIndex > 0;
        }
    }
}
