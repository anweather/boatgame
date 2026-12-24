using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Home and the towns by ear (-ears), rendered with no Unity for whoever judges: people's voices the three ways they may be made, and places lived in for a minute or an evening by the game's own rules (who is where from the seed and the clock, LivingHeard, LivingTalk), as today's game has them and as -ears does.
public static partial class LivingScenes
{
    const float Sea = 0.7f, MouthNear = 1.55f, MouthFar = 14f;
    static string folder, banks;
    static LivingClips clips;
    static readonly Dictionary<string, float[]> wavs = new();
    static readonly List<string> report = new();

    public static int Render(string into, string from, string[] what)
    {
        (folder, banks) = (into, from);
        Directory.CreateDirectory(folder);
        SpokenBits.Here = new SpokenBits(File.ReadAllText(Path.Combine(banks, "speech.txt")), HeldSamples.Of(Bank("speech")));
        if (File.Exists(Path.Combine(banks, "clips.txt"))) clips = new LivingClips(File.ReadAllText(Path.Combine(banks, "clips.txt")));
        foreach (var w in what)
        {
            var p = w.Split(':');
            if (p[0] == "voices") Voices();
            if (p[0] == "people") People();
            if (p[0] == "home") Home(p[1], F(p[2]), F(p[3]), p.Length > 4 ? p[4] : "fire");
            if (p[0] == "day") Day();
            if (p[0] == "hours") Hours(p[1]);
            if (p[0] == "town") Town(p[1], p[2], F(p[3]), F(p[4]), p[5]);
            Console.WriteLine(w);
        }
        File.AppendAllLines(Path.Combine(folder, "report.txt"), report);
        return 0;
    }

    static float F(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);

    static float[] Bank(string name)
    {
        lock (wavs) return wavs.TryGetValue(name, out var had) ? had : wavs[name] = Track.ReadWav(Path.Combine(banks, name + ".wav"));
    }

    static readonly Dictionary<string, float[][]> cut = new();

    static float[][] Takes(string name)
    {
        lock (cut)
        {
            if (cut.TryGetValue(name, out var had)) return had;
            return cut[name] = clips != null && clips.all.TryGetValue(name, out var c) ? c.takes.Select(t => LivingClips.Cut(Bank(c.bank), t)).ToArray() : null;
        }
    }

    static float[] Loop(PartsPlan plan, SoundRecipe made) => NewSounds.Recorded ? PartsMixer.Loop(plan, Bank("s3-" + plan.name), Noise.Rate) : made.Looped();

    static void Weather(LivingStage stage, float air, Vector3 surfAt, float surfShare)
    {
        var wind = Loop(RecordedParts.Wind, SeaRecipes.WindPlayed);
        stage.Loop("wind", wind, t => (Mathf.Clamp01(SeaRecipes.WindLoud(air * (1f + 0.22f * Mathf.Sin((float)t * 0.61f + 1.3f * Mathf.Sin((float)t * 0.17f))))) * Sea, stage.ear), 1f, 0.2f, true);
        float metres = (surfAt - stage.ear).magnitude;
        stage.Loop("surf", Loop(RecordedParts.Surf, WorldRecipes.SurfPlayed), t => (WorldRecipes.SurfLevel * surfShare * SurfHeard.Heard(SurfHeard.Crash((float)(t / 7.4 % 1.0) - 0.3f), NewSounds.Recorded) * Voices_Fall(SurfHeard.Near * 0.12f, 450f, metres), surfAt), RecordedParts.Pitch(0.95f), 0.4f);
    }

    static float Voices_Fall(float near, float far, float metres) => LivingHeard.Fall(near, far, metres);

    static void Fire(LivingStage stage, Vector3 at, float size, Func<double, float> lit) =>
        stage.Loop("fire", Loop(RecordedParts.Fire, NewSounds.On ? WorldRecipes.Fire2 : WorldRecipes.Fire(0)), t => (WorldRecipes.FireLevel * size * lit(t) * LivingHeard.Fall(1.5f * size, 70f * size, (at - stage.ear).magnitude), at));

