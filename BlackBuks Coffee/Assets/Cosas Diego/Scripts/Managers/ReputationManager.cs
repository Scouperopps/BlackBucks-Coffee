using System;
using UnityEngine;

public class ReputationManager : Singleton<ReputationManager>
{
    private const float StartingReputationRatio = 0.5f;
    private const float AngryCustomerPenalty = 20f;

    [SerializeField] private float _maxReputation = 100f;

    private float _currentReputation;

    public event Action<float, float> OnReputationChanged;
    public event Action OnReputationDepleted;

    private void Start()
    {
        ResetReputation();
    }

    public float CurrentReputation => _currentReputation;

    public void SetReputation(float reputation)
    {
        _currentReputation = Mathf.Clamp(reputation, 1f, _maxReputation);
        OnReputationChanged?.Invoke(_currentReputation, _maxReputation);
    }

    public void ResetReputation()
    {
        _currentReputation = _maxReputation * StartingReputationRatio;
        OnReputationChanged?.Invoke(_currentReputation, _maxReputation);
    }

    public void ApplyAngryCustomerPenalty()
    {
        ChangeReputation(-AngryCustomerPenalty);
    }

    private void ChangeReputation(float amount)
    {
        _currentReputation = Mathf.Clamp(_currentReputation + amount, 0f, _maxReputation);
        OnReputationChanged?.Invoke(_currentReputation, _maxReputation);

        if (_currentReputation <= 0f)
        {
            OnReputationDepleted?.Invoke();
        }
    }
}
