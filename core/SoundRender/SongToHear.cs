using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// The old song and the great storm as pieces to listen to, with no Unity (#1628): each clip of SongRecipes with the sea, the oars or the falls round it as the game would play them, the storm's 22 minutes as numbers and as three minutes from the beach and from inside a hut (StormPieces), the song's notes as song.json for the score and the tune's check, and what each clip costs (clips.tsv). Run by soundrender <folder> -song [only=<part of a name>].
public static class SongToHear
{
    const float Peak = 0.84f, SeaVolume = 0.7f;

    public static int Write(string folder, string only)
    {
        NewSounds.On = true;
        NewSounds.Song = true;
        only = only?.Substring("only=".Length);
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "song.json"), Json());
        var pieces = new Dictionary<string, Func<Track>>
        {
            ["song-1-hummed-at-home"] = Hummed,
            ["song-2-shell-from-the-shrine"] = Shell,
            ["song-3-bone-city"] = () => Alone(SongRecipes.Bone, 1f),
            ["song-4-stilt-city"] = () => Alone(SongRecipes.Stilts, 1f, 0.05f),
            ["song-5-cap-town"] = () => Alone(SongRecipes.Caps, 1f),
            ["song-6-lashed-hulks"] = () => Hulks(),
            ["song-7-giants-back"] = () => Alone(SongRecipes.Giant, 1f),
            ["song-8-crew-at-the-oars"] = Crew,
            ["storm-1-on-the-beach"] = () => StormPieces.Short(false),
            ["storm-2-in-a-hut"] = () => StormPieces.Short(true),
            ["song-9-village-under-the-arch"] = Village,
        };
        var works = pieces.Where(p => only == null || p.Key.Contains(only)).Select(p => (Action)(() => (p.Key.StartsWith("storm") ? p.Value() : Level(p.Value())).Write(Path.Combine(folder, p.Key + ".wav")))).ToList();
        if (only == null || only == "whole") works.Insert(0, () => StormPieces.Whole(folder));
        Parallel.Invoke(new ParallelOptions { MaxDegreeOfParallelism = 4 }, works.ToArray());
        if (only == null) File.WriteAllText(Path.Combine(folder, "clips.tsv"), Clips());
        return 0;
    }

    public static float[] Made(string name) => SongRecipes.All.First(r => r.name == name).Once();

    static Track Level(Track track)
    {
        float most = 1e-6f;
        foreach (float v in track.data) most = Math.Max(most, Math.Abs(v));
        for (int i = 0; i < track.data.Length; i++)
        {
            float t = i / (float)Noise.Rate, left = (track.data.Length - i) / (float)Noise.Rate;
            track.data[i] *= Peak / most * Math.Clamp(t / 0.4f, 0f, 1f) * Math.Clamp(left / 2f, 0f, 1f);
        }
        return track;
    }

    static float[] Dull(float[] clip, float hz)
    {
        var made = (float[])clip.Clone();
        float a = 0f, k = Noise.Pass(hz);
        for (int i = 0; i < made.Length; i++) made[i] = Noise.Low(ref a, made[i], k);
        return made;
    }

    static Track Surf(Track track, float loud, float hz, float period)
    {
        var surf = Dull(WorldRecipes.Surf2.Looped(), hz);
        var run = Dull(WorldRecipes.SurfRun.Looped(), hz);
        float seconds = track.data.Length / (float)Noise.Rate;
        float Behind(double t) => (float)((t / period + 0.07 * Math.Sin(t * 0.21)) % 1.0) * period * 0.9f - 0.3f;
        var crash = Track.Eased(t => loud * SurfHeard.Loud(SurfHeard.Crash(Behind(t))), 0.12, seconds);
        var runs = Track.Eased(t => loud * SurfHeard.RunLoud(Behind(t, NewSounds.On)), 0.12, seconds);
        return track.Loop(surf, crash, _ => 0.9f, 3.0).Loop(run, runs, _ => 0.9f, 7.0);
    }

    static Track Hummed() => Surf(new Track(44f).Once(Made(SongRecipes.Hum), 1.0, 0.8f), 0.045f, 700f, 8f);

    static Track Shell()
    {
        var shell = Made(SongRecipes.Shell);
        var falls = Dull(WorldRecipes.Falls2.Looped(), 900f);
        return new Track(38f).Once(shell, 2.0, 0.8f).Once(shell, 19.5, 0.62f, 0.997f).Loop(falls, t => 0.05f, _ => 0.9f);
    }

    static Track Alone(string name, float loud, float lapping = 0f)
    {
        var clip = Made(name);
        var track = new Track(clip.Length / (float)Noise.Rate + 1f).Once(clip, 0.5, loud);
        return lapping > 0f ? track.Loop(SeaRecipes.Sea2.Looped(), t => lapping, _ => 1.1f) : track;
    }

    static Track Hulks()
    {
        var clip = Made(SongRecipes.Ropes);
        return new Track(48f).Once(clip, 0.5, 1f).Once(clip, 0.5 + 16 * SongRecipes.RopeBar, 0.96f, 1.0004f).Loop(Dull(SeaRecipes.Creak2.Looped(), 1400f), 0.16f, 0.8f);
    }

    static Track Crew()
    {
        float verse = SongRecipes.VerseSeconds(SongRecipes.RowBar), begins = 4f * SongRecipes.RowBar;
        var track = new Track(begins + 2f * verse + 4f * SongRecipes.RowBar);
        float[] near = { 0.62f, 0.5f, 0.46f, 0.36f };
        for (int v = 0; v < 2; v++)
            for (int i = 0; i < SongRecipes.Rowers; i++)
            {
                var clip = SongRecipes.Crew[i].Once();
                if (v == 0)
                {
                    float joins = SongRecipes.RowerJoins[i] * 4f * SongRecipes.RowBar + 0.5f - 0.6f;
                    for (int s = 0; s < clip.Length; s++) clip[s] *= Math.Clamp((s / (float)Noise.Rate - joins) / 0.3f + (i == 0 ? 1f : 0f), 0f, 1f);
                }
                track.Once(clip, begins - 0.5 + v * verse + SongRecipes.RowerLate[i], near[i] * (v == 0 ? 0.92f : 1f));
            }
        var takes = Array.ConvertAll(DeedRecipes.Oar2, r => r.Once());
        int stroke = 0;
        for (double at = 0.0; at < begins + 2f * verse + 2f * SongRecipes.RowBar; at += SongRecipes.RowBar, stroke++)
            for (int side = 0; side < 2; side++)
                track.Once(takes[DeedRecipes.OarTake(stroke, side)], at + 0.03 * side + 0.02 * Seeded.Unit(5, stroke, side), DeedRecipes.OarLevel * 0.4f * DeedRecipes.OarLoud(stroke, side), DeedRecipes.OarPitch(stroke, side));
        return track.Loop(SeaRecipes.Sea2.Looped(), 0.1f, 0.85f);
    }

    static Track Village() => Surf(new Track(93f).Once(Made(SongRecipes.Village), 1.0, 0.85f), 0.07f, 1500f, 9f).Loop(Dull(SeaRecipes.Sea2.Looped(), 900f), 0.08f, 0.8f);

    static string Clips()
    {
        var text = new StringBuilder("clip\tseconds\tKB as floats\n");
        var every = SongRecipes.All.Concat(StormHeard.All).ToArray();
        foreach (var r in every) text.Append(FormattableString.Invariant($"{r.name}\t{r.seconds:0.0}\t{(int)(r.seconds * Noise.Rate) * 4 / 1024}\n"));
        return text.Append(FormattableString.Invariant($"all\t{every.Sum(r => r.seconds):0.0}\t{every.Sum(r => (long)(r.seconds * Noise.Rate) * 4) / 1024}\n")).ToString();
    }

    static string Json()
    {
        var text = new StringBuilder("{\n  \"eighthsPerBar\": 4,\n  \"phrases\": [\n");
        for (int l = 0; l < OldSong.Lines.Length; l++)
        {
            text.Append($"    {{ \"words\": \"{OldSong.Words[l]}\", \"notes\": [\n");
            var line = OldSong.Lines[l];
            int held = 0;
            for (int i = 0; i < line.Length; i++)
            {
                if (!line[i].Silent) held = line[i].degree;
                text.Append($"      {{ \"word\": \"{line[i].word}\", \"pitch\": {held}, \"eighths\": {line[i].eighths}, \"rest\": {(line[i].Silent ? "true" : "false")} }}{(i + 1 < line.Length ? "," : "")}\n");
            }
            text.Append(l + 1 < OldSong.Lines.Length ? "    ] },\n" : "    ] }\n");
        }
        return text.Append("  ]\n}\n").ToString();
    }
}
