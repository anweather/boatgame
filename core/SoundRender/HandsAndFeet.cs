using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

// What hands and feet sound like at the places a player stands (223), as sound files for two ears, each three ways: as the game plays it now, with -sound-2, and with -ears; the sea, the wind, the surf and the fire of the place under them, the same in all three. Run by soundrender hands-and-feet <folder> <banks> [bare].
public static class HandsAndFeet
{
    public enum Way { Now, Before, New }

    const float Sea = 0.7f;
    static HeldSamples bank;
    static readonly Dictionary<string, float[]> beds = new();
    static bool bare;

    sealed class Ears
    {
        readonly Track left, right;
        readonly Way way;
        readonly float[] into = new float[(int)(TouchMixer.Longest * Noise.Rate)];
        readonly List<TouchLaid> laid = new();
        readonly float seconds;

        public Ears(float seconds, Way way)
        {
            this.seconds = seconds;
            this.way = way;
            left = new Track(seconds);
            right = new Track(seconds);
        }

        public Way Way => way;

        public void Bed(string name, float loud, float side = 0f)
        {
            if (bare) return;
            var clip = beds[name];
            var (l, r) = Pan(side);
            left.Loop(clip, _ => loud * l, _ => 1f, 3.0);
            right.Loop(clip, _ => loud * r, _ => 1f, 3.0 + 0.5 * clip.Length / Noise.Rate);
        }

        static (float, float) Pan(float side)
        {
            float a = (Mathf.Clamp(side, -1f, 1f) + 1f) * Mathf.PI * 0.25f;
            return (Mathf.Cos(a), Mathf.Sin(a));
        }

        public void Clip(float[] clip, double at, float volume, float pitch = 1f, float side = 0f)
        {
            var (l, r) = Pan(side);
            left.Once(clip, at, volume * l, pitch);
            right.Once(clip, at, volume * r, pitch);
        }

        public void Lay(double at, float volume, Action<List<TouchLaid>> lay, float side = 0f)
        {
            laid.Clear();
            lay(laid);
            int n = TouchMixer.Mix(bank, laid, into);
            if (n < 2) return;
            var clip = new float[n];
            Array.Copy(into, clip, n);
            Clip(clip, at, volume, 1f, side);
        }

        public void Write(string path)
        {
            using var w = new BinaryWriter(File.Create(path));
            int n = left.data.Length, bytes = n * 4;
            w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            w.Write(36 + bytes);
            w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
            w.Write(16);
            w.Write((short)1);
            w.Write((short)2);
            w.Write(Noise.Rate);
            w.Write(Noise.Rate * 4);
            w.Write((short)4);
            w.Write((short)16);
            w.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            w.Write(bytes);
            for (int i = 0; i < n; i++)
            {
                w.Write((short)(Math.Clamp(left.data[i], -1f, 1f) * 32767f));
                w.Write((short)(Math.Clamp(right.data[i], -1f, 1f) * 32767f));
            }
        }
    }

    static float Fall(float near, float far, float metres)
    {
        float edge = Mathf.InverseLerp(far * 0.6f, far, metres);
        return metres >= far ? 0f : (metres <= near ? 1f : near / metres) * (1f - edge * edge * (3f - 2f * edge));
    }

    static readonly Dictionary<(string, bool), float[][]> made = new();

    static float[][] Takes(string name, bool second, SoundRecipe[] first, SoundRecipe[] next)
    {
        lock (made)
        {
            if (!made.TryGetValue((name, second), out var clips)) made[(name, second)] = clips = Array.ConvertAll(second ? next : first, r => r.Once());
            return clips;
        }
    }

    static int OldTake(Way way, int step) => way == Way.Before ? Mathf.Min((int)(Seeded.Unit(DeedRecipes.StepSeed, step, 0) * 3f), 2) : step % 3;

    static float OldPitch(Way way, int step) => way == Way.Before ? 0.93f + 0.14f * Seeded.Unit(DeedRecipes.StepSeed, step, 1) : 0.95f + 0.05f * ((step + 1) % 2);

