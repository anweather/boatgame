using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The places on the water where a player stands, heard with both ears and no Unity (-ears): the game's own raft and ship sailed on the game's own sea in its own gusts (CoreBoat), what they feel handed to the same rules the game plays by (SeaByEar), and the same minute again as the sounds of today and of -sound-2 with -sound-3 play it. Run by soundrender sea-by-ear <folder> <the sea's banks as WAVs> <-sound-3's banks as WAVs> [only=name]; writes each place three ways, and what fell due and how loud (heard.tsv).
public static class SeaScenes
{
    const int Seed = 1;
    const double Clock = 1000.0;
    const float Step = CoreBody.PhysicsStep, Settle = 25f, Volume = 0.7f;

    public sealed class Place
    {
        public string name, said;
        public float strength, gusts = 0.15f, off = 60f, seconds = 45f, set = 1f, swell = -1f;
        public bool ship, moored, below;
        public Func<float, float> heading = _ => 0f;
        public Func<float, float> wind;
    }

    public static readonly Place[] All =
    {
        new() { name = "1-oar-breeze", said = "at the raft's steering oar, an hour out, a breeze", strength = 1.6f, off = 110f },
        new() { name = "1b-too-high", said = "the raft pointed too high, the luff lifting, borne away again", strength = 1.9f, off = 105f, heading = t => t < 9f ? 0f : t < 25f ? 3.4f * (t - 9f) : t < 30f ? 55f : 0f },
        new() { name = "2-anchor-night", said = "the raft at anchor, a still night, an old swell", strength = 0.2f, gusts = 0f, off = 20f, set = 0f, moored = true, swell = 0.45f },
        new() { name = "2b-anchor-swell", said = "the raft at anchor in a swell", strength = 0.9f, off = 40f, set = 0f, moored = true, swell = 1.1f },
        new() { name = "8-gale", said = "the raft's deck in a gale", strength = 4f, gusts = 0.6f, off = 130f, set = 0.35f, seconds = 60f },
        new() { name = "8b-great-storm", said = "the ship's wheel in the great storm", strength = 5.5f, gusts = 1f, off = 40f, set = 0f, ship = true, seconds = 60f },
        new() { name = "9-below-deck", said = "below the ship's deck at night, a fresh breeze", strength = 2f, off = 70f, set = 0.8f, ship = true, below = true },
        new() { name = "9b-below-gale", said = "below the ship's deck in a gale", strength = 4f, gusts = 0.6f, off = 60f, set = 0.2f, ship = true, below = true },
    };

    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => true;
        public float Steer { get; set; }
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    static string banks, old;

    static float[] Clip(string key, Func<float[]> make)
    {
        Lazy<float[]> made;
        lock (lazies) made = lazies.TryGetValue(key, out var l) ? l : lazies[key] = new Lazy<float[]>(make);
        return made.Value;
    }

    static readonly Dictionary<string, Lazy<float[]>> lazies = new();

    static float[] Bank(string name) => Clip("bank " + name, () => Track.ReadWav(Path.Combine(banks, name + ".wav")));

    static float[] LoopOf(EarLoop loop)
    {
        var plan = SeaTakes.Of(loop);
        return Clip("loop " + plan.name, () => PartsMixer.Loop(plan, Bank(plan.name), Noise.Rate));
    }

    public static int Render(string folder, string seaBanks, string oldBanks, string only)
    {
        banks = seaBanks;
        old = oldBanks;
        Directory.CreateDirectory(folder);
        var places = All.Where(p => only == null || p.name.Contains(only)).ToArray();
        var said = new string[places.Length];
        Parallel.For(0, places.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i => said[i] = One(places[i], folder));
        var lines = new List<string> { "place\tnow dB\tbefore dB\tnew dB\tnew's quietest second\tloudest second\twhat fell due a minute\tthe loops, dB\tmost takes at once\tms a step" };
        lines.AddRange(said);
        File.WriteAllLines(Path.Combine(folder, only == null ? "heard.tsv" : $"heard-{only}.tsv"), lines);
        Console.WriteLine(string.Join("\n", lines));
        return 0;
    }

