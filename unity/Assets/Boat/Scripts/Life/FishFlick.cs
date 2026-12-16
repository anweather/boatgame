using UnityEngine;

// A fish's tail driven by its push, not its speed, and its body bent into its turn (experiment #1156; off unless -fish-flick, the default unchanged): its forward acceleration and turn rate smoothed over Settle seconds; the beat and its strength from the push, a short bout when it falls under its cruise, and a hard beat while it races.
public struct FishFlick
{
    public const string Flag = "-fish-flick";
    public const float Settle = 0.2f, Floor = 2.5f, Hard = 16f, Gliding = 0.25f, Most = 1.7f, Bout = 0.35f, RacesFrom = 1f, RacesBy = 1.5f;

    public static bool On = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), Flag) >= 0;

    public float push, turn, strength;

    public float Step(Vector3 was, Vector3 now, float cruise, float dt)
    {
        float d = Mathf.Max(dt, 1e-4f), k = 1f - Mathf.Exp(-d / Settle), speed = now.magnitude;
        push = Mathf.Lerp(push, (speed - was.magnitude) / d, k);
        var from = new Vector3(was.x, 0f, was.z);
        var to = new Vector3(now.x, 0f, now.z);
        float turning = from.sqrMagnitude > 1e-6f && to.sqrMagnitude > 1e-6f ? Vector3.SignedAngle(from, to, Vector3.up) * Mathf.Deg2Rad / d : 0f;
        turn = Mathf.Lerp(turn, turning, k);
        float c = Mathf.Max(cruise, 0.05f);
        float drive = Mathf.Clamp01(Mathf.Max(push, 0f) * 0.5f / c);
        if (speed < c) drive = Mathf.Max(drive, Bout);
        drive = Mathf.Max(drive, Mathf.Clamp01((speed / c - RacesFrom) / RacesBy));
        strength = Mathf.Lerp(Gliding, Most, drive);
        return Floor + Hard * drive;
    }
}
