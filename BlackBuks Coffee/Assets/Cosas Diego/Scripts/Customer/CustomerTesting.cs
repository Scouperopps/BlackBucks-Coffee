using System;
using System.Collections.Generic;
using UnityEngine;

public class Customer : MonoBehaviour
{
    private const float MaxSatisfactionScore = 100f;
    private const float StartingSatisfactionScore = 80f;
    private const float OrderTakenSatisfactionBonus = 30f;
    private const float RotationSpeed = 10f;
    private const float ArrivalDistanceSqr = 0.05f * 0.05f;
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

    private Transform _transform;
    private Action<Customer> _releaseHandler;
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

    public static int StateVersion { get; private set; }

    public static void NotifyStateChanged()
    {
        StateVersion++;
    }

    private void Awake()
    {
        _transform = transform;
    }

    public void SetReleaseHandler(Action<Customer> releaseHandler)
    {
        _releaseHandler = releaseHandler;
    }

    public void Initialize(Transform registerPoint, Transform exitPoint, float patienceSeconds, int maxItemsPerOrder)
    {
        Initialize(registerPoint, exitPoint, patienceSeconds, maxItemsPerOrder, null);
    }

    public void Initialize(Transform registerPoint, Transform exitPoint, float patienceSeconds, int maxItemsPerOrder, string forcedCustomerName)
    {
        ResetRuntimeState();

        _targetPosition = registerPoint != null ? registerPoint.position : _transform.position;
        _exitPoint = exitPoint;
        _patienceSeconds = patienceSeconds;
        _customerName = string.IsNullOrEmpty(forcedCustomerName) ? PickRandomCustomerName() : forcedCustomerName;

        GenerateOrder(maxItemsPerOrder);
        SetState(CustomerState.MovingToPoint);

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
        SetState(CustomerState.MovingToPoint);
    }

    public void MoveToWaitingAreaPosition(Vector3 waitingPosition)
    {
        if (_state == CustomerState.Leaving)
            return;

        _targetPosition = waitingPosition;
        SetState(CustomerState.MovingToWaitingPoint);
    }

    public void CallToOrderTable(Transform orderTablePoint)
    {
        if (_state != CustomerState.WaitingForOrder || orderTablePoint == null)
            return;

        _targetPosition = orderTablePoint.position;
        SetState(CustomerState.MovingToOrderTable);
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
    }

    public void LeaveStore(bool wasSatisfied)
    {
        _wasSatisfied = wasSatisfied;
        SetState(CustomerState.Leaving);

        if (!wasSatisfied && ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(_satisfactionScore);
            GameLog.Info($"The customer left without an order. Added {_satisfactionScore} points.");
        }
    }

    private void Update()
    {
        if (!GameManager.IsGameplayActiveNow)
            return;

        if (ApplySatisfactionDecay() && _orderDisplay != null)
        {
            _orderDisplay.UpdateStarIcons(_satisfactionScore);
        }

        switch (_state)
        {
            case CustomerState.MovingToPoint:
                if (MoveTowardsPosition(_targetPosition))
                {
                    HandleArrivedAtRegister();
                }
                break;

            case CustomerState.MovingToWaitingPoint:
                if (MoveTowardsPosition(_targetPosition))
                {
                    HandleArrivedAtWaitingPoint();
                }
                break;

            case CustomerState.MovingToOrderTable:
                if (MoveTowardsPosition(_targetPosition))
                {
                    HandleArrivedAtOrderTable();
                }
                break;

            case CustomerState.Leaving:
                if (_exitPoint != null && MoveTowardsPosition(_exitPoint.position))
                {
                    HandleArrivedAtExit();
                }
                break;
        }
    }

    private bool ApplySatisfactionDecay()
    {
        bool isWaiting = _state == CustomerState.WaitingAtRegister || _state == CustomerState.WaitingForOrder;

        if (!isWaiting || _satisfactionScore <= 0f)
            return false;

        _satisfactionScore = Mathf.Max(0f, _satisfactionScore - _satisfactionDecayPerSecond * Time.deltaTime);
        return true;
    }

    private bool MoveTowardsPosition(Vector3 targetPosition)
    {
        Vector3 currentPosition = _transform.position;
        targetPosition.y = currentPosition.y;

        Vector3 newPosition = Vector3.MoveTowards(currentPosition, targetPosition, _moveSpeed * Time.deltaTime);
        _transform.position = newPosition;

        Vector3 direction = targetPosition - newPosition;
        float remainingSqrDistance = direction.sqrMagnitude;

        if (remainingSqrDistance > RotationSqrMagnitudeThreshold)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            _transform.rotation = Quaternion.Slerp(_transform.rotation, targetRotation, RotationSpeed * Time.deltaTime);
        }

        return remainingSqrDistance < ArrivalDistanceSqr;
    }

    private void HandleArrivedAtRegister()
    {
        SetState(CustomerState.WaitingAtRegister);
        _satisfactionDecayPerSecond = _satisfactionScore / _patienceSeconds;

        if (CustomerManager.Instance != null)
        {
            CustomerManager.Instance.StartTrackingCustomer(this, _patienceSeconds);
        }
    }

    private void HandleArrivedAtWaitingPoint()
    {
        SetState(CustomerState.WaitingForOrder);
    }

    private void HandleArrivedAtOrderTable()
    {
        OnArrivedAtOrderTable?.Invoke(this);
        LeaveStore(true);
    }

    private void HandleArrivedAtExit()
    {
        OnCustomerLeft?.Invoke(this, _wasSatisfied);

        if (_releaseHandler != null)
        {
            _releaseHandler(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void SetState(CustomerState newState)
    {
        if (_state == newState)
            return;

        _state = newState;
        StateVersion++;
    }

    private void ResetRuntimeState()
    {
        OnCustomerLeft = null;
        OnArrivedAtOrderTable = null;

        _wasSatisfied = false;
        _satisfactionScore = StartingSatisfactionScore;
        _satisfactionDecayPerSecond = 0f;

        if (_orderDisplay != null)
        {
            _orderDisplay.ResetDisplay();
        }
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

}
