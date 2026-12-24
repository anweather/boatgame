using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// The places heard with shut eyes (-ears): eight walks through places built of boxes and hills, each heard as the game plays today, as it would with the recordings and today's placing, and with -ears; WAVs, and what the ears were told each second (<name>.txt). Usage: soundrender places <folder> <banks> <place banks> [only=name].
public sealed class PlaceClips
{
    public float[] Wind, Sea, Surf, RainLight, RainHeavy, Fire;
    readonly Dictionary<string, float[]> made = new();
    readonly string places;

    public PlaceClips(string banks, string places)
    {
        this.places = places;
        float[] Of(PartsPlan plan, SoundRecipe otherwise) => NewSounds.Recorded ? PartsMixer.Loop(plan, Track.ReadWav(Path.Combine(banks, plan.name + ".wav")), Noise.Rate) : otherwise.Looped();
        Wind = Of(RecordedParts.Wind, SeaRecipes.WindPlayed);
        Sea = Of(RecordedParts.Sea, SeaRecipes.SeaPlayed);
        Surf = Of(RecordedParts.Surf, WorldRecipes.SurfPlayed);
        RainLight = Of(RecordedParts.RainLight, SeaRecipes.RainPlayed);
        RainHeavy = SeaRecipes.TwoRains ? Of(RecordedParts.RainHeavy, SeaRecipes.Rain2) : RainLight;
        Fire = Of(RecordedParts.Fire, WorldRecipes.Fire2);
    }

    float[] Place(PartsPlan plan)
    {
        if (!made.TryGetValue(plan.name, out var loop)) made[plan.name] = loop = RecordedParts.PlaceLoop(plan, Track.ReadWav(Path.Combine(places, plan.name + ".wav")), Noise.Rate);
        return loop;
    }

    public float[] Rain(RainOn.On on) => Place(RecordedParts.OfRain(on));

    public float[] Grove(Groves.Kind kind) => kind == Groves.Kind.Needle ? WoodRecipes.Needles.Looped() : Place(RecordedParts.OfGrove(kind));
}

public static class PlacesByEar
{
    static PlaceClips today, recorded;

    sealed class Scenes
    {
        public string name;
        public float seconds;
        public Func<EarScene> scene;
        public EarMix.Walk walk;
        public Action<EarMix> set;
        public bool speakers;
    }

    public static int Render(string[] args)
    {
        string folder = args[1];
        string only = Array.Find(args, a => a.StartsWith("only="))?.Substring(5);
        Directory.CreateDirectory(folder);
        Switch(false);
        today = new PlaceClips(null, args[3]);
        var todays = All();
        var jobs = new List<(Scenes scene, string way)>();
        for (int i = 0; i < todays.Count; i++)
        {
            if (only != null && todays[i].name != only) continue;
            Mix(todays[i], today, false, false).Write(Path.Combine(folder, todays[i].name + "-now.wav"));
        }
        Switch(true);
        recorded = new PlaceClips(args[2], args[3]);
        foreach (var s in All())
        {
            if (only != null && s.name != only) continue;
            Mix(s, recorded, false, false).Write(Path.Combine(folder, s.name + "-before.wav"));
            var heard = Mix(s, recorded, true, false);
            Console.WriteLine($"{s.name}: {s.seconds:0} s");
            heard.Write(Path.Combine(folder, s.name + "-new.wav"));
            File.WriteAllLines(Path.Combine(folder, s.name + ".txt"), heard.told);
            if (s.speakers) Mix(s, recorded, true, true).Write(Path.Combine(folder, s.name + "-new-speakers.wav"));
        }
        return 0;
    }

    static void Switch(bool on) => NewSounds.On = NewSounds.Recorded = on;

    static EarMix Mix(Scenes s, PlaceClips clips, bool ears, bool speakers)
    {
        var mix = new EarMix(s.scene(), clips, ears, speakers, s.seconds);
        s.set(mix);
        return mix.Go(s.walk);
    }

    static float[] Asked(string name) => Array.Find(AskedRecipes.Played, r => r.recipe.name == name).recipe.Once();

    static EarMix.Walk Along(params (float t, float x, float z, float facing)[] way) => t => Path_(way, t, null);

    static EarMix.Walk Over(Func<Vector2, float> ground, params (float t, float x, float z, float facing)[] way) => t => Path_(way, t, ground);

    static (Vector3, float) Path_((float t, float x, float z, float facing)[] way, float t, Func<Vector2, float> ground)
    {
        int i = 0;
        while (i + 2 < way.Length && way[i + 1].t <= t) i++;
        var (a, b) = (way[i], way[Math.Min(i + 1, way.Length - 1)]);
        float k = b.t > a.t ? Mathf.Clamp01((t - a.t) / (b.t - a.t)) : 0f;
        var at = new Vector2(Mathf.Lerp(a.x, b.x, k), Mathf.Lerp(a.z, b.z, k));
        return (new Vector3(at.x, Mathf.Max(ground?.Invoke(at) ?? 2f, -0.3f) + 1.6f, at.y), Mathf.LerpAngle(a.facing, b.facing, Mathf.SmoothStep(0f, 1f, k)));
    }

