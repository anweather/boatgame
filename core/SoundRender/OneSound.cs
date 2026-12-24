using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// All the parts of -ears heard at once by one pair of ears, with no Unity (all by ear): fifty times a second the ears move or are carried by a boat truly sailed (CoreBoat), what stands round them is felt by rays (EarPlace), and the game's own rules say what is heard: the sea, the wind and the boat (SeaByEar), the surf wave by wave (SurfHeard, Truly), the rain and what it falls on (RainOn), the groves (Groves), the living of a village or a town (LivingHeard, LivingTalk), a town's own recordings (TownHearing), and whatever the place's script asks for (Voyage); every voice goes its own way to the two ears (EarPath), into the room (RoomEcho), through the pool of forty (WhichPlays) and under the ceiling (SoftCeiling), and each voice group is kept apart for the measures.
public sealed class OneSound
{
    public const int Rate = Noise.Rate, Frame = 441, Seed = 1;
    public const float Dt = 0.02f, Volume = 0.7f;
    const double Clock = 1000.0;

    public sealed class Boats
    {
        public bool ship, moored, below;
        public float off = 110f, strength = 2f, gusts = 0.15f, swell = -1f, turnsAt = 1e9f;
        public Vector3 from;
        public Func<float, float> set = _ => 1f, oars = _ => 0f, heading = _ => 0f;
    }

    public sealed class Land
    {
        public EarScene scene = new();
        public Func<float, (Vector3 at, float facing)> walk;
        public bool rides, line;
        public ILivingPlace living;
        public double clock;
        public Action<double> stand;
        public Action<double, List<LivingTalk.Speaker>> speakers;
        public TownSounds town;
        public Vector3 townEar;
        public Func<Vector2, Stuff> under;
        public float strength = 1f;
    }

    sealed class Voice
    {
        public string group, name;
        public float[] clip;
        public bool loops, ends, ofTheBoat, workedOut, onThings;
        public double at, until, clock;
        public float loud, pitch = 1f, near, far, steep = 1f, topHz = Farness.OpenHz, longer;
        public double x1, x2, y1, y2;
        public float lowCut;
        public bool walled, fine;
        public AllRound bed;
        public Vector3? where;
        public Vector2 from;
        public Func<double, Vector3> moves;
        public Func<double, float> loudAt, pitchAt;
        public int matters, looked;
        public EarPath path = new(Rate, false);
        public NeverTwice wander;
        public HeardStretch now, before;
        public Voice cutBy;
    }

    readonly Voyage.Place p;
    readonly Voyage.Scene script;
    readonly Banks banks;
    readonly List<Voice> loops = new(), shots = new();
    readonly Dictionary<string, float[]> into = new();
    readonly SceneMixed made;
    readonly int frames;
    readonly float[] mono = new float[Frame], send = new float[Frame];
    readonly EarHit[] hits = new EarHit[EarRays.Count];
    EarPlace place = EarPlace.Outdoors;
    EarScene scene;
    Vector3 ear;
    Vector2 ahead = Vector2.up;
    int played;

    public sealed class Banks
    {
        public readonly string root;
        public readonly Voyage.Clips clips;
        public HeldSamples touch;
        public LivingClips living;

        public Banks(string root, Voyage.Clips clips)
        {
            this.root = root;
            this.clips = clips;
            touch = HeldSamples.Of(Track.ReadWav(Path.Combine(root, "touch.wav")));
            string living = Path.Combine(root, "living");
            SpokenBits.Here = new SpokenBits(File.ReadAllText(Path.Combine(living, SpokenBits.MarksFile + ".txt")), HeldSamples.Of(Wav("living/" + SpokenBits.File)));
            this.living = new LivingClips(File.ReadAllText(Path.Combine(living, "clips.txt")));
        }

        public float[] Wav(string name) => clips.Get("wav " + name, () => Track.ReadWav(Path.Combine(root, name + ".wav")));

        public float[] Sea(EarLoop loop) => clips.Get("sea " + SeaTakes.Of(loop).name, () => Truly.Evened(SeaTakes.Of(loop).name, PartsMixer.Loop(SeaTakes.Of(loop), Wav("sea/" + SeaTakes.Of(loop).name), Rate)));

        public float[] Sea(EarSound sound, int count)
        {
            var plan = SeaTakes.Of(sound);
            int take = SeaTakes.TakeOf(sound, count);
            return clips.Get($"take {plan.bank} {take}", () => Wav("sea/" + plan.bank).AsSpan(plan.Start(take), plan.lengths[take]).ToArray());
        }

        public float[] Place(PartsPlan plan) => clips.Get("place " + plan.name, () => RecordedParts.PlaceLoop(plan, Wav("places/" + plan.name), Rate));

        public float[][] Takes(string name)
        {
            if (!living.all.TryGetValue(name, out var c)) return null;
            return c.takes.Select((t, i) => clips.Get($"living {name} {i}", () => LivingClips.Cut(Wav("living/" + c.bank), t))).ToArray();
        }

