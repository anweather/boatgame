using System.Collections.Generic;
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

    public const float SpareAside = 7f, SpareBack = 1.5f;

    public static (Vector2 stone, Vector2 butt, Vector2 head) SparesBy(LeadingLine line, System.Func<Vector2, float> height)
    {
        var right = Spares(line, 1f);
        var left = Spares(line, -1f);
        return Lowest(right, height) >= Lowest(left, height) ? right : left;
    }

    static float Lowest((Vector2 stone, Vector2 butt, Vector2 head) at, System.Func<Vector2, float> height) => Mathf.Min(height(at.stone), Mathf.Min(height(at.butt), height(at.head)));

    static (Vector2 stone, Vector2 butt, Vector2 head) Spares(LeadingLine line, float side)
    {
        var back = -line.Seaward;
        var along = new Vector2(back.y, -back.x) * side;
        var stone = line.near + along * SpareAside + back * SpareBack;
        var butt = stone + back * SpareBack;
        return (stone, butt, butt + along * PoleLong);
    }

    public const float ClearOfWalls = 3f, ClearOfTheRound = 8f;

    public static LeadingPlace AtHome(IslandPlan home, IReadOnlyList<(Vector2 at, float reach)> houses = null)
    {
        if (home.Grown is not { } g) return null;
        return LeadingPlace.Behind(home.Height, g.gap, g.origin - g.gap, p => (p - home.village).magnitude < home.villageRound + ClearOfTheRound || InAHouse(p, houses));
    }

    public const float RoomAbout = 5f, RoomSeaward = 20f;

    public static System.Func<Vector2, bool> TakenAtHome(IslandPlan home, IReadOnlyList<(Vector2 at, float reach)> houses = null)
    {
        if (AtHome(home, houses) is not { } place) return _ => false;
        var line = place.line;
        var (stone, butt, head) = SparesBy(line, home.Height);
        return p => FromTheWay(line.far, line.At(RoomSeaward), p) < RoomAbout || FromTheWay(stone, stone, p) < RoomAbout || FromTheWay(butt, head, p) < RoomAbout;
    }

    static float FromTheWay(Vector2 a, Vector2 b, Vector2 p)
    {
        var way = b - a;
        return (a + way * Mathf.Clamp01(Vector2.Dot(p - a, way) / Mathf.Max(1e-4f, way.sqrMagnitude)) - p).magnitude;
    }

    static bool InAHouse(Vector2 p, IReadOnlyList<(Vector2 at, float reach)> houses)
    {
        for (int i = 0; houses != null && i < houses.Count; i++)
            if ((p - houses[i].at).magnitude < houses[i].reach + ClearOfWalls) return true;
        return false;
    }

    public static List<(Vector2 at, float reach)> Houses(IVillageHomes homes, int seed)
    {
        var houses = new List<(Vector2, float)>();
        foreach (var hut in homes?.Huts(seed) ?? System.Array.Empty<HutPlan.Hut>()) houses.Add((new Vector2(hut.middle.x, hut.middle.z), hut.r));
        foreach (var room in homes?.Rooms(seed) ?? System.Array.Empty<VillageRoom>()) houses.Add((new Vector2(room.floor.x, room.floor.z), room.Reach));
        return houses;
    }
}
