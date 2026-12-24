using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Three evenings at the village's fire as sound files (FireSong, SungLines, behind -song-in-pieces): one line of the old song known; two, not beside each other, the second brought by somebody that day, who sings it alone; and all four. Each as heard 5 m from the fire and again at 25 m, in a fresh wind, with the fire's own crackle and the surf 70 m off, at the game's own levels; and beside them how many decibels the singing stands over the rest, and what is left when it stops (levels.tsv). Run by soundrender fire-sings <folder>.
public static class FireEvenings
{
    const float SeaVolume = 0.7f, FreshWind = 8f, Gusts = 0.15f, SurfOff = 70f;

    public static readonly (string name, int known, int fresh, string who)[] All =
    {
        ("evening-1-one-line", FireSong.With(0, 2), 0, null),
        ("evening-2-two-lines", FireSong.With(FireSong.With(0, 2), 3), FireSong.With(0, 3), "hulks"),
        ("evening-3-the-whole-song", 15, FireSong.With(0, 0), "cone"),
    };

    static float Fall(float near, float far, float metres)
    {
        float edge = Mathf.InverseLerp(far * 0.6f, far, metres);
        return metres >= far ? 0f : (metres <= near ? 1f : near / metres) * (1f - edge * edge * (3f - 2f * edge));
    }

    public static int Render(string folder)
    {
        NewSounds.On = true;
        Directory.CreateDirectory(folder);
        var levels = new string[All.Length * 2];
        Parallel.For(0, levels.Length, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k =>
        {
            var (name, known, fresh, who) = All[k / 2];
            float away = k % 2 == 0 ? 5f : 25f;
            var song = new FireSong(known, fresh);
            var sung = Sung(song, who, away);
            var rest = Rest(song.Seconds + 2f, away);
            float Db(bool on, Track t) => 10f * Mathf.Log10(song.lines.Where(l => l.sung == on).SelectMany(l => Enumerable.Range((int)((l.from + 1f) * Noise.Rate), (int)((l.to - l.from - 1f) * Noise.Rate))).Select(i => t.data[i] * t.data[i]).DefaultIfEmpty(1e-12f).Average() + 1e-12f);
            levels[k] = string.Format(CultureInfo.InvariantCulture, "{0}\t{1:0}\t{2:0.0}\t{3:0.0}", name, away, Db(true, sung) - Db(true, rest), song.lines.Any(l => !l.sung) ? Db(false, sung) - Db(false, rest) : 0f);
            for (int i = 0; i < rest.data.Length; i++) rest.data[i] = Mathf.Clamp((rest.data[i] + sung.data[i]) * 1.6f, -1f, 1f);
            rest.Write(Path.Combine(folder, $"{name}-at-{away:0}-m.wav"));
        });
        var lines = new List<string> { "evening\tmetres from the fire\tthe singing over the rest, dB\tin a silence, dB" };
        lines.AddRange(levels);
        File.WriteAllLines(Path.Combine(folder, "levels.tsv"), lines);
        Console.WriteLine(string.Join("\n", lines));
        return 0;
    }

    static Track Sung(FireSong song, string who, float away)
    {
        var track = new Track(song.Seconds + 2f);
        float heard = Fall(SungLines.Near, SungLines.Far, away) * SungLines.Loud;
        var singer = who == null ? null : Singers.Of(who);
        var mouth = singer == null ? null : HumMouth.Of(1628, singer.woman, singer.age == AgeBand.Child, singer.age == AgeBand.Old);
        foreach (var l in song.lines)
        {
            var clip = !l.sung ? new SungLine { line = l.line, how = SungAs.BreathOnly }
                : l.alone && singer != null ? new SungLine { line = l.line, how = SungAs.Alone, mouth = mouth, old = singer.age == AgeBand.Old, child = singer.age == AgeBand.Child }
                : new SungLine { line = l.line, how = SungAs.TheFire };
            track.Once(SungLines.Of(clip), l.breath, heard);
        }
        return track;
    }

    static Track Rest(float seconds, float away)
    {
        var fire = WorldRecipes.Fire2.Looped();
        var surf = WorldRecipes.Surf2.Looped();
        var wind = SeaRecipes.WindPlayed.Looped();
        float crackle = WorldRecipes.FireLevel * Fall(1.5f, 70f, away), far = WorldRecipes.SurfLevel * Fall(10f, 450f, SurfOff);
        return new Track(seconds).Loop(fire, crackle, 1f)
            .Loop(surf, t => far * (0.55f + 0.45f * Mathf.Sin((float)(t * Math.PI * 2.0 / 8.0))), _ => 0.9f)
            .Loop(wind, t => Mathf.Clamp01(SeaRecipes.WindLoud(FreshWind * (1f + Gusts * Mathf.Sin((float)t * 0.7f)))) * SeaVolume, _ => 1f);
    }
}
