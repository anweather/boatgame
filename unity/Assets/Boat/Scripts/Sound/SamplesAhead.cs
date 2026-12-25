using System;
using System.Collections.Generic;
using System.Threading;

// Sounds' samples made before they are asked for (#1647), one after another on a thread below the game's, since a long one (a whale's song, seventeen seconds) takes a tenth of a second and more to make. One asked for before its turn is made by whoever asks, as it always was; one being made just then is waited for and not made a second time. They wait as short numbers, half the room: 180 sounds, most of them never asked for in a game.
public sealed class SamplesAhead
{
    readonly Dictionary<string, Lazy<(HeldSamples held, float most)>> made = new();
    readonly Queue<Lazy<(HeldSamples held, float most)>> turns = new();
    bool working;

    public bool Has(string name) => made.ContainsKey(name);

    public void Ready(string name, Func<float[]> samples)
    {
        if (made.ContainsKey(name)) return;
        var one = new Lazy<(HeldSamples held, float most)>(() => Held(samples()), LazyThreadSafetyMode.ExecutionAndPublication);
        made[name] = one;
        lock (turns)
        {
            turns.Enqueue(one);
            if (working) return;
            working = true;
        }
        LowWork.Run(Work);
    }

    static (HeldSamples held, float most) Held(float[] all)
    {
        if (all == null) return default;
        float most = HeldSamples.Loudest(all);
        return (HeldSamples.Of(all, most), most);
    }

    public float[] Taken(string name)
    {
        if (!made.Remove(name, out var one)) return null;
        try { return one.Value.held?.Unpacked(one.Value.most); }
        catch { return null; }
    }

    void Work()
    {
        while (true)
        {
            Lazy<(HeldSamples held, float most)> next;
            lock (turns)
            {
                if (turns.Count == 0)
                {
                    working = false;
                    return;
                }
                next = turns.Dequeue();
            }
            try { _ = next.Value; }
            catch { }
        }
    }
}
