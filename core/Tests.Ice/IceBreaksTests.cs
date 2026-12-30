// The ice broken (W07): a meteor on the ice wall's face bites a bay out of it that fills back as the ice flows south at 40 m a game day, a natural calving takes a bite of its own, however many bites are piled on one place the face never stands more than IceBreaks.Deepest behind its line and never reaches the world's edge; a meteor on a piece of drifting ice shatters it into smaller pieces that drift on, a small one gone; the bite's chunks drift before the bay, afloat and not sunk; the same on every peer from the same strike; and all of it kept in the save's text and taken by one who joins later (W27); the bite a hollow with steep, ragged walls.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class IceBreaksTests
{
    const float X = -105952f;

    [SetUp]
    public void Clean() => IceBreaks.Clear();

    [TearDown]
    public void Tidy() => IceBreaks.Clear();

    static IceBreaks.Bite Bitten(float x, double world, float burst = 5f)
    {
        var active = new List<IceBreaks.Bite>();
        IceBreaks.Active(1, x, 400f, world, active);
        float face = IceBreaks.Face(1, x, world, active);
        Assert.That(IceBreaks.BitesWall(1, x, face - 1f, burst, world, active, out var bite), Is.True);
        return bite;
    }

    [Test]
    public void IceBrokenInOnesOwnWorldStandsWholeInAFriends()
    {
        IceBreaks.Add(new IceBreaks.Bite { x = 10f, width = 20f, depth = 12f, at = 50.0, id = 1 });
        string host = IceBreaks.Text();
        IceBreaks.Clear();
        IceBreaks.Add(new IceBreaks.Bite { x = 400f, width = 30f, depth = 20f, at = 60.0, id = 2 });
        Assert.That(IceBreaks.AsTheHosts(host), Is.EqualTo(1));
        Assert.That(IceBreaks.Text(), Is.EqualTo(host), "the host's broken ice and no other");
        Assert.That(IceBreaks.AsTheHosts(""), Is.EqualTo(0));
        Assert.That(IceBreaks.Bites, Is.Empty, "a host who broke none");
    }

    [Test]
    public void ABiteFillsBackAtFortyMetresAGameDay()
    {
        var bite = Bitten(X, 1000.0);
        Assert.That(IceBreaks.FlowPerSecond * (float)GameDay.Seconds, Is.EqualTo(40f).Within(0.001f));
        Assert.That(IceBreaks.DepthAt(bite, 1000.0), Is.EqualTo(bite.depth));
        Assert.That(IceBreaks.DepthAt(bite, 999.0), Is.EqualTo(0f), "nothing before the strike");
        double half = 1000.0 + IceBreaks.FillsIn(bite.depth) / 2f;
        Assert.That(IceBreaks.DepthAt(bite, half), Is.EqualTo(bite.depth / 2f).Within(0.01f));
        Assert.That(IceBreaks.DepthAt(bite, 1000.0 + IceBreaks.FillsIn(bite.depth) + 1.0), Is.EqualTo(0f));
        Assert.That(IceBreaks.FillsIn(20f) / 60f, Is.EqualTo(10f).Within(0.01f), "a 20 m bite fills in 10 minutes of play");
    }

    [Test]
    public void TheBiteIsAHollowWithSteepRaggedWalls()
    {
        var bite = Bitten(X, 1000.0, 8f);
        IceBreaks.Add(bite);
        var active = new List<IceBreaks.Bite>();
        IceBreaks.Active(1, X, 400f, 1000.0, active);
        float middle = IceBreaks.Dent(X, 1000.0, active);
        Assert.That(IceBreaks.Dent(X + 0.25f * bite.width, 1000.0, active), Is.GreaterThan(0.85f * middle), "its back stands nearly flat");
        float half = 0.5f * bite.width;
        float steepest = 0f;
        var walls = new HashSet<float>();
        for (float dx = 0f; dx < half; dx += IceStrip.FineStep)
        {
            float a = IceBreaks.Dent(X + dx, 1000.0, active), b = IceBreaks.Dent(X + dx + IceStrip.FineStep, 1000.0, active);
            steepest = Mathf.Max(steepest, (a - b) / IceStrip.FineStep);
        }
        for (int k = 0; k < 12; k++)
        {
            float jag = IceBreaks.JagAt(bite, X + k * IceStrip.FineStep);
            walls.Add(Mathf.Round(jag * 10f));
        }
        Assert.That(steepest, Is.GreaterThan(1f), "its walls stand steeper than 45 degrees across one column");
        Assert.That(walls.Count, Is.GreaterThan(3), "its walls stand at different places column by column");
    }

    [Test]
    public void AJoinerTakesTheHostsBrokenIceOnceEach()
    {
        var bite = Bitten(X, 1000.0);
        IceBreaks.Add(bite);
        string host = IceBreaks.Text();
        IceBreaks.Clear();
        Assert.That(IceBreaks.AsTheHosts(host), Is.EqualTo(1));
        Assert.That(IceBreaks.Text(), Is.EqualTo(host));
        Assert.That(IceBreaks.AsTheHosts(host), Is.EqualTo(0), "a bite already held is not taken twice");
        Assert.That(IceBreaks.AsTheHosts("99;b,1,2,3,4,5"), Is.EqualTo(-1));
    }

    [Test]
    public void TheBiteIsARealDentDeepestAtItsMiddle()
    {
        var bite = Bitten(X, 1000.0);
        IceBreaks.Add(bite);
        var active = new List<IceBreaks.Bite>();
        IceBreaks.Active(1, X, 400f, 1000.0, active);
        Assert.That(IceBreaks.Dent(X, 1000.0, active), Is.GreaterThan(0.9f * bite.depth));
        Assert.That(IceBreaks.Dent(X + 0.4f * bite.width, 1000.0, active), Is.GreaterThan(0f).And.LessThan(IceBreaks.Dent(X, 1000.0, active)));
        Assert.That(IceBreaks.Dent(X + bite.width, 1000.0, active), Is.EqualTo(0f));
        Assert.That(IceBreaks.Face(1, X, 1000.0, active), Is.GreaterThan(IceWall.FaceZ(1, X) + 0.9f * bite.depth), "the face moves north into the ice");
    }

    [Test]
    public void ABiggerBurstBitesWiderAndDeeper()
    {
        var small = Bitten(X, 1000.0, 3f);
        var big = Bitten(X, 1000.0, 8f);
        Assert.That(big.width, Is.GreaterThan(small.width));
        Assert.That(big.depth, Is.GreaterThan(small.depth));
        Assert.That(IceBreaks.ChunkCount(big), Is.GreaterThan(IceBreaks.ChunkCount(small)));
    }

    [Test]
    public void AStrikeOutAtSeaBitesNothing()
    {
        var active = new List<IceBreaks.Bite>();
        float face = IceWall.FaceZ(1, X);
        Assert.That(IceBreaks.BitesWall(1, X, face - 200f, 5f, 1000.0, active, out _), Is.False);
        Assert.That(IceBreaks.BitesWall(1, X, face + 30f, 5f, 1000.0, active, out _), Is.True, "on the wall's top near its edge");
        Assert.That(IceBreaks.BitesWall(1, X, face + 400f, 5f, 1000.0, active, out _), Is.False, "far back on the ice sheet");
    }

    [Test]
    public void ACrewBlastingForHoursDigsABayNeverAWayThrough()
    {
        double world = 1000.0;
        var active = new List<IceBreaks.Bite>();
        float deepest = 0f;
        for (int i = 0; i < 6 * 60 * 2; i++, world += 10.0)
        {
            IceBreaks.Active(1, X, 400f, world, active);
            float face = IceBreaks.Face(1, X, world, active);
            Assert.That(IceBreaks.BitesWall(1, X, face - 1f, 8f, world, active, out var bite), Is.True);
            IceBreaks.Add(bite);
            IceBreaks.Active(1, X, 400f, world, active);
            deepest = Mathf.Max(deepest, IceBreaks.Dent(X, world, active));
        }
        Assert.That(deepest, Is.LessThan(IceBreaks.Deepest));
        Assert.That(deepest, Is.GreaterThan(0.9f * IceBreaks.Deepest), "a meteor every 10 s for two hours digs near the most");
        for (float x = World.West; x < World.East; x += 997f)
            Assert.That(IceWall.FaceZ(1, x) + IceBreaks.Deepest, Is.LessThan(World.North - 100f), "the deepest bay stops well short of the world's edge");
    }

    [Test]
    public void ANaturalCalvingTakesABiteThatFillsBack()
    {
        var calvings = new List<IceCalving.Calving>();
        IceCalving.Near(1, X, 3000f, 0.0, 20000.0, calvings);
        Assert.That(calvings.Count, Is.GreaterThan(0));
        var c = calvings[0];
        var active = new List<IceBreaks.Bite>();
        IceBreaks.Active(1, c.x, 50f, c.at - 1.0, active);
        Assert.That(active.Count, Is.EqualTo(0), "none before it falls");
        IceBreaks.Active(1, c.x, 50f, c.at + 1.0, active);
        Assert.That(active.Count, Is.EqualTo(1));
        Assert.That(IceBreaks.Dent(c.x, c.at + 1.0, active), Is.GreaterThan(0.9f * (c.thick - 1f)));
        IceBreaks.Active(1, c.x, 50f, c.at + IceBreaks.FillsIn(c.thick) + 1.0, active);
        Assert.That(active.Count, Is.EqualTo(0), "filled back");
    }

    static IceDrift.Piece Find(IceDrift.Kind kind, double world, out Vector2 at)
    {
        var list = new List<IceDrift.Piece>();
        for (float off = 3000f; off > 200f; off -= 200f)
        {
            at = new Vector2(5000f, IceWall.Line - off);
            IceDrift.Near(1, at, world, 1500f, null, list);
            foreach (var p in list)
                if (p.kind == kind && IceDrift.Solid(p)) return p;
        }
        throw new AssertionException("none found");
    }

    [Test]
    public void AMeteorOnABergShattersItIntoSmallerPiecesThatDriftOn()
    {
        var berg = Find(IceDrift.Kind.Berg, 500.0, out var at);
        float x = IceDrift.XAt(berg.u, 500.0);
        var near = new List<IceDrift.Piece>();
        IceDrift.Near(1, new Vector2(x, berg.z), 500.0, 200f, null, near);
        Assert.That(IceBreaks.ShattersPiece(x, berg.z, 5f, 500.0, near, out var shatter), Is.True);
        Assert.That(IceBreaks.KeyOf(shatter.piece), Is.EqualTo(IceBreaks.KeyOf(berg)));
        IceBreaks.Add(shatter);
        var seen = IceBreaks.SeenNow(1, x, 2000f, 600.0);
        var after = new List<IceDrift.Piece>();
        IceDrift.Near(1, new Vector2(x, berg.z), 600.0, 400f, null, after, seen);
        int fragments = 0;
        foreach (var p in after)
        {
            Assert.That(IceBreaks.KeyOf(p), Is.Not.EqualTo(IceBreaks.KeyOf(berg)), "the berg is gone");
            if (p.column >= 0) continue;
            fragments++;
            Assert.That(p.size, Is.LessThan(berg.size));
            Assert.That(World.Distance(new Vector2(p.x, p.z), new Vector2(IceDrift.XAt(berg.u, 600.0), berg.z)), Is.LessThan(berg.size * 1.2f), "drifting on in the berg's frame");
        }
        Assert.That(fragments, Is.GreaterThanOrEqualTo(4));
    }

    [Test]
    public void AMeteorBesideIceSunkAgainstTheFaceShattersNothing()
    {
        var near = new List<IceDrift.Piece>();
        for (int k = 0; k < 2000; k++)
        {
            float x = X + 23f * k;
            var at = new Vector2(x, IceWall.FaceZ(1, x) - 25f);
            IceDrift.Near(1, at, 500.0, 40f, null, near);
            foreach (var sunk in near)
            {
                if (sunk.kind == IceDrift.Kind.Brash || !IceDrift.Solid(sunk) || IceDrift.Shown(sunk.clear) > 0f) continue;
                Assert.That(IceBreaks.ShattersPiece(sunk.x, sunk.z, 3f, 500.0, new List<IceDrift.Piece> { sunk }, out _), Is.False, $"a {sunk.kind} sunk {sunk.clear:0.0} m clear of the face is not shattered");
                if (IceBreaks.ShattersPiece(sunk.x, sunk.z, 3f, 500.0, near, out var shatter))
                    Assert.That(IceDrift.Shown(shatter.piece.clear), Is.GreaterThanOrEqualTo(0.5f), "only a piece that is shown and solid shatters");
                return;
            }
        }
        Assert.Fail("no solid piece sunk against the face found");
    }

    [Test]
    public void ASmallPieceIsGoneInTheSplash()
    {
        var small = new IceDrift.Piece { kind = IceDrift.Kind.Growler, size = 2f, column = 5, row = 7 };
        var made = new List<IceDrift.Piece>();
        IceBreaks.Fragments(1, new IceBreaks.Shatter { piece = small, at = 10.0, id = 3 }, made);
        Assert.That(made.Count, Is.EqualTo(0));
    }

    [Test]
    public void TheBitesChunksDriftBeforeTheBayAfloat()
    {
        var bite = Bitten(X, 1000.0, 6f);
        IceBreaks.Add(bite);
        var seen = IceBreaks.SeenNow(1, X, 2000f, 1030.0);
        var at = new Vector2(X, IceWall.FaceZ(1, X) - 60f);
        var pieces = new List<IceDrift.Piece>();
        IceDrift.Near(1, at, 1030.0, 1000f, null, pieces, seen);
        int chunks = 0;
        foreach (var p in pieces)
        {
            if (p.column >= 0) continue;
            chunks++;
            Assert.That(p.kind, Is.EqualTo(IceDrift.Kind.BergyBit).Or.EqualTo(IceDrift.Kind.Growler));
            Assert.That(IceDrift.Clearance(1, p.x, p.z, p.size, null, seen.Dent(p.x)), Is.GreaterThanOrEqualTo(0f), "afloat before the face, not inside it");
            Assert.That(IceDrift.Shown(p.clear), Is.GreaterThan(0.5f), "shown as it breaks off");
        }
        Assert.That(chunks, Is.EqualTo(IceBreaks.ChunkCount(bite)));
    }

    [Test]
    public void AChunkCarriedAnHourAlongAHeadlandSinksAsTheSeedsIceDoes()
    {
        const double hour = 3600.0;
        for (int k = 0; k < 400; k++)
        {
            float x = X + 37f * k;
            var bite = Bitten(x, 1000.0, 6f);
            var chunks = new List<IceDrift.Piece>();
            IceBreaks.Chunks(1, bite, IceWall.FaceZ(1, bite.x), chunks);
            foreach (var c in chunks)
            {
                float later = IceDrift.XAt(c.u, 1000.0 + hour);
                if (IceDrift.Clearance(1, later, c.z, c.size, null) >= 0f) continue;
                IceBreaks.Add(bite);
                var seen = IceBreaks.SeenNow(1, later, 2000f, 1000.0 + hour);
                var pieces = new List<IceDrift.Piece>();
                IceDrift.Near(1, new Vector2(later, c.z), 1000.0 + hour, 300f, null, pieces, seen);
                int made = 0;
                foreach (var p in pieces)
                {
                    if (p.column >= 0) continue;
                    made++;
                    float real = IceDrift.Clearance(1, p.x, p.z, p.size, null, seen.Dent(p.x));
                    Assert.That(IceDrift.Shown(p.clear), Is.EqualTo(IceDrift.Shown(real)), $"a chunk {real:0.0} m from the face an hour on is shown as the seed's ice there");
                }
                Assert.That(made, Is.GreaterThan(0), "the chunk is listed");
                return;
            }
        }
        Assert.Fail("no chunk drifted into a headland within an hour along 15 km of face");
    }

    [Test]
    public void EveryPeerMakesTheSameBiteFromTheSameStrike()
    {
        var a = Bitten(X + 3.3f, 1234.5);
        var b = Bitten(X + 3.3f, 1234.5);
        Assert.That(b, Is.EqualTo(a), "the bite whole");
        var ca = new List<IceDrift.Piece>();
        var cb = new List<IceDrift.Piece>();
        IceBreaks.Chunks(1, a, IceWall.FaceZ(1, a.x), ca);
        IceBreaks.Chunks(1, b, IceWall.FaceZ(1, b.x), cb);
        Assert.That(ca.Count, Is.GreaterThan(0), "the bite makes chunks");
        Assert.That(cb.Count, Is.EqualTo(ca.Count), "as many chunks");
        for (int i = 0; i < ca.Count; i++) Assert.That(cb[i], Is.EqualTo(ca[i]), $"chunk {i} whole");
    }

    [Test]
    public void EveryPeerShattersABergTheSameFromTheSameStrike()
    {
        var berg = Find(IceDrift.Kind.Berg, 500.0, out _);
        float x = IceDrift.XAt(berg.u, 500.0);
        var nearA = new List<IceDrift.Piece>();
        var nearB = new List<IceDrift.Piece>();
        IceDrift.Near(1, new Vector2(x, berg.z), 500.0, 200f, null, nearA);
        IceDrift.Near(1, new Vector2(x, berg.z), 500.0, 200f, null, nearB);
        Assert.That(IceBreaks.ShattersPiece(x, berg.z, 5f, 500.0, nearA, out var a), Is.True);
        Assert.That(IceBreaks.ShattersPiece(x, berg.z, 5f, 500.0, nearB, out var b), Is.True);
        Assert.That(b, Is.EqualTo(a), "the shattering whole");
        var fa = new List<IceDrift.Piece>();
        var fb = new List<IceDrift.Piece>();
        IceBreaks.Fragments(1, a, fa);
        IceBreaks.Fragments(1, b, fb);
        Assert.That(fa.Count, Is.GreaterThan(0), "the berg breaks into pieces");
        Assert.That(fb.Count, Is.EqualTo(fa.Count), "as many pieces");
        for (int i = 0; i < fa.Count; i++) Assert.That(fb[i], Is.EqualTo(fa[i]), $"piece {i} whole");
    }

    [Test]
    public void TheBrokenIceIsKeptInTheSave()
    {
        Assert.That(IceBreaks.Text(), Is.EqualTo(""));
        IceBreaks.Add(Bitten(X, 1000.25));
        var berg = Find(IceDrift.Kind.Berg, 500.0, out _);
        IceBreaks.Add(new IceBreaks.Shatter { piece = berg, at = 1001.5, id = 42 });
        string text = IceBreaks.Text();
        var bites = new List<IceBreaks.Bite>(IceBreaks.Bites);
        var shatters = new List<IceBreaks.Shatter>(IceBreaks.Shatters);
        IceBreaks.Clear();
        Assert.That(IceBreaks.Read(text), Is.True);
        Assert.That(IceBreaks.Text(), Is.EqualTo(text));
        Assert.That(IceBreaks.Bites[0].depth, Is.EqualTo(bites[0].depth));
        Assert.That(IceBreaks.Bites[0].at, Is.EqualTo(bites[0].at));
        Assert.That(IceBreaks.KeyOf(IceBreaks.Shatters[0].piece), Is.EqualTo(IceBreaks.KeyOf(shatters[0].piece)));
        Assert.That(IceBreaks.Shatters[0].piece.u, Is.EqualTo(berg.u));
        Assert.That(IceBreaks.Read("99;b,1,2,3,4,5"), Is.False, "a newer text is refused");
        Assert.That(IceBreaks.Read(""), Is.True);
        Assert.That(IceBreaks.Bites.Count, Is.EqualTo(0));
    }
}
