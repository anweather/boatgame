using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Renders the game's own sounds to WAV files with no Unity (T179): each recipe the sea, the world, the deeds and the names ask for (SeaRecipes, WorldRecipes, DeedRecipes, AskedRecipes, ThunderSound), played at named settings with the game's own levels and pitches, the wind turned by the game's own gusts (WindGusts) at a still ear, and a list of what each file is (ours.tsv). Usage: soundrender heard <folder> [levels] (what was new and silent, WhatOneHears.cs), places <folder> <banks> <place banks> [only=name] (the places heard with shut eyes, PlacesByEar.cs), voyage (twenty minutes heard as one, Voyage.cs), sea-by-ear <folder> <banks> <banks of -sound-3> (the places on the water, SeaScenes.cs), murmurs <folder> (people talking, Murmurs.cs), fire-sings <folder> (three evenings at the fire, FireEvenings.cs), or soundrender [folder] [-sound-2] [-sound-3 banks] [-song [only=name]], the second for the new recipes behind that switch (E1335), the third for the sounds made from real recordings (T181), their banks as WAVs in the folder named, the last for the old song's and the great storm's pieces alone (#1628, SongToHear).
public static class Program
{
    const float SeaVolume = 0.7f, Long = 64f, FairGusts = 0.15f, StormGusts = 0.95f;
    const int Seed = 1;
    const double From = 1000.0;
    const float Knocked = 0.7f, ThunderLevel = 0.5f, ThunderApart = 20f, WalkSpeed = 1.5f, SwimSpeed = 1f, StrokePeriod = 1.6f, SurfPeriod = 9f;

    static string folder, banks;
    static readonly List<string> list = new();

    public static int Main(string[] args)
    {
        if (args.Length > 1 && args[0] == "murmurs") return Murmurs.Render(args[1]);
        if (args.Length > 3 && args[0] == "living") return LivingScenes.Render(args[1], args[2], args[3..]);
        if (args.Length > 2 && args[0] == "hands-and-feet") return HandsAndFeet.Render(args[1], args[2], Array.IndexOf(args, "bare") >= 0);
        if (args.Length > 1 && args[0] == "heard") return WhatOneHears.Render(args[1], Array.IndexOf(args, "levels") >= 0, Array.IndexOf(args, NewSounds.Flag) >= 0);
        if (args.Length > 1 && args[0] == "reef-hum") return ReefHums.Render(args[1]);
        if (args.Length > 1 && args[0] == "deep") return DeepSounds.Render(args[1], args.Length > 2 ? args[2] : null);
        if (args.Length > 1 && args[0] == "fire-sings") return FireEvenings.Render(args[1]);
        if (args.Length > 2 && args[0] == "voyage") return Voyage.Render(args);
        if (args.Length > 3 && args[0] == "places") return PlacesByEar.Render(args);
        if (args.Length > 3 && args[0] == "sea-by-ear") return SeaScenes.Render(args[1], args[2], args[3], Array.Find(args, a => a.StartsWith("only="))?.Substring(5));
        folder = args.Length > 0 && !args[0].StartsWith("-") ? args[0] : "unity/Builds/sound/T179/ours";
        NewSounds.On = Array.IndexOf(args, NewSounds.Flag) >= 0;
        int recorded = Array.IndexOf(args, NewSounds.RecordedFlag);
        NewSounds.Recorded = recorded >= 0 && recorded + 1 < args.Length;
        banks = NewSounds.Recorded ? args[recorded + 1] : null;
        Directory.CreateDirectory(folder);
        if (Array.IndexOf(args, NewSounds.SongFlag) >= 0) return SongToHear.Write(folder, Array.Find(args, a => a.StartsWith("only=")));
        Sea();
        World();
        Deeds();
        Asked();
        File.WriteAllLines(Path.Combine(folder, "ours.tsv"), list);
        Console.WriteLine($"{list.Count} sounds in {Path.GetFullPath(folder)}");
        return 0;
    }

