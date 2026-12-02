using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class LoadingScreenController : MonoBehaviour
{
    private const float SceneActivationProgress = 0.9f;

    [FormerlySerializedAs("sceneToLoad")]
    [SerializeField] private string _sceneToLoad = "EscenaDiego";
    [FormerlySerializedAs("loadingImage")]
    [SerializeField] private Transform _loadingIndicator;
    [FormerlySerializedAs("rotationSpeed")]
    [SerializeField] private float _rotationSpeedDegreesPerSecond = 180f;

    private void Start()
    {
        StartCoroutine(LoadSceneAsyncRoutine());
    }

    private void Update()
    {
        if (_loadingIndicator != null)
        {
            _loadingIndicator.Rotate(0f, 0f, -_rotationSpeedDegreesPerSecond * Time.deltaTime);
        }
    }

    private IEnumerator LoadSceneAsyncRoutine()
    {
        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(_sceneToLoad);
        loadOperation.allowSceneActivation = false;

        while (!loadOperation.isDone)
        {
            if (loadOperation.progress >= SceneActivationProgress)
            {
                loadOperation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
