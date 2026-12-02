using System;
using System.Collections.Generic;
using UnityEngine;

public class Customer : MonoBehaviour
{
    private const float MaxSatisfactionScore = 100f;
    private const float StartingSatisfactionScore = 80f;
    private const float OrderTakenSatisfactionBonus = 30f;
    private const float RotationSpeed = 10f;
    private const float ArrivalDistance = 0.05f;
    private const float RotationSqrMagnitudeThreshold = 0.01f;
    private const string DefaultCustomerName = "Customer";

    private static readonly Dictionary<string, SphereColor[]> PredefinedOrdersByName =
        new Dictionary<string, SphereColor[]>
        {
            { "Michelle", new[] { SphereColor.Red, SphereColor.Green } },
            { "Diego", new[] { SphereColor.Blue } },
            { "Daniel", new[] { SphereColor.Red } },
            { "Omar", new[] { SphereColor.Red, SphereColor.Blue } },
            { "Valentina", new[] { SphereColor.Blue, SphereColor.Green } },
            { "Carlos", new[] { SphereColor.Red, SphereColor.Red } },
            { "Aime", new[] { SphereColor.Green } },
            { "Mateo", new[] { SphereColor.Red, SphereColor.Blue, SphereColor.Green } },
            { "Elena", new[] { SphereColor.Blue, SphereColor.Blue } },
            { "Andres", new[] { SphereColor.Red, SphereColor.Red, SphereColor.Green } }
        };

    [SerializeField] private float _moveSpeed = 2f;
    [SerializeField] private Transform _exitPoint;
    [SerializeField] private CustomerOrderDisplay _orderDisplay;
    [SerializeField]
    private string[] _customerNames =
    {
        "Daniel", "Omar", "Valentina", "Carlos", "Aime",
        "Mateo", "Michelle", "Diego", "Elena", "Andres"
    };

    private readonly List<SphereColor> _pendingOrder = new List<SphereColor>();

    private string _customerName;
    private Vector3 _targetPosition;
    private CustomerState _state;
    private bool _wasSatisfied;
    private float _patienceSeconds;
    private float _satisfactionScore = StartingSatisfactionScore;
    private float _satisfactionDecayPerSecond;

    public string CustomerName => _customerName;
    public float SatisfactionScore => _satisfactionScore;
    public CustomerState State => _state;
    public IReadOnlyList<SphereColor> PendingOrder => _pendingOrder;

    public event Action<Customer, bool> OnCustomerLeft;
    public event Action<Customer> OnArrivedAtOrderTable;

    public void Initialize(Transform registerPoint, Transform exitPoint, float patienceSeconds, int maxItemsPerOrder)
    {
        _targetPosition = registerPoint != null ? registerPoint.position : transform.position;
        _exitPoint = exitPoint;
        _patienceSeconds = patienceSeconds;
        _customerName = PickRandomCustomerName();

        GenerateOrder(maxItemsPerOrder);
        _state = CustomerState.MovingToPoint;

        ChangeSatisfactionScore(0f);
    }

    public void ChangeSatisfactionScore(float amount)
    {
        _satisfactionScore = Mathf.Clamp(_satisfactionScore + amount, 0f, MaxSatisfactionScore);

        if (_orderDisplay != null)
        {
            _orderDisplay.UpdateStarIcons(_satisfactionScore);
        }
    }

    public void MoveToRegisterQueuePosition(Vector3 queuePosition)
    {
        bool isPastRegisterQueue =
            _state == CustomerState.Leaving ||
            _state == CustomerState.MovingToWaitingPoint ||
            _state == CustomerState.WaitingForOrder ||
            _state == CustomerState.MovingToOrderTable;

        if (isPastRegisterQueue)
            return;

        _targetPosition = queuePosition;
        _state = CustomerState.MovingToPoint;
    }

    public void MoveToWaitingAreaPosition(Vector3 waitingPosition)
    {
        if (_state == CustomerState.Leaving)
            return;

        _targetPosition = waitingPosition;
        _state = CustomerState.MovingToWaitingPoint;
    }

    public void CallToOrderTable(Transform orderTablePoint)
    {
        if (_state != CustomerState.WaitingForOrder || orderTablePoint == null)
            return;

        _targetPosition = orderTablePoint.position;
        _state = CustomerState.MovingToOrderTable;

        CompleteTutorialStep(TutorialStep.ServeCustomer);
    }

