public class LevelManager : Singleton<LevelManager>
{
    private const int AlwaysUnlockedLevelNumber = 1;

    private int _selectedLevelIndex = AlwaysUnlockedLevelNumber;

    public int SelectedLevelIndex => _selectedLevelIndex;

    protected override bool PersistAcrossScenes => true;

    public bool IsLevelUnlocked(int levelNumber)
    {
        if (SaveSystem.CurrentData == null)
        {
            SaveSystem.LoadSlot(SaveSystem.ActiveSlot);
        }

        if (levelNumber <= AlwaysUnlockedLevelNumber)
            return true;

        return levelNumber <= SaveSystem.CurrentData.highestUnlockedLevel;
    }

    public void SelectAndStartLevel(int levelNumber)
    {
        if (!IsLevelUnlocked(levelNumber))
        {
            GameLog.Warning($"[LevelManager] Level {levelNumber} is locked.");
            return;
        }

        _selectedLevelIndex = levelNumber;
        LevelSelectionState.SelectedLevelNumber = levelNumber;

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.ResetLevelState();
            WaveManager.Instance.StartLevel(levelNumber);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }
}
