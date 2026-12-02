using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class CustomerOrderUI : MonoBehaviour
{
    private const string Header = "<b>ORDERS IN PROGRESS:</b>\n";
    private const string EmptyMessage = "Waiting for customers...";

    [FormerlySerializedAs("orderText")]
    [SerializeField] private TextMeshProUGUI _orderText;

    private readonly StringBuilder _orderListBuilder = new StringBuilder(128);
    private int _lastStateVersion = -1;

    private void OnEnable()
    {
        _lastStateVersion = -1;
    }

    private void Update()
    {
        if (_orderText == null || _lastStateVersion == Customer.StateVersion)
            return;

        if (CustomerManager.Instance == null)
            return;

        _lastStateVersion = Customer.StateVersion;
        RebuildOrderList(CustomerManager.Instance.WaitingCustomers);
    }

    private void RebuildOrderList(System.Collections.Generic.IReadOnlyList<Customer> waitingCustomers)
    {
        _orderListBuilder.Clear();
        _orderListBuilder.Append(Header);

        bool hasWaitingCustomer = false;

        for (int i = 0; i < waitingCustomers.Count; i++)
        {
            Customer customer = waitingCustomers[i];

            if (customer == null || customer.State != CustomerState.WaitingForOrder)
                continue;

            hasWaitingCustomer = true;
            AppendCustomerOrder(customer);
        }

        if (!hasWaitingCustomer)
        {
            _orderListBuilder.Append(EmptyMessage);
        }

        _orderText.text = _orderListBuilder.ToString();
    }

    private void AppendCustomerOrder(Customer customer)
    {
        _orderListBuilder.Append("- Orders: ");

        for (int i = 0; i < customer.PendingOrder.Count; i++)
        {
            if (i > 0)
            {
                _orderListBuilder.Append(" + ");
            }

            _orderListBuilder.Append(customer.PendingOrder[i].ToString());
        }

        _orderListBuilder.Append('\n');
    }
}
