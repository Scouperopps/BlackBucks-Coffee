using System;
using UnityEngine;

public class InputDeviceDetector : Singleton<InputDeviceDetector>
{
    private const int GamepadDetectionButtonCount = 16;
    private const int JoystickExclusionButtonCount = 20;
    private const float StickDeadZone = 0.2f;

    private static readonly KeyCode[] KeyboardMovementKeys =
    {
        KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D,
        KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.LeftArrow, KeyCode.RightArrow
    };

    public bool IsUsingGamepad { get; private set; }

    public event Action<bool> OnDeviceChanged;

    protected override bool PersistAcrossScenes => true;

    private void Update()
    {
        if (IsGamepadInputDetected())
        {
            SetUsingGamepad(true);
            return;
        }

        if (IsKeyboardOrMouseInputDetected())
        {
            SetUsingGamepad(false);
        }
    }

    private void SetUsingGamepad(bool isUsingGamepad)
    {
        if (IsUsingGamepad == isUsingGamepad)
            return;

        IsUsingGamepad = isUsingGamepad;
        OnDeviceChanged?.Invoke(IsUsingGamepad);
    }

    private bool IsGamepadInputDetected()
    {
        if (IsAnyJoystickButtonDown(GamepadDetectionButtonCount))
            return true;

        bool isStickMoved =
            Mathf.Abs(Input.GetAxisRaw("Horizontal")) > StickDeadZone ||
            Mathf.Abs(Input.GetAxisRaw("Vertical")) > StickDeadZone;

        return isStickMoved && !IsAnyKeyboardMovementKeyHeld();
    }

    private bool IsKeyboardOrMouseInputDetected()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
            return true;

        return Input.anyKeyDown && !IsAnyJoystickButtonDown(JoystickExclusionButtonCount);
    }

    private bool IsAnyJoystickButtonDown(int buttonCount)
    {
        for (int i = 0; i < buttonCount; i++)
        {
            if (Input.GetKeyDown(KeyCode.JoystickButton0 + i))
                return true;
        }

        return false;
    }

    private bool IsAnyKeyboardMovementKeyHeld()
    {
        foreach (KeyCode key in KeyboardMovementKeys)
        {
            if (Input.GetKey(key))
                return true;
        }

        return false;
    }
}