    static void Save(string file, string group, string setting, Track track)
    {
        track.Write(Path.Combine(folder, file + ".wav"));
        list.Add($"{file}\t{group}\t{setting}");
    }

    static void Sea()
    {
        var wind = Played(RecordedParts.Wind, SeaRecipes.WindPlayed);
        foreach (var (name, air, gusty) in new[] { ("calm", 1f, FairGusts), ("breeze", 8f, FairGusts), ("gale", 20f, StormGusts) })
            Save("wind-" + name, "wind", $"wind in the ears at {air} m/s of air, gusts {gusty}", Wind(new Track(Long), wind, air, gusty));

        var wash = Played(RecordedParts.Sea, SeaRecipes.SeaPlayed);
        foreach (var (name, hs, strength) in new[] { ("calm", 0.3f, 0.5f), ("breeze", 1.2f, 2.5f), ("gale", 4f, 4.5f) })
        {
            float breaking = SeaRecipes.Breaking(strength);
            Save("sea-" + name, "sea", $"the open sea's wash, waves {hs} m, wind strength {strength}", new Track(Long).Loop(wash, SeaRecipes.WashLoud(hs, breaking, 1f) * SeaVolume, RecordedParts.Pitch(SeaRecipes.WashPitch(breaking))));
        }

        var rain = Played(RecordedParts.RainLight, SeaRecipes.RainPlayed);
        var pouring = SeaRecipes.TwoRains ? Played(RecordedParts.RainHeavy, SeaRecipes.Rain2) : rain;
        foreach (var (name, falling) in new[] { ("light", 0.3f), ("heavy", 1f) })
            Save("rain-" + name, "rain", $"rain falling {falling}", new Track(Long).Loop(rain, SeaRecipes.RainLightLoud(falling) * SeaVolume, 1f).Loop(pouring, SeaRecipes.RainHeavyLoud(falling) * SeaVolume, 1f));

        var hull = SeaRecipes.HullPlayed.Looped();
        foreach (var (name, through) in new[] { ("slow", 2f), ("fast", 7f) })
            Save("hull-" + name, "hull", $"water along the hull at {through} m/s", new Track(Long).Loop(hull, SeaRecipes.HullLoud(through) * SeaVolume, SeaRecipes.HullPitch(through)));

        Save("motor", "motor", "a motor at 0.6 throttle, 3 m/s", new Track(8f).Loop(SeaRecipes.Motor.Looped(), (0.25f + 0.45f * 0.6f) * SeaVolume, 0.55f + 0.6f * 0.6f + 0.02f * 3f));
        Save("stone-drags", "anchor", "a stone dragging over the bed, heard at the bow", new Track(16f).Loop(DeedRecipes.StoneDrags.Looped(), DeedRecipes.DragLevel, 1.1f));
        Save("mast-creak", "creak", "a mast strained full", new Track(16f).Loop(SeaRecipes.CreakPlayed.Looped(), 0.5f * SeaVolume, 1.1f));
        Save("whirlpool", "whirlpool", "a whirlpool at full hearing", new Track(Long).Loop(SeaRecipes.Whirlpool.Looped(), SeaRecipes.RoarTop * SeaVolume, 1.05f));

        var landing = SeaRecipes.Landing.Once();
        var landings = new Track(8f);
        for (int i = 0; i < 4; i++) landings.Once(landing, 0.5 + 2.0 * i, (0.5f + 0.15f * i) * SeaVolume * 0.6f, 1.2f - 0.15f * i);
        Save("landing", "landing", "four hulls landing off crests, harder each time", landings);

        Save("mix-breeze", "mix", "all a sailor hears on a fair day: wind 8 m/s, waves 1.2 m, hull 3 m/s",
            Wind(new Track(Long), wind, 8f, FairGusts)
                .Loop(wash, SeaRecipes.WashLoud(1.2f, SeaRecipes.Breaking(2.5f), 1f) * SeaVolume, RecordedParts.Pitch(SeaRecipes.WashPitch(SeaRecipes.Breaking(2.5f))))
                .Loop(hull, SeaRecipes.HullLoud(3f) * SeaVolume, SeaRecipes.HullPitch(3f)));
        Save("mix-storm", "mix", "all a sailor hears in a great storm: wind 20 m/s, waves 4 m, heavy rain, hull 6 m/s",
            Storm(wind, wash, pouring, hull));
        var under = Storm(wind, wash, pouring, hull).Dulled(1f).Loop(DeedRecipes.Under.Looped(), DeedRecipes.UnderLevel, 1f);
        Bubbles(under);
        Save("under-storm", "under", "head under water in the great storm: the storm dulled, the hum and one's breath", under);
    }