        public float[] Touched(List<TouchLaid> laid)
        {
            var into = new float[(int)(TouchMixer.Longest * Rate)];
            int n = TouchMixer.Mix(touch, laid, into);
            return n < 2 ? null : into.AsSpan(0, n).ToArray();
        }
    }

    OneSound(Voyage.Place p, Voyage.Scene script, Banks banks)
    {
        this.p = p;
        this.script = script;
        this.banks = banks;
        frames = (int)(p.seconds / Dt);
        made = new SceneMixed { id = p.id, seconds = p.seconds };
    }

    public static SceneMixed Mix(Voyage.Place p, Voyage.Scene script, Banks banks, bool stems) => new OneSound(p, script, banks).Go(stems);

    float[] Into(string group) => into.TryGetValue(group, out var held) ? held : into[group] = new float[frames * Frame * 2];

    Voice Loop(string group, string name, float[] clip, float near = 0f, float far = 0f, AllRound bed = AllRound.None)
    {
        var v = new Voice { group = group, name = name, clip = clip, loops = true, near = near, far = far, bed = bed, until = double.PositiveInfinity, ofTheBoat = OfTheBoat(group) };
        int seed = 100 * (Array.IndexOf(Voyage.All, p) + 1) + loops.Count + 1;
        if (clip.Length >= NeverTwice.Worth * Rate)
        {
            v.wander = new NeverTwice(seed, clip.Length / (double)Rate);
            v.now = v.wander.Now;
        }
        loops.Add(v);
        return v;
    }

    static bool OfTheBoat(string group) => group is "Hull" or "Creak" or "Sail";

    Vector3 Rel(float bearing, float distance)
    {
        float a = Mathf.Atan2(ahead.x, ahead.y) + bearing * Mathf.Deg2Rad;
        return ear + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * distance;
    }

    void Once(string group, string name, float[] clip, Vector3? where, float loud, float pitch, float near, float far, double at, int matter = WhichPlays.Usual, bool jigged = false)
    {
        if (clip == null || loud <= 1e-4f) return;
        made.asked++;
        if (!jigged)
        {
            loud *= Truly.Share(group) * NeverTwice.Jig(group, played, 1);
            pitch *= NeverTwice.Jig(group, played++, 0);
        }
        float gain = loud * (where is { } from ? Farness.Fall(near, far, (from - ear).magnitude) : 1f);
        if (!WhichPlays.Starts(gain))
        {
            made.silent++;
            return;
        }
        var busy = shots.Where(s => !s.ends).ToArray();
        int matters = WhichPlays.Matters(group, matter);
        if (busy.Length >= VoyageMix.Pool)
        {
            var now = Array.ConvertAll(busy, s => new Playing { loud = s.loud * (s.where is { } w ? Farness.Fall(s.near, s.far, (w - ear).magnitude) : 1f), gone = (float)s.clock, lasts = s.clip.Length / (float)Rate, matters = s.matters });
            int gives = WhichPlays.GivesWay(now, busy.Length, gain, matters);
            made.cut++;
            made.fates.Add($"{made.id}\t{at:0.00}\t{name}\t{Noise.Db(gain):0}\t{(gives < 0 ? "never started: every voice was busy" : "cut " + busy[gives].name)}");
            if (gives < 0) return;
            busy[gives].ends = true;
        }
        made.started++;
        made.most = Math.Max(made.most, Math.Min(busy.Length + 1, VoyageMix.Pool));
        made.shots.Add($"{made.id}\t{at:0.000}\t{group}\t{name}\t{pitch:0.000}\t{Noise.Db(gain):0.0}");
        shots.Add(new Voice { group = group, name = name, clip = clip, at = at, where = where, loud = Mathf.Clamp01(loud), pitch = Mathf.Clamp(pitch, 0.3f, 2.5f), near = near, far = where.HasValue ? far : 0f, matters = matters, ofTheBoat = OfTheBoat(group), bed = group == "Thunder" ? AllRound.Sky : AllRound.None });
    }

    CoreBoat boat;
    SeaWaves waves;
    SeaWeather weather;
    readonly SeaByEar sea = new();
    readonly BoatFelt felt = new();
    readonly WindGusts gusts = new();
    readonly Voice[] seaLoops = new Voice[SeaByEar.LoopCount];
    Hand hand;
    Vector3 earLocal;
    double sailed;

    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => true;
        public float Steer { get; set; }
        public float Throttle => 0f;
        public float OarPort { get; set; }
        public float OarStarboard { get; set; }
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    float Gust(Vector3 at, double t)
    {
        gusts.Set(Seed, Clock + 400.0 * (Array.IndexOf(Voyage.All, p) + 1) + t);
        return gusts.At(at, p.boat?.gusts ?? p.gusty);
    }

