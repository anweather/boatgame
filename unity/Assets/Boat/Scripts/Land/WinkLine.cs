using System.Collections.Generic;

// One lamp's winks as another machine shows them (brief 331): each turn of the lid is told with the moment of the shared clock it happened at, and shown Late after it, so what the wire does to the messages does not touch how long a wink was. A message later than that moves the rest of the line later with it, never squeezing it, and the line comes back to Late once the lamp has been quiet for a while. A turn is one number on the wire: the lamp, the moment in hundredths of a second and open or shut.
public sealed class WinkLine : IRemembersTime
{
    public const float Late = 0.25f, LateMost = 2f, Quiet = 2f, ComesBack = 0.5f;
    public const int Tick = 100;
    const int IdBits = 20;

    readonly List<double> coming = new();
    readonly List<bool> turns = new();
    double last = double.NegativeInfinity, looked = double.NaN;

    public bool Open { get; private set; }
    public double Behind { get; private set; } = Late;
    public bool Empty => coming.Count == 0;

    public WinkLine(bool open)
    {
        Open = open;
        WentBack.Tells(this);
    }

    public void ClockWentBack(double was, double now)
    {
        if (turns.Count > 0) Open = turns[turns.Count - 1];
        coming.Clear();
        turns.Clear();
        (last, looked) = (double.NegativeInfinity, double.NaN);
    }

    public bool Quieted(double now) => coming.Count == 0 && now - last > Quiet + Behind;

    public void Rests(bool open, double now)
    {
        if (Quieted(now)) Open = open;
    }

    public void Hear(double at, bool open, double now)
    {
        if (at < last) return;
        double late = now - at;
        if (late > Behind) Behind = late < LateMost ? late : LateMost;
        last = at;
        coming.Add(at);
        turns.Add(open);
    }

    public bool Shown(double now)
    {
        while (coming.Count > 0 && coming[0] + Behind <= now)
        {
            Open = turns[0];
            coming.RemoveAt(0);
            turns.RemoveAt(0);
        }
        if (coming.Count == 0 && now - last > Quiet && Behind > Late && !double.IsNaN(looked))
        {
            double back = Behind - (now - looked) * ComesBack;
            Behind = back > Late ? back : Late;
        }
        looked = now;
        return Open;
    }

    public static long Packed(int lamp, double at, bool open) => ((long)System.Math.Round(at * Tick) << (IdBits + 1)) | ((long)(lamp & ((1 << IdBits) - 1)) << 1) | (open ? 1L : 0L);

    public static (int lamp, double at, bool open) Read(long packed) => ((int)(packed >> 1) & ((1 << IdBits) - 1), (packed >> (IdBits + 1)) / (double)Tick, (packed & 1L) == 1L);
}
