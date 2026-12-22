using NUnit.Framework;
using UnityEngine;

// A boat's stand-ins (F48, BoatLevels): the lines run whole, plain, block outward and come back from their LODGroup shares at any view and LoD bias (while under the most share a group may ask); the ship's plain (her hull, rig and three sails) is at most 3,000 triangles and her block at most 200, furled or under sail; the block's hull is shut and turned out, holding about her own hull's room; every face of both is turned out; the block stands as tall as her masts.
public class BoatLevelsTests
{
    static readonly BoatLevels.Paints Paints = new BoatLevels.Paints { hull = 1, wet = 2, deck = 3, waterline = ShipPlan.Waterline };

    static BoatLevels.Shape Ship(bool plain, bool furled)
    {
        var s = new BoatLevels.Shape();
        BoatLevels.ShipHull(s, plain, Paints);
        BoatLevels.ShipRig(s, plain, l => (int)l + 4, m => furled);
        if (!furled)
            foreach (var m in ShipPlan.Masts)
            {
                var foot = new Vector3(0f, 2f, m.z);
                BoatLevels.Sail(s, foot + new Vector3(-6f, 0f, 0f), foot + new Vector3(6f, 0f, 0f), foot + new Vector3(-6f, 12f, 0f), foot + new Vector3(6f, 12f, 0f), new Vector3(0f, 0f, 1f), Vector3.up, 9, plain);
            }
        return s;
    }

    [Test]
    public void TheLinesRunOutwardAndComeBackFromTheirShares()
    {
        Assert.That(BoatLevels.WholeTo, Is.LessThan(BoatLevels.PlainTo));
        Assert.That(BoatLevels.PlainTo, Is.LessThan(BoatLevels.BlockTo));
        foreach (float fov in new[] { 2f, 40f, 60f })
            foreach (float bias in new[] { 1f, 2f })
                foreach (float metres in new[] { BoatLevels.WholeTo, BoatLevels.PlainTo, BoatLevels.BlockTo })
                {
                    float share = BoatLevels.Share(30f, metres, fov, bias);
                    if (share >= BoatLevels.MostShare) continue;
                    Assert.That(BoatLevels.Metres(30f, share, fov, bias), Is.EqualTo(metres).Within(metres * 1e-3f), $"{metres} m at {fov} degrees, bias {bias}");
                }
    }

    [Test]
    public void TheShipsPlainAndBlockKeepTheirBudgets()
    {
        foreach (bool furled in new[] { true, false })
        {
            Assert.That(Ship(true, furled).Triangles, Is.LessThanOrEqualTo(BoatLevels.PlainMost), furled ? "furled" : "under sail");
            Assert.That(Ship(false, furled).Triangles, Is.LessThanOrEqualTo(BoatLevels.BlockMost), furled ? "furled" : "under sail");
            Assert.That(Ship(true, furled).Triangles, Is.GreaterThan(Ship(false, furled).Triangles));
        }
    }

    [Test]
    public void EveryFaceIsTurnedOut()
    {
        foreach (bool plain in new[] { true, false })
        {
            var s = Ship(plain, true);
            int inward = 0;
            for (int t = 0; t < s.triangles.Count; t += 3)
            {
                Vector3 a = s.vertices[s.triangles[t]], b = s.vertices[s.triangles[t + 1]], c = s.vertices[s.triangles[t + 2]];
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), s.normals[s.triangles[t]]) < 0f) inward++;
            }
            Assert.That(inward, Is.Zero, plain ? "plain" : "block");
        }
    }

    [Test]
    public void TheBlocksHullIsShutAndHoldsAboutHerRoom()
    {
        var s = new BoatLevels.Shape();
        BoatLevels.ShipHull(s, false, Paints);
        double volume = 0.0;
        for (int t = 0; t < s.triangles.Count; t += 3)
        {
            Vector3 a = s.vertices[s.triangles[t]], b = s.vertices[s.triangles[t + 1]], c = s.vertices[s.triangles[t + 2]];
            volume += Vector3.Dot(a, Vector3.Cross(b, c)) / 6.0;
        }
        var d = BoatDesign.Ship;
        Assert.That(volume, Is.GreaterThan(d.length * d.beam * d.depth * 0.3), "turned out and shut: her room in cubic metres");
        Assert.That(volume, Is.LessThan(d.length * d.beam * (d.depth + 4f)), "no more than a box round her and her castles");
    }

    [Test]
    public void TheBlockStandsAsTallAsHerMasts()
    {
        float top = float.MinValue, masts = float.MinValue;
        foreach (var v in Ship(false, true).vertices) top = Mathf.Max(top, v.y);
        foreach (var p in ShipParts.All)
            if (p.kind == BuiltParts.Kind.Mast)
                foreach (var c in p.Corners()) masts = Mathf.Max(masts, c.y);
        Assert.That(top, Is.EqualTo(masts).Within(0.5f));
    }
}