    void Launch()
    {
        var b = p.boat;
        weather = SeaWeather.OfWind(b?.strength ?? p.land?.strength ?? Voyage.Scene.Strength(script.Air(0.0)));
        weather.gusts = b?.gusts ?? p.gusty;
        float toward = -(b?.off ?? 0f) * Mathf.Deg2Rad;
        weather.windToward = new Vector2(Mathf.Sin(toward), Mathf.Cos(toward));
        weather.swellToward = new Vector2(Mathf.Sin(toward + 0.35f), Mathf.Cos(toward + 0.35f));
        if (b == null) return;
        if (b.swell >= 0f) weather.swellHeight = b.swell;
        if (b.strength < 0.5f) weather.still = 1f;
        waves = new SeaWaves();
        waves.Build(Seed, weather);
        waves.Advance(Clock);
        var open = new OpenSea(waves) { strength = weather.windStrength };
        var d = b.ship ? BoatDesign.Ship : BoatDesign.Raft;
        boat = new CoreBoat(d, open, b.from, 0f) { time = Clock };
        hand = new Hand { Place = b.ship ? ShipPlan.Helm : new Vector3(0f, 0f, -1.2f) };
        boat.crew.Add(hand);
        boat.LayOnSea();
        const float settle = 25f;
        boat.time = Clock - settle;
        sailed = -settle;
        boat.windAt = at => weather.Wind * (Gust(at, boat.time - Clock) * script.Air(Math.Max(0.0, boat.time - Clock)) / Mathf.Max(script.Air(0.0), 0.1f));
        if (b.moored)
        {
            boat.step.tied = true;
            boat.step.painterCleat = new Vector3(0f, 0f, d.length * 0.5f);
            boat.step.post = boat.body.position + boat.body.Forward * (d.length * 0.5f + 5f);
            boat.step.tieLength = 5f;
        }
        earLocal = b.below ? new Vector3(0.6f, ShipPlan.Rooms[0].floor + 0.8f, 2f) : hand.Place + new Vector3(0f, 1.55f, 0f);
        felt.here = true;
        felt.Shape(d.awash, d.length, d.beam, d.mastForward, -boat.water.Afloat(boat.body.mass));
        while (sailed < 0.0) Sail(0f);
        var home = boat.body.position;
        boat.body.position = new Vector3(b.from.x, home.y, b.from.z);
    }

    void Sail(float t)
    {
        var b = p.boat;
        boat.step.SetAll(b.set(t));
        foreach (var s in boat.step.Sails) s.sheet = Mathf.MoveTowards(s.sheet, t > b.turnsAt ? s.sheet : s.BestSheet(), 40f * CoreBody.PhysicsStep);
        hand.OarPort = hand.OarStarboard = b.oars(t);
        float err = Mathf.DeltaAngle(boat.Yaw, b.heading(t)), turning = boat.body.angularVelocity.y * Mathf.Rad2Deg, rudder = Mathf.Clamp(1.2f * err - 1.5f * turning, -30f, 30f);
        hand.Steer = Mathf.Clamp((rudder - boat.step.Rudder.set) / 6f, -1f, 1f);
        boat.Tick(CoreBody.PhysicsStep);
        sailed += CoreBody.PhysicsStep;
    }

    void Sea(double t)
    {
        float below = p.boat is { below: true } ? 1f : 0f, windy = script.Air(t);
        var wind = weather.Wind.normalized * windy;
        var crest = waves != null ? Breakers.CrestVelocity(waves) : Vector3.zero;
        float strength = Voyage.Scene.Strength(windy), hs = waves?.SignificantHeight ?? p.waves;
        var drift = WindGusts.Drift(Seed);
        if (boat != null)
        {
            felt.Water(boat.sea.SampleMany, boat.body.LocalToWorld, boat.body.WorldCenterOfMass, boat.body.velocity, boat.body.angularVelocity);
            felt.Rig(boat.step.MastBroken, boat.step.MastStrain, StrainSign.MastCreak(boat.step.MastStrain), boat.step.Rudder.angle);
            foreach (var s in boat.step.Sails) felt.Cloth(s.area, s.set, s.ApparentWind, s.Boom, s.Force, s.AngleOfAttack);
        }
        var f = new SeaFelt
        {
            ear = ear, wind = wind, crestVelocity = crest, strength = strength, hs = hs, below = below, walled = place.inside, lee = place.Lee, still = place.Still, ashore = place.SeaHeard * (boat != null ? 1f : SeaRecipes.Ashore(-scene.ground(new Vector2(ear.x, ear.z)))), flying = -1f,
            over = boat != null ? boat.sea.HeightAt(ear) : 0f, ahead = boat != null ? boat.sea.HeightAt(ear - crest * OpenSeaHeard.ComingAhead) : 0f,
            gustAtEar = Gust(SeaByEar.GustAsked(ear, drift, SeaByEar.EarsLead), t), gustAtRig = Gust(SeaByEar.GustAsked(ear, drift, SeaByEar.EarsLead + SeaByEar.RigLead), t), gustFar = Gust(SeaByEar.FarGustAsked(ear, wind), t),
        };
        air = windy * f.gustAtEar;
        CrestsHeard.BreakingAsked breaking = boat != null ? boat.sea.BreakingMany : (_, n, held) => Array.Clear(held, 0, n);
        sea.Step(felt, f, breaking, Clock + t, Dt);
        for (int i = 0; i < SeaByEar.LoopCount; i++)
        {
            var heard = sea.loops[i];
            var loop = (EarLoop)i;
            if (seaLoops[i] == null)
            {
                if (heard.loud < 1e-3f) continue;
                bool round = SeaTakes.Wide(loop) || loop == EarLoop.Ears;
                seaLoops[i] = Loop(SeaByEarGroups.Of(loop), loop.ToString(), banks.Sea(loop), round ? 0f : SeaTakes.NearOfALoop, round ? 0f : SeaTakes.FarOfALoop, loop == EarLoop.Ears ? AllRound.Wind : round ? AllRound.Sea : AllRound.None);
                if (t < 0.1) seaLoops[i].loud = heard.loud * Volume * NewSounds.Unlifted;
            }
            var v = seaLoops[i];
            v.where = heard.at;
            v.loud = Mathf.Lerp(v.loud, Mathf.Clamp01(heard.loud * Volume * NewSounds.Unlifted * EarLevels.Of(v.group)), 1f - Mathf.Exp(-Dt / 0.15f));
            v.pitch = Mathf.Lerp(v.pitch, heard.pitch, 0.1f);
        }
        foreach (var shot in sea.shots.due)
        {
            var plan = SeaTakes.Of(shot.sound);
            Once(SeaByEarGroups.Of(shot.sound), shot.sound.ToString(), banks.Sea(shot.sound, shot.count), shot.at, shot.loud * plan.level * Volume, shot.pitch, plan.near, plan.far, t);
        }
    }

