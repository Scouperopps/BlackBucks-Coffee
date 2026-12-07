using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class DeliveryOrderUI : MonoBehaviour
{
    public enum ComboButton
    {
        LT,
        RT,
        X,
        Y
    }

    [Serializable]
    public class ComboGuideRow
    {
        public GameObject rowRoot;
        public TextMeshProUGUI customerNameText;
        public Image[] buttonIcons = new Image[4];
    }

    private const KeyCode GamepadConfirmButton = KeyCode.JoystickButton0;
    private const KeyCode GamepadBackButton = KeyCode.JoystickButton1;
    private const KeyCode GamepadXButton = KeyCode.JoystickButton2;
    private const KeyCode GamepadYButton = KeyCode.JoystickButton3;
    private const KeyCode GamepadLeftBumperButton = KeyCode.JoystickButton4;
    private const KeyCode GamepadRightBumperButton = KeyCode.JoystickButton5;
    private const string LeftTriggerAxisName = "LT";
    private const string RightTriggerAxisName = "RT";
    private const float TriggerPressThreshold = 0.5f;
    private const int MaxComboLength = 4;

    public static readonly Dictionary<string, ComboButton[]> ComboByCustomerName =
        new Dictionary<string, ComboButton[]>
        {
            { "Michelle", new[] { ComboButton.LT, ComboButton.RT, ComboButton.X, ComboButton.Y } },
            { "Omar", new[] { ComboButton.RT, ComboButton.RT } },
            { "Aime", new[] { ComboButton.LT, ComboButton.LT } },
            { "Mateo", new[] { ComboButton.X, ComboButton.X, ComboButton.Y } },
            { "Diego", new[] { ComboButton.Y, ComboButton.Y } },
            { "Daniel", new[] { ComboButton.LT, ComboButton.X, ComboButton.X } },
            { "Valentina", new[] { ComboButton.RT, ComboButton.Y, ComboButton.X } },
            { "Carlos", new[] { ComboButton.X, ComboButton.Y, ComboButton.LT } },
            { "Elena", new[] { ComboButton.Y, ComboButton.X, ComboButton.RT } },
            { "Andres", new[] { ComboButton.LT, ComboButton.Y, ComboButton.Y } }
        };

    [FormerlySerializedAs("deliveryPanel")]
    [SerializeField] private GameObject _deliveryPanel;
    [FormerlySerializedAs("customerNameInput")]
    [SerializeField] private TMP_InputField _customerNameInput;
    [FormerlySerializedAs("statusText")]
    [SerializeField] private TextMeshProUGUI _statusText;
    [FormerlySerializedAs("confirmButton")]
    [SerializeField] private Button _confirmButton;
    [FormerlySerializedAs("gamepadComboContainer")]
    [SerializeField] private GameObject _gamepadComboContainer;
    [FormerlySerializedAs("currentComboSequenceText")]
    [SerializeField] private TextMeshProUGUI _comboSequenceText;
    [FormerlySerializedAs("comboGuideRows")]
    [SerializeField] private ComboGuideRow[] _comboGuideRows;
    [FormerlySerializedAs("ltSprite")]
    [SerializeField] private Sprite _leftTriggerSprite;
    [FormerlySerializedAs("rtSprite")]
    [SerializeField] private Sprite _rightTriggerSprite;
    [FormerlySerializedAs("xSprite")]
    [SerializeField] private Sprite _xButtonSprite;
    [FormerlySerializedAs("ySprite")]
    [SerializeField] private Sprite _yButtonSprite;
    [FormerlySerializedAs("autoConfirmOnComboMatch")]
    [SerializeField] private bool _autoConfirmOnComboMatch = true;

    private readonly List<ComboButton> _enteredCombo = new List<ComboButton>();

    private OrderTable _currentTable;
    private OrderTable.StoredOrder _currentOrder;
    private string _matchedCustomerName = "";
    private bool _wasLeftTriggerDown;
    private bool _wasRightTriggerDown;
    private bool _isLeftTriggerAxisAvailable = true;
    private bool _isRightTriggerAxisAvailable = true;

    public static bool IsOpen { get; private set; }
    public static int LastClosedFrame { get; private set; }

    private void Awake()
    {
        if (_deliveryPanel != null)
        {
            _deliveryPanel.SetActive(false);
        }

        if (_confirmButton != null)
        {
            _confirmButton.onClick.AddListener(ConfirmOrder);
        }

        if (_customerNameInput != null)
        {
            _customerNameInput.onValueChanged.AddListener(UpdateNamePreview);
            _customerNameInput.onSubmit.AddListener(HandleNameSubmitted);
        }

        PopulateComboGuide();
    }

    private void OnEnable()
    {
        if (InputDeviceDetector.Instance != null)
        {
            InputDeviceDetector.Instance.OnDeviceChanged += HandleDeviceChanged;
        }
    }

    private void OnDisable()
    {
        if (InputDeviceDetector.Instance != null)
        {
            InputDeviceDetector.Instance.OnDeviceChanged -= HandleDeviceChanged;
        }
    }

    private void OnDestroy()
    {
        IsOpen = false;

        if (_confirmButton != null)
        {
            _confirmButton.onClick.RemoveListener(ConfirmOrder);
        }

        if (_customerNameInput != null)
        {
            _customerNameInput.onValueChanged.RemoveListener(UpdateNamePreview);
            _customerNameInput.onSubmit.RemoveListener(HandleNameSubmitted);
        }
    }

    private void Update()
    {
        if (!IsOpen)
            return;

        if (!GameManager.IsGameplayActiveNow)
        {
            ClosePanel();
            return;
        }

        if (IsUsingGamepad())
        {
            HandleGamepadComboInput();
        }
        else
        {
            KeepInputFieldFocused();
            HandleKeyboardInput();
        }
    }

    public void OpenForOrder(OrderTable table, OrderTable.StoredOrder order)
    {
        if (_deliveryPanel == null || table == null || order == null)
            return;

        _currentTable = table;
        _currentOrder = order;
        ResetCombo();

        _deliveryPanel.SetActive(true);
        IsOpen = true;

        ApplyInputModeUI(IsUsingGamepad());
    }

    public void ClosePanel()
    {
        if (_deliveryPanel != null)
        {
            _deliveryPanel.SetActive(false);
        }

        LastClosedFrame = Time.frameCount;
        IsOpen = false;

        _currentTable = null;
        _currentOrder = null;
        ResetCombo();
    }

    private string GetText(string key, string fallbackText, params object[] arguments)
    {
        if (LocalizationManager.Instance == null)
            return string.Format(fallbackText, arguments);

        return LocalizationManager.Instance.GetFormattedText(key, fallbackText, arguments);
    }

    private bool IsUsingGamepad()
    {
        return InputDeviceDetector.Instance != null && InputDeviceDetector.Instance.IsUsingGamepad;
    }
    private void KeepInputFieldFocused()
    {
        if (_customerNameInput == null)
            return;

        if (!_customerNameInput.isFocused)
        {
            _customerNameInput.ActivateInputField();
            _customerNameInput.Select();
        }
    }
    private void SetStatusText(string message)
    {
        if (_statusText != null)
        {
            _statusText.text = message;
        }
    }

    private void ResetCombo()
    {
        _enteredCombo.Clear();
        _matchedCustomerName = "";
    }

    private void PopulateComboGuide()
    {
        if (_comboGuideRows == null)
            return;

        int rowIndex = 0;

        foreach (KeyValuePair<string, ComboButton[]> entry in ComboByCustomerName)
        {
            if (rowIndex >= _comboGuideRows.Length)
                break;

            FillComboGuideRow(_comboGuideRows[rowIndex], entry.Key, entry.Value);
            rowIndex++;
        }
    }

    private void FillComboGuideRow(ComboGuideRow row, string customerName, ComboButton[] sequence)
    {
        if (row == null || row.rowRoot == null)
            return;

        row.rowRoot.SetActive(true);

        if (row.customerNameText != null)
        {
            row.customerNameText.text = customerName;
        }

        for (int i = 0; i < row.buttonIcons.Length; i++)
        {
            if (row.buttonIcons[i] == null)
                continue;

            bool hasButtonAtIndex = i < sequence.Length;
            row.buttonIcons[i].gameObject.SetActive(hasButtonAtIndex);

            if (hasButtonAtIndex)
            {
                row.buttonIcons[i].sprite = GetSpriteForButton(sequence[i]);
            }
        }
    }

    private Sprite GetSpriteForButton(ComboButton button)
    {
        switch (button)
        {
            case ComboButton.LT:
                return _leftTriggerSprite;
            case ComboButton.RT:
                return _rightTriggerSprite;
            case ComboButton.X:
                return _xButtonSprite;
            case ComboButton.Y:
                return _yButtonSprite;
            default:
                return null;
        }
    }

    private void HandleDeviceChanged(bool isUsingGamepad)
    {
        if (!IsOpen)
            return;

        ApplyInputModeUI(isUsingGamepad);
    }

    private void ApplyInputModeUI(bool isUsingGamepad)
    {
        if (_customerNameInput != null)
        {
            _customerNameInput.gameObject.SetActive(!isUsingGamepad);
        }

        if (_gamepadComboContainer != null)
        {
            _gamepadComboContainer.SetActive(isUsingGamepad);
        }

        if (isUsingGamepad)
        {
            UpdateComboFeedback();
            return;
        }

        if (_customerNameInput != null)
        {
            _customerNameInput.text = "";
            _customerNameInput.ActivateInputField();
            _customerNameInput.Select();
        }

        SetStatusText("Type the customer name.");
    }

    private void UpdateNamePreview(string enteredName)
    {
        SetStatusText(string.IsNullOrWhiteSpace(enteredName)
            ? "Type the customer name."
            : "Customer: " + enteredName);
    }

    private void HandleNameSubmitted(string enteredName)
    {
        ConfirmOrder();
    }

    private void HandleKeyboardInput()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ClosePanel();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            ConfirmOrder();
        }
    }

    private void HandleGamepadComboInput()
    {
        ComboButton? pressedButton = ReadPressedComboButton();

        if (pressedButton.HasValue)
        {
            _enteredCombo.Add(pressedButton.Value);
            UpdateMatchedCustomerName();
            UpdateComboFeedback();

            if (_autoConfirmOnComboMatch && !string.IsNullOrEmpty(_matchedCustomerName))
            {
                ConfirmOrder();
            }

            return;
        }

        if (Input.GetKeyDown(GamepadBackButton))
        {
            RemoveLastComboButtonOrClose();
            return;
        }

        if (Input.GetKeyDown(GamepadConfirmButton) && !string.IsNullOrEmpty(_matchedCustomerName))
        {
            ConfirmOrder();
        }
    }

    private void RemoveLastComboButtonOrClose()
    {
        if (_enteredCombo.Count == 0)
        {
            ClosePanel();
            return;
        }

        _enteredCombo.RemoveAt(_enteredCombo.Count - 1);
        UpdateMatchedCustomerName();
        UpdateComboFeedback();
    }

    private ComboButton? ReadPressedComboButton()
    {
        if (Input.GetKeyDown(GamepadXButton)) return ComboButton.X;
        if (Input.GetKeyDown(GamepadYButton)) return ComboButton.Y;

        bool isLeftTriggerDown = IsTriggerPressed(LeftTriggerAxisName, ref _isLeftTriggerAxisAvailable) || Input.GetKey(GamepadLeftBumperButton);
        bool isRightTriggerDown = IsTriggerPressed(RightTriggerAxisName, ref _isRightTriggerAxisAvailable) || Input.GetKey(GamepadRightBumperButton);

        bool wasLeftTriggerJustPressed = isLeftTriggerDown && !_wasLeftTriggerDown;
        bool wasRightTriggerJustPressed = isRightTriggerDown && !_wasRightTriggerDown;

        _wasLeftTriggerDown = isLeftTriggerDown;
        _wasRightTriggerDown = isRightTriggerDown;

        if (wasLeftTriggerJustPressed) return ComboButton.LT;
        if (wasRightTriggerJustPressed) return ComboButton.RT;

        return null;
    }

    private bool IsTriggerPressed(string axisName, ref bool isAxisAvailable)
    {
        if (!isAxisAvailable)
            return false;

        try
        {
            return Input.GetAxisRaw(axisName) > TriggerPressThreshold;
        }
        catch (ArgumentException)
        {
            isAxisAvailable = false;
            return false;
        }
    }

    private void UpdateMatchedCustomerName()
    {
        _matchedCustomerName = "";

        foreach (KeyValuePair<string, ComboButton[]> entry in ComboByCustomerName)
        {
            if (IsEnteredComboEqualTo(entry.Value))
            {
                _matchedCustomerName = entry.Key;
                return;
            }
        }

        if (_enteredCombo.Count >= MaxComboLength)
        {
            _enteredCombo.Clear();
            SetStatusText("Wrong combo. Try again.");
        }
    }

    private bool IsEnteredComboEqualTo(ComboButton[] targetCombo)
    {
        if (targetCombo.Length != _enteredCombo.Count)
            return false;

        for (int i = 0; i < targetCombo.Length; i++)
        {
            if (targetCombo[i] != _enteredCombo[i])
                return false;
        }

        return true;
    }

    private void UpdateComboFeedback()
    {
        if (_comboSequenceText != null)
        {
            _comboSequenceText.text = _enteredCombo.Count == 0
                ? GetText("msg_enter_combo_hint", "Enter the customer combo...")
                : string.Join(" - ", _enteredCombo);
        }

        if (_statusText == null)
            return;

        if (!string.IsNullOrEmpty(_matchedCustomerName))
        {
            _statusText.text = GetText("msg_calling_customer", "Calling {0}!", _matchedCustomerName);
        }
        else if (_enteredCombo.Count > 0)
        {
            _statusText.text = GetText("msg_combo_current", "Combo: {0}  (B: Delete)", string.Join(" + ", _enteredCombo));
        }
        else
        {
            _statusText.text = GetText("msg_enter_combo_exit", "Enter the customer combo (B: Exit)");
        }
    }

    private void ConfirmOrder()
    {
        if (_deliveryPanel == null || !_deliveryPanel.activeSelf)
            return;

        if (_currentTable == null || _currentOrder == null)
        {
            SetStatusText("No order selected.");
            return;
        }

        bool isUsingGamepad = IsUsingGamepad();
        string customerName = ReadCustomerName(isUsingGamepad);

        if (string.IsNullOrWhiteSpace(customerName))
        {
            SetStatusText(isUsingGamepad ? "Complete a valid combo." : "You must type a name.");
            return;
        }

        if (_currentTable.TryAssignCustomerName(_currentOrder, customerName))
        {
            ClosePanel();
            return;
        }

        SetStatusText(_currentTable.LastAssignmentMessage);

        if (isUsingGamepad)
        {
            ResetCombo();
            UpdateComboFeedback();
        }
        else if (_customerNameInput != null)
        {
            _customerNameInput.ActivateInputField();
            _customerNameInput.Select();
        }
    }

    private string ReadCustomerName(bool isUsingGamepad)
    {
        if (isUsingGamepad)
            return _matchedCustomerName;

        return _customerNameInput != null ? _customerNameInput.text.Trim() : "";
    }
}
