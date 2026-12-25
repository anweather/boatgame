using UnityEngine;

// How a held charm is used (X28; the user, 2026-12-06: "pick up, stay in hands, use hands to cast" and "Throw and drop are same button. Just press or hold and release"): the gather of a cast, its share and its three stages (begun, half, full) over GatherSeconds, cast only when full; the holding hand's own button, a tap under TapSeconds a drop and a longer hold a throw, its speed growing with the hold over ThrowWindUp from ThrowLeast to ThrowMost along the look lifted a little, its flight stepped under gravity; the gather's glow as the caster's own eyes see it, a ball kept to EyesShare of the view at full (X29; the user, 2026-12-06: "Smaller from the eyes"), its light EyesLight of what the others see; and the hand's icon, the charm's symbol painted into a square of pixels. Plain sums, the same on every peer.
public static class CharmCasting
{
    public const float GatherSeconds = 1.2f, TapSeconds = 0.25f, ThrowWindUp = 1f, ThrowLeast = 4f, ThrowMost = 14f, ThrowLift = 0.25f, Gravity = 9.81f, FliesAtMost = 8f;

    public const float EyesShare = 0.04f, EyesLight = 0.35f;

    public enum Stage { None, Begun, Half, Full }

    public static float EyesSizeMost(float distance, float fieldOfView, float aspect, float share = EyesShare) =>
        2f * distance * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad) * Mathf.Sqrt(4f * aspect * share / Mathf.PI);

    public static float ShareOfView(float size, float distance, float fieldOfView, float aspect)
    {
        float r = size * 0.5f / (distance * Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad));
        return Mathf.PI * r * r / (4f * aspect);
    }

    public static float Share(float gatheredFor) => Mathf.Clamp01(gatheredFor / GatherSeconds);

    public static Stage StageOf(float gatheredFor) => gatheredFor < 0f ? Stage.None : gatheredFor >= GatherSeconds ? Stage.Full : gatheredFor >= GatherSeconds * 0.5f ? Stage.Half : Stage.Begun;

    public static bool Casts(float gatheredFor) => gatheredFor >= GatherSeconds;

    public static bool Throws(float heldFor) => heldFor >= TapSeconds;

    public static float ThrowShare(float heldFor) => Mathf.Clamp01((heldFor - TapSeconds) / ThrowWindUp);

    public static float ThrowSpeed(float heldFor) => Throws(heldFor) ? Mathf.Lerp(ThrowLeast, ThrowMost, ThrowShare(heldFor)) : 0f;

    public static Vector3 ThrowVelocity(Vector3 look, float heldFor)
    {
        var way = (look.normalized + Vector3.up * ThrowLift).normalized;
        return way * ThrowSpeed(heldFor);
    }

    public static (Vector3 at, Vector3 going) Fly(Vector3 at, Vector3 going, float seconds)
    {
        going.y -= Gravity * seconds;
        return (at + going * seconds, going);
    }

    public static float LandsAlong(Vector3 from, Vector3 going, float level, float step = 0.01f)
    {
        var at = from;
        for (float t = 0f; t < FliesAtMost; t += step)
        {
            (at, going) = Fly(at, going, step);
            if (at.y <= level && going.y < 0f) break;
        }
        return new Vector2(at.x - from.x, at.z - from.z).magnitude;
    }

    public static Color[] Icon(string kind, int size)
    {
        var px = new Color[size * size];
        var marks = CharmShelfPlan.Symbol(kind);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var p = new Vector2((x + 0.5f) / size - 0.5f, (y + 0.5f) / size - 0.5f);
                foreach (var m in marks)
                {
                    float d = m.round ? (p - m.from).magnitude : ToBar(p, m.from, m.to);
                    if (d <= m.thick * 0.5f) px[y * size + x] = CharmShelfPlan.PaintOf(m.paint);
                }
            }
        return px;
    }

    static float ToBar(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
        return (p - (a + ab * t)).magnitude;
    }
}
