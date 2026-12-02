using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class MenuGamepadSelector : MonoBehaviour
{
    [FormerlySerializedAs("defaultSelectedButton")]
    [SerializeField] private Selectable _defaultSelectedButton;

    private GameObject _lastSelectedObject;
    private bool _isSubscribed;

    private void OnEnable()
    {
        _lastSelectedObject = null;

        if (InputDeviceDetector.Instance != null)
        {
            InputDeviceDetector.Instance.OnDeviceChanged += HandleDeviceChanged;
            _isSubscribed = true;
        }

        SelectDefaultButton();
        StartCoroutine(EnsureSelectionNextFrameRoutine());
    }

    private void OnDisable()
    {
        if (_isSubscribed && InputDeviceDetector.Instance != null)
        {
            InputDeviceDetector.Instance.OnDeviceChanged -= HandleDeviceChanged;
        }

        _isSubscribed = false;
    }

    private void Update()
    {
        EventSystem eventSystem = EventSystem.current;

        if (eventSystem == null)
            return;

        GameObject selectedObject = eventSystem.currentSelectedGameObject;

        if (selectedObject != null && selectedObject.activeInHierarchy)
        {
            _lastSelectedObject = selectedObject;
            return;
        }

        if (InputDeviceDetector.Instance != null && InputDeviceDetector.Instance.IsUsingGamepad)
        {
            RestoreSelection(eventSystem);
        }
    }

    public void SelectDefaultButton()
    {
        if (EventSystem.current == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);

        if (IsSelectable(_defaultSelectedButton))
        {
            _defaultSelectedButton.Select();
        }
        else
        {
            SelectFirstAvailableChild(EventSystem.current);
        }
    }

    private IEnumerator EnsureSelectionNextFrameRoutine()
    {
        yield return null;

        EventSystem eventSystem = EventSystem.current;

        if (eventSystem == null)
            yield break;

        GameObject selectedObject = eventSystem.currentSelectedGameObject;

        if (selectedObject == null || !selectedObject.activeInHierarchy)
        {
            RestoreSelection(eventSystem);
        }
    }

    private void HandleDeviceChanged(bool isUsingGamepad)
    {
        if (!isUsingGamepad || EventSystem.current == null)
            return;

        GameObject selectedObject = EventSystem.current.currentSelectedGameObject;

        if (selectedObject == null || !selectedObject.activeInHierarchy)
        {
            RestoreSelection(EventSystem.current);
        }
    }

    private void RestoreSelection(EventSystem eventSystem)
    {
        if (_lastSelectedObject != null && _lastSelectedObject.activeInHierarchy)
        {
            Selectable lastSelectable = _lastSelectedObject.GetComponent<Selectable>();

            if (IsSelectable(lastSelectable))
            {
                eventSystem.SetSelectedGameObject(_lastSelectedObject);
                return;
            }
        }

        if (IsSelectable(_defaultSelectedButton))
        {
            eventSystem.SetSelectedGameObject(_defaultSelectedButton.gameObject);
            return;
        }

        SelectFirstAvailableChild(eventSystem);
    }

    private void SelectFirstAvailableChild(EventSystem eventSystem)
    {
        Selectable[] childSelectables = GetComponentsInChildren<Selectable>(false);

        for (int i = 0; i < childSelectables.Length; i++)
        {
            if (IsSelectable(childSelectables[i]))
            {
                eventSystem.SetSelectedGameObject(childSelectables[i].gameObject);
                return;
            }
        }
    }

    private bool IsSelectable(Selectable selectable)
    {
        return selectable != null && selectable.IsActive() && selectable.IsInteractable();
    }
}
