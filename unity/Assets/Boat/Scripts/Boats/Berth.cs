using UnityEngine;

// A boat made fast at the dock (B102): held upright within a modest roll whatever the sea, so it rocks and tugs at its line but never capsizes; the change to its spin each physics step, from how it is tipped and how it turns. Woken from rest with nothing aboard to rouse her (B416), she is kept where she rested by her lines: the pull back to that place and heading each step.
public static class Berth
{
    public const float RocksFreely = 8f, MostTilt = 18f;
    public const float Stiffness = 60f, Damping = 6f;
    public const float KeptStiffness = 9f, KeptDamping = 6f;

    public static Vector3 Upright(Vector3 up, Vector3 spin, float dt)
    {
        float tilt = Vector3.Angle(up, Vector3.up);
        if (tilt <= RocksFreely) return Vector3.zero;
        var axis = Vector3.Cross(up, Vector3.up);
        if (axis.sqrMagnitude < 1e-8f) axis = Vector3.right;
        axis = axis.normalized;
        var tipping = spin - Vector3.up * Vector3.Dot(spin, Vector3.up);
        float over = Mathf.Min(tilt, MostTilt) - RocksFreely;
        float damp = Mathf.Min(1f, Damping * dt);
        var change = axis * (Stiffness * over * Mathf.Deg2Rad * dt) - tipping * damp;
        if (tilt >= MostTilt)
        {
            float further = Vector3.Dot(spin + change, -axis);
            if (further > 0f) change += axis * further;
        }
        return change;
    }

    public static Vector3 Kept(Vector3 at, Vector3 going, Vector3 restAt)
    {
        var off = restAt - at;
        off.y = 0f;
        going.y = 0f;
        return off * KeptStiffness - going * KeptDamping;
    }

    public static float KeptTurn(float yaw, float yawSpin, float restYaw) => Mathf.DeltaAngle(yaw, restYaw) * Mathf.Deg2Rad * KeptStiffness - yawSpin * KeptDamping;
}
