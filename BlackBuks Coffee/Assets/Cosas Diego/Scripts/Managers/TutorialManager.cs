using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class TutorialManager : Singleton<TutorialManager>
{
    private const float TutorialCustomerPatienceSeconds = 999f;
    private const int TutorialCustomerMaxItems = 1;

    private static readonly string[] StepLocalizationKeys =
    {
        "btn_tutorial_welcome",
        "btn_tutorial_move",
        "btn_tutorial_order",
        "btn_tutorial_prepare",
        "btn_tutorial_serve",
        "btn_tutorial_complete"
    };

    [SerializeField] private Customer _tutorialCustomerPrefab;
    [FormerlySerializedAs("_spawnPoint")]
    [SerializeField] private Transform _customerSpawnPoint;
    [SerializeField] private Transform _registerPoint;
    [SerializeField] private Transform _exitPoint;
    [SerializeField] private bool _autoRedirectOnComplete = false;
    [SerializeField] private float _autoRedirectDelay = 3.5f;

    private TutorialStep _currentStep = TutorialStep.Welcome;
    private Customer _activeTutorialCustomer;
    private bool _isTutorialActive;

    public TutorialStep CurrentStep => _currentStep;
    public bool IsTutorialActive => _isTutorialActive;

    public event Action<TutorialStep> OnTutorialStepChanged;
    public event Action OnTutorialCompleted;

    public string GetStepLocalizationKey(TutorialStep step)
    {
        int stepIndex = (int)step;

        if (stepIndex >= 0 && stepIndex < StepLocalizationKeys.Length)
        {
            return StepLocalizationKeys[stepIndex];
        }

        return string.Empty;
    }

    public void StartTutorialSequence()
    {
        Time.timeScale = 1f;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetGameState(GameState.Tutorial);
        }

        _isTutorialActive = true;
        SetStep(TutorialStep.Welcome);
    }

    public void SetStep(TutorialStep newStep)
    {
        _currentStep = newStep;
        OnTutorialStepChanged?.Invoke(_currentStep);

        switch (_currentStep)
        {
            case TutorialStep.MoveToRegister:
                SpawnTutorialCustomer();
                break;

            case TutorialStep.Completed:
                if (_autoRedirectOnComplete)
                {
                    StartCoroutine(AutoRedirectAfterDelayRoutine());
                }
                break;
        }
    }

    public void CompleteStep(TutorialStep completedStep)
    {
        if (!_isTutorialActive || _currentStep != completedStep)
            return;

        SetStep((TutorialStep)((int)_currentStep + 1));
    }

    public void OnNextButtonClicked()
    {
        if (!_isTutorialActive)
            return;

        if (_currentStep == TutorialStep.Welcome)
        {
            CompleteStep(TutorialStep.Welcome);
        }
        else if (_currentStep == TutorialStep.Completed)
        {
            FinishTutorialAndGoToLevels();
        }
    }

    public void FinishTutorialAndGoToLevels()
    {
        DestroyTutorialCustomer();
        _isTutorialActive = false;
        OnTutorialCompleted?.Invoke();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OpenLevelSelection();
        }
    }

    public void CancelTutorial()
    {
        DestroyTutorialCustomer();
        _isTutorialActive = false;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.CloseTutorial();
        }
    }

    private void SpawnTutorialCustomer()
    {
        if (_tutorialCustomerPrefab == null || _customerSpawnPoint == null)
            return;

        _activeTutorialCustomer = Instantiate(
            _tutorialCustomerPrefab,
            _customerSpawnPoint.position,
            _customerSpawnPoint.rotation);

        _activeTutorialCustomer.Initialize(
            _registerPoint,
            _exitPoint,
            TutorialCustomerPatienceSeconds,
            TutorialCustomerMaxItems);

        if (CustomerManager.Instance != null)
        {
            CustomerManager.Instance.AddCustomerToRegisterQueue(_activeTutorialCustomer);
        }
    }

    private IEnumerator AutoRedirectAfterDelayRoutine()
    {
        yield return new WaitForSeconds(_autoRedirectDelay);

        if (_isTutorialActive && _currentStep == TutorialStep.Completed)
        {
            FinishTutorialAndGoToLevels();
        }
    }

    private void DestroyTutorialCustomer()
    {
        if (_activeTutorialCustomer == null)
            return;

        Destroy(_activeTutorialCustomer.gameObject);
        _activeTutorialCustomer = null;
    }
}
