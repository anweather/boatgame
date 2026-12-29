using UnityEngine;

// The two marks a crew carries, plants and takes up again (#1782, behind -leading-marks, off): the tall one, a pole with a red top, and the low one, a white stone. Their sizes, where they lie in the hand, how each stands in the ground, where a lamp hangs on the pole, how far off each is made out through the game's own air, and which place at home the old pair stands at. The things themselves are loose things (LooseThings); the rule for in line is LeadingLine.
public static class LeadingMarks
{
    public const string Flag = "-leading-marks";
    public static readonly bool On = CommandLine.Has(Flag);

    public const float PoleLong = 3.6f, PoleThick = 0.07f, PoleSunk = 0.4f, HeadWide = 0.75f, HeadHigh = 0.8f, PoleMass = 7f;
    public const float StoneWide = 0.46f, StoneHigh = 0.8f, StoneSunk = 0.08f, StoneMass = 14f;
    public const float HookOver = 1.9f, HookOut = 0.16f, HungWithin = 0.5f, HookLooked = 25f, HookReach = 1.5f;
    public const float SmallestSeen = 2f, FaintestSeen = 0.2f, FoundWithin = 250f;
    public const int FirstId = 1020;

    public static float PoleOver => PoleLong * 0.5f - PoleSunk;

    public static float StoneOver => StoneHigh * 0.5f - StoneSunk;

    public static Quaternion Upright(float yaw) => Quaternion.Euler(-90f, yaw, 0f);

    public static Vector3 HookAt(Vector3 poleMiddle, Quaternion poleTurn)
    {
        var out_ = Vector3.ProjectOnPlane(poleTurn * Vector3.up, Vector3.up);
        var side = out_.sqrMagnitude > 1e-4f ? out_.normalized : Vector3.forward;
        return poleMiddle + Vector3.up * (HookOver - PoleOver) + side * HookOut;
    }

    public static bool StandsUp(Quaternion poleTurn) => (poleTurn * Vector3.forward).y > 0.9f;

    public static bool HangsOn(Vector3 lamp, Vector3 poleMiddle, Quaternion poleTurn) => StandsUp(poleTurn) && (lamp - HookAt(poleMiddle, poleTurn)).magnitude < HungWithin;

    public static float MadeOut(float size, in Air air)
    {
        float bySize = size / Mathf.Tan(SmallestSeen / 60f * Mathf.Deg2Rad), near = 0f, far = bySize;
        if (air.Seen(far) >= FaintestSeen) return far;
        for (int i = 0; i < 30; i++)
        {
            float middle = (near + far) * 0.5f;
            if (air.Seen(middle) >= FaintestSeen) near = middle;
            else far = middle;
        }
        return near;
    }

    public const float DrawnPole = 1300f, DrawnStone = 900f;

    public const float SpareAside = 2.2f, SpareBack = 1.5f;

    public static (Vector2 stone, Vector2 butt, Vector2 head) SparesBy(LeadingLine line)
    {
        var back = -line.Seaward;
        var side = new Vector2(back.y, -back.x);
        var from = line.near + side * SpareAside + back * SpareBack;
        return (line.near + side * SpareAside, from, from + side * PoleLong);
    }

    public static LeadingPlace AtHome(IslandPlan home) => home.Grown is { } g ? LeadingPlace.Behind(home.Height, g.gap, g.origin - g.gap, p => (p - home.village).magnitude < home.villageRound + 8f) : null;
}
