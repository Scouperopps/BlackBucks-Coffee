using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    private const float RotationSqrMagnitudeThreshold = 0.01f;

    [FormerlySerializedAs("moveSpeed")]
    [SerializeField] private float _moveSpeed = 5f;
    [FormerlySerializedAs("rotationSpeed")]
    [SerializeField] private float _rotationSpeed = 10f;
    [FormerlySerializedAs("cameraTransform")]
    [SerializeField] private Transform _cameraTransform;

    private CharacterController _characterController;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();

        if (_cameraTransform == null)
        {
            _cameraTransform = Camera.main.transform;
        }
    }

    private void Update()
    {
        if (!CanMove())
            return;

        MoveRelativeToCamera();
    }

    private bool CanMove()
    {
        if (DeliveryOrderUI.IsOpen)
            return false;

        if (GameManager.Instance == null)
            return false;

        if (GameManager.Instance.IsPlaying)
            return true;

        if (GameManager.Instance.CurrentState != GameState.Tutorial)
            return false;

        if (TutorialManager.Instance == null || !TutorialManager.Instance.IsTutorialActive)
            return true;

        return TutorialManager.Instance.CurrentStep != TutorialStep.Welcome;
    }

    private void MoveRelativeToCamera()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        Vector3 cameraForward = _cameraTransform.forward;
        Vector3 cameraRight = _cameraTransform.right;

        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 movement = cameraForward * verticalInput + cameraRight * horizontalInput;
        _characterController.Move(movement * _moveSpeed * Time.deltaTime);

        if (movement.sqrMagnitude > RotationSqrMagnitudeThreshold)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        }
    }
}
