using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private const string PreferredSlotKey = "ActiveSlot";
    private const int MinimumSlot = 1;
    private const int MaximumSlot = 3;

    private static int _activeSlot = 1;

    public static int ActiveSlot
    {
        get => _activeSlot;
        set => _activeSlot = Mathf.Clamp(value, MinimumSlot, MaximumSlot);
    }

    public static SaveData CurrentData { get; private set; }

    private static string GetSaveFilePath(int slot)
    {
        return Path.Combine(Application.persistentDataPath, $"save_slot_{slot}.json");
    }

    public static SaveData LoadSlot(int slot)
    {
        ActiveSlot = slot;
        string filePath = GetSaveFilePath(slot);

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            CurrentData = JsonUtility.FromJson<SaveData>(json);
        }
        else
        {
            CurrentData = new SaveData(slot);
            SaveCurrentSlot();
        }

        return CurrentData;
    }

    public static SaveData LoadPreferredSlot()
    {
        return LoadSlot(PlayerPrefs.GetInt(PreferredSlotKey, 1));
    }

    public static void SetPreferredSlot(int slot)
    {
        PlayerPrefs.SetInt(PreferredSlotKey, slot);
        PlayerPrefs.Save();
    }

    public static void SaveCurrentSlot()
    {
        if (CurrentData == null)
        {
            CurrentData = new SaveData(ActiveSlot);
        }

        CurrentData.UpdateLastSavedDate();
        string json = JsonUtility.ToJson(CurrentData, true);
        File.WriteAllText(GetSaveFilePath(ActiveSlot), json);
    }

    public static void DeleteSlot(int slot)
    {
        string filePath = GetSaveFilePath(slot);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        if (ActiveSlot == slot)
        {
            CurrentData = new SaveData(slot);
        }
    }

    public static void UnlockNextLevel(int completedLevelIndex)
    {
        if (CurrentData == null)
        {
            LoadSlot(ActiveSlot);
        }

        int nextLevelIndex = completedLevelIndex + 1;

        if (nextLevelIndex > CurrentData.highestUnlockedLevel)
        {
            CurrentData.highestUnlockedLevel = nextLevelIndex;
            SaveCurrentSlot();
        }
    }
}
