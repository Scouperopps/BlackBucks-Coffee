using UnityEngine;
using UnityEngine.Serialization;

public class PlayerInteraction : MonoBehaviour
{
    private const KeyCode InteractKey = KeyCode.E;
    private const KeyCode GamepadInteractButton = KeyCode.JoystickButton0;
    private const int MaxNearbyColliders = 32;

    [FormerlySerializedAs("interactionRange")]
    [SerializeField] private float _interactionRange = 1.5f;

    private readonly Collider[] _nearbyColliders = new Collider[MaxNearbyColliders];

    private Transform _transform;
    private PlayerInventory _playerInventory;

    private void Awake()
    {
        _transform = transform;
        _playerInventory = GetComponent<PlayerInventory>();
    }

    private void Update()
    {
        bool isInteractPressed = Input.GetKeyDown(InteractKey) || Input.GetKeyDown(GamepadInteractButton);

        if (!isInteractPressed || !CanInteract())
            return;

        IInteractable closestInteractable = FindClosestInteractable();

        if (closestInteractable != null)
        {
            closestInteractable.Interact(_playerInventory);
        }
    }

    private bool CanInteract()
    {
        if (TutorialManager.Instance != null && TutorialManager.Instance.IsMovementLocked)
            return false;

        return !DeliveryOrderUI.IsOpen && GameManager.IsGameplayActiveNow;
    }

    private IInteractable FindClosestInteractable()
    {
        Vector3 playerPosition = _transform.position;
        int colliderCount = Physics.OverlapSphereNonAlloc(playerPosition, _interactionRange, _nearbyColliders);

        IInteractable closestInteractable = null;
        float closestDistance = Mathf.Infinity;

        for (int i = 0; i < colliderCount; i++)
        {
            IInteractable interactable = _nearbyColliders[i].GetComponentInParent<IInteractable>();

            if (interactable == null)
                continue;

            float distance = Vector3.Distance(playerPosition, _nearbyColliders[i].transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestInteractable = interactable;
            }
        }

        return closestInteractable;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _interactionRange);
    }
}