    static void Steps(EarMix m, float from, float to, SoundRecipe[] kind, float level)
    {
        int n = 0;
        for (float t = from; t < to; t += 0.52f, n++)
            m.shots.Add(new EarMix.Shot { at = t, clip = kind[n % kind.Length].Once(), volume = level, pitch = 0.95f + 0.03f * (n * 7 % 4), group = "Steps" });
    }

    static void At(EarMix m, float at, string name, Vector3 where, float volume, float near, float far, float pitch = 1f) =>
        m.shots.Add(new EarMix.Shot { at = at, clip = Asked(name), volume = volume, pitch = pitch, near = near, far = far, where = _ => where, group = name.Split(':')[0] });

    static float Shore(float inland) => inland < 0f ? Mathf.Max(inland * 0.06f, -30f) : 2.4f * (1f - Mathf.Exp(-inland / 14f));

    static bool Breaking(float ground) => ground < -0.05f && ground > -1.6f;

    static List<Scenes> All() => new() { Wood(), Town(), Hut(), Arch(), Hill(), Fog(), Far(), Beach() };

    static Scenes Wood()
    {
        float Ground(Vector2 p) => Shore(p.y + 60f) + 9f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(20f, 90f, p.y));
        EarScene Make()
        {
            var s = new EarScene { ground = Ground, breaks = p => Breaking(Ground(p)) };
            for (int i = 0; i < 46; i++) s.groves.Add(Groves.Kind.Palm, new Vector2(-45f + 90f * Seeded.Unit(3, i), -28f + 38f * Seeded.Unit(4, i)), 3.5f);
            for (int i = 0; i < 160; i++) s.groves.Add(Groves.Kind.Leaf, new Vector2(-70f + 140f * Seeded.Unit(5, i), 34f + 80f * Seeded.Unit(6, i)), 5f);
            for (int i = 0; i < 40; i++) s.groves.Add(Groves.Kind.Grass, new Vector2(-40f + 80f * Seeded.Unit(7, i), 12f + 18f * Seeded.Unit(8, i)), 0.5f);
            return s;
        }
        return new Scenes
        {
            name = "wood-in-a-gust", seconds = 60f, scene = Make, walk = Over(Ground, (0f, 0f, -14f, 0f), (20f, 0f, -14f, 0f), (44f, 0f, 52f, 0f), (60f, 0f, 52f, 40f)),
            set = m =>
            {
                m.wind = 6.5f;
                m.gusty = 0.28f;
                m.waves = 0.5f;
                Steps(m, 20f, 44f, DeedRecipes.SandPlayed, DeedRecipes.StepLevel * DeedRecipes.SandShare);
            },
        };
    }

    static Scenes Town()
    {
        float Ground(Vector2 p) => p.y < 0f ? -4f : 2f;
        EarScene Make()
        {
            var s = new EarScene { ground = Ground, breaks = p => p.y < -40f && p.y > -46f && p.x > -120f && p.x < 60f, under = _ => Stuff.Stone, hut = _ => false };
            s.Box(-40f, 0f, 14f, -1.3f, 9f, 60f, Stuff.Stone).Box(1.3f, 0f, 14f, 40f, 9f, 34f, Stuff.Stone);
            s.Box(1.3f, 0f, 48f, 40f, 9f, 60f, Stuff.Stone).Box(-1.3f, 0f, 60f, 1.3f, 9f, 61f, Stuff.Stone);
            s.Box(1.3f, 0f, 34f, 1.9f, 9f, 39.2f, Stuff.Stone).Box(1.3f, 0f, 40.8f, 1.9f, 9f, 48f, Stuff.Stone).Box(1.3f, 2.6f + 2f, 39.2f, 1.9f, 9f, 40.8f, Stuff.Stone);
            s.Box(18f, 0f, 34f, 19f, 9f, 48f, Stuff.Stone).Box(1.3f, 8.5f, 34f, 19f, 9.2f, 48f, Stuff.Wood);
            return s;
        }
        return new Scenes
        {
            name = "quay-lane-hall", seconds = 56f, scene = Make, walk = Along((0f, 0f, 3f, 0f), (12f, 0f, 3f, 0f), (32f, 0f, 38f, 0f), (36f, 0f, 40f, 90f), (41f, 6f, 40f, 90f), (56f, 9f, 41f, 90f)),
            set = m =>
            {
                m.wind = 8f;
                m.gusty = 0.2f;
                m.waves = 0.7f;
                Steps(m, 12f, 41f, DeedRecipes.BoardsPlayed, DeedRecipes.StepLevel);
                Steps(m, 46f, 50f, DeedRecipes.BoardsPlayed, DeedRecipes.StepLevel);
                for (int i = 0; i < 26; i++) At(m, 1f + 2.1f * i, "Peg: knock", new Vector3(-14f, 3f, 8f), 0.6f, 3f, 120f, 0.8f);
                At(m, 52f, "Door: bar", new Vector3(14f, 3f, 44f), 0.6f, 2f, 30f);
            },
        };
    }

    static bool InHut(Vector3 p) => Mathf.Abs(p.x) < 3.4f && Mathf.Abs(p.z) < 3.4f && p.y < 6f;

    static Scenes Hut()
    {
        float Ground(Vector2 p) => Shore(p.y + 75f);
        EarScene Make()
        {
            var s = new EarScene { ground = Ground, breaks = p => Breaking(Ground(p)), hut = InHut };
            s.Box(-3.6f, 0f, -3.6f, -3.4f, 4.9f, 3.6f, Stuff.Thatch).Box(3.4f, 0f, -3.6f, 3.6f, 4.9f, 3.6f, Stuff.Thatch).Box(-3.6f, 0f, -3.6f, 3.6f, 4.9f, -3.4f, Stuff.Thatch);
            s.Box(-3.6f, 0f, 3.4f, -0.5f, 4.9f, 3.6f, Stuff.Thatch).Box(0.5f, 0f, 3.4f, 3.6f, 4.9f, 3.6f, Stuff.Thatch).Box(-0.5f, 4.2f, 3.4f, 0.5f, 4.9f, 3.6f, Stuff.Thatch);
            s.Box(-4.2f, 4.9f, -4.2f, 4.2f, 5.2f, 4.2f, Stuff.Thatch);
            for (int i = 0; i < 5; i++) s.Box(-1.2f + i * 1.8f, 5.6f, 24f + 0.8f * (i % 2), 1.4f + i * 1.8f, 6f, 27f + 0.8f * (i % 2), Stuff.Leaves);
            for (int i = 0; i < 12; i++) s.groves.Add(Groves.Kind.Palm, new Vector2(-10f + 2f * i, 25f + 3f * (i % 3)), 4f);
            return s;
        }
        return new Scenes
        {
            name = "rain-on-the-roof", seconds = 60f, scene = Make, walk = Over(Ground, (0f, 0f, -0.5f, 0f), (16f, 0f, -0.5f, 0f), (22f, 0f, 8f, 0f), (30f, 0f, 10f, 0f), (38f, 2f, 25f, 0f), (46f, 2f, 25f, 180f), (54f, 0f, 1.5f, 180f), (60f, 0f, 0f, 180f)),
            set = m =>
            {
                m.wind = 5f;
                m.waves = 0.5f;
                m.rain = t => t < 40f ? 0.65f : Mathf.Max(0f, 0.65f - (t - 40f) * 0.13f);
                m.loops.Add((new Vector3(1.2f, 2.4f, 0.8f), m.Fire, WorldRecipes.FireLevel * 0.5f, 0.9f, 40f));
                Steps(m, 16f, 23f, DeedRecipes.SandPlayed, DeedRecipes.StepLevel * DeedRecipes.SandShare);
                Steps(m, 30f, 38f, DeedRecipes.SandPlayed, DeedRecipes.StepLevel * DeedRecipes.SandShare);
            },
        };
    }

    static Scenes Arch()
    {
        float Ground(Vector2 p) => 2.5f - 0.0006f * p.x * p.x - Mathf.Max(0f, Mathf.Abs(p.y) - 20f) * 0.05f;
        EarScene Make()
        {
            var s = new EarScene { ground = Ground, breaks = p => Breaking(Ground(p)) && Mathf.Abs(p.x) < 90f, under = _ => Stuff.Sand };
            s.Box(-75f, -5f, -26f, -46f, 80f, 26f, Stuff.Stone).Box(46f, -5f, -26f, 75f, 80f, 26f, Stuff.Stone);
            for (int i = 0; i < 5; i++) s.Box(-46f + 6f * i, 40f + 5f * i, -26f, -40f + 6f * i, 80f, 26f, Stuff.Stone).Box(46f - 6f * i, 40f + 5f * i, -26f, 40f - 6f * i, 80f, 26f, Stuff.Stone);
            return s.Box(-16f, 65f, -26f, 16f, 80f, 26f, Stuff.Stone);
        }
        return new Scenes
        {
            name = "under-the-arch", seconds = 48f, scene = Make, walk = Over(Ground, (0f, 0f, -85f, 0f), (4f, 0f, -85f, 0f), (28f, 12f, 0f, 0f), (48f, 12f, 0f, 60f)),
            set = m =>
            {
                m.wind = 5f;
                m.waves = 0.6f;
                Steps(m, 4f, 28f, DeedRecipes.SandPlayed, DeedRecipes.StepLevel * DeedRecipes.SandShare);
                At(m, 1.5f, "Peg: knock", new Vector3(1f, 2.5f, -83f), 0.8f, 3f, 200f, 0.8f);
                foreach (float t in new[] { 31f, 35.5f }) At(m, t, "Peg: knock", new Vector3(13f, 3f, 1.5f), 0.8f, 3f, 200f, 0.8f);
                At(m, 40f, "Bell: rung", new Vector3(16f, 4f, 3f), 0.7f, 3f, 200f);
            },
        };
    }

    static Scenes Hill()
    {
        float Ground(Vector2 p)
        {
            float away = p.magnitude;
            return Mathf.Min(Shore(150f - away), 40f) + 38f * Mathf.Exp(-away * away / (2f * 42f * 42f));
        }
        var from = WindGusts.Drift(1).normalized * -1f;
        (float, float, float, float) On(float t, float along, float face) => (t, from.x * along, from.y * along, Mathf.Atan2(from.x, from.y) * Mathf.Rad2Deg + face);
        return new Scenes
        {
            name = "over-the-hill", seconds = 60f, scene = () => new EarScene { ground = Ground, breaks = p => Breaking(Ground(p)) },
            walk = Over(Ground, On(0f, 135f, 180f), On(8f, 135f, 180f), On(26f, 0f, 180f), On(36f, 0f, 180f), On(50f, -75f, 180f), On(60f, -75f, 180f)),
            set = m =>
            {
                m.wind = 9f;
                m.gusty = 0.2f;
                m.waves = 0.9f;
            },
        };
    }

    static Scenes Fog()
    {
        float Ground(Vector2 p) => p.y > 150f ? Mathf.Min(45f, (p.y - 150f) * 4f) - 2f : -20f;
        float Beach(Vector2 p) => p.y > 150f ? Mathf.Min(12f, (p.y - 150f) * 0.08f) - 1f : -20f;
        return new Scenes
        {
            name = "a-knock-in-fog", seconds = 45f, scene = () => new EarScene { ground = p => p.x > 5000f ? Beach(p) : Ground(p) },
            walk = t => (new Vector3(t < 32f ? 0f : 9000f, 1.8f, t < 16f ? -150f : t < 32f ? 50f : 50f), 0f),
            set = m =>
            {
                m.wind = 1.5f;
                m.waves = 0.2f;
                m.strength = 0.8f;
                m.surfs = false;
                foreach (float t in new[] { 2f, 9f, 18f, 25f, 34f, 40f })
                {
                    var on = new Vector3(t < 32f ? 0f : 9000f, 1.4f, (t < 16f ? -150f : 50f) + 1.2f);
                    At(m, t, t is 9f or 25f or 40f ? "Bell: rung" : "Bell: flat", on, 0.9f, 3f, 400f);
                }
            },
        };
    }

    static Scenes Far()
    {
        return new Scenes
        {
            name = "a-bell-near-and-far", seconds = 36f, scene = () => new EarScene { ground = _ => -20f }, walk = t => (new Vector3(0f, 1.8f, 0f), 0f),
            set = m =>
            {
                m.wind = 2f;
                m.waves = 0.3f;
                m.strength = 0.8f;
                m.surfs = false;
                float[] far = { 20f, 100f, 400f };
                for (int i = 0; i < 6; i++) At(m, 2f + 5.5f * i, i % 2 == 0 ? "Bell: rung" : "Peg: knock", new Vector3(far[i / 2] * 0.5f, 3f, far[i / 2] * 0.87f), 1f, 40f, 1200f, i % 2 == 0 ? 1f : 0.7f);
            },
        };
    }

    static Scenes Beach()
    {
        float Ground(Vector2 p)
        {
            float bay = p.x > 60f && p.x < 130f ? 60f : 0f;
            return Shore(p.y - bay + 6f * Mathf.Sin(p.x * 0.05f));
        }
        return new Scenes
        {
            name = "turning-on-the-beach", seconds = 60f, speakers = true, scene = () => new EarScene { ground = Ground, breaks = p => Breaking(Ground(p)) },
            walk = Over(Ground, (0f, 0f, 14f, 0f), (6f, 0f, 14f, 0f), (12f, 0f, 14f, 90f), (18f, 0f, 14f, 180f), (24f, 0f, 14f, 270f), (30f, 0f, 14f, 90f), (60f, 46f, 14f, 90f)),
            set = m =>
            {
                m.wind = 4f;
                m.waves = 0.6f;
                Steps(m, 30f, 59f, DeedRecipes.SandPlayed, DeedRecipes.StepLevel * DeedRecipes.SandShare);
            },
        };
    }
}
