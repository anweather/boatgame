// The ice cave (#1761): a mouth some 8 to 12 m wide, 60 to 120 m of water a raft can row all the way, a bend that shuts the mouth out, ice between it and the crevasse beside; its light daylight alone, less and less from the mouth to the bend, none under a black sky; the milky water sharp at its line and in the cave; the wall outside the game's own.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IceCaveTests
{
    static readonly Lazy<IceCave> cave = new(() => new IceCave(new IceFront(1)));
    static readonly Lazy<(List<Vector3> at, List<Vector3> ways, List<int> tris)> cut = new(() => IceTold.Cut(cave.Value, 0.9f));
    static readonly Lazy<CaveLight> lit = new(() => new CaveLight(cave.Value, cut.Value.at, cut.Value.ways, cut.Value.tris, IceTold.Lights));

    static float FreeAcross(float s)
    {
        Vector2 on = cave.Value.On(s), way = (cave.Value.On(s + 0.5f) - cave.Value.On(s - 0.5f)).normalized, side = new(-way.y, way.x);
        float Free(float sign)
        {
            float r = 0f;
            while (r < 20f && !cave.Value.Solid(new Vector3(on.x + side.x * r * sign, 0.3f, on.y + side.y * r * sign))) r += 0.1f;
            return r;
        }
        return Free(1f) + Free(-1f);
    }

    [Test]
    public void TheMouthIsEightToTwelveMetresWideAndTheCaveSixtyToAHundredAndTwentyLong()
    {
        Assert.That(FreeAcross(5f), Is.InRange(8f, 12f));
        Assert.That(cave.Value.Long, Is.InRange(60f, 120f));
        Assert.Greater(FreeAcross(80f), 14f);
    }

    [Test]
    public void ARaftRowsAllTheWayWithWaterUnderItAndHeadroomOverIt()
    {
        for (float s = -10f; s < cave.Value.Long - 12f; s += 1f)
        {
            Assert.Greater(FreeAcross(s), 4.5f, $"{s} m in");
            var on = cave.Value.On(s);
            for (float y = -2.5f; y < 2.6f; y += 0.3f) Assert.IsFalse(cave.Value.Solid(new Vector3(on.x, y, on.y)), $"{s} m in, {y} m up");
        }
    }

    [Test]
    public void FromTheInnermostRoomTheMouthIsNotSeen()
    {
        Vector2 room = cave.Value.On(80f), mouth = cave.Value.On(0f);
        for (float aside = -4f; aside <= 4f; aside += 1f)
            Assert.IsTrue(Enumerable.Range(1, 200).Any(k => cave.Value.Solid(new Vector3(Mathf.Lerp(room.x, mouth.x + aside, k / 200f), 1.8f, Mathf.Lerp(room.y, mouth.y, k / 200f)))));
    }

    [Test]
    public void IceStandsBetweenTheCaveAndTheCrevasseBesideIt()
    {
        for (float s = 20f; s < cave.Value.Long; s += 2f)
        {
            var on = cave.Value.On(s);
            for (float y = 0.5f; y < cave.Value.RoofAt(s) * 0.7f; y += 1f)
            {
                float x = on.x, stone = 0f;
                while (x > -44f && !cave.Value.Solid(new Vector3(x, y, on.y))) x -= 0.1f;
                while (x > -44f && cave.Value.Solid(new Vector3(x, y, on.y))) { x -= 0.1f; stone += 0.1f; }
                Assert.Greater(stone, 1.2f, $"{s} m in, {y} m up");
            }
        }
    }

    float OnTheWater(float s)
    {
        var on = cave.Value.On(s);
        int k = Enumerable.Range(0, lit.Value.water.Count).OrderBy(w => (lit.Value.water[w] - on).sqrMagnitude).First();
        return lit.Value.falls[0][cut.Value.at.Count + k].y;
    }

    [Test]
    public void TheLightFallsOffFromTheMouthToTheBend()
    {
        float[] told = { OnTheWater(-6f), OnTheWater(4f), OnTheWater(14f), OnTheWater(26f) };
        for (int k = 1; k < told.Length; k++) Assert.Less(told[k], told[k - 1] * 0.75f);
        Assert.Greater(told[^1], 0f);
    }

    [Test]
    public void DeepInTheIceTheLightIsBlueAndUnderABlackSkyThereIsNone()
    {
        var deep = Enumerable.Range(0, cut.Value.at.Count).Where(v => cave.Value.Inward(cut.Value.at[v]) > 40f && cut.Value.at[v].y > 0.5f && cave.Value.Hollow(cut.Value.at[v]) > -1f).ToArray();
        var sum = deep.Aggregate(Vector3.zero, (a, v) => a + lit.Value.through[0][v]);
        Assert.Greater(sum.z, sum.y);
        Assert.Greater(sum.y, 4f * sum.x);
        var night = new CaveLight(cave.Value, cut.Value.at, cut.Value.ways, cut.Value.tris, new[] { new Daylight { sunWay = Vector3.up } });
        Assert.IsTrue(night.falls[0].Concat(night.through[0]).All(c => c == Vector3.zero));
    }

    [Test]
    public void TheMilkyWaterRunsFromTheMouthToALineWellOffTheWallThatWanders()
    {
        var silt = new Silt(1);
        for (float z = -30f; z > -600f; z -= 10f) Assert.Greater(silt.At(new Vector2(-250f * z * z / (900f * 900f), z)).inside, 0f, $"{-z} m off");
        var line = Enumerable.Range(-10, 21).Select(k => silt.LineAhead(k * 15f).y).ToArray();
        Assert.That(-line[10], Is.InRange(600f, 1000f));
        Assert.Greater(Enumerable.Range(1, line.Length - 1).Max(k => Mathf.Abs(line[k] - line[k - 1])), 8f);
        Assert.Less(silt.At(new Vector2(0f, -1100f)).inside, 0f);
    }

    [Test]
    public void WhereTheWornIceEndsItIsTheGamesWallToTheHairAndAllOfItIsReplacedByWhatIsCut()
    {
        for (float y = -2f; y < 24f; y += 0.5f)
            foreach (float x in new[] { IceCave.WornWest, IceCave.WornEast })
                for (float z = -14f; z < 4f; z += 1f) Assert.AreEqual(0f, cave.Value.Worn(new Vector3(x, y, z)));
        for (float x = IceCave.WornWest; x <= IceCave.WornEast; x += 0.5f)
            for (float z = -14f; z < 4f; z += 1f) Assert.AreEqual(0f, cave.Value.Worn(new Vector3(x, cave.Value.front.Top(x, IceCave.WornRows), z)));
    }

    static float FrontAt(float x, float y)
    {
        float z = -24f;
        while (z < 20f && !cave.Value.Solid(new Vector3(x, y, z))) z += 0.1f;
        return z;
    }

    [Test]
    public void AnUnevenBrowHangsOverTheMouthTheFootIsUndercutAndNoLedgeLiesBeforeIt()
    {
        var brows = Enumerable.Range(-8, 17).Select(x => cave.Value.Brow(x)).ToArray();
        Assert.Greater(brows.Max() - brows.Min(), 1.5f);
        for (float x = -7f; x <= 7f; x += 1f) Assert.Less(FrontAt(x, cave.Value.Brow(x) + 0.6f), FrontAt(x, 6f) - 1.5f, $"the brow at {x}");
        foreach (float x in new[] { -9.5f, -8.5f, 8.5f, 9.5f }) Assert.Greater(FrontAt(x, 0.5f), FrontAt(x, 4f) + 0.5f, $"the foot at {x}");
        for (float x = -8f; x <= 8f; x += 1f) Assert.Greater(FrontAt(x, 0.2f), -7f, $"a ledge at {x}");
        Assert.That(cave.Value.Icicles(), Has.Count.InRange(8, 40));
        foreach (var (root, _, tall) in cave.Value.Icicles()) Assert.IsTrue(cave.Value.Solid(root) && root.y - tall > 3f, $"{root}");
    }

    [Test]
    public void AwayFromTheMouthTheWallIsTheGamesOwnAndTheSameSeedCutsTheSameCave()
    {
        var front = cave.Value.front;
        for (float x = -90f; x <= 90f; x += 7.5f)
            Assert.AreEqual(IceWall.FaceZ(1, front.worldX + x) - front.worldZ, front.Line(x), 1e-3f);
        for (int c = -12; c <= 14; c++)
        {
            var (outward, up, _, _) = front.Column(c * IceStrip.FineStep);
            for (int row = 1; row < 9; row++) Assert.AreEqual(front.Line(c * IceStrip.FineStep) - outward[row], front.Face(c * IceStrip.FineStep, up[row]), 0.02f, $"column {c}, row {row}");
        }
        var again = new IceCave(new IceFront(1));
        for (float s = 0f; s < 90f; s += 7f) Assert.AreEqual(cave.Value.Off(new Vector3(4f, 2f, s)), again.Off(new Vector3(4f, 2f, s)));
    }
}
