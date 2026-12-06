using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class OrderTable : MonoBehaviour, IInteractable
{
    private const float CorrectOrderScoreBonus = 10f;
    private const float WrongOrderScorePenalty = -35f;

    [Serializable]
    public class StoredOrder
    {
        public List<SphereColor> sphereColors = new List<SphereColor>();
        public string assignedCustomerName = "";
    }

    [FormerlySerializedAs("deliveryOrderUI")]
    [SerializeField] private DeliveryOrderUI _deliveryOrderUI;

    private readonly List<StoredOrder> _storedOrders = new List<StoredOrder>();

    public IReadOnlyList<StoredOrder> StoredOrders => _storedOrders;

    public string LastAssignmentMessage { get; private set; } = "";

    public void ClearStoredOrders()
    {
        _storedOrders.Clear();
        LastAssignmentMessage = "";
    }

    public string GetInteractionText()
    {
        return "Deposit order";
    }

    public void Interact(PlayerInventory playerInventory)
    {
        if (playerInventory == null)
            return;

        if (playerInventory.HasAnySphere())
        {
            DepositCarriedSpheres(playerInventory);
            return;
        }

        StoredOrder unnamedOrder = _storedOrders.Find(order => string.IsNullOrWhiteSpace(order.assignedCustomerName));

        if (unnamedOrder != null)
        {
            OpenNamingPanel(unnamedOrder);
            return;
        }

        GameLog.Info("You are not carrying spheres and there are no orders waiting for a name.");
    }

    public bool TryAssignCustomerName(StoredOrder order, string customerName)
    {
        LastAssignmentMessage = "";

        if (order == null || !_storedOrders.Contains(order))
        {
            LastAssignmentMessage = "The order is no longer available.";
            return false;
        }

        if (!string.IsNullOrWhiteSpace(order.assignedCustomerName))
        {
            LastAssignmentMessage = "This order already has a name.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(customerName))
        {
            LastAssignmentMessage = "Type the customer name.";
            return false;
        }

        if (CustomerManager.Instance == null)
        {
            LastAssignmentMessage = "The customer system was not found.";
            return false;
        }

        Customer customer = CustomerManager.Instance.FindWaitingCustomerByName(customerName);

        if (customer == null)
        {
            LastAssignmentMessage = "No customer with that name is waiting.";
            return false;
        }

        bool isOrderCorrect = DoesDeliveredOrderMatchRequestedOrder(order.sphereColors, customer.PendingOrder);

        order.assignedCustomerName = customer.CustomerName;
        RegisterOrderPickupCallback(customer, order, isOrderCorrect);

        CustomerManager.Instance.RemoveCustomerFromWaitingList(customer);
        customer.CallToOrderTable(transform);

        LastAssignmentMessage = $"Order assigned to {customer.CustomerName}.";
        GameLog.Info(LastAssignmentMessage);

        return true;
    }

    private void DepositCarriedSpheres(PlayerInventory playerInventory)
    {
        List<SphereColor> carriedColors = new List<SphereColor>(playerInventory.CarriedSpheres);

        StoredOrder newOrder = new StoredOrder();
        newOrder.sphereColors.AddRange(carriedColors);

        foreach (SphereColor color in carriedColors)
        {
            if (!playerInventory.TryRemoveSphere(color))
            {
                Debug.LogError("A sphere could not be transferred to the order table.");
                return;
            }
        }

        _storedOrders.Add(newOrder);

        GameLog.Info(
            $"Order deposited. Spheres: {string.Join(" + ", newOrder.sphereColors)}. " +
            $"Stored orders: {_storedOrders.Count}");

        OpenNamingPanel(newOrder);
    }

    private void OpenNamingPanel(StoredOrder order)
    {
        if (_deliveryOrderUI == null)
        {
            Debug.LogError("DeliveryOrderUI is not assigned in the OrderTable.");
            return;
        }

        _deliveryOrderUI.OpenForOrder(this, order);
    }

    private void RegisterOrderPickupCallback(Customer customer, StoredOrder order, bool isOrderCorrect)
    {
        Action<Customer> handleCustomerArrived = null;

        handleCustomerArrived = arrivedCustomer =>
        {
            arrivedCustomer.OnArrivedAtOrderTable -= handleCustomerArrived;
            _storedOrders.Remove(order);

            float scoreChange = isOrderCorrect ? CorrectOrderScoreBonus : WrongOrderScorePenalty;
            arrivedCustomer.ChangeSatisfactionScore(scoreChange);

            GameLog.Info(
                $"{(isOrderCorrect ? "Correct order" : "Wrong order")} ({scoreChange:+0;-0} points). " +
                $"Final customer score: {arrivedCustomer.SatisfactionScore}");

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddScore(arrivedCustomer.SatisfactionScore);
            }

            GameLog.Info($"Customer {arrivedCustomer.CustomerName} picked up the order.");
        };

        customer.OnArrivedAtOrderTable += handleCustomerArrived;
    }

    private bool DoesDeliveredOrderMatchRequestedOrder(List<SphereColor> deliveredColors, IReadOnlyList<SphereColor> requestedColors)
    {
        if (deliveredColors.Count != requestedColors.Count)
            return false;

        List<SphereColor> remainingRequestedColors = new List<SphereColor>(requestedColors);

        foreach (SphereColor color in deliveredColors)
        {
            if (!remainingRequestedColors.Remove(color))
                return false;
        }

        return true;
    }
}
