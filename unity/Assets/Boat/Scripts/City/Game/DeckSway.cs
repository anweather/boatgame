using UnityEngine;

// How people on a rolling deck stand and sit (#1631): the deck's lean, and the same lean a beat late, kept from the ship's own turning on every machine, so that nothing is sent. Somebody on their feet goes with her first and rights themself after; somebody sitting goes with the deck they sit on and only their back comes after. Each has a beat of their own, between a quicker and a slower.
public sealed class DeckSway
{
    public const float Quick = 0.45f, Slow = 0.95f, Rights = 0.82f, BackRights = 0.7f, MostLean = 0.5f;

    Vector2 now, quick, slow;
    bool any;

    public DeckSway Kept() => (DeckSway)MemberwiseClone();

    public static Vector2 Lean(Quaternion ship)
    {
        var up = Quaternion.Inverse(Level(ship)) * (ship * Vector3.up);
        return new Vector2(Mathf.Atan2(up.z, up.y), Mathf.Atan2(up.x, up.y));
    }

    public static Quaternion Level(Quaternion ship)
    {
        var ahead = ship * Vector3.forward;
        return Quaternion.Euler(0f, Mathf.Atan2(ahead.x, ahead.z) * Mathf.Rad2Deg, 0f);
    }

    public static Quaternion Of(Vector2 lean) => Quaternion.FromToRotation(Vector3.up, new Vector3(Mathf.Tan(Mathf.Clamp(lean.y, -1.2f, 1.2f)), 1f, Mathf.Tan(Mathf.Clamp(lean.x, -1.2f, 1.2f))).normalized);

    public void Step(Quaternion ship, float dt)
    {
        now = Lean(ship);
        if (!any) quick = slow = now;
        any = true;
        quick += (now - quick) * (1f - Mathf.Exp(-dt / Quick));
        slow += (now - slow) * (1f - Mathf.Exp(-dt / Slow));
    }

    public Vector2 Late(float own) => Vector2.Lerp(quick, slow, own);

    public Quaternion Standing(Quaternion ship, float turn, float own) => Level(ship) * Of(Vector2.ClampMagnitude(now - Late(own) * Rights, MostLean)) * Quaternion.Euler(0f, turn, 0f);

    public Vector2 Back(float turn, float own)
    {
        var late = Late(own) * BackRights;
        float a = turn * Mathf.Deg2Rad, ahead = late.x * Mathf.Cos(a) + late.y * Mathf.Sin(a), side = late.y * Mathf.Cos(a) - late.x * Mathf.Sin(a);
        return Vector2.ClampMagnitude(new Vector2(-ahead, side), MostLean);
    }
}
