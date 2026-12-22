using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The sky to steer by (H03, W21): the pole star stands within half a degree of the sky's pole, as high as the latitude and due north at home, by the ice wall and on the sand coast, and drifts under a degree over a night while the sky turns round it; it outshines its ten nearest stars by at least a fifth and every star within 20 degrees; three pointer stars lie on one line that runs on to it, evenly spaced, above the horizon all night; the plan comes from the seed alone; and the sun rises and sets where the clock's path puts it, due east at 6 and due west at 18 on each of the first days while there are no seasons, and where the formula says on a tilted year. One star sky for everyone (W21): a star stands in the same place at the same local hour on any night and at any longitude, the sky turns once a day and no more, and at home the sky stands as it did at an hour, but for the dropped yearly drift.
public class NightSkyTests
{
    const float Latitude = Sky.DefaultLatitude, YearDays = 48f;
    static readonly int[] Seeds = { 1, 2, 3, 7, 42 };

    static void Say(string line) => TestContext.Out?.WriteLine(line);

    static List<Vector3> OverANight(Vector3 star, int night)
    {
        var places = new List<Vector3>();
        for (int m = 0; m <= 12 * 60; m += 5) places.Add(NightStars.ToWorld(star, 18f + m / 60f, Latitude));
        return places;
    }

    static float Widest(List<Vector3> places)
    {
        float widest = 0f;
        for (int i = 0; i < places.Count; i++)
            for (int j = i + 1; j < places.Count; j++) widest = Mathf.Max(widest, NightStars.Apart(places[i], places[j]));
        return widest;
    }

    [Test]
    public void ThePoleStarStandsOverTheNorthAsHighAsTheLatitude()
    {
        foreach (int seed in Seeds)
        {
            var star = NightStars.Plan(seed).pole.place;
            float off = NightStars.Apart(star, NightStars.Pole(Latitude));
            Assert.Less(off, 0.5f);
            foreach (float latitude in new[] { Warmth.CoastLatitude + 2f, Latitude, 30f, Warmth.WallLatitude })
            {
                var now = NightStars.ToWorld(star, 0f, latitude);
                float alt = NightStars.Altitude(now), bearing = Mathf.DeltaAngle(0f, NightStars.Bearing(now));
                float sharp = NightStars.Altitude(NightStars.ToWorld(NightStars.Pole(Latitude), 7.3f, latitude));
                Say($"seed {seed} at {latitude:F0} deg: pole star {off:F2} deg off the pole, {alt:F2} deg up, bearing {bearing:+0.00;-0.00} deg from north; the pole itself {sharp:F3} deg up");
                Assert.AreEqual(latitude, alt, 0.5f);
                Assert.AreEqual(latitude, sharp, 1e-3f);
                Assert.Less(Mathf.Abs(bearing), 0.6f / Mathf.Cos(latitude * Mathf.Deg2Rad));
            }
        }
    }

    [Test]
    public void ThePoleStarDriftsUnderADegreeOverANightWhileTheSkyTurns()
    {
        foreach (int seed in Seeds)
        {
            var plan = NightStars.Plan(seed);
            for (int night = 0; night < 3; night++)
            {
                float drift = Widest(OverANight(plan.pole.place, night));
                float pointerSwing = Widest(OverANight(plan.pointers[0].place, night));
                Say($"seed {seed} night {night}: pole star drifts {drift:F2} deg, the nearest pointer swings {pointerSwing:F1} deg");
                Assert.Less(drift, 1f);
                Assert.Greater(pointerSwing, 8f);
            }
        }
    }

