using UnityEngine;

public class CreditsScroller : MonoBehaviour
{
    private const KeyCode KeyboardSpeedUpKey = KeyCode.Space;
    private const KeyCode GamepadSpeedUpButton = KeyCode.JoystickButton0;

    [SerializeField] private RectTransform _viewport;
    [SerializeField] private RectTransform _content;
    [SerializeField] private float _scrollSpeed = 70f;
    [SerializeField] private float _speedUpMultiplier = 3.5f;
    [SerializeField] private float _endPaddingPixels = 80f;
    [SerializeField] private bool _closeWhenFinished = true;

    private bool _hasFinished;

    private void OnEnable()
    {
        _hasFinished = false;
        MoveContentToStart();
    }

    private void Update()
    {
        if (_content == null || _viewport == null || _hasFinished)
            return;

        float speed = _scrollSpeed;

        if (Input.GetKey(KeyboardSpeedUpKey) || Input.GetKey(GamepadSpeedUpButton))
        {
            speed *= _speedUpMultiplier;
        }

        Vector2 position = _content.anchoredPosition;
        position.y += speed * Time.unscaledDeltaTime;
        _content.anchoredPosition = position;

        if (position.y >= _content.rect.height + _endPaddingPixels)
        {
            FinishScrolling();
        }
    }

    private void MoveContentToStart()
    {
        if (_content == null || _viewport == null)
            return;

        Vector2 position = _content.anchoredPosition;
        position.y = -_viewport.rect.height;
        _content.anchoredPosition = position;
    }

    private void FinishScrolling()
    {
        _hasFinished = true;

        if (_closeWhenFinished && GameManager.Instance != null)
        {
            GameManager.Instance.CloseCredits();
        }
    }
}
