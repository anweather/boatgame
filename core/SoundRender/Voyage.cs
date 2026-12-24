using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// A voyage of twenty minutes heard (the voyage by ear): fourteen places in the order a crew comes to them, waking on the cay to the arch of the Evening Door, each at its own hour and weather, what is there told as plain numbers and every sound turned by the game's own rules (SeaRecipes, SurfHeard, WorldRecipes, DeedRecipes, AskedRecipes, WoodVoices, ThunderSound, HumMade, SungLines, WindGusts) and mixed as its voices would (VoyageMix). Run by soundrender voyage <folder> <banks folder> [-sound-2] [-sound-3] [-ears] [town=<town.tsv> clips=<folder>] [stems] [only=id,id]: a WAV and a table of ear bands a place, the fates of the sounds, and a summary.
public static class Voyage
{
    const float SeaVolume = 0.7f, Fair = 0.15f, Wild = 0.95f, Thundered = 0.5f;
    const int Seed = 1;
    const double From = 1000.0;

    public sealed class Place
    {
        public string id, stands;
        public float hour, seconds, wind, waves, gusty = Fair, through, rain, surfAt, surfWaves = 0.5f, surfPeriod = 9f, surfBearing = 90f, sheltered = 1f, indoors, deep = 100f;
        public Func<double, float> windAt, throughAt, rainAt, surfAtAt, deepAt, moving;
        public Action<Scene> more;
        public Func<double, float> surfBearingAt;
        public Func<double, FootOn> onto;
        public float reefWide;
        public Vector3 landEar = new(0f, 3.6f, 0f);
        public OneSound.Boats boat;
        public OneSound.Land land;
    }

    public static readonly Place[] All =
    {
        new() { id = "waking", stands = "lying on the sand of the cay, then up and along the water", hour = 6f, seconds = 90f, wind = 3f, waves = 0.4f, surfAt = 14f, surfWaves = 0.5f, surfBearing = 60f, deep = 0f, more = Waking },
        new() { id = "building", stands = "on the beach, logs being rolled and lashed into a raft", hour = 8.5f, seconds = 60f, wind = 4f, waves = 0.5f, surfAt = 18f, surfWaves = 0.5f, surfBearing = -40f, deep = 0f, more = Building },
        new() { id = "casting-off", stands = "wading out with the raft, aboard, rowing, the sail going up", hour = 10f, seconds = 90f, wind = 5f, waves = 0.6f, surfWaves = 0.5f, surfBearing = 170f, surfAtAt = t => 14f + 1.2f * (float)Math.Max(0.0, t - 14.0), deepAt = t => t < 14.0 ? 0.9f : 6f, throughAt = t => t < 16.0 ? 0f : t < 62.0 ? 1.1f : 2.2f, more = CastingOff },
        new() { id = "crossing", stands = "at the steering oar, an hour out, a fresh breeze", hour = 12f, seconds = 100f, wind = 8f, waves = 1.2f, throughAt = t => 3f + 0.5f * (float)Math.Sin(t * 0.7), more = Crossing },
        new() { id = "reef", stands = "at the steering oar, a reef ahead and then passed", hour = 15f, seconds = 80f, wind = 8f, waves = 1.1f, surfWaves = 1.3f, surfBearing = -30f, throughAt = _ => 3f, surfAtAt = t => (float)Math.Sqrt(60.0 * 60.0 + Math.Pow(420.0 - 8.5 * t, 2.0)) },
        new() { id = "wood", stands = "under trees on home's hill when a gust comes", hour = 16.5f, seconds = 80f, wind = 5f, gusty = Wild, waves = 0.8f, surfAt = 320f, surfWaves = 0.8f, deep = -40f, windAt = Gusting, more = Wood },
        new() { id = "home", stands = "sitting by the fire at home, dusk", hour = 18.6f, seconds = 110f, wind = 2.5f, waves = 0.5f, surfAt = 75f, surfWaves = 0.5f, surfBearing = 150f, deep = -4f, more = Home },
        new() { id = "hut", stands = "inside a hut, rain on the roof", hour = 21f, seconds = 80f, wind = 6f, waves = 0.8f, surfAt = 85f, surfWaves = 0.8f, surfBearing = 150f, deep = -4f, indoors = 1f, rainAt = t => 0.35f + 0.55f * Mathf.Clamp01((float)(t - 20.0) / 25f), more = Hut },
        new() { id = "anchored", stands = "on the raft at anchor, a still night", hour = 0.5f, seconds = 100f, wind = 1f, waves = 0.25f, surfAt = 260f, surfWaves = 0.35f, surfBearing = -70f, more = Anchored },
        new() { id = "below", stands = "below deck at night, the ship under way, people asleep", hour = 2f, seconds = 60f, wind = 6f, waves = 0.9f, through = 2.5f },
        new() { id = "gale", stands = "on deck, a gale that grows into the great storm", hour = 14f, seconds = 140f, gusty = Wild, windAt = t => Mathf.Lerp(16f, 29f, Mathf.SmoothStep(0f, 1f, (float)t / 110f)), waves = 5f, throughAt = t => 5f + 1.5f * (float)Math.Sin(t * 0.8), rainAt = t => Mathf.Clamp01(0.4f + (float)t / 90f), more = Gale },
        new() { id = "market", stands = "in the market of a great town, late morning", hour = 11.5f, seconds = 90f, wind = 5f, waves = 0.8f, surfAt = 190f, surfWaves = 0.8f, surfBearing = 180f, sheltered = 6e-6f, deep = -6f, more = s => Town(s, "noon") },
        new() { id = "lane", stands = "in a lane of the same town, before midnight", hour = 23.6f, seconds = 60f, wind = 3f, waves = 0.6f, surfAt = 200f, surfWaves = 0.6f, surfBearing = 180f, sheltered = 6e-6f, deep = -6f, more = s => Town(s, "lane") },
        new() { id = "walk", stands = "up from the beach, through the village, past the fire and up the hill", hour = 17.4f, seconds = 80f, wind = 4f, waves = 0.5f, surfWaves = 0.5f, surfBearing = 180f, surfAtAt = t => 12f + 1.3f * (float)t, deepAt = _ => -2f, more = Up },
        new() { id = "arch", stands = "sailing in under the arch of the Evening Door", hour = 18.9f, seconds = 60f, wind = 6f, waves = 0.7f, surfWaves = 0.9f, surfAtAt = t => (float)Math.Max(38.0, 120.0 - 1.8 * t), surfBearing = -75f, throughAt = _ => 1.8f, more = Arch },
    };

