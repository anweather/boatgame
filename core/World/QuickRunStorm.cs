// The ship in a great storm over many starts (B338): laid at StormStarts places and moments fixed by the seed, on the great storm's sea with a storm's gusts (capped, WindGusts.MostOfTheWind), lying along the sea's surface and moving with its water, then left 12 minutes four ways (beam-on with nobody pumping, beam-on with two at the pumps, held head to sea, her sea anchor streamed by a hand from beam-on): the share lost, when, and what her RollWatch said in the minutes before.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static partial class QuickRun
{
    public const int StormStarts = 24, StartsFrom = 3380;
    public const float StormStartsAcross = 4000f, StormStartsWithin = 600f, StormGusts = 1f, WatchEvery = 10f;

    public static readonly (string name, float off, bool cone, int pumpers, bool held)[] StormStartWays =
    {
        ("left lying beam-on, nobody pumping", 90f, false, 0, true),
        ("lying beam-on, two at the pumps", 90f, false, 2, true),
        ("held head to sea, nobody pumping", 0f, false, 0, true),
        ("her sea anchor streamed from beam-on, nobody pumping", 90f, true, 0, false),
    };

    public static (Vector3 at, double clock) StormStart(int i) => (
        new Vector3((Seeded.Unit(Seed, StartsFrom + i, 0) - 0.5f) * StormStartsAcross, 0f, (Seeded.Unit(Seed, StartsFrom + i, 1) - 0.5f) * StormStartsAcross),
        TourClock + Seeded.Unit(Seed, StartsFrom + i, 2) * StormStartsWithin);

    public readonly struct Watched
    {
        public readonly float t, rollRms, rollMost, rollRmsBefore, shipping, water, fill, offTheSea;

        public Watched(float t, RollWatch w, float offTheSea)
        {
            this.t = t;
            this.offTheSea = offTheSea;
            rollRms = w.RollRms;
            rollMost = w.RollMost;
            rollRmsBefore = w.RollRmsBefore;
            shipping = w.Shipping;
            water = w.Water;
            fill = w.Fill;
        }
    }

    public sealed class StormFate
    {
        public int way, start;
        public Vector3 at;
        public double clock;
        public float lostAt = -1f, rollMost, water;
        public bool filled;
        public readonly List<Watched> watched = new List<Watched>();
        public bool Lived => lostAt < 0f;

        public Watched Before(float seconds)
        {
            if (watched.Count == 0) return default;
            return At((Lived ? watched[watched.Count - 1].t : lostAt) - seconds);
        }

        public Watched At(float t)
        {
            var best = watched.Count > 0 ? watched[0] : default;
            foreach (var w in watched)
                if (w.t <= t + 1e-3f) best = w;
            return best;
        }
    }

    public static SeaWeather StormSea(float gusts = StormGusts)
    {
        var w = HeavyWeather(Seas[Seas.Length - 1].wind, 0f);
        w.gusts = gusts;
        return w;
    }

    public static SeaWeather LyingWeather(int sea)
    {
        var w = HeavyWeather(Seas[sea].wind, 0f);
        if (Seas[sea].wind >= Breakers.StormStrength) w.gusts = StormGusts;
        return w;
    }

    public static void Gusty(CoreBoat b, SeaWeather w)
    {
        b.wind = w.Wind;
        if (w.gusts <= 0f) return;
        var gusts = new WindGusts();
        b.windAt = p =>
        {
            gusts.Set(Seed, b.time);
            return w.Wind * gusts.At(p, w.gusts);
        };
    }

    public static void LayAlong(CoreBoat b)
    {
        var at = b.body.position;
        var turned = Quaternion.Euler(0f, b.Yaw, 0f);
        Vector3 ahead = turned * Vector3.forward * b.design.length, beside = turned * Vector3.right * b.design.beam;
        var along = ahead + Vector3.up * (b.sea.HeightAt(at + ahead * 0.5f) - b.sea.HeightAt(at - ahead * 0.5f));
        var across = beside + Vector3.up * (b.sea.HeightAt(at + beside * 0.5f) - b.sea.HeightAt(at - beside * 0.5f));
        b.body.rotation = Quaternion.LookRotation(along, Vector3.Cross(along, across));
        b.LayOnSea();
        b.body.velocity = b.sea.waves.Sample(new Vector2(at.x, at.z)).velocity;
    }

    public static StormFate ShipFromStart(int way, int start, float gusts = StormGusts, float seconds = ShipLieSeconds, float water = 0f, System.Action<CoreBoat, float> each = null)
    {
        var (_, off, cone, pumpers, held) = StormStartWays[way];
        var (at, clock) = StormStart(start);
        var w = StormSea(gusts);
        var sea = SeaOf(w);
        sea.waves.Advance(clock);
        var headToSea = new Vector3(0f, 0f, -1f);
        var b = SeaBoat(3, sea, Yaw(Quaternion.Euler(0f, off, 0f) * headToSea));
        b.body.position = new Vector3(at.x, b.body.position.y, at.z);
        LayAlong(b);
        b.step.Bilge.Pour(water);
        b.time = clock;
        Gusty(b, w);
        b.step.SetAll(0f);
        b.design.portsShutThemselves = false;
        b.step.PortsShut = true;
        b.body.freezeYaw = held;
        b.body.holdHeading = held;
        Hand hand = null;
        if (cone)
        {
            var post = PostOf(b.design);
            b.step.Anchor.cleat = post;
            b.step.SeaAnchor.cleat = post;
            hand = new Hand { Place = post + new Vector3(0f, 0f, -0.6f) };
            b.crew.Add(hand);
        }
        var r = new StormFate { way = way, start = start, at = at, clock = clock };
        int every = Mathf.RoundToInt(WatchEvery / Dt);
        for (int i = 0; i < Mathf.RoundToInt(seconds / Dt); i++)
        {
            if (hand != null) hand.Anchoring = b.step.SeaAnchor.Out < b.step.SeaAnchor.line ? 1f : 0f;
            Hands(b, b.step.Bilge.Fill > 0.01f ? pumpers : 0);
            b.Tick(Dt);
            float t = (i + 1) * Dt;
            each?.Invoke(b, t);
            r.rollMost = Mathf.Max(r.rollMost, Mathf.Abs(Heeled(b.body)));
            r.water = Mathf.Max(r.water, b.step.Bilge.Fill);
            if ((i + 1) % every == 0) r.watched.Add(new Watched(t, b.step.Watch, Vector3.Angle(Vector3.ProjectOnPlane(b.body.Forward, Vector3.up), headToSea)));
            bool over = b.body.Up.y < 0.17f, filled = b.step.Bilge.Swamped;
            if (!over && !filled && !float.IsNaN(b.body.position.y)) continue;
            r.lostAt = t;
            r.filled = filled && !over;
            break;
        }
        return r;
    }

    public readonly struct StormRun
    {
        public readonly int way, start;
        public readonly float seconds, water;

        public StormRun(int way, int start, float seconds, float water = 0f)
        {
            this.way = way;
            this.start = start;
            this.seconds = seconds;
            this.water = water;
        }
    }

    public static List<StormRun> FromStarts(int way, int starts, float seconds, float water = 0f) =>
        Enumerable.Range(0, starts).Select(i => new StormRun(way, i, seconds, water)).ToList();

    public static List<StormFate> ShipSails(List<StormRun> runs, float gusts = StormGusts)
    {
        var fates = new StormFate[runs.Count];
        var options = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = System.Environment.ProcessorCount };
        var each = System.Collections.Concurrent.Partitioner.Create(Enumerable.Range(0, runs.Count), System.Collections.Concurrent.EnumerablePartitionerOptions.NoBuffering);
        System.Threading.Tasks.Parallel.ForEach(each, options, k => fates[k] = ShipFromStart(runs[k].way, runs[k].start, gusts, runs[k].seconds, runs[k].water));
        return fates.ToList();
    }

    public static List<StormFate> ShipOverStarts(int way, float gusts = StormGusts, int starts = StormStarts, float seconds = ShipLieSeconds) =>
        ShipSails(FromStarts(way, starts, seconds), gusts);

    public static float SecondsLeftAlone(List<StormFate> fromDry, List<StormFate> laden, float seconds, float water) =>
        water * seconds / fromDry.Average(f => f.At(seconds).water) + Middle(laden);

    public static float Middle(List<StormFate> fates)
    {
        var times = fates.Select(f => f.Lived ? float.PositiveInfinity : f.lostAt).OrderBy(x => x).ToList();
        int n = times.Count;
        if (n == 0) return float.PositiveInfinity;
        return n % 2 == 1 ? times[n / 2] : (times[n / 2 - 1] + times[n / 2]) * 0.5f;
    }

    static string Minutes(float s) => float.IsInfinity(s) ? "lived" : string.Format(Inv, "{0:0.0} min", s / 60f);

    public static string StormLine(List<StormFate> fates)
    {
        var lost = fates.Where(f => !f.Lived).Select(f => f.lostAt).OrderBy(x => x).ToList();
        string name = StormStartWays[fates[0].way].name;
        if (lost.Count == 0)
            return string.Format(Inv, "B338 the ship {0} in a great storm, {1} starts: lost in 0; rolled {2:0} at most", name, fates.Count, fates.Max(f => f.rollMost));
        return string.Format(Inv, "B338 the ship {0} in a great storm, {1} starts: lost in {2} ({3:P0}; {4} filled), the first at {5}, the middle start {6}, the last lost at {7}; each start's minutes: {8}",
            name, fates.Count, lost.Count, (float)lost.Count / fates.Count, fates.Count(f => f.filled), Minutes(lost[0]), Minutes(Middle(fates)), Minutes(lost[lost.Count - 1]),
            string.Join(" ", fates.Select(f => f.Lived ? "-" : (f.lostAt / 60f).ToString("0.0", Inv))));
    }

    public static string WarningLine(List<StormFate> fates)
    {
        var lost = fates.Where(f => !f.Lived && f.lostAt > 300f).ToList();
        var lived = fates.Where(f => f.Lived).ToList();
        string Said(IEnumerable<Watched> ws)
        {
            var l = ws.ToList();
            if (l.Count == 0) return "none";
            return string.Format(Inv, "roll {0:0} rms ({1:0} the minute before), {2:0} at most, water coming aboard {3:P0} of the minute, {4:0.0} m3 in her",
                l.Average(x => x.rollRms), l.Average(x => x.rollRmsBefore), l.Average(x => x.rollMost), l.Average(x => x.shipping), l.Average(x => x.water));
        }
        return string.Format(Inv, "B338 what her crew sees, {0} ({1} lost after 5 minutes, {2} lived): 5 minutes before she goes {3}; 2 minutes before {4}; 1 minute before {5}; the starts she lived, at 12 minutes {6}",
            StormStartWays[fates[0].way].name, lost.Count, lived.Count, Said(lost.Select(f => f.Before(300f))), Said(lost.Select(f => f.Before(120f))), Said(lost.Select(f => f.Before(60f))), Said(lived.Select(f => f.Before(0f))));
    }
}
