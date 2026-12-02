using System;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
public class WaveData
{
    public string waveName = "Wave";
    public int customerCount = 5;
    [FormerlySerializedAs("timeBetweenSpawns")]
    public float secondsBetweenSpawns = 8f;
}