    static readonly Place Crowded = new() { id = "crowded", stands = "not a place of the voyage: a gale over a village quay, two boats rowing, four walking, a colony alarmed, thunder: more sounds than there are voices", hour = 19f, seconds = 60f, wind = 15f, gusty = Wild, waves = 2f, rain = 0.8f, surfAt = 60f, surfWaves = 1.2f, deep = -4f, more = Crowd };

    static string banks, clips, town;

    public static int Render(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        NewSounds.Ears = args.Contains(NewSounds.EarsFlag);
        NewSounds.On = NewSounds.Ears || args.Contains(NewSounds.Flag);
        NewSounds.Recorded = NewSounds.Ears || args.Contains(NewSounds.RecordedFlag);
        string folder = args[1];
        banks = args[2];
        town = args.FirstOrDefault(a => a.StartsWith("town="))?[5..];
        clips = args.FirstOrDefault(a => a.StartsWith("clips="))?[6..];
        bool stems = args.Contains("stems");
        var only = args.FirstOrDefault(a => a.StartsWith("only="))?[5..].Split(',');
        Directory.CreateDirectory(folder);
        var places = All.Where(p => only == null || only.Contains(p.id)).Concat(only != null && only.Contains(Crowded.id) ? new[] { Crowded } : Array.Empty<Place>()).ToArray();
        var set = new Clips(banks);
        var mixed = new SceneMixed[places.Length];
        var one = NewSounds.Ears ? new OneSound.Banks(banks, set) : null;
        if (one != null) foreach (var p in places) AllByEar.Dress(p, one);
        Parallel.For(0, places.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i =>
        {
            var scene = new Scene(places[i], set) { touch = one };
            scene.Lay();
            var m = mixed[i] = one != null ? OneSound.Mix(places[i], scene, one, stems) : VoyageMix.Mix(places[i].id, places[i].seconds, scene.all, stems);
            VoyageMix.Wav(Path.Combine(folder, places[i].id + ".wav"), m.mix);
            using (var w = new BinaryWriter(File.Create(Path.Combine(folder, places[i].id + ".bands"))))
                foreach (var b in m.bands) foreach (float v in b) w.Write(v);
            if (stems) for (int g = 0; g < m.groups.Length; g++) VoyageMix.Wav(Path.Combine(folder, "stems", $"{places[i].id}-{m.groups[g].ToLowerInvariant()}.wav"), m.stems[g]);
            m.mix = null;
            m.stems = null;
        });
        var lines = new List<string> { "place\tseconds\thour\twhere one stands\tLUFS\tpeak\tceiling's least gain\tasked\tstarted\tsilent\tcut\tcut a louder\tmost at once\tgroups" };
        lines.AddRange(mixed.Select((m, i) => $"{m.id}\t{m.seconds}\t{places[i].hour}\t{places[i].stands}\t{m.lufs:0.0}\t{Noise.Db(m.peak):0.0}\t{Noise.Db(m.least):0.0}\t{m.asked}\t{m.started}\t{m.silent}\t{m.cut}\t{m.cutLouder}\t{m.most}\t{string.Join(",", m.groups)}"));
        File.WriteAllLines(Path.Combine(folder, "voyage.tsv"), lines);
        File.WriteAllLines(Path.Combine(folder, "fates.tsv"), mixed.SelectMany(m => m.fates));
        File.WriteAllLines(Path.Combine(folder, "shots.tsv"), mixed.SelectMany(m => m.shots));
        File.WriteAllLines(Path.Combine(folder, "told.tsv"), mixed.SelectMany(m => m.told));
        File.WriteAllLines(Path.Combine(folder, "clips.tsv"), set.Said());
        foreach (var l in lines) Console.WriteLine(string.Join("  ", l.Split('\t').Where((_, k) => k != 3 && k != 13)));
        return 0;
    }

    public sealed class Clips
    {
        readonly string banks;
        readonly Dictionary<string, Lazy<float[]>> made = new();

        public Clips(string banks)
        {
            this.banks = banks;
            foreach (var name in new[] { "wind", "sea", "surf", "rain-light", "rain-heavy", "fire", "Hull" }) Get(name);
        }

