using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// An island seen from afar has its own shape (#1672): sailing from 30 km to 5 km toward ten islands of seed 1, looked at every 500 m from eight sides, no edge of an outline moves by more than a pixel but by growing nearer; the own shape is the same each time it is made, stands on MadeIslands.FarPoints points a side, and holds a mark (#1274) as the coarse island does; a shape taking another's place begins as the old one and ends as the new, and changes at once where nobody can see it; and in play an island past MakeWithin is given its own shape by the worker, keeps it, and lets it go far behind.
[NonParallelizable, Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source), which every island fixture reads")]
public class OwnShapeFromAfarTests
{
    const int Seed = 1, Count = 10, Sides = 8;
    const float Eye = 2f, From = 30000f, To = 5000f, Every = 500f, LeastPeak = 40f;
    static readonly float Pixel = FarSkyline.PixelOf(60f, 1080f);

    static List<PlacedIsland> islands;

    static List<PlacedIsland> Islands
    {
        get
        {
            if (islands != null) return islands;
            var placed = IslandLayout.All(Seed, IslandWorld.Current.HandMade(Seed));
            var cities = WorldSites.Make(Seed, placed).cityKeys;
            return islands = placed.Where(p => p.recipe.peak >= LeastPeak && !cities.Contains(p.key)).OrderBy(p => Seeded.Unit(Seed, p.key, 1672)).Take(Count).ToList();
        }
    }

    [TearDown]
    public void Stop() => MadeIslands.Stop();

    static ForestFar.Shape Shaped(IslandPlan plan) => IslandFar.For(new IslandSeen(plan), Seed);

    static FarSkyline Line(ForestFar.Shape s, float half, float away, Vector2 toEye) => FarSkyline.Of(s, half, away, toEye, WorldShapes.Of(WorldShapes.NewGameKm), Eye, Pixel);

    [Test]
    public void NoOutlineMovesByMoreThanAPixelButByGrowing()
    {
        var moved = new float[Count];
        var standIn = new float[Count];
        LowWork.For(0, Count, k =>
        {
            var p = Islands[k];
            var shape = IslandMaker.Fitted(p.recipe, out _);
            var plan = MadeIslands.OwnFarOf(p, shape);
            ForestFar.Shape own = Shaped(plan), coarse = Shaped(MadeIslands.CoarseOf(p, shape)), before = Shaped(MadeIslands.Outline(p));
            ForestFar.Shape At(float away, ForestFar.Shape far) => away - p.recipe.Reach < MadeIslands.MakeWithin ? coarse : far;
            float Worst(ForestFar.Shape far)
            {
                float worst = 0f;
                for (float away = From - Every; away >= To; away -= Every)
                {
                    ForestFar.Shape a = At(away + Every, far), b = At(away, far);
                    if (a == b) continue;
                    for (int s = 0; s < Sides; s++)
                    {
                        var toEye = IslandShape.Compass(s * 360f / Sides);
                        worst = Mathf.Max(worst, FarSkyline.Moved(Line(a, plan.half, away, toEye), Line(b, plan.half, away, toEye)));
                    }
                }
                return worst;
            }
            moved[k] = Worst(own);
            standIn[k] = Worst(before);
        });
        for (int k = 0; k < Count; k++)
        {
            TestContext.Out?.WriteLine($"{Islands[k].recipe.Line()}: moves {moved[k]:0.00} of a pixel, the stand-in {standIn[k]:0.00}");
            Assert.That(moved[k], Is.LessThanOrEqualTo(1f), Islands[k].recipe.Line());
        }
        Assert.That(standIn.Max(), Is.GreaterThan(3f), "the measure tells the stand-in from the island");
    }

    [Test]
    public void TheSameEachTimeOnItsOwnPoints()
    {
        var p = Islands[0];
        ForestFar.Shape Made() => Shaped(MadeIslands.OwnFarOf(p, IslandMaker.Fitted(p.recipe, out _)));
        ForestFar.Shape a = Made(), b = Made();
        Assert.That(a.n, Is.EqualTo(MadeIslands.FarPoints));
        Assert.That(b.verts, Is.EqualTo(a.verts));
        Assert.That(b.colors, Is.EqualTo(a.colors));
        Assert.That(a.tris.Length, Is.LessThan(Shaped(MadeIslands.Outline(p)).tris.Length), "fewer triangles than the stand-in");
    }