    float air;
    readonly RainOn rainOn = new();
    readonly Voice[] rains = new Voice[RainOn.Count + 2];

    void Rain(double t)
    {
        float falling = p.rainAt != null ? p.rainAt(t) : p.rain;
        rainOn.Hear(hits, place, falling, Dt);
        float gust = Mathf.Pow(Gust(ear, t), Truly.GustShares);
        for (int k = 0; k < rains.Length; k++)
        {
            bool bed = k >= RainOn.Count;
            float loud = bed ? (k == RainOn.Count ? SeaRecipes.RainLightLoud(falling) : SeaRecipes.RainHeavyLoud(falling)) * gust * Volume * EarLevels.Of("Rain") : rainOn.loud[k] * Truly.RainOnThings * EarLevels.Of("Rain");
            if (rains[k] == null)
            {
                if (loud < 1e-3f) continue;
                var on = (RainOn.On)k;
                rains[k] = bed ? Loop("Rain", k == RainOn.Count ? "light" : "heavy", banks.clips.Get(k == RainOn.Count ? "rain-light" : "rain-heavy"), 0f, 0f, AllRound.Rain) : Loop("Rain", "on " + on, banks.Place(RecordedParts.OfRain(on)));
                if (!bed) (rains[k].onThings, rains[k].topHz, rains[k].pitch) = (true, RainOn.HzOf(on), RainOn.PitchOf(on));
            }
            if (!bed) rains[k].from = rainOn.from[k];
            rains[k].loud = Mathf.Lerp(rains[k].loud, Mathf.Clamp01(loud), 0.065f);
        }
    }

    readonly SurfLine line = new();
    readonly Voice[] surf = new Voice[SurfLine.Parts];
    static readonly float[] along = { 0f, -28f, 31f, -70f, 78f };

