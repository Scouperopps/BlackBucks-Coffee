using UnityEngine;

public class UiIdleMotion : MonoBehaviour
{
    [SerializeField] private float _floatAmplitude = 8f;
    [SerializeField] private float _floatSpeed = 1.6f;
    [SerializeField] private float _rotationAmplitudeDegrees = 1.5f;
    [SerializeField] private float _pulseAmplitude = 0.03f;
    [SerializeField] private float _phaseOffset;

    private RectTransform _rectTransform;
    private Vector2 _restingPosition;
    private Vector3 _restingScale;
    private Quaternion _restingRotation;

    private void Awake()
    {
        _rectTransform = transform as RectTransform;
    }

    private void OnEnable()
    {
        _restingPosition = _rectTransform.anchoredPosition;
        _restingScale = _rectTransform.localScale;
        _restingRotation = _rectTransform.localRotation;
    }

    private void OnDisable()
    {
        _rectTransform.anchoredPosition = _restingPosition;
        _rectTransform.localScale = _restingScale;
        _rectTransform.localRotation = _restingRotation;
    }

    private void Update()
    {
        float phase = Time.unscaledTime * _floatSpeed + _phaseOffset;
        float wave = Mathf.Sin(phase);

        _rectTransform.anchoredPosition = _restingPosition + Vector2.up * (wave * _floatAmplitude);
        _rectTransform.localRotation = _restingRotation * Quaternion.Euler(0f, 0f, Mathf.Sin(phase * 0.5f) * _rotationAmplitudeDegrees);
        _rectTransform.localScale = _restingScale * (1f + Mathf.Sin(phase * 1.3f) * _pulseAmplitude);
    }
}
