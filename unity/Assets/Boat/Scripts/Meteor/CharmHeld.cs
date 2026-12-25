using UnityEngine;

// A spell's charm in the hand as plain rules (X22, X28, X29; SpellCharm, CharmHands and CharmGlow show them): each kind's name and colour, which kinds a shelf gives, the aim ring round where a cast lands and how wide it is drawn, the rest after a cast, the charm looked at, the pad's rumble by stage, the hand's icon and its disc, and the gather's glow by its share and beat.
public static class CharmHeld
{
    public const float RingSteps = 48, RestSeconds = 0.5f, InPalm = CharmShelfPlan.StoneSize * 0.35f;
    public const int IconSize = 48;
    public const float TakenWithin = 0.6f, LookedWithinDegrees = 12f, RumbleFor = 0.12f;
    public const float HaloLeast = 2f, HaloMost = 6f, LightMost = 6f, BeatsPerSecond = 2f, GoesOver = 0.35f, NearEyes = 0.15f, SeenAtMost = 30f;

    public static string Name(string kind) => kind == "wave" ? "Wave charm" : kind == "lightning" ? "Lightning charm" : kind == "iceberg" ? "Iceberg charm" : "Meteor charm";

    public static string Says(string kind) => kind == "wave" ? "WAVE CHARM" : kind == "lightning" ? "LIGHTNING CHARM" : kind == "iceberg" ? "ICEBERG CHARM" : "METEOR CHARM";

    public static bool Gives(string kind) => kind == "meteor" || kind == "wave" || kind == "lightning" || kind == "iceberg";

    public static bool Castable(string kind, bool onLand, string refused) => !(kind == "wave" && onLand) && !(kind == "iceberg" && refused != null);

    public static Color Colour(string kind) => kind switch
    {
        "wave" => new Color(0.25f, 0.6f, 1f, 0.9f),
        "lightning" => new Color(1f, 0.95f, 0.55f, 0.9f),
        "iceberg" => new Color(0.9f, 0.97f, 1f, 0.95f),
        _ => new Color(1f, 0.45f, 0.12f, 0.9f),
    };

    public static readonly Color Refused = new Color(0.55f, 0.55f, 0.55f, 0.8f);

    public static float AimRadius(string kind, StrikeSpell spell, StrikeRules rules) =>
        kind == "wave" ? (float)rules.RogueFocusRadius * 0.5f : kind == "lightning" ? (float)rules.LightningStrikingDistance : (float)MeteorStrike.BurstRadiusOf(spell, 1, rules);

    public static float RingWidth(Vector3 from, Vector3 aim, float least) => Mathf.Max(least, Vector3.Distance(from, aim) * 0.004f);

    public static void Ring(Vector3[] ringAt, Vector3 aim, float radius)
    {
        for (int i = 0; i < RingSteps; i++)
        {
            float a = i * Mathf.PI * 2f / RingSteps;
            ringAt[i] = new Vector3(aim.x + Mathf.Cos(a) * radius, 0f, aim.z + Mathf.Sin(a) * radius);
        }
    }

    public static float WaveRest(StrikeRules rules) => (float)rules.RogueStartRadius / (float)(System.Math.Sqrt(WaveGroup.Gravity * rules.RogueLength / (2.0 * System.Math.PI)) / 2.0);

    public static float Beat(CharmCasting.Stage stage, float time, float swing) => stage == CharmCasting.Stage.Full ? 1f + swing * Mathf.Sin(time * Mathf.PI * 2f * BeatsPerSecond) : 1f;

    public static float IconBack(float size, float share, bool full, float time) => size * (1.2f + 0.5f * share) * (full ? 1f + 0.08f * Mathf.Sin(time * Mathf.PI * 2f * BeatsPerSecond) : 1f);

    public static float Across(Vector3 a, Vector3 b) => new Vector2(b.x - a.x, b.z - a.z).magnitude;

    public static bool Looked(Vector3 eyes, Vector3 forward, Vector3 at, float reach, ref float best)
    {
        var to = at - eyes;
        if (to.magnitude > reach) return false;
        float angle = Vector3.Angle(forward, to);
        if (angle > best) return false;
        best = angle;
        return true;
    }

    public static float RumbleLow(CharmCasting.Stage stage) => stage switch { CharmCasting.Stage.Begun => 0.15f, CharmCasting.Stage.Half => 0.35f, CharmCasting.Stage.Full => 0.7f, _ => 0f };

    public static float RumbleUntil(CharmCasting.Stage stage, float low, float now) => low > 0f ? now + RumbleFor * (1f + (int)stage * 0.5f) : -1f;

    public static Color32[] Disc(int n)
    {
        var px = new Color32[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float r = new Vector2(x + 0.5f - n * 0.5f, y + 0.5f - n * 0.5f).magnitude / (n * 0.5f);
                px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(1f - r) * Mathf.Clamp01(1f - r));
            }
        return px;
    }

    public static float GlowSize(float stone, float share) => stone * Mathf.Lerp(HaloLeast, HaloMost, share);

    public static float GlowIntensity(float share) => Mathf.Lerp(0.4f, LightMost, share);

    public static float GlowRange(float share) => Mathf.Lerp(1.5f, 6f, share);

    public static float SeenSize(float size, float stone, float off, bool own, float fieldOfView, float aspect) =>
        own ? size * Mathf.Min(1f, CharmCasting.EyesSizeMost(off, fieldOfView, aspect) / (stone * HaloMost)) : Mathf.Min(size, Mathf.Max(stone, (off - NearEyes) * 2f));
}
