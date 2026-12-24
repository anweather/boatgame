using UnityEngine;
using UnityEngine.InputSystem;

// The player's intent from the keyboard, the mouse and the gamepad (B170): WASD or the left stick to move, the mouse or the right stick to look (by the player's settings, upside down if asked), the mouse's buttons or the triggers for the hands (the left ones the left hand and arm, the right ones the right: the bumpers and the middle and side mouse buttons raise an empty hand's arm, and E the right one, for a trackpad has no middle button), Space, X or the south button to jump, C or the east button to rest, Shift held or the left stick pressed to run; both sticks clicked together turn flying on or off (B317; Unity's own rendering debugger, which both sticks also open, is turned off). In flight, how far the right trigger is pulled boosts and the left brakes, or E and Q, or the right and left mouse buttons (#1530). A click takes the mouse back when the menu is shut (Esc is the menu's).
public sealed class DeviceIntent : IIntentSource
{
    readonly Sailor sailor;

    public DeviceIntent(Sailor sailor)
    {
        this.sailor = sailor;
        UnityEngine.Rendering.DebugManager.instance.enableRuntimeUI = false;
    }

    public SailorIntent Read()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        var pad = Gamepad.current;
        var i = new SailorIntent
        {
            jump = kb != null && (kb.spaceKey.wasPressedThisFrame || kb.xKey.wasPressedThisFrame) || pad != null && pad.buttonSouth.wasPressedThisFrame,
            rest = kb != null && kb.cKey.wasPressedThisFrame || pad != null && pad.buttonEast.wasPressedThisFrame,
            jumpHeld = kb != null && (kb.spaceKey.isPressed || kb.xKey.isPressed) || pad != null && pad.buttonSouth.isPressed,
            restHeld = kb != null && kb.cKey.isPressed || pad != null && pad.buttonEast.isPressed,
        };
        if (kb != null) i.move += new Vector2((kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f), (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f));
        if (mouse != null)
        {
            if (Cursor.lockState == CursorLockMode.Locked) i.look += mouse.delta.ReadValue() * sailor.MouseTurn;
            else if (mouse.leftButton.wasPressedThisFrame && !MenuRows.Open) Cursor.lockState = CursorLockMode.Locked;
            i.left |= mouse.leftButton.isPressed && Cursor.lockState == CursorLockMode.Locked;
            i.right |= mouse.rightButton.isPressed;
            i.upLeft |= mouse.backButton.isPressed;
            i.upRight |= mouse.middleButton.isPressed || mouse.forwardButton.isPressed;
        }
        if (pad != null)
        {
            i.stick = pad.leftStick.ReadValue();
            i.move += i.stick;
            i.look += pad.rightStick.ReadValue() * (sailor.padLook * Settings.Pad) * GameClock.FrameTookSeconds * new Vector2(1f, 1f);
            i.left |= pad.leftTrigger.ReadValue() > 0.4f;
            i.right |= pad.rightTrigger.ReadValue() > 0.4f;
            i.upLeft |= pad.leftShoulder.isPressed;
            i.upRight |= pad.rightShoulder.isPressed;
            i.runToggled = pad.leftStickButton.wasPressedThisFrame;
            i.flyToggled = pad.leftStickButton.isPressed && pad.rightStickButton.isPressed && (pad.leftStickButton.wasPressedThisFrame || pad.rightStickButton.wasPressedThisFrame);
            if (i.flyToggled) i.runToggled = false;
        }
        if (kb != null)
        {
            i.boost = Mathf.Max(i.boost, kb.eKey.isPressed ? 1f : 0f);
            i.brake = Mathf.Max(i.brake, kb.qKey.isPressed ? 1f : 0f);
            i.upRight |= kb.eKey.isPressed && !sailor.Flying;
        }
        if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
        {
            i.boost = Mathf.Max(i.boost, mouse.rightButton.isPressed ? 1f : 0f);
            i.brake = Mathf.Max(i.brake, mouse.leftButton.isPressed ? 1f : 0f);
        }
        if (pad != null)
        {
            i.boost = Mathf.Max(i.boost, pad.rightTrigger.ReadValue());
            i.brake = Mathf.Max(i.brake, pad.leftTrigger.ReadValue());
        }
        i.runHeld = kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed);
        if (Settings.InvertY) i.look.y = -i.look.y;
        return i;
    }
}