        public float[] Get(string name, Func<float[]> make = null)
        {
            Lazy<float[]> held;
            lock (made) if (!made.TryGetValue(name, out held)) made[name] = held = new Lazy<float[]>(make ?? (() => Named(name)));
            return held.Value;
        }

        float[] Named(string name)
        {
            var data = name switch
            {
                "wind" => Mixed(RecordedParts.Wind, SeaRecipes.WindPlayed),
                "sea" => Mixed(RecordedParts.Sea, SeaRecipes.SeaPlayed),
                "surf" => Mixed(RecordedParts.Surf, WorldRecipes.SurfPlayed),
                "rain-light" => Mixed(RecordedParts.RainLight, SeaRecipes.RainPlayed),
                "rain-heavy" => Mixed(RecordedParts.RainHeavy, SeaRecipes.Rain2),
                "fire" => Mixed(RecordedParts.Fire, NewSounds.On ? WorldRecipes.Fire2 : WorldRecipes.Fire(0)),
                "Hull" => SeaRecipes.HullPlayed.Looped(),
                _ => throw new ArgumentException(name),
            };
            if (NewSounds.Ears) data = Truly.Evened(name, data);
            Truly.Heard(name, data);
            return data;
        }

        float[] Mixed(PartsPlan plan, SoundRecipe otherwise) => NewSounds.Recorded ? PartsMixer.Loop(plan, Track.ReadWav(Path.Combine(banks, plan.name + ".wav")), Noise.Rate) : otherwise.Looped();

        public string[] Said()
        {
            lock (made) return made.Where(m => m.Value.IsValueCreated).OrderBy(m => m.Key, StringComparer.Ordinal).Select(m => $"{m.Key}\t{m.Value.Value.Length / (float)Noise.Rate:0.0}\t{Loudness.Of(m.Value.Value, Noise.Rate):0.0}").ToArray();
        }
    }

    public sealed class Scene
    {
        int played;
        public readonly Place p;
        public readonly List<Heard> all = new();
        public readonly Clips clips;
        readonly Dictionary<string, int> asked = new();
        int steps;

        public Scene(Place p, Clips clips)
        {
            this.p = p;
            this.clips = clips;
        }

        public float Gust(double t, float ahead = 0f)
        {
            var gusts = new WindGusts();
            gusts.Set(Seed, From + 400.0 * Array.IndexOf(All, p) + t);
            return gusts.At(SeaRecipes.GustHeardAt(Vector3.zero, WindGusts.Drift(Seed)), p.gusty);
        }

        public float Air(double t) => p.windAt != null ? p.windAt(t) : p.wind;

        public static float Strength(float wind)
        {
            for (int i = 1; i < SeaWeather.Speeds.Length; i++)
                if (wind <= SeaWeather.Speeds[i]) return i - 1 + Mathf.InverseLerp(SeaWeather.Speeds[i - 1], SeaWeather.Speeds[i], wind);
            return SeaWeather.MaxStrength;
        }

        public Heard Loop(string group, float[] clip, Func<double, float> loud, Func<double, float> pitch = null, bool endless = false)
        {
            var h = new Heard { group = group, name = group, clip = clip, loops = true, loudAt = loud, pitchAt = pitch, endless = endless, seed = 100 * (Array.IndexOf(All, p) + 1) + all.Count + 1 };
            all.Add(h);
            return h;
        }

        public Heard Once(string group, string name, float[] clip, double at, float loud, float pitch = 1f, float bearing = 0f, float distance = 0f, float near = 2f, float far = 0f)
        {
            if (NewSounds.Ears)
            {
                loud *= NeverTwice.Jig(group, played, 1);
                pitch *= NeverTwice.Jig(group, played++, 0);
            }
            var h = new Heard { group = group, name = name, clip = clip, at = at, loud = loud * Truly.Share(group), pitch = pitch, bearing = bearing, distance = distance, near = near, far = far };
            all.Add(h);
            return h;
        }

        public void Asked(string name, double at, float loud, float pitch = 1f, float bearing = 0f, float distance = 0f, float near = 2f, float far = 120f)
        {
            var (group, recipe) = AskedRecipes.Played.First(r => r.recipe.name == name);
            int count = asked.TryGetValue(name, out int n) ? n : 0;
            asked[name] = count + 1;
            var laid = new List<TouchLaid>();
            if (NewSounds.Ears && HandStuffs.Asked(name, laid, count))
            {
                Touched(group, name, laid, at, loud, bearing, distance, near, far);
                return;
            }
            var takes = AskedRecipes.TakesOf(name);
            int take = takes != null ? AskedRecipes.TakeOf(name, count) : 0;
            if (takes != null) recipe = takes[take];
            Once(group, name, clips.Get(name + " #" + take, recipe.Once), at, loud * (takes != null ? AskedRecipes.LoudOf(name, count) : 1f), pitch * (takes != null ? AskedRecipes.PitchOf(name, count) : 1f), bearing, distance, near, far);
        }

        public float[][] Takes(string name, SoundRecipe[] recipes) => recipes.Select((r, i) => clips.Get($"{name} #{i}", r.Once)).ToArray();

        void Touched(string group, string name, List<TouchLaid> laid, double at, float loud, float bearing = 0f, float distance = 0f, float near = 1.5f, float far = 0f)
        {
            if (touch.Touched(laid) is { } clip) Once(group, name, clip, at, loud, 1f, bearing, distance, near, far);
        }