    [Test]
    public void ThePoleStarIsALittleBrighterThanItsNeighbours()
    {
        foreach (int seed in Seeds)
        {
            var all = NightStars.All(seed);
            var pole = NightStars.Plan(seed).pole;
            var near = NightStars.Nearest(all, pole.place, NightStars.Neighbours, pole.place);
            float brightest = 0f, farthest = 0f;
            foreach (var s in near)
            {
                brightest = Mathf.Max(brightest, s.Shine);
                farthest = Mathf.Max(farthest, NightStars.Apart(s.place, pole.place));
            }
            float within20 = 0f;
            foreach (var s in all)
                if (s.place != pole.place && NightStars.Apart(s.place, pole.place) < 20f) within20 = Mathf.Max(within20, s.Shine);
            Say($"seed {seed}: pole star shine {pole.Shine:F2}, its ten nearest (out to {farthest:F1} deg) at most {brightest:F2} ({pole.Shine / brightest:F2} times), every star within 20 deg at most {within20:F2} ({pole.Shine / within20:F2} times), {all.Count} stars in all");
            Assert.GreaterOrEqual(pole.Shine / brightest, 1.2f);
            Assert.Greater(pole.Shine, within20);
            Assert.LessOrEqual(pole.Shine, 8f);
        }
    }

    [Test]
    public void ThreePointersLieOnALineThatRunsOnToThePoleStar()
    {
        foreach (int seed in Seeds)
        {
            var plan = NightStars.Plan(seed);
            var p = plan.pointers;
            Assert.AreEqual(3, p.Length);
            var across = Vector3.Cross(p[0].place, p[2].place).normalized;
            float offLine = Mathf.Max(Mathf.Abs(Mathf.Asin(Vector3.Dot(across, plan.pole.place))), Mathf.Abs(Mathf.Asin(Vector3.Dot(across, p[1].place)))) * Mathf.Rad2Deg;
            float gap0 = NightStars.Apart(p[0].place, p[1].place), gap1 = NightStars.Apart(p[1].place, p[2].place);
            float toPole = NightStars.Apart(p[0].place, plan.pole.place);
            bool sameWay = Vector3.Dot(p[1].place - p[0].place, plan.pole.place - p[0].place) < 0f;
            float lowest = 90f;
            for (int night = 0; night < 3; night++)
                foreach (var s in p)
                    foreach (var at in OverANight(s.place, night)) lowest = Mathf.Min(lowest, NightStars.Altitude(at));
            int brighterNearLine = 0;
            foreach (var s in NightStars.Scatter(seed))
                if (s.Shine > p[2].Shine && Mathf.Abs(Mathf.Asin(Vector3.Dot(across, s.place))) * Mathf.Rad2Deg < 1.5f && NightStars.Apart(s.place, plan.pole.place) < 14f) brighterNearLine++;
            Say($"seed {seed}: pointers {gap0:F2} and {gap1:F2} deg apart, the nearest {toPole:F2} deg from the pole star, off the line at most {offLine:F3} deg, lowest {lowest:F1} deg up over three nights, {brighterNearLine} scattered stars brighter than the dimmest pointer within 1.5 deg of the line");
            Assert.Less(offLine, 0.05f);
            Assert.AreEqual(gap0, gap1, 0.05f);
            Assert.That(sameWay, "the pole star lies beyond the nearest pointer, on from the line");
            Assert.Greater(toPole, gap0);
            Assert.Less(toPole, 2f * gap0);
            Assert.Greater(lowest, 2f);
            Assert.Greater(p[2].Shine, 4f);
        }
    }

    [Test]
    public void TheFigureComesFromTheSeedAlone()
    {
        var a = NightStars.Plan(5);
        var b = NightStars.Plan(5);
        var c = NightStars.Plan(6);
        Assert.AreEqual(a.pole.place, b.pole.place);
        Assert.AreEqual(a.pointers[2].place, b.pointers[2].place);
        Assert.AreEqual(a.pole.Shine, b.pole.Shine);
        Assert.Greater(NightStars.Apart(a.pointers[2].place, c.pointers[2].place), 1f);
    }

