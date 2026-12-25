using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;

// Ten minutes of the game's clock on the first island, walked, waded and swum through its palms, its camp, its logs and its wreck (-ears): every sound's loudness at the ears fifty times a second by the game's own rules (SurfLine, Groves, EarWants, WayRound, ClipsRound, WhichPlays), and each that stops or falls by more than 12 dB within a tenth of a second while it was as loud as it had just been, with nothing that ended it. What was heard before, a crate or a log taking half a sound away in one step and a short sound laid over one still playing, is kept here as a rule of its own, so that the check is seen to hear it. What only Unity has (its own voices, a stalled audio thread, streamed clips running dry) is not in it.
public class NothingCutsOutTests
{
    const int Seed = 1;
    const float Dt = 0.02f, Lasts = 600f, EyesHigh = 1.6f, Heard = -62f;

    sealed class Solid
    {
        public string what;
        public Vector3 at, half;
        public Quaternion back;

        public bool Struck(Vector3 from, Vector3 to, out float t)
        {
            Vector3 a = back * (from - at), d = back * (to - at) - a;
            float near = 0f, far = 1f;
            t = 0f;
            for (int k = 0; k < 3; k++)
            {
                if (Mathf.Abs(d[k]) < 1e-6f)
                {
                    if (Mathf.Abs(a[k]) > half[k]) return false;
                    continue;
                }
                float t0 = (-half[k] - a[k]) / d[k], t1 = (half[k] - a[k]) / d[k];
                near = Mathf.Max(near, Mathf.Min(t0, t1));
                far = Mathf.Min(far, Mathf.Max(t0, t1));
            }
            t = near;
            return near <= far && near > 0f;
        }
    }

    sealed class Island
    {
        public RaisedIsland raised;
        public CayPlan cay;
        public SurfBed bed;
        public readonly List<Solid> solids = new();
        public readonly Groves groves = new();

        public float High(Vector2 at) => BeachPlants.GroundAt(raised.heights, raised.n, raised.step, raised.plan.half, at - raised.plan.centre);

        public bool Stands(Vector3 from, Vector3 to, out Vector3 struck)
        {
            float first = 2f, long_ = (to - from).magnitude;
            foreach (var s in solids)
                if (s.Struck(from, to, out float t) && t < first) first = t;
            struck = Vector3.Lerp(from, to, first);
            return first <= 1f && first * long_ > 0.4f && (1f - first) * long_ > 0.6f;
        }
    }

    static Island first;

    [OneTimeSetUp]
    public void Raised()
    {
        PlanFacesFilled.Fill();
        var raised = new RaisedIsland(new IslandWorld(new IslandOptions(cayMade: true)).Wreck(Seed), Seed);
        foreach (var step in RaisingStep.ByMake)
            if (step is GroundStep or PalmsStep or RocksStep or PlantsStep or CayStep) step.Make(raised);
        var plan = raised.plan;
        first = new Island { raised = raised, cay = plan.cay };
        var centre = new Vector3(plan.centre.x, 0f, plan.centre.y);
        foreach (var s in raised.Of<CayStep.Made>().solids) first.solids.Add(new Solid { what = s.what, at = centre + s.at, half = s.size * 0.5f, back = Quaternion.Inverse(s.turn) });
        foreach (var f in raised.Of<PlantsStep.Made>().fallen) first.solids.Add(new Solid { what = "a fallen palm", at = centre + f.middle, half = new Vector3(f.across, f.across, f.length) * 0.5f, back = Quaternion.Inverse(Quaternion.LookRotation(f.way, Vector3.up)) });
        foreach (var log in CayPlan.LogsLie)
        {
            var at = first.cay.World(log);
            first.solids.Add(new Solid { what = "a log of the raft", at = new Vector3(at.x, first.High(at) + 0.15f, at.y), half = new Vector3(0.16f, 0.16f, 2f), back = Quaternion.Inverse(Quaternion.Euler(0f, first.cay.Bearing(log.turn), 0f)) });
        }
        foreach (var p in raised.Of<PalmsStep.Made>().palms) first.groves.Add(Groves.Kind.Palm, p.Foot, Groves.APalm * p.height);
        var (cells, ways) = ShoreField.Make(raised.heights, raised.n, raised.step, plan.reefAt > 0f);
        float side = raised.n * raised.step;
        first.bed = new SurfBed { cells = new Unity.Collections.NativeArray<float4>(cells), ways = new Unity.Collections.NativeArray<float4>(ways), n = raised.n, step = raised.step, corner = new float2(plan.centre.x - side * 0.5f, plan.centre.y - side * 0.5f), present = true };
    }

