// The shape of the storm that ruins the village (#1648, StormShape): its parts in order and no longer in all than the five minutes it may grow by; a wall, a rise, pushes with a lull between, a still eye, a wall as hard from the other side, a shorter second height and a tail whose rain outlives its wind; nothing jumps; the roar is heard before every rise of the wind and the light grows before the eye; every length is a setting of the pace, kept in the storm's text; and laid on the weather: where its wall stands, the wind turned round, the eye open over a still village, each place at its own hour.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class StormShapeTests
{
    static StormShape Usual => StormShape.Default;

    static PaceSettings Begun => RuiningStorm.Begin(PaceSettings.Default, 5000.0);

    static RuiningStorm.Now At(float since, PaceSettings pace, int seed = 1) => RuiningStorm.At(seed, pace.Weather(RuiningStorm.OverheadAt(pace) + since), pace, RuiningStorm.Village(seed));

    [Test]
    public void ItsPartsComeInOrderInFiveMinutesMoreAtMost()
    {
        var s = Usual;
        Assert.AreEqual(s, RuiningStorm.ShapeOf(PaceSettings.Default));
        var parts = new List<StormPart>();
        for (float t = -60f; t < s.Over + 60f; t += 1f)
            if (parts.Count == 0 || parts[^1] != s.PartAt(t)) parts.Add(s.PartAt(t));
        CollectionAssert.AreEqual(System.Enum.GetValues(typeof(StormPart)), parts);
        float before = 2f * Storms.Radius(RuiningStorm.Size) / RuiningStorm.Speed;
        Assert.LessOrEqual(s.Over, before + 300f);
        Assert.AreEqual(180f, s.eye);
        Assert.Less(s.second, s.rise + s.height);
        Assert.That(s.pushes, Is.InRange(2, 3));
        Assert.AreEqual(Storms.Radius(RuiningStorm.Size), s.Middle * RuiningStorm.Speed, 1f, "its wall is the disc's own edge and its eye the disc's middle");
    }

    static int Tops(StormShape s, float from, float to)
    {
        int tops = 0;
        bool up = false;
        for (float t = from; t <= to; t += 1f)
        {
            float blow = s.Blow(t);
            if (!up && blow > 0.95f) tops++;
            up = up ? blow > 0.8f : blow > 0.95f;
        }
        return tops;
    }

    [Test]
    public void TheWindHasAWallPushesAStillEyeAWallAsHardAndATail()
    {
        var s = Usual;
        Assert.AreEqual(0f, s.Blow(-StormShape.Edge));
        Assert.GreaterOrEqual(s.Blow(StormShape.Edge * 0.5f), s.wall);
        Assert.AreEqual(1f, s.Blow(s.rise), 0.01f);
        Assert.AreEqual(s.pushes, Tops(s, s.rise * 0.5f, s.EyeFrom));
        Assert.AreEqual(s.pushesAfter, Tops(s, s.EyeTo, s.Over));
        for (float t = s.EyeFrom; t <= s.EyeTo; t += 1f) Assert.AreEqual(0f, s.Blow(t));
        float Steepest(float from, float to) => Enumerable.Range(0, (int)(to - from)).Max(k => s.Blow(from + k + 1f) - s.Blow(from + k));
        Assert.GreaterOrEqual(Steepest(s.EyeTo, s.EyeTo + 60f), Steepest(-30f, 30f), "the second wall as hard as the first");
        for (float t = s.SecondTo; t < s.Over; t += 1f)
        {
            Assert.LessOrEqual(s.Blow(t + 1f), s.Blow(t) + 1e-6f, "the tail only eases");
            if (t > s.SecondTo + 30f) Assert.GreaterOrEqual(s.Rain(t) + 1e-4f, s.Blow(t) * 0.99f);
        }
        Assert.Greater(s.Rain(s.SecondTo + s.tail * StormShape.WindDiesAt), 0.3f, "rain after the wind has died");
        Assert.AreEqual(0f, s.Rain(s.Over), 1e-4f);
        for (float t = -100f; t < s.Over + 50f; t += 0.5f)
            foreach (var f in new System.Func<float, float>[] { s.Blow, s.Rain, s.Open, s.Holds, s.Roar }) Assert.Less(Mathf.Abs(f(t + 0.5f) - f(t)), 0.04f, $"{t}");
    }

    [Test]
    public void EverySignComesBeforeWhatItWarnsOf()
    {
        var s = Usual;
        foreach (float strikes in new[] { 0f, s.EyeTo + StormShape.Edge * 0.5f })
        {
            Assert.Greater(s.Roar(strikes - 40f), 0.05f, "a wall is heard");
            Assert.Less(s.Blow(strikes - 40f), 0.02f, "before it is felt");
            for (float t = strikes - 40f; t < strikes - 5f; t += 5f) Assert.Greater(s.Roar(t + 5f), s.Roar(t), "and louder as it comes");
        }
        for (float t = s.rise; t < s.SecondTo; t += 1f)
            if ((t < s.EyeTo || t > s.EyeTo + StormShape.Edge) && s.Blow(t) < 0.9f && s.Blow(t + 10f) > s.Blow(t) + 0.02f) Assert.Greater(s.Roar(t), s.Blow(t) + 0.01f, $"a push coming at {t} s is heard ten seconds before");
        Assert.Greater(s.Open(s.EyeFrom - StormShape.Edge), 0.05f, "it grows light before the wind drops");
        Assert.Less(s.Open(s.EyeTo - 5f), 0.98f, "the ring's edge is overhead before the wind is back");
        var pace = Begun;
        var village = RuiningStorm.Village(1);
        Assert.Greater(RuiningStorm.WallAt(village, At(-420f, pace)).seen, 0.3f);
        Assert.AreEqual(1f, RuiningStorm.WallAt(village, At(-300f, pace)).seen, 0.01f, "the whole wall five minutes off");
    }

    [Test]
    public void TheWallStandsWhereItsWindIsAboutToStrike()
    {
        var pace = Begun;
        var village = RuiningStorm.Village(1);
        for (float t = -540f; t < 0f; t += 60f)
        {
            var wall = RuiningStorm.WallAt(village, At(t, pace));
            Assert.IsTrue(wall.on);
            Assert.AreEqual(-t, wall.strikesIn, 1f);
            Assert.AreEqual(-t * RuiningStorm.Speed, (wall.at - village).magnitude, 10f);
            Assert.Greater(Vector2.Dot(village - wall.at, RuiningStorm.Way(1)), 0f, "over the sea");
        }
        Assert.IsFalse(RuiningStorm.WallAt(village, RuiningStorm.At(1, 0.0, PaceSettings.Default, village)).on);
    }

    [Test]
    public void TheVillageHasAStillOpenEyeAndTheWindBackFromTheLand([Values(1, 2, 3)] int seed)
    {
        var pace = Begun;
        var village = RuiningStorm.Village(seed);
        var way = RuiningStorm.Way(seed);
        var s = Usual;
        var systems = new WeatherCells.Systems();
        WeatherAhead.Moment Here(float t) => WeatherAhead.At(seed, village, RuiningStorm.OverheadAt(pace) + t, pace, 0f, 15f, systems);
        for (float t = s.EyeFrom + 5f; t < s.EyeTo - 5f; t += 10f)
        {
            var m = Here(t);
            Assert.Less(m.strength, 0.35f, $"still at {t}");
            Assert.AreEqual(0f, m.local.Rain);
            Assert.Less(m.fog, 0.01f);
        }
        var open = Here(s.Middle).local.Seen;
        Assert.Less(open.overcast + open.rainSheet + open.tops + open.high, 0.05f, "open sky over it");
        var ring = WeatherCells.At(seed, village - way * (s.eye * 0.5f * RuiningStorm.Speed + 1200f), Vector2.zero, systems).Seen;
        Assert.Greater(ring.overcast, 0.8f, "and the ring of cloud round it");
        Assert.Greater(Vector2.Dot(Here(s.EyeFrom - StormShape.Edge).wind.normalized, way), 0.95f);
        Assert.Less(Vector2.Dot(Here(s.EyeTo + StormShape.Edge).wind.normalized, way), -0.95f);
        Assert.Greater(Here(s.EyeTo + StormShape.Edge).strength, 5.7f);
        var tail = Here(s.SecondTo + s.tail * StormShape.WindDiesAt).local.Seen;
        Assert.Greater(tail.rainSheet, 0.25f, "rain in the tail");
    }

    [Test]
    public void ItCrossesTheIslandWithEachPlaceAtItsOwnHour()
    {
        var pace = Begun;
        var way = RuiningStorm.Way(1);
        var village = RuiningStorm.Village(1);
        var now = At(100f, pace);
        Assert.AreEqual(100f, RuiningStorm.HereAt(village, now).since, 0.5f);
        Assert.AreEqual(0f, RuiningStorm.HereAt(village + way * 1000f, now).since, 0.5f);
        Assert.AreEqual(200f, RuiningStorm.HereAt(village - way * 1000f, now).since, 0.5f);
        var side = new Vector2(way.y, -way.x);
        now = At(Usual.Middle, pace);
        for (float a = 0f; a < 360f; a += 5f)
            for (float d = 100f; d < 7000f; d += 300f)
            {
                var at = village + (way * Mathf.Cos(a * Mathf.Deg2Rad) + side * Mathf.Sin(a * Mathf.Deg2Rad)) * d;
                var here = RuiningStorm.HereAt(at, now);
                var beside = RuiningStorm.HereAt(at + side * 5f, now);
                Assert.Less((here.way * here.blow - beside.way * beside.blow).magnitude, 0.05f, "no seam round its eye");
            }
    }

    [Test]
    public void EveryLengthIsASettingAndTheTextKeepsThem()
    {
        var pace = RuiningStorm.Shaped(Begun, new StormShape { rise = 60f, height = 240f, eye = 300f, second = 120f, tail = 90f, wall = 0.7f, lull = 0.5f, pushes = 2, pushesAfter = 1 });
        var s = RuiningStorm.ShapeOf(pace);
        Assert.AreEqual(300f, s.eye);
        Assert.AreEqual(810f, RuiningStorm.PastAt(pace) - RuiningStorm.OverheadAt(pace), 0.5f);
        var village = RuiningStorm.Village(1);
        Assert.AreEqual(100f, RuiningStorm.HereAt(village, At(100f, pace)).since, 0.5f);
        Assert.AreEqual(StormPart.Eye, RuiningStorm.HereAt(village, At(450f, pace)).part);
        Assert.IsTrue(RuinSaved.TryRead(RuiningStorm.Saved(pace, "whole;torn").Text, out var read));
        Assert.AreEqual("whole;torn", read.village);
        Assert.AreEqual(pace, RuiningStorm.Restored(PaceSettings.Default, read));
        StringAssert.StartsWith("ruin1;", RuiningStorm.Saved(Begun).Text);
        foreach (var spoilt in new[] { "ruin2;1;3;1,2;x", "ruin2;1;3;1,2,3,4,5,6,7,8,x;v" }) Assert.IsFalse(RuinSaved.TryRead(spoilt, out _), spoilt);
        Assert.AreEqual(PaceSettings.Default, RuiningStorm.Without(pace));
    }
}
