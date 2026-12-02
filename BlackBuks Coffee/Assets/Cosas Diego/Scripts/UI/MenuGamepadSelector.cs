using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class MenuGamepadSelector : MonoBehaviour
{
    [FormerlySerializedAs("defaultSelectedButton")]
    [SerializeField] private Selectable _defaultSelectedButton;

    private void OnEnable()
    {
        SelectDefaultButton();
    }

    public void SelectDefaultButton()
    {
        if (_defaultSelectedButton == null || EventSystem.current == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        _defaultSelectedButton.Select();
    }
}
