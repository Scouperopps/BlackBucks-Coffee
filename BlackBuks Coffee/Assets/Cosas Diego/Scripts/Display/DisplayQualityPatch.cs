using UnityEngine;

public class DisplayQualityPatch : MonoBehaviour
{
    private const float TargetAspectRatio = 16f / 9f;
    private const float WindowHeightRatio = 0.9f;

    [SerializeField] private Camera _targetCamera;
    [SerializeField] private bool _forceWindowedTargetAspect = true;
    [SerializeField] private int _antiAliasingSamples = 4;

    private void Awake()
    {
        ApplyAntiAliasing();

        if (_forceWindowedTargetAspect && !Application.isConsolePlatform)
        {
            ApplyWindowedTargetAspect();
        }
    }

    private void ApplyAntiAliasing()
    {
        QualitySettings.antiAliasing = _antiAliasingSamples;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;

        Camera cameraToConfigure = _targetCamera != null ? _targetCamera : Camera.main;

        if (cameraToConfigure != null)
        {
            cameraToConfigure.allowMSAA = true;
        }
    }

    private void ApplyWindowedTargetAspect()
    {
        float currentAspectRatio = (float)Screen.currentResolution.width / Screen.currentResolution.height;

        if (currentAspectRatio <= TargetAspectRatio + 0.01f)
            return;

        int windowHeight = Mathf.RoundToInt(Screen.currentResolution.height * WindowHeightRatio);
        int windowWidth = Mathf.RoundToInt(windowHeight * TargetAspectRatio);

        Screen.SetResolution(windowWidth, windowHeight, FullScreenMode.Windowed);
    }
}