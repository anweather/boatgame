using System.Collections.Generic;

// Which of the islands' leaf sheets are held on the graphics card (#1709, IslandLeaves): at most two, the two whose islands are nearest; one held gives way only to an island a good deal nearer than its own, or to any once its island has not been drawn for a while, so a boat between three islands does not paint them turn about. An island whose sheet is not held is drawn by its plants' plain shapes.
public sealed class LeafSheetsHeld
{
    public System.Func<LeafSheet, System.Func<byte[]>, byte[]> Keeper { get; set; }

    public const int Most = 2;
    public const float Nearer = 0.7f, Forgotten = 5f;

    sealed class Asked
    {
        public LeafSheet sheet;
        public float metres;
        public double when;
    }

    readonly List<Asked> held = new();

    public int Count => held.Count;

    public bool Holds(LeafSheet sheet) => held.Exists(a => a.sheet == sheet);

    public bool Wants(LeafSheet sheet, float metres, double seconds, out LeafSheet? gone)
    {
        gone = null;
        var own = held.Find(a => a.sheet == sheet);
        if (own != null)
        {
            own.metres = own.when == seconds && own.metres < metres ? own.metres : metres;
            own.when = seconds;
            return true;
        }
        if (held.Count >= Most)
        {
            Asked worst = null;
            foreach (var a in held)
                if (worst == null || Weight(a, seconds) > Weight(worst, seconds)) worst = a;
            if (seconds - worst.when < Forgotten && metres >= worst.metres * Nearer) return false;
            gone = worst.sheet;
            held.Remove(worst);
        }
        held.Add(new Asked { sheet = sheet, metres = metres, when = seconds });
        return true;
    }

    static float Weight(Asked a, double seconds) => seconds - a.when >= Forgotten ? float.MaxValue : a.metres;
}
