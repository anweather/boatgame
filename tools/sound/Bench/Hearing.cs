using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// What the ears hear at a place (brief 221), worked out by the game's own rules (SeaRecipes, SurfHeard, WorldRecipes, WoodVoices, ThunderSound, DeedRecipes, TownHearing) the way SeaSound, WorldSound and TownSound put them to use: each voice's clip, how loud in each ear, its pitch and how dull.
public struct Standing
{
    public float x, z, turn, hour, wind, waves, rain;
    public double clock;
    public string version;
}

public struct VoiceHeard
{
    public string key, group, clip;
    public float left, right, pitch, cutoff;
    public double from, start;
}

public sealed class Hearing
{
    public const float SeaVolume = 0.7f, ThunderLevel = 0.5f, FromClock = 1000f, NearRig = 1.2f;
    public const int Seed = 1;

    readonly Place place;
    readonly WoodVoices wood;
    readonly WindGusts gusts = new();
    readonly WoodVoices.Heard[] woodHeard = new WoodVoices.Heard[WoodVoices.Count];

    public Hearing(Place place)
    {
        this.place = place;
        wood = place.plants.Count > 0 ? WoodVoices.From(place.plants) : null;
#if TOWN
        if (place.town != null) town = TownSounds.Read(File.ReadAllText(Path.Combine(TownFolder, place.town + ".json")));
#endif
    }

    public static string TownFolder;

    static float Strength(float wind) => wind <= 8f ? Mathf.Lerp(0.3f, 2.5f, wind / 8f) : Mathf.Lerp(2.5f, 4.5f, (wind - 8f) / 12f);

    public static (float left, float right) Ears(Vector2 from, float turn)
    {
        float far = from.magnitude;
        if (far < 0.01f) return (Voices.Pan, Voices.Pan);
        float ahead = Mathf.Atan2(from.x, from.y) - turn * Mathf.Deg2Rad, side = Mathf.Sin(ahead) * Mathf.Min(1f, far);
        return (Mathf.Cos((side + 1f) * Mathf.PI / 4f), Mathf.Sin((side + 1f) * Mathf.PI / 4f));
    }

    static class Voices
    {
        public const float Pan = 0.7071f;
    }

    static float Fall(float near, float far, float distance, float steep = 1f)
    {
        if (distance >= far) return 0f;
        float g = distance <= near ? 1f : Mathf.Pow(near / distance, steep), edge = Mathf.InverseLerp(far * 0.6f, far, distance);
        return g * (1f - edge * edge * (3f - 2f * edge));
    }

