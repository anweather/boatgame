using System;
using System.Collections.Generic;

// A town's clips held while they are wanted and no longer (-town-sound), as plain sums: each clip is asked for the first time something in it is heard, cut out of its file on a worker (the loop without what lies before and after it, or its takes one by one), kept packed, and let go when nobody has heard it for three quarters of a minute; what is asked for and not here yet is silent for that moment. A take is read a block at a time by whoever plays it.
public sealed class TownBank
{
    public const double LetsGoAfter = 45.0;

    sealed class Held
    {
        public HeldSamples[] parts;
        public double heard;
    }

    readonly Dictionary<string, Held> held = new();
    readonly List<string> past = new();

    public int Asked => held.Count;

    public double Megabytes
    {
        get
        {
            double all = 0.0;
            foreach (var h in held.Values)
                if (h.parts != null)
                    foreach (var p in h.parts) all += p.Length * 2.0 / 1048576.0;
            return all;
        }
    }

    public HeldSamples[] Of(string clip, double now, Action<string> ask)
    {
        if (!held.TryGetValue(clip, out var h))
        {
            held[clip] = h = new Held();
            ask(clip);
        }
        h.heard = now;
        return h.parts;
    }

    public void Came(string clip, HeldSamples[] parts)
    {
        if (held.TryGetValue(clip, out var h)) h.parts = parts;
    }

    public void LetGo(double now, Action<HeldSamples> gone = null)
    {
        past.Clear();
        foreach (var (clip, h) in held)
            if (h.parts != null && now - h.heard > LetsGoAfter) past.Add(clip);
        foreach (string clip in past)
        {
            var h = held[clip];
            held.Remove(clip);
            if (gone != null) foreach (var p in h.parts) gone(p);
        }
    }

    public static HeldSamples[] Cut(TownSounds.Clip clip, HeldSamples whole)
    {
        HeldSamples Part(double from, double lasts)
        {
            int a = Math.Clamp((int)(from * whole.rate), 0, whole.Length - 1), n = Math.Clamp((int)Math.Round(lasts * whole.rate), 1, whole.Length - a);
            var part = new short[n];
            Array.Copy(whole.all, a, part, 0, n);
            return new HeldSamples(part, whole.rate);
        }
        return clip.Loops ? new[] { Part(clip.loopFrom, clip.loopLong) } : Array.ConvertAll(clip.takes, t => Part(t[0], t[1]));
    }
}

public sealed class TakeRead
{
    readonly HeldSamples take;
    int at;

    public TakeRead(HeldSamples take) => this.take = take;

    public void From(int sample) => at = sample;

    public void Read(float[] into)
    {
        for (int i = 0; i < into.Length; i++, at++) into[i] = at < take.Length ? take[at] : 0f;
    }
}