    static float[] Played(PartsPlan plan, SoundRecipe otherwise) =>
        NewSounds.Recorded ? PartsMixer.Loop(plan, Track.ReadWav(Path.Combine(banks, plan.name + ".wav")), Noise.Rate) : otherwise.Looped();

    static Track Storm(float[] wind, float[] wash, float[] rain, float[] hull)
    {
        var gust = Gust(StormGusts);
        float breaking = SeaRecipes.Breaking(4.5f);
        return Wind(new Track(Long), wind, 20f, StormGusts)
            .Loop(wash, t => Mathf.Clamp01(SeaRecipes.WashLoud(4f, breaking, 1f) * SeaRecipes.GustShare(gust(t))) * SeaVolume, _ => RecordedParts.Pitch(SeaRecipes.WashPitch(breaking)))
            .Loop(rain, t => Mathf.Clamp01(SeaRecipes.RainHeavyLoud(1f) * SeaRecipes.GustShare(gust(t))) * SeaVolume, _ => 1f)
            .Loop(hull, SeaRecipes.HullLoud(6f) * SeaVolume, SeaRecipes.HullPitch(6f));
    }

    static Func<double, float> Gust(float gusty)
    {
        var gusts = new WindGusts();
        return Track.Eased(t =>
        {
            gusts.Set(Seed, From + t);
            return gusts.At(SeaRecipes.GustHeardAt(Vector3.zero, WindGusts.Drift(Seed)), gusty);
        }, 0.15, Long);
    }

    static Track Wind(Track track, float[] wind, float air, float gusty)
    {
        var gust = Gust(gusty);
        return track.Loop(wind, t => Mathf.Clamp01(SeaRecipes.WindLoud(air * gust(t))) * SeaVolume, t => RecordedParts.Pitch(SeaRecipes.WindPitch(air * gust(t))));
    }

    static void Bubbles(Track track)
    {
        var takes = Array.ConvertAll(DeedRecipes.Bubbles, r => r.Once());
        double at = Muffle.FirstBreath;
        for (int b = 0; at < Long; b++)
        {
            track.Once(takes[b % 3], at, DeedRecipes.BubbleLevel, 0.92f + 0.08f * (b % 4));
            at += Muffle.BreathAfter(b);
        }
    }

    static float Behind(double t, double period) => (float)(t / period % 1.0) - 0.3f;

