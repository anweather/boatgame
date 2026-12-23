using System.Collections.Generic;
using UnityEngine;

// One evening's singing of the old song at a village's fire as a plan by the second (behind -song-in-pieces): everybody settles; then line after line, each begun with a drawn breath. A line that is known is sung, by whoever brought it alone on its first night and by everybody after; one that is lacking is nothing at all for as long as it would have lasted: the eyes go down, there is only the fire, and past the middle of it the oldest looks up at the crew. While the village has only its own line (Villages) it begins there and stops after the one silence that follows. At the new home the song is whole and there is nothing left to wait for: one line is enough, sung by everybody and once more (OneLine). Worked out from which lines are known and which are new tonight, so every machine that is told the same has the same second of it.
public enum SongPart { Settles, Breath, Sung, Silence, Over }

public readonly struct SongLine
{
    public readonly int line;
    public readonly bool sung, alone;
    public readonly float breath, from, to;

    public SongLine(int line, bool sung, bool alone, float breath, float from, float to)
    {
        this.line = line;
        this.sung = sung;
        this.alone = alone;
        this.breath = breath;
        this.from = from;
        this.to = to;
    }
}

public sealed class FireSong
{
    public const float Bar = 2.55f, Settles = 4.5f, Breath = 1.1f, Sway = 0.2f, Loosely = 0.03f, HomeHeld = 1.5f, Pause = 0.8f, Stays = 3f, LooksUpAt = 0.5f;
    public const int Villages = 2;
    const uint Seed = 41u;

    public readonly int known, fresh;
    public readonly SongLine[] lines;

    static readonly float[] lasts = Lasting();

    FireSong(int line, int times, bool _)
    {
        known = 1 << line;
        lines = new SongLine[times];
        float at = Settles;
        for (int k = 0; k < times; k++)
        {
            lines[k] = new SongLine(line, true, false, at, at + Breath, at + Breath + lasts[line]);
            at = lines[k].to + Pause;
        }
    }

    public static FireSong OneLine(int line, int times = 2) => new(line, times, true);

    public FireSong(int known, int fresh = 0)
    {
        this.known = known;
        this.fresh = fresh & known;
        int first = known == With(0, Villages) ? Villages : 0, end = first == Villages ? Villages + 2 : OldSong.Lines.Length;
        lines = new SongLine[end - first];
        float at = Settles;
        for (int l = first; l < end; l++)
        {
            bool sung = Has(known, l);
            var line = lines[l - first] = new SongLine(l, sung, Has(this.fresh, l), at, at + Breath, at + Breath + lasts[l]);
            at = line.to + Pause;
        }
    }

    public static bool Has(int mask, int line) => (mask >> line & 1) != 0;

    public static int With(int mask, int line) => mask | 1 << line;

    public float Seconds => lines[lines.Length - 1].to + Stays;

    public static Sung[] Notes(int line)
    {
        var notes = OldSong.Timed(Bar, 0f, line, 1, Sway, Loosely, Seed + (uint)line);
        if (line == OldSong.Lines.Length - 1) notes[notes.Length - 1].lasts += HomeHeld;
        return notes;
    }

    static float[] Lasting()
    {
        var all = new float[OldSong.Lines.Length];
        for (int l = 0; l < all.Length; l++)
        {
            var notes = Notes(l);
            all[l] = notes[notes.Length - 1].Ends;
        }
        return all;
    }

    public static float LineSeconds(int line) => lasts[line];

    public SongPart At(float since, out SongLine line)
    {
        line = default;
        if (since < lines[0].breath) return SongPart.Settles;
        foreach (var l in lines)
        {
            if (since >= l.to + Pause) continue;
            line = l;
            return since < l.from ? SongPart.Breath : l.sung ? SongPart.Sung : SongPart.Silence;
        }
        return SongPart.Over;
    }

    public bool Hushed(float since) => At(since, out var l) == SongPart.Silence && since < l.to;

    public bool LooksUp(float since) => At(since, out var l) == SongPart.Silence && since >= Mathf.Lerp(l.from, l.to, LooksUpAt) && since < l.to;

    static readonly Dictionary<int, Sung[]> notes = new();

    static Sung[] Kept(int line)
    {
        lock (notes) return notes.TryGetValue(line, out var kept) ? kept : notes[line] = Notes(line);
    }

    public static float Mouth(int line, float into)
    {
        foreach (var n in Kept(line))
        {
            if (into < n.at) return 0f;
            if (into >= n.Ends) continue;
            float u = (into - n.at) / n.lasts;
            return Mathf.Lerp(0.45f, 0.95f, n.note.degree / (float)OldSong.Highest) * Mathf.Clamp01(Mathf.Min(u / 0.12f, (1f - u) / 0.2f));
        }
        return 0f;
    }
}
