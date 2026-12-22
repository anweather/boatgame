using UnityEngine;

// The helm's keys as plain sums (out of Helm, R47): the sail raised a step or reefed a step, the move keys turned into rowing, a motor's throttle and the rudder, the sheet trimmed by hand or by the crew, the wind stronger or weaker by a whole level and turned by the comma and the full stop, and the next boat's helm passing over a stowed one; Helm reads the keyboard and the pad and sets the boat.
public static class HelmKeys
{
    public const float TrimsBy = 30f, AutoTrimsBy = 40f, WindTurns = 30f;

    public static float Raised(float set) => Mathf.Min(1f, set < 0.01f ? 0.5f : 1f);

    public static float Reefed(float set) => set > 0.75f ? 0.5f : 0f;

    public static float Rowed(bool motor, float row) => motor ? 0f : Mathf.Clamp(row, -1f, 1f);

    public static float Throttled(bool motor, float row) => motor ? Mathf.Clamp(row, -1f, 1f) : 0f;

    public static float Steered(float steer) => Mathf.Clamp(steer, -1f, 1f);

    public static float Sheeted(bool autoTrim, float sheet, float best, float trim, float dt, float minBoom, float maxBoom) =>
        autoTrim ? Mathf.MoveTowards(sheet, best, AutoTrimsBy * dt) : Mathf.Clamp(sheet + trim * TrimsBy * dt, minBoom, maxBoom);

    public static float Stronger(float strength) => Mathf.Min(SeaWeather.MaxStrength, Mathf.Round(strength) + 1f);

    public static float Weaker(float strength) => Mathf.Max(0f, Mathf.Round(strength) - 1f);

    public static Vector2 Turned(Vector2 toward, float turn, float dt)
    {
        float a = Mathf.Atan2(toward.y, toward.x) - turn * WindTurns * Mathf.Deg2Rad * dt;
        return new Vector2(Mathf.Cos(a), Mathf.Sin(a));
    }

    public static int NextUnstowed(int from, bool[] stowed)
    {
        for (int step = 1; step <= stowed.Length; step++)
        {
            int i = (from + step) % stowed.Length;
            if (!stowed[i]) return i;
        }
        return from;
    }
}
