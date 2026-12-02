using UnityEngine;
using UnityEngine.Serialization;

public class TutorialStepZone : MonoBehaviour
{
    private const string PlayerTag = "Player";

    [FormerlySerializedAs("stepToComplete")]
    [SerializeField] private TutorialStep _stepToComplete = TutorialStep.MoveToRegister;
    [FormerlySerializedAs("requireInteraction")]
    [SerializeField] private bool _requiresInteraction = false;

    private bool _isPlayerInside;

    private void Update()
    {
        if (_requiresInteraction && _isPlayerInside && Input.GetKeyDown(KeyCode.E))
        {
            CompleteTutorialStep();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayerCollider(other))
            return;

        _isPlayerInside = true;

        if (!_requiresInteraction)
        {
            CompleteTutorialStep();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (IsPlayerCollider(other))
        {
            _isPlayerInside = false;
        }
    }

    private void CompleteTutorialStep()
    {
        if (TutorialManager.Instance == null)
        {
            Debug.LogWarning("[TutorialStepZone] There is no TutorialManager in the scene.");
            return;
        }

        TutorialManager.Instance.CompleteStep(_stepToComplete);
    }

    private bool IsPlayerCollider(Collider other)
    {
        return other.CompareTag(PlayerTag) || other.GetComponentInParent<PlayerMovement>() != null;
    }
}
