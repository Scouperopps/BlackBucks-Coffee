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