    static void World()
    {
        var surf = Played(RecordedParts.Surf, WorldRecipes.SurfPlayed);
        var run = WorldRecipes.SurfRun.Looped();
        foreach (var (name, h0) in new[] { ("calm", 0.5f), ("swell", 2f) })
        {
            var loud = Track.Eased(t => WorldRecipes.SurfLevel * SurfHeard.Heard(SurfHeard.Crash(Behind(t, SurfPeriod)), NewSounds.Recorded), 0.08, Long);
            var running = Track.Eased(t => WorldRecipes.SurfLevel * SurfHeard.RunLoud(Behind(t, SurfPeriod), NewSounds.On), 0.08, Long);
            Save("surf-" + name, "surf", $"surf breaking on a shore, waves {h0} m, every {SurfPeriod} s, heard from near",
                NewSounds.Recorded ? new Track(Long).Loop(surf, loud, _ => RecordedParts.Pitch(SurfHeard.Pitch(h0)))
                    : new Track(Long).Loop(surf, loud, _ => SurfHeard.Pitch(h0)).Loop(run, running, t => SurfHeard.Pitch(h0) * SurfHeard.RunPitch(Behind(t, SurfPeriod))));
        }
        Save("falls", "falls", "the waterfall at its pool", new Track(Long).Loop(Played(RecordedParts.Falls, WorldRecipes.FallsPlayed), WorldRecipes.FallsLevel, 1f));
        Save("stream", "stream", "the stream beside it", new Track(Long).Loop(Played(RecordedParts.Stream, WorldRecipes.StreamPlayed), WorldRecipes.StreamLevel, 1f));
        if (NewSounds.On) Save("stream-plain", "stream", "the stream beside it, noise with no events", new Track(Long).Loop(WorldRecipes.StreamPlain.Looped(), WorldRecipes.StreamLevel, 1f));
        Save("fire", "fire", "a village fire, lit, size 1", new Track(Long).Loop(NewSounds.Recorded ? Played(RecordedParts.Fire, WorldRecipes.Fire2) : (NewSounds.On ? WorldRecipes.Fire2 : WorldRecipes.Fire(0)).Looped(), WorldRecipes.FireLevel, 1f));
        foreach (var (name, voice) in new[] { ("leaves", WoodVoices.Voice.Leaves), ("needles", WoodVoices.Voice.Needles), ("fronds", WoodVoices.Voice.Fronds), ("grass", WoodVoices.Voice.Grass) })
            Save("wood-" + name, "wood", $"wind in {name}, standing among them in a fresh wind", new Track(Long).Loop(WoodRecipes.Of(voice).Looped(), t => WoodRecipes.Level * WoodVoices.Worked(voice, 7f + 2f * (float)System.Math.Sin(t * 0.5)), _ => WoodRecipes.Pitch(7f)));
        var cries = WorldRecipes.CriesPlayed;
        foreach (var (name, cry) in new[] { ("tern", cries[0]), ("booby", cries[1]), ("frigatebird", cries[2]) })
        {
            var clip = cry.Once();
            var track = new Track(6f);
            for (int i = 0; i < 4; i++) track.Once(clip, 0.4 + 1.3 * i, WorldRecipes.CryLevel, 0.9f + 0.2f * ((i * 37) % 100) / 100f);
            Save("cry-" + name, "birds", $"a {name} crying four times", track);
        }
    }

