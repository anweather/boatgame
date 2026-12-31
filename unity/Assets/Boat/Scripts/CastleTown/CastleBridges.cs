using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// How far each drawbridge of the castle town is down (#1824) and when it was not: one state for everybody, stepped by the machine that keeps the world and followed by the others between two tellings. A hand on the windlass turns it, another beside it turns it faster; let go, the pawl holds it where it is, and taken again it goes the other way. It is never drawn up under somebody, nor let down on them: it stops until they are off. When a bridge was not down is kept for a day, for the town's people wait at it (CastleAlive). The same text is told to friends and saved; it is told at once when one begins to move, stops or turns about (ToTell), and between tellings a friend's leaf goes on by itself.
public sealed class CastleBridges
{
    public const float Draws = 11f, Lets = 6f, Second = 0.65f, Whole = 0.985f, KeptFor = 6000f;
    public const double TellsMoving = 0.12, TellsRest = 5.0;
    public const string Mark = "bridges 1";

    public struct Bridge
    {
        public float down;
        public bool draws, turning, blocked;
        public int hands;
        public double shutFrom;
    }

    public readonly struct Shut
    {
        public readonly int gate;
        public readonly double from, to;

        public Shut(int gate, double from, double to) => (this.gate, this.from, this.to) = (gate, from, to);
    }

    public readonly Bridge[] all;
    public readonly List<Shut> past = new();

    public int Version { get; private set; }

    bool stirred = true;
    double nextTell;

    public CastleBridges(int gates)
    {
        all = new Bridge[gates];
        for (int g = 0; g < gates; g++) all[g] = new Bridge { down = 1f, shutFrom = -1.0 };
    }

    public bool Down(int gate) => all[gate].down >= Whole;

    public bool Busy => Array.Exists(all, b => b.turning);

    public void Step(double now, float dt, int[] hands, Func<int, bool> on)
    {
        for (int g = 0; g < all.Length; g++)
        {
            ref var b = ref all[g];
            var (turned, drew) = (b.turning, b.draws);
            int held = hands[g];
            if (held > 0 && b.hands == 0) b.draws = b.down >= 1f || b.down > 0f && !b.draws;
            b.hands = held;
            b.blocked = held > 0 && (b.draws || b.down < Whole) && on(g);
            b.turning = held > 0 && !b.blocked && (b.draws ? b.down > 0f : b.down < 1f);
            stirred |= b.turning != turned || b.draws != drew;
            Move(ref b, dt);
            Kept(g, now);
        }
        past.RemoveAll(s => s.to < now - KeptFor);
    }

    public bool ToTell(double now)
    {
        if (!stirred && now < nextTell) return false;
        stirred = false;
        nextTell = now + (Busy ? TellsMoving : TellsRest);
        return true;
    }

    static void Move(ref Bridge b, float dt)
    {
        if (!b.turning) return;
        float quick = 1f + Second * (Math.Min(3, b.hands) - 1);
        b.down = b.draws ? Math.Max(0f, b.down - dt * quick / Draws) : Math.Min(1f, b.down + dt * quick / Lets);
    }

    void Kept(int g, double now)
    {
        ref var b = ref all[g];
        if (b.down < Whole == b.shutFrom >= 0.0) return;
        if (b.shutFrom >= 0.0) past.Add(new Shut(g, b.shutFrom, now));
        b.shutFrom = b.down < Whole ? now : -1.0;
        stirred = true;
        Version++;
    }

    public void Follows(float dt)
    {
        for (int g = 0; g < all.Length; g++) Move(ref all[g], dt);
    }

    public List<Shut> Shuts()
    {
        var shuts = new List<Shut>(past);
        for (int g = 0; g < all.Length; g++)
            if (all[g].shutFrom >= 0.0) shuts.Add(new Shut(g, all[g].shutFrom, double.PositiveInfinity));
        return shuts;
    }

    public bool AsLaid => past.Count == 0 && Array.TrueForAll(all, b => b.down >= 1f);

    public string Text(bool moving = true)
    {
        if (AsLaid && !(moving && Busy)) return "";
        var t = new StringBuilder(Mark);
        string At(double when) => when.ToString("0.#", CultureInfo.InvariantCulture);
        foreach (var b in all) t.Append('|').Append(b.down.ToString("0.###", CultureInfo.InvariantCulture)).Append(',').Append(b.draws ? 1 : 0).Append(',').Append(moving && b.turning ? b.hands : 0).Append(',').Append(At(b.shutFrom));
        foreach (var s in past) t.Append(';').Append(s.gate).Append(',').Append(At(s.from)).Append(',').Append(At(s.to));
        return t.ToString();
    }

    public bool Hears(string text)
    {
        if (string.IsNullOrEmpty(text)) text = Mark;
        var parts = text.Split(';');
        var gates = parts[0].Split('|');
        if (gates[0] != Mark || gates.Length > 1 && gates.Length != all.Length + 1) return false;
        var read = new Bridge[all.Length];
        var shuts = new List<Shut>();
        for (int g = 0; g < all.Length; g++)
            if (gates.Length == 1) read[g] = new Bridge { down = 1f, shutFrom = -1.0 };
            else if (!Read(gates[g + 1].Split(','), out read[g])) return false;
        for (int k = 1; k < parts.Length; k++)
        {
            var w = parts[k].Split(',');
            if (w.Length < 3 || !Number(w[0], out double gate) || !Number(w[1], out double from) || !Number(w[2], out double to)) return false;
            if (gate >= 0.0 && gate < all.Length) shuts.Add(new Shut((int)gate, from, to));
        }
        bool other = shuts.Count != past.Count;
        for (int g = 0; g < all.Length; g++) other |= read[g].shutFrom >= 0.0 != all[g].shutFrom >= 0.0;
        read.CopyTo(all, 0);
        past.Clear();
        past.AddRange(shuts);
        if (other) Version++;
        return stirred = true;
    }

    static bool Number(string text, out double number) => double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number);

    static bool Read(string[] w, out Bridge read)
    {
        read = default;
        if (w.Length < 4 || !Number(w[0], out double down) || !Number(w[2], out double hands) || !Number(w[3], out double shutFrom)) return false;
        read = new Bridge { down = Math.Clamp((float)down, 0f, 1f), draws = w[1] == "1", hands = (int)hands, turning = hands > 0.0, shutFrom = shutFrom };
        return true;
    }
}
