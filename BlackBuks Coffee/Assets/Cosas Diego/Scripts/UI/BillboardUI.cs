using UnityEngine;

public class BillboardUI : MonoBehaviour
{
    private Transform _transform;
    private Transform _cameraTransform;

    private void Awake()
    {
        _transform = transform;
    }

    private void LateUpdate()
    {
        if (_cameraTransform == null)
        {
            Camera mainCamera = Camera.main;

            if (mainCamera == null)
                return;

            _cameraTransform = mainCamera.transform;
        }

        _transform.rotation = _cameraTransform.rotation;
    }
}