    void Surf(double t)
    {
        bool lined = p.land is { line: true };
        if (!lined && p.surfAt <= 0f && p.surfAtAt == null) return;
        float far = SurfHeard.Far(Mathf.Max(p.surfWaves, p.waves));
        var at = new Vector3[SurfLine.Parts];
        var share = new float[SurfLine.Parts];
        if (lined)
        {
            var flat = new Vector2(ear.x, ear.z);
            int f = (int)Math.Round(t / Dt);
            if (f % 5 == 0) for (int k = 0; k < (f == 0 ? SurfLine.Parts : 1); k++) line.Look(flat, SurfHeard.Reach(p.surfWaves), scene.breaks);
            line.Move(flat, far, f == 0 ? 1f : Dt, SurfHeard.SteepBy(p.surfWaves));
            for (int i = 0; i < at.Length; i++) (at[i], share[i]) = (new Vector3(line.points[i].at.x, 0.5f, line.points[i].at.y), line.points[i].share);
        }
        else
        {
            float d = p.surfAtAt != null ? p.surfAtAt(t) : p.surfAt, bearing = p.surfBearingAt?.Invoke(t) ?? p.surfBearing, all = 0f, most = 0f;
            for (int i = 0; i < at.Length; i++)
            {
                float reach = p.reefWide > 0f ? along[i] * p.reefWide / 78f : along[i], away = Mathf.Sqrt(d * d + reach * reach);
                at[i] = Rel(bearing + Mathf.Atan2(reach, d) * Mathf.Rad2Deg, away);
                at[i].y = 0.5f;
                share[i] = Farness.Fall(SurfLine.Near, far, away, SurfHeard.SteepBy(p.surfWaves));
                all += share[i] * share[i];
                most = Mathf.Max(most, share[i]);
            }
            for (int i = 0; i < at.Length; i++) share[i] *= all > 0f ? most / Mathf.Sqrt(all) : 0f;
        }
        for (int i = 0; i < surf.Length; i++)
        {
            if (surf[i] == null)
            {
                if (share[i] <= 0f) continue;
                surf[i] = Loop("Surf", "surf " + i, banks.clips.Get("surf"), SurfLine.Near, far);
                surf[i].workedOut = false;
                surf[i].steep = 0f;
                surf[i].lowCut = SurfHeard.LowCut(p.surfWaves);
                surf[i].pitch = RecordedParts.Pitch(SurfHeard.Pitch(p.surfWaves));
            }
            float phase = lined ? 0.06f * (Mathf.Sin(at[i].x * 0.11f + at[i].z * 0.05f) + Mathf.Sin(at[i].z * 0.13f - at[i].x * 0.07f)) : 0.0012f * along[i] * (1f + 0.1f * i), behind = (float)Frac(t / p.surfPeriod + phase) - 0.3f;
            surf[i].where = at[i];
            surf[i].loud = Mathf.Lerp(surf[i].loud, Mathf.Clamp01(share[i] * p.sheltered * SurfHeard.Volume(SurfHeard.Crash(behind), p.surfWaves) * EarLevels.Of("Surf")), 0.22f);
        }
    }

    static double Frac(double x) => x - Math.Floor(x);

    readonly Groves.Heard[] held = new Groves.Heard[Groves.Most];
    readonly Voice[] stands = new Voice[Groves.Most];
    readonly double[] creaked = new double[Groves.Most];
    readonly Groves.Stand[] stoodAt = new Groves.Stand[Groves.Most];

    void Woods(double t, int f)
    {
        var flat = new Vector2(ear.x, ear.z);
        if (f % 25 == 0) scene.groves.Choose(flat, held);
        Groves.Blow(held, at => script.Air(t) * Gust(new Vector3(at.x, 0f, at.y), t), f == 0 ? 1f : Dt);
        for (int i = 0; i < held.Length; i++)
        {
            var stand = held[i].stand;
            if (stand != stoodAt[i])
            {
                if (stands[i] != null) stands[i].until = t;
                stands[i] = null;
                stoodAt[i] = stand;
            }
            if (stand == null) continue;
            stands[i] ??= Loop("Wood", "grove " + stand.kind, stand.kind == Groves.Kind.Needle ? banks.clips.Get("needles", () => WoodRecipes.Needles.Looped()) : banks.Place(RecordedParts.OfGrove(stand.kind)), Groves.Near, Groves.Within);
            stands[i].where = new Vector3(stand.at.x, Mathf.Max(scene.ground(stand.at), 0f) + Groves.High, stand.at.y);
            stands[i].loud = Mathf.Clamp01(Groves.Level * held[i].worked * Groves.Flutters(i, Clock + t, held[i].worked) * Truly.Share("Wood"));
            if (!Groves.Creaks(stand, held[i].worked, Clock + t, ref creaked[i], out int nth)) continue;
            var laid = new List<TouchLaid>();
            Groves.Creak(laid, nth);
            Once("Wood", "a tree creaks", banks.Touched(laid), stands[i].where, Groves.CreakLoud * held[i].worked, 1f, Groves.Near, Groves.Within, t);
            stands[i].pitch = Groves.Pitch(held[i].worked);
        }
    }

    readonly LivingHeard living = new();
    readonly LivingTalk talk = new();
    readonly List<LivedStroke> strokes = new();
    readonly List<LivedBed> beds = new();
    readonly List<LivingTalk.Said> said = new();
    readonly List<LivingTalk.Speaker> near = new();
    readonly Dictionary<string, Voice> bedVoices = new();
    readonly Dictionary<string, float> bedWants = new();

