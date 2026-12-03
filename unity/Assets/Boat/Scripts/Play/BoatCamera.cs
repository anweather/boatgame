using UnityEngine;
using UnityEngine.InputSystem;

// A camera that follows the boat at the helm: hold the right mouse button (or the right stick) to look
// round it, scroll to come closer or stand off. It follows the boat's heading slowly, not its roll, so
// the sea stays level on screen and the boat's heel and pitch read as the boat moving.
public class BoatCamera : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public Helm helm;
    public float distance = 14f, height = 3f;
    public float minDistance = 4f, maxDistance = 80f;

    float yaw, pitch = 14f;
    Vector3 focus;
    float headingYaw;

    void LateUpdate()
    {
        using var cost = Cost.Of("BoatCamera.LateUpdate");
        var boat = helm != null ? helm.Boat : null;
        if (boat == null) return;
        var mouse = Mouse.current;
        var pad = Gamepad.current;
        if (mouse != null)
        {
            if (mouse.rightButton.isPressed)
            {
                var d = mouse.delta.ReadValue();
                yaw += d.x * 0.15f;
                pitch = Mathf.Clamp(pitch - d.y * 0.15f, -5f, 80f);
            }
            float scroll = mouse.scroll.ReadValue().y;
            if (scroll != 0f) distance = Mathf.Clamp(distance * (scroll > 0f ? 0.88f : 1.14f), minDistance, maxDistance);
        }
        if (pad != null)
        {
            var r = pad.rightStick.ReadValue();
            yaw += r.x * 120f * GameClock.Step;
            pitch = Mathf.Clamp(pitch - r.y * 80f * GameClock.Step, -5f, 80f);
        }

        float size = Mathf.Max(boat.design.length, 4f);
        var target = boat.transform.position + Vector3.up * (height * size / 10f);
        focus = Vector3.Lerp(focus == Vector3.zero ? target : focus, target, 1f - Mathf.Exp(-8f * GameClock.Step));
        var fwd = Vector3.ProjectOnPlane(boat.transform.forward, Vector3.up);
        if (fwd.sqrMagnitude > 1e-4f)
            headingYaw = Mathf.LerpAngle(headingYaw, Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg, 1f - Mathf.Exp(-1.5f * GameClock.Step));
        var turn = Quaternion.Euler(pitch, headingYaw + yaw, 0f);
        var pos = focus - turn * Vector3.forward * (distance * size / 8f);
        // Stay above the water.
        if (theSea.Here) pos.y = Mathf.Max(pos.y, theSea.HeightAt(pos) + 0.8f);
        transform.SetPositionAndRotation(pos, Quaternion.LookRotation(focus - pos, Vector3.up));
    }
}
