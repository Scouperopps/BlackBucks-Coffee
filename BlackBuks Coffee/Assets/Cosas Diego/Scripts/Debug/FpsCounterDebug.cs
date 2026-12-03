using UnityEngine;

public class FpsCounterDebug : MonoBehaviour
{
    private const KeyCode ToggleKey = KeyCode.F3;
    private const KeyCode GamepadToggleButton = KeyCode.JoystickButton6;
    private const float RefreshIntervalSeconds = 0.5f;
    private const float TargetFramesPerSecond = 60f;
    private const int FontSize = 22;
    private const float ScreenMargin = 12f;

    [SerializeField] private bool _isVisible = true;
    [SerializeField] private bool _showOnlyInDevelopmentBuilds = true;

    private GUIStyle _textStyle;
    private Rect _textRect;
    private string _displayText = "";
    private float _elapsedSeconds;
    private int _frameCount;
    private float _slowestFrameSeconds;

    private void Awake()
    {
        if (_showOnlyInDevelopmentBuilds && !Debug.isDebugBuild)
        {
            enabled = false;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(ToggleKey) || Input.GetKeyDown(GamepadToggleButton))
        {
            _isVisible = !_isVisible;
        }

        float frameSeconds = Time.unscaledDeltaTime;

        _elapsedSeconds += frameSeconds;
        _frameCount++;
        _slowestFrameSeconds = Mathf.Max(_slowestFrameSeconds, frameSeconds);

        if (_elapsedSeconds >= RefreshIntervalSeconds)
        {
            RefreshDisplayText();
        }
    }

    private void OnGUI()
    {
        if (!_isVisible)
            return;

        if (_textStyle == null)
        {
            CreateTextStyle();
        }

        GUI.Label(_textRect, _displayText, _textStyle);
    }

    private void RefreshDisplayText()
    {
        float averageFramesPerSecond = _frameCount / _elapsedSeconds;
        float averageFrameMilliseconds = 1000f / averageFramesPerSecond;
        float worstFrameMilliseconds = _slowestFrameSeconds * 1000f;

        _displayText = string.Format(
            "{0:0} FPS\n{1:0.0} ms (worst {2:0.0} ms)",
            averageFramesPerSecond,
            averageFrameMilliseconds,
            worstFrameMilliseconds);

        if (_textStyle != null)
        {
            _textStyle.normal.textColor = GetColorForFramesPerSecond(averageFramesPerSecond);
        }

        _elapsedSeconds = 0f;
        _frameCount = 0;
        _slowestFrameSeconds = 0f;
    }

    private void CreateTextStyle()
    {
        _textStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = FontSize,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.UpperLeft
        };

        _textStyle.normal.textColor = Color.white;
        _textRect = new Rect(ScreenMargin, ScreenMargin, 400f, 80f);
    }

    private Color GetColorForFramesPerSecond(float framesPerSecond)
    {
        if (framesPerSecond >= TargetFramesPerSecond * 0.95f)
            return Color.green;

        if (framesPerSecond >= TargetFramesPerSecond * 0.75f)
            return Color.yellow;

        return Color.red;
    }
}