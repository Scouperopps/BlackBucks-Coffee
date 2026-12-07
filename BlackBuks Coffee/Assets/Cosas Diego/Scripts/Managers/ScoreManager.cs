using UnityEngine;

public class ScoreManager : Singleton<ScoreManager>
{
    private float _totalScore;

    public float TotalScore => _totalScore;

    public void ResetScore()
    {
        _totalScore = 0f;
    }

    public void SetScore(float score)
    {
        _totalScore = Mathf.Max(0f, score);
    }

    public void AddScore(float points)
    {
        _totalScore += points;
        GameLog.Info($"Total score updated: {_totalScore} points.");
    }
}
