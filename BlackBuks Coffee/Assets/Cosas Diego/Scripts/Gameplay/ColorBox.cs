using UnityEngine;
using UnityEngine.Serialization;

public class ColorBox : MonoBehaviour, IInteractable
{
    [FormerlySerializedAs("sphereColor")]
    [SerializeField] private SphereColor _sphereColor;

    private PlayerInventory _playerInventory;

    private void Start()
    {
        _playerInventory = FindFirstObjectByType<PlayerInventory>();
    }

    public void Interact(PlayerInventory interactingInventory)
    {
        if (interactingInventory == null)
            return;

        bool wasSphereAdded = interactingInventory.TryAddSphere(_sphereColor);

        if (wasSphereAdded && TutorialManager.Instance != null)
        {
            TutorialManager.Instance.CompleteStep(TutorialStep.PrepareCoffee);
        }
    }

    public string GetInteractionText()
    {
        if (_playerInventory != null && _playerInventory.IsInventoryFull())
            return "Inventory full";

        return "Pick up sphere " + _sphereColor;
    }
}
