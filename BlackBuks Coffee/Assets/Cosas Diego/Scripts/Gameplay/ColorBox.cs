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

        PlayInteractionFeedback(wasSphereAdded);

        if (wasSphereAdded && TutorialManager.Instance != null)
        {
            TutorialManager.Instance.CompleteStep(TutorialStep.PrepareCoffee);
        }
    }

    private void PlayInteractionFeedback(bool wasSphereAdded)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySoundEffect(wasSphereAdded ? SoundEffect.PickUpItem : SoundEffect.InventoryFull);
        }

        if (FeedbackManager.Instance == null)
            return;

        Color burstColor = wasSphereAdded
            ? FeedbackManager.Instance.GetSphereColor(_sphereColor)
            : FeedbackManager.Instance.FailureColor;

        FeedbackManager.Instance.PlayBurst(transform.position, burstColor);
    }

    public string GetInteractionText()
    {
        if (_playerInventory != null && _playerInventory.IsInventoryFull())
            return "Inventory full";

        return "Pick up sphere " + _sphereColor;
    }
}