        public OneSound.Banks touch;

        void Steps(double from, double to, FootOn on, float speed, float depth)
        {
            float along = 0f;
            for (double t = from; t < to;)
            {
                int k = steps++;
                bool boards = on is FootOn.Deck or FootOn.Floor;
                var under = p.onto != null && on == FootOn.Sand ? p.onto(t) : on;
                var laid = new List<TouchLaid>();
                StepsHeard.Lay(laid, new Footfall { on = under, speed = speed, count = k, depth = depth, beam = boards ? StepsHeard.OverBeam(along) : 0f, creak = boards ? StepsHeard.CreakOf(7, new Vector2(0.4f, along % 6f)) : 0f });
                Touched("Steps", "step on " + under, laid, t, TouchLevels.Steps);
                float gone = StepsGait.Stride(speed, k);
                t += gone / speed;
                along += gone;
            }
        }

        public void Walk(double from, double to, string kind, float speed = 1.4f, float depth = 0f)
        {
            if (NewSounds.Ears)
            {
                Steps(from, to, kind == "wade" ? FootOn.Wade : kind == "boards" ? FootOn.Deck : FootOn.Sand, speed, depth);
                return;
            }
            float level = DeedRecipes.StepLevel, pitch = 1f;
            float[][] takes;
            if (kind == "wade")
            {
                int deep = depth < DeedRecipes.WadeKnee ? 0 : depth < DeedRecipes.WadeWaist ? 1 : 2;
                takes = Takes("Wade " + deep, DeedRecipes.WadePlayed(deep));
                level *= Mathf.Lerp(DeedRecipes.WadeShallow, DeedRecipes.WadeDeep, Mathf.InverseLerp(0.05f, 1.1f, depth));
                pitch = 1.05f - 0.15f * Mathf.InverseLerp(0.05f, 1.1f, depth);
            }
            else if (kind == "boards") takes = Takes("Step: boards", DeedRecipes.BoardsPlayed);
            else
            {
                takes = Takes("Step: sand", DeedRecipes.SandPlayed);
                level *= DeedRecipes.SandShare;
            }
            var creak = Takes("Step: creak", DeedRecipes.Creak);
            for (double t = from; t < to; t += DeedRecipes.Stride / speed)
            {
                if (kind == "boards" && DeedRecipes.Creaks(steps)) Once("Steps", "Step: creak", creak[steps % 3], t, level * DeedRecipes.CreakShare, pitch);
                int take = DeedRecipes.StepTake(steps);
                float jig = DeedRecipes.StepPitch(steps);
                steps++;
                Once("Steps", kind + " #" + take, takes[take], t, level, pitch * jig);
            }
        }

        public void Birds(int count, float bearing, float distance, int kind, bool alarmed = false)
        {
            var cry = clips.Get("Cry " + kind, WorldRecipes.CriesPlayed[kind].Once);
            for (int i = 0; i < count; i++)
            {
                uint h = Hash(77u + (uint)kind, (uint)i);
                float every = 5f + 14f * (h % 1000u) / 1000f, offset = every * ((h >> 10) % 1000u) / 1000f;
                for (double t = every - offset; t < p.seconds; t += every)
                {
                    long beat = (long)Math.Floor((From + t) / every);
                    if (!alarmed && (h >> 20) % 3u == beat % 3) continue;
                    float around = bearing + 70f * (float)Math.Sin(i * 2.4 + t * 0.05), off = distance * (0.6f + 0.8f * ((h >> 7) % 100u) / 100f);
                    Once("Birds", "cry #" + kind, cry, t, WorldRecipes.CryLevel, 0.9f + 0.2f * ((h >> 4) % 100u) / 100f, around, off, 4f, WorldRecipes.CriesWithin);
                }
            }
        }

        static uint Hash(uint a, uint b)
        {
            uint h = a * 374761393u + b * 668265263u;
            h = (h ^ (h >> 13)) * 1274126177u;
            return h ^ (h >> 16);
        }

        public double Talk(double at, int who, bool woman, bool old, string words, float bearing, float distance, string voice = "home", bool child = false)
        {
            var mouth = HumMouth.Of(who, woman, child, old);
            var line = new TalkLine { kind = TalkKind.Heard, who = new Person { town = new TalkTown { seed = Seed, place = 0, name = voice, voice = voice }, index = who, name = "somebody", age = old ? AgeBand.Old : AgeBand.Grown }, moment = (long)(at * 10), words = words };
            var hum = TalkHum.Of(line, mouth);
            Once("Murmur", "talk: " + words, VoicesMade.Of(hum), at, HumRoom.Volume, 1f, bearing, distance, HumRoom.Near, HumRoom.Far);
            return at + hum.Seconds;
        }

        public void Fire(float size, float bearing, float distance, int i)
        {
            float loud = WorldRecipes.FireLevel * size * Truly.Share("Fire");
            var h = Loop("Fire", clips.Get("fire"), _ => loud, null, true);
            (h.near, h.far, h.bearing, h.distance, h.seed) = (1.5f * Mathf.Max(size, 0.4f), 70f * Mathf.Max(size, 0.4f), bearing, distance, 31 * i + 5);
        }

