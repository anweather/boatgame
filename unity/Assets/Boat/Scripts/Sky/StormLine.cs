using UnityEngine;

// A cold front's broken line of storms (experiment #1293, off by default; -storm-line turns it on, -storm-line-only also drops the storms that come on their own schedule): each low's cold front carries storm discs (W30's, Storms.AddDisc) strung along its leading edge, LeastApart to MostApart between their middles from the seed, a few places along it left empty, each disc sized by the front's strength and smaller toward the front's newer end, riding the front as it sweeps across the sea; the front's low cloud band thins in the gaps between the discs, so the gaps stand lit. Its rain keeps out of the home waters and the home lane as the storms' does. A pure sum of the seed, the clock and the place (D2).
public static class StormLine
{
    public const string Flag = "-storm-line", OnlyFlag = "-storm-line-only";

    public static bool Only = CommandLine.Has(OnlyFlag);

    public static bool On = Only || CommandLine.Has(Flag);

    public const float LeastApart = 10000f, MostApart = 20000f, FirstAt = 4000f, LastBefore = 10000f, Ahead = 1500f, NewEnd = 0.6f, Missed = 0.2f;
    public const float LeastShare = 0.6f, MostShare = 1.1f, StormFrom = 0.2f, StormFull = 0.45f, TowersFrom = 0.1f, TowersFull = 0.3f;
    public const float GapSoft = 4000f, GapLeft = 0.3f, AnvilLead = 1000f, Kept = 30000f;
    public const int MostBands = 64, MostDiscs = 384, MostAlong = 8, HeldSlot = 1293;
    const int Salt = 100;

    public struct Band
    {
        public Vector2 from, along, across;
        public float depth, bend, wobble;
        public int first, count;
    }

    public sealed class Laid
    {
        public readonly Band[] bands = new Band[MostBands];
        public readonly Storms.Disc[] discs = new Storms.Disc[MostDiscs];
        public readonly float[] alongAt = new float[MostDiscs];
        public readonly int[] keys = new int[MostDiscs];
        public int bandCount, count, leftOut;

        public void Clear() => bandCount = count = leftOut = 0;

        public void CopyFrom(Laid from)
        {
            System.Array.Copy(from.bands, bands, from.bandCount);
            System.Array.Copy(from.discs, discs, from.count);
            System.Array.Copy(from.alongAt, alongAt, from.count);
            System.Array.Copy(from.keys, keys, from.count);
            bandCount = from.bandCount;
            count = from.count;
            leftOut = from.leftOut;
        }
    }

    public static void Lay(int seed, WeatherCells.Low low, int slot, int g, Vector2 alongC, Vector2 normalC, WeatherCells.Systems into) =>
        Lay(seed, slot, g, low.at, alongC, normalC, low.depth, low.bendCold, low.wobbleCold, into);

    public static void Lay(int seed, int slot, int g, Vector2 from, Vector2 along, Vector2 across, float depth, float bend, float wobble, WeatherCells.Systems into)
    {
        var line = into.line;
        if (line.bandCount >= MostBands)
        {
            line.leftOut++;
            return;
        }
        int b = line.bandCount++;
        line.bands[b] = new Band { from = from, along = along, across = across, depth = depth, bend = bend, wobble = wobble, first = line.count, count = 0 };
        float storm = S(StormFrom, StormFull, depth), towers = S(TowersFrom, TowersFull, depth);
        if (towers <= 0f) return;
        float s = FirstAt + Apart(seed, slot, g, 0) * 0.5f;
        for (int k = 0; k < MostAlong && s < WeatherCells.FrontLength - LastBefore; k++, s += Apart(seed, slot, g, k + 1))
        {
            if (Seeded.Cell(seed, slot, g, Salt + 4 * k + 1) < Missed) continue;
            float u = s / WeatherCells.FrontLength;
            var at = from + along * s + across * (Ahead - bend * u * u - WeatherCells.Wobble(u, wobble));
            if ((at - into.around).sqrMagnitude > Sq(into.radius + Kept)) continue;
            if (line.count >= MostDiscs)
            {
                line.leftOut++;
                continue;
            }
            float size = Mathf.Clamp01(depth * Mathf.Lerp(LeastShare, MostShare, Seeded.Cell(seed, slot, g, Salt + 4 * k + 2)) * Mathf.Lerp(1f, NewEnd, u));
            line.discs[line.count] = new Storms.Disc { at = at, from = at, to = at + into.ahead * AnvilLead, size = size, storm = storm, towers = towers };
            line.alongAt[line.count] = s;
            line.keys[line.count] = Key(seed, slot, g, k);
            line.count++;
            line.bands[b].count++;
        }
    }

    static float Apart(int seed, int slot, int g, int k) => Mathf.Lerp(LeastApart, MostApart, Seeded.Cell(seed, slot, g, Salt + 4 * k));

