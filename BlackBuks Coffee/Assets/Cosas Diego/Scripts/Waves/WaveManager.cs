using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class WaveManager : Singleton<WaveManager>
{
    [SerializeField] private Customer _customerPrefab;
    [FormerlySerializedAs("_spawnPoint")]
    [SerializeField] private Transform _customerSpawnPoint;
    [FormerlySerializedAs("_customerPoint")]
    [SerializeField] private Transform _registerPoint;
    [SerializeField] private Transform _exitPoint;
    [SerializeField] private int _maxAngryCustomersAllowed = 3;
    [SerializeField] private List<LevelData> _levels = new List<LevelData>();
    [FormerlySerializedAs("_timeBetweenWaves")]
    [SerializeField] private float _secondsBetweenWaves = 3f;
    [FormerlySerializedAs("_spawnJitter")]
    [SerializeField] [Range(0f, 0.5f)] private float _spawnTimeJitterRatio = 0.2f;
    [SerializeField] private int _customerPoolPrewarmCount = 6;

    private readonly Stack<Customer> _customerPool = new Stack<Customer>();
    private readonly List<Customer> _activeCustomers = new List<Customer>();

    private Coroutine _levelRoutine;
    private System.Action<Customer> _releaseCustomerHandler;
    private int _activeCustomerCount;
    private int _angryCustomerCount;
    private bool _hasLevelStarted;
    private bool _haveAllWavesSpawned;

    public int ActiveCustomerCount => _activeCustomerCount;
    public IReadOnlyList<LevelData> Levels => _levels;

    public event Action<int> OnWaveStarted;
    public event Action OnAllWavesCompleted;
    public event Action<bool> OnCustomerResolved;

    protected override void OnSingletonAwake()
    {
        _releaseCustomerHandler = ReleaseCustomerToPool;
    }

    private void Start()
    {
        if (Instance != this)
            return;

        PrewarmCustomerPool();
    }

    private void Update()
    {
        if (_hasLevelStarted || !GameManager.IsPlayingNow)
            return;

        StartLevel(LevelSelectionState.SelectedLevelNumber);
    }

    public void StartLevel(int levelNumber)
    {
        int levelListIndex = levelNumber - 1;

        if (levelListIndex < 0 || levelListIndex >= _levels.Count)
        {
            GameLog.Warning($"[WaveManager] No level data configured for level {levelNumber}.");
            return;
        }

        if (_levelRoutine != null)
        {
            StopCoroutine(_levelRoutine);
        }

        _hasLevelStarted = true;
        _activeCustomerCount = 0;
        _angryCustomerCount = 0;
        _haveAllWavesSpawned = false;

        _levelRoutine = StartCoroutine(RunLevelRoutine(_levels[levelListIndex]));
    }

    public void ResetLevelState()
    {
        if (_levelRoutine != null)
        {
            StopCoroutine(_levelRoutine);
            _levelRoutine = null;
        }

        RecycleActiveCustomers();

        _hasLevelStarted = false;
        _activeCustomerCount = 0;
        _angryCustomerCount = 0;
        _haveAllWavesSpawned = false;
    }

    private void RecycleActiveCustomers()
    {
        for (int i = _activeCustomers.Count - 1; i >= 0; i--)
        {
            Customer customer = _activeCustomers[i];

            if (customer == null)
                continue;

            customer.OnCustomerLeft -= HandleCustomerLeft;
            ReleaseCustomerToPool(customer);
        }

        _activeCustomers.Clear();
        Customer.NotifyStateChanged();
    }

    private IEnumerator RunLevelRoutine(LevelData level)
    {
        for (int waveIndex = 0; waveIndex < level.waves.Count; waveIndex++)
        {
            yield return WaitWhilePlayingRoutine(_secondsBetweenWaves);

            OnWaveStarted?.Invoke(waveIndex);

            yield return SpawnWaveRoutine(
                level.waves[waveIndex],
                level.customerPatienceSeconds,
                level.maxItemsPerOrder);
        }

        _haveAllWavesSpawned = true;
        OnAllWavesCompleted?.Invoke();
        TriggerVictoryIfLevelCompleted();
    }

    private IEnumerator SpawnWaveRoutine(WaveData wave, float customerPatienceSeconds, int maxItemsPerOrder)
    {
        for (int i = 0; i < wave.customerCount; i++)
        {
            while (!GameManager.IsPlayingNow)
            {
                yield return null;
            }

            SpawnCustomer(customerPatienceSeconds, maxItemsPerOrder);

            float jitterMultiplier = UnityEngine.Random.Range(1f - _spawnTimeJitterRatio, 1f + _spawnTimeJitterRatio);
            yield return WaitWhilePlayingRoutine(wave.secondsBetweenSpawns * jitterMultiplier);
        }
    }

    private IEnumerator WaitWhilePlayingRoutine(float durationSeconds)
    {
        float elapsedSeconds = 0f;

        while (elapsedSeconds < durationSeconds)
        {
            if (GameManager.IsPlayingNow)
            {
                elapsedSeconds += Time.deltaTime;
            }

            yield return null;
        }
    }

    private void SpawnCustomer(float customerPatienceSeconds, int maxItemsPerOrder)
    {
        if (_customerPrefab == null || _customerSpawnPoint == null)
            return;

        Customer customer = AcquireCustomer();
        customer.Initialize(_registerPoint, _exitPoint, customerPatienceSeconds, maxItemsPerOrder);

        if (CustomerManager.Instance != null)
        {
            CustomerManager.Instance.AddCustomerToRegisterQueue(customer);
        }

        customer.OnCustomerLeft += HandleCustomerLeft;
        _activeCustomers.Add(customer);
        _activeCustomerCount++;
    }

    private Customer AcquireCustomer()
    {
        Customer customer;

        if (_customerPool.Count > 0)
        {
            customer = _customerPool.Pop();
            customer.transform.SetPositionAndRotation(_customerSpawnPoint.position, _customerSpawnPoint.rotation);
            customer.gameObject.SetActive(true);
        }
        else
        {
            customer = Instantiate(_customerPrefab, _customerSpawnPoint.position, _customerSpawnPoint.rotation);
            customer.SetReleaseHandler(_releaseCustomerHandler);
        }

        return customer;
    }

    private void ReleaseCustomerToPool(Customer customer)
    {
        customer.gameObject.SetActive(false);
        _customerPool.Push(customer);
    }

    private void PrewarmCustomerPool()
    {
        if (_customerPrefab == null || _customerSpawnPoint == null)
            return;

        for (int i = 0; i < _customerPoolPrewarmCount; i++)
        {
            Customer customer = Instantiate(_customerPrefab, _customerSpawnPoint.position, _customerSpawnPoint.rotation);
            customer.SetReleaseHandler(_releaseCustomerHandler);
            customer.gameObject.SetActive(false);
            _customerPool.Push(customer);
        }
    }

    private void HandleCustomerLeft(Customer customer, bool wasSatisfied)
    {
        customer.OnCustomerLeft -= HandleCustomerLeft;
        _activeCustomers.Remove(customer);
        _activeCustomerCount--;
        OnCustomerResolved?.Invoke(wasSatisfied);

        if (!wasSatisfied)
        {
            _angryCustomerCount++;

            if (_angryCustomerCount >= _maxAngryCustomersAllowed)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.TriggerDefeat();
                }

                return;
            }
        }

        TriggerVictoryIfLevelCompleted();
    }

    private void TriggerVictoryIfLevelCompleted()
    {
        bool isLevelCompleted =
            _haveAllWavesSpawned &&
            _activeCustomerCount == 0 &&
            _angryCustomerCount < _maxAngryCustomersAllowed;

        if (isLevelCompleted && GameManager.Instance != null)
        {
            GameManager.Instance.TriggerVictory();
        }
    }
}