        public Func<double, float> Eased(Func<double, float> want, double settles = 0.15)
        {
            const int per = 50;
            var held = new float[(int)(p.seconds * per) + 2];
            float now = want(0.0), k = 1f - (float)Math.Exp(-1.0 / (settles * per));
            for (int i = 0; i < held.Length; i++) held[i] = now += (want(i / (double)per) - now) * k;
            return t => held[Math.Clamp((int)(t * per), 0, held.Length - 1)];
        }

        public void Lay()
        {
            if (NewSounds.Ears)
            {
                p.more?.Invoke(this);
                return;
            }
            float roof = Muffle.Gain(p.indoors), indoorsGain = Muffle.Gain(p.indoors), breaking = SeaRecipes.Breaking(Strength(Air(0.0)));
            var gust = Eased(t => Gust(t));
            Func<double, float> rain = p.rainAt ?? (_ => p.rain), through = p.throughAt ?? (_ => p.through);
            Loop("Wind", clips.Get("wind"), Eased(t => Mathf.Clamp01(SeaRecipes.WindLoud(Air(t) * gust(t)) * indoorsGain) * SeaVolume), Eased(t => RecordedParts.Pitch(SeaRecipes.WindPitch(Air(t) * gust(t)))), true).indoors = p.indoors;
            Func<double, float> deep = p.deepAt ?? (_ => p.deep);
            Loop("Sea", clips.Get("sea"), Eased(t => Mathf.Clamp01(SeaRecipes.WashLoud(p.waves, SeaRecipes.Breaking(Strength(Air(t))), SeaRecipes.Ashore(deep(t))) * SeaRecipes.GustShare(gust(t))) * SeaVolume), Eased(t => RecordedParts.Pitch(SeaRecipes.WashPitch(SeaRecipes.Breaking(Strength(Air(t)))))), true);
            if (p.rainAt != null || p.rain > 0f)
            {
                Loop("Rain", clips.Get("rain-light"), Eased(t => Mathf.Clamp01(SeaRecipes.RainLightLoud(rain(t)) * SeaRecipes.GustShare(gust(t)) * roof) * SeaVolume), null, true).Under(p.indoors);
                if (SeaRecipes.TwoRains) Loop("Rain", clips.Get("rain-heavy"), Eased(t => Mathf.Clamp01(SeaRecipes.RainHeavyLoud(rain(t)) * SeaRecipes.GustShare(gust(t)) * roof) * SeaVolume), null, true).Under(p.indoors);
            }
            if (p.throughAt != null || p.through > 0f)
                Loop("Hull", clips.Get("Hull"), Eased(t => Mathf.Clamp01(SeaRecipes.HullLoud(through(t))) * SeaVolume), Eased(t => SeaRecipes.HullPitch(through(t))), true);
            if (p.surfAt > 0f || p.surfAtAt != null) Surf();
            p.more?.Invoke(this);
        }

        void Surf()
        {
            float far = SurfHeard.Far(Mathf.Max(p.surfWaves, p.waves));
            float Behind(double t) => (float)(t / p.surfPeriod % 1.0) - 0.3f;
            var surf = Loop("Surf", clips.Get("surf"), Eased(t => WorldRecipes.SurfLevel * SurfHeard.Heard(SurfHeard.Crash(Behind(t)), NewSounds.Recorded) * p.sheltered, 0.08), _ => RecordedParts.Pitch(SurfHeard.Pitch(p.surfWaves)), true);
            (surf.near, surf.far, surf.steep, surf.bearing, surf.distance, surf.distanceAt) = (SurfHeard.Near, far, SurfHeard.Steep, p.surfBearing, p.surfAt, p.surfAtAt);
            if (p.id == "reef") surf.bearingAt = t => (float)(Math.Atan2(-60.0, 420.0 - 8.5 * t) * 180.0 / Math.PI);
            if (!NewSounds.On || NewSounds.Recorded) return;
            var run = Loop("Surf", clips.Get("surf run", WorldRecipes.SurfRun.Looped), Eased(t => WorldRecipes.SurfLevel * SurfHeard.RunLoud(Behind(t), NewSounds.On) * p.sheltered, 0.08), t => SurfHeard.Pitch(p.surfWaves) * SurfHeard.RunPitch(Behind(t)));
            (run.near, run.far, run.steep, run.bearing, run.distance, run.distanceAt) = (surf.near, surf.far, surf.steep, surf.bearing, surf.distance, surf.distanceAt);
        }

        public void Leaves(WoodVoices.Voice voice, float full, float bearing, float distance)
        {
            if (NewSounds.Ears) return;
            var h = Loop("Wood", clips.Get(WoodRecipes.Of(voice).name, WoodRecipes.Of(voice).Looped), Eased(t => full * WoodVoices.Worked(voice, Air(t) * Gust(t)) * WoodRecipes.Level * Truly.Share("Wood"), 0.5), t => WoodRecipes.Pitch(Air(t)), true);
            (h.near, h.far, h.bearing, h.distance) = (WoodVoices.HeardWithin, WoodVoices.HeardWithin * 3f, bearing, distance);
        }