    static void Step(Ears e, double at, Footfall f, float volume = -1f, float side = 0f)
    {
        if (e.Way == Way.New)
        {
            e.Lay(at, volume < 0f ? TouchLevels.Steps : volume, l => StepsHeard.Lay(l, f), side);
            return;
        }
        if (volume >= 0f) return;
        bool second = e.Way == Way.Before, wading = f.on == FootOn.Wade, boards = f.on is FootOn.Deck or FootOn.Floor or FootOn.Mat or FootOn.Rung;
        int deep = f.depth < DeedRecipes.WadeKnee ? 0 : f.depth < DeedRecipes.WadeWaist ? 1 : 2;
        var clips = wading ? Takes("wade" + deep, second, DeedRecipes.Wade(deep), DeedRecipes.Wade2(deep)) : boards ? Takes("boards", second, DeedRecipes.Boards, DeedRecipes.Boards2) : Takes("sand", second, DeedRecipes.Sand, DeedRecipes.Sand2);
        float far = Mathf.InverseLerp(0.05f, 1.1f, f.depth), level = DeedRecipes.StepLevel * (wading ? Mathf.Lerp(DeedRecipes.WadeShallow, DeedRecipes.WadeDeep, far) : boards ? 1f : DeedRecipes.SandShare), pitch = wading ? 1.05f - 0.15f * far : 1f;
        if (f.drop > StepsHeard.LandsFrom)
        {
            e.Clip(clips[f.count % 3], at, level * 1.4f, 0.8f * pitch);
            return;
        }
        if (boards && DeedRecipes.Creaks(f.count)) e.Clip(Takes("creak", false, DeedRecipes.Creak, DeedRecipes.Creak)[f.count % 3], at, level * DeedRecipes.CreakShare, pitch);
        e.Clip(clips[OldTake(e.Way, f.count)], at, level * (f.speed > 2.5f ? 1.2f : 1f), pitch * OldPitch(e.Way, f.count));
    }

    static double Walk(Ears e, double from, double until, FootOn on, float speed, ref int count, float depth = 0f, float kilos = 0f, Func<double, float> depths = null)
    {
        float stride = speed > 2.5f ? DeedRecipes.RunStride : DeedRecipes.Stride, along = 0f;
        for (double at = from; at < until;)
        {
            int k = count++;
            float gone = e.Way == Way.New ? StepsGait.Stride(speed, k) : stride;
            bool boards = on is FootOn.Deck or FootOn.Floor;
            Step(e, at, new Footfall { on = on, speed = speed, count = k, kilos = kilos, depth = depths != null ? depths(at) : depth, beam = boards ? StepsHeard.OverBeam(along) : 0f, creak = boards ? StepsHeard.CreakOf(7, new Vector2(0.2f + 0.1f * (k % 2), along)) : 0f });
            at += gone / speed;
            along += gone;
        }
        if (e.Way == Way.New && speed > 0.7f) Step(e, until + 0.12, new Footfall { on = on, speed = StepsGait.StopSpeed, count = count++, depth = depths != null ? depths(until) : depth });
        return until;
    }

    static void Beach(Ears e)
    {
        e.Bed("surf", WorldRecipes.SurfLevel * 0.35f, 0.4f);
        e.Bed("wind", 0.05f);
        int k = 0;
        Walk(e, 1.0, 9.0, FootOn.Sand, 1.3f, ref k);
        Walk(e, 10.5, 15.5, FootOn.Sand, 3.4f, ref k);
        Walk(e, 16.5, 23.0, FootOn.WetSand, 1.4f, ref k);
        Walk(e, 23.5, 38.0, FootOn.Wade, 1.1f, ref k, 0f, 0f, t => Mathf.Lerp(0.1f, 1f, (float)((t - 23.5) / 14.5)));
    }

    static void Raft(Ears e)
    {
        e.Bed("sea", SeaRecipes.WashLoud(0.6f, SeaRecipes.Breaking(1.5f), 1f) * Sea);
        e.Bed("wind", 0.07f);
        int k = 40;
        Walk(e, 1.0, 9.0, FootOn.Deck, 0.8f, ref k);
        Walk(e, 10.0, 17.0, FootOn.Deck, 1.5f, ref k);
        Walk(e, 18.0, 21.5, FootOn.Deck, 2.8f, ref k);
        Step(e, 22.6, new Footfall { on = FootOn.Deck, drop = 3.6f, count = k++ });
        Walk(e, 24.0, 31.0, FootOn.Deck, 1.1f, ref k, 0f, 35f);
        Step(e, 32.2, new Footfall { on = FootOn.Deck, drop = 1.8f, count = k++ });
    }