    public List<VoiceHeard> Now(Standing s)
    {
        var all = new List<VoiceHeard>();
        string v = s.version;
        var ear = new Vector2(s.x, s.z);
        gusts.Set(Seed, FromClock + s.clock);
        float gust = gusts.At(SeaRecipes.GustHeardAt(new Vector3(s.x, 0f, s.z), WindGusts.Drift(Seed)), place.gusts);
        float air = Mathf.Max(0f, s.wind * gust), breaking = SeaRecipes.Breaking(Strength(s.wind)), shelter = Muffle.Gain(place.indoors), inside = Muffle.Cutoff(place.indoors);

        void Add(string key, string group, float loud, float pitch, Vector2? at = null, float cutoff = 0f, double from = 0.0)
        {
            loud = Mathf.Clamp01(loud) * EarLevels.Of(group);
            var (left, right) = at is { } where ? Ears(where - ear, s.turn) : (Voices.Pan, Voices.Pan);
            all.Add(new VoiceHeard { key = key, group = group, clip = key, left = loud * left, right = loud * right, pitch = pitch, cutoff = cutoff, from = from });
        }

        float dull = place.indoors > 0f ? inside : 0f;
        Add(Loop(v, RecordedParts.Wind, SeaRecipes.WindPlayed), "Wind", SeaRecipes.WindLoud(air) * SeaVolume * shelter, RecordedParts.Pitch(SeaRecipes.WindPitch(air)), null, dull);
        Add(Loop(v, RecordedParts.Sea, SeaRecipes.SeaPlayed), "Sea", SeaRecipes.WashLoud(s.waves, breaking, SeaRecipes.Ashore(place.deep)) * SeaRecipes.GustShare(gust) * SeaVolume, RecordedParts.Pitch(SeaRecipes.WashPitch(breaking)));
        if (s.rain > 0f)
        {
            Add(Loop(v, RecordedParts.RainLight, SeaRecipes.RainPlayed), "Rain", SeaRecipes.RainLightLoud(s.rain) * SeaRecipes.GustShare(gust) * SeaVolume * shelter, 1f, null, dull);
            if (SeaRecipes.TwoRains)
            {
                var heavy = SeaRecipes.Rain2;
                Clips.Of(v, "Rain: heavy", () => NewSounds.Recorded ? PartsMixer.Loop(RecordedParts.RainHeavy, Clips.File(Bank(RecordedParts.RainHeavy)), Noise.Rate) : heavy.Looped());
                Add("Rain: heavy", "Rain", SeaRecipes.RainHeavyLoud(s.rain) * SeaRecipes.GustShare(gust) * SeaVolume * shelter, 1f, null, dull);
            }
        }
        if (place.through > 0f) Add(Loop(v, SeaRecipes.HullPlayed), "Hull", SeaRecipes.HullLoud(place.through) * SeaVolume, SeaRecipes.HullPitch(place.through));
        float strained = StrainSign.MastCreak(place.strain);
        if (strained > 0f) Add(Loop(v, SeaRecipes.CreakPlayed), "Creak", strained * 0.5f * SeaVolume, 0.9f + 0.2f * strained);

        if (place.shoreAhead >= 0f)
        {
            var from = new Vector2(s.x, place.shoreAhead);
            float far = SurfHeard.Far(s.waves), fall = Fall(SurfHeard.Near, far, (from - ear).magnitude, SurfHeard.Steep), behind = (float)(s.clock / place.breakers % 1.0) - 0.3f;
            Add(Loop(v, RecordedParts.Surf, WorldRecipes.SurfPlayed), "Surf", WorldRecipes.SurfLevel * SurfHeard.Heard(SurfHeard.Crash(behind), NewSounds.Recorded) * fall, RecordedParts.Pitch(SurfHeard.Pitch(s.waves)), from);
            if (NewSounds.On && !NewSounds.Recorded) Add(Loop(v, WorldRecipes.SurfRun), "Surf", WorldRecipes.SurfLevel * SurfHeard.RunLoud(behind, NewSounds.On) * fall, SurfHeard.Pitch(s.waves) * SurfHeard.RunPitch(behind), from);
        }
        for (int i = 0; i < place.fires.Length; i++)
        {
            var (at, size, _) = place.fires[i];
            string clip = NewSounds.Recorded || NewSounds.On ? Loop(v, RecordedParts.Fire, WorldRecipes.Fire2) : "Fire " + i;
            if (clip == "Fire " + i) { int n = i; Clips.Of(v, clip, () => WorldRecipes.Fire(n).Looped()); }
            bool lit = s.hour >= 18f || s.hour < 6f;
            float within = Mathf.Max(size, 0.4f);
            Add(clip, "Fire", WorldRecipes.FireLevel * size * (lit ? 1f : WorldRecipes.BankedShare) * Fall(1.5f * within, 70f * within, (at - ear).magnitude), 1f, at, 0f, WorldRecipes.FireStart(i));
            var last = all[^1];
            last.key = "Fire " + i;
            all[^1] = last;
        }
        if (wood != null)
        {
            wood.At(ear, s.wind * gusts.At(new Vector3(s.x, 0f, s.z), place.gusts), woodHeard);
            for (int k = 0; k < WoodVoices.Count; k++)
                if (woodHeard[k].loud > 0.001f)
                    Add(Loop(v, WoodRecipes.Of((WoodVoices.Voice)k)), "Wood", woodHeard[k].loud * WoodRecipes.Level * Fall(WoodVoices.HeardWithin, WoodVoices.HeardWithin * 3f, (woodHeard[k].from - ear).magnitude), WoodRecipes.Pitch(s.wind * gust), woodHeard[k].from);
        }
        Town(s, all, false);
        return all;
    }

    static string Bank(PartsPlan plan) => Path.Combine(Clips.Root, "unity/Assets/Resources", RecordedParts.Folder, plan.name + ".ogg");

    static string Loop(string version, PartsPlan plan, SoundRecipe recipe)
    {
        Clips.Played(version, plan, recipe);
        return recipe.name;
    }

    static string Loop(string version, SoundRecipe recipe)
    {
        Clips.Of(version, recipe.name, () => recipe.Looped());
        return recipe.name;
    }

