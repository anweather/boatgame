// The near isle as a game world holds it (#1571, D61): handing it in changes no other island and works nothing out; its village stands on the ground that is drawn, its ways are clear of what stops a body and reach every door, bed, stall and pan; its palms keep out of the way and bear nothing; and it is raised with the isle's own steps.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class NearIsleLaidTests
{
    static NearIsleLaid laid;
    static HomeVillagePlan plan;
    static SettlementPlan made;
    static List<NearSolids.Box> solids;

    [OneTimeSetUp]
    public void Laid()
    {
        laid = new NearIsleLaid();
        Assert.IsFalse(laid.Asked);
        plan = laid.Plan;
        NearVillageMade.Hand(() => plan, null, null, null);
        made = NearVillageMade.Settlement(plan);
        solids = NearSolids.Of(plan, made);
        TestContext.Out?.WriteLine($"{solids.Count} solids: {string.Join(", ", solids.GroupBy(s => s.what).Select(g => $"{g.Key} {g.Count()}"))}");
    }

    [OneTimeTearDown]
    public void GiveBack()
    {
        NearIsleGround.Fill();
        NearVillageMade.Hand(() => NearIsleGround.Made.Plan, NearIsleGround.Made, null, null);
    }

    [Test]
    public void TheVillageIsD61sOwnOnTheGroundThatIsDrawn()
    {
        Assert.IsEmpty(plan.Faults());
        var before = NearIsle.Isle.Village(NearIsle.RecipeSeed);
        for (int i = 0; i < before.huts.Count; i++)
        {
            Assert.AreEqual(before.huts[i].name, plan.huts[i].name);
            Assert.Less((NearIsleLaid.ToIsle(before.huts[i].at) - plan.huts[i].at).magnitude, 0.02f, before.huts[i].name);
            Assert.AreEqual(before.huts[i].floor, plan.huts[i].floor, 0.12f, before.huts[i].name);
        }
        Assert.Less((plan.site.At(3f, 7f) - NearIsleLaid.ToIsle(new Vector2(3f, 7f))).magnitude, 0.01f);
        Assert.AreEqual(NearIsle.HomeBearing, plan.site.Facing < 0f ? plan.site.Facing + 360f : plan.site.Facing, 0.1f);
    }

    [Test]
    public void ItsPalmsKeepOutOfTheWayAndBearNothing()
    {
        var palms = laid.Palms(1);
        TestContext.Out?.WriteLine($"{palms.Count} palms");
        Assert.That(palms.Count, Is.InRange(900, 1500));
        Assert.IsTrue(palms.All(p => p.coconuts == 0));
        Assert.AreSame(palms, laid.Palms(1));
        foreach (var p in palms)
        {
            Assert.IsFalse(plan.ways.Exists(w => w.Distance(p.Foot) < w.wide * 0.5f + 0.2f), $"a palm in a way at {plan.site.Local(p.Foot)}");
            Assert.Greater(plan.huts.Min(h => h.Outside(p.Foot)), 0.8f);
        }
    }

    [Test]
    public void NothingWildGrowsInAWayOrAHouse()
    {
        foreach (var w in plan.ways) foreach (var p in w.line) Assert.IsTrue(laid.Bare(p), $"{w.name} at {plan.site.Local(p)}");
        foreach (var h in plan.huts) foreach (var p in h.Footprint()) Assert.IsTrue(laid.Bare(p), h.name);
        Assert.IsFalse(laid.Bare(plan.site.At(-60f, -100f)));
        Assert.Greater(laid.Trodden.width, 100);
        Assert.IsTrue(laid.Trodden.rgba.Any(b => b > 150));
        Assert.GreaterOrEqual(laid.WornPaths(1).Count, plan.ways.Count);
    }

    const float LooksFrom = 3f, StepsUp = 0.27f;

    static float Under(Vector2 p, float feet)
    {
        float best = plan.Ground(p);
        foreach (var s in Near(p))
            if (s.TopAt(p) is { } top && top > best && top <= feet + LooksFrom) best = top;
        return best;
    }

    static Dictionary<Vector2Int, List<NearSolids.Box>> cells;

    static List<NearSolids.Box> Near(Vector2 p)
    {
        if (cells == null)
        {
            cells = new();
            foreach (var s in solids)
            {
                float r = s.size.magnitude * 0.5f + 0.4f;
                for (int x = Mathf.FloorToInt((s.middle.x - r) / 4f); x <= Mathf.FloorToInt((s.middle.x + r) / 4f); x++)
                    for (int z = Mathf.FloorToInt((s.middle.z - r) / 4f); z <= Mathf.FloorToInt((s.middle.z + r) / 4f); z++)
                    {
                        if (!cells.TryGetValue(new(x, z), out var l)) cells[new(x, z)] = l = new();
                        l.Add(s);
                    }
            }
        }
        return cells.TryGetValue(new(Mathf.FloorToInt(p.x / 4f), Mathf.FloorToInt(p.y / 4f)), out var all) ? all : none;
    }

    static readonly List<NearSolids.Box> none = new();
    const float EyesHigh = 1.65f, Round = 0.08f;

    static NearSolids.Box? Stopped(Vector2 p, float feet)
    {
        foreach (var s in Near(p))
            if (s.Holds(new Vector3(p.x, feet + EyesHigh, p.y), Round)) return s;
        return null;
    }

    static string Over(Vector2 p) => string.Join(", ", Near(p).Where(s => s.TopAt(p) != null).Select(s => $"{s.what} to {s.TopAt(p) - plan.Ground(p):0.00}"));

    [Test]
    public void EveryDoorBedStallAndPanIsWalkedToFromTheLanding()
    {
        const float step = 0.2f;
        var from = plan.site.At(0f, NearVillageGround.Shore - 5f);
        Vector2 At(Vector2Int c) => from + new Vector2(c.x, c.y) * step;
        var floors = new Dictionary<Vector2Int, float> { [new Vector2Int(0, 0)] = plan.Ground(from) };
        var open = new Queue<Vector2Int>();
        open.Enqueue(new Vector2Int(0, 0));
        while (open.Count > 0)
        {
            var c = open.Dequeue();
            foreach (var d in new[] { new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(-1, 0), new Vector2Int(1, 0) })
            {
                var n = c + d;
                if (floors.ContainsKey(n)) continue;
                var p = At(n);
                var uv = plan.site.Local(p);
                if (uv.x < -56f || uv.x > 62f || uv.y < -145f || uv.y > 46f) continue;
                float f = Under(p, floors[c]);
                if (f - floors[c] > StepsUp || f < 0.05f || Stopped(p, f) != null) continue;
                floors[n] = f;
                open.Enqueue(n);
            }
        }
        var missed = new List<string>();
        void Reached(string what, Vector2 at, float within, float? floor = null)
        {
            float best = floors.Where(k => floor == null || Mathf.Abs(k.Value - floor.Value) < 0.12f).Select(k => (At(k.Key) - at).magnitude).DefaultIfEmpty(999f).Min();
            if (best > within) missed.Add($"{what}: {best:0.0} m short at {plan.site.Local(at)}, {Over(at)}");
        }
        foreach (var h in plan.huts)
        {
            Reached(h.name + ", before the door", h.DoorOut, 0.3f);
            Reached(h.name + ", within", h.at, 0.35f, h.floor);
        }
        var berths = made.buildings.Single(b => b.seed == NearVillageMade.HammockHouse);
        Reached("the hammocks", berths.at, 0.3f, berths.floor);
        foreach (var kind in new[] { HomePieceKind.Stall, HomePieceKind.AskBoard }) Reached(kind.ToString(), plan.Piece(kind).at, 1.9f);
        Reached("the well", plan.site.At(NearVillageMade.Well.x, NearVillageMade.Well.y), 1.9f);
        Reached("the tern", plan.site.At(NearVillageMade.Summit.x, NearVillageMade.Summit.y), 3f);
        Reached("the fire", plan.site.middle, 2f);
        foreach (var w in plan.ways)
            foreach (var p in w.line) Reached(w.name, p, 0.45f);
        TestContext.Out?.WriteLine($"{floors.Count * step * step:0} m2 walked");
        Assert.IsEmpty(missed, string.Join("\n", missed.Take(30)));
    }
}
