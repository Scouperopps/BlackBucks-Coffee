using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    private const string DateFormat = "yyyy-MM-dd HH:mm";

    public int slotId = 1;
    public int highestUnlockedLevel = 1;
    public List<string> unlockedAchievements = new List<string>();
    public int colorblindMode = 0;
    public string lastSavedDate;

    public SaveData(int slotNumber)
    {
        slotId = slotNumber;
        highestUnlockedLevel = 1;
        unlockedAchievements = new List<string>();
        colorblindMode = 0;
        UpdateLastSavedDate();
    }

    public void UpdateLastSavedDate()
    {
        lastSavedDate = DateTime.Now.ToString(DateFormat);
    }
}
