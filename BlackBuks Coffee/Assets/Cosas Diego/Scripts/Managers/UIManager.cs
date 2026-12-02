using UnityEngine;

public class UIManager : Singleton<UIManager>
{
    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _saveMenuPanel;
    [SerializeField] private GameObject _levelSelectionPanel;
    [SerializeField] private GameObject _gameUIPanel;
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private GameObject _tutorialPanel;
    [SerializeField] private GameObject _victoryPanel;
    [SerializeField] private GameObject _defeatPanel;
    [SerializeField] private GameObject _achievementsPanel;
    [SerializeField] private GameObject _creditsPanel;

    public void DisplayPanelsForState(GameState state)
    {
        HideAllPanels();

        switch (state)
        {
            case GameState.MainMenu:
                SetPanelActive(_mainMenuPanel, true);
                break;

            case GameState.SaveMenu:
                SetPanelActive(_saveMenuPanel, true);
                break;

            case GameState.LevelSelection:
                SetPanelActive(_levelSelectionPanel, true);
                break;

            case GameState.Playing:
                SetPanelActive(_gameUIPanel, true);
                break;

            case GameState.Paused:
                SetPanelActive(_gameUIPanel, true);
                SetPanelActive(_pausePanel, true);
                break;

            case GameState.Settings:
                SetPanelActive(_settingsPanel, true);
                break;

            case GameState.Tutorial:
                SetPanelActive(_gameUIPanel, true);
                SetPanelActive(_tutorialPanel, true);
                break;

            case GameState.Victory:
                SetPanelActive(_victoryPanel, true);
                break;

            case GameState.Defeat:
                SetPanelActive(_defeatPanel, true);
                break;
        }
    }

    public void SetAchievementsPanelActive(bool isActive)
    {
        SetPanelActive(_achievementsPanel, isActive);
    }

    public void SetCreditsPanelActive(bool isActive)
    {
        SetPanelActive(_creditsPanel, isActive);
    }

    public void SetSaveMenuPanelActive(bool isActive)
    {
        SetPanelActive(_saveMenuPanel, isActive);
    }

    private void HideAllPanels()
    {
        GameObject[] allPanels =
        {
            _mainMenuPanel, _saveMenuPanel, _levelSelectionPanel, _gameUIPanel,
            _pausePanel, _settingsPanel, _tutorialPanel, _victoryPanel,
            _defeatPanel, _achievementsPanel, _creditsPanel
        };

        foreach (GameObject panel in allPanels)
        {
            SetPanelActive(panel, false);
        }
    }

    private void SetPanelActive(GameObject panel, bool isActive)
    {
        if (panel != null)
        {
            panel.SetActive(isActive);
        }
    }
}
