// The drifting ice, the brash and the calving before the ice wall (W05, W06): the ice the seed's, the same each call and each time round, none far out and thicker toward the wall, drifting slowly west on the world's clock, kept clear of the face; each calving warned of by cracks that come faster and by trickles before the slab falls, at times from the seed and the clock, now and then along any stretch, its wave bigger for a bigger slab.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class IceDriftTests
{
    static int Count(float off, double world, IceDrift.Kind? kind = null)
    {
        var list = new List<IceDrift.Piece>();
        IceDrift.Near(1, new Vector2(5000f, IceWall.Line - off), world, 1000f, null, list);
        int n = 0;
        foreach (var p in list) if (kind == null || p.kind == kind) n++;
        return n;
    }

    [Test]
    public void NoneFarOutAndThickerTowardTheWall()
    {
        Assert.That(Count(IceDrift.FirstFrom + 1500f, 100.0), Is.EqualTo(0));
        int at10 = Count(10000f, 100.0), at2 = Count(2000f, 100.0), at05 = Count(600f, 100.0);
        Assert.That(at10, Is.GreaterThan(0));
        Assert.That(at2, Is.GreaterThan(4 * at10));
        Assert.That(at05, Is.GreaterThanOrEqualTo(at2 * 8 / 10));
        Assert.That(Count(10000f, 100.0, IceDrift.Kind.Growler), Is.LessThan(Count(2000f, 100.0, IceDrift.Kind.Growler)));
    }

    [Test]
    public void TheSameEachCallAndDriftingSlowlyWest()
    {
        var a = new List<IceDrift.Piece>();
        var b = new List<IceDrift.Piece>();
        var at = new Vector2(-34000f, IceWall.Line - 1500f);
        IceDrift.Near(1, at, 500.0, 2000f, null, a);
        IceDrift.Near(1, at, 500.0, 2000f, null, b);
        Assert.That(a.Count, Is.EqualTo(b.Count));
        Assert.That(a.Count, Is.GreaterThan(20));
        for (int i = 0; i < a.Count; i++) Assert.That(a[i].x, Is.EqualTo(b[i].x));
        var p = a[0];
        float later = IceDrift.XAt(p.u, 600.0);
        Assert.That(World.Toward(p.x, later), Is.EqualTo(-IceDrift.Speed * 100f).Within(0.05f));
        Assert.That(IceDrift.XAt(p.u, 500.0 + World.Around / IceDrift.Speed), Is.EqualTo(p.x).Within(0.5f));
    }

    [Test]
    public void PiecesNeverOverlapAndKeepClearOfTheFace()
    {
        var list = new List<IceDrift.Piece>();
        IceDrift.Near(1, new Vector2(1000f, IceWall.Line - 300f), 3000.0, 1500f, null, list);
        Assert.That(list.Count, Is.GreaterThan(50));
        for (int i = 0; i < list.Count; i++)
            for (int j = i + 1; j < list.Count; j++)
            {
                float d = World.Distance(new Vector2(list[i].x, list[i].z), new Vector2(list[j].x, list[j].z));
                Assert.That(d, Is.GreaterThan(0.5f * (list[i].size + list[j].size)));
            }
        foreach (var p in list)
        {
            float face = IceWall.FaceZ(1, p.x);
            if (IceDrift.Shown(p.clear) > 0f) Assert.That(face - p.z, Is.GreaterThan(IceDrift.Clear + 0.5f * p.size - 0.01f));
        }
        Assert.That(IceDrift.Shown(IceDrift.Clear - 1f), Is.EqualTo(0f));
        Assert.That(IceDrift.Shown(IceDrift.Clear + IceDrift.ClearFade + 1f), Is.EqualTo(1f));
    }

    [Test]
    public void ShapesAreClosedAboveTheWaterAndAsBigAsTheirPiece()
    {
        var list = new List<IceDrift.Piece>();
        IceDrift.Near(1, new Vector2(1000f, IceWall.Line - 800f), 0.0, 3000f, null, list);
        var seen = new HashSet<IceDrift.Kind>();
        foreach (var p in list)
        {
            seen.Add(p.kind);
            var points = new List<Vector3>();
            var tris = new List<int>();
            IceDrift.Shape(1, p, points, tris);
            Assert.That(points.Count, Is.EqualTo(IceDrift.VerticesOf(p)));
            float top = float.MinValue, wide = 0f;
            foreach (var q in points)
            {
                top = Mathf.Max(top, q.y);
                wide = Mathf.Max(wide, new Vector2(q.x, q.z).magnitude);
            }
            Assert.That(top, Is.InRange(p.top * 0.7f, p.top * 1.3f + 0.2f));
            Assert.That(wide, Is.InRange(0.25f * p.size, 0.75f * p.size));
            foreach (int t in tris) Assert.That(t, Is.InRange(0, points.Count - 1));
        }
        Assert.That(seen.Count, Is.EqualTo(5));
    }

    [Test]
    public void ACalvingIsWarnedOfByCracksComingFasterThenTrickles()
    {
        var list = new List<IceCalving.Calving>();
        IceCalving.Near(1, 0f, 1000f, 0.0, 6.0 * 3600.0, list);
        Assert.That(list.Count, Is.GreaterThan(5));
        var c = list[0];
        var cracks = new List<double>();
        IceCalving.Cracks(1, c, cracks);
        Assert.That(cracks.Count, Is.GreaterThanOrEqualTo(9));
        Assert.That(cracks[0], Is.InRange(c.at - IceCalving.CracksFor - 0.01, c.at - IceCalving.CracksFor + 15.0));
        for (int j = 1; j < cracks.Count; j++) Assert.That(cracks[j], Is.GreaterThan(cracks[j - 1]));
        Assert.That(cracks[1] - cracks[0], Is.GreaterThan(cracks[cracks.Count - 1] - cracks[cracks.Count - 2]));
        Assert.That(cracks[cracks.Count - 1], Is.LessThan(c.at));
        var trickles = new List<double>();
        IceCalving.Trickles(1, c, trickles);
        Assert.That(trickles.Count, Is.GreaterThan(5));
        Assert.That(trickles[0], Is.EqualTo(c.at - IceCalving.TricklesFor).Within(1e-6));
        Assert.That(IceCalving.StageAt(c, c.at - 100.0, 6f), Is.EqualTo(IceCalving.Stage.Quiet));
        Assert.That(IceCalving.StageAt(c, c.at - 60.0, 6f), Is.EqualTo(IceCalving.Stage.Cracking));
        Assert.That(IceCalving.StageAt(c, c.at - 10.0, 6f), Is.EqualTo(IceCalving.Stage.Trickling));
        Assert.That(IceCalving.StageAt(c, c.at + 3.0, 6f), Is.EqualTo(IceCalving.Stage.Falling));
        Assert.That(IceCalving.StageAt(c, c.at + 20.0, 6f), Is.EqualTo(IceCalving.Stage.Fallen));
        Assert.That(IceCalving.CrackOpen(c, c.at - 80.0), Is.LessThan(IceCalving.CrackOpen(c, c.at - 5.0)));
    }

    [Test]
    public void CalvingsAreTheSeedsNowAndThenAlongAnyStretch()
    {
        var a = new List<IceCalving.Calving>();
        var b = new List<IceCalving.Calving>();
        IceCalving.Near(1, 12000f, 1000f, 0.0, 10.0 * 3600.0, a);
        IceCalving.Near(1, 12000f, 1000f, 0.0, 10.0 * 3600.0, b);
        Assert.That(a.Count, Is.EqualTo(b.Count));
        for (int i = 0; i < a.Count; i++) Assert.That(a[i].at, Is.EqualTo(b[i].at));
        float perHour = a.Count / 10f;
        Assert.That(perHour, Is.InRange(3f, 12f));
        for (int i = 1; i < a.Count; i++) Assert.That(a[i].at, Is.GreaterThanOrEqualTo(a[i - 1].at));
        foreach (var c in a)
        {
            Assert.That(c.width, Is.InRange(12f, 50f));
            Assert.That(Mathf.Abs(c.x - 12000f), Is.LessThanOrEqualTo(1000f));
        }
        var other = new List<IceCalving.Calving>();
        IceCalving.Near(2, 12000f, 1000f, 0.0, 10.0 * 3600.0, other);
        Assert.That(other.Count == a.Count && other[0].at == a[0].at, Is.False);
    }

    [Test]
    public void ABiggerSlabThrowsABiggerWave()
    {
        Assert.That(IceCalving.WaveOf(12f, 30f, 4f), Is.EqualTo(IceCalving.LeastWave).Within(0.2f));
        Assert.That(IceCalving.WaveOf(30f, 80f, 8f), Is.GreaterThan(IceCalving.WaveOf(15f, 40f, 5f)));
        Assert.That(IceCalving.WaveOf(50f, 200f, 14f), Is.EqualTo(IceCalving.MostWave));
        Assert.That(IceCalving.FallsFor(150f), Is.InRange(6f, 8f));
    }

    [Test]
    public void TheBrashIsPackedAtTheFootAndThinsOffItAlongTheFacesLine()
    {
        Assert.That(IceBrash.Cover(10f), Is.GreaterThan(0.4f));
        Assert.That(IceBrash.Cover(300f), Is.LessThan(IceBrash.Cover(100f)));
        Assert.That(IceBrash.Cover(100f), Is.LessThan(IceBrash.Cover(10f)));
        Assert.That(IceBrash.Cover(IceBrash.Out + 1f), Is.EqualTo(0f));
        var points = new List<Vector3>();
        var uv = new List<Vector2>();
        var tris = new List<int>();
        IceBrash.Band(1, 5000f, points, uv, tris);
        Assert.That(points.Count, Is.EqualTo(IceBrash.Columns * IceBrash.Rows.Length));
        for (int i = 0; i < points.Count; i++)
        {
            float off = IceWall.FaceZ(1, points[i].x) - points[i].z;
            Assert.That(off, Is.EqualTo(uv[i].x).Within(0.01f));
            Assert.That(off, Is.InRange(IceBrash.Off - 0.01f, IceBrash.Off + IceBrash.Out + 0.01f));
        }
        Assert.That(Mathf.Abs(points[0].x + IceBrash.Reach - 5000f), Is.LessThan(IceBrash.Each));
        foreach (int t in tris) Assert.That(t, Is.InRange(0, points.Count - 1));
    }

    [Test]
    public void TheSlabLeansOutBreaksAndItsBlocksFallInAndFloat()
    {
        var list = new List<IceCalving.Calving>();
        IceCalving.Near(1, 12000f, 3000f, 0.0, 40000.0, list);
        var c = list[0];
        var blocks = new List<IceCalving.Block>();
        IceCalving.Blocks(1, c, c.x - 20f, c.x + 20f, 10f, 70f, 12f, blocks);
        Assert.That(blocks.Count, Is.InRange(4, 9));
        float area = 0f;
        foreach (var b in blocks) area += (b.x1 - b.x0) * (b.y1 - b.y0);
        Assert.That(area, Is.EqualTo(40f * 60f).Within(0.5f));
        for (int i = 0; i < blocks.Count; i++)
        {
            var b = blocks[i];
            var leaning = IceCalving.PoseOf(1, c, i, b, 10f, IceCalving.Tips);
            if (b.middle.y > 20f) Assert.That(leaning.at.z, Is.LessThan(b.middle.z - 3f));
            float entry = IceCalving.EntryOf(1, c, i, b, 10f);
            Assert.That(entry, Is.InRange(IceCalving.Tips, 8f));
            var afloat = IceCalving.PoseOf(1, c, i, b, 10f, entry + 40f);
            Assert.That(afloat.wet, Is.True);
            Assert.That(10f + afloat.at.y, Is.InRange(-0.5f, 4f));
            Assert.That(afloat.at.z, Is.LessThan(-5f));
        }
    }

    [Test]
    public void ASolidsSidesGoStraightDownFromItsWaterlineSoAHullMeetsAWallNotARamp()
    {
        var list = new List<IceDrift.Piece>();
        IceDrift.Near(1, new Vector2(0f, IceWall.Line - 600f), 2400.0, 400f, null, list);
        int seen = 0;
        foreach (var p in list)
        {
            if (p.kind != IceDrift.Kind.Floe || p.size < 6f) continue;
            var points = new List<Vector3>();
            var triangles = new List<int>();
            IceDrift.Shape(1, p, points, triangles);
            float waterline = 0f, under = 0f;
            foreach (var q in points) if (q.y >= -0.15f) waterline = Mathf.Max(waterline, Mathf.Sqrt(q.x * q.x + q.z * q.z));
            IceDrift.Walled(points);
            foreach (var q in points) if (q.y < -0.15f) under = Mathf.Max(under, Mathf.Sqrt(q.x * q.x + q.z * q.z));
            Assert.That(under, Is.LessThanOrEqualTo(waterline + 1e-3f));
            Assert.That(under, Is.GreaterThan(0.85f * waterline));
            foreach (var q in points)
            {
                if (q.y > 0.05f) continue;
                float angle = Mathf.Atan2(q.z, q.x), r = Mathf.Sqrt(q.x * q.x + q.z * q.z), above = 0f;
                foreach (var w in points)
                    if (w.y >= -0.15f && Mathf.Abs(Mathf.DeltaAngle(angle * Mathf.Rad2Deg, Mathf.Atan2(w.z, w.x) * Mathf.Rad2Deg)) < 360f / IceDrift.WallBins * 0.5f)
                        above = Mathf.Max(above, Mathf.Sqrt(w.x * w.x + w.z * w.z));
                Assert.That(r, Is.GreaterThanOrEqualTo(above - 1e-3f));
            }
            seen++;
        }
        Assert.That(seen, Is.GreaterThan(0));
    }
}