    [Test]
    public void TheSunRisesDueEastAndSetsDueWestOnTheFirstDays()
    {
        for (int day = 0; day < 5; day++)
        {
            var sun = Sky.SunRiseAndSet(day, Latitude, YearDays);
            var up = Sky.SunDirection(sun.riseHour, Latitude);
            var down = Sky.SunDirection(sun.setHour, Latitude);
            Say($"day {day}: rises at {sun.riseHour:F2} h bearing {sun.riseBearing:F2} deg, sets at {sun.setHour:F2} h bearing {sun.setBearing:F2} deg; at 2, 5, 10 deg up rising {Sky.SunBearingAt(2f, true, Latitude):F2}, {Sky.SunBearingAt(5f, true, Latitude):F2}, {Sky.SunBearingAt(10f, true, Latitude):F2}, setting {Sky.SunBearingAt(2f, false, Latitude):F2}, {Sky.SunBearingAt(5f, false, Latitude):F2}, {Sky.SunBearingAt(10f, false, Latitude):F2}");
            Assert.AreEqual(6f, sun.riseHour, 1e-3f);
            Assert.AreEqual(18f, sun.setHour, 1e-3f);
            Assert.AreEqual(90f, sun.riseBearing, 0.01f);
            Assert.AreEqual(270f, sun.setBearing, 0.01f);
            Assert.AreEqual(0f, up.y, 1e-4f);
            Assert.AreEqual(0f, down.y, 1e-4f);
            Assert.AreEqual(sun.riseBearing, NightStars.Bearing(up), 0.05f);
            Assert.AreEqual(sun.setBearing, NightStars.Bearing(down), 0.05f);
        }
        Assert.AreEqual(90f, Sky.SunBearingAt(0f, true, Latitude), 0.05f);
        Assert.Greater(Sky.SunBearingAt(10f, true, Latitude), 90f);
        Assert.Less(Sky.SunBearingAt(10f, true, Latitude), 95f);
    }

    [Test]
    public void OnATiltedYearTheRisingMovesAsTheFormulaSays()
    {
        const float tilt = 12f;
        for (int day = 0; day <= 12; day += 3)
        {
            float dec = Sky.SunDeclination(day, YearDays, tilt);
            var sun = Sky.SunRiseAndSet(day, Latitude, YearDays, tilt);
            var up = Sky.SunDirection(sun.riseHour, Latitude, dec);
            var down = Sky.SunDirection(sun.setHour, Latitude, dec);
            Say($"tilt {tilt} day {day}: the sun {dec:F2} deg north, rises {sun.riseHour:F2} h at {sun.riseBearing:F2} deg, sets {sun.setHour:F2} h at {sun.setBearing:F2} deg");
            Assert.AreEqual(0f, up.y, 1e-4f);
            Assert.AreEqual(0f, down.y, 1e-4f);
            Assert.AreEqual(sun.riseBearing, NightStars.Bearing(up), 0.05f);
            Assert.AreEqual(sun.setBearing, NightStars.Bearing(down), 0.05f);
            Assert.AreEqual(sun.riseBearing, Sky.SunBearingAt(0f, true, Latitude, dec), 0.05f);
        }
        for (float hour = 0f; hour < 24f; hour += 1.5f)
            Assert.Less(Vector3.Distance(Sky.SunDirection(hour, Latitude), Sky.SunDirection(hour, Latitude, 0f)), 1e-5f);
    }

    [Test]
    public void TheStarsTurnTheSameWayAsTheSun()
    {
        for (int k = 0; k < 24; k++)
        {
            float hour = k + 0.5f;
            var sunNow = Sky.SunDirection(hour, Latitude);
            var sunLater = Sky.SunDirection(hour + 0.25f, Latitude);
            var star = NightStars.Turn(sunNow, NightStars.Pole(Latitude), -NightStars.Turned(hour));
            var starNow = NightStars.ToWorld(star, hour, Latitude);
            var starLater = NightStars.ToWorld(star, hour + 0.25f, Latitude);
            Assert.Less(NightStars.Apart(starNow, sunNow), 0.05f);
            Assert.Less(NightStars.Apart(starLater, sunLater), 0.1f, $"at {hour} h the star beside the sun parts from it");
        }
        var east = NightStars.Turn(new Vector3(1f, 0f, 0f), NightStars.Pole(Latitude), -NightStars.Turned(0f));
        Assert.Greater(NightStars.Altitude(NightStars.ToWorld(east, 0.48f, Latitude)), 1f, "a star on the east horizon rises");
    }

