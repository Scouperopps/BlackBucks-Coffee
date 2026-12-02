using UnityEngine;
using UnityEngine.Serialization;

public class PlayerInteraction : MonoBehaviour
{
    private const KeyCode InteractKey = KeyCode.E;
    private const KeyCode GamepadInteractButton = KeyCode.JoystickButton0;

    [FormerlySerializedAs("interactionRange")]
    [SerializeField] private float _interactionRange = 1.5f;

    private PlayerInventory _playerInventory;
    private IInteractable _closestInteractable;

    private void Awake()
    {
        _playerInventory = GetComponent<PlayerInventory>();
    }

    private void Update()
    {
        if (!CanInteract())
            return;

        FindClosestInteractable();

        bool isInteractPressed = Input.GetKeyDown(InteractKey) || Input.GetKeyDown(GamepadInteractButton);

        if (_closestInteractable != null && isInteractPressed)
        {
            _closestInteractable.Interact(_playerInventory);
        }
    }

    private bool CanInteract()
    {
        if (DeliveryOrderUI.IsOpen)
            return false;

        return GameManager.Instance != null && GameManager.Instance.IsGameplayActive;
    }

    private void FindClosestInteractable()
    {
        _closestInteractable = null;
        float closestDistance = Mathf.Infinity;

        Collider[] nearbyColliders = Physics.OverlapSphere(transform.position, _interactionRange);

        foreach (Collider nearbyCollider in nearbyColliders)
        {
            IInteractable interactable = nearbyCollider.GetComponentInParent<IInteractable>();

            if (interactable == null)
                continue;

            float distance = Vector3.Distance(transform.position, nearbyCollider.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                _closestInteractable = interactable;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _interactionRange);
    }
}