    static string One(Place p, string folder)
    {
        var weather = SeaWeather.OfWind(p.strength);
        weather.gusts = p.gusts;
        weather.windToward = new Vector2(0f, 1f);
        weather.swellToward = new Vector2(0.35f, 1f);
        if (p.swell >= 0f) weather.swellHeight = p.swell;
        if (p.strength < 0.5f) weather.still = 1f;
        var waves = new SeaWaves();
        waves.Build(Seed, weather);
        waves.Advance(Clock);
        var sea = new OpenSea(waves) { strength = weather.windStrength };
        var d = p.ship ? BoatDesign.Ship : BoatDesign.Raft;
        var b = new CoreBoat(d, sea, Vector3.zero, p.off) { time = Clock };
        var hand = new Hand { Place = p.ship ? ShipPlan.Helm : new Vector3(0f, 0f, -1.2f) };
        b.crew.Add(hand);
        b.LayOnSea();
        b.time = Clock - Settle;
        var gusts = new WindGusts();
        float GustAt(Vector3 at)
        {
            gusts.Set(Seed, b.time);
            return gusts.At(at, weather.gusts);
        }
        b.windAt = at => weather.Wind * GustAt(at);
        b.step.SetAll(p.set);
        if (p.moored)
        {
            b.step.tied = true;
            b.step.painterCleat = new Vector3(0f, 0f, d.length * 0.5f);
            b.step.post = b.body.position + b.body.Forward * (d.length * 0.5f + 5f);
            b.step.tieLength = 5f;
        }
        var earLocal = p.below ? new Vector3(0.6f, ShipPlan.Rooms[0].floor + 0.8f, 2f) : hand.Place + new Vector3(0f, 1.55f, 0f);
        var ears = new SeaByEar();
        var felt = new BoatFelt { here = true };
        felt.Shape(d.awash, d.length, d.beam, d.mastForward, WaterlineOf(b));
        var mix = new NewMix(p.seconds);
        var today = new OldMix(p.seconds, false, old);
        var before = new OldMix(p.seconds, true, old);
        var drift = WindGusts.Drift(Seed);
        double from = Clock;
        int total = (int)((Settle + p.seconds) / Step);
        float sinceTurn = 0f;
        long spent = 0;
        int steps = 0;
        var trace = new List<string> { "t\tair\tangle\tset\troll\tpitch\tway\tflutter\tgust" };
        for (int i = 0; i < total; i++)
        {
            float t = (float)(b.time - from);
            foreach (var s in b.step.Sails) s.sheet = Mathf.MoveTowards(s.sheet, p.name.StartsWith("1b") && t > 8f ? s.sheet : s.BestSheet(), 40f * Step);
            float wants = p.off + p.heading(t), err = Mathf.DeltaAngle(b.Yaw, wants), turning = b.body.angularVelocity.y * Mathf.Rad2Deg;
            float rudder = Mathf.Clamp(1.2f * err - 1.5f * turning, -30f, 30f);
            hand.Steer = Mathf.Clamp((rudder - b.step.Rudder.set) / 6f, -1f, 1f);
            b.Tick(Step);
            sinceTurn += Step;
            if (sinceTurn < 1f / TwoEars.Turns) continue;
            float dt = sinceTurn;
            sinceTurn = 0f;
            t = (float)(b.time - from);
            var ear = b.body.TransformPoint(earLocal);
            felt.Water(b.sea.SampleMany, b.body.LocalToWorld, b.body.WorldCenterOfMass, b.body.velocity, b.body.angularVelocity);
            felt.Rig(b.step.MastBroken, b.step.MastStrain, StrainSign.MastCreak(b.step.MastStrain), b.step.Rudder.angle);
            foreach (var s in b.step.Sails) felt.Cloth(s.area, s.set, s.ApparentWind, s.Boom, s.Force, s.AngleOfAttack);
            var wind = weather.Wind;
            float over = b.sea.HeightAt(ear);
            var crest = Breakers.CrestVelocity(waves);
            var sf = new SeaFelt
            {
                ear = ear, wind = wind, crestVelocity = crest, strength = weather.windStrength, hs = waves.SignificantHeight, over = over,
                ahead = b.sea.HeightAt(ear - crest * OpenSeaHeard.ComingAhead), below = p.below ? 1f : 0f, ashore = 1f, flying = -1f,
                gustAtEar = GustAt(SeaByEar.GustAsked(ear, drift, SeaByEar.EarsLead)), gustAtRig = GustAt(SeaByEar.GustAsked(ear, drift, SeaByEar.EarsLead + SeaByEar.RigLead)),
                gustFar = GustAt(SeaByEar.FarGustAsked(ear, wind)),
            };
            long began = System.Diagnostics.Stopwatch.GetTimestamp();
            ears.Step(felt, sf, b.sea.BreakingMany, b.time, dt);
            spent += System.Diagnostics.Stopwatch.GetTimestamp() - began;
            steps++;
            if (t < 0f) continue;
            mix.Hear(ears, ear, b.body.rotation, t, dt);
            var old1 = new OldMix.Felt { air = (wind * GustAt(ear) - b.body.velocity).magnitude, airAhead = (wind * sf.gustAtEar - b.body.velocity).magnitude, gustAhead = sf.gustAtEar, hs = sf.hs, strength = sf.strength, through = felt.through.magnitude, slam = b.step.Slam, luffing = b.step.Sail.Luffing, set = b.step.Sail.set, sailAir = felt.air, mast = felt.mastStrain, mastAt = b.body.TransformPoint(new Vector3(0f, 1.6f, d.mastForward)), ear = ear, facing = b.body.rotation, length = d.length };
            today.Hear(old1, t, dt);
            before.Hear(old1, t, dt);
            if ((int)(t * 4) != (int)((t - dt) * 4)) trace.Add(string.Format(CultureInfo.InvariantCulture, "{0:0.00}\t{1:0.0}\t{2:0}\t{3:0.0}\t{4:0.0}\t{5:0.0}\t{6:0.00}\t{7:0.00}\t{8:0.00}", t, felt.air, felt.angle, felt.set, felt.roll, felt.pitch, felt.through.z, ears.loops[(int)EarLoop.Flutter].loud, sf.gustAtEar));
        }
        var n = mix.Done();
        var o = today.Done();
        var f = before.Done();
        o.Write(Path.Combine(folder, p.name + "-now.wav"));
        f.Write(Path.Combine(folder, p.name + "-before.wav"));
        n.Write(Path.Combine(folder, p.name + "-new.wav"));
        File.WriteAllLines(Path.Combine(folder, p.name + ".trace.tsv"), trace);
        File.WriteAllLines(Path.Combine(folder, p.name + ".due.tsv"), mix.due);
        var secs = Enumerable.Range(0, (int)p.seconds).Select(k => n.Db(k, k + 1)).ToArray();
        string counts = string.Join(" ", mix.counts.OrderBy(k => k.Key).Select(k => $"{k.Key}:{k.Value * 60f / p.seconds:0}"));
        return string.Format(CultureInfo.InvariantCulture, "{0}\t{1:0.0}\t{2:0.0}\t{3:0.0}\t{4:0.0}\t{5:0.0}\t{6}\t{7}\t{8}\t{9:0.000}", p.name, o.Db(), f.Db(), n.Db(), secs.Min(), secs.Max(), counts, mix.Loudest(), mix.Most, 1000.0 * spent / steps / System.Diagnostics.Stopwatch.Frequency);
    }

