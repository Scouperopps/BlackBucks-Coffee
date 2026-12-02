using UnityEngine;
using UnityEngine.Serialization;

public class IsometricCamera : MonoBehaviour
{
    private static readonly Vector3 FixedRotationEuler = new Vector3(61f, 45f, 0f);

    [FormerlySerializedAs("target")]
    [SerializeField] private Transform _target;
    [FormerlySerializedAs("offset")]
    [SerializeField] private Vector3 _offsetFromTarget = new Vector3(-3.5f, 10f, -3.5f);
    [FormerlySerializedAs("followSpeed")]
    [SerializeField] private float _followSpeed = 8f;
    [FormerlySerializedAs("minX")]
    [SerializeField] private float _minCameraX = -10f;
    [FormerlySerializedAs("maxX")]
    [SerializeField] private float _maxCameraX = 10f;
    [FormerlySerializedAs("minZ")]
    [SerializeField] private float _minCameraZ = -10f;
    [FormerlySerializedAs("maxZ")]
    [SerializeField] private float _maxCameraZ = 10f;

    private Transform _transform;

    private void Awake()
    {
        _transform = transform;
    }

    private void Start()
    {
        _transform.rotation = Quaternion.Euler(FixedRotationEuler);
    }

    private void LateUpdate()
    {
        if (_target == null)
            return;

        Vector3 desiredPosition = _target.position + _offsetFromTarget;
        desiredPosition.x = Mathf.Clamp(desiredPosition.x, _minCameraX, _maxCameraX);
        desiredPosition.z = Mathf.Clamp(desiredPosition.z, _minCameraZ, _maxCameraZ);

        _transform.position = Vector3.Lerp(_transform.position, desiredPosition, _followSpeed * Time.deltaTime);
    }
}
