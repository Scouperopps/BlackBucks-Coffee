using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    private const KeyCode GamepadStartButton = KeyCode.JoystickButton7;
    private const KeyCode GamepadBackButton = KeyCode.JoystickButton1;

    private GameState _currentState;
    private GameState _returnState = GameState.MainMenu;

    public GameState CurrentState => _currentState;
    public bool IsPlaying => _currentState == GameState.Playing;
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

        if (_currentState == GameState.Playing)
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
            case GameState.Tutorial:
                CloseTutorial();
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
        IsPlayingNow = newState == GameState.Playing;
        IsGameplayActiveNow = IsPlayingNow || newState == GameState.Tutorial;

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
    public void PauseGame() => SetGameState(GameState.Paused);
    public void ResumeGame() => SetGameState(GameState.Playing);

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

        int completedLevelIndex = LevelManager.Instance.SelectedLevelIndex;
        SaveSystem.UnlockNextLevel(completedLevelIndex);

        if (AchievementManager.Instance != null)
        {
            AchievementManager.Instance.CheckLevelAchievements(completedLevelIndex);
        }
    }

    public void TriggerDefeat() => SetGameState(GameState.Defeat);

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
