using System;
using System.Collections.Generic;

// A freak wave at a boat in a great storm (B292, D23; the wave seen coming, the user's ruling on B490): the keeper counts each crewed boat's time in a great storm (the sea's strength GreatFrom and up), and after an hour of it since her last (the first after a share of an hour fixed by the seed and her name) begins the world's big-sea chance moment for her and raises the storm's rogue at her at once, its trough and wall seen about a minute ahead (Meteors.Freak); the only chance is whether its crest breaks aboard or rolls under her, drawn SettlesBefore its peak, its odds the sea's strength over a great storm's, foretold when it begins (FreakFate) so every machine draws the crest's white the same and shows the end when it comes. Each boat's last wave and her storm time since are saved with the game, so a reload brings no second one inside the hour; saved with them are the sign her waiting moment was foretold by, so it settles after a load as before it, and, through Running and RaiseAgain (the meteors' module fills them), the waves running in the water (#1582).
public sealed class FreakWaves
{
    public const double Hour = 3600.0;
    public const double SettlesBefore = 15.0;
    public const double FirstLeast = 0.25;
    public const double StepMost = 5.0;
    public const float GreatFrom = 4.9f;
    public const float ReachTimes = 3f;

    [Serializable]
    public struct Met
    {
        public string boat;
        public double at;
        public double stormed;
        public float sign;
    }

    sealed class Kept
    {
        public double at = double.NegativeInfinity, stormed, steppedAt = double.NaN;
        public float sign;
    }

    readonly Dictionary<string, Kept> kept = new();

    public static Func<string> Running = () => "";
    public static Action<string> RaiseAgain = _ => { };

    public static float Sign(float seaStrength) => seaStrength < GreatFrom ? 0f : seaStrength / GreatFrom;

    public static long PlaceOf(string boat)
    {
        ulong h = 1469598103934665603UL ^ 0xB292UL;
        foreach (char c in boat) h = (h ^ c) * 1099511628211UL;
        return unchecked((long)h);
    }

    public static double FirstAfter(int seed, string boat) => Hour * (FirstLeast + (1.0 - FirstLeast) * Seeded.Chance(seed, (int)ChanceKind.BigSea, PlaceOf(boat), -1, 2));

    public static double SettlesAt(double began, double toPeak) => began + Math.Max(ChanceBook.Seen, toPeak - SettlesBefore);

    public static bool WaitingFor(ChanceBook book, string boat) => book.IsWaiting && book.Waiting.Kind == ChanceKind.BigSea && book.Waiting.place == PlaceOf(boat);

    Kept Of(string boat, double now)
    {
        if (!kept.TryGetValue(boat, out var k) || now < k.at) kept[boat] = k = new Kept();
        return k;
    }

    public double StormedFor(string boat) => kept.TryGetValue(boat, out var k) ? k.stormed : 0.0;

    public double Due(int seed, string boat) => kept.TryGetValue(boat, out var k) && !double.IsNegativeInfinity(k.at) ? Hour : FirstAfter(seed, boat);

    public bool Step(ChanceBook book, string boat, double now, float seaStrength, double toPeak, out FreakFate fate)
    {
        fate = default;
        var k = Of(boat, now);
        float sign = Sign(seaStrength);
        double dt = double.IsNaN(k.steppedAt) ? 0.0 : Math.Max(0.0, Math.Min(StepMost, now - k.steppedAt));
        k.steppedAt = now;
        if (WaitingFor(book, boat))
        {
            book.Step(now, k.sign);
            return false;
        }
        if (sign <= 0f) return false;
        k.stormed += dt;
        if (k.stormed < Due(book.Seed, boat) || book.Follows) return false;
        double settles = SettlesAt(now, toPeak);
        if (!book.Begin(ChanceKind.BigSea, PlaceOf(boat), now, sign, settles)) return false;
        k.at = now;
        k.stormed = 0.0;
        k.sign = sign;
        var end = book.Foretell(book.Waiting, sign);
        fate = new FreakFate(end == ChanceEnd.Happened, now, ChanceBook.FirstTick(book.Waiting) * ChanceBook.Tick, ChanceRule.BigSea.PerTick(sign));
        return true;
    }

    public string Step(ChanceBook book, IReadOnlyList<string> boats, double now, float seaStrength, double toPeak, out FreakFate fate)
    {
        var each = new float[boats.Count];
        var peaks = new double[boats.Count];
        for (int i = 0; i < each.Length; i++)
        {
            each[i] = seaStrength;
            peaks[i] = toPeak;
        }
        return Step(book, boats, each, peaks, now, out fate);
    }

    public string Step(ChanceBook book, IReadOnlyList<string> boats, IReadOnlyList<float> seaStrengths, IReadOnlyList<double> toPeaks, double now, out FreakFate fate)
    {
        fate = default;
        if (book.IsWaiting && book.Waiting.Kind == ChanceKind.BigSea && !Aboard(book.Waiting.place, boats)) book.Step(now, 0f);
        for (int i = 0; i < boats.Count; i++)
            if (Step(book, boats[i], now, seaStrengths[i], toPeaks[i], out fate)) return boats[i];
        return null;
    }

    static bool Aboard(long place, IReadOnlyList<string> boats)
    {
        foreach (var boat in boats) if (PlaceOf(boat) == place) return true;
        return false;
    }

    public double LastAt(string boat) => kept.TryGetValue(boat, out var k) ? k.at : double.NegativeInfinity;

    public List<Met> Saved()
    {
        var all = new List<Met>();
        foreach (var kv in kept) all.Add(new Met { boat = kv.Key, at = kv.Value.at, stormed = kv.Value.stormed, sign = kv.Value.sign });
        return all;
    }

    public void Load(List<Met> saved)
    {
        kept.Clear();
        if (saved == null) return;
        foreach (var m in saved) if (!string.IsNullOrEmpty(m.boat)) kept[m.boat] = new Kept { at = m.at, stormed = m.stormed, sign = m.sign };
    }
}

public readonly struct FreakFate
{
    public const float WhiteLeast = 0.3f, RolledHeight = 0.5f;
    public const double FadesOver = 6.0;

    public readonly bool breaks;
    public readonly double began, settles;
    public readonly float odds;

    public FreakFate(bool breaks, double began, double settles, float odds)
    {
        this.breaks = breaks;
        this.began = began;
        this.settles = settles;
        this.odds = odds;
    }

    public bool Settled(double now) => now >= settles;

    public float White(double now) => Settled(now) ? (breaks ? 1f : 0f) : WhiteLeast + (1f - WhiteLeast) * Math.Min(1f, Math.Max(0f, odds));

    public float HeightKept(double now)
    {
        if (breaks || !Settled(now)) return 1f;
        double t = Math.Min(1.0, (now - settles) / FadesOver);
        float eased = (float)(t * t * (3.0 - 2.0 * t));
        return 1f + (RolledHeight - 1f) * eased;
    }

    public ulong Packed => (breaks ? 1UL : 0UL) | ((ulong)Math.Min(1000, Math.Max(0, (int)Math.Round(odds * 1000f))) << 1) | ((ulong)Math.Max(0L, (long)Math.Round((settles - began) * 10.0)) << 12);

    public static FreakFate Unpacked(ulong packed, double began) => new((packed & 1UL) != 0, began, began + (packed >> 12) / 10.0, ((packed >> 1) & 0x7FFUL) / 1000f);
}