    static int Key(int seed, int slot, int g, int k) => (int)(0x20000000u | (uint)(Seeded.Cell(seed, slot, g, Salt + 4 * k + 3) * 0x0fffffff));

    public static void Settle(int seed, WeatherCells.Systems s)
    {
        var line = s.line;
        var lane = Storms.LaneOf(seed, s.pace);
        for (int i = 0; i < line.count; i++)
        {
            var at = line.discs[i].at;
            line.discs[i].storm *= (1f - Storms.Calm(at, s)) * lane.Kept(at);
        }
    }

    public static float Hold(int seed, Vector2 eye, float km, float bearing, float depth, bool inGap, bool bare, WeatherCells.Systems into)
    {
        into.line ??= new StormLine.Laid();
        into.line.Clear();
        float a = bearing * Mathf.Deg2Rad;
        var toward = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
        var along = new Vector2(toward.y, -toward.x);
        var across = -toward;
        float half = 0.5f * WeatherCells.FrontLength;
        var from = eye + toward * km * 1000f - across * Ahead - along * half;
        Lay(seed, HeldSlot, 0, from, along, across, depth, 0f, 0f, into);
        if (bare) into.line.count = into.line.bands[0].count = 0;
        if (!inGap) return 0f;
        float gap = GapNear(into.line, 0, half);
        var moved = along * (half - gap);
        into.line.bands[0].from += moved;
        for (int i = 0; i < into.line.count; i++)
        {
            into.line.discs[i].at += moved;
            into.line.discs[i].from += moved;
            into.line.discs[i].to += moved;
            into.line.alongAt[i] += half - gap;
        }
        return Width(into.line, 0, half);
    }

    public static float GapNear(Laid line, int band, float s)
    {
        var b = line.bands[band];
        float best = s, bestOff = float.MaxValue;
        for (int i = b.first; i + 1 < b.first + b.count; i++)
        {
            float m = 0.5f * (EdgeAfter(line, i) + EdgeBefore(line, i + 1)), off = Mathf.Abs(m - s);
            if (off < bestOff && EdgeBefore(line, i + 1) > EdgeAfter(line, i))
            {
                best = m;
                bestOff = off;
            }
        }
        return best;
    }

    public static float Width(Laid line, int band, float s)
    {
        var b = line.bands[band];
        for (int i = b.first; i + 1 < b.first + b.count; i++)
            if (s >= EdgeAfter(line, i) && s <= EdgeBefore(line, i + 1)) return EdgeBefore(line, i + 1) - EdgeAfter(line, i);
        return 0f;
    }

    static float EdgeAfter(Laid line, int i) => line.alongAt[i] + Storms.Radius(line.discs[i].size) + Storms.RainEdge;

    static float EdgeBefore(Laid line, int i) => line.alongAt[i] - Storms.Radius(line.discs[i].size) - Storms.RainEdge;

    public static void Add(Vector2 xz, WeatherCells.Systems s, ref WeatherCells.Local l, ref float sized, ref float sizes)
    {
        var line = s.line;
        for (int b = 0; b < line.bandCount; b++)
        {
            var band = line.bands[b];
            float dc = Across(band, xz, out float sc);
            float cold = band.depth * WeatherCells.ColdAlong(sc * 0.001f) * WeatherCells.ColdBand(dc * 0.001f);
            if (cold <= 0f) continue;
            float near = 0f;
            for (int i = band.first; i < band.first + band.count; i++)
                near = Mathf.Max(near, line.discs[i].towers * S(Storms.Radius(line.discs[i].size) + GapSoft, Storms.Radius(line.discs[i].size), Mathf.Abs(sc - line.alongAt[i])));
            float f = band.count == 0 ? 1f : Mathf.Lerp(GapLeft, 1f, near);
            l.humidity = Mathf.Max(l.humidity, cold * f * WeatherCells.ColdBandHumidity);
            l.tops = Mathf.Max(l.tops, cold * f * WeatherCells.ColdBandTops);
        }
        for (int i = 0; i < line.count; i++)
        {
            Storms.SpreadOf(xz, line.discs[i], ref l);
            Storms.AddDisc(xz, line.discs[i], ref l, ref sized, ref sizes);
        }
    }

    public static float Across(in Band band, Vector2 xz, out float along)
    {
        var rel = xz - band.from;
        along = Vector2.Dot(rel, band.along);
        float u = Mathf.Max(along, 0f) / WeatherCells.FrontLength;
        return Vector2.Dot(rel, band.across) + band.bend * u * u + WeatherCells.Wobble(u, band.wobble);
    }

    public static float StormAt(Vector2 xz, WeatherCells.Systems s)
    {
        var line = s.line;
        float storm = 0f;
        for (int i = 0; i < line.count; i++)
        {
            var d = line.discs[i];
            if (d.storm > 0f) storm = Mathf.Max(storm, Storms.Rain((d.at - xz).magnitude, d.size) * d.storm);
        }
        return storm;
    }

    static float Sq(float v) => v * v;

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
