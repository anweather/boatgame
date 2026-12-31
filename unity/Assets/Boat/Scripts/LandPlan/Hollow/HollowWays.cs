// The two ways to the city in the cave as one rock joined to the city's own: the way in on foot and the black river (BlackRiver over HollowWayIn), worn away also where the hall is (HollowSolid), with rock laid round the crack where the hall's own hollow would lay it bare (behind the ledge alone: before it one looks out over the town), so that where a way comes out neither stands in the other; which is whose, for round each mouth the ways' finer rock takes the city's place; and the turn between the ways' metres and the hall's.
using System.Collections.Generic;
using UnityEngine;

public sealed class HollowWays
{
    public const float HallFrom = 282f, Diagonal = HollowWayIn.Diagonal, Cut = 0.05f, Thick = 1.7f, Lip = 0.5f, Buried = 0.6f, CitysOwn = 1.2f, LooksOutFrom = 311.5f;
    public static readonly Vector3 Ledge = new(309.5f, HollowWayIn.LedgeHigh, 50f);
    public static readonly (Vector3 at, float reach)[] Mouths = { (new Vector3(303f, 31f, 47.6f), 6.5f), (new Vector3(326f, 1f, -38.6f), 13f) };

    static readonly string[] TheHalls = { "the great hall", "the lake", "the lake's water" };

    public readonly PassageRock rock, whole;
    public readonly RiverRun run;
    readonly HollowSolid hall = new();

    public HollowWays()
    {
        whole = new PassageRock(BlackRiver.Make());
        run = new RiverRun(whole, BlackRiver.Rivers);
        var net = BlackRiver.Make();
        for (int i = net.halls.Count - 1; i >= 0; i--) if (System.Array.IndexOf(TheHalls, net.halls[i].name) >= 0) net.halls.RemoveAt(i);
        for (int i = net.passages.Count - 1; i >= 0; i--) if (System.Array.IndexOf(TheHalls, net.passages[i].name) >= 0) net.passages.RemoveAt(i);
        for (int i = net.stones.Count - 1; i >= 0; i--) if (net.stones[i].at.x > 338f) net.stones.RemoveAt(i);
        FallenSide(net);
        rock = new PassageRock(net);
    }

    static void FallenSide(PassageNet net)
    {
        net.Add("the fallen side", PassageKind.Rift, false, 0f, 0f, new[] { new PassagePoint(-27f, -4.5f, -16f, 20f, 13f), new PassagePoint(-14f, -2.6f, -12.5f, 15f, 9.5f), new PassagePoint(-3f, -1f, -7f, 9f, 6f) });
        foreach (var (x, z, wide, high, turn) in new[] { (-9f, -14.5f, 2.6f, 2.4f, 0.5f), (-13.5f, -15.5f, 2.1f, 3f, 1.1f), (-6f, -11.5f, 1.6f, 1.5f, 2f), (-15f, -11.5f, 1.3f, 1.7f, 2.7f) })
            net.stones.Add(new CaveStone { kind = CaveStoneKind.Block, at = new Vector3(x, -1.2f, z), half = new Vector3(wide, high, wide * 0.8f), turn = turn });
    }

    public static Vector3 ToHall(Vector3 p) => HollowWayIn.InTheHall(p);

    public static Vector3 ToWays(Vector3 p)
    {
        var flat = BlackRiver.OutOfTheHall(p.x, p.z);
        return new Vector3(flat.x, p.y, flat.z);
    }

    public static Vector3 TurnedToHall(Vector3 way) => new((way.x - way.z) * Diagonal, way.y, (way.x + way.z) * Diagonal);

    public static Vector3 TurnedToWays(Vector3 way) => new((way.x + way.z) * Diagonal, way.y, (way.z - way.x) * Diagonal);

    public float InTheCity(Vector3 p) => p.x < HallFrom ? -PassageRock.Beyond : -hall.Rock(ToHall(p));

    static float Laid(Vector3 p) => p.y < 12f || p.x < HallFrom ? -9f : Mathf.Lerp(-9f, Thick, Mathf.Clamp01(Mathf.Min((Vector3.Distance(p, Ledge) - 5.5f) / 3f, (LooksOutFrom - p.x) / 2f)));

    public float Air(Vector3 p) => Mathf.Max(rock.Air(p.x, p.y, p.z), Beside(p));

    float Beside(Vector3 p)
    {
        float city = InTheCity(p), laid = Laid(p);
        return laid <= -9f ? city : Mathf.Min(city, -laid - rock.Air(p.x, p.y, p.z));
    }

    static bool AtAMouth(Vector3 p, float within)
    {
        foreach (var (at, reach) in Mouths) if ((p - at).sqrMagnitude < (reach - within) * (reach - within)) return true;
        return false;
    }

    public bool Mine(Vector3 p)
    {
        if (p.x < HallFrom || AtAMouth(p, 0f)) return true;
        float city = InTheCity(p);
        if (CityAlone(p, city)) return false;
        return city <= Cut || city > Beside(p) + Cut;
    }

    bool CityAlone(Vector3 p, float city)
    {
        float air = rock.Air(p.x, p.y, p.z), laid = Laid(p);
        return air < -CitysOwn && (laid <= -9f || city < -laid - air);
    }

    public bool OpensTheCity(Vector3 a, Vector3 b, Vector3 c)
    {
        (a, b, c) = (ToWays(a), ToWays(b), ToWays(c));
        var middle = (a + b + c) / 3f;
        if (middle.x < HallFrom) return false;
        if (Opens(a) && Opens(b) && Opens(c)) return true;
        return Laid(middle) > 0f && (InTheWay(middle) || InTheWay((a + b) * 0.5f) || InTheWay((b + c) * 0.5f) || InTheWay((c + a) * 0.5f) || InTheWay((a + middle) * 0.5f) || InTheWay((b + middle) * 0.5f) || InTheWay((c + middle) * 0.5f));
    }

    bool InTheWay(Vector3 p) => rock.Air(p.x, p.y, p.z) > -Buried;

    bool Opens(Vector3 p) => AtAMouth(p, Lip) || InTheWay(p) && Laid(p) > 0f || rock.Air(p.x, p.y, p.z) > Cut;
}
