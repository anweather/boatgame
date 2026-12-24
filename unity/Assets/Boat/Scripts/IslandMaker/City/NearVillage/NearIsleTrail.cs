using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The near isle's trail to a view (D36, -trails-to-views): the hill path does not end at the tern. A rag on a stick stands where it goes on, round the tern's stays and into the palms, turning so that no bend shows the next; past a trunk with somebody's days cut in it, and out at an old bench of a raft's plank, a gap in the palms before it and nothing in the gap but the far reef, and on the reef the raft Maru came in on and never speaks of. The isle hides it from home, from the way in and from the village; it is seen from the bench, and by one who walks all the way round by the beach. Metres in the village's frame.
public sealed class NearIsleTrail : VillageLayer
{
    public const string Way = "the path on past the tern";
    public const float GapHalf = 7.5f, GapLong = 100f, Wide = 0.8f, Patch = 12f;
    public const int DaysCut = 45, Seed = 1036;

    public static readonly Vector2[] Path = { new(1.6f, -128f), new(9f, -123f), new(17.5f, -127f), new(21f, -138f), new(15f, -149f), new(6f, -155f), new(-4f, -161f), new(-8f, -169f), new(-2f, -176f), new(10f, -178f), new(21f, -181f), new(25f, -189f), new(20f, -197f), new(12.5f, -199.5f) };
    public static readonly Vector2 Sign = new(17.5f, -145.4f), Days = new(20.2f, -178.4f), Seat = new(10f, -202.6f), RaftAt = new(25f, -410f);
    public static readonly Vector2[] Stumps = { new(5.2f, -212f), new(17.4f, -217f), new(11f, -226f), new(19.4f, -233f) };

    NearIsleTrail(HomeVillagePlan plan) : base(plan) { }

    const float RaftUp = 0.55f, RaftHeel = 9f;

    static float RaftTurn => Faces + 42f;

    public static (Vector3 at, Quaternion turn) SailLies(HomeVillagePlan plan)
    {
        var corner = plan.site.At(RaftAt.x, RaftAt.y);
        var facing = Quaternion.Euler(0f, plan.site.Facing, 0f);
        var (at, turn) = FindPieces.OnRaft(Find.MarusSail, new Vector3(0f, plan.Ground(corner) + RaftUp, 0f), RaftTurn, RaftHeel);
        return (new Vector3(corner.x, 0f, corner.y) + facing * at, facing * turn);
    }

    public static float Faces => Mathf.Atan2(RaftAt.x - Seat.x, RaftAt.y - Seat.y) * Mathf.Rad2Deg;

    public static bool Bare(Vector2 at, float lean)
    {
        if ((at - Seat).magnitude < 5f + lean || (at - Days).magnitude < 3f) return true;
        var way = (RaftAt - Seat).normalized;
        float along = Vector2.Dot(at - Seat, way), aside = Mathf.Abs((at.x - Seat.x) * way.y - (at.y - Seat.y) * way.x);
        return along > 0f && along < GapLong && aside < GapHalf + 0.05f * along;
    }

    static float FromPath(Vector2 p)
    {
        float best = float.MaxValue;
        for (int k = 1; k < Path.Length; k++)
        {
            Vector2 a = Path[k - 1], ab = Path[k] - a;
            best = Mathf.Min(best, (a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) - p).magnitude);
        }
        return best;
    }

    static IEnumerable<Vector2> Beside(float every, float least, float most, float share, int salt)
    {
        for (int j = 0; -148f - j * every > -212f; j++)
            for (int i = 0; -26f + i * every < 44f; i++)
            {
                var p = new Vector2(-26f + (i + 0.8f * U(i + 97 * j, salt)) * every, -148f - (j + 0.8f * U(i + 97 * j, salt + 2)) * every);
                float off = FromPath(p);
                if (off > least && off < most && U(i + 97 * j, salt + 4) < share) yield return p;
            }
    }

    public static IEnumerable<(Vector2 at, float high, float turn)> Palms()
    {
        int k = 0;
        foreach (var p in Beside(4f, 1.9f, 15f, 0.9f, 9171))
            if (!Bare(p, 1.2f)) yield return (p, 6.4f + 3.8f * U(++k, 9177), 360f * U(k, 9179));
    }

    public static IEnumerable<(Vector2 at, float reach)> Rounds()
    {
        yield return (Seat, 2.4f);
        yield return (Days, 1.2f);
        yield return (Sign, 1.8f);
        foreach (var s in Stumps) yield return (s, 0.7f);
    }

    void Piece(string type, Vector2 at, Action<KitRecipe, Func<float, float, float, Vector3>> lay)
    {
        var r = new KitRecipe("plain", type, BuildingRole.Street, true, 1f, 1f, all.Count + 5);
        var corner = site.At(at.x, at.y);
        all.Add((r, new Vector3(corner.x, 0f, corner.y), site.Facing));
        lay(r, (x, z, up) => new Vector3(x - at.x, H(x, z) + up, z - at.y));
    }

    public static List<(KitRecipe recipe, Vector3 corner, float turn)> Of(HomeVillagePlan plan)
    {
        var t = new NearIsleTrail(plan);
        t.Piece(TrailPieces.Start, Sign, (r, on) => TrailPieces.Sign(r, on, Sign, 215f, Seed, CityLooks.Saffron));
        t.Piece(TrailPieces.Days, Days, (r, on) => TrailPieces.Tally(r, on, Days, 300f, DaysCut, Seed));
        for (int k = 0; k < Stumps.Length; k++)
        {
            int n = k;
            t.Piece(TrailPieces.Stumps, Stumps[k], (r, on) => TrailPieces.Stump(r, on, Stumps[n], Seed + n));
        }
        int grown = 0;
        foreach (var patch in Beside(2f, 1.25f, 4.2f, 0.62f, 9183).Where(p => !Bare(p, 0f) && (p - Sign).magnitude > 2.5f).GroupBy(p => (Mathf.FloorToInt(p.x / Patch), Mathf.FloorToInt(p.y / Patch))))
            t.Piece(TrailPieces.Beside, patch.First(), (r, on) =>
            {
                foreach (var p in patch) TrailPieces.Growth(r, on, p, Seed + ++grown);
            });
        t.Piece(TrailPieces.View, Seat, (r, on) => TrailPieces.Seat(r, on, Seat, Faces, Seed, CityLooks.HullBleached, CityLooks.OldCoral));
        t.Piece(TrailPieces.Wreck, RaftAt, (r, on) => TrailPieces.Raft(r, on(RaftAt.x, RaftAt.y, RaftUp), RaftTurn, RaftHeel, Faces - 80f, Seed, CityLooks.Saffron));
        return t.all;
    }
}
