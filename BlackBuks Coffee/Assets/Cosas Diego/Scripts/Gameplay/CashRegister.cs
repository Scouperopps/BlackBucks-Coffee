using UnityEngine;

public class CashRegister : MonoBehaviour, IInteractable
{
    public void Interact(PlayerInventory playerInventory)
    {
        if (!TryGetCustomerReadyToOrder(out Customer customer))
        {
            GameLog.Info("No customers are ready to order.");
            return;
        }

        customer.TakeOrderFromRegister();
        GameLog.Info("Order taken at the register.");

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySoundEffect(SoundEffect.TakeOrder);
        }

        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.PlayBurst(transform.position, FeedbackManager.Instance.SuccessColor);
        }
    }

    public string GetInteractionText()
    {
        if (CustomerManager.Instance == null)
            return "Register";

        return TryGetCustomerReadyToOrder(out _) ? "Take order" : "Waiting for customers...";
    }

    private bool TryGetCustomerReadyToOrder(out Customer customer)
    {
        customer = null;

        if (CustomerManager.Instance == null)
            return false;

        customer = CustomerManager.Instance.GetFirstCustomerInRegisterQueue();

        return customer != null && customer.State == CustomerState.WaitingAtRegister;
    }
}