    public void TakeOrderFromRegister()
    {
        if (_state != CustomerState.WaitingAtRegister)
            return;

        ChangeSatisfactionScore(OrderTakenSatisfactionBonus);

        if (CustomerManager.Instance != null)
        {
            CustomerManager.Instance.RefreshCustomerPatience(this, _patienceSeconds);

            float totalPatienceSeconds = CustomerManager.Instance.CalculateTotalPatience(_pendingOrder.Count, _patienceSeconds);
            _satisfactionDecayPerSecond = _satisfactionScore / totalPatienceSeconds;
        }

        if (_orderDisplay != null)
        {
            _orderDisplay.ShowCustomerName(_customerName);
            _orderDisplay.ShowOrder(_pendingOrder);
        }

        if (CustomerManager.Instance != null)
        {
            CustomerManager.Instance.ServeCustomerAtRegister(this);
        }

        CompleteTutorialStep(TutorialStep.TakeOrder);
    }

    public void LeaveStore(bool wasSatisfied)
    {
        _wasSatisfied = wasSatisfied;
        _state = CustomerState.Leaving;

        if (!wasSatisfied && ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(_satisfactionScore);
            Debug.Log($"The customer left without an order. Added {_satisfactionScore} points.");
        }
    }

    private void Update()
    {
        if (!IsGameplayActive())
            return;

        ApplySatisfactionDecay();

        if (_orderDisplay != null)
        {
            _orderDisplay.UpdateStarIcons(_satisfactionScore);
        }

        switch (_state)
        {
            case CustomerState.MovingToPoint:
                MoveTowardsPosition(_targetPosition, HandleArrivedAtRegister);
                break;

            case CustomerState.MovingToWaitingPoint:
                MoveTowardsPosition(_targetPosition, HandleArrivedAtWaitingPoint);
                break;

            case CustomerState.MovingToOrderTable:
                MoveTowardsPosition(_targetPosition, HandleArrivedAtOrderTable);
                break;

            case CustomerState.Leaving:
                if (_exitPoint != null)
                {
                    MoveTowardsPosition(_exitPoint.position, HandleArrivedAtExit);
                }
                break;
        }
    }

    private bool IsGameplayActive()
    {
        return GameManager.Instance != null && GameManager.Instance.IsGameplayActive;
    }

    private void ApplySatisfactionDecay()
    {
        bool isWaiting = _state == CustomerState.WaitingAtRegister || _state == CustomerState.WaitingForOrder;

        if (!isWaiting)
            return;

        _satisfactionScore = Mathf.Max(0f, _satisfactionScore - _satisfactionDecayPerSecond * Time.deltaTime);
    }

    private void MoveTowardsPosition(Vector3 targetPosition, Action onArrived)
    {
        targetPosition.y = transform.position.y;

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, _moveSpeed * Time.deltaTime);

        Vector3 direction = targetPosition - transform.position;

        if (direction.sqrMagnitude > RotationSqrMagnitudeThreshold)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, RotationSpeed * Time.deltaTime);
        }

        if (Vector3.Distance(transform.position, targetPosition) < ArrivalDistance)
        {
            onArrived?.Invoke();
        }
    }

    private void HandleArrivedAtRegister()
    {
        _state = CustomerState.WaitingAtRegister;
        _satisfactionDecayPerSecond = _satisfactionScore / _patienceSeconds;

        if (CustomerManager.Instance != null)
        {
            CustomerManager.Instance.StartTrackingCustomer(this, _patienceSeconds);
        }
    }

    private void HandleArrivedAtWaitingPoint()
    {
        _state = CustomerState.WaitingForOrder;
    }

    private void HandleArrivedAtOrderTable()
    {
        OnArrivedAtOrderTable?.Invoke(this);
        LeaveStore(true);
    }

    private void HandleArrivedAtExit()
    {
        OnCustomerLeft?.Invoke(this, _wasSatisfied);
        Destroy(gameObject);
    }

    private string PickRandomCustomerName()
    {
        if (_customerNames.Length == 0)
            return DefaultCustomerName;

        return _customerNames[UnityEngine.Random.Range(0, _customerNames.Length)];
    }

    private void GenerateOrder(int maxItemsPerOrder)
    {
        _pendingOrder.Clear();

        if (PredefinedOrdersByName.TryGetValue(_customerName, out SphereColor[] predefinedOrder))
        {
            _pendingOrder.AddRange(predefinedOrder);
            return;
        }

        int itemCount = UnityEngine.Random.Range(1, Mathf.Max(1, maxItemsPerOrder) + 1);
        int colorCount = Enum.GetValues(typeof(SphereColor)).Length;

        for (int i = 0; i < itemCount; i++)
        {
            _pendingOrder.Add((SphereColor)UnityEngine.Random.Range(0, colorCount));
        }
    }

    private void CompleteTutorialStep(TutorialStep step)
    {
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.CompleteStep(step);
        }
    }
}
