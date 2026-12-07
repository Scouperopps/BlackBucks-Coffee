using UnityEngine;

public class LevelManager : Singleton<LevelManager>
{
    private const int AlwaysUnlockedLevelNumber = 1;

    private int _selectedLevelIndex = AlwaysUnlockedLevelNumber;
    private bool _isLevelInProgress;

    public int SelectedLevelIndex => _selectedLevelIndex;
    public bool IsLevelInProgress => _isLevelInProgress;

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

    public void ResetSceneState()
    {
        _isLevelInProgress = false;
        ResetLevelScene();
    }

    public void MarkLevelFinished()
    {
        _isLevelInProgress = false;
    }

    public bool TryContinueFromCheckpoint()
    {
        SaveData saveData = SaveSystem.CurrentData;

        if (saveData == null || !saveData.hasCheckpoint)
            return false;

        _selectedLevelIndex = Mathf.Max(AlwaysUnlockedLevelNumber, saveData.checkpointLevel);
        LevelSelectionState.SelectedLevelNumber = _selectedLevelIndex;

        BeginSelectedLevel();
        RestoreCheckpoint(saveData);

        return true;
    }

    public void CaptureCheckpoint(SaveData saveData)
    {
        if (saveData == null)
            return;

        if (!_isLevelInProgress)
            return;

        PlayerMovement playerMovement = FindFirstObjectByType<PlayerMovement>();
        PlayerInventory playerInventory = FindFirstObjectByType<PlayerInventory>();

        if (playerMovement == null)
            return;

        saveData.hasCheckpoint = true;
        saveData.checkpointLevel = _selectedLevelIndex;
        saveData.checkpointPosition = playerMovement.transform.position;
        saveData.checkpointRotationY = playerMovement.CurrentYRotation;
        saveData.checkpointScore = ScoreManager.Instance != null ? ScoreManager.Instance.TotalScore : 0f;
        saveData.checkpointReputation = ReputationManager.Instance != null ? ReputationManager.Instance.CurrentReputation : 0f;
        saveData.checkpointSpheres.Clear();

        if (playerInventory == null)
            return;

        foreach (SphereColor sphereColor in playerInventory.CarriedSpheres)
        {
            saveData.checkpointSpheres.Add((int)sphereColor);
        }
    }

    private void RestoreCheckpoint(SaveData saveData)
    {
        PlayerMovement playerMovement = FindFirstObjectByType<PlayerMovement>();
        PlayerInventory playerInventory = FindFirstObjectByType<PlayerInventory>();

        if (playerMovement != null)
        {
            playerMovement.TeleportTo(saveData.checkpointPosition, saveData.checkpointRotationY);
        }

        if (playerInventory != null)
        {
            playerInventory.RemoveAllSpheres();

            foreach (int sphereValue in saveData.checkpointSpheres)
            {
                playerInventory.TryAddSphere((SphereColor)sphereValue);
            }
        }

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.SetScore(saveData.checkpointScore);
        }

        if (ReputationManager.Instance != null && saveData.checkpointReputation > 0f)
        {
            ReputationManager.Instance.SetReputation(saveData.checkpointReputation);
        }
    }

    private void BeginSelectedLevel()
    {
        _isLevelInProgress = true;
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
