using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CustomerOrderDisplay : MonoBehaviour
{
    private static readonly float[] StarScoreThresholds = { 21f, 41f, 61f, 81f };

    [Header("Pedido")]
    [SerializeField] private Transform _orderContainer;
    [SerializeField] private GameObject _colorIconPrefab;

    [Header("Sprites de los Pedidos")]
    [SerializeField] private Sprite _coffeeSprite;
    [SerializeField] private Sprite _milkshakeSprite;
    [SerializeField] private Sprite _cupcakeSprite;

    [Header("Nombre del cliente (Teclado)")]
    [SerializeField] private TextMeshProUGUI _customerNameText;

    [Header("Combo del cliente (Control Xbox)")]
    [SerializeField] private GameObject _comboContainer;
    [SerializeField] private Image[] _comboButtonIcons = new Image[4];
    [SerializeField] private Sprite _leftTriggerSprite;
    [SerializeField] private Sprite _rightTriggerSprite;
    [SerializeField] private Sprite _xButtonSprite;
    [SerializeField] private Sprite _yButtonSprite;

    [Header("Estrellas de Puntuación")]
    [SerializeField] private GameObject[] _starIcons;

    private readonly List<GameObject> _activeIcons = new List<GameObject>(4);
    private readonly Stack<GameObject> _inactiveIcons = new Stack<GameObject>(4);

    private bool _isNameInitiallyActive;
    private int _displayedStarCount = -1;
    private string _currentCustomerName;
    private bool _hasCustomerAssigned;

    private void Awake()
    {
        if (_customerNameText != null)
        {
            _isNameInitiallyActive = _customerNameText.gameObject.activeSelf;
        }

        if (_comboContainer != null)
        {
            _comboContainer.SetActive(false);
        }

        DestroyPlaceholderIcons();
    }

    private void OnEnable()
    {
        if (InputDeviceDetector.Instance != null)
        {
            InputDeviceDetector.Instance.OnDeviceChanged += HandleDeviceChanged;
        }
    }

    private void OnDisable()
    {
        if (InputDeviceDetector.Instance != null)
        {
            InputDeviceDetector.Instance.OnDeviceChanged -= HandleDeviceChanged;
        }
    }

    public void ShowOrder(IReadOnlyList<SphereColor> order)
    {
        ReleaseActiveIcons();

        for (int i = 0; i < order.Count; i++)
        {
            GameObject iconObject = AcquireIcon();
            Image iconImage = iconObject.GetComponent<Image>();

            iconImage.color = Color.white;
            iconImage.sprite = GetSpriteForColor(order[i]);
        }
    }

    public void ShowCustomerName(string customerName)
    {
        _currentCustomerName = customerName;
        _hasCustomerAssigned = true;

        bool isUsingGamepad = InputDeviceDetector.Instance != null && InputDeviceDetector.Instance.IsUsingGamepad;
        RefreshIdentityDisplay(isUsingGamepad);
    }

    public void ResetDisplay()
    {
        ReleaseActiveIcons();

        _currentCustomerName = null;
        _hasCustomerAssigned = false;

        if (_customerNameText != null)
        {
            _customerNameText.gameObject.SetActive(_isNameInitiallyActive);
        }

        if (_comboContainer != null)
        {
            _comboContainer.SetActive(false);
        }

        _displayedStarCount = -1;
    }

    public void UpdateStarIcons(float satisfactionScore)
    {
        if (_starIcons == null)
            return;

        int activeStarCount = CalculateActiveStarCount(satisfactionScore);

        if (activeStarCount == _displayedStarCount)
            return;

        _displayedStarCount = activeStarCount;

        for (int i = 0; i < _starIcons.Length; i++)
        {
            if (_starIcons[i] != null)
            {
                _starIcons[i].SetActive(i < activeStarCount);
            }
        }
    }

    private void HandleDeviceChanged(bool isUsingGamepad)
    {
        if (!_hasCustomerAssigned)
            return;

        RefreshIdentityDisplay(isUsingGamepad);
    }

    private void RefreshIdentityDisplay(bool isUsingGamepad)
    {
        if (_customerNameText != null)
        {
            _customerNameText.text = _currentCustomerName;
            _customerNameText.gameObject.SetActive(!isUsingGamepad);
        }

        if (_comboContainer != null)
        {
            _comboContainer.SetActive(isUsingGamepad);
        }

        if (isUsingGamepad)
        {
            ApplyComboIcons(_currentCustomerName);
        }
    }

    private void ApplyComboIcons(string customerName)
    {
        if (_comboButtonIcons == null || string.IsNullOrEmpty(customerName))
            return;

        if (!DeliveryOrderUI.ComboByCustomerName.TryGetValue(customerName, out DeliveryOrderUI.ComboButton[] sequence))
            return;

        for (int i = 0; i < _comboButtonIcons.Length; i++)
        {
            if (_comboButtonIcons[i] == null)
                continue;

            bool hasButton = i < sequence.Length;
            _comboButtonIcons[i].gameObject.SetActive(hasButton);

            if (hasButton)
            {
                _comboButtonIcons[i].sprite = GetSpriteForComboButton(sequence[i]);
            }
        }
    }

    private Sprite GetSpriteForComboButton(DeliveryOrderUI.ComboButton button)
    {
        switch (button)
        {
            case DeliveryOrderUI.ComboButton.LT:
                return _leftTriggerSprite;
            case DeliveryOrderUI.ComboButton.RT:
                return _rightTriggerSprite;
            case DeliveryOrderUI.ComboButton.X:
                return _xButtonSprite;
            case DeliveryOrderUI.ComboButton.Y:
                return _yButtonSprite;
            default:
                return null;
        }
    }

    private void DestroyPlaceholderIcons()
    {
        if (_orderContainer == null)
            return;

        for (int i = _orderContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(_orderContainer.GetChild(i).gameObject);
        }
    }

    private GameObject AcquireIcon()
    {
        GameObject icon = _inactiveIcons.Count > 0
            ? _inactiveIcons.Pop()
            : Instantiate(_colorIconPrefab, _orderContainer);

        icon.SetActive(true);
        _activeIcons.Add(icon);

        return icon;
    }

    private void ReleaseActiveIcons()
    {
        for (int i = 0; i < _activeIcons.Count; i++)
        {
            _activeIcons[i].SetActive(false);
            _inactiveIcons.Push(_activeIcons[i]);
        }

        _activeIcons.Clear();
    }

    private int CalculateActiveStarCount(float satisfactionScore)
    {
        int activeStarCount = 1;

        for (int i = 0; i < StarScoreThresholds.Length; i++)
        {
            if (satisfactionScore >= StarScoreThresholds[i])
            {
                activeStarCount++;
            }
        }

        return activeStarCount;
    }

    private Sprite GetSpriteForColor(SphereColor color)
    {
        switch (color)
        {
            case SphereColor.Red:
                return _coffeeSprite;
            case SphereColor.Blue:
                return _milkshakeSprite;
            case SphereColor.Green:
                return _cupcakeSprite;
            default:
                return null;
        }
    }
}