    [Test]
    public void AMarkStandsOnTheOwnShapeAsOnTheCoarseIsland()
    {
        var p = Islands.First(q => q.recipe.radius > 150f);
        var shape = IslandMaker.Fitted(p.recipe, out _);
        float bare = Shaped(MadeIslands.OwnFarOf(p, shape)).highest;
        shape.mark = new IslandMark { kind = MarkKind.Table, at = Vector2.zero, radius = 90f, height = 60f, ground = Mathf.Max(shape.Height(Vector2.zero), 1f), seed = 7 };
        ForestFar.Shape own = Shaped(MadeIslands.OwnFarOf(p, shape)), coarse = Shaped(MadeIslands.CoarseOf(p, shape));
        TestContext.Out?.WriteLine($"{bare:0.0} m high, with its mark {own.highest:0.0}, the coarse island {coarse.highest:0.0}");
        Assert.That(own.highest, Is.GreaterThan(bare + 5f));
        Assert.That(own.highest, Is.EqualTo(coarse.highest).Within(3f));
        float half = MadeIslands.Outline(p).half, away = MadeIslands.MakeWithin + p.recipe.Reach;
        for (int s = 0; s < Sides; s++)
        {
            var toEye = IslandShape.Compass(s * 360f / Sides);
            Assert.That(FarSkyline.Moved(Line(own, half, away, toEye), Line(coarse, half, away, toEye)), Is.LessThanOrEqualTo(1f), $"side {s}");
        }
    }

    [Test]
    public void OneShapeGrowsIntoTheOther()
    {
        var p = Islands[5];
        var plan = MadeIslands.OwnFarOf(p, IslandMaker.Fitted(p.recipe, out _));
        ForestFar.Shape old = Shaped(MadeIslands.Outline(p)), own = Shaped(plan);
        var changing = FarGrown.From(old, own, plan.half, IslandFar.DryFrom);
        const float Away = 16000f;
        FarSkyline Of(ForestFar.Shape s) => Line(s, plan.half, Away, Vector2.up);
        Assert.That(FarSkyline.Moved(Of(old), Of(FarGrown.At(changing, 0f))), Is.LessThanOrEqualTo(2f), "begins as the old one, its jagged edge read on the new one's points");
        Assert.That(FarSkyline.Moved(Of(own), Of(FarGrown.At(changing, 1f))), Is.EqualTo(0f), "ends as the new one");
        float all = FarGrown.Moved(changing, plan.half, Away, Vector2.up, WorldShapes.Of(WorldShapes.NewGameKm), Eye, Pixel), seconds = FarGrown.Seconds(all), most = 0f;
        for (int k = 1; k <= 20; k++) most = Mathf.Max(most, FarSkyline.Moved(Of(FarGrown.At(changing, (k - 1) / 20f)), Of(FarGrown.At(changing, k / 20f))));
        TestContext.Out?.WriteLine($"{all:0.00} pixels in {seconds:0.0} s, at most {most:0.00} in a twentieth of it");
        Assert.That(all, Is.GreaterThan(2f));
        Assert.That(most, Is.LessThanOrEqualTo(all / 20f * 2f + 0.5f));
        var packed = changing.Packed();
        Assert.That(packed.was.Length, Is.EqualTo(packed.verts.Length));
        Assert.That(packed.wasNormals.Length, Is.EqualTo(packed.verts.Length));
    }

