using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
public class LevelData
{
    public string levelName = "Level";
    [FormerlySerializedAs("shiftDuration")]
    public float shiftDurationSeconds = 120f;
    [FormerlySerializedAs("customerPatience")]
    public float customerPatienceSeconds = 15f;
    public int maxItemsPerOrder = 1;
    public List<WaveData> waves = new List<WaveData>();
}
