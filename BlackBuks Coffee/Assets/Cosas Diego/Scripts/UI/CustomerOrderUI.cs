using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class CustomerOrderUI : MonoBehaviour
{
    [FormerlySerializedAs("orderText")]
    [SerializeField] private TextMeshProUGUI _orderText;

    private readonly StringBuilder _orderListBuilder = new StringBuilder();

    private void Update()
    {
        if (_orderText == null)
            return;

        Customer[] customers = FindObjectsByType<Customer>(FindObjectsSortMode.None);

        _orderListBuilder.Clear();
        _orderListBuilder.Append("<b>ORDERS IN PROGRESS:</b>\n");

        bool hasWaitingCustomer = false;

        foreach (Customer customer in customers)
        {
            if (customer.State != CustomerState.WaitingForOrder)
                continue;

            hasWaitingCustomer = true;
            _orderListBuilder.Append($"- Orders: {string.Join(" + ", customer.PendingOrder)}\n");
        }

        if (!hasWaitingCustomer)
        {
            _orderListBuilder.Append("Waiting for customers...");
        }

        _orderText.text = _orderListBuilder.ToString();
    }
}
