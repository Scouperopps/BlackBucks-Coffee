using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UiButtonEffects : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    private const float ScaleSpeed = 16f;
    private const float ArrivalThreshold = 0.0001f;
    private const float PressedHoldSeconds = 0.08f;
    private const int SilentFramesAfterEnable = 3;

    [SerializeField] private float _highlightedScale = 1.08f;
    [SerializeField] private float _pressedScale = 0.94f;
    [SerializeField] private bool _playSounds = true;
    [SerializeField] private bool _isBackButton;

    private Button _button;
    private Vector3 _baseScale;
    private Vector3 _targetScale;
    private float _pressedTimer;
    private bool _isHighlighted;
    private bool _isAnimating;
    private int _enabledFrame;

    private void Awake()
    {
        _baseScale = transform.localScale;
        _targetScale = _baseScale;
        _button = GetComponent<Button>();

        if (_button != null)
        {
            _button.onClick.AddListener(HandleButtonClicked);
        }
    }

    private void OnEnable()
    {
        transform.localScale = _baseScale;
        _targetScale = _baseScale;
        _isHighlighted = false;
        _isAnimating = false;
        _pressedTimer = 0f;
        _enabledFrame = Time.frameCount;
    }

    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(HandleButtonClicked);
        }
    }

    private void Update()
    {
        if (!_isAnimating)
            return;

        if (_pressedTimer > 0f)
        {
            _pressedTimer -= Time.unscaledDeltaTime;

            if (_pressedTimer <= 0f)
            {
                _targetScale = GetRestingScale();
            }
        }

        float blend = 1f - Mathf.Exp(-ScaleSpeed * Time.unscaledDeltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, _targetScale, blend);

        bool hasArrived = (transform.localScale - _targetScale).sqrMagnitude < ArrivalThreshold && _pressedTimer <= 0f;

        if (hasArrived)
        {
            transform.localScale = _targetScale;
            _isAnimating = false;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SetHighlighted(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SetHighlighted(false);
    }

    public void OnSelect(BaseEventData eventData)
    {
        SetHighlighted(true);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        SetHighlighted(false);
    }

    private void SetHighlighted(bool isHighlighted)
    {
        if (!IsButtonUsable() || _isHighlighted == isHighlighted)
            return;

        _isHighlighted = isHighlighted;
        _targetScale = GetRestingScale();
        _isAnimating = true;

        if (isHighlighted)
        {
            PlaySound(SoundEffect.ButtonHover, true);
        }
    }

    private void HandleButtonClicked()
    {
        _targetScale = _baseScale * _pressedScale;
        _pressedTimer = PressedHoldSeconds;
        _isAnimating = true;

        PlaySound(_isBackButton ? SoundEffect.ButtonBack : SoundEffect.ButtonClick, false);
    }

    private Vector3 GetRestingScale()
    {
        return _isHighlighted ? _baseScale * _highlightedScale : _baseScale;
    }

    private bool IsButtonUsable()
    {
        return _button == null || _button.interactable;
    }

    private void PlaySound(SoundEffect effect, bool isHoverSound)
    {
        if (!_playSounds || AudioManager.Instance == null)
            return;

        if (isHoverSound && Time.frameCount - _enabledFrame < SilentFramesAfterEnable)
            return;

        AudioManager.Instance.PlaySoundEffect(effect);
    }
}