        public void Oars(double from, double to, float period = 2.4f)
        {
            int stroke = 0;
            if (NewSounds.Ears)
            {
                for (double t = from; t < to; t += period, stroke++)
                    for (int side = 0; side < 2; side++)
                    {
                        var laid = new List<TouchLaid>();
                        RowingHeard.Stroke(laid, stroke * 2 + side * 57, period, 0.8f, false, RowingHeard.Apart(stroke, side));
                        Touched("Oars", "stroke", laid, t, TouchLevels.Strokes, side == 0 ? -80f : 80f, 2f, TouchLevels.OarsNear, TouchLevels.OarsFar);
                    }
                return;
            }
            for (double t = from; t < to; t += period, stroke++)
                for (int side = 0; side < 2; side++)
                {
                    float bearing = side == 0 ? -80f : 80f;
                    if (NewSounds.On) Once("Oars", "oar #" + DeedRecipes.OarTake(stroke, side), clips.Get("Oar " + DeedRecipes.OarTake(stroke, side), DeedRecipes.Oar2[DeedRecipes.OarTake(stroke, side)].Once), t, DeedRecipes.OarLevel * DeedRecipes.OarLoud(stroke, side), DeedRecipes.OarPitch(stroke, side), bearing, 2f, 1.5f, 60f);
                    else
                    {
                        Once("Oars", "dip", clips.Get("Dip", DeedRecipes.Dip.Once), t, DeedRecipes.OarLevel, 0.95f + 0.1f * side, bearing, 2f, 1.5f, 60f);
                        Once("Oars", "pull", clips.Get("Pull", DeedRecipes.Pull.Once), t + 0.12 * period, DeedRecipes.OarLevel * 0.7f, 0.95f + 0.1f * side, bearing, 2f, 1.5f, 60f);
                    }
                }
        }

        public void Sail(Func<double, float> luffs, float air, float distance = 3f)
        {
            if (NewSounds.Ears) return;
            float share = Truly.Share("Sail");
            var h = Loop("Sail", clips.Get("Flap", DeedRecipes.FlapPlayed.Looped), Eased(t => DeedRecipes.SailLevel * share * Mathf.Clamp01(air / 8f) * luffs(t), 0.12), _ => 0.8f + Mathf.Clamp01(air / 12f) * 0.5f, true);
            (h.near, h.far, h.bearing, h.distance) = (2f, 80f, 12f, distance);
        }

        public void Hauls(double from, double to)
        {
            int k = 0;
            for (double t = from; t < to; t += Touches.HaulEach * (1f + 0.1f * TouchMixer.Jig(k, 701)), k++)
            {
                var laid = new List<TouchLaid>();
                Touches.Hauled(laid, 0.7f, k);
                Touched("Hands", "hauls", laid, t, TouchLevels.Hands);
            }
        }

        public void Hand(double at, string what, Action<List<TouchLaid>> lay)
        {
            var laid = new List<TouchLaid>();
            lay(laid);
            if (NewSounds.Ears) Touched("Hands", what, laid, at, TouchLevels.Hands);
        }

        public Heard Fills(double at, float air) => NewSounds.Ears ? null : Once("Sail", "sail fills", clips.Get("Fill", DeedRecipes.Fill.Once), at, DeedRecipes.SailLevel * Mathf.Clamp01(air / 7f), 1f, 12f, 3f, 2f, 80f);

        public Heard Creak(Func<double, float> strain) => NewSounds.Ears ? null : Loop("Creak", clips.Get("Creak", SeaRecipes.CreakPlayed.Looped), Eased(t => strain(t) * 0.5f * SeaVolume * Truly.Share("Creak")), _ => 0.95f, true);

        public Heard Lands(double at, float slam) => NewSounds.Ears ? null : Once("Landing", "hull lands", clips.Get("Landing", SeaRecipes.Landing.Once), at, Mathf.Clamp01(slam / 4f) * SeaVolume * 0.6f, Mathf.Clamp(1.3f - slam * 0.08f, 0.7f, 1.3f) * 0.9f);

        public void Strikes(double at, float km)
        {
            foreach (var (sound, loud) in ThunderSound.Heard(km * 1000f, at)) Once("Thunder", sound, clips.Get(sound, () => ThunderSound.Samples(sound)), at, loud * Thundered);
        }
    }

    static float Gusting(double t) => 4f + 7f * Mathf.Exp(-Mathf.Pow((float)(t - 38.0) / 7f, 2f)) + 5f * Mathf.Exp(-Mathf.Pow((float)(t - 66.0) / 5f, 2f));

    static void Waking(Scene s)
    {
        s.Birds(8, -60f, 70f, 0);
        s.Leaves(WoodVoices.Voice.Fronds, 0.5f, 150f, 12f);
        s.Walk(38.0, 62.0, "sand", 1.2f);
        s.Walk(66.0, 84.0, "wade", 0.9f, 0.25f);
    }

    static void Building(Scene s)
    {
        s.Birds(6, 100f, 90f, 0);
        s.Leaves(WoodVoices.Voice.Fronds, 0.5f, 120f, 15f);
        s.Walk(2.0, 16.0, "sand", 1.2f);
        s.Walk(30.0, 42.0, "sand", 1.2f);
        var thud = s.clips.Get("Thud", DeedRecipes.Thud.Once);
        var knock = s.clips.Get("Knock", DeedRecipes.KnockPlayed.Once);
        foreach (var (t, hits, hard) in new[] { (17.2, false, 0.7f), (19.0, true, 0.6f), (25.5, true, 0.8f), (43.0, false, 0.8f), (44.6, true, 0.7f), (51.0, true, 0.5f) }) s.Once("Logs", hits ? "log on log" : "log on sand", hits ? knock : thud, t, DeedRecipes.LogLevel * hard, 0.9f + 0.1f * ((int)t % 3), 10f, 2f, 2f, 80f);
        for (int i = 0; i < 5; i++) s.Asked("Peg: knock", 53.0 + 0.62 * i, 0.6f, 1f, -5f, 1f, 2f, 40f);
        s.Talk(21.0, 3, true, false, "Roll it closer. The long one goes outside.", -35f, 3f);
        s.Talk(34.0, 8, false, false, "Three more, then the mast.", 50f, 6f);
    }