    static readonly (Vector2 to, float pace)[] way =
    {
        (new(0f, 22f), 0f), (new(8.5f, 25f), 1.4f), (new(24f, 20f), 3.4f), (new(35f, 11f), 1.4f), (new(46f, 1f), 1.4f), (new(47f, 10f), 1.4f), (new(30f, 18f), 3.4f), (new(17f, 8f), 1.4f), (new(5f, -13f), 1.4f), (new(-13f, -4.5f), 1.4f),
        (new(-13f, -9.5f), 1.4f), (new(-18f, -4f), 1.4f), (new(-25f, 1f), 1.4f), (new(-17f, 22f), 3.4f), (new(-15f, 26f), 1.4f), (new(0f, 34f), 1.4f), (new(0f, 78f), 1.1f), (new(45f, 60f), 1.1f), (new(34f, 24f), 1.1f), (new(20f, 21f), 1.4f), (new(0f, 20f), 3.4f),
    };

    static Vector2 Place(float t, out float pace)
    {
        for (int lap = 0; ; lap++)
            for (int i = 1; i < way.Length; i++)
            {
                float takes = (way[i].to - way[i - 1].to).magnitude / way[i].pace, rests = i % 3 == 0 ? 3f : 0f;
                pace = way[i].pace;
                if (t < takes) return first.cay.World(new CayPlan.Spot(0f, 0f)) + first.cay.Local(Vector2.Lerp(way[i - 1].to, way[i].to, t / takes));
                t -= takes;
                if (t < rests)
                {
                    pace = 0f;
                    return first.cay.World(new CayPlan.Spot(0f, 0f)) + first.cay.Local(way[i].to);
                }
                t -= rests;
            }
    }

    static float Db(float gain, float hz) => 20f * Mathf.Log10(Mathf.Max(gain, 1e-6f)) + 10f * Mathf.Log10(Mathf.Clamp01(Mathf.Log(hz / 60f) / Mathf.Log(Farness.OpenHz / 60f)));

    static float Db(EarWant w, float volume) => 10f * Mathf.Log10(Mathf.Pow(10f, Db(w.point * volume, w.pointHz) / 10f) + Mathf.Pow(10f, Db(w.wide * volume, w.wideHz) / 10f));

    sealed class Watch
    {
        readonly Dictionary<string, Queue<float>> was = new();
        readonly Dictionary<string, float> toldAt = new();
        public readonly List<string> cuts = new();

        public void Hears(string sound, float t, float db, string by)
        {
            if (!was.TryGetValue(sound, out var kept)) was[sound] = kept = new Queue<float>();
            kept.Enqueue(db);
            if (kept.Count > 100) kept.Dequeue();
            if (kept.Count < 6) return;
            float before = kept.ElementAt(kept.Count - 6), most = kept.Max();
            if (before < Heard || before < most - 6f || before - db <= 12f || toldAt.TryGetValue(sound, out float told) && t - told < 0.5f) return;
            toldAt[sound] = t;
            cuts.Add($"{t:0.0} s: {sound} fell {before - db:0} dB ({before:0} to {db:0}){by}");
        }
    }

    sealed class Path
    {
        public float round, wanted;
        public string by = "";
    }

