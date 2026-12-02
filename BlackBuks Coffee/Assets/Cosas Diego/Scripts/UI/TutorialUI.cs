using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialUI : MonoBehaviour
{
    private static readonly Dictionary<TutorialStep, (string LocalizationKey, string FallbackText)> StepInstructions =
        new Dictionary<TutorialStep, (string, string)>
        {
            {
                TutorialStep.Welcome,
                ("btn_tutorial_welcome", "Welcome to BlackBuks Coffee! Press Continue to learn how to run the cafe.")
            },
            {
                TutorialStep.MoveToRegister,
                ("btn_tutorial_move", "Use WASD or the Arrow keys to walk to the cash register on the central counter.")
            },
            {
                TutorialStep.TakeOrder,
                ("btn_tutorial_order", "Stand in front of the cash register and press E to interact with the customer and take their order.")
            },
            {
                TutorialStep.PrepareCoffee,
                ("btn_tutorial_prepare", "Pick up the order items with E: cups on the central counter, or blue glasses and muffins on the left bar.")
            },
            {
                TutorialStep.ServeCustomer,
                ("btn_tutorial_serve", "Go to the delivery area on the counter, press E to type the customer name and deliver their order.")
            },
            {
                TutorialStep.Completed,
                ("btn_tutorial_complete", "Great job! You have mastered the basics of BlackBuks Coffee.")
            }
        };

    [SerializeField] private TextMeshProUGUI _instructionText;
    [SerializeField] private Button _nextButton;
    [SerializeField] private Button _skipButton;

    private void OnEnable()
    {
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.OnTutorialStepChanged += UpdateTutorialUI;
            UpdateTutorialUI(TutorialManager.Instance.CurrentStep);
        }

        if (_nextButton != null)
        {
            _nextButton.onClick.RemoveAllListeners();
            _nextButton.onClick.AddListener(HandleNextButtonClicked);
        }

        if (_skipButton != null)
        {
            _skipButton.onClick.RemoveAllListeners();
            _skipButton.onClick.AddListener(HandleSkipButtonClicked);
        }
    }

    private void OnDisable()
    {
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.OnTutorialStepChanged -= UpdateTutorialUI;
        }
    }

    private void UpdateTutorialUI(TutorialStep currentStep)
    {
        if (_nextButton != null)
        {
            bool shouldShowNextButton = currentStep == TutorialStep.Welcome || currentStep == TutorialStep.Completed;
            _nextButton.gameObject.SetActive(shouldShowNextButton);
        }

        if (StepInstructions.TryGetValue(currentStep, out var instruction))
        {
            ShowInstruction(instruction.LocalizationKey, instruction.FallbackText);
        }
    }

    private void ShowInstruction(string localizationKey, string fallbackText)
    {
        if (_instructionText == null)
            return;

        _instructionText.text = LocalizationManager.Instance != null
            ? LocalizationManager.Instance.GetLocalizedText(localizationKey)
            : fallbackText;
    }

    private void HandleNextButtonClicked()
    {
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.OnNextButtonClicked();
        }
    }

    private void HandleSkipButtonClicked()
    {
        if (TutorialManager.Instance != null)
        {
            TutorialManager.Instance.CancelTutorial();
        }
    }
}
