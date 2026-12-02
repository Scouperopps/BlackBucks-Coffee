using System;
using System.Collections.Generic;
using UnityEngine;

public class AchievementManager : Singleton<AchievementManager>
{
    private const string FirstLevelAchievementId = "FIRST_LEVEL_PASS";
    private const string SecondLevelAchievementId = "SECOND_LEVEL_PASS";
    private const string ThirdLevelAchievementId = "MASTER_BARISTA";

    [SerializeField] private List<AchievementData> _achievements = new List<AchievementData>();

    public List<AchievementData> Achievements => _achievements;

    public event Action<AchievementData> OnAchievementUnlocked;

    protected override bool PersistAcrossScenes => true;

    public bool IsAchievementUnlocked(string achievementId)
    {
        if (SaveSystem.CurrentData == null)
        {
            SaveSystem.LoadSlot(SaveSystem.ActiveSlot);
        }

        return SaveSystem.CurrentData.unlockedAchievements.Contains(achievementId);
    }

    public void UnlockAchievement(string achievementId)
    {
        if (IsAchievementUnlocked(achievementId))
            return;

        SaveSystem.CurrentData.unlockedAchievements.Add(achievementId);
        SaveSystem.SaveCurrentSlot();

        AchievementData unlockedAchievement = _achievements.Find(achievement => achievement.id == achievementId);

        if (unlockedAchievement != null)
        {
            OnAchievementUnlocked?.Invoke(unlockedAchievement);
        }
    }

    public void CheckLevelAchievements(int completedLevelIndex)
    {
        switch (completedLevelIndex)
        {
            case 1:
                UnlockAchievement(FirstLevelAchievementId);
                break;
            case 2:
                UnlockAchievement(SecondLevelAchievementId);
                break;
            case 3:
                UnlockAchievement(ThirdLevelAchievementId);
                break;
        }
    }
}