    void Lived(double t)
    {
        var l = p.land;
        const double looks = 0.1;
        l.stand?.Invoke(t);
        double clock = l.clock + t;
        living.Between(l.living, ear, clock - looks, clock, strokes);
        living.Beds(l.living, ear, clock, beds);
        foreach (var s in strokes)
        {
            var takes = s.clip.StartsWith("call") ? LivingBeds.Calls(s.clip == "callw", l.living.Seed) : banks.Takes(s.clip);
            if (takes == null || takes.Length == 0) continue;
            Once(s.group, s.clip, takes[s.take % takes.Length], s.at, s.loud, s.pitch, s.near, s.far, t);
        }
        foreach (string key in bedWants.Keys.ToArray()) bedWants[key] = 0f;
        foreach (var b in beds)
        {
            if (!bedVoices.TryGetValue(b.Key, out var v))
            {
                if (b.loud < 1e-3f) continue;
                var clip = b.clip switch { LivingHeard.TalkBed => TalkBed(l.living), LivingHeard.WorkBed => WorkBed(l.living), NightSingers.Clip => banks.clips.Get(NightSingers.One, () => NightSingers.Cricket(banks.Takes(b.clip)[0])), _ => banks.Takes(b.clip)?.FirstOrDefault() };
                if (clip == null) continue;
                bedVoices[b.Key] = v = Loop("Living: beds", b.Key, clip, 1f, 4096f, b.clip == LivingHeard.DawnBirds ? AllRound.Life : AllRound.None);
                if (b.pitch > 0f) (v.pitch, v.fine) = (b.pitch, true);
                v.steep = 0f;
                v.where = b.at;
            }
            bedWants[b.Key] = b.loud * Truly.Share("Living: beds");
            v.where = Vector3.Lerp(v.where.Value, b.at, 0.15f);
        }
        near.Clear();
        l.speakers?.Invoke(clock, near);
        talk.Step(near, ear, said);
        foreach (var s in said) Speak(VoicesMade.Of(s.line), s.at, t);
    }

    void Speak(float[] voice, Vector3 at, double t) => shots.Add(new Voice { group = "Murmur", name = "somebody speaks", clip = voice, at = t, where = at, loud = Mathf.Clamp01(HumRoom.Volume * Truly.Share("Murmur")), near = HumRoom.Near, far = HumRoom.Far, matters = 99 });

    float[] TalkBed(ILivingPlace place) => LivingBeds.Talk(place.Murmurs(LivingBeds.LinesFor(place.People)), banks.Takes("floor-talk")?[0], place.Seed);

    float[] WorkBed(ILivingPlace place)
    {
        var tools = new List<(LivingRow, float[][])>();
        foreach (var r in LivingBeds.Tools(place.Town)) if (banks.Takes(r.clip) is { Length: > 0 } takes) tools.Add((r, takes));
        return LivingBeds.Work(tools, place.Seed);
    }

    readonly Dictionary<string, Voice> townVoices = new();
    readonly HashSet<string> townDone = new(), townNow = new();

    void Town(double t)
    {
        var l = p.land;
        var off = ear - p.landEar;
        var at = new double[] { l.townEar.x + off.x, l.townEar.y, l.townEar.z + off.z };
        townNow.Clear();
        foreach (var h in TownHearing.Heard(l.town, new TownShape(), at, new TownNow { clock = Clock + t, hour = p.hour }))
        {
            if (TownOrLiving.BringsItself(h.clip) || l.town.sounds[h.sound].walks != null) continue;
            var cut = l.town.clips[h.clip];
            var where = ear + new Vector3((float)(h.at[0] - at[0]), (float)(h.at[1] - at[1]), (float)(h.at[2] - at[2]));
            float[] Part(double from, double lasts) => banks.clips.Get($"town {h.clip} {from}", () =>
            {
                var whole = banks.Wav("town/" + Path.GetFileNameWithoutExtension(cut.file));
                int a = Math.Clamp((int)(from * Rate), 0, whole.Length - 1);
                return whole.AsSpan(a, Math.Clamp((int)(lasts * Rate), 1, whole.Length - a)).ToArray();
            });
            townNow.Add(h.Key);
            float loud = (float)h.loud * Truly.Share("Town");
            if (h.stroke)
            {
                if (!townDone.Add(h.Key)) continue;
                shots.Add(new Voice { group = "Town", name = h.clip, clip = Part(cut.takes[h.take][0], cut.takes[h.take][1]), at = t, where = where, loud = loud, pitch = (float)h.pitch, near = 1f, far = 1e6f, workedOut = true, matters = 5 });
                continue;
            }
            if (!townVoices.TryGetValue(h.Key, out var v)) townVoices[h.Key] = v = Loop("Town", h.clip, Part(cut.loopFrom, cut.loopLong), 1f, 1e6f);
            v.workedOut = true;
            v.where = where;
            v.loud = Mathf.Lerp(v.loud, loud, 0.5f);
        }
        foreach (var (key, v) in townVoices) if (!townNow.Contains(key)) v.loud *= 0.5f;
    }

