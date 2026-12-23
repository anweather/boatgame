// The Evening Door as a crew meets it (#1625, D64), its plain ground and arch (islandmaker) against the game's own ship, sea, sun and weather: the ship with her masts under the arch in the highest sea and heeled, with what is to spare; the sun, which rises due east and sets due west every day of the game's year, seen in the arch at dawn from the west and at evening from the beach, for how long and from where; how far off the island and its opening are seen, never from home; the wind a crew comes in with at evening; and the first night's fire seen through the arch.
using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;

public class EveningDoorSeenTests
{
    static readonly Lazy<EveningDoorIsle> isle = new(() => EveningDoorHanded.Read(Folder()));

    static EveningDoorIsle Isle => isle.Value;

    static string Folder()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(EveningDoorHanded.FolderName);
    }

    static void Say(FormattableString line) => TestContext.Out?.WriteLine(line.ToString(System.Globalization.CultureInfo.InvariantCulture));

    public static float HighestCrest()
    {
        float most = 0f;
        for (int seed = 1; seed <= 3; seed++)
        {
            var waves = new SeaWaves();
            waves.Build(seed, new SeaWeather { windStrength = SeaWeather.MaxStrength, windToward = Vector2.right, swellHeight = 4f, swellLength = 180f, swellToward = Vector2.right });
            for (int t = 0; t < 60; t++)
            {
                waves.Advance(t * 7.3);
                for (int k = 0; k < 400; k++) most = Mathf.Max(most, waves.Sample(new Vector2(k % 20 * 11f, k / 20 * 13f)).height);
            }
        }
        return most;
    }

    [Test]
    public void TheShipClearsTheStoneWithHerMastsInTheHighestSeaAndHeeled()
    {
        float crest = HighestCrest(), truck = ShipPlan.MainMast.truck - ShipPlan.Waterline;
        var points = new List<Vector2>();
        foreach (var m in ShipPlan.Masts)
        {
            points.Add(new Vector2(0f, m.truck - ShipPlan.Waterline));
            foreach (var (high, length) in m.yards) points.Add(new Vector2(length * 0.5f, high - ShipPlan.Waterline));
        }
        const float Heel = 35f;
        float Spare(float north)
        {
            float least = float.MaxValue;
            foreach (int side in new[] { -1, 0, 1 })
                foreach (var p in points)
                {
                    float a = side * Heel * Mathf.Deg2Rad;
                    foreach (int s in new[] { -1, 1 })
                    {
                        float across = s * p.x * Mathf.Cos(a) + p.y * Mathf.Sin(a), up = p.y * Mathf.Cos(a) - s * p.x * Mathf.Sin(a);
                        for (float x = -380f; x <= -255f; x += 2f) least = Mathf.Min(least, Isle.RoomOver(new Vector2(x, EveningDoorIsle.SeawayNorth + north + across)) - up - crest);
                    }
                }
            return least;
        }
        float Depth(float north)
        {
            float least = float.MaxValue;
            for (float x = -520f; x <= -40f; x += 2f) least = Mathf.Min(least, -Isle.Height(new Vector2(x, EveningDoorIsle.SeawayNorth + north)));
            return least;
        }
        Say($"her truck {truck:0.0} m over her waterline, the highest crest {crest:0.0} m; on the middle line {Spare(0f):0} m to spare over her and {Depth(0f) - ShipPlan.Draft:0.0} m under her keel in still water");
        float wide = 0f;
        for (float off = 0f; off <= 46f && Mathf.Min(Spare(off), Spare(-off)) > 5f && Mathf.Min(Depth(off), Depth(-off)) > ShipAccess.Deep; off += 1f) wide = off;
        float half = ShipPlan.Breadth * 0.5f;
        Say($"she may be {wide:0} m either side of the middle line, heeled {Heel:0} degrees, with 5 m or more to spare everywhere");
        Assert.That(crest, Is.InRange(4f, 20f));
        Assert.That(Spare(0f), Is.GreaterThan(40f));
        Assert.That(Depth(0f), Is.GreaterThan(12f));
        Assert.That(wide, Is.GreaterThan(4f * half));
        for (float off = -20f; off <= 20f; off += 4f) Assert.That(Depth(off) - ShipPlan.Draft, Is.GreaterThan(0.6f * crest), "her keel in the trough of the highest sea");
    }

    const float SunRadius = 0.0272f, DeckEye = 7f;
    static float Radius => WorldShapes.NewGameKm * 1000f;
    static float LatitudeThere => Warmth.Latitude(EveningDoorPlace.Centre.y);

    static float SunShown(Vector3 eye, float hour)
    {
        var sun = Sky.SunDirection(hour, LatitudeThere);
        var side = Vector3.Cross(Vector3.up, sun).normalized;
        var up = Vector3.Cross(sun, side);
        float dip = -Mathf.Sqrt(2f * Mathf.Max(eye.y, 0.1f) / Radius);
        int seen = 0, all = 0;
        for (int j = -4; j <= 4; j++)
            for (int i = -4; i <= 4; i++)
            {
                if (i * i + j * j > 17) continue;
                all++;
                var way = (sun + (side * i + up * j) * (SunRadius / 4.2f)).normalized;
                if (way.y > dip && Isle.Clear(eye, way, Radius)) seen++;
            }
        return seen / (float)all;
    }

    static bool InTheArch(Vector3 eye, float hour)
    {
        var sun = Sky.SunDirection(hour, LatitudeThere);
        var flat = new Vector2(sun.x, sun.z).normalized;
        float t = (EveningDoorIsle.High.x - eye.x) / flat.x;
        if (t <= 0f) return false;
        var p = new Vector2(eye.x, eye.z) + flat * t;
        return Isle.arch.StoneAt(p, out float under, out _) && eye.y + t * sun.y / new Vector2(sun.x, sun.z).magnitude < under + SunRadius * t;
    }

    static (float from, float to) Hours(Vector3 eye, float between, float and, float share)
    {
        float from = float.NaN, to = float.NaN;
        for (float h = between; h <= and; h += 0.005f)
        {
            if (!InTheArch(eye, h) || SunShown(eye, h) < share) continue;
            if (float.IsNaN(from)) from = h;
            to = h;
        }
        return (from, to);
    }

    [Test]
    public void EveryDawnTheSunRisesInTheArchForWhoeverComesFromTheWest()
    {
        Assert.That(Sky.SeasonTilt, Is.EqualTo(0f), "no seasons: the sun rises due east every day");
        float hour = (float)(PaceSettings.Default.DaySeconds / 24.0);
        foreach (float off in new[] { 600f, 1000f, 1300f, 2000f, 4000f, 6000f, 8000f, 10000f, 12000f })
        {
            var eye = new Vector3(EveningDoorIsle.High.x - off, DeckEye, EveningDoorIsle.SeawayNorth);
            var (from, to) = Hours(eye, 5.7f, 7.2f, 0.02f);
            float most = 0f, wide = 0f;
            for (float h = 5.8f; h < 7f; h += 0.02f)
                if (InTheArch(eye, h)) most = Mathf.Max(most, SunShown(eye, h));
            for (float aside = 0f; aside <= 800f; aside += 20f)
            {
                bool any = false;
                for (float h = 5.9f; h < 6.3f; h += 0.04f) any |= InTheArch(eye + Vector3.forward * aside, h) && SunShown(eye + Vector3.forward * aside, h) > 0.02f && InTheArch(eye - Vector3.forward * aside, h) && SunShown(eye - Vector3.forward * aside, h) > 0.02f;
                if (any) wide = aside;
            }
            Say($"{off / 1000f:0.0} km west: the sun in the arch from {from:0.00} to {to:0.00} h there, {(to - from) * hour:0} s of play, at most {most:0.00} of its disc, seen {wide:0} m either side of the line");
            Assert.That(from, Is.InRange(5.8f, 6.1f), $"{off}");
            if (off <= 1000f) Assert.That(most, Is.GreaterThan(0.95f), "the whole sun stands in the arch");
        }
    }

    [Test]
    public void EveryEveningItSetsInTheArchForTheBeachTheCampAndTheVillage()
    {
        float hour = (float)(PaceSettings.Default.DaySeconds / 24.0);
        foreach (var (name, at) in new[] { ("the landing", EveningDoorIsle.Landing), ("the camp", EveningDoorIsle.Camp), ("the village's fire", Isle.LaidVillage(1).village.site.middle) })
        {
            var eye = new Vector3(at.x, Isle.Height(at) + 1.6f, at.y);
            var (from, to) = Hours(eye, 15.5f, 18.4f, 0.02f);
            float whole = 0f;
            for (float h = 16f; h < 18.2f; h += 0.02f)
                if (InTheArch(eye, h)) whole = Mathf.Max(whole, SunShown(eye, h));
            Say($"from {name}: the sun in the arch from {from:0.00} to {to:0.00} h, {(to - from) * hour:0} s of play, at most {whole:0.00} of its disc");
            Assert.That(whole, Is.GreaterThan(name == "the camp" ? 0.6f : 0.95f), name);
        }
    }

    [Test]
    public void HowFarOffItIsSeenAndNeverFromHome()
    {
        var shape = new SphereWorld(Radius);
        float top = EveningDoorIsle.Peak + 13f;
        Say($"its top stands over the sea's edge from {Reach.OverHorizon(shape, DeckEye, top) / 1000f:0.0} km for an eye {DeckEye:0} m up on deck, {Reach.OverHorizon(shape, ShipPlan.NestFloor - ShipPlan.Waterline + ShipPlan.Eye, top) / 1000f:0.0} km from the crow's nest");
        foreach (float km in new[] { 2f, 5f, 8f, 12f, 16f, 18f, 20f, 25f, 30f, 35f })
        {
            float hidden = shape.Drop(Mathf.Max(0f, km * 1000f - shape.Horizon(DeckEye)), 0f);
            float isleHigh = Mathf.Max(0f, top - hidden) / (km * 1000f) * Mathf.Rad2Deg, open = Mathf.Max(0f, 95f - hidden) / (km * 1000f) * Mathf.Rad2Deg;
            float pixels = 1080f / 60f;
            Say($"{km:0} km: the island {isleHigh:0.00} degrees high ({isleHigh * pixels:0} rows of a 1080 screen), its opening {open:0.00} ({open * pixels:0}); left of its colour in clear air {Mathf.Exp(-km * 1000f / Air.ClearReach):0.00}, in damp {Mathf.Exp(-km * 1000f / Air.DampReach):0.00}");
        }
        float homeReach = new IslandWorld(new IslandOptions(homeGrown: true)).Home(1).half;
        Assert.That(EveningDoorPlace.Away - homeReach - EveningDoorPlace.Half, Is.GreaterThan(Reach.LowSeenTo), "no eye anywhere on home, however high, is drawn it");
        Assert.That(EveningDoorPlace.Away - homeReach - 300f, Is.GreaterThan(Reach.OverHorizon(shape, 4.7f, top)), "and from the beach it is under the sea's edge");
    }

    [Test]
    public void TheEveningWindBringsAShipInMoreOftenThanNot()
    {
        var pace = PaceSettings.Default;
        var systems = new WeatherCells.Systems();
        var off = EveningDoorPlace.Centre + new Vector2(-900f, 0f);
        foreach (var (name, from, to) in new[] { ("at dawn, 5 to 7 h", 5f, 7f), ("in the evening, 15 to 18 h", 15f, 18f) })
        {
            int fair = 0, all = 0, clear = 0;
            var said = new List<string>();
            for (int seed = 1; seed <= 6; seed++)
            {
                int mine = 0, of = 0;
                for (int day = 0; day < 30; day++)
                    for (float h = from; h <= to; h += 0.5f)
                    {
                        double world = (day + (h - pace.startHour - Warmth.HoursEast(off.x)) / 24.0 + 1.0) * pace.DaySeconds;
                        var m = WeatherAhead.At(seed, off, world, pace, 0f, LatitudeThere, systems);
                        Assert.That(Mathf.Abs(Mathf.DeltaAngle(m.hour * 15f, h * 15f)), Is.LessThan(1f));
                        of++;
                        if (m.wind.x > 0.35f * m.wind.magnitude) mine++;
                        if (m.local.overcast < 0.5f && m.fog < 0.3f && m.storm < 0.3f) clear++;
                    }
                fair += mine;
                all += of;
                said.Add($"{mine / (float)of:0.00}");
            }
            Say($"{name}: a wind that sails her in through the arch {fair / (float)all:0.00} of the time (seeds 1 to 6: {string.Join(", ", said)}); a sky that shows the sun {clear / (float)all:0.00}");
            if (from > 12f) Assert.That(fair / (float)all, Is.GreaterThan(0.4f));
        }
    }

    [Test]
    public void TheFirstNightsFireIsSeenThroughTheArchFromTheSea()
    {
        for (int seed = 1; seed <= 2; seed++)
        {
            var plan = Isle.LaidVillage(seed);
            foreach (var (name, at) in new[] { ("the camp's fire", plan.camp.fire), ("the village's fire", plan.village.site.middle) })
            {
                float fire = Isle.Height(at) + 0.8f, farthest = 0f;
                for (float off = 100f; off <= 8000f; off += 100f)
                {
                    bool any = false;
                    for (float z = -300f; z <= 300f && !any; z += 10f)
                    {
                        var eye = new Vector3(EveningDoorIsle.GateSea - off, DeckEye, z);
                        var to = new Vector2(at.x - eye.x, at.y - eye.z);
                        float d = to.magnitude;
                        any = true;
                        for (float t = 5f; t < d - 6f && any; t += 3f)
                        {
                            var p = new Vector2(eye.x, eye.z) + to * (t / d);
                            float up = Mathf.Lerp(eye.y, fire, t / d) - t * (d - t) / (2f * Radius);
                            if (up < Isle.Height(p) || (Isle.arch.StoneAt(p, out float low, out _) && up > low)) any = false;
                        }
                    }
                    if (any) farthest = off;
                }
                Say($"seed {seed}: {name} is seen through the arch from as far as {farthest / 1000f:0.0} km out");
                Assert.That(farthest, Is.GreaterThan(1000f), name);
                int open = 0;
                var growing = EveningDoorHanded.Growth(Isle, seed).Every();
                for (float z = -40f; z <= 20f; z += 3f)
                {
                    var from = new Vector2(EveningDoorIsle.GateBay, z);
                    bool Hides(Vector2 p, float wide) => HomeWay.Segment(p, from, at) < wide && (p - at).magnitude > 4f;
                    if (!growing.Exists(t => t.palms.Exists(p => Hides(p.Foot, 0.3f)) || t.trees.Exists(w => w.height > 1f && Hides(w.Local, 0.2f * w.height)))) open++;
                }
                Say($"seed {seed}: {name} is hidden by no tree from {open} of 21 places across the arch's inner mouth");
                Assert.That(open, Is.GreaterThan(name == "the camp's fire" ? 4 : -1), $"{name} behind the trees");
            }
        }
    }
}