    [Test]
    public void AChangeNobodySeesIsDoneAtOnce()
    {
        Assert.That(FarGrown.Next(0f, 1f, 0.02f, false), Is.EqualTo(1f));
        Assert.That(FarGrown.Next(0f, 1f, 0.02f, true), Is.EqualTo(0.02f).Within(1e-5f));
        Assert.That(FarGrown.Seconds(0.5f), Is.EqualTo(1f));
        Assert.That(FarGrown.Seconds(8f), Is.EqualTo(4f));
        Assert.That(FarGrown.MaySee(Vector3.forward, new Vector3(0f, 0f, 15000f), 500f, 60f, 1.78f), Is.True);
        Assert.That(FarGrown.MaySee(Vector3.forward, new Vector3(14000f, 0f, 14000f), 500f, 60f, 1.78f), Is.True, "at the edge of the view");
        Assert.That(FarGrown.MaySee(Vector3.forward, new Vector3(0f, 0f, -15000f), 500f, 60f, 1.78f), Is.False);
    }

    [Test]
    public void InPlayTheWorkerGivesAnIslandItsOwnShapeAndLetsItGoFarBehind()
    {
        var p = Islands.OrderByDescending(q => q.recipe.peak).First();
        var source = MadeIslands.Use(true);
        source.Only = p.key;
        IslandPlan.FocusHeight = Eye;
        var near = new List<IslandPlan>();
        IslandPlan Now()
        {
            IslandPlan.Near(Seed, p.centre, 100f, near);
            return near.Find(q => (q.centre - p.centre).magnitude < 1f);
        }
        void Until(System.Func<bool> done, string what)
        {
            for (int tries = 0; !done(); tries++)
            {
                Assert.That(source.Failed, Is.Null);
                Assert.That(tries, Is.LessThan(600), what);
                System.Threading.Thread.Sleep(50);
            }
        }
        float seen = MadeIslands.SeenFrom(p);
        Assert.That(seen, Is.GreaterThan(MadeIslands.MakeWithin + 4000f));
        Vector2 Off(float edge) => p.centre + new Vector2(edge + p.recipe.Reach, 0f);
        IslandPlan.Focus = Off(seen + 3000f);
        Assert.That(Now().FarDetail, Is.EqualTo(IslandPlan.FarStandIn));
        System.Threading.Thread.Sleep(700);
        Assert.That(Now().FarDetail, Is.EqualTo(IslandPlan.FarStandIn), "not made before it can be seen");
        IslandPlan.Focus = Off(seen - 1000f);
        Until(() => Now().FarDetail == IslandPlan.FarOwn, "its own shape");
        Assert.That(Now().outline, Is.True, "still a stand-in to all but the far view");
        Assert.That(Now().made, Is.Null);
        IslandPlan.Focus = Off(MadeIslands.MakeWithin - 1000f);
        Until(() => Now().FarDetail == IslandPlan.FarCoarse, "the coarse island");
        IslandPlan.Focus = Off(MadeIslands.LetGoPast + 1000f);
        Until(() => Now().FarDetail == IslandPlan.FarOwn, "the coarse island let go, its own shape kept");
        IslandPlan.Focus = Off(seen * MadeIslands.SeenLetGoTimes + 2000f);
        Until(() => Now().FarDetail == IslandPlan.FarStandIn, "let go far behind");
    }

    [Test]
    public void TheSmokeDrawnIsTheSignOfLands()
    {
        var placed = IslandLayout.All(Seed, IslandWorld.Current.HandMade(Seed));
        var signs = new List<LandSign>();
        int smoking = 0;
        foreach (var p in placed.Where(q => q.recipe.biome.smokes || q.recipe.biome.id == "downs").Take(12))
        {
            foreach (var people in new[] { LandPeople.None, LandPeople.Village, LandPeople.City })
            {
                LandSigns.Of(p, people, p.recipe.biome.smokes, 12f, 0f, 0f, signs);
                var smoke = MadeIslands.SmokeOf(p, people);
                Assert.That(smoke.Any, Is.EqualTo(signs.Exists(s => s.kind == LandSignKind.Smoke)));
                if (!smoke.Any) continue;
                smoking++;
                Assert.That(smoke.top, Is.EqualTo(signs.Find(s => s.kind == LandSignKind.Smoke).top));
            }
            if (!p.recipe.biome.smokes) continue;
            var plan = MadeIslands.Outline(p);
            Assert.That(Shaped(plan).smoke.kind, Is.EqualTo(FarSightKind.Smoke), "a burning island smokes from its stand-in on");
        }
        Assert.That(smoking, Is.GreaterThan(6));
    }
}
