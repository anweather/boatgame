// The ship with the village's twenty-four and what they saved aboard (CarryPlan's loads, CoreBoat), sailed by the core's own sailing on her plan's three courses beside the ship without them: her speed, how deep she lies and how she rolls; what a fresh, a strong and a gale's wind feel like on her deck to those who live there (DeckFelt); and where a ship lying off the Evening Door lands them, on its own ground (AshoreWay).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class ShipWithEverybodyTests
{
    static readonly List<(float mass, Vector3 at)> all = CarryPlan.Loads(_ => true, DeckHours.Day).ToList();

    static Task<T> Beside<T>(Func<T> run) => Task.Factory.StartNew(run, TaskCreationOptions.LongRunning);

    static float Heel(CoreBoat b) => DeckSway.Lean(b.body.rotation).y * Mathf.Rad2Deg;

    [Test, Category("Long")]
    public void SheSailsAsWellFullAsEmpty()
    {
        var runs = new List<(string course, bool full, Task<(QuickRun.ShipWay way, float deep, float rolls)> run)>();
        for (int c = 0; c < QuickRun.ShipCourses.Length; c++)
            foreach (bool full in new[] { false, true })
            {
                int course = c;
                runs.Add((QuickRun.ShipCourses[c].name, full, Beside(() =>
                {
                    double deep = 0, square = 0, sum = 0;
                    int n = 0;
                    var way = QuickRun.ShipSailed(BoatDesign.Ship, course, seconds: 240f, measured: 150f, passengers: full ? all : null, felt: b =>
                    {
                        float heel = Heel(b);
                        n++;
                        deep += b.body.position.y;
                        sum += heel;
                        square += heel * heel;
                    });
                    return (way, (float)(deep / n), Mathf.Sqrt((float)(square / n - sum / n * (sum / n))));
                })));
            }
        for (int k = 0; k < runs.Count; k += 2)
        {
            var (empty, full) = (runs[k].run.Result, runs[k + 1].run.Result);
            TestContext.Out?.WriteLine($"{runs[k].course}: {empty.way.knots:0.00} knots empty, {full.way.knots:0.00} full; heel {empty.way.heel:0.0} and {full.way.heel:0.0}; rolls {empty.rolls:0.0} and {full.rolls:0.0} degrees rms; {(empty.deep - full.deep) * 100f:0.0} cm deeper");
            Assert.That(full.way.knots / empty.way.knots, Is.InRange(0.95f, 1.05f), runs[k].course);
            Assert.That(empty.deep - full.deep, Is.InRange(-0.05f, 0.06f), runs[k].course);
        }
    }

    [Test, Category("Long")]
    public void FullSheMakesHerPlansSpeeds()
    {
        var runs = Enumerable.Range(0, QuickRun.ShipCourses.Length).Select(c => Beside(() => QuickRun.ShipAtThePlansSpeed(BoatDesign.Ship, c, all))).ToList();
        for (int c = 0; c < runs.Count; c++)
        {
            TestContext.Out?.WriteLine("everybody aboard, " + runs[c].Result.line);
            Assert.That(runs[c].Result.knots / ShipPlan.PlannedKnots[c], Is.InRange(1f - ShipPlan.PlannedWithin, 1f + ShipPlan.PlannedWithin), QuickRun.ShipCourses[c].name);
        }
    }

    [Test, Category("Long")]
    public void AFreshWindIsLivedInAndAGaleSendsThemBelow()
    {
        var runs = new[] { 1f, 2f, 3f, 4f }.Select(wind => (wind, run: Beside(() =>
        {
            var felt = new DeckFelt();
            int n = 0, lively = 0, heavy = 0;
            float rolls = 0f, lies = 0f;
            QuickRun.ShipSailed(BoatDesign.Ship, 1, wind, 190f, passengers: all, felt: b =>
            {
                felt.Step(Heel(b), 0.0125f);
                if (++n < 5000) return;
                lively += felt.Lively ? 1 : 0;
                heavy += felt.Heavy ? 1 : 0;
                rolls = Mathf.Max(rolls, felt.Rolls);
                lies = Mathf.Max(lies, felt.Lies);
            });
            return (lively: lively / (n - 5000f), heavy: heavy / (n - 5000f), rolls, lies);
        }))).ToList();
        foreach (var (wind, run) in runs) TestContext.Out?.WriteLine($"wind {wind}: hold on {run.Result.lively:0%} of the time, below {run.Result.heavy:0%}; rolls {run.Result.rolls:0.0}, lies {run.Result.lies:0.0} at the most");
        Assert.Less(runs[0].run.Result.lively, 0.3f, "a light wind");
        Assert.Less(runs[1].run.Result.heavy, 0.05f, "a fresh wind");
        Assert.Greater(runs[2].run.Result.lively, 0.5f, "a strong wind");
        Assert.Greater(runs[3].run.Result.heavy, 0.5f, "a gale");
    }

    [Test]
    public void OffTheEveningDoorTheyLandOnItsOwnBeach()
    {
        var isle = EveningDoorHanded.Read(Folder());
        foreach (var (x, z, heading) in new[] { (150f, 6f, 0f), (150f, 6f, 180f), (146f, -30f, 90f), (140f, 30f, 45f) })
        {
            Assert.Less(isle.Height(new Vector2(x, z)), -2f, "she floats there");
            Assert.IsTrue(AshoreWay.Find(new Vector3(x, 0f, z), heading, isle.Height, out var land), $"from ({x}, {z})");
            var at = new Vector3[CarryPlan.People];
            AshoreWay.Places(land, isle.Height, at, new float[CarryPlan.People]);
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < at.Length; i++)
            {
                Assert.That(at[i].y, Is.InRange(0.4f, 4f), $"{i} at {at[i]}");
                for (int k = 0; k < i; k++) nearest = Mathf.Min(nearest, new Vector2(at[i].x - at[k].x, at[i].z - at[k].z).magnitude);
            }
            float wades = 0f, deep = 0f;
            for (float u = 0f; u <= 1f; u += 0.01f)
            {
                float d = -isle.Height(Vector2.Lerp(new Vector2(x, z), land.shore, u));
                if (d > 1.2f) deep += 0.01f;
                else wades += 0.01f;
            }
            float far = (land.shore - new Vector2(x, z)).magnitude;
            TestContext.Out?.WriteLine($"from ({x}, {z}) heading {heading}: over the {(land.side > 0 ? "starboard" : "port")} side, {far:0} m to {land.shore}, {deep * far:0} m of it by the line and {wades * far:0} m wading; nearest two {nearest:0.00} m apart");
            Assert.Greater(nearest, 0.5f);
            var side = Quaternion.Euler(0f, heading, 0f) * Vector3.right * land.side;
            Assert.Greater(Vector2.Dot(new Vector2(side.x, side.z), land.inland), -0.05f, "over the side to the land");
        }
    }

    [Test]
    public void FromTheBeachAfterTheStormTheyComeDryAlongThePierToHerGangway()
    {
        foreach (int world in new[] { 1, 2, 5 })
        {
            var island = IslandPlan.Home(world);
            var plan = HomeVillageLaid.PlanOf(island);
            var ruin = HomeVillageRuin.Of(plan, new HomeRuinStorm { way = -plan.site.toSea, wind = RuiningStorm.WindSpeed });
            Vector3[] beach = new Vector3[CarryPlan.People];
            AshoreWay.Beach(plan, ruin.people, beach, new float[CarryPlan.People]);
            var pier = OwnRaftPlan.ShipPier(plan.site.dockFrom, plan.site.toSea, plan.site.dockLength, 2.6f, ShipPlan.Length, ShipPlan.Breadth, ShipPlan.Draft, island.Height, 0f);
            Assert.IsTrue(pier.deep, $"world {world}");
            var foot = new Vector3(pier.gangwayFoot.x, OwnRaftPlan.PierHigh, pier.gangwayFoot.y);
            var way = AshoreWay.ToTheGangway(plan, pier.from, pier.way, pier.length, foot);
            float longest = 0f, nearest = float.PositiveInfinity, wettest = float.PositiveInfinity;
            for (int i = 0; i < beach.Length; i++)
            {
                var whole = new[] { beach[i] }.Concat(way).ToArray();
                longest = Mathf.Max(longest, DeckWays.Length(whole));
                for (float u = 0f; u <= 1f; u += 0.05f) wettest = Mathf.Min(wettest, island.Height(Vector2.Lerp(new Vector2(beach[i].x, beach[i].z), new Vector2(way[0].x, way[0].z), u)));
                for (int k = 0; k < i; k++) nearest = Mathf.Min(nearest, (beach[i] - beach[k]).magnitude);
            }
            TestContext.Out?.WriteLine($"world {world}: the longest way from the sand to the gangway {longest:0} m, {longest / 0.68f:0} s for the slowest; the lowest ground they cross {wettest:0.0} m; nearest two {nearest:0.00} m apart");
            Assert.Less(longest, 220f);
            Assert.Greater(wettest, 0f);
            Assert.Greater(nearest, 0.45f);
            for (int k = 1; k < way.Length; k++) Assert.Less(Mathf.Abs(way[k].y - way[k - 1].y) / Mathf.Max(0.5f, new Vector2(way[k].x - way[k - 1].x, way[k].z - way[k - 1].z).magnitude), 0.75f, $"world {world}: {way[k - 1]} to {way[k]}");
        }
    }

    static string Folder()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(EveningDoorHanded.FolderName);
    }
}
