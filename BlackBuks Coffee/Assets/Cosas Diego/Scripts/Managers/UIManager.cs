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

    private GameObject[] _allPanels;

    protected override void OnSingletonAwake()
    {
        _allPanels = new[]
        {
            _mainMenuPanel, _saveMenuPanel, _levelSelectionPanel, _gameUIPanel,
            _pausePanel, _settingsPanel, _tutorialPanel, _victoryPanel,
            _defeatPanel, _achievementsPanel, _creditsPanel
        };
    }

    public void DisplayPanelsForState(GameState state)
    {
        GameObject primaryPanel = GetPrimaryPanel(state);
        GameObject secondaryPanel = GetSecondaryPanel(state);

        for (int i = 0; i < _allPanels.Length; i++)
        {
            GameObject panel = _allPanels[i];
            bool shouldBeActive = panel != null && (panel == primaryPanel || panel == secondaryPanel);

            SetPanelActive(panel, shouldBeActive);
        }
    }

    private GameObject GetPrimaryPanel(GameState state)
    {
        switch (state)
        {
            case GameState.MainMenu:
                return _mainMenuPanel;
            case GameState.SaveMenu:
                return _saveMenuPanel;
            case GameState.LevelSelection:
                return _levelSelectionPanel;
            case GameState.Playing:
            case GameState.Paused:
            case GameState.Tutorial:
                return _gameUIPanel;
            case GameState.Settings:
                return _settingsPanel;
            case GameState.Victory:
                return _victoryPanel;
            case GameState.Defeat:
                return _defeatPanel;
            default:
                return null;
        }
    }

    private GameObject GetSecondaryPanel(GameState state)
    {
        switch (state)
        {
            case GameState.Paused:
                return _pausePanel;
            case GameState.Tutorial:
                return _tutorialPanel;
            default:
                return null;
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

    private void SetPanelActive(GameObject panel, bool isActive)
    {
        if (panel != null && panel.activeSelf != isActive)
        {
            panel.SetActive(isActive);
        }
    }
}