    static void Hill(Ears e)
    {
        e.Bed("leaves", 0.25f);
        int k = 80;
        double t = 1.0;
        foreach (var on in new[] { FootOn.Earth, FootOn.Grass, FootOn.Leaves, FootOn.Rock, FootOn.Shingle, FootOn.Mat, FootOn.Thatch })
        {
            Walk(e, t, t + 5.0, on, 1.4f, ref k);
            t += 5.6;
        }
    }

    static void Room(Ears e)
    {
        e.Bed("fire", WorldRecipes.FireLevel * 0.35f, -0.5f);
        int k = 120;
        Walk(e, 1.0, 8.0, FootOn.Floor, 1.2f, ref k);
        Walk(e, 8.6, 13.0, FootOn.Mat, 0.9f, ref k);
        Walk(e, 14.0, 19.0, FootOn.Rung, 0.8f, ref k);
        Walk(e, 20.0, 25.0, FootOn.Floor, 0.6f, ref k);
    }

    static void Oars(Ears e)
    {
        e.Bed("sea", SeaRecipes.WashLoud(0.3f, SeaRecipes.Breaking(0.5f), 1f) * Sea);
        const float period = 2.2f;
        int stroke = 0;
        for (double at = 1.0; at < 40.0; at += period, stroke++)
            for (int side = 0; side < 2; side++)
            {
                float where = side == 0 ? -0.6f : 0.6f, fall = Fall(TouchLevels.OarsNear, TouchLevels.OarsFar, 1.9f);
                if (e.Way == Way.New)
                {
                    int count = stroke * 2 + side * 57;
                    e.Lay(at + RowingHeard.Apart(stroke, side), TouchLevels.Strokes * fall, l => RowingHeard.Stroke(l, count, period, 0.8f, false), where);
                }
                else if (e.Way == Way.Before)
                    e.Clip(Takes("oar", true, DeedRecipes.Oar2, DeedRecipes.Oar2)[DeedRecipes.OarTake(stroke, side)], at, DeedRecipes.OarLevel * DeedRecipes.OarLoud(stroke, side) * fall, DeedRecipes.OarPitch(stroke, side), where);
                else
                {
                    e.Clip(Takes("dip", false, new[] { DeedRecipes.Dip }, null)[0], at, DeedRecipes.OarLevel * fall, 0.95f + 0.1f * side, where);
                    e.Clip(Takes("pull", false, new[] { DeedRecipes.Pull }, null)[0], at + 0.12 * period, DeedRecipes.OarLevel * 0.7f * fall, 0.95f + 0.1f * side, where);
                }
            }
    }

