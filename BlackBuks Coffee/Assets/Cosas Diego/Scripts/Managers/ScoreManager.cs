using UnityEngine;

public class ScoreManager : Singleton<ScoreManager>
{
    private float _totalScore;

    public float TotalScore => _totalScore;

    public void AddScore(float points)
    {
        _totalScore += points;
        Debug.Log($"Total score updated: {_totalScore} points.");
    }
}
