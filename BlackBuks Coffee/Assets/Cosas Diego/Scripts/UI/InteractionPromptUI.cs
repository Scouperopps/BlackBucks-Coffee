using UnityEngine;
using UnityEngine.UI;

public class InteractionPromptUI : MonoBehaviour
{
    private const float CheckIntervalSeconds = 0.1f;

    [SerializeField] private Transform _stationRoot;
    [SerializeField] private GameObject _visualRoot;
    [SerializeField] private Image _itemIconImage;
    [SerializeField] private Image _inputIconImage;
    [SerializeField] private Sprite _itemSprite;
    [SerializeField] private Sprite _keyboardInputSprite;
    [SerializeField] private Sprite _gamepadInputSprite;
    [SerializeField] private float _showDistance = 1.5f;
    [SerializeField] private bool _showEvenWhenGameplayInactive;

    private Bounds[] _stationBounds;
    private Vector3 _fallbackPosition;
    private Transform _playerTransform;
    private float _checkTimer;
    private bool _isVisible;
    private bool _isSubscribed;

    private void Awake()
    {
        Transform stationTransform = ResolveStationRoot();

        _fallbackPosition = stationTransform.position;
        CacheStationBounds(stationTransform);

        if (_visualRoot == gameObject)
        {
            Debug.LogError("[InteractionPromptUI] The visual root must be a child object, not the object with this script.");
            _visualRoot = null;
        }
    }

    private void OnEnable()
    {
        SubscribeToDeviceChanges();
    }

    private void Start()
    {
        PlayerInteraction player = FindFirstObjectByType<PlayerInteraction>();

        if (player == null)
        {
            Debug.LogError("[InteractionPromptUI] No PlayerInteraction was found in the scene.");
            enabled = false;
            return;
        }

        _playerTransform = player.transform;

        SubscribeToDeviceChanges();
        SetItemSprite(_itemSprite);
        SetInputDevice(IsUsingGamepad());
        ApplyVisibility(false);
    }

    private void OnDisable()
    {
        if (_isSubscribed && InputDeviceDetector.Instance != null)
        {
            InputDeviceDetector.Instance.OnDeviceChanged -= SetInputDevice;
        }

        _isSubscribed = false;
    }

    private void Update()
    {
        _checkTimer -= Time.unscaledDeltaTime;

        if (_checkTimer > 0f)
            return;

        _checkTimer = CheckIntervalSeconds;
        SetVisible(ShouldShowPrompt());
    }

    public void SetItemSprite(Sprite itemSprite)
    {
        _itemSprite = itemSprite;

        if (_itemIconImage == null)
            return;

        _itemIconImage.sprite = itemSprite;
        _itemIconImage.gameObject.SetActive(itemSprite != null);
    }

    public void SetInputDevice(bool isUsingGamepad)
    {
        if (_inputIconImage == null)
            return;

        _inputIconImage.sprite = isUsingGamepad ? _gamepadInputSprite : _keyboardInputSprite;
    }

    private Transform ResolveStationRoot()
    {
        if (_stationRoot != null)
            return _stationRoot;

        return transform.parent != null ? transform.parent : transform;
    }

    private void CacheStationBounds(Transform stationTransform)
    {
        Collider[] colliders = stationTransform.GetComponentsInChildren<Collider>();

        _stationBounds = new Bounds[colliders.Length];

        for (int i = 0; i < colliders.Length; i++)
        {
            _stationBounds[i] = colliders[i].bounds;
        }
    }

    private void SubscribeToDeviceChanges()
    {
        if (_isSubscribed || InputDeviceDetector.Instance == null)
            return;

        InputDeviceDetector.Instance.OnDeviceChanged += SetInputDevice;
        _isSubscribed = true;
    }

    private bool IsUsingGamepad()
    {
        return InputDeviceDetector.Instance != null && InputDeviceDetector.Instance.IsUsingGamepad;
    }

    private bool ShouldShowPrompt()
    {
        if (_playerTransform == null || DeliveryOrderUI.IsOpen)
            return false;

        if (!_showEvenWhenGameplayInactive && !GameManager.IsGameplayActiveNow)
            return false;

        Vector3 playerPosition = _playerTransform.position;
        float maxSqrDistance = _showDistance * _showDistance;

        if (_stationBounds.Length == 0)
            return (playerPosition - _fallbackPosition).sqrMagnitude <= maxSqrDistance;

        for (int i = 0; i < _stationBounds.Length; i++)
        {
            if (_stationBounds[i].SqrDistance(playerPosition) <= maxSqrDistance)
                return true;
        }

        return false;
    }

    private void SetVisible(bool isVisible)
    {
        if (_isVisible == isVisible)
            return;

        ApplyVisibility(isVisible);
    }

    private void ApplyVisibility(bool isVisible)
    {
        _isVisible = isVisible;

        if (_visualRoot == null)
            return;

        _visualRoot.SetActive(isVisible);

        if (isVisible)
        {
            SetInputDevice(IsUsingGamepad());
        }
    }
}