    static void CastingOff(Scene s)
    {
        s.Birds(5, 160f, 110f, 0);
        s.Walk(0.5, 13.0, "wade", 0.8f, 0.8f);
        s.Once("Water", "out of the water", s.clips.Get("OutOf", DeedRecipes.OutOf.Once), 14.0, DeedRecipes.WaterLevel * 0.7f);
        s.Walk(15.0, 18.0, "boards", 1f);
        s.Oars(20.0, 54.0);
        s.Hand(18.5, "takes the oars", l => Touches.OarTaken(l, 3));
        if (NewSounds.Ears) s.Hauls(55.0, 62.0);
        if (!NewSounds.Ears) Halyard(s);
        s.Sail(t => t > 56.0 && t < 65.0 ? Mathf.Clamp01((float)(t - 56.0) / 6f) : 0f, 5f);
        s.Fills(65.1, 5f);
        s.Walk(68.0, 73.0, "boards", 1f);
        s.Asked("Peg: knock", 74.0, 0.6f, 1f, 170f, 1.2f, 2f, 40f);
    }

    static void Halyard(Scene s)
    {
        float share = Truly.Share("Sail");
        var halyard = s.Loop("Sail", s.clips.Get("Halyard", DeedRecipes.Halyard.Looped), s.Eased(t => t > 55.0 && t < 62.0 ? DeedRecipes.SailLevel * DeedRecipes.HalyardShare * share : 0f, 0.12));
        (halyard.near, halyard.far, halyard.distance) = (1.5f, 50f, 2f);
    }

    static void Crossing(Scene s)
    {
        s.Sail(t => t > 48.0 && t < 54.0 ? 0.8f : 0f, 8f);
        s.Fills(54.1, 8f);
        s.Walk(70.0, 74.0, "boards", 1f);
        foreach (double t in new[] { 23.0, 61.0, 88.0 }) s.Lands(t, 1.3f);
        s.Talk(30.0, 5, true, false, "There, off the bow. Is that land?", 40f, 2.5f);
    }

    static void Wood(Scene s)
    {
        s.Leaves(WoodVoices.Voice.Leaves, 0.85f, -50f, 6f);
        s.Leaves(WoodVoices.Voice.Fronds, 0.5f, 80f, 10f);
        s.Leaves(WoodVoices.Voice.Grass, 0.3f, 20f, 3f);
        s.Birds(3, 0f, 120f, 1);
        s.Walk(4.0, 20.0, "sand", 1.3f);
    }

    static void Home(Scene s)
    {
        s.Fire(1f, 0f, 2.4f, 0);
        s.Fire(0.6f, 70f, 14f, 1);
        s.Fire(0.6f, -110f, 22f, 2);
        s.Leaves(WoodVoices.Voice.Fronds, 0.5f, 160f, 14f);
        s.Asked("Door: mat", 9.0, 0.55f, 1f, -80f, 9f, 2f, 30f);
        s.Asked("Peg: knock", 16.0, 0.35f, 1.3f, 90f, 12f, 1.5f, 40f);
        if (!NewSounds.Ears) Evening(s);
        else s.Talk(24.0, 3, true, false, "Come and eat, the two of you.", -35f, 1.9f);
        var clip = SungLines.Of(new SungLine { line = 0, how = SungAs.TheFire });
        s.Once("Song", "the old song's line", clip, 78.0, SungLines.Loud, 1f, 20f, 3.5f, SungLines.Near, SungLines.Far);
    }

    static void Evening(Scene s)
    {
        string[] said = { "The wind is getting up by noon. Twelve jars, then home?", "Home, yes. If the cloud holds off.", "It held off yesterday.", "Yesterday you had an easier boat.", "Come and eat, the two of you.", "In a while. Listen to the water." };
        double t = 12.0;
        for (int i = 0; i < said.Length; i++) t = s.Talk(t, 3 + i % 3 * 4, i % 3 != 1, i % 3 == 2, said[i], new[] { -40f, 35f, 80f }[i % 3], new[] { 2.2f, 3f, 5f }[i % 3]) + 1.4 + 0.9 * (i % 2);
    }

    static void Hut(Scene s)
    {
        s.Fire(0.4f, -30f, 2f, 0);
        s.Asked("Door: mat", 5.0, 0.55f, 1f, 120f, 2.5f, 2f, 30f);
        s.Talk(12.0, 7, false, true, "That is rain. It will be on us till morning.", 40f, 1.8f);
        s.Talk(33.0, 3, true, false, "Good. The jars were low.", -60f, 2f);
        s.Strikes(58.0, 7f);
    }

