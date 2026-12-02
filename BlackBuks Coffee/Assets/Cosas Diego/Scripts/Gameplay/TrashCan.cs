using UnityEngine;

public class TrashCan : MonoBehaviour, IInteractable
{
    public void Interact(PlayerInventory playerInventory)
    {
        if (playerInventory == null || !playerInventory.HasAnySphere())
            return;

        playerInventory.RemoveAllSpheres();
    }

    public string GetInteractionText()
    {
        return "Discard ingredients";
    }
}