    static List<string> Walked(bool asBefore, out int asked, out int shaded)
    {
        var watch = new Watch();
        var line = new SurfLine();
        var held = new Groves.Heard[Groves.Most];
        var paths = new Dictionary<string, Path>();
        var hits = new EarHit[EarRays.Count];
        var place = EarPlace.Outdoors;
        var clips = new ClipsRound(OneShotSizes.All);
        var nextBefore = new int[OneShotSizes.All.Length];
        var untilBefore = Array.ConvertAll(OneShotSizes.All, s => new float[s.many]);
        var gait = new StepsGait();
        var body = new BodyHeard();
        var laid = new List<TouchLaid>();
        var colonies = new List<Colony>();
        Colony.Of(first.raised.plan, colonies);
        var cried = new Dictionary<(int, int), long>();
        var playing = new List<float>();
        var creaked = new double[Groves.Most];
        int count = 0, said = 0, wide = 0;
        float swum = 0f;

        void Short(string what, float t, float seconds, float pitch = 1f, float late = 0f)
        {
            said++;
            float till = t + late + seconds / Mathf.Clamp(pitch, 0.3f, 2.5f);
            playing.RemoveAll(e => e <= t);
            if (playing.Count >= 40) watch.cuts.Add($"{t:0.0} s: {what} found every voice busy");
            playing.Add(till);
            if (!asBefore)
            {
                int over = clips.LaidOver;
                clips.Begins(clips.Next(seconds, t), till);
                if (clips.LaidOver > over) watch.cuts.Add($"{t:0.0} s: {what} laid over a sound still playing");
                return;
            }
            int s = 0;
            while (s < OneShotSizes.All.Length - 1 && OneShotSizes.All[s].seconds < seconds) s++;
            int i = nextBefore[s]++ % untilBefore[s].Length;
            if (untilBefore[s][i] > t) watch.cuts.Add($"{t:0.0} s: {what} laid over a sound still playing");
            untilBefore[s][i] = till;
        }

        void Touch(string what, float t)
        {
            if (laid.Count > 0) Short(what, t, TouchMixer.Ends(laid));
            laid.Clear();
        }

        int looked = 0;
        Vector2 was = Place(0f, out _);
        for (int f = 0; f * Dt < Lasts; f++)
        {
            float t = f * Dt;
            var flat = Place(t, out float pace);
            float ground = first.High(flat), high = ground < -1.25f ? 0.25f : ground + EyesHigh;
            var ear = new Vector3(flat.x, high, flat.y);
            var going = flat - was;
            was = flat;
            var ahead = going.sqrMagnitude > 1e-8f ? going.normalized : first.raised.plan.villageWay;
            bool swims = ground < -1.25f, runs = pace > 3f;

            for (int k = 0; k < EarRays.AFrame; k++)
            {
                int i = EarRays.Next(f * EarRays.AFrame + k);
                var w = EarRays.Ways[i];
                hits[i] = first.Stands(ear, ear + w * EarRays.Reach, out var at) ? new EarHit((at - ear).magnitude, Stuff.Wood, w.y > 0f) : w.y < -0.01f ? new EarHit(high / -w.y, swims ? Stuff.Water : Stuff.Sand) : default;
            }
            if (f > EarRays.Count) place = EarPlace.Eased(place, EarPlace.Of(hits, Vector2.up, first.groves.Leafy(flat), 0f, 0f, 1f), EarPlace.Share(Dt));

            var heard = new List<(string what, Vector3 at, float fall, float volume)>();
            float period = 6f, open = Surf.Height0(0.5f, 1f);
            var sea = new SurfSea { hs = 0.5f, level = 0f, periodA = period, periodB = period * 1.2f, blend = 0.4f, phaseA = t / period % 1f, phaseB = t / (period * 1.2f) % 1f, on = true, toward = new float2(first.raised.plan.villageWay.x, first.raised.plan.villageWay.y) };
            bool Breaks(Vector2 p)
            {
                var g = (new float2(p.x, p.y) - first.bed.corner) / first.bed.step;
                if (g.x < 0f || g.y < 0f || g.x > first.bed.n || g.y > first.bed.n) return false;
                float depth = -first.bed.At(new float2(p.x, p.y)).x;
                return depth > 0f && depth < SurfHeard.BreaksUnder(open, first.bed.ShelterAt(new float2(p.x, p.y)));
            }
            if (f % 5 == 0) line.Look(flat, SurfHeard.Reach(sea.hs), Breaks);
            float far = SurfHeard.Far(sea.hs);
            line.Move(flat, far, Dt, SurfHeard.SteepBy(open));
            for (int i = 0; i < SurfLine.Parts; i++)
            {
                var p = line.points[i];
                var here = new float2(p.at.x, p.at.y);
                float travel = first.bed.At(here).y, wobble = Surf.Wobble(here);
                float crash = Mathf.Lerp(SurfHeard.Crash(Surf.Behind(travel, sea.periodA, sea.phaseA, wobble)), SurfHeard.Crash(Surf.Behind(travel, sea.periodB, sea.phaseB, wobble)), sea.blend);
                heard.Add(($"surf {i}", new Vector3(p.at.x, 0.5f, p.at.y), 1f, p.share * SurfHeard.Volume(crash, open)));
            }

            if (f % 25 == 0) first.groves.Choose(flat, held);
            float wind = 5f + 2.5f * Mathf.Sin(t * 0.7f) + 1.2f * Mathf.Sin(t * 2.3f);
            Groves.Blow(held, _ => wind, Dt);
            for (int i = 0; i < held.Length; i++)
            {
                if (held[i].stand is not { } stand) continue;
                var at = new Vector3(stand.at.x, first.High(stand.at) + Groves.High, stand.at.y);
                heard.Add(($"palms at {stand.at.x - first.raised.plan.centre.x:0} {stand.at.y - first.raised.plan.centre.y:0}", at, Groves.Fall((at - ear).magnitude), Groves.Level * held[i].worked * Groves.Flutters(i, t, held[i].worked) * Truly.Share("Wood")));
                if (!Groves.Creaks(stand, held[i].worked, t, ref creaked[i], out int nth)) continue;
                Groves.Creak(laid, nth);
                Touch("a palm's creak", t);
            }

            if (f % 2 == 1) looked++;
            for (int i = 0; i < heard.Count; i++)
            {
                var (what, at, fall, volume) = heard[i];
                if (!paths.TryGetValue(what, out var path)) paths[what] = path = new Path();
                if (f % 2 == 1 && looked % heard.Count == i)
                {
                    path.wanted = !first.Stands(ear, at, out var struck) ? 0f : asBefore ? WayRound.Wall : WayRound.Metres(ear, at, struck, (a, b) => first.Stands(a, b, out _));
                    if (path.wanted > 0f) wide++;
                }
                path.round = asBefore ? path.wanted : WayRound.Eased(path.round, path.wanted, Dt);
                float longer = 0f;
                watch.Hears(what, t, Db(EarWants.Placed(place, ear, ahead, at, fall, longer, path.round), volume), path.wanted > 0f ? ", something solid before it" : "");
            }

            body.Step(Dt, runs, false, swims && pace > 0f, 0f);
            if (body.Breathes(laid)) Touch("a breath", t);
            if (body.Pulled(laid, wind)) Touch("a cloak", t);
            if (swims)
            {
                gait.Rested();
                swum += going.magnitude;
                if (swum > DeedRecipes.SwimStroke)
                {
                    swum = 0f;
                    Short("a stroke", t, DeedRecipes.Stroke.seconds, 0.9f);
                }
            }
            else if (gait.Goes(Dt, going.magnitude, 0f, Mathf.Atan2(ahead.x, ahead.y) * Mathf.Rad2Deg, out float speed))
            {
                StepsHeard.Lay(laid, new Footfall { on = ground < -0.05f ? FootOn.Wade : FootOn.Sand, speed = speed, turning = gait.Turning, depth = -ground, count = count++ });
                Touch("a step", t);
            }
            if (f % 12 == 0)
                foreach (var colony in colonies)
                    for (int i = 0; i < Math.Min(colony.count, 26); i++)
                    {
                        float every = 5f + 14f * Seeded.Unit(colony.seed, i, 3);
                        long beat = (long)(t / every + Seeded.Unit(colony.seed, i, 4));
                        bool seen = cried.TryGetValue((colony.seed, i), out long last);
                        cried[(colony.seed, i)] = beat;
                        if (!seen || last == beat) continue;
                        Short("a bird's cry", t, WorldRecipes.CriesPlayed[i % 3].seconds);
                    }
        }
        asked = said;
        shaded = wide;
        return watch.cuts;
    }

    [Test]
    public void TenMinutesOnTheFirstIslandAndNoSoundIsCutOff()
    {
        var cuts = Walked(false, out int said, out int shaded);
        TestContext.Out.WriteLine($"{said} short sounds, {shaded} looks with something solid before a sound, {first.solids.Count} solid things");
        foreach (var c in cuts) TestContext.Out.WriteLine(c);
        Assert.Greater(said, 300);
        Assert.Greater(shaded, 50, "the walk goes behind things");
        Assert.IsEmpty(cuts);
    }

    [Test]
    public void TheCheckHearsWhatWasCutOffBefore()
    {
        var cuts = Walked(true, out _, out _);
        foreach (var g in cuts.GroupBy(c => c.Substring(c.IndexOf(": ") + 2).Split(" fell ")[0])) TestContext.Out.WriteLine($"{g.Count()} times {g.Key}, first {g.First()}");
        Assert.Greater(cuts.Count(c => c.Contains("something solid")), 5);
    }
}