    public List<VoiceHeard> Struck(Standing s, double to)
    {
        var all = new List<VoiceHeard>();
        var ear = new Vector2(s.x, s.z);
        void Strike(string key, string group, string clip, Func<float[]> make, double start, float loud, float pitch, Vector2? at, float cutoff = 0f)
        {
            Clips.Of(s.version, clip, make);
            loud = Mathf.Clamp01(loud * EarLevels.Of(group));
            var (left, right) = at is { } where ? Ears(where - ear, s.turn) : (Voices.Pan, Voices.Pan);
            all.Add(new VoiceHeard { key = key, group = group, clip = clip, left = loud * left, right = loud * right, pitch = pitch, cutoff = cutoff, start = start });
        }
        if (place.colony > 0f && s.hour > 5f && s.hour < 19f)
            for (int i = 0; i < 10; i++)
            {
                float every = 5f + 14f * Seeded.Unit(Seed, i, 71), offset = every * Seeded.Unit(Seed, i, 72);
                for (long beat = (long)Math.Floor((s.clock + offset) / every); beat * every - offset < to; beat++)
                {
                    double at = beat * every - offset;
                    if (at < s.clock || (long)(Seeded.Unit(Seed, i, 73) * 3f) == beat % 3) continue;
                    var from = new Vector2(place.colony * (Seeded.Unit(Seed, i, (int)beat) - 0.5f), place.colony * (0.2f + 0.6f * Seeded.Unit(Seed, i, (int)beat + 900)));
                    var cry = WorldRecipes.CriesPlayed[0];
                    Strike($"Birds {i} {beat}", "Birds", cry.name, () => cry.Once(), at, WorldRecipes.CryLevel * Fall(4f, WorldRecipes.CriesWithin, (from - ear).magnitude), 0.9f + 0.2f * Seeded.Unit(Seed, i, 74), from);
                }
            }
        if (place.lightning > 0f)
            for (long k = (long)Math.Floor(s.clock / place.lightning); k * place.lightning < to; k++)
            {
                double at = (k + 0.6 * Seeded.Unit(Seed, (int)k, 81)) * place.lightning;
                if (at < s.clock || at >= to) continue;
                float metres = 700f + 8000f * Seeded.Unit(Seed, (int)k, 82);
                foreach (var (sound, loud) in ThunderSound.Heard(metres, at)) Strike($"Thunder {k} {sound}", "Thunder", sound, () => ThunderSound.Samples(sound), at, loud * ThunderLevel, 1f, null);
            }
        Town(s, all, true, to);
        return all;
    }

    public (float loud, float pitch, string clip)[] Steps(string version)
    {
        bool boards = place.ground == "boards";
        var takes = boards ? DeedRecipes.BoardsPlayed : DeedRecipes.SandPlayed;
        var all = new (float, float, string)[48];
        for (int i = 0; i < all.Length; i++)
        {
            int take = DeedRecipes.StepTake(i);
            string name = $"{takes[take].name} {take}";
            Clips.Of(version, name, () => takes[take].Once());
            all[i] = (DeedRecipes.StepLevel * (boards ? 1f : DeedRecipes.SandShare) * EarLevels.Of("Steps") * Voices.Pan, DeedRecipes.StepPitch(i), name);
        }
        return all;
    }

#if TOWN
    readonly TownSounds town;

    void Town(Standing s, List<VoiceHeard> all, bool strokes, double to = 0.0)
    {
        if (town == null) return;
        var ear = new double[] { place.townEar.x + s.x, place.townEar.y, place.townEar.z + s.z };
        var now = new TownNow { clock = FromClock + s.clock, hour = s.hour, wet = Mathf.Clamp01(s.rain * 2f) };
        foreach (var h in TownHearing.Heard(town, new TownShape(), ear, now))
        {
            if (h.stroke != strokes) continue;
            if (strokes && (h.start - FromClock < s.clock || h.start - FromClock >= to)) continue;
            var cut = town.clips[h.clip];
            string clip = h.stroke ? $"Town: {h.clip} {h.take}" : "Town: " + h.clip;
            double from = cut.Loops ? cut.loopFrom : cut.takes[h.take][0], lasts = cut.Loops ? cut.loopLong : cut.takes[h.take][1];
            Clips.Of("town", clip, () =>
            {
                var whole = Clips.File(Path.Combine(TownFolder, cut.file));
                int a = Math.Clamp((int)(from * Noise.Rate), 0, whole.Length - 1), n = Math.Clamp((int)Math.Round(lasts * Noise.Rate), 1, whole.Length - a);
                return whole.AsSpan(a, n).ToArray();
            });
            float loud = (float)h.loud * EarLevels.Of("Town");
            var (left, right) = Ears(new Vector2((float)(h.at[0] - ear[0]), (float)(h.at[2] - ear[2])), s.turn);
            all.Add(new VoiceHeard { key = $"{town.sounds[h.sound].name} {h.Key}", group = "Town", clip = clip, left = loud * left, right = loud * right, pitch = (float)h.pitch, cutoff = h.dull > 0.0 ? (float)TownHearing.Cutoff(h.dull) : 0f, start = h.start - FromClock });
        }
    }
#else
    static void Town(Standing s, List<VoiceHeard> all, bool strokes, double to = 0.0) { }
#endif
}
