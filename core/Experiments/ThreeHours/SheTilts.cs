// How far the crew's own raft tilts at each sea, sailed in the game's water with two aboard and a child sitting forward (docs/work/reviews/somebody-comes-along): what somebody along feels of it by the game's own sum (PassengerVoyage), and whether the child's hand alone holds her where it wants. The walk takes the degrees from here.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class SheTilts
{
    const float Settles = 20f, For = 100f, Look = 0.2f;

    sealed class Sits : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => false;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => CrewSums.KneelHigh;
    }

    public readonly record struct Tilt(float level, float off, float middle, float ninth, float most, float rough, float rocked, float knots, float wanders, float calm, float holds, List<float> heels);

    static Tilt Sailed(float level, float off, bool child)
    {
        QuickRun.SwellSaid(out var w);
        w.windStrength = level;
        w.windToward = w.swellToward = new Vector2(0f, 1f);
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        var want = Quaternion.Euler(0f, off, 0f) * new Vector3(0f, 0f, -1f);
        float heading = Mathf.Atan2(want.x, want.z) * Mathf.Rad2Deg;
        var b = new CoreBoat(BoatDesign.Raft, new OpenSea(waves) { strength = level }, Vector3.zero, heading);
        b.crew.Add(new Sits { Place = new Vector3(0f, 0f, -1.3f) });
        b.crew.Add(new Sits { Place = new Vector3(0.7f, 0f, 0.9f) });
        b.passengers.Add((23f, new Vector3(PassengerSeats.Rather.x, 0.35f, PassengerSeats.Rather.y)));
        b.LayOnSea();
        b.step.SetAll(level > 5f ? 0.5f : 1f);
        var heels = new List<float>();
        float rough = 0f, rocked = 0f, wanders = 0f, way = 0f;
        int each = Mathf.RoundToInt(Look / CoreBody.PhysicsStep), settles = Mathf.RoundToInt(Settles / CoreBody.PhysicsStep), all = settles + Mathf.RoundToInt(For / CoreBody.PhysicsStep);
        double roughs = 0.0;
        int calm = 0, holds = 0;
        for (int i = 0; i < all; i++)
        {
            waves.Advance(i * CoreBody.PhysicsStep);
            foreach (var sail in b.step.Sails) sail.sheet = Mathf.MoveTowards(sail.sheet, sail.BestSheet(), 40f * CoreBody.PhysicsStep);
            b.steer = (child ? PassengerVoyage.ChildsHand : 1f) * PegPlan.Steer(heading, PegPlan.Heading(b.body.Forward), b.body.angularVelocity.y * Mathf.Rad2Deg);
            b.Tick();
            if (i % each != 0) continue;
            rough = PassengerVoyage.Felt(rough, b.Heel, Look, PassengerVoyage.RoughOver);
            rocked = PassengerVoyage.Felt(rocked, b.Heel, Look, PassengerVoyage.RockedOver);
            if (i < settles) continue;
            heels.Add(b.Heel);
            roughs += rough;
            if (rough < PassengerVoyage.CalmUnder) calm++;
            if (rough > PassengerVoyage.HoldsFrom) holds++;
            wanders = Mathf.Max(wanders, Mathf.Abs(Mathf.DeltaAngle(heading, PegPlan.Heading(b.body.Forward))));
            way += new Vector2(b.body.velocity.x, b.body.velocity.z).magnitude;
        }
        var lived = new List<float>(heels);
        heels.Sort();
        return new Tilt(level, off, heels[heels.Count / 2], heels[heels.Count * 9 / 10], heels[^1], (float)(roughs / heels.Count), rocked, way / heels.Count / 0.514444f, wanders, (float)calm / heels.Count, (float)holds / heels.Count, lived);
    }

    static readonly (float level, int course)[] shipRuns = { (1f, 0), (2f, 0), (3f, 0), (4f, 0), (5f, 0), (6f, 0), (2f, 1), (3f, 1), (4f, 1), (2f, 2), (4f, 2) };

    static string ShipFileOf(string folder, int level) => Path.Combine(folder, $"tilt-ship-{level}.txt");

    public static void PrintShip(string folder)
    {
        var said = new string[shipRuns.Length];
        const float ReefedFrom = 4f;
        Parallel.For(0, shipRuns.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
        {
            var (level, course) = shipRuns[k];
            var heels = new List<float>();
            var leans = new List<float>();
            int each = Mathf.RoundToInt(Look / 0.0125f), n = 0;
            var way = QuickRun.ShipSailed(BoatDesign.Ship, course, level, 220f, measured: 160f, felt: b =>
            {
                if (n == 0 && level >= ReefedFrom) b.step.SetAll(level > ReefedFrom ? 0.2f : 0.5f);
                if (n++ % each != 0 || n < 60f / 0.0125f) return;
                heels.Add(Vector3.Angle(b.body.rotation * Vector3.up, Vector3.up));
                leans.Add(DeckSway.Lean(b.body.rotation).y * Mathf.Rad2Deg);
            });
            var sorted = heels.OrderBy(h => h).ToList();
            float mean = leans.Average(), rolls = Mathf.Sqrt(leans.Average(l => (l - mean) * (l - mean)));
            said[k] = string.Format(CultureInfo.InvariantCulture, "ship, sea {0:0} {1}: tilts {2:0.0} middle, {3:0.0} one in ten, {4:0.0} most; lies {5:0.0}, rolls {6:0.0} about it; {7:0.0} knots", level, QuickRun.ShipCourses[course].name, sorted[sorted.Count / 2], sorted[sorted.Count * 9 / 10], sorted[^1], mean, rolls, way.knots);
            if (course == 0) File.WriteAllText(ShipFileOf(folder, (int)level), string.Join(" ", leans.Select(x => x.ToString("0.0", CultureInfo.InvariantCulture))));
        });
        foreach (string s in said) Console.WriteLine(s);
    }

    static string FileOf(string folder, int level) => Path.Combine(folder, $"tilt-{level}.txt");

    public static void Print(string folder)
    {
        var runs = new[] { (1f, 70f), (2f, 70f), (2f, 180f), (3f, 70f), (3f, 120f), (4f, 70f), (4f, 180f), (5f, 70f), (6f, 70f) };
        var held = new Tilt[runs.Length];
        var childs = new Tilt?[runs.Length];
        Parallel.For(0, runs.Length + 5, k =>
        {
            if (k < runs.Length) held[k] = Sailed(runs[k].Item1, runs[k].Item2, false);
            else childs[k - runs.Length] = Sailed(runs[k - runs.Length].Item1, runs[k - runs.Length].Item2, true);
        });
        for (int k = 0; k < runs.Length; k++)
        {
            var h = held[k];
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "sea {0:0} off the wind {1:0}: tilts {2:0.0} middle, {3:0.0} one in ten, {4:0.0} most; calm {5:0}%, holds on {6:0}%, rocked {7:0.00}; {8:0.0} knots; wanders {9:0} held{10}", h.level, h.off, h.middle, h.ninth, h.most, 100f * h.calm, 100f * h.holds, h.rocked, h.knots, h.wanders, childs[k] is { } c ? $", {c.wanders:0} with the child's hand alone" : ""));
            if (h.off == 70f) File.WriteAllText(FileOf(folder, (int)h.level), string.Join(" ", h.heels.Select(x => x.ToString("0.0", CultureInfo.InvariantCulture))));
        }
    }

    static readonly Dictionary<int, float[]> keptOfTheShip = new();

    public static float TheShipLeans(float level, double seconds)
    {
        int sea = Mathf.Clamp(Mathf.RoundToInt(level), 1, 6);
        if (!keptOfTheShip.TryGetValue(sea, out var leans)) keptOfTheShip[sea] = leans = File.ReadAllText(ShipFileOf(KeptSkies.folder, sea)).Split(' ').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
        return leans[(int)(seconds / Look % leans.Length)];
    }

    static readonly Dictionary<int, float[]> kept = new();

    public static float At(float level, double seconds)
    {
        int sea = Mathf.Clamp(Mathf.RoundToInt(level), 1, 6);
        if (!kept.TryGetValue(sea, out var heels)) kept[sea] = heels = File.ReadAllText(FileOf(KeptSkies.folder, sea)).Split(' ').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
        return heels[(int)(seconds / Look % heels.Length)];
    }
}
