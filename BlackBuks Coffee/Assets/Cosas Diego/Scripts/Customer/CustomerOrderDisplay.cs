using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CustomerOrderDisplay : MonoBehaviour
{
    private static readonly float[] StarScoreThresholds = { 21f, 41f, 61f, 81f };

    [SerializeField] private Transform _orderContainer;
    [SerializeField] private GameObject _colorIconPrefab;
    [SerializeField] private Sprite _coffeeSprite;
    [SerializeField] private Sprite _milkshakeSprite;
    [SerializeField] private Sprite _cupcakeSprite;
    [SerializeField] private TextMeshProUGUI _customerNameText;
    [SerializeField] private GameObject[] _starIcons;

    private readonly List<GameObject> _activeIcons = new List<GameObject>(4);
    private readonly Stack<GameObject> _inactiveIcons = new Stack<GameObject>(4);

    private bool _isNameInitiallyActive;
    private int _displayedStarCount = -1;

    private void Awake()
    {
        if (_customerNameText != null)
        {
            _isNameInitiallyActive = _customerNameText.gameObject.activeSelf;
        }

        DestroyPlaceholderIcons();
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
        if (_customerNameText == null)
            return;

        _customerNameText.text = customerName;
        _customerNameText.gameObject.SetActive(true);
    }

    public void ResetDisplay()
    {
        ReleaseActiveIcons();

        if (_customerNameText != null)
        {
            _customerNameText.gameObject.SetActive(_isNameInitiallyActive);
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
