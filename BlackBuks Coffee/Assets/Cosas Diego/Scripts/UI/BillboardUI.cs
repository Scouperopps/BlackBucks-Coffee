using UnityEngine;

public class BillboardUI : MonoBehaviour
{
    private Camera _mainCamera;

    private void LateUpdate()
    {
        if (_mainCamera == null)
        {
            _mainCamera = Camera.main;
        }

        if (_mainCamera == null)
            return;

        transform.rotation = _mainCamera.transform.rotation;
    }
}
