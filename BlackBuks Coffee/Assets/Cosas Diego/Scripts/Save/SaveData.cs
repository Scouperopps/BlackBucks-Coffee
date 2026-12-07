using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveData
{
    private const string DateFormat = "yyyy-MM-dd HH:mm";

    public int slotId = 1;
    public int highestUnlockedLevel = 1;
    public List<string> unlockedAchievements = new List<string>();
    public int colorblindMode = 0;
    public string lastSavedDate;

    public float totalScoreEarned;
    public int levelsCompleted;
    public float playTimeSeconds;
    public List<float> bestScoreByLevel = new List<float>();

    public bool hasCheckpoint;
    public int checkpointLevel = 1;
    public Vector3 checkpointPosition;
    public float checkpointRotationY;
    public List<int> checkpointSpheres = new List<int>();
    public float checkpointScore;
    public float checkpointReputation;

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

    public void EnsureCollectionsExist()
    {
        if (unlockedAchievements == null) unlockedAchievements = new List<string>();
        if (bestScoreByLevel == null) bestScoreByLevel = new List<float>();
        if (checkpointSpheres == null) checkpointSpheres = new List<int>();
    }

    public float GetBestScore(int levelNumber)
    {
        int levelIndex = levelNumber - 1;

        if (levelIndex < 0 || levelIndex >= bestScoreByLevel.Count)
            return 0f;

        return bestScoreByLevel[levelIndex];
    }

    public void RecordLevelResult(int levelNumber, float score)
    {
        int levelIndex = levelNumber - 1;

        if (levelIndex < 0)
            return;

        while (bestScoreByLevel.Count <= levelIndex)
        {
            bestScoreByLevel.Add(0f);
        }

        if (score > bestScoreByLevel[levelIndex])
        {
            bestScoreByLevel[levelIndex] = score;
        }

        totalScoreEarned += Mathf.Max(0f, score);
        levelsCompleted++;
    }

    public void ClearCheckpoint()
    {
        hasCheckpoint = false;
        checkpointSpheres.Clear();
        checkpointScore = 0f;
        checkpointReputation = 0f;
    }

    public bool HasProgress()
    {
        return highestUnlockedLevel > 1 || unlockedAchievements.Count > 0 || hasCheckpoint || playTimeSeconds > 1f;
    }
}
