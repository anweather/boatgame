// Whether what stands somewhere can throw its shade where a shadow is drawn (#1647): the shadows end DrawnTo from the eye (the corner of the picture lies farther off than its middle), and a thing's shade falls away toward the ground as steeply as the light stands, so a thing farther off than its height reaches at this hour throws none that is seen. Never says no where it is not sure: the lowest ground asked about is the bottom of the lagoon, and the light is taken a little lower than it is.
using UnityEngine;

public readonly struct ShadeThrown
{
    public const float DrawnTo = 85f, Lowest = -14f, LowerBy = 0.01f, TurnedPast = 0.004f;

    readonly Vector3 eye;
    readonly float fall;
    public readonly Vector3 toLight;

    public ShadeThrown(Vector3 eye, Vector3 toLight)
    {
        this.eye = eye;
        this.toLight = toLight;
        float level = new Vector2(toLight.x, toLight.z).magnitude;
        fall = level < 1e-4f ? float.MaxValue : Mathf.Max(0f, toLight.y / level - LowerBy);
    }

    public bool Turned(Vector3 toLight) => (toLight - this.toLight).sqrMagnitude > TurnedPast * TurnedPast;

    public bool Falls(Vector3 lo, Vector3 hi)
    {
        var nearest = Vector3.Max(lo, Vector3.Min(hi, eye)) - eye;
        float off = new Vector2(nearest.x, nearest.z).magnitude - DrawnTo;
        return off <= 0f || hi.y - off * fall >= Mathf.Max(eye.y - DrawnTo, Lowest);
    }
}