    static (HomeVillageAlive alive, LivingVillage place) village;

    static (HomeVillageAlive alive, LivingVillage place) Village()
    {
        if (village.alive != null) return village;
        string People(string f) => File.ReadAllText(Path.Combine("unity/Assets/Boat/People", f));
        var alive = HomeVillageAlive.Of(IslandPlan.Home(1), new PeopleRows(People("people.txt"), People("parts.txt")), PersonFrame.Read(People("bodies.txt")), 3);
        return village = (alive, LivingVillage.Home(alive));
    }

    static void Day()
    {
        var (alive, _) = Village();
        for (float h = 0f; h < 24f; h += h is >= 5f and < 21f ? 0.5f : 2f)
        {
            var now = alive.life.people.Select(p => alive.life.Now(p, alive.SecondsAt(h))).Where(n => n.seen).ToList();
            Console.WriteLine($"{h:00.0} {now.Count(n => n.walks)} walk, " + string.Join(", ", now.Where(n => !n.walks).GroupBy(n => VillageLife.Does(n.act)).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {g.Count()}")));
        }
    }

    static void Mode(string mode)
    {
        NewSounds.On = NewSounds.Recorded = mode != "now";
        NewSounds.Ears = mode is "new" or "hummed" or "spoken" or "joined" or "quiet";
        NewSounds.Voices = mode switch { "hummed" => 1, "joined" => 3, _ => 2 };
    }

    static void Home(string mode, float hour, float seconds, string where)
    {
        Mode(mode);
        var (alive, place) = Village();
        var plan = alive.plan;
        var fire = new Vector3(plan.site.middle.x, plan.Ground(plan.site.middle) + 0.4f, plan.site.middle.y);
        var toSea = new Vector3(plan.site.toSea.x, 0f, plan.site.toSea.y);
        var ear = fire + (where == "lane" ? -toSea * 17f + new Vector3(-toSea.z, 0f, toSea.x) * 9f : -toSea * 3.1f) + Vector3.up * (where == "lane" ? 1.2f : 0.75f);
        var stage = new LivingStage(seconds) { ear = ear, faces = plan.site.toSea };
        float from = alive.SecondsAt(hour);
        Weather(stage, 2.6f, fire + toSea * 75f, 0.55f);
        Fire(stage, fire, 1f, t => Mathf.Lerp(WorldRecipes.BankedShare, 1f, Mathf.Clamp01((alive.HourAt(from + (float)t) - 17.4f) * 2.2f)));
        if (NewSounds.Ears)
        {
            Lived(stage, place, seconds, from, t =>
            {
                float s = from + (float)t;
                place.Stands(alive.life.people.ConvertAll(p => alive.life.Now(p, s)), s);
            }, speakers => LivingTalk.Of(place, place.Persons, speakers));
            float song = (float)(alive.SecondsAt(19.55f) - from);
            if (song > 0f && song < seconds - 12f) stage.Once("song", SungLines.Of(new SungLine { line = 0, how = SungAs.Hummed, mouth = TalkHum.MouthOf(place.Persons[2], alive.life.people[2].row) }), fire + new Vector3(1.8f, 0.6f, 1.2f), song, SungLines.Loud * 0.26f * LivingHeard.Fall(SungLines.Near, SungLines.Far, 4f), 1f, "a line of the old song, hummed");
        }
        Done(stage, $"home-{where}-{hour:0.#}-{mode}", from, alive.HourAt);
    }

    static void Lived(LivingStage stage, ILivingPlace place, float seconds, double clock, Action<double> stand, Action<List<LivingTalk.Speaker>> speakers)
    {
        var heard = new LivingHeard();
        var strokes = new List<LivedStroke>();
        var beds = new List<LivedBed>();
        var talk = new LivingTalk();
        var said = new List<LivingTalk.Said>();
        var near = new List<LivingTalk.Speaker>();
        var history = new Dictionary<string, List<(float loud, Vector3 at)>>();
        const double step = 0.1;
        for (double t = 0.0; t < seconds; t += step)
        {
            stand(t);
            heard.Between(place, stage.ear, clock + t - step, clock + t, strokes);
            heard.Beds(place, stage.ear, clock + t, beds);
            foreach (var s in strokes)
            {
                var takes = s.clip.StartsWith("call") ? LivingBeds.Calls(s.clip == "callw", place.Seed) : Takes(s.clip);
                if (takes == null || takes.Length == 0) continue;
                stage.Once(s.group, takes[s.take % takes.Length], s.at, s.when - clock, s.loud * LivingHeard.Fall(s.near, s.far, (s.at - stage.ear).magnitude), s.pitch, s.clip);
            }
            foreach (var b in beds)
            {
                if (b.key != null) continue;
                if (!history.TryGetValue(b.clip, out var l)) history[b.clip] = l = new();
                l.Add((b.loud, b.at));
            }
            speakers(near);
            talk.Step(near, stage.ear, said);
            foreach (var s in said) stage.Once("voices near", VoicesMade.Of(s.line), s.at, t - s.since, HumRoom.Volume * LivingHeard.Fall(MouthNear, MouthFar, (s.at - stage.ear).magnitude), 1f, "somebody speaks");
        }
        foreach (var (name, l) in history)
        {
            var clip = name switch { LivingHeard.TalkBed => TalkBed(place), LivingHeard.WorkBed => WorkBed(place), _ => Takes(name)?.FirstOrDefault() };
            if (clip == null || l.All(x => x.loud < 1e-4f)) continue;
            var eased = new List<(float loud, Vector3 at)>(l);
            for (int i = 1; i < eased.Count; i++) eased[i] = (Mathf.Lerp(eased[i - 1].loud, l[i].loud, 0.08f), Vector3.Lerp(eased[i - 1].at, l[i].at, 0.08f));
            stage.Loop(name, clip, t => eased[Math.Min(eased.Count - 1, (int)(t / step))], 1f, 0.3f, name is LivingHeard.Crickets or LivingHeard.DawnBirds);
        }
    }

    static float[] TalkBed(ILivingPlace place) => LivingBeds.Talk(place.Murmurs(LivingBeds.LinesFor(place.People)), Takes("floor-talk")?[0], place.Seed);

    static float[] WorkBed(ILivingPlace place)
    {
        var tools = new List<(LivingRow, float[][])>();
        foreach (var r in LivingBeds.Tools(place.Town))
            if (Takes(r.clip) is { Length: > 0 } takes) tools.Add((r, takes));
        return LivingBeds.Work(tools, place.Seed);
    }

    static void Done(LivingStage stage, string name, float from, Func<float, float> hourAt)
    {
        stage.Write(Path.Combine(folder, name + ".wav"));
        report.Add($"{name}: {stage.Table()}");
        File.WriteAllLines(Path.Combine(folder, name + ".tsv"), stage.told.OrderBy(x => x.at).Select(x => FormattableString.Invariant($"{x.at:0.0}\t{hourAt(from + (float)x.at):0.00}\t{x.what}\t{x.loud:0.000}\t{(x.from - stage.ear).magnitude:0} m")));
    }

    static void People()
    {
        foreach (var (name, make) in new (string, Func<HumLine, float[]>)[] { ("now", HumMade.Of), ("hummed", l => VoicesMade.Of(l, 1)), ("new", l => VoicesMade.Of(l, 2)), ("joined", l => VoicesMade.Of(l, 3)) })
        {
            NewSounds.Ears = name != "now";
            NewSounds.Voices = name switch { "hummed" => 1, "joined" => 3, _ => 2 };
            var stage = new LivingStage(34f) { ear = Vector3.zero };
            double at = 0.3;
            void Say(string town, string words, HumMouth mouth, AgeBand age, Vector3 from, int moment)
            {
                var line = Line(town, words, mouth, moment, age);
                stage.Once("voices", make(line), from, at, LivingHeard.Fall(MouthNear, MouthFar, from.magnitude), 1f);
                at += line.Seconds + 0.45;
            }
            HumMouth man = HumMouth.Of(8, false, false, false), old = HumMouth.Of(5, false, false, true), child = HumMouth.Of(6, false, true, false), woman = HumMouth.Of(12, true, false, false);
            Say("home", Lines[1], man, AgeBand.Grown, new Vector3(-1f, 0f, 1.6f), 7);
            Say("home", Lines[2], old, AgeBand.Old, new Vector3(1.3f, 0f, 1.5f), 8);
            Say("home", Lines[0], child, AgeBand.Child, new Vector3(0.2f, 0f, 1.8f), 9);
            Say("rookery", "Eggs. Fresh. Rope first. Hold.", woman, AgeBand.Grown, new Vector3(-0.8f, 0f, 1.8f), 10);
            Say("bone", "Old bone first. A rib is stood, not bent.", man, AgeBand.Grown, new Vector3(0.8f, 0f, 1.8f), 11);
            if (name != "now")
            {
                stage.Once("voices", LivingBeds.Calls(true, 7)[1], new Vector3(30f, 0f, 50f), at, 0.5f, 1f);
                at += 2.2;
                foreach (var (clip, take) in new[] { ("laughw", 1), ("yawn", 0), ("whisper", 1), ("humw", 2), ("cough", 2) })
                {
                    var c = Takes(clip)[take];
                    stage.Once("voices", c, new Vector3(clip == "yawn" ? -1.2f : 1.2f, 0f, 1.6f), at, clip == "whisper" ? 0.2f : 0.4f, 1f);
                    at += c.Length / (double)Noise.Rate + 0.5;
                }
            }
            stage.Write(Path.Combine(folder, $"people-{name}.wav"));
        }
    }

    static readonly string[] Lines = { "There you are. Sit, if you like. Wind is coming.", "A dry net is a good net. Look up before you push off.", "Will you eat first? The fire knows who is missing.", "Mend it while it is small. Leave the small ones." };

    static HumLine Line(string town, string words, HumMouth mouth, int moment, AgeBand age = AgeBand.Grown)
    {
        var where = new TalkTown { seed = 1, place = 0, name = town, voice = town };
        return TalkHum.Of(new TalkLine { kind = TalkKind.Heard, who = new Person { town = where, index = 4, name = town, age = age }, moment = moment, words = words }, mouth);
    }

    static void Voices()
    {
        var who = new[] { ("woman", HumMouth.Of(3, true, false, false), AgeBand.Grown), ("man", HumMouth.Of(8, false, false, false), AgeBand.Grown), ("oldman", HumMouth.Of(5, false, false, true), AgeBand.Old), ("child", HumMouth.Of(6, false, true, false), AgeBand.Child) };
        foreach (var (name, make) in new (string, Func<HumLine, float[]>)[] { ("now", HumMade.Of), ("bettered", l => VoicesMade.Of(l, 1)), ("spoken", l => VoicesMade.Of(l, 2)), ("joined", l => VoicesMade.Of(l, 3)) })
            foreach (var (person, mouth, age) in who)
            {
                var track = new Track(14f);
                double at = 0.2;
                for (int i = 0; i < Lines.Length && at < 11.0; i++)
                {
                    var line = Line("home", Lines[i], mouth, 7 + i, age);
                    track.Once(make(line), at, 1f);
                    at += line.Seconds + 0.5;
                }
                track.Write(Path.Combine(folder, $"voice-{name}-{person}.wav"));
            }
    }
}