    static readonly (double at, string what, Action<List<TouchLaid>, int> lay)[] hands =
    {
        (1.0, "takes a pot by its rim", (l, k) => Touches.TakeHold(l, TouchStuff.Clay, 1.2f, 0.7f, k)),
        (2.6, "its lid on", (l, k) => Touches.Lidded(l, TouchStuff.Clay, k)),
        (4.2, "sets it on the boards", (l, k) => Touches.SetDown(l, TouchStuff.Clay, 2f, TouchStuff.Oak, 0.5f, k)),
        (6.4, "a stone set down on earth", (l, k) => Touches.SetDown(l, TouchStuff.Stone, 4f, TouchStuff.Sand, 0.8f, k)),
        (8.0, "a stone on a stone", (l, k) => Touches.SetDown(l, TouchStuff.Stone, 2f, TouchStuff.Stone, 0.6f, k)),
        (10.0, "a basket taken", (l, k) => Touches.TakeHold(l, TouchStuff.Basket, 1f, 0.8f, k)),
        (11.4, "and put down", (l, k) => Touches.SetDown(l, TouchStuff.Basket, 2f, TouchStuff.Oak, 0.7f, k)),
        (13.4, "coins in a palm", (l, k) => Touches.Coins(l, 5, k)),
        (15.4, "a knife on a stick", (l, k) => Touches.Carved(l, k)),
        (16.0, "again", (l, k) => Touches.Carved(l, k)),
        (16.7, "again", (l, k) => Touches.Carved(l, k)),
        (18.4, "the fire poked", (l, k) => Touches.Poked(l, k)),
        (20.8, "a torch lit", (l, k) => Touches.TorchLit(l, k)),
        (23.6, "a rope hauled", (l, k) => Touches.Hauled(l, 0.6f, k)),
        (24.5, "hand over hand", (l, k) => Touches.Hauled(l, 0.8f, k)),
        (25.4, "hand over hand", (l, k) => Touches.Hauled(l, 0.7f, k)),
        (26.8, "a rope run out", (l, k) => Touches.RopeRuns(l, 1.6f, 1.2f, k)),
        (28.6, "a knot pulled tight", (l, k) => Touches.Knotted(l, k)),
        (30.6, "bamboo on bamboo", (l, k) => Touches.SetDown(l, TouchStuff.Bamboo, 1f, TouchStuff.Bamboo, 0.8f, k)),
        (32.0, "shells dropped in a basket", (l, k) => Touches.SetDown(l, TouchStuff.Shell, 0.2f, TouchStuff.Basket, 1.6f, k)),
        (33.6, "iron on stone", (l, k) => Touches.SetDown(l, TouchStuff.Iron, 1f, TouchStuff.Stone, 0.8f, k)),
        (35.4, "an oar taken from its place", (l, k) => Touches.OarTaken(l, k)),
    };

    static void Hands(Ears e)
    {
        e.Bed("fire", WorldRecipes.FireLevel * 0.5f, -0.4f);
        e.Bed("surf", WorldRecipes.SurfLevel * 0.08f, 0.6f);
        int k = 200;
        foreach (var (at, what, lay) in hands)
        {
            k += 3;
            int count = k;
            if (e.Way == Way.New) e.Lay(at, TouchLevels.Hands, l => lay(l, count));
            else if (what == "coins in a palm") e.Clip(Named("Trade: coins"), at, 0.6f);
        }
    }

    static float[] Named(string name)
    {
        foreach (var (_, r) in AskedRecipes.All)
            if (r.name == name) return Takes(name, false, new[] { r }, null)[0];
        throw new ArgumentException(name);
    }

    static void Hulls(Ears e)
    {
        e.Bed("sea", SeaRecipes.WashLoud(0.5f, SeaRecipes.Breaking(1f), 1f) * Sea);
        if (e.Way != Way.New) return;
        int k = 300;
        double t = 1.5;
        foreach (var what in new[] { HullMeets.Sand, HullMeets.Dock, HullMeets.Hull, HullMeets.Rock })
            foreach (float speed in new[] { 0.5f, 2f })
            {
                int count = k++;
                e.Lay(t, TouchLevels.Hulls, l => HullsHeard.Struck(l, what, speed, 1.2f, count));
                float going = speed * 0.7f;
                for (double at = t + 0.3; going > HullsHeard.ScrapesFrom && what != HullMeets.Hull; at += HullsHeard.ScrapeEach, going *= 0.68f)
                {
                    float now = going;
                    int slid = k++;
                    e.Lay(at, TouchLevels.Hulls, l => HullsHeard.Slid(l, what, now, 1.2f, slid));
                }
                t += speed < 1f ? 3.0 : 4.6;
            }
    }

