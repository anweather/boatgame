// The ice wall in the north (W03): its face and height fixed by the seed and the same each time round the world, kept near the world's northern edge; the cold and the mist as signs that grow toward it and are nothing at home, the mist coming and going over the hours by the seed; its strip whole and the same every run.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class IceWallTests
{
    [Test]
    public void TheFaceAndItsHeightAreTheSeedsAndTheSameEachTimeRound()
    {
        for (float x = World.West; x < World.East; x += 997f)
        {
            float face = IceWall.FaceZ(1, x), high = IceWall.Height(1, x);
            Assert.That(IceWall.FaceZ(1, x + World.Around), Is.EqualTo(face).Within(0.05f));
            Assert.That(face, Is.InRange(World.North - IceWall.Back - IceWall.BayDeep - IceWall.Ragged, World.North - 300f));
            Assert.That(high, Is.InRange(IceWall.Lowest - IceWall.Jag, IceWall.Highest + IceWall.Jag));
        }
        Assert.That(IceWall.FaceZ(1, 1234f), Is.Not.EqualTo(IceWall.FaceZ(2, 1234f)));
        Assert.That(IceWall.FaceZ(1, World.East - 0.01f), Is.EqualTo(IceWall.FaceZ(1, World.West)).Within(0.05f));
    }

    [Test]
    public void ItsSignsGrowTowardItAndAreNothingAtHome()
    {
        float home = World.HomeCentre.y;
        Assert.That(IceWall.Cold(home), Is.EqualTo(0f));
        Assert.That(float.IsPositiveInfinity(IceMist.See(1, new Vector2(0f, home), 500.0)));
        Assert.That(IceWall.Cold(IceWall.Line - 20000f), Is.InRange(0.05f, 0.6f));
        Assert.That(IceWall.Cold(IceWall.Line - 500f), Is.EqualTo(1f));
        float clearest = 0f, thickest = 0f;
        for (double t = 0.0; t < 6.0 * 3600.0; t += 60.0)
        {
            float see = IceMist.See(1, new Vector2(3000f, IceWall.Line), t);
            Assert.That(see, Is.InRange(IceMist.MistSee - 0.01f, IceMist.MistThinnest + 0.01f));
            clearest = Mathf.Max(clearest, see);
            thickest = Mathf.Max(thickest, IceMist.Thick(1, 3000f, t));
            Assert.That(IceMist.See(1, new Vector2(3000f, IceWall.Line - 2000f), t), Is.LessThan(IceMist.See(1, new Vector2(3000f, IceWall.Line - 8000f), t)));
        }
        Assert.That(thickest, Is.GreaterThan(0.8f));
        Assert.That(clearest, Is.GreaterThan(3000f));
        Assert.That(IceMist.See(1, new Vector2(3000f, IceWall.Line - 2000f), 777.0), Is.EqualTo(IceMist.See(1, new Vector2(3000f + World.Around, IceWall.Line - 2000f), 777.0)).Within(0.5f));
        Assert.That(IceWall.Near(new Vector2(0f, home)), Is.False);
    }

    [Test]
    public void ItIsDrawnOnlyWhereItRisesOverTheHorizonAndFromHigherItRisesFurtherOff()
    {
        Vector2 Before(float away) => new(0f, IceWall.Line - away);
        Assert.That(IceWall.OverHorizon(Before(3000f), 2f), Is.True);
        Assert.That(IceWall.OverHorizon(Before(30000f), 2f), Is.True);
        Assert.That(IceWall.OverHorizon(Before(46000f), 6f), Is.False);
        Assert.That(IceWall.MistOverHorizon(Before(46000f), 6f), Is.False);
        Assert.That(IceWall.OverHorizon(Before(46000f), 300f), Is.True);
        Assert.That(IceWall.MistOverHorizon(Before(46000f), 300f), Is.True);
        Assert.That(IceWall.OverHorizon(Before(IceWall.SeenFrom + 1f), 5000f), Is.False);
    }

    [TestCase(4f, 36000f, 44000f)]
    [TestCase(230f, 50000f, 50000f)]
    [TestCase(1700f, 50000f, 50000f)]
    public void SailingTowardItItComesOnceAndStaysAndNoneOfItIsAboveTheHorizonWhereItComes(float eye, float soonest, float latest)
    {
        float came = 0f;
        for (float away = 56000f; away > 0f; away -= 50f)
        {
            bool drawn = IceWall.OverHorizon(new Vector2(0f, IceWall.Line - away), eye);
            if (came == 0f && drawn) came = away;
            Assert.That(drawn, Is.EqualTo(came > 0f), $"{away} m off from {eye} m up");
        }
        Assert.That(came, Is.InRange(soonest - 60f, latest + 60f));
        if (latest < IceWall.SeenFrom) Assert.That(came - IceWall.BayDeep - IceWall.Ragged, Is.GreaterThan(Reach.OverHorizon(eye, IceWall.Highest + IceWall.Jag) - 60f));
    }

    [Test]
    public void NothingOfTheWallStandsHigherOrNearerThanTheHorizonIsAskedFor()
    {
        for (int seed = 1; seed <= 3; seed++)
            for (float x = World.West; x < World.East; x += 2f * IceWall.FineHalf)
            {
                var p = new List<Vector3>(); var uv = new List<Vector2>(); var look = new List<Vector2>(); var t = new List<int>();
                IceStrip.Strip(seed, x, p, uv, look, t);
                Assert.That(p.TrueForAll(q => q.y <= IceWall.Tallest), Is.True);
                Assert.That(p.TrueForAll(q => q.z >= IceWall.Line - IceWall.BayDeep - IceWall.Ragged - 60f), Is.True);
            }
    }

    [Test]
    public void ItsStripIsWholeAndTheSameEveryRun()
    {
        var p = new List<Vector3>(); var uv = new List<Vector2>(); var look = new List<Vector2>(); var t = new List<int>();
        IceStrip.Strip(1, 500f, p, uv, look, t);
        Assert.That(p.Count, Is.EqualTo(IceStrip.Columns * IceStrip.Rows));
        Assert.That(look.Count, Is.EqualTo(p.Count));
        Assert.That(t.Count, Is.EqualTo((IceStrip.Columns - 1) * (IceStrip.Rows - 1) * 6));
        Assert.That(IceStrip.ColumnX(500f, 0), Is.EqualTo(500f - IceStrip.Span));
        Assert.That(IceStrip.ColumnX(500f, IceStrip.Columns - 1), Is.EqualTo(500f + IceStrip.Span).Within(0.01f));
        for (int c = 1; c < IceStrip.Columns; c++) Assert.That(IceStrip.ColumnX(500f, c), Is.GreaterThan(IceStrip.ColumnX(500f, c - 1)));
        Assert.That(p[0].y, Is.LessThan(0f));
        float top = float.MinValue;
        foreach (var q in p) top = Mathf.Max(top, q.y);
        Assert.That(top, Is.GreaterThan(IceWall.Lowest));
        var again = new List<Vector3>();
        IceStrip.Strip(1, 500f, again, uv, look, t);
        Assert.That(again, Is.EqualTo(p));
        Assert.That(IceStrip.StripMiddle(500f + IceWall.MoveBy - 1f, 500f), Is.EqualTo(500f));
        Assert.That(IceStrip.StripMiddle(500f + IceWall.MoveBy + 1f, 500f), Is.Not.EqualTo(500f));
    }

    [Test]
    public void ItsFaceIsBrokenIntoSeracsBetweenCrevassesNotSmooth()
    {
        int crevasses = 0, deep = 0;
        bool inCrevasse = false;
        float steepest = 0f, before = float.NaN, lowest = float.MaxValue, highest = float.MinValue;
        for (float x = 0f; x < 3000f; x += IceStrip.FineStep)
        {
            var piece = IceWall.PieceAt(1, x);
            bool now = piece.recess > 8f;
            if (now && !inCrevasse) crevasses++;
            if (piece.recess > 40f) deep++;
            inCrevasse = now;
            float top = IceWall.TopAt(1, x, piece);
            if (!float.IsNaN(before)) steepest = Mathf.Max(steepest, Mathf.Abs(top - before));
            before = top;
            lowest = Mathf.Min(lowest, top - IceWall.Height(1, x));
            highest = Mathf.Max(highest, top - IceWall.Height(1, x));
        }
        Assert.That(crevasses, Is.InRange(15, 50));
        Assert.That(deep, Is.GreaterThan(5));
        Assert.That(steepest, Is.GreaterThan(8f));
        Assert.That(highest - lowest, Is.GreaterThan(40f));
        Assert.That(IceWall.PieceAt(1, 1234f).recess, Is.EqualTo(IceWall.PieceAt(1, 1234f + World.Around).recess).Within(0.5f));
    }

    [Test]
    public void ItsTowersStandOutAndShadeTheirNeighboursAndTheFaceUnderThem()
    {
        var towers = new HashSet<int>();
        for (float x = 0f; x < 1000f; x += IceStrip.FineStep) towers.Add(IceWall.TowerAt(1, x));
        Assert.That(towers.Count, Is.InRange(25, 70), "towers 10 to 40 m across");
        Assert.That(IceWall.TowerAt(1, 1234f), Is.EqualTo(IceWall.TowerAt(1, 1234f + World.Around)));
        var p = new List<Vector3>();
        var uv = new List<Vector2>();
        var look = new List<Vector2>();
        var t = new List<int>();
        var shelter = new List<Vector3>();
        IceStrip.Strip(1, 500f, p, uv, look, t);
        IceStrip.Shelter(p, shelter);
        Assert.That(shelter.Count, Is.EqualTo(p.Count));
        int sides = 0, under = 0, open = 0, face = 0;
        for (int i = 0; i < p.Count; i++)
        {
            int row = i % IceStrip.Rows;
            if (row < 5 || row > IceStrip.FaceRowsTop || System.Math.Abs(p[i].x - 500f) > 2000f) continue;
            face++;
            var s = shelter[i];
            Assert.That(s.x, Is.InRange(0f, 4f));
            Assert.That(s.z, Is.InRange(0f, 4f));
            if (Mathf.Max(s.x, s.y) > 0.25f) sides++;
            if (s.z > 0.15f) under++;
            if (Mathf.Max(s.x, Mathf.Max(s.y, s.z)) < 0.15f) open++;
        }
        Assert.That(sides, Is.GreaterThan(face / 10), "a tower stands out of its neighbours");
        Assert.That(under, Is.GreaterThan(face / 20), "an overhang or a stepped-back tier above");
        Assert.That(open, Is.GreaterThan(face / 20), "some of the face stands clear");
    }

    [Test]
    public void TheBrashLiesOnTheWaterBeforeTheFaceAndTheMistBeforeThat()
    {
        var p = new List<Vector3>(); var uv = new List<Vector2>(); var look = new List<Vector2>(); var t = new List<int>();
        IceFoot.Brash(1, 500f, p, uv, look, t);
        Assert.That(p.Count % IceFoot.BrashVerts, Is.Zero);
        Assert.That(p.Count / IceFoot.BrashVerts, Is.InRange(2000, 3500));
        int bergy = 0;
        for (int i = 0; i < look.Count; i += IceFoot.BrashVerts) if (look[i].y >= 6f) bergy++;
        Assert.That(bergy, Is.InRange(40, 200), "a few bergy bits of real size");
        foreach (var q in p)
        {
            float face = IceWall.FaceZ(1, q.x);
            Assert.That(face - q.z, Is.InRange(0f, IceFoot.BrashOut + 40f));
            Assert.That(q.y, Is.InRange(-12f, 16f));
        }
        var again = new List<Vector3>();
        IceFoot.Brash(1, 500f, again, uv, look, t);
        Assert.That(again, Is.EqualTo(p));
        IceMist.Mist(1, 500f, p, uv, t);
        Assert.That(p.Count, Is.EqualTo(IceMist.MistColumns * IceMist.MistRows * IceMist.MistLayerCount));
        foreach (var q in p) Assert.That(q.z, Is.LessThan(IceWall.FaceZ(1, q.x)));
        var colours = new List<Color>();
        IceMist.MistThick(1, 500f, 2700.0, colours);
        Assert.That(colours.Count, Is.EqualTo(p.Count));
        foreach (var c in colours) Assert.That(c.r, Is.InRange(0f, 1f));
    }

    [Test]
    public void TheSurgeRunsAlongTheFootWithItsSprayStandingAtTheNotch()
    {
        var p = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
        IceFoot.Surge(1, 500f, p, uv, t);
        Assert.That(p.Count % 4, Is.Zero);
        Assert.That(t.Count, Is.EqualTo((p.Count / 4 - 1) * 12));
        for (int i = 0; i < p.Count; i += 4)
        {
            float face = IceWall.FaceZ(1, p[i].x);
            Assert.That(p[i + 1].z, Is.GreaterThanOrEqualTo(face - 1f), "the foam reaches the foot");
            Assert.That(p[i].z, Is.LessThan(p[i + 1].z), "and spreads out to sea");
            Assert.That(p[i + 3].y, Is.GreaterThan(5f), "the spray stands up the face");
        }
    }

    [Test]
    public void TheWarmthMeasuresFromTheWallsOwnLine()
    {
        Assert.That(Warmth.WallLine, Is.EqualTo(IceWall.Line));
        Assert.That(Warmth.FromWall(IceWall.Line), Is.EqualTo(0f));
    }

    [Test]
    public void TheWaterMirrorsItOnlyForAnEyeOverIt()
    {
        Vector2 Before(float away) => new(0f, IceWall.Line - away);
        Assert.That(IceWall.Mirrored(Before(3000f), 2f), Is.True);
        Assert.That(IceWall.Mirrored(Before(3000f), 0f), Is.False);
        Assert.That(IceWall.Mirrored(Before(3000f), -1.5f), Is.False, "a diver sees the wall and no mirror, whose place on the water would be the eye itself");
        Assert.That(IceWall.OverHorizon(Before(3000f), -1.5f), Is.True);
    }
}
