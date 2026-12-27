using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Home from afar as from near (457): its far shape made by HomeFar on home planted. How the two look beside each other is tools/ashore-bench/far-near.mjs's to say; here what it stands on: the ground's sums (GroundFar) are still Land.shader's, no point more, a low sun comes through its crowns and grass and through no trunk or roof, and a made island's turf is told from its rock.
[NonParallelizable]
public class HomeFarTests
{
    static IslandPlan plan;
    static ForestFar.Shape plain, own;

    [OneTimeSetUp]
    public void Made()
    {
        plan = IslandPlan.MakeHome(1, false, true);
        var seen = new IslandSeen(plan);
        var was = IslandFar.Own;
        bool fall = HomeFall.On;
        try
        {
            IslandFar.Own = null;
            plain = IslandFar.For(seen, 1);
            IslandFar.Own = HomeFar.OrTheDoors;
            HomeFall.On = false;
            own = IslandFar.For(seen, 1);
        }
        finally
        {
            (IslandFar.Own, HomeFall.On) = (was, fall);
        }
    }

    static string Shader(string path)
    {
        var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity/Assets/Boat/Scripts"))) at = at.Parent;
        return File.ReadAllText(Path.Combine(at.FullName, "unity/Assets/Boat/Scripts", path));
    }

    [Test]
    public void AnIslandWithoutADoorKeepsItsFarShape()
    {
        var seen = new IslandSeen(plan);
        Assert.That(DoorFar.Of(seen, plain), Is.Null);
        Assert.That(HomeFar.OrTheDoors(seen, plain), Is.Not.Null);
    }

    [Test]
    public void TheGroundsSumsAreStillTheShaders()
    {
        var layers = Shader("Look/Shaders/GroundLayers.hlsl");
        foreach (var line in new[]
        {
            "GroundNoise(local * 0.35) * 0.6 + GroundNoise(local * 1.7) * 0.4",
            "smoothstep(1.7, 3.6, height + (patchy - 0.5) * 2.2 + (rough - 0.5) * 0.8) * smoothstep(0.45, 0.62, upright)",
            "max(rockMark, (1.0 - smoothstep(0.42, 0.58, upright + (rough - 0.5) * 0.12)) * smoothstep(0.3, 1.2, height))",
            "saturate(m.r * 0.9 + crownShade * 2.6 + (m.b - 0.5) * 0.6 + (mid - 0.5) * 0.4 + (near - 0.5) * 0.35)",
            "0.9 * smoothstep(0.3, 0.9, m.g * 0.9 + (0.5 - m.b) * 0.5 + (mid - 0.5) * 0.7 + (near - 0.5) * 0.35 - l.lush * 0.6)",
            "smoothstep(0.86, 0.68, upright + (fine - 0.5) * 0.08 + (mid - 0.5) * 0.06)",
            "c *= (0.78 + 0.44 * l.tone) * (0.9 + 0.2 * rough)",
        }) StringAssert.Contains(line, layers, "GroundFar says this sum again: change it there too, then run tools/ashore-bench/far-near.mjs");
        var land = Shader("Land/Shaders/Land.shader");
        foreach (var line in new[]
        {
            "color = _Sand.rgb * (0.86 + 0.24 * rough)",
            "color = lerp(color, _Earth.rgb * (0.8 + 0.3 * rough), highUp)",
            "smoothstep(0.58, 0.72, Noise(q * 0.16)) * 0.55 * (1.0 - layer.dry) * (1.0 - layer.earth)",
            "color = lerp(color, _Rock.rgb * (0.7 + 0.6 * rough), bare)",
            "static const float MeadowLets = 0.5",
        }) StringAssert.Contains(line, land, "GroundFar or FarIsland.shader says this again: change it there too, then run tools/ashore-bench/far-near.mjs");
        StringAssert.Contains("GrassLets = 0.5", Shader("Far/Shaders/FarIsland.shader"));
    }

    [Test]
    public void NoPointAndNoTriangleMore()
    {
        Assert.AreEqual(plain.verts.Length, own.verts.Length);
        Assert.AreEqual(plain.tris.Length, own.tris.Length);
        var packed = own.Packed();
        Assert.AreEqual(packed.verts.Length, packed.lets.Length);
    }

    [Test]
    public void ALowSunComesThroughEveryCrownAndNoTrunkOrRoof()
    {
        int grid = own.n * own.n, crowns = 0;
        for (int k = 0; k < own.crownOf.Length; k++)
        {
            bool crown = own.crownOf[k] >= 0;
            if (crown) crowns++;
            Assert.AreEqual(crown ? HomeFar.CrownLets : 0f, own.lets[grid + k].x);
        }
        Assert.Greater(crowns, 50000);
        Assert.Less(crowns, own.crownOf.Length);
    }

    [Test]
    public void AndThroughTheGrassOfTheSlopesAndNoSand()
    {
        float grassy = 0f;
        int inland = 0;
        for (int k = 0; k < own.n * own.n; k++)
        {
            float lets = own.lets[k].x;
            Assert.IsTrue(lets >= 0f && lets < 1.0001f, $"{lets}");
            if (own.ground[k] < HomeFar.SandTo) Assert.AreEqual(0f, lets);
            if (own.ground[k] <= 30f) continue;
            inland++;
            grassy += lets;
        }
        TestContext.Out?.WriteLine($"over 30 m {grassy / inland:0.00} of the ground is grass");
        Assert.Greater(grassy / inland, 0.1f);
    }

    [Test]
    public void ItsColoursAreTheIslandsOwn()
    {
        for (int k = 0; k < own.colors.Length; k++) if (!own.colors[k].Equals(HomeFar.White)) Assert.AreEqual(plain.colors[k], own.colors[k]);
    }

    [Test]
    public void TheTreesStandOnTheGroundAsTheyWere()
    {
        for (int k = 0; k < own.verts.Length; k++) Assert.AreEqual(plain.verts[k].y, own.verts[k].y, 1e-3f);
        Assert.AreEqual(own.verts.Max(v => v.y), own.highest, 1e-3f);
    }

    [Test]
    public void BeforeItsWoodsAreKnownTheBareHillIsLeftAsItIs()
    {
        var bare = IslandFar.Make(new IslandSeen(plan), new List<IslandSeen.Palm>(), 1);
        Assert.AreSame(bare, HomeFar.Of(new IslandSeen(plan), bare));
        Assert.IsNull(bare.lets);
    }

    [Test]
    public void TheFallHangsWhiteOnItsStep()
    {
        var falls = plan.Grown.falls;
        var lip = falls.at[plan.Grown.fallsLip] - plan.centre;
        var white = Enumerable.Range(0, own.verts.Length).Where(k => own.colors[k].Equals(HomeFar.White)).ToList();
        Assert.That(white.Count, Is.InRange(2, 12));
        foreach (int k in white) Assert.Less((new Vector2(own.verts[k].x, own.verts[k].z) - lip).magnitude, 40f);
        Assert.Greater(white.Max(k => own.verts[k].y) - white.Min(k => own.verts[k].y), 20f, "from the lip to the pool");
    }
}