    static void Behind(Ears e)
    {
        e.Bed("sea", SeaRecipes.WashLoud(0.6f, SeaRecipes.Breaking(1.5f), 1f) * Sea);
        var walkers = new WalkersHeard();
        const float dt = 1f / 30f;
        var ear = new Vector3(0f, 1.6f, 0f);
        for (int i = 0; i * dt < 34f; i++)
        {
            float t = i * dt;
            void Is(int id, Vector3 at, FootOn on, Vector3 from, float step) => walkers.Is(id, at, at, on, from, step);
            walkers.Begin();
            Is(1, new Vector3(-1.5f + 0.1f * t, 0f, -7f + Mathf.PingPong(1.3f * t, 9f)), FootOn.Deck, ear, dt);
            if (t > 10f) Is(2, new Vector3(5f - Mathf.PingPong(1.1f * (t - 10f), 6f), 0f, 2.5f), FootOn.Deck, ear, dt);
            for (int c = 0; t > 20f && c < 6; c++) Is(10 + c, new Vector3(-6f + Mathf.PingPong(1.2f * t + 2.1f * c, 10f), 0f, 6f + 0.8f * c), FootOn.Deck, ear, dt);
            bool shuffles = walkers.End(dt);
            foreach (var w in walkers.All)
                if (w.due && w.clear)
                    Step(e, t, new Footfall { on = w.on, speed = w.speed, count = w.steps + 37 * w.id }, TouchLevels.Others * Fall(TouchLevels.OthersNear, TouchLevels.OthersFar, w.near), w.at.x / Mathf.Max(w.near, 0.5f));
            if (shuffles && e.Way == Way.New) e.Lay(t, TouchLevels.Shuffle * Fall(TouchLevels.OthersNear, TouchLevels.OthersFar, (walkers.RestAt - ear).magnitude), l => walkers.Shuffle(l), walkers.RestAt.x / 8f);
        }
    }

    static void Breath(Ears e)
    {
        e.Bed("wind", 0.1f);
        var body = new BodyHeard();
        const float dt = 1f / 30f;
        int k = 400;
        for (double at = 0.5; at < 9.0; at += 0.55)
            Step(e, at, new Footfall { on = FootOn.Rung, speed = 0.9f, count = k++ });
        for (int i = 0; i * dt < 38f; i++)
        {
            float t = i * dt;
            body.Step(dt, false, t < 9.5f, false, t > 14f ? 3f : 0f);
            if (e.Way != Way.New) continue;
            e.Lay(t, TouchLevels.Breath, l => body.Breathes(l));
            e.Lay(t, TouchLevels.Breath, l => body.Shivers(l));
            e.Lay(t, TouchLevels.Cloak, l => body.Pulled(l, t < 12f ? 5f : 7f + 7f * Mathf.Sin((t - 12f) * 0.35f)));
        }
    }

    static readonly (string name, float seconds, Action<Ears> play)[] Places =
    {
        ("1-beach", 39f, Beach), ("2-raft", 34f, Raft), ("3-hill", 41f, Hill), ("4-room", 27f, Room), ("5-oars", 42f, Oars), ("6-hands", 38f, Hands), ("7-hulls", 33f, Hulls), ("8-behind-you", 34f, Behind), ("9-breath", 38f, Breath),
    };

    public static int Render(string folder, string banks, bool alone)
    {
        bare = alone;
        Directory.CreateDirectory(folder);
        bank = HeldSamples.Of(Track.ReadWav(Path.Combine(banks, "touch.wav")));
        NewSounds.On = true;
        foreach (var plan in new[] { RecordedParts.Sea, RecordedParts.Surf, RecordedParts.Wind, RecordedParts.Fire }) beds[plan.name] = PartsMixer.Loop(plan, Track.ReadWav(Path.Combine(banks, plan.name + ".wav")), Noise.Rate);
        beds["leaves"] = WoodRecipes.Of(WoodVoices.Voice.Leaves).Looped();
        var jobs = new List<(string, float, Action<Ears>, Way)>();
        foreach (var (name, seconds, play) in Places)
            foreach (Way way in Enum.GetValues(typeof(Way))) jobs.Add((name, seconds, play, way));
        Parallel.ForEach(jobs, new ParallelOptions { MaxDegreeOfParallelism = 4 }, j =>
        {
            var e = new Ears(j.Item2, j.Item4);
            j.Item3(e);
            e.Write(Path.Combine(folder, $"{j.Item1}-{j.Item4.ToString().ToLowerInvariant()}.wav"));
        });
        Console.WriteLine($"{jobs.Count} files in {Path.GetFullPath(folder)}");
        return 0;
    }
}
