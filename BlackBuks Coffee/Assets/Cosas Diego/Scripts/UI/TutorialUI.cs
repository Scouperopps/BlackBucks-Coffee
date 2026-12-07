using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialUI : MonoBehaviour
{
    private const string GamepadKeySuffix = "_gamepad";
    private const string ProgressLocalizationKey = "tut_progress";

    [SerializeField] private TextMeshProUGUI _instructionText;
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private Button _nextButton;
    [SerializeField] private Button _skipButton;

    private bool _isSubscribedToTutorial;
    private bool _isSubscribedToDevice;
    private bool _isSubscribedToLanguage;

    private void OnEnable()
    {
        Subscribe();

        if (_nextButton != null)
        {
            _nextButton.gameObject.SetActive(false);
        }

        if (_skipButton != null)
        {
            _skipButton.onClick.RemoveListener(HandleSkipButtonClicked);
            _skipButton.onClick.AddListener(HandleSkipButtonClicked);
        }

        RefreshDisplay();
    }

    private void OnDisable()
    {
        if (_isSubscribedToTutorial && TutorialManager.Instance != null)
        {
            TutorialManager.Instance.OnTutorialStepChanged -= HandleStepChanged;
        }

        if (_isSubscribedToDevice && InputDeviceDetector.Instance != null)
        {
            InputDeviceDetector.Instance.OnDeviceChanged -= HandleDeviceChanged;
        }

        if (_isSubscribedToLanguage && LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged -= RefreshDisplay;
        }

        _isSubscribedToTutorial = false;
        _isSubscribedToDevice = false;
        _isSubscribedToLanguage = false;
    }

    private void Subscribe()
    {
        if (!_isSubscribedToTutorial && TutorialManager.Instance != null)
        {
            TutorialManager.Instance.OnTutorialStepChanged += HandleStepChanged;
            _isSubscribedToTutorial = true;
        }

        if (!_isSubscribedToDevice && InputDeviceDetector.Instance != null)
        {
            InputDeviceDetector.Instance.OnDeviceChanged += HandleDeviceChanged;
            _isSubscribedToDevice = true;
        }

        if (!_isSubscribedToLanguage && LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.OnLanguageChanged += RefreshDisplay;
            _isSubscribedToLanguage = true;
        }
    }

    private void HandleStepChanged(TutorialStep step)
    {
        RefreshDisplay();
    }

    private void HandleDeviceChanged(bool isUsingGamepad)
    {
        RefreshDisplay();
    }

    private void RefreshDisplay()
    {
        if (TutorialManager.Instance == null)
            return;

        ShowHint(TutorialManager.Instance.CurrentStep);
        ShowProgress();
    }

    private void ShowHint(TutorialStep step)
    {
        if (_instructionText == null)
            return;

        string localizationKey = GetHintLocalizationKey(step);
        string fallbackText = GetHintFallbackText(step);

        if (LocalizationManager.Instance == null)
        {
            _instructionText.text = fallbackText;
            return;
        }

        bool isUsingGamepad = InputDeviceDetector.Instance != null && InputDeviceDetector.Instance.IsUsingGamepad;
        string localizedText = isUsingGamepad
            ? LocalizationManager.Instance.GetLocalizedTextOrDefault(localizationKey + GamepadKeySuffix, "")
            : "";

        if (string.IsNullOrEmpty(localizedText))
        {
            localizedText = LocalizationManager.Instance.GetLocalizedTextOrDefault(localizationKey, fallbackText);
        }

        _instructionText.text = localizedText;
    }

    private void ShowProgress()
    {
        if (_progressText == null)
            return;

        int currentNumber = TutorialManager.Instance.CurrentCustomerNumber;
        int totalCount = TutorialManager.Instance.TotalCustomerCount;

        _progressText.text = LocalizationManager.Instance != null
            ? LocalizationManager.Instance.GetFormattedText(ProgressLocalizationKey, "Customer {0}/{1}", currentNumber, totalCount)
            : string.Format("Customer {0}/{1}", currentNumber, totalCount);
    }

    private string GetHintLocalizationKey(TutorialStep step)
    {
        switch (step)
        {
            case TutorialStep.CustomerArriving:
                return "tut_hint_arriving";
            case TutorialStep.TakeOrder:
                return "tut_hint_take_order";
            case TutorialStep.PrepareOrder:
                return "tut_hint_prepare";
            case TutorialStep.DiscardWrongItem:
                return "tut_hint_discard";
            case TutorialStep.DeliverOrder:
                return "tut_hint_deliver";
            case TutorialStep.CustomerPickup:
                return "tut_hint_pickup";
            default:
                return "btn_tutorial_complete";
        }
    }

    private string GetHintFallbackText(TutorialStep step)
    {
        switch (step)
        {
            case TutorialStep.CustomerArriving:
                return "A customer is walking up to the register...";
            case TutorialStep.TakeOrder:
                return "Go to the highlighted register and press E to take the order.";
            case TutorialStep.PrepareOrder:
                return "Pick up the order ingredients at the highlighted stations with E.";
            case TutorialStep.DiscardWrongItem:
                return "Wrong ingredient: throw it in the trash can with E.";
            case TutorialStep.DeliverOrder:
                return "Take the order to the delivery table, press E and type the customer's name.";
            case TutorialStep.CustomerPickup:
                return "Nice! The customer will pick up the order.";
            default:
                return "Great job! You have mastered the basics of BlackBuks Coffee.";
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