    [Test]
    public void TheDrawnStarsTurnAsThePlanSays()
    {
        foreach (float latitude in new[] { 0f, Latitude, 41f, 60f })
        {
            float turned = NightStars.Turned(7.2f);
            var toStars = Quaternion.AngleAxis(-turned, NightStars.Pole(NightStars.HomeLatitude)) * Quaternion.Inverse(NightStars.Tipped(latitude));
            var star = new Vector3(0.3f, 0.5f, -0.81f).normalized;
            var world = NightStars.ToWorld(star, 7.2f, latitude);
            Assert.Less(NightStars.Apart(toStars * world, star), 0.01f);
        }
    }

    [Test]
    public void TwoStarsATinyWayApartReadThatFarApart()
    {
        var star = new Vector3(0.3f, 0.5f, -0.81f).normalized;
        var axis = Vector3.Cross(star, Vector3.up).normalized;
        foreach (float degrees in new[] { 0.001f, 0.004f, 0.02f, 1f, 90f, 179.9f })
            Assert.AreEqual(degrees, NightStars.Apart(star, NightStars.Turn(star, axis, degrees)), degrees * 0.05f + 0.0005f, $"{degrees} degrees apart");
        var nudged = new Vector3(star.x, star.y, BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(star.z) + 1));
        Assert.Less(NightStars.Apart(star, nudged), 0.001f, "a float's last step is no star's width");
    }

    [Test]
    public void AStarStandsInTheSamePlaceAtTheSameLocalHourOnAnyNightAndLongitude()
    {
        var star = NightStars.Plan(3).pointers[1].place;
        var pace = PaceSettings.Default;
        foreach (float x in new[] { World.HomeCentre.x, World.HomeCentre.x + 30000f, World.HomeCentre.x - 70000f, World.HomeCentre.x + 119000f })
        {
            var place = new Vector2(x, World.HomeCentre.y);
            for (int night = 0; night < 40; night += 7)
            {
                double homeAt = (night + 0.5) * pace.DaySeconds;
                float local = pace.HourAt(homeAt, 0f, place);
                double sameLocal = homeAt + Mathf.DeltaAngle(local * 15f, 22f * 15f) / 15f / 24f * pace.DaySeconds;
                var seen = NightStars.ToWorld(star, pace.HourAt(sameLocal, 0f, place), Latitude);
                var atHome = NightStars.ToWorld(star, 22f, Latitude);
                Assert.Less(NightStars.Apart(seen, atHome), 0.05f, $"night {night}, {(x - World.HomeCentre.x) / 1000f:F0} km east");
            }
        }
        Assert.AreEqual(NightStars.Turned(3f), NightStars.Turned(27f), 1e-3f, "once a day, no more");
    }

    [Test]
    public void AtHomeTheSkyStandsAsItDidButForTheYearlyDrift()
    {
        var star = NightStars.Plan(1).pointers[0].place;
        foreach (float hour in new[] { 0f, 3.5f, 21f })
        {
            double days = hour / 24.0;
            var before = NightStars.Turn(star, NightStars.Pole(Latitude), (float)((days * (1.0 + 1.0 / YearDays)) % 1.0) * 360f);
            var now = NightStars.ToWorld(star, hour, Latitude);
            float drift = 360f * (float)(days / YearDays);
            Say($"{hour} h on the first night: {NightStars.Apart(before, now):F3} deg from before (the old drift {drift:F3} deg of turn)");
            Assert.Less(NightStars.Apart(before, now), drift + 0.01f);
        }
    }
}
