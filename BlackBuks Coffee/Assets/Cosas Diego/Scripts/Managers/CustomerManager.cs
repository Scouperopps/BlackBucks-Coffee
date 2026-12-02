using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class CustomerManager : Singleton<CustomerManager>
{
    private class TrackedCustomer
    {
        public Customer customer;
        public float remainingPatienceSeconds;
        public float initialPatienceSeconds;
        public CustomerMood lastMood = CustomerMood.Happy;
    }

    private const float MinimumPatienceSeconds = 0.01f;

    [FormerlySerializedAs("registerPoint")]
    [SerializeField] private Transform _registerPoint;
    [FormerlySerializedAs("waitingPoint")]
    [SerializeField] private Transform _waitingPoint;
    [FormerlySerializedAs("registerLineDirection")]
    [SerializeField] private Vector3 _registerLineDirection = new Vector3(0, 0, -1);
    [FormerlySerializedAs("waitingLineDirection")]
    [SerializeField] private Vector3 _waitingLineDirection = new Vector3(1, 0, 0);
    [FormerlySerializedAs("registerSpacing")]
    [SerializeField] private float _registerSpacing = 1.5f;
    [FormerlySerializedAs("waitingSpacing")]
    [SerializeField] private float _waitingSpacing = 1.5f;
    [FormerlySerializedAs("_extraTimePerItem")]
    [SerializeField] private float _extraPatiencePerExtraItem = 5f;
    [FormerlySerializedAs("_impatientThreshold")]
    [SerializeField] private float _impatientPatienceRatio = 0.5f;
    [FormerlySerializedAs("_angryThreshold")]
    [SerializeField] private float _angryPatienceRatio = 0.2f;

    private readonly List<Customer> _registerQueue = new List<Customer>();
    private readonly List<Customer> _waitingCustomers = new List<Customer>();
    private readonly List<TrackedCustomer> _trackedCustomers = new List<TrackedCustomer>();

    public IReadOnlyList<Customer> WaitingCustomers => _waitingCustomers;

    public event Action<Customer, CustomerMood> OnCustomerMoodChanged;

    private void Update()
    {
        if (!GameManager.IsGameplayActiveNow)
            return;

        for (int i = _trackedCustomers.Count - 1; i >= 0; i--)
        {
            TrackedCustomer tracked = _trackedCustomers[i];

            if (tracked.customer == null)
            {
                _trackedCustomers.RemoveAt(i);
                continue;
            }

            if (!IsCustomerWaiting(tracked.customer))
                continue;

            tracked.remainingPatienceSeconds -= Time.deltaTime;

            float remainingPatienceRatio = tracked.remainingPatienceSeconds / tracked.initialPatienceSeconds;
            CustomerMood mood = GetMood(remainingPatienceRatio);

            if (mood != tracked.lastMood)
            {
                tracked.lastMood = mood;
                OnCustomerMoodChanged?.Invoke(tracked.customer, mood);
            }

            if (tracked.remainingPatienceSeconds <= 0f)
            {
                tracked.customer.LeaveStore(false);
            }
        }
    }

    public void AddCustomerToRegisterQueue(Customer customer)
    {
        if (customer == null || _registerQueue.Contains(customer))
            return;

        _registerQueue.Add(customer);
        UpdateRegisterQueuePositions();
    }

    public bool CanServeCustomerAtRegister(Customer customer)
    {
        return _registerQueue.Count > 0 && _registerQueue[0] == customer;
    }

    public Customer GetFirstCustomerInRegisterQueue()
    {
        return _registerQueue.Count > 0 ? _registerQueue[0] : null;
    }

    public void ServeCustomerAtRegister(Customer customer)
    {
        if (!CanServeCustomerAtRegister(customer))
            return;

        _registerQueue.RemoveAt(0);
        UpdateRegisterQueuePositions();

        if (!_waitingCustomers.Contains(customer))
        {
            _waitingCustomers.Add(customer);
        }

        UpdateWaitingPositions();
    }

    public Customer FindWaitingCustomerByName(string customerName)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            return null;

        string searchedName = customerName.Trim();

        foreach (Customer customer in _waitingCustomers)
        {
            if (customer == null || customer.State != CustomerState.WaitingForOrder)
                continue;

            if (string.Equals(customer.CustomerName.Trim(), searchedName, StringComparison.OrdinalIgnoreCase))
                return customer;
        }

        return null;
    }

    public void RemoveCustomerFromWaitingList(Customer customer)
    {
        if (customer == null)
            return;

        if (_waitingCustomers.Remove(customer))
        {
            UpdateWaitingPositions();
        }
    }

    public void StartTrackingCustomer(Customer customer, float basePatienceSeconds)
    {
        if (customer == null || FindTrackedCustomer(customer) != null)
            return;

        _trackedCustomers.Add(new TrackedCustomer
        {
            customer = customer,
            remainingPatienceSeconds = basePatienceSeconds,
            initialPatienceSeconds = Mathf.Max(MinimumPatienceSeconds, basePatienceSeconds)
        });

        customer.OnCustomerLeft += HandleCustomerLeft;
    }

    public void RefreshCustomerPatience(Customer customer, float basePatienceSeconds)
    {
        TrackedCustomer tracked = FindTrackedCustomer(customer);

        if (tracked == null)
            return;

        float totalPatienceSeconds = CalculateTotalPatience(customer.PendingOrder.Count, basePatienceSeconds);

        tracked.remainingPatienceSeconds = totalPatienceSeconds;
        tracked.initialPatienceSeconds = Mathf.Max(MinimumPatienceSeconds, totalPatienceSeconds);
        tracked.lastMood = CustomerMood.Happy;
    }

    public float CalculateTotalPatience(int orderItemCount, float basePatienceSeconds)
    {
        int extraItemCount = Mathf.Max(0, orderItemCount - 1);
        return basePatienceSeconds + _extraPatiencePerExtraItem * extraItemCount;
    }

    public void ClearAllCustomers()
    {
        foreach (TrackedCustomer tracked in _trackedCustomers)
        {
            if (tracked.customer != null)
            {
                tracked.customer.OnCustomerLeft -= HandleCustomerLeft;
            }
        }

        _registerQueue.Clear();
        _waitingCustomers.Clear();
        _trackedCustomers.Clear();
    }

    private bool IsCustomerWaiting(Customer customer)
    {
        return customer.State == CustomerState.WaitingForOrder ||
               customer.State == CustomerState.WaitingAtRegister;
    }

    private TrackedCustomer FindTrackedCustomer(Customer customer)
    {
        foreach (TrackedCustomer tracked in _trackedCustomers)
        {
            if (tracked.customer == customer)
                return tracked;
        }

        return null;
    }

    private void UpdateRegisterQueuePositions()
    {
        Vector3 basePosition = _registerPoint != null ? _registerPoint.position : Vector3.zero;

        for (int i = 0; i < _registerQueue.Count; i++)
        {
            Vector3 targetPosition = basePosition + _registerLineDirection.normalized * (i * _registerSpacing);
            _registerQueue[i].MoveToRegisterQueuePosition(targetPosition);
        }
    }

    private void UpdateWaitingPositions()
    {
        Vector3 basePosition = _waitingPoint != null ? _waitingPoint.position : Vector3.zero;

        for (int i = 0; i < _waitingCustomers.Count; i++)
        {
            Vector3 targetPosition = basePosition + _waitingLineDirection.normalized * (i * _waitingSpacing);
            _waitingCustomers[i].MoveToWaitingAreaPosition(targetPosition);
        }
    }

    private CustomerMood GetMood(float remainingPatienceRatio)
    {
        if (remainingPatienceRatio <= _angryPatienceRatio)
            return CustomerMood.Angry;

        if (remainingPatienceRatio <= _impatientPatienceRatio)
            return CustomerMood.Impatient;

        return CustomerMood.Happy;
    }

    private void HandleCustomerLeft(Customer customer, bool wasSatisfied)
    {
        RemoveTrackedCustomer(customer);
    }

    private void RemoveTrackedCustomer(Customer customer)
    {
        if (customer == null)
            return;

        customer.OnCustomerLeft -= HandleCustomerLeft;

        _registerQueue.Remove(customer);
        _waitingCustomers.Remove(customer);

        UpdateRegisterQueuePositions();
        UpdateWaitingPositions();

        for (int i = _trackedCustomers.Count - 1; i >= 0; i--)
        {
            if (_trackedCustomers[i].customer == customer)
            {
                _trackedCustomers.RemoveAt(i);
            }
        }
    }
}
