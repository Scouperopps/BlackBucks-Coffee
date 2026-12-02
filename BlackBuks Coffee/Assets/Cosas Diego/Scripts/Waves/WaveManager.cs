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

    private Coroutine _levelRoutine;
    private int _activeCustomerCount;
    private int _angryCustomerCount;
    private bool _hasLevelStarted;
    private bool _haveAllWavesSpawned;

    public int ActiveCustomerCount => _activeCustomerCount;
    public IReadOnlyList<LevelData> Levels => _levels;

    public event Action<int> OnWaveStarted;
    public event Action OnAllWavesCompleted;
    public event Action<bool> OnCustomerResolved;

    private void Update()
    {
        if (!IsGamePlaying())
            return;

        if (!_hasLevelStarted)
        {
            StartLevel(LevelSelectionState.SelectedLevelIndex);
        }
    }

    public void StartLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= _levels.Count)
            return;

        if (_levelRoutine != null)
        {
            StopCoroutine(_levelRoutine);
        }

        _hasLevelStarted = true;
        _activeCustomerCount = 0;
        _angryCustomerCount = 0;
        _haveAllWavesSpawned = false;

        _levelRoutine = StartCoroutine(RunLevelRoutine(_levels[levelIndex]));
    }

    public void ResetLevelState()
    {
        if (_levelRoutine != null)
        {
            StopCoroutine(_levelRoutine);
            _levelRoutine = null;
        }

        _hasLevelStarted = false;
        _activeCustomerCount = 0;
        _angryCustomerCount = 0;
        _haveAllWavesSpawned = false;
    }

    private bool IsGamePlaying()
    {
        return GameManager.Instance != null && GameManager.Instance.IsPlaying;
    }

    private IEnumerator RunLevelRoutine(LevelData level)
    {
        for (int waveIndex = 0; waveIndex < level.waves.Count; waveIndex++)
        {
            yield return StartCoroutine(WaitWhilePlayingRoutine(_secondsBetweenWaves));

            OnWaveStarted?.Invoke(waveIndex);

            yield return StartCoroutine(SpawnWaveRoutine(
                level.waves[waveIndex],
                level.customerPatienceSeconds,
                level.maxItemsPerOrder));
        }

        _haveAllWavesSpawned = true;
        OnAllWavesCompleted?.Invoke();
        TriggerVictoryIfLevelCompleted();
    }

    private IEnumerator SpawnWaveRoutine(WaveData wave, float customerPatienceSeconds, int maxItemsPerOrder)
    {
        for (int i = 0; i < wave.customerCount; i++)
        {
            while (!IsGamePlaying())
            {
                yield return null;
            }

            SpawnCustomer(customerPatienceSeconds, maxItemsPerOrder);

            float jitterMultiplier = UnityEngine.Random.Range(1f - _spawnTimeJitterRatio, 1f + _spawnTimeJitterRatio);
            yield return StartCoroutine(WaitWhilePlayingRoutine(wave.secondsBetweenSpawns * jitterMultiplier));
        }
    }

    private IEnumerator WaitWhilePlayingRoutine(float durationSeconds)
    {
        float elapsedSeconds = 0f;

        while (elapsedSeconds < durationSeconds)
        {
            if (IsGamePlaying())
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

        Customer customer = Instantiate(_customerPrefab, _customerSpawnPoint.position, _customerSpawnPoint.rotation);
        customer.Initialize(_registerPoint, _exitPoint, customerPatienceSeconds, maxItemsPerOrder);

        if (CustomerManager.Instance != null)
        {
            CustomerManager.Instance.AddCustomerToRegisterQueue(customer);
        }

        customer.OnCustomerLeft += HandleCustomerLeft;
        _activeCustomerCount++;
    }

    private void HandleCustomerLeft(Customer customer, bool wasSatisfied)
    {
        customer.OnCustomerLeft -= HandleCustomerLeft;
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