    static float WaterlineOf(CoreBoat b) => -b.water.Afloat(b.body.mass);

    sealed class NewMix
    {
        readonly TwoEars two;
        readonly float[] loud = new float[SeaByEar.LoopCount], pitch = new float[SeaByEar.LoopCount];
        readonly TwoEars.Voice[,] voices = new TwoEars.Voice[SeaByEar.LoopCount, 2];
        readonly double[] powers = new double[SeaByEar.LoopCount];
        int turns;
        readonly List<double> ends = new();
        public int Most { get; private set; }
        public readonly Dictionary<EarSound, int> counts = new();
        public readonly List<string> due = new() { "t\tsound\tloud at the ear\tpitch\ttake" };

        public NewMix(float seconds)
        {
            two = new TwoEars(seconds);
            for (int i = 0; i < SeaByEar.LoopCount; i++)
            {
                var clip = LoopOf((EarLoop)i);
                for (int k = 0; k < 2; k++) voices[i, k] = new TwoEars.Voice { clip = clip, at = k * clip.Length / 2 + ((EarLoop)i == EarLoop.Coming ? clip.Length / 3 : 0) };
                pitch[i] = 1f;
            }
        }

        public void Hear(SeaByEar ears, Vector3 ear, Quaternion facing, float t, float dt)
        {
            float k = turns == 0 ? 1f : 1f - Mathf.Exp(-dt / 0.15f);
            turns++;
            for (int i = 0; i < SeaByEar.LoopCount; i++)
            {
                var v = ears.loops[i];
                loud[i] = Mathf.Lerp(loud[i], v.loud * Volume, k);
                pitch[i] = Mathf.Lerp(pitch[i], v.pitch, k);
                if (SeaTakes.Wide((EarLoop)i))
                {
                    for (int s = 0; s < 2; s++)
                    {
                        var (l, r) = TwoEars.Sided(s == 0 ? -SeaTakes.Broad : SeaTakes.Broad);
                        voices[i, s].turns.Add((l * loud[i] * 0.7071f, r * loud[i] * 0.7071f, pitch[i]));
                    }
                }
                else
                {
                    var (l, r) = TwoEars.Panned(ear, facing, v.at);
                    float g = loud[i] * TwoEars.Fall(SeaTakes.NearOfALoop, SeaTakes.FarOfALoop, (v.at - ear).magnitude);
                    voices[i, 0].turns.Add((l * g, r * g, pitch[i]));
                }
                powers[i] += loud[i] * loud[i];
            }
            foreach (var s in ears.shots.due)
            {
                var takes = SeaTakes.Of(s.sound);
                int take = SeaTakes.TakeOf(s.sound, s.count);
                float g = s.loud * takes.level * Volume * TwoEars.Fall(takes.near, takes.far, (s.at - ear).magnitude);
                var (l, r) = TwoEars.Panned(ear, facing, s.at);
                two.Once(Bank(takes.bank), takes.Start(take), takes.lengths[take], t, s.pitch, l * g, r * g);
                ends.RemoveAll(e => e <= t);
                ends.Add(t + takes.lengths[take] / (double)Noise.Rate / s.pitch);
                Most = Math.Max(Most, ends.Count);
                counts[s.sound] = counts.TryGetValue(s.sound, out int c) ? c + 1 : 1;
                due.Add(string.Format(CultureInfo.InvariantCulture, "{0:0.00}\t{1}\t{2:0.000}\t{3:0.00}\t{4}", t, s.sound, g, s.pitch, take));
            }
        }

        public string Loudest() => string.Join(" ", Enumerable.Range(0, SeaByEar.LoopCount).Select(i => ((EarLoop)i, db: 10 * Math.Log10(powers[i] / Math.Max(turns, 1) + 1e-9) - 18)).Where(x => x.db > -70).OrderByDescending(x => x.db).Select(x => $"{x.Item1}:{x.db:0}"));

        public TwoEars Done()
        {
            for (int i = 0; i < SeaByEar.LoopCount; i++)
                for (int k = 0; k < 2; k++)
                    if (voices[i, k].turns.Count > 0) two.Lay(voices[i, k]);
            return two;
        }
    }
}
