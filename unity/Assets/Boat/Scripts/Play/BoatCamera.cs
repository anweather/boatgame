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
                HelmSums.Looked(mouse.delta.ReadValue(), ref yaw, ref pitch);
            }
            distance = HelmSums.Scrolled(distance, mouse.scroll.ReadValue().y, minDistance, maxDistance);
        }
        if (pad != null)
        {
            HelmSums.Stick(pad.rightStick.ReadValue(), GameClock.Step, ref yaw, ref pitch);
        }

        float size = HelmSums.Size(boat.design.length);
        focus = HelmSums.Focus(focus, boat.transform.position, height, size, GameClock.Step);
        headingYaw = HelmSums.Heading(headingYaw, boat.transform.forward, GameClock.Step);
        var turn = Quaternion.Euler(pitch, headingYaw + yaw, 0f);
        var pos = HelmSums.Placed(focus, turn, distance, size);
        if (theSea.Here) pos.y = HelmSums.OverTheSea(pos.y, theSea.HeightAt(pos));
        transform.SetPositionAndRotation(pos, Quaternion.LookRotation(focus - pos, Vector3.up));
    }
}
