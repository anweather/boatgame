using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Where the starting village's people have places of their own round its houses (HomePosts in the city's game side, which HomeLivedTests holds this list to): a house that moves to better ground (HomeGoodGround) moves onto nobody's place, and those whose place goes with it do not end in another house; and the old couple's bench, moved to level ground near their house where a terrace has cut the ground it was drawn on.
public readonly struct HomeLivedPlace
{
    public readonly float u, v, turn;
    public readonly int goesWith;

    public HomeLivedPlace(float u, float v, float turn, int goesWith = -1) => (this.u, this.v, this.turn, this.goesWith) = (u, v, turn, goesWith);
}

public static class HomeLived
{
    public const float Shoulder = 0.16f, Hands = 0.55f, StepBeforeASeat = 0.35f, BenchHalf = 1.2f, BenchLevel = 0.2f, BenchOffAHouse = 0.9f, BenchOffAThing = 1.5f, BenchFarthest = 22f, FeetBefore = 0.5f;

    static readonly float[] seats = { -0.5f, 0.4f };

    const float BenchTurn = 335f;

    public static readonly HomeLivedPlace[] Places =
    {
        new(3.4f, -18.7f, 200f),
        new(4.9f, -18.6f, 215f),
        new(-14.1f, -18.2f, 180f),
        new(2.2f, -14.2f, 250f),
        new(-13.14f, -12.34f, 90f),
        new(-14f, -12.34f, 90f),
        new(-11.6f, -0.1f, 60f),
        new(-16.4f, 11.6f, 320f),
        new(-17.1f, 7.9f, 265f),
        new(-17.2f, 4.4f, 300f),
        new(-27.6f, 13.6f, 330f),
        new(-17f, 6.2f, 280f),
        new(-26.2f, 14.6f, 330f),
        new(-18.9f, 7.2f, 100f),
        new(-17.4f, 5.5f, 290f),
        new(-7.2f, 11.4f, 150f),
        new(-17.6f, 9.9f, 250f),
        new(22.8f, 33.6f, 60f, HomeVillageData.Shed),
        new(12.7f, 45.2f, 90f),
        new(16.4f, 23.4f, 200f, HomeVillageData.Boatwright),
        new(15.4f, 45.6f, 270f),
        new(15.6f, 22.4f, 60f, HomeVillageData.Boatwright),
        new(15.4f, 33.4f, 30f),
        new(16.9f, 22.2f, 300f, HomeVillageData.Boatwright),
        new(10.4f, 9.4f, 130f),
        new(4.9f, 21.2f, 270f),
        new(9f, 10.6f, 110f),
        new(10.6f, 5.6f, 200f),
        new(9.6f, 9f, 80f),
        new(17.6f, 7.4f, 120f),
        new(10.6f, 11f, 200f),
        new(5.75f, 21.8f, 270f),
    };

    static Vector2 WentWith(HomeVillagePlan plan, int hut) => hut < 0 ? Vector2.zero : plan.site.Local(plan.huts[hut].at) - new Vector2(plan.layout.huts[hut].u, plan.layout.huts[hut].v);

    public static bool Spares(HomeVillagePlan plan, HomeHut h)
    {
        foreach (var p in Places)
        {
            var went = WentWith(plan, p.goesWith);
            var at = plan.site.At(p.u + went.x, p.v + went.y);
            var hands = at + HomeVillageSite.Compass(p.turn + plan.site.Facing) * Hands;
            if (p.goesWith != h.index)
            {
                if (InTheWall(h, at, hands)) return false;
                continue;
            }
            foreach (var o in plan.huts)
                if (InTheWall(o, at, hands)) return false;
        }
        return true;
    }

    static bool InTheWall(HomeHut h, Vector2 at, Vector2 hands) => h.form != HomeForm.Shed && (h.Outside(at) < Shoulder || h.Outside(hands) < 0f);

    sealed class LaidBench
    {
        public Vector2 at;
    }

    static readonly ConditionalWeakTable<HomeVillagePlan, LaidBench> benches = new();

    public static Vector2 Bench(HomeVillagePlan plan) => plan.layout.made ? benches.GetValue(plan, p => new LaidBench { at = BenchFor(p) }).at : HomeVillageWorks.OldBench;

    static Vector2 BenchFor(HomeVillagePlan plan)
    {
        var drawn = HomeVillageWorks.OldBench;
        if (SitsWell(plan, drawn)) return drawn;
        var from = drawn + WentWith(plan, HomeVillageData.Elders);
        for (float r = 0f; r <= BenchFarthest; r += 0.5f)
            for (int k = 0; k < 24; k++)
                if (from + HomeVillageSite.Compass(15f * k) * r is var at && SitsWell(plan, at) && HasRoom(plan, at)) return at;
        return drawn;
    }

    static bool SitsWell(HomeVillagePlan plan, Vector2 bench)
    {
        var ahead = HomeVillageSite.Compass(BenchTurn) * FeetBefore;
        foreach (float s in seats)
        {
            Vector2 seat = plan.site.At(bench.x + s, bench.y), feet = plan.site.At(bench.x + s + ahead.x, bench.y + ahead.y);
            if (Mathf.Abs(plan.Ground(feet) - plan.Ground(seat)) > StepBeforeASeat || plan.huts.Exists(h => InTheWall(h, feet, feet))) return false;
        }
        return true;
    }

    static readonly (Vector2 at, float round)[] stands = { (HomeVillageWorks.Tree, 3f), (HomeVillageWorks.SpringAt, 3f), (HomeVillageWorks.GreenAt, 3f), (HomeVillageWorks.Cook, 2f), (new Vector2(9.4f, -19.2f), 1.5f), (new Vector2(10.6f, -16.8f), 1.6f), (new Vector2(11.7f, -15.7f), 1.6f) };

    static bool HasRoom(HomeVillagePlan plan, Vector2 bench)
    {
        float middle = plan.Ground(plan.site.At(bench.x, bench.y));
        if (middle < HomeVillage.DryFoot) return false;
        for (float x = -BenchHalf; x <= BenchHalf + 1e-3f; x += 0.4f)
            for (float y = -0.4f; y <= 1.21f; y += 0.4f)
            {
                var p = plan.site.At(bench.x + x, bench.y + y);
                if (Mathf.Abs(plan.Ground(p) - middle) > BenchLevel) return false;
                if (plan.huts.Exists(h => h.Outside(p) < BenchOffAHouse || (h.DoorOut - p).magnitude < BenchOffAHouse)) return false;
                if (plan.ways.Exists(w => w.Distance(p) < w.wide * 0.5f + 0.2f) || plan.pieces.Exists(o => o.Outside(p) < HomeVillage.FromAPiece) || plan.shore.Exists(o => o.Outside(p) < HomeVillage.FromAPiece)) return false;
                if (plan.things.Exists(t => !t.inside && t.Past(p) < 0.15f)) return false;
            }
        foreach (var (at, round) in stands)
            if ((at - bench).magnitude < round) return false;
        foreach (var o in Places)
            if ((new Vector2(o.u, o.v) + WentWith(plan, o.goesWith) - bench).magnitude < BenchOffAThing + 0.5f) return false;
        foreach (var path in plan.site.keptWays)
            for (int k = 1; k < path.Length; k++)
                if (HomeWay.Segment(plan.site.At(bench.x, bench.y), path[k - 1], path[k]) < BenchHalf + 1f) return false;
        return true;
    }
}
