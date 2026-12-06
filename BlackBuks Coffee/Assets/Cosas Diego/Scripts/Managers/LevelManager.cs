using UnityEngine;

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

        BeginSelectedLevel();
    }

    public void RestartSelectedLevel()
    {
        BeginSelectedLevel();
    }

    private void BeginSelectedLevel()
    {
        ResetLevelScene();

        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.StartLevel(_selectedLevelIndex);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }

    private void ResetLevelScene()
    {
        if (WaveManager.Instance != null)
        {
            WaveManager.Instance.ResetLevelState();
        }

        if (CustomerManager.Instance != null)
        {
            CustomerManager.Instance.ClearAllCustomers();
        }

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
        }

        if (ReputationManager.Instance != null)
        {
            ReputationManager.Instance.ResetReputation();
        }

        ResetPlayerAndStations();
    }

    private void ResetPlayerAndStations()
    {
        DeliveryOrderUI deliveryOrderUI = FindFirstObjectByType<DeliveryOrderUI>();

        if (deliveryOrderUI != null && DeliveryOrderUI.IsOpen)
        {
            deliveryOrderUI.ClosePanel();
        }

        foreach (OrderTable orderTable in FindObjectsByType<OrderTable>(FindObjectsSortMode.None))
        {
            orderTable.ClearStoredOrders();
        }

        PlayerInventory playerInventory = FindFirstObjectByType<PlayerInventory>();

        if (playerInventory != null)
        {
            playerInventory.RemoveAllSpheres();
        }

        PlayerMovement playerMovement = FindFirstObjectByType<PlayerMovement>();

        if (playerMovement != null)
        {
            playerMovement.ResetToSpawnPoint();
        }
    }
}