    SceneMixed Go(bool stems)
    {
        scene = p.land?.scene ?? new EarScene { ground = _ => -30f };
        Launch();
        var room = new RoomEcho(Rate);
        RoomMade had = null;
        float leafy = 0f, lee = 0f, over = 0f, seaHeard = 1f;
        var asked = script.all.Where(h => !h.loops).OrderBy(h => h.at).ToList();
        int next = 0;
        foreach (var h in script.all.Where(h => h.loops))
        {
            var v = Loop(h.group, h.name, h.clip, h.near, h.far);
            (v.steep, v.loudAt, v.pitchAt) = (h.steep, h.Loud, h.Pitch);
            v.moves = t => h.fixedPlace && h.placed is { } fixedAt ? fixedAt : Rel(h.bearingAt?.Invoke(t) ?? h.bearing, h.distanceAt?.Invoke(t) ?? h.distance);
        }
        var windFrom = -new Vector2(weather.Wind.x, weather.Wind.z).normalized;
        for (int f = 0; f < frames; f++)
        {
            double t = f * (double)Dt;
            if (boat != null)
            {
                while (sailed < t) Sail((float)t);
                ear = boat.body.TransformPoint(earLocal);
                var fore = boat.body.Forward;
                ahead = new Vector2(fore.x, fore.z).normalized;
            }
            else if (p.land?.walk != null)
            {
                float facing;
                (ear, facing) = p.land.walk((float)t);
                ahead = new Vector2(Mathf.Sin(facing * Mathf.Deg2Rad), Mathf.Cos(facing * Mathf.Deg2Rad));
            }
            else ear = p.landEar;
            var stood = p.land is { rides: true } ? p.landEar : ear;
            var flat = new Vector2(stood.x, stood.z);
            for (int k = 0; k < (f == 0 ? EarRays.Count : EarRays.AFrame); k++)
            {
                int i = EarRays.Next(f * EarRays.AFrame + k);
                hits[i] = EarRays.Leafed(i, scene.Ray(stood, EarRays.Ways[i], EarRays.Reach), leafy);
            }
            if (f % 25 == 0)
            {
                lee = LandRound.Lee(LandRound.Horizon(flat, stood.y, windFrom, scene.ground, 0f, out _, out _));
                seaHeard = 0f;
                for (int b = 0; b < LandRound.Bearings; b++)
                {
                    float a = b * Mathf.PI * 2f / LandRound.Bearings, horizon = LandRound.Horizon(flat, stood.y, new Vector2(Mathf.Sin(a), Mathf.Cos(a)), scene.ground, 0f, out float shore, out _);
                    seaHeard = Mathf.Max(seaHeard, LandRound.SeaOver(horizon, shore));
                }
                over = LandRound.Over(flat, stood.y, scene.ground, 0f);
                leafy = scene.groves.Leafy(flat);
            }
            place = EarPlace.Eased(place, EarPlace.Of(hits, windFrom, leafy, lee, over, seaHeard), f == 0 ? 1f : EarPlace.Share(Dt));
            if (f % 15 == 0)
            {
                var now = RoomMade.Of(hits).Turned(ahead);
                if (!now.Like(had)) room.Now(had = now);
            }
            Sea(t);
            Rain(t);
            Surf(t);
            Woods(t, f);
            if (p.land?.living != null && f % 5 == 0) Lived(t);
            foreach (var (name, v) in bedVoices) v.loud = Mathf.Lerp(v.loud, bedWants[name], t < 0.05 ? 1f : 1f - Mathf.Exp(-Dt / (name.StartsWith("cricket") ? NightSingers.Follows : 0.8f)));
            if (p.land?.town != null && f % 5 == 0) Town(t);
            for (; next < asked.Count && asked[next].at <= t; next++)
            {
                var h = asked[next];
                Once(h.group, h.name, h.clip, h.far > 0f ? h.placed ?? Rel(h.bearing, h.distance) : null, h.loud, h.pitch, h.near, h.far, t, WhichPlays.Usual, true);
            }
            Array.Clear(send, 0, Frame);
            foreach (var v in loops) Heard(v, t, f);
            foreach (var v in shots) Heard(v, t, f);
            shots.RemoveAll(s => s.ends);
            if (had != null)
            {
                var back = new float[Frame * 2];
                room.Run(send, Frame, back, 2);
                Array.Copy(back, 0, Into("Room"), f * Frame * 2, back.Length);
            }
            if (f % 250 == 0) made.told.Add($"{p.id}\t{t:0}\topen {place.open:0.00} roofed {place.roofed:0.00} inside {place.inside:0.00} wind {place.wind:0.00} sea {place.sea:0.00} walls {place.throughWalls:0.00} door {place.throughDoor:0.00} leafy {leafy:0.00}\tair {air:0.0} way {(boat != null ? boat.body.velocity.magnitude : 0f):0.0}");
        }
        return Done(stems);
    }

    readonly float[] block = new float[Frame * 2];

