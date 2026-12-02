using UnityEngine;

public class LevelManager : Singleton<LevelManager>
{
    private const int AlwaysUnlockedLevelIndex = 1;

    private int _selectedLevelIndex;

    public int SelectedLevelIndex => _selectedLevelIndex;

    protected override bool PersistAcrossScenes => true;

    public bool IsLevelUnlocked(int levelIndex)
    {
        if (SaveSystem.CurrentData == null)
        {
            SaveSystem.LoadSlot(SaveSystem.ActiveSlot);
        }

        if (levelIndex <= AlwaysUnlockedLevelIndex)
            return true;

        return levelIndex <= SaveSystem.CurrentData.highestUnlockedLevel;
    }

    public void SelectAndStartLevel(int levelIndex)
    {
        if (!IsLevelUnlocked(levelIndex))
        {
            Debug.LogWarning($"[LevelManager] Level {levelIndex} is locked.");
            return;
        }

        _selectedLevelIndex = levelIndex;

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.ResetLevelState();
            WaveManager.Instance.StartLevel(_selectedLevelIndex);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }
}