    static void Crowd(Scene s)
    {
        for (int i = 0; i < 4; i++) s.Walk(0.13 * i, 58.0, i % 2 == 0 ? "boards" : "wade", 1.5f + 0.1f * i, 0.4f);
        s.Oars(1.0, 58.0, 1.6f);
        s.Oars(1.7, 58.0, 1.7f);
        s.Birds(26, 40f, 150f, 0, true);
        s.Birds(26, -90f, 200f, 1, true);
        s.Birds(20, 170f, 230f, 2, true);
        for (int i = 0; i < 40; i++) s.Asked(i % 3 == 0 ? "Door: planks" : "Peg: knock", 1.0 + 1.43 * i, 0.6f, 1f, 47f * i % 360f - 180f, 3f + 7f * i % 60f, 2f, 40f);
        for (int i = 0; i < 10; i++) s.Strikes(1.0 + 5.7 * i, 1f + 1.7f * (i * 3 % 7));
        for (int i = 0; i < 1300; i++) s.Asked("Trade: gull", 0.045 * i, 0.8f, 1f, 71f * i % 360f - 180f, 12f + 11f * i % 85f, 6f, 90f);
        for (int i = 0; i < 700; i++) s.Asked("Pole: strike", 0.08 * i, 0.8f, 1f, 71f * i % 360f - 180f, 5f + 17f * i % 90f, 2f, 90f);
        s.Asked("Bell: rung", 30.0, 0.8f, 1f, 20f, 25f, 20f, 400f);
        s.Asked("Bell: rung", 33.0, 0.8f, 1f, 20f, 25f, 20f, 400f);
    }

    static void Anchored(Scene s) => s.Walk(12.0, 14.0, "boards", 0.8f);

    static void Gale(Scene s)
    {
        s.Sail(t => t < 18.0 ? 0.7f : t > 40.0 && t < 47.0 ? 1f : 0f, 16f);
        s.Creak(t => Mathf.Clamp01((float)t / 80f));
        for (double t = 5.0; t < 140.0; t += 6.1 + 2.0 * Math.Sin(t)) s.Lands(t, 2f + 2.5f * (float)(t / 140.0));
        foreach (var (at, km) in new[] { (22.0, 9f), (50.0, 5f), (71.0, 3.2f), (88.0, 1.6f), (104.0, 2.4f), (118.0, 0.8f), (131.0, 3f) }) s.Strikes(at, km);
        s.Walk(28.0, 34.0, "boards", 1f);
        s.Talk(36.0, 8, false, false, "Get it down! Get the sail down!", 30f, 3f);
        s.Talk(62.0, 5, true, false, "Hold on to something!", -40f, 2.5f);
    }

    static void Town(Scene s, string which)
    {
        if (which == "noon")
        {
            s.Talk(20.0, 21, true, false, "Two for the basket, and one for the walk home.", -20f, 2.2f, "cap");
            s.Talk(48.0, 22, false, true, "Fresh this morning. Look at the eye of it.", 55f, 3f, "cap");
        }
        s.Walk(4.0, 16.0, "sand", 1.3f);
        s.Walk(60.0, which == "noon" ? 74.0 : 58.0, "sand", 1.3f);
        s.Asked("Door: planks", 38.0, 0.55f, 1f, 70f, 8f, 2f, 30f);
        if (town == null || NewSounds.Ears) return;
        foreach (var line in File.ReadAllLines(town))
        {
            var c = line.Split('\t');
            if (c[0] != which) continue;
            double N(int i) => double.Parse(c[i], CultureInfo.InvariantCulture);
            var whole = s.clips.Get("town " + c[1], () => Track.ReadWav(Path.Combine(clips, c[1] + ".wav")));
            int from = (int)(N(5) * Noise.Rate), n = Math.Min((int)(N(6) * Noise.Rate), whole.Length - from);
            var part = s.clips.Get($"town {c[1]} {from}", () => whole.AsSpan(from, n).ToArray());
            float loud = (float)N(7) * Truly.Share("Town"), dull = (float)N(8), bearing = (float)N(10);
            if (c[2] == "loop")
            {
                double a = N(3), b = N(4);
                var h = s.Loop("Town", part, s.Eased(t => t >= a && t < b ? loud : 0f, 0.12), null, true);
                (h.near, h.far, h.bearing, h.distance, h.indoors) = (9000f, 10000f, bearing, 1f, dull);
            }
            else if (N(3) >= 0.0 && N(3) < s.p.seconds) s.Once("Town", $"town {c[1]} {from}", part, N(3), (float)N(7), (float)N(9), bearing, 1f, 9000f, 10000f).indoors = dull;
        }
    }

    static void Up(Scene s)
    {
        s.Walk(1.0, 79.0, "sand", 1.35f);
        if (NewSounds.Ears) return;
        s.Birds(4, -60f, 90f, 0);
        s.Leaves(WoodVoices.Voice.Fronds, 0.5f, -60f, 14f);
        float loud = WorldRecipes.FireLevel;
        var fire = s.Loop("Fire", s.clips.Get("fire"), _ => loud, null, true);
        (fire.near, fire.far, fire.bearingAt, fire.distanceAt) = (1.5f, 70f, t => t < 42.0 ? 20f : 160f, t => 3f + 1.35f * (float)Math.Abs(t - 42.0));
    }

    static void Arch(Scene s)
    {
        s.Oars(8.0, 40.0, 2.8f);
        s.Talk(26.0, 5, true, false, "Look up.", 30f, 2.5f);
        s.Birds(4, 0f, 80f, 0);
    }
}
