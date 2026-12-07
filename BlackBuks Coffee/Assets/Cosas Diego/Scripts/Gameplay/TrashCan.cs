using UnityEngine;

public class TrashCan : MonoBehaviour, IInteractable
{
    public void Interact(PlayerInventory playerInventory)
    {
        if (playerInventory == null || !playerInventory.HasAnySphere())
            return;

        playerInventory.RemoveAllSpheres();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySoundEffect(SoundEffect.DiscardItems);
        }

        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.PlayBurst(transform.position, FeedbackManager.Instance.NeutralColor);
        }
    }

    public string GetInteractionText()
    {
        return "Discard ingredients";
    }
}
