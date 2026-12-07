using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    private const KeyCode GamepadStartButton = KeyCode.JoystickButton7;
    private const KeyCode GamepadBackButton = KeyCode.JoystickButton1;

    [SerializeField] private int _finalLevelNumber = 3;
    [SerializeField] private bool _showCreditsAfterFinalLevel = true;

    private GameState _currentState;
    private GameState _returnState = GameState.MainMenu;
    private bool _isTutorialPaused;

    public GameState CurrentState => _currentState;
    public bool IsPlaying => _currentState == GameState.Playing;
    public bool IsTutorialPaused => _isTutorialPaused;
    public bool IsGameplayActive => IsPlaying || _currentState == GameState.Tutorial;

    public static bool IsPlayingNow { get; private set; }
    public static bool IsGameplayActiveNow { get; private set; }

    protected override bool PersistAcrossScenes => true;

    private void Start()
    {
        SaveSystem.LoadPreferredSlot();
        SetGameState(GameState.MainMenu);

        if (ReputationManager.Instance != null)
        {
            ReputationManager.Instance.OnReputationDepleted += HandleReputationDepleted;
        }
    }

    protected override void OnDestroy()
    {
        if (Instance == this)
        {
            IsPlayingNow = false;
            IsGameplayActiveNow = false;
        }

        if (ReputationManager.Instance != null)
        {
            ReputationManager.Instance.OnReputationDepleted -= HandleReputationDepleted;
        }

        base.OnDestroy();
    }

    private void Update()
    {
        HandleMenuInput();
        AccumulatePlayTime();
    }

    private void OnApplicationQuit()
    {
        SaveData currentData = SaveSystem.CurrentData;

        if (currentData != null && currentData.HasProgress())
        {
            SaveSystem.SaveCurrentSlot();
        }
    }

    private void AccumulatePlayTime()
    {
        if (!IsPlayingNow || SaveSystem.CurrentData == null)
            return;

        SaveSystem.CurrentData.playTimeSeconds += Time.deltaTime;
    }

    public void SaveProgress()
    {
        if (SaveSystem.CurrentData == null)
        {
            SaveSystem.LoadSlot(SaveSystem.ActiveSlot);
        }

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.CaptureCheckpoint(SaveSystem.CurrentData);
        }

        SaveSystem.SaveCurrentSlot();
        GameLog.Info("[GameManager] Progress saved.");
    }

    private void HandleMenuInput()
    {
        bool isStartPressed = Input.GetKeyDown(GamepadStartButton);
        bool isEscapePressed = Input.GetKeyDown(KeyCode.Escape);
        bool isBackPressed = isEscapePressed || Input.GetKeyDown(GamepadBackButton);

        if (!isStartPressed && !isBackPressed)
            return;

        if (DeliveryOrderUI.IsOpen || DeliveryOrderUI.LastClosedFrame == Time.frameCount)
            return;

        if (_currentState == GameState.Playing || _currentState == GameState.Tutorial)
        {
            if (isEscapePressed || isStartPressed)
            {
                PauseGame();
            }
        }
        else if (_currentState == GameState.Paused)
        {
            ResumeGame();
        }
        else if (isBackPressed)
        {
            CloseCurrentMenu();
        }
    }

    private void CloseCurrentMenu()
    {
        switch (_currentState)
        {
            case GameState.SaveMenu:
                CloseSaveMenu();
                break;
            case GameState.Settings:
                CloseSettings();
                break;
            case GameState.LevelSelection:
                CloseLevelSelection();
                break;
            default:
                CloseAdditionalPanels();
                break;
        }
    }

    public void SetGameState(GameState newState)
    {
        _currentState = newState;

        if (newState != GameState.Paused && newState != GameState.Settings && newState != GameState.Tutorial)
        {
            _isTutorialPaused = false;
        }

        IsPlayingNow = newState == GameState.Playing;
        IsGameplayActiveNow = IsPlayingNow || newState == GameState.Tutorial;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.HandleGameStateChanged(newState);
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.DisplayPanelsForState(_currentState);
        }
    }

    private void RememberReturnState(params GameState[] rememberableStates)
    {
        if (Array.IndexOf(rememberableStates, _currentState) >= 0)
        {
            _returnState = _currentState;
        }
    }

    public void StartGame() => SetGameState(GameState.Playing);
    public void PauseGame()
    {
        _isTutorialPaused = _currentState == GameState.Tutorial;
        SetGameState(GameState.Paused);
    }

    public void ResumeGame()
    {
        bool shouldReturnToTutorial = _isTutorialPaused;

        SetGameState(shouldReturnToTutorial ? GameState.Tutorial : GameState.Playing);
        _isTutorialPaused = false;
    }

    public void OpenSaveMenu()
    {
        RememberReturnState(GameState.MainMenu);
        SetGameState(GameState.SaveMenu);
    }

    public void CloseSaveMenu() => SetGameState(_returnState);

    public void OpenLevelSelection()
    {
        RememberReturnState(GameState.MainMenu, GameState.Paused, GameState.SaveMenu);
        SetGameState(GameState.LevelSelection);
    }

    public void CloseLevelSelection() => SetGameState(_returnState);

    public void OpenSettings()
    {
        RememberReturnState(GameState.MainMenu, GameState.Paused, GameState.LevelSelection, GameState.SaveMenu);
        SetGameState(GameState.Settings);
    }

    public void CloseSettings() => SetGameState(_returnState);

    public void OpenTutorial()
    {
        RememberReturnState(GameState.MainMenu, GameState.Paused, GameState.LevelSelection, GameState.SaveMenu);
        SetGameState(GameState.Tutorial);

        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.BeginTutorial();
        }
    }

    public void CloseTutorial() => SetGameState(_returnState);

    public void OpenAchievements()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetAchievementsPanelActive(true);
        }
    }

    public void CloseAchievements()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetAchievementsPanelActive(false);
        }
    }

    public void OpenCredits()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetCreditsPanelActive(true);
        }
    }

    public void CloseCredits()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.SetCreditsPanelActive(false);
        }
    }

    private void CloseAdditionalPanels()
    {
        CloseAchievements();
        CloseCredits();
    }

    public void TriggerVictory()
    {
        SetGameState(GameState.Victory);

        if (LevelManager.Instance == null)
            return;

        LevelManager.Instance.MarkLevelFinished();

        int completedLevelIndex = LevelManager.Instance.SelectedLevelIndex;
        RecordLevelCompletion(completedLevelIndex);
        SaveSystem.UnlockNextLevel(completedLevelIndex);

        if (_showCreditsAfterFinalLevel && completedLevelIndex >= _finalLevelNumber)
        {
            OpenCredits();
        }

        if (AchievementManager.Instance != null)
        {
            AchievementManager.Instance.CheckLevelAchievements(completedLevelIndex);
        }
    }

    public void TriggerDefeat()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.MarkLevelFinished();
        }

        SetGameState(GameState.Defeat);
    }

    private void RecordLevelCompletion(int completedLevelIndex)
    {
        if (SaveSystem.CurrentData == null)
        {
            SaveSystem.LoadSlot(SaveSystem.ActiveSlot);
        }

        float finalScore = ScoreManager.Instance != null ? ScoreManager.Instance.TotalScore : 0f;

        SaveSystem.CurrentData.RecordLevelResult(completedLevelIndex, finalScore);
        SaveSystem.CurrentData.ClearCheckpoint();
        SaveSystem.SaveCurrentSlot();
    }

    public void EndGame(bool isVictory)
    {
        if (isVictory)
        {
            TriggerVictory();
        }
        else
        {
            TriggerDefeat();
        }
    }

    private void HandleReputationDepleted() => TriggerDefeat();

    public void RestartGame()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.RestartSelectedLevel();
            return;
        }

        SetGameState(GameState.Playing);
        ReloadActiveScene();
    }

    public void ReturnToMainMenu()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.MarkLevelFinished();
        }

        SetGameState(GameState.MainMenu);
        ReloadActiveScene();
    }

    private void ReloadActiveScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}