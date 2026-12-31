// Where the valley isle's rivers meet the sea (brief 628, RiverMouth): no sheet of water ends in sight on sand or over the sea; the river spreads and thins over its last sand and is parted by bars; beside its channel no water stands over lower sand; and its water still comes down to the sea in one piece.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RiverMouthTests
{
    static RiverLand land;

    static RiverLand Land() => land ??= ValleyIsleDress.Rivered(ValleyIsleDress.Of(IsleFileGroundTests.Isle().Eased(true)).Ground).land;

    static RiverCourse Outlet => Land().courses.Find(c => c.name == "outlet");

    [Test]
    public void NoSheetEndsInSightAtAMouth()
    {
        var ends = SheetEdges.AtTheMouth(SheetEdges.Of(RiverWater.Whole(Land(), new RiverThings(Land(), Color.black).stones), false));
        Assert.That(ends.Select(e => $"{e.Middle}: {e.shown:0.00}"), Is.Empty);
    }

    [Test]
    public void NoBeachGrassStandsInTheSandARiverWets()
    {
        var made = ValleyIsleDress.Rivered(ValleyIsleDress.Of(IsleFileGroundTests.Isle().Eased(true)).Ground);
        IslandPlan Plan(IMadeGround ground) => new() { half = IslandPlan.ValleyHalf, radius = IslandPlan.ValleyHalf, made = ground, seed = 1, kind = IslandKind.High };
        int Wet(IMadeGround ground)
        {
            var plan = Plan(ground);
            var pieces = BeachPlants.Build(plan, BeachPlants.Heights(Plan(made), out int n, out float step), n, step, new());
            Assert.That(pieces.Count(p => p.kind == BeachPlants.Kind.SeaGrass), Is.GreaterThan(200));
            return pieces.Count(p => p.kind is BeachPlants.Kind.SeaGrass or BeachPlants.Kind.Vine && RiverGround.WetsDaily(made, p.Local));
        }
        Assert.That(Wet(made), Is.Zero);
        Assert.That(Wet(made.before), Is.Positive, "nothing to keep off");
    }

    [Test]
    public void ASheetCutOffIsFound()
    {
        var piece = new RiverWater.Piece();
        for (int k = 0; k < 4; k++)
        {
            piece.at.Add(new Vector3(k % 2 * 0.5f, 0.5f, k / 2 * 0.5f));
            piece.run.Add(default);
            piece.way.Add(default);
            piece.more.Add(new Vector4(0.05f, 0f, 1f, 0f));
        }
        piece.tris.AddRange(new[] { 0, 2, 1, 1, 2, 3 });
        var pieces = new System.Collections.Generic.List<RiverWater.Piece> { piece };
        Assert.That(SheetEdges.Of(pieces, false).Count, Is.EqualTo(4));
        for (int k = 0; k < 4; k++) piece.more[k] = new Vector4(RiverWater.Gone, 0f, 1f, 0f);
        for (int k = 0; k < 4; k++) piece.way[k] = new Vector4(0f, 0f, 1f, 0f);
        Assert.That(SheetEdges.Of(pieces, false), Is.Empty);
    }

    [Test]
    public void TheRiverSpreadsAndThinsOverItsLastSand()
    {
        var steps = Outlet.steps;
        RiverStep before = steps.Last(s => s.level > RiverMouth.From + 0.1f), mouth = steps.Last(s => s.level > 0.1f);
        Assert.That(mouth.half, Is.GreaterThan(before.half * 1.3f));
        Assert.That(mouth.deep, Is.LessThan(before.deep));
    }

    [Test]
    public void BarsPartItAtTheMouth()
    {
        var steps = Outlet.steps;
        int parted = 0, rows = 0;
        for (int k = 0; k < steps.Length; k += 2)
        {
            var s = steps[k];
            if (s.level > 0.35f || s.level < 0.12f) continue;
            rows++;
            int arms = 0;
            bool wet = false;
            for (float a = -s.half; a <= s.half; a += 0.25f)
            {
                var here = Land().At(s.at + new Vector2(-s.way.y, s.way.x) * a);
                bool now = here.level > -100f && here.Deep > 0.02f;
                if (now && !wet) arms++;
                wet = now;
            }
            Assert.That(arms, Is.GreaterThan(0), $"no water across the river at {k * RiverCourse.Every} m");
            if (arms > 1) parted++;
        }
        Assert.That(rows, Is.GreaterThan(5));
        Assert.That(parted, Is.GreaterThan(rows / 3));
    }

    [Test]
    public void NoWaterStandsBesideItOverLowerSand()
    {
        foreach (var course in Land().courses)
            foreach (var s in course.steps.Where((_, k) => k % 3 == 0))
                for (int side = -1; side <= 1; side += 2)
                    for (float off = 0.5f; s.sand >= 1f && off < 6f; off += 0.5f)
                    {
                        var p = s.at + new Vector2(-s.way.y, s.way.x) * (side * (s.half + off));
                        var here = Land().At(p);
                        if (here.beyond < 0.4f || Land().stills.Exists(o => o.Out(p) < 3f)) continue;
                        Assert.That(here.level - here.ground, Is.LessThan(0.01f), $"{course.name} at {p}");
                    }
    }
}