    static void Deeds()
    {
        Walk("steps-sand", "walking on sand", DeedRecipes.SandPlayed, DeedRecipes.StepLevel * DeedRecipes.SandShare, 1f, false);
        Walk("steps-boards", "walking on a deck", DeedRecipes.BoardsPlayed, DeedRecipes.StepLevel, 1f, true);
        foreach (var (name, depth) in new[] { ("ankle", 0.2f), ("knee", 0.5f), ("waist", 0.9f) })
        {
            float deep = Mathf.InverseLerp(0.05f, 1.1f, depth);
            var kind = DeedRecipes.WadePlayed(depth < DeedRecipes.WadeKnee ? 0 : depth < DeedRecipes.WadeWaist ? 1 : 2);
            Walk("wade-" + name, $"wading {depth} m deep", kind, DeedRecipes.StepLevel * Mathf.Lerp(DeedRecipes.WadeShallow, DeedRecipes.WadeDeep, deep), 1.05f - 0.15f * deep, false);
        }

        var stroke = DeedRecipes.Stroke.Once();
        var swim = new Track(8f);
        int steps = 0;
        for (double at = 0.3; at < 8.0; at += DeedRecipes.SwimStroke / SwimSpeed) swim.Once(stroke, at, DeedRecipes.StrokeLevel, 0.9f + 0.1f * (steps++ % 3));
        Save("swim", "swim", "swimming at the surface", swim);

        var oars = Rowed(new Track(Long));
        Save("oars", "oars", $"rowing, both oars, a stroke each {StrokePeriod} s", oars);
        var calm = SeaRecipes.SeaPlayed.Looped();
        Save("oars-sea", "oars", $"rowing over a calm sea (waves 0.3 m), a stroke each {StrokePeriod} s",
            Rowed(new Track(Long)).Loop(calm, SeaRecipes.WashLoud(0.3f, SeaRecipes.Breaking(0.5f), 1f) * SeaVolume, SeaRecipes.WashPitch(SeaRecipes.Breaking(0.5f))));

        float air = 8f;
        Save("sail-flap", "sail", $"a sail flapping, not pulling, in {air} m/s of air", new Track(12f).Loop(DeedRecipes.FlapPlayed.Looped(), DeedRecipes.SailLevel * Mathf.Clamp01(air / 8f), 0.8f + Mathf.Clamp01(air / 12f) * 0.5f));
        Save("sail-fill", "sail", "a sail filling, three times", new Track(5f).Once(DeedRecipes.Fill.Once(), 0.3, DeedRecipes.SailLevel).Once(DeedRecipes.Fill.Once(), 1.9, DeedRecipes.SailLevel).Once(DeedRecipes.Fill.Once(), 3.5, DeedRecipes.SailLevel));
        Save("halyard", "sail", "the sail hauled up hand over hand", new Track(6f).Loop(DeedRecipes.Halyard.Looped(), DeedRecipes.SailLevel * DeedRecipes.HalyardShare, 1f));
        Save("anchor", "anchor", "the anchor dropped: its splash, then its line running out", new Track(6f).Once(DeedRecipes.Plunge.Once(), 0.3, DeedRecipes.AnchorLevel)
            .Loop(DeedRecipes.Line.Looped(), t => t > 0.4 && t < 4.5 ? DeedRecipes.AnchorLevel * 0.6f * Mathf.Clamp01(3f / 3f) : 0f, _ => 0.8f + Mathf.Clamp01(3f / 5f) * 0.4f));
        Save("into-water", "water", "going into the water off a deck", new Track(2f).Once(DeedRecipes.Into.Once(), 0.2, DeedRecipes.WaterLevel));
        Save("out-of-water", "water", "climbing out of the water", new Track(2f).Once(DeedRecipes.OutOf.Once(), 0.2, DeedRecipes.WaterLevel * 0.7f));
        Save("logs", "logs", "the raft's logs: a thud on sand, a knock on another, a splash", new Track(3f).Once(DeedRecipes.Thud.Once(), 0.2, DeedRecipes.LogLevel).Once(DeedRecipes.KnockPlayed.Once(), 1.0, DeedRecipes.LogLevel).Once(DeedRecipes.Splash.Once(), 1.8, DeedRecipes.LogLevel));
    }

    static Track Rowed(Track track)
    {
        if (!NewSounds.On)
        {
            var dip = DeedRecipes.Dip.Once();
            var pull = DeedRecipes.Pull.Once();
            for (double at = 0.3; at < Long; at += StrokePeriod)
                for (int side = 0; side < 2; side++)
                {
                    track.Once(dip, at, DeedRecipes.OarLevel, 0.95f + 0.1f * side);
                    track.Once(pull, at + 0.12 * StrokePeriod, DeedRecipes.OarLevel * 0.7f, 0.95f + 0.1f * side);
                }
            return track;
        }
        var takes = Array.ConvertAll(DeedRecipes.Oar2, r => r.Once());
        int stroke = 0;
        for (double at = 0.3; at < Long; at += StrokePeriod, stroke++)
            for (int side = 0; side < 2; side++)
                track.Once(takes[DeedRecipes.OarTake(stroke, side)], at, DeedRecipes.OarLevel * DeedRecipes.OarLoud(stroke, side), DeedRecipes.OarPitch(stroke, side));
        return track;
    }