    void Heard(Voice v, double t, int f)
    {
        if (v.loops && t >= v.until) v.loud *= 0.8f;
        if (v.loudAt != null) v.loud = Mathf.Clamp01(v.loudAt(t));
        if (v.pitchAt != null) v.pitch = v.pitchAt(t);
        if (v.moves != null && v.far > 0f) v.where = v.moves(t);
        if (v.loops && v.loud < 1e-5f && v.looked == 0) return;
        bool goes = Read(v);
        if (v.lowCut > 25f) Lighter(v);
        if (!goes) v.ends = true;
        var want = Want(v);
        if (v.looked == 0) v.longer = v.where is { } first && v.far > 0f && !v.workedOut ? Farness.Longer(ear, first, scene.ground) : 0f;
        if (v.where is { } at && v.far > 0f && !v.workedOut && v.bed == AllRound.None && (v.looked == 0 || f % 10 == 0))
        {
            v.longer = Mathf.Lerp(v.longer, p.land is { rides: true } ? 0f : Farness.Longer(ear, at, scene.ground), v.looked == 0 ? 1f : 0.3f);
            v.walled = !v.ofTheBoat && scene.boxes.Count > 0 && (p.land is { rides: true } ? (at - ear).magnitude > 6f : scene.Walled(ear, at));
            if (v.looked == 0) want = Want(v);
        }
        v.looked++;
        want.point *= v.loud;
        want.wide *= v.loud;
        Array.Clear(block, 0, block.Length);
        v.path.Add(mono, Frame, block, 2, want, send);
        var held = Into(v.group);
        int from = f * Frame * 2;
        for (int i = 0; i < block.Length; i++) held[from + i] += block[i];
    }

    void Lighter(Voice v)
    {
        double w = 2.0 * Math.PI * v.lowCut / Rate, alpha = Math.Sin(w) / Math.Sqrt(2.0), c = Math.Cos(w), a0 = 1.0 + alpha, b = (1.0 + c) * 0.5 / a0, a1 = -2.0 * c / a0, a2 = (1.0 - alpha) / a0;
        for (int i = 0; i < Frame; i++)
        {
            double x = mono[i], y = b * (x - 2.0 * v.x1 + v.x2) - a1 * v.y1 - a2 * v.y2;
            (v.x2, v.x1, v.y2, v.y1) = (v.x1, x, v.y1, y);
            mono[i] = (float)y;
        }
    }

    EarWant Want(Voice v)
    {
        if (v.bed != AllRound.None) return EarWants.Of(v.bed, place, ahead, air);
        if (v.onThings) return EarWants.OnThings(v.from, ahead, 1f, RainOn.Around, v.topHz);
        if (v.far <= 0f || v.where is not { } at) return EarWants.Own(1f);
        if (v.workedOut) return EarWant.From(EarWants.Turned(at - ear, ahead), 1f, Farness.OpenHz, 0f, 1f);
        float fall = v.steep <= 0f ? 1f : v.group == "Wood" ? Groves.Fall((at - ear).magnitude) : Farness.Fall(v.near, v.far, (at - ear).magnitude, v.steep);
        return EarWants.Placed(place, ear, ahead, at, fall, v.longer, v.walled);
    }

    bool Read(Voice v)
    {
        if (v.wander != null)
        {
            for (int i = 0; i < Frame; i++)
            {
                float x = (v.fine ? Fine(v.clip, (v.now.from + v.clock - v.now.at) * Rate) : At(v.clip, (v.now.from + v.clock - v.now.at) * Rate, true)) * NeverTwice.Share(v.clock - v.now.at, v.now.lasts);
                if (v.clock < v.before.Ends) x += (v.fine ? Fine(v.clip, (v.before.from + v.clock - v.before.at) * Rate) : At(v.clip, (v.before.from + v.clock - v.before.at) * Rate, true)) * NeverTwice.Share(v.clock - v.before.at, v.before.lasts);
                mono[i] = x;
                v.clock += v.pitch / Rate;
                if (v.clock < v.now.Ends - NeverTwice.Over) continue;
                v.before = v.now;
                v.now = v.wander.After();
            }
            return true;
        }
        for (int i = 0; i < Frame; i++, v.clock += v.pitch / Rate) mono[i] = At(v.clip, v.clock * Rate, v.loops);
        return v.loops || v.clock * Rate < v.clip.Length;
    }

    static float Fine(float[] clip, double at)
    {
        at %= clip.Length;
        int i = (int)at;
        double sum = 0.0;
        for (int k = -11; k <= 12; k++)
        {
            double x = at - i - k, w = Math.PI * x;
            sum += clip[((i + k) % clip.Length + clip.Length) % clip.Length] * (Math.Abs(x) < 1e-9 ? 1.0 : Math.Sin(w) / w) * (0.5 + 0.5 * Math.Cos(w / 12.5));
        }
        return (float)sum;
    }

    static float At(float[] clip, double at, bool round)
    {
        if (round) at %= clip.Length;
        int i = (int)at;
        if (i >= clip.Length) return 0f;
        float next = i + 1 < clip.Length ? clip[i + 1] : round ? clip[0] : 0f;
        return clip[i] + (next - clip[i]) * (float)(at - i);
    }

    SceneMixed Done(bool stems)
    {
        made.groups = into.Keys.OrderBy(g => g, StringComparer.Ordinal).ToArray();
        made.mix = new float[frames * Frame * 2];
        foreach (var s in into.Values) for (int i = 0; i < s.Length; i++) made.mix[i] += s[i];
        VoyageMix.Finish(made, into, frames * Frame, stems);
        return made;
    }
}
