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

    public void ShowOrder(IReadOnlyList<SphereColor> order)
    {
        ClearOrder();

        foreach (SphereColor color in order)
        {
            GameObject iconObject = Instantiate(_colorIconPrefab, _orderContainer);
            Image iconImage = iconObject.GetComponent<Image>();

            iconImage.color = Color.white;
            iconImage.sprite = GetSpriteForColor(color);
        }
    }

    public void ShowCustomerName(string customerName)
    {
        if (_customerNameText == null)
            return;

        _customerNameText.text = customerName;
        _customerNameText.gameObject.SetActive(true);
    }

    public void UpdateStarIcons(float satisfactionScore)
    {
        if (_starIcons == null)
            return;

        int activeStarCount = CalculateActiveStarCount(satisfactionScore);

        for (int i = 0; i < _starIcons.Length; i++)
        {
            if (_starIcons[i] != null)
            {
                _starIcons[i].SetActive(i < activeStarCount);
            }
        }
    }

    private void ClearOrder()
    {
        if (_orderContainer == null)
            return;

        for (int i = _orderContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(_orderContainer.GetChild(i).gameObject);
        }
    }

    private int CalculateActiveStarCount(float satisfactionScore)
    {
        int activeStarCount = 1;

        foreach (float threshold in StarScoreThresholds)
        {
            if (satisfactionScore >= threshold)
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
