using System;

// A stretch of a stream's banks that people keep (#1770): stones, stakes and planted willows by turns, a piece a metre on either side, each with how much neglect it bears. From kept (256) to forsaken (0) the weakest go first, so one stake is gone and the water takes its bite there before the whole bank goes.
public sealed class BankKept
{
    public const int Turn = 12, Reaches = 300;
    public enum Piece { Stones, Stakes, Willows }

    public readonly int from, to, kept, seed;

    public BankKept(int from, int to, int kept, int seed) => (this.from, this.to, this.kept, this.seed) = (from, to, kept, seed);

    public Piece KindOf(int station, bool left) => (Piece)((((station - from) / Turn) + (left ? 0 : 1)) % 3);

    public bool Stands(int station, bool left, int half) => station >= from && station <= to && kept > 0 && kept >= Bears(station, left, half);

    public int Bears(int station, bool left, int half)
    {
        double weak = Seeded.Unit(seed, station * 2 + half, left ? 1 : 2) * 150f, near = Math.Abs(station * 2 + half - from - to) * 90.0 / Math.Max(1, to - from);
        return 20 + (int)Math.Floor(weak) + (int)Math.Floor(near * 0.7);
    }

    public int Holds(int station, double off, double along)
    {
        if (station < from - 1 || station > to + 1) return 0;
        bool left = off > 0.0;
        int most = 0, at = station * 2 + (int)Math.Floor(along / 256.0 + 0.5);
        for (int k = at - 1; k <= at + 1; k++)
            if (Stands(k >> 1, left, k & 1)) most = Math.Max(most, k == at ? 256 : 190);
        return most;
    }
}
