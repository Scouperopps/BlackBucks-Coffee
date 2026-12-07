using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class TutorialManager : Singleton<TutorialManager>
{
    private const float TutorialCustomerPatienceSeconds = 999f;
    private const int TutorialCustomerMaxItems = 3;
    private const float FirstCustomerDelaySeconds = 1f;
    private const float NextCustomerDelaySeconds = 1.5f;

    [SerializeField] private Customer _tutorialCustomerPrefab;
    [FormerlySerializedAs("_spawnPoint")]
    [SerializeField] private Transform _customerSpawnPoint;
    [SerializeField] private Transform _registerPoint;
    [SerializeField] private Transform _exitPoint;
    [SerializeField] private string[] _tutorialCustomerNames = { "Daniel", "Omar", "Mateo" };
    [SerializeField] private bool _lockMovementUntilFirstCustomerArrives = true;
    [SerializeField] private float _autoRedirectDelay = 2.5f;

    private readonly List<StationHighlight> _registerHighlights = new List<StationHighlight>();
    private readonly List<StationHighlight> _orderTableHighlights = new List<StationHighlight>();
    private readonly List<StationHighlight> _trashHighlights = new List<StationHighlight>();
    private readonly List<StationHighlight> _colorBoxHighlights = new List<StationHighlight>();
    private readonly List<SphereColor> _colorBoxColors = new List<SphereColor>();
    private readonly List<StationHighlight> _litHighlights = new List<StationHighlight>();
    private readonly int[] _neededColorCounts = new int[Enum.GetValues(typeof(SphereColor)).Length];
    private readonly int[] _carriedColorCounts = new int[Enum.GetValues(typeof(SphereColor)).Length];

    private TutorialStep _currentStep = TutorialStep.CustomerArriving;
    private Customer _activeCustomer;
    private PlayerInventory _playerInventory;
    private OrderTable[] _orderTables = new OrderTable[0];
    private int _nextCustomerIndex;
    private int _servedCustomerCount;
    private int _currentTargetKey = -1;
    private float _spawnTimer;
    private float _completionTimer;
    private bool _isTutorialActive;

    public TutorialStep CurrentStep => _currentStep;
    public bool IsTutorialActive => _isTutorialActive;
    public int TotalCustomerCount => _tutorialCustomerNames.Length;
    public int CurrentCustomerNumber => Mathf.Min(_servedCustomerCount + (_activeCustomer != null ? 1 : 0), TotalCustomerCount);

    public bool IsMovementLocked =>
        _isTutorialActive &&
        _lockMovementUntilFirstCustomerArrives &&
        _servedCustomerCount == 0 &&
        (_activeCustomer == null || _currentStep == TutorialStep.CustomerArriving);

    public event Action<TutorialStep> OnTutorialStepChanged;
    public event Action OnTutorialCompleted;

    public void StartTutorialSequence()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Tutorial)
        {
            GameManager.Instance.OpenTutorial();
            return;
        }

        BeginTutorial();
    }

    public void BeginTutorial()
    {
        Time.timeScale = 1f;

        StopTutorial();

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.ResetSceneState();
        }

        CacheStationsAndHighlights();

        _playerInventory = FindFirstObjectByType<PlayerInventory>();
        _nextCustomerIndex = 0;
        _servedCustomerCount = 0;
        _currentTargetKey = -1;
        _spawnTimer = FirstCustomerDelaySeconds;
        _isTutorialActive = true;

        SetStep(TutorialStep.CustomerArriving, true);
    }

    public void StopTutorial(bool shouldResetScene = true)
    {
        if (!_isTutorialActive)
            return;

        _isTutorialActive = false;

        DestroyActiveCustomer();
        ApplyTarget(-1, null);

        if (shouldResetScene && LevelManager.Instance != null)
        {
            LevelManager.Instance.ResetSceneState();
        }
    }

    public void FinishTutorialAndGoToLevels()
    {
        StopTutorial();
        OnTutorialCompleted?.Invoke();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OpenLevelSelection();
        }
    }

    public void CancelTutorial()
    {
        StopTutorial();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.CloseTutorial();
        }
    }

    private void Update()
    {
        if (!_isTutorialActive)
            return;

        if (GameManager.Instance != null &&
            GameManager.Instance.CurrentState != GameState.Tutorial &&
            !GameManager.Instance.IsTutorialPaused)
        {
            StopTutorial(false);
            return;
        }

        if (!GameManager.IsGameplayActiveNow)
            return;

        if (_currentStep == TutorialStep.Completed)
        {
            UpdateCompletionCountdown();
            return;
        }

        if (_activeCustomer == null)
        {
            UpdateSpawnCountdown();
            return;
        }

        EvaluateTutorialState();
    }

    private void UpdateSpawnCountdown()
    {
        _spawnTimer -= Time.deltaTime;

        if (_spawnTimer <= 0f)
        {
            SpawnNextCustomer();
        }
    }

    private void UpdateCompletionCountdown()
    {
        _completionTimer -= Time.deltaTime;

        if (_completionTimer <= 0f)
        {
            FinishTutorialAndGoToLevels();
        }
    }

    private void SpawnNextCustomer()
    {
        if (_nextCustomerIndex >= _tutorialCustomerNames.Length)
        {
            CompleteTutorial();
            return;
        }

        if (_tutorialCustomerPrefab == null || _customerSpawnPoint == null)
        {
            Debug.LogError("[TutorialManager] The customer prefab or spawn point is not assigned.");
            _isTutorialActive = false;
            return;
        }

        _activeCustomer = Instantiate(
            _tutorialCustomerPrefab,
            _customerSpawnPoint.position,
            _customerSpawnPoint.rotation);

        _activeCustomer.Initialize(
            _registerPoint,
            _exitPoint,
            TutorialCustomerPatienceSeconds,
            TutorialCustomerMaxItems,
            _tutorialCustomerNames[_nextCustomerIndex]);

        _activeCustomer.OnCustomerLeft += HandleTutorialCustomerLeft;
        _nextCustomerIndex++;

        if (CustomerManager.Instance != null)
        {
            CustomerManager.Instance.AddCustomerToRegisterQueue(_activeCustomer);
        }

        SetStep(TutorialStep.CustomerArriving, true);
    }

    private void HandleTutorialCustomerLeft(Customer customer, bool wasSatisfied)
    {
        customer.OnCustomerLeft -= HandleTutorialCustomerLeft;

        if (customer == _activeCustomer)
        {
            _activeCustomer = null;
        }

        _servedCustomerCount++;
        ApplyTarget(-1, null);

        if (_nextCustomerIndex >= _tutorialCustomerNames.Length)
        {
            CompleteTutorial();
            return;
        }

        _spawnTimer = NextCustomerDelaySeconds;
    }

    private void CompleteTutorial()
    {
        ApplyTarget(-1, null);
        _completionTimer = _autoRedirectDelay;
        SetStep(TutorialStep.Completed, true);
    }

    private void EvaluateTutorialState()
    {
        switch (_activeCustomer.State)
        {
            case CustomerState.MovingToPoint:
                SetStep(TutorialStep.CustomerArriving, false);
                ApplyTarget(-1, null);
                break;

            case CustomerState.WaitingAtRegister:
                SetStep(TutorialStep.TakeOrder, false);
                ApplyTarget(1, _registerHighlights);
                break;

            case CustomerState.MovingToWaitingPoint:
            case CustomerState.WaitingForOrder:
                EvaluateOrderPreparation();
                break;

            default:
                SetStep(TutorialStep.CustomerPickup, false);
                ApplyTarget(-1, null);
                break;
        }
    }

    private void EvaluateOrderPreparation()
    {
        if (HasUnnamedStoredOrder())
        {
            SetStep(TutorialStep.DeliverOrder, false);
            ApplyTarget(2, _orderTableHighlights);
            return;
        }

        CountOrderColors();

        bool hasSurplus = false;
        int firstMissingColor = -1;

        for (int colorIndex = 0; colorIndex < _neededColorCounts.Length; colorIndex++)
        {
            if (_carriedColorCounts[colorIndex] > _neededColorCounts[colorIndex])
            {
                hasSurplus = true;
            }

            if (firstMissingColor < 0 && _carriedColorCounts[colorIndex] < _neededColorCounts[colorIndex])
            {
                firstMissingColor = colorIndex;
            }
        }

        if (hasSurplus)
        {
            SetStep(TutorialStep.DiscardWrongItem, false);
            ApplyTarget(3, _trashHighlights);
            return;
        }

        if (firstMissingColor < 0)
        {
            SetStep(TutorialStep.DeliverOrder, false);
            ApplyTarget(2, _orderTableHighlights);
            return;
        }

        SetStep(TutorialStep.PrepareOrder, false);
        ApplyColorBoxTarget((SphereColor)firstMissingColor);
    }

    private void CountOrderColors()
    {
        Array.Clear(_neededColorCounts, 0, _neededColorCounts.Length);
        Array.Clear(_carriedColorCounts, 0, _carriedColorCounts.Length);

        foreach (SphereColor neededColor in _activeCustomer.PendingOrder)
        {
            _neededColorCounts[(int)neededColor]++;
        }

        if (_playerInventory == null)
            return;

        foreach (SphereColor carriedColor in _playerInventory.CarriedSpheres)
        {
            _carriedColorCounts[(int)carriedColor]++;
        }
    }

    private bool HasUnnamedStoredOrder()
    {
        foreach (OrderTable orderTable in _orderTables)
        {
            if (orderTable == null)
                continue;

            foreach (OrderTable.StoredOrder storedOrder in orderTable.StoredOrders)
            {
                if (string.IsNullOrWhiteSpace(storedOrder.assignedCustomerName))
                    return true;
            }
        }

        return false;
    }

    private void SetStep(TutorialStep newStep, bool forceNotification)
    {
        if (_currentStep == newStep && !forceNotification)
            return;

        _currentStep = newStep;
        OnTutorialStepChanged?.Invoke(_currentStep);
    }

    private void ApplyColorBoxTarget(SphereColor targetColor)
    {
        int targetKey = 10 + (int)targetColor;

        if (targetKey == _currentTargetKey)
            return;

        List<StationHighlight> matchingHighlights = new List<StationHighlight>();

        for (int i = 0; i < _colorBoxHighlights.Count; i++)
        {
            if (_colorBoxColors[i] == targetColor)
            {
                matchingHighlights.Add(_colorBoxHighlights[i]);
            }
        }

        ApplyTarget(targetKey, matchingHighlights);
    }

    private void ApplyTarget(int targetKey, List<StationHighlight> highlights)
    {
        if (targetKey == _currentTargetKey)
            return;

        _currentTargetKey = targetKey;

        foreach (StationHighlight litHighlight in _litHighlights)
        {
            if (litHighlight != null)
            {
                litHighlight.SetHighlighted(false);
            }
        }

        _litHighlights.Clear();

        if (highlights == null)
            return;

        foreach (StationHighlight highlight in highlights)
        {
            if (highlight == null)
                continue;

            highlight.SetHighlighted(true);
            _litHighlights.Add(highlight);
        }
    }

    private void CacheStationsAndHighlights()
    {
        _registerHighlights.Clear();
        _orderTableHighlights.Clear();
        _trashHighlights.Clear();
        _colorBoxHighlights.Clear();
        _colorBoxColors.Clear();
        _litHighlights.Clear();

        foreach (CashRegister cashRegister in FindObjectsByType<CashRegister>(FindObjectsSortMode.None))
        {
            _registerHighlights.Add(StationHighlight.GetOrCreate(cashRegister.gameObject));
        }

        foreach (TrashCan trashCan in FindObjectsByType<TrashCan>(FindObjectsSortMode.None))
        {
            _trashHighlights.Add(StationHighlight.GetOrCreate(trashCan.gameObject));
        }

        foreach (ColorBox colorBox in FindObjectsByType<ColorBox>(FindObjectsSortMode.None))
        {
            _colorBoxHighlights.Add(StationHighlight.GetOrCreate(colorBox.gameObject));
            _colorBoxColors.Add(colorBox.ProvidedColor);
        }

        _orderTables = FindObjectsByType<OrderTable>(FindObjectsSortMode.None);

        foreach (OrderTable orderTable in _orderTables)
        {
            _orderTableHighlights.Add(StationHighlight.GetOrCreate(orderTable.gameObject));
        }
    }

    private void DestroyActiveCustomer()
    {
        if (_activeCustomer == null)
            return;

        _activeCustomer.OnCustomerLeft -= HandleTutorialCustomerLeft;
        Destroy(_activeCustomer.gameObject);
        _activeCustomer = null;
    }
}