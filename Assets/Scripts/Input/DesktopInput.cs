using UnityEngine;
using UnityEngine.InputSystem;

public class DesktopInput : InputProvider
{
    public Camera cam;

    void Start()
    {
        if (cam == null) cam = Camera.main;
    }

    public override bool SelectPressed =>
        Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

    public override Ray PointerRay =>
        cam.ScreenPointToRay(Mouse.current.position.ReadValue());

    public override bool ConfirmPressed =>
        Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

    public override bool RestartPressed =>
        Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;

    public override int FaultRequest
    {
        get
        {
            if (Keyboard.current == null) return -1;
            if (Keyboard.current.digit1Key.wasPressedThisFrame) return 0;
            if (Keyboard.current.digit2Key.wasPressedThisFrame) return 1;
            if (Keyboard.current.digit3Key.wasPressedThisFrame) return 2;
            return -1;
        }
    }
}