    static void Walk(string file, string setting, SoundRecipe[] kind, float level, float pitch, bool boards)
    {
        var takes = Array.ConvertAll(kind, r => r.Once());
        var creaks = Array.ConvertAll(DeedRecipes.Creak, r => r.Once());
        var track = new Track(8f);
        int steps = 0;
        for (double at = 0.3; at < 8.0; at += DeedRecipes.Stride / WalkSpeed)
        {
            if (boards && DeedRecipes.Creaks(steps)) track.Once(creaks[steps % 3], at, level * DeedRecipes.CreakShare, pitch);
            var take = takes[DeedRecipes.StepTake(steps)];
            float jig = DeedRecipes.StepPitch(steps);
            steps++;
            track.Once(take, at, level, pitch * jig);
        }
        Save(file, "steps", setting + $" at {WalkSpeed} m/s", track);
    }

    static void Whale()
    {
        foreach (var recipe in WhaleRecipes.All) Save(Slug(recipe.name), "whale", $"'{recipe.name}' played once", new Track(recipe.seconds + 0.4f).Once(recipe.Once(), 0.2, 1f));
        var blow = WhaleRecipes.Blow.Once();
        foreach (float metres in new[] { 8f, 50f, 500f, 2000f })
            Save($"whale-blow-{metres:0}m", "whale", $"the breath seen at 0.2 s and heard {metres:0} m off, as late and as loud as the game plays it", new Track(10f).Once(blow, 0.2 + WhaleHeard.Late(metres), WhaleHeard.BlowLoud * WhaleHeard.Fall(metres, WhaleHeard.BlowNear, WhaleHeard.BlowFar)));
    }

    static void Asked()
    {
        Whale();
        foreach (var (group, recipe) in AskedRecipes.Played)
        {
            var clip = recipe.Once();
            Save("asked-" + Slug(recipe.name), group.ToLowerInvariant(), $"'{recipe.name}' played once", new Track(recipe.seconds + 0.4f).Once(clip, 0.2, 1f));
        }
        foreach (var (group, recipe) in AskedRecipes.Played)
        {
            if (group != "Door" && group != "Peg" && group != "Pole") continue;
            var takes = AskedRecipes.TakesOf(recipe.name);
            var clips = takes == null ? new[] { recipe.Once() } : Array.ConvertAll(takes, r => r.Once());
            var track = new Track(6 * Knocked + 0.4f);
            for (int i = 0; i < 6; i++) track.Once(clips[takes == null ? 0 : AskedRecipes.TakeOf(recipe.name, i)], 0.2 + Knocked * i, AskedRecipes.LoudOf(recipe.name, i), AskedRecipes.PitchOf(recipe.name, i));
            Save("knocks-" + Slug(recipe.name), group.ToLowerInvariant(), $"'{recipe.name}' asked for six times in a row", track);
        }
        Save("thunder-rumble", "thunder", "thunder's rumble, any strike", new Track(8.4f).Once(ThunderSound.RumbleSamples(), 0.2, 1f));
        Save("thunder-crack", "thunder", "thunder's crack over its rumble, a near strike", new Track(8.4f).Once(ThunderSound.RumbleSamples(), 0.2, 1f).Once(ThunderSound.CrackSamples(), 0.2, 1f));
        foreach (var (name, km) in new[] { ("near", 1f), ("middle", 3f), ("far", 8f) })
        {
            var track = new Track(2f * ThunderApart);
            foreach (double at in new[] { 0.0, 0.3 })
                foreach (var (sound, loud) in ThunderSound.Heard(km * 1000f, at)) track.Once(ThunderSound.Samples(sound), 0.3 + (at > 0.0 ? ThunderApart : 0.0), loud * ThunderLevel);
            Save("thunder-" + name, "thunder", $"two strikes {ThunderApart} s apart heard {km} km off, as loud as the game plays them", track);
        }
    }

    static string Slug(string name) => name.ToLowerInvariant().Replace(": ", "-").Replace(' ', '-');
}
