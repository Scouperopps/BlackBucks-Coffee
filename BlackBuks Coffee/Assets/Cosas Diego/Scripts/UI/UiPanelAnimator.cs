using System.Collections;
using UnityEngine;

public class UiPanelAnimator : MonoBehaviour
{
    [SerializeField] private float _durationSeconds = 0.28f;
    [SerializeField] private float _startScale = 0.88f;
    [SerializeField] private Vector2 _startOffset = new Vector2(0f, -40f);
    [SerializeField] private float _overshoot = 1.4f;

    private RectTransform _rectTransform;
    private CanvasGroup _canvasGroup;
    private Vector2 _restingPosition;
    private Vector3 _restingScale;
    private bool _hasCachedRestingState;
    private Coroutine _animationCoroutine;

    private void Awake()
    {
        _rectTransform = transform as RectTransform;
        _canvasGroup = GetComponent<CanvasGroup>();

        if (_canvasGroup == null)
        {
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }

    private void OnEnable()
    {
        if (!_hasCachedRestingState)
        {
            _restingPosition = _rectTransform.anchoredPosition;
            _restingScale = _rectTransform.localScale;
            _hasCachedRestingState = true;
        }

        if (_animationCoroutine != null)
        {
            StopCoroutine(_animationCoroutine);
        }

        _animationCoroutine = StartCoroutine(PlayEntranceRoutine());
    }

    private void OnDisable()
    {
        if (_animationCoroutine != null)
        {
            StopCoroutine(_animationCoroutine);
            _animationCoroutine = null;
        }

        if (_hasCachedRestingState)
        {
            ApplyProgress(1f);
        }
    }

    private IEnumerator PlayEntranceRoutine()
    {
        float elapsedSeconds = 0f;
        ApplyProgress(0f);

        while (elapsedSeconds < _durationSeconds)
        {
            elapsedSeconds += Time.unscaledDeltaTime;
            ApplyProgress(Mathf.Clamp01(elapsedSeconds / _durationSeconds));
            yield return null;
        }

        ApplyProgress(1f);
        _animationCoroutine = null;
    }

    private void ApplyProgress(float progress)
    {
        float easedProgress = EaseOutBack(progress);

        _canvasGroup.alpha = Mathf.Clamp01(progress * 1.6f);
        _rectTransform.anchoredPosition = Vector2.LerpUnclamped(_restingPosition + _startOffset, _restingPosition, easedProgress);
        _rectTransform.localScale = _restingScale * Mathf.LerpUnclamped(_startScale, 1f, easedProgress);
    }

    private float EaseOutBack(float progress)
    {
        float shifted = progress - 1f;
        return 1f + (_overshoot + 1f) * shifted * shifted * shifted + _overshoot * shifted * shifted;
    }
}
