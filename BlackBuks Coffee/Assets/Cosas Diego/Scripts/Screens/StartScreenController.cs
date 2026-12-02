using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class StartScreenController : MonoBehaviour
{
    [FormerlySerializedAs("nextScene")]
    [SerializeField] private string _nextSceneName = "MainMenu";

    private void Update()
    {
        if (Input.anyKeyDown)
        {
            SceneManager.LoadScene(_nextSceneName);
        }
    }
}
