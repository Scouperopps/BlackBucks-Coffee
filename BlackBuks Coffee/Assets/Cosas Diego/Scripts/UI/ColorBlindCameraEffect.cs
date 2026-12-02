using UnityEngine;
using UnityEngine.Serialization;

[ExecuteInEditMode]
public class ColorblindCameraEffect : MonoBehaviour
{
    private const string ShaderModePropertyName = "_Mode";

    [FormerlySerializedAs("colorblindMaterial")]
    [SerializeField] private Material _colorblindMaterial;

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        int colorblindMode = PlayerPrefs.GetInt(ColorblindManager.ModePreferenceKey, 0);

        if (_colorblindMaterial != null && colorblindMode > 0)
        {
            _colorblindMaterial.SetInt(ShaderModePropertyName, colorblindMode);
            Graphics.Blit(source, destination, _colorblindMaterial);
        }
        else
        {
            Graphics.Blit(source, destination);
        }
    }
}
