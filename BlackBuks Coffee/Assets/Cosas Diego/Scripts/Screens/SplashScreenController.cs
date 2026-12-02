using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class SplashScreenController : MonoBehaviour
{
    [FormerlySerializedAs("splashDuration")]
    [SerializeField] private float _splashDurationSeconds = 3f;
    [FormerlySerializedAs("nextScene")]
    [SerializeField] private string _nextSceneName = "StartScreen";

    private void Start()
    {
        StartCoroutine(LoadNextSceneAfterDelayRoutine());
    }

    private IEnumerator LoadNextSceneAfterDelayRoutine()
    {
        yield return new WaitForSeconds(_splashDurationSeconds);

        SceneManager.LoadScene(_nextSceneName);
    }
}
