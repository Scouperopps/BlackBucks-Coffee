using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private const string PreferredSlotKey = "ActiveSlot";
    private const int MinimumSlot = 1;
    private const int MaximumSlot = 3;

    private static readonly SaveData[] SlotCache = new SaveData[MaximumSlot + 1];
    private static readonly bool[] IsSlotPersisted = new bool[MaximumSlot + 1];

    private static int _activeSlot = 1;

    public static int ActiveSlot
    {
        get => _activeSlot;
        set => _activeSlot = Mathf.Clamp(value, MinimumSlot, MaximumSlot);
    }

    public static SaveData CurrentData { get; private set; }

    public static SaveData PeekSlot(int slot)
    {
        slot = Mathf.Clamp(slot, MinimumSlot, MaximumSlot);

        if (SlotCache[slot] == null)
        {
            SlotCache[slot] = ReadSlotFromDisk(slot);
        }

        return SlotCache[slot];
    }

    public static SaveData LoadSlot(int slot)
    {
        ActiveSlot = slot;
        CurrentData = PeekSlot(ActiveSlot);

        if (!IsSlotPersisted[ActiveSlot])
        {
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
        SlotCache[ActiveSlot] = CurrentData;

        string json = JsonUtility.ToJson(CurrentData);
        File.WriteAllText(GetSaveFilePath(ActiveSlot), json);
        IsSlotPersisted[ActiveSlot] = true;
    }

    public static void DeleteSlot(int slot)
    {
        slot = Mathf.Clamp(slot, MinimumSlot, MaximumSlot);
        string filePath = GetSaveFilePath(slot);

        if (IsSlotPersisted[slot] && File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        IsSlotPersisted[slot] = false;
        SlotCache[slot] = new SaveData(slot);

        if (ActiveSlot == slot)
        {
            CurrentData = SlotCache[slot];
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

    private static SaveData ReadSlotFromDisk(int slot)
    {
        string filePath = GetSaveFilePath(slot);

        if (File.Exists(filePath))
        {
            SaveData loadedData = JsonUtility.FromJson<SaveData>(File.ReadAllText(filePath));

            if (loadedData != null)
            {
                loadedData.EnsureCollectionsExist();
                IsSlotPersisted[slot] = true;
                return loadedData;
            }
        }

        IsSlotPersisted[slot] = false;
        return new SaveData(slot);
    }

    private static string GetSaveFilePath(int slot)
    {
        return Path.Combine(Application.persistentDataPath, $"save_slot_{slot}.json");
    }
}
