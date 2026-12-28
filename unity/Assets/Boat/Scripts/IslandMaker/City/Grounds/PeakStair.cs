using System;
using System.Collections.Generic;
using UnityEngine;

// The way up on foot on the game's own mountain (PeakMountain), from the harbour's highest shelf to the lift's lower landing and on to the upper one, in the town's own metres across and metres over the sea: a stair that goes to and fro in a band up the slope, found on the ground itself. At every step it rises by its grade and lies where the slope, evened out, is that high; it turns back where the band ends, and goes level round to the landing once it is as high. What the ground is under it and beside it PeakSeats asks (Cut): the stair is cut in on one hand and walled up on the other. It is laid in squares of the mountain that lap over one another (Runs), each a place of its own to be kept.
public static class PeakStair
{
    public const float Every = 1f, Grade = 0.5f, Half = 1.05f, Band = 27f, Evened = 7f, Cell = 8f, Under = 0.21f, AtATurn = 1.6f, Turns = 50f, Size = 160f, Rim = 19f, Verge = 0.6f, Sheer = 20f, Clear = 3.2f;
    public const int RestsEvery = 26, RestsFor = 3, TurnsFor = 6, LevelBefore = 6, RisesOver = 36, Looks = 260, Laps = 14;
    const float Aside = 46f;

    public readonly struct Spot
    {
        public readonly Vector3 at, along;
        public readonly float gone, half;

        public Spot(Vector3 at, Vector3 along, float gone, float half) => (this.at, this.along, this.gone, this.half) = (at, along, gone, half);

        public Vector3 Side => new(along.z, 0f, -along.x);
    }

    public static readonly float[] StopsAt = { 46f, 112f, 190f, 262f, 338f, 420f, 500f, 585f, 662f, 735f, 812f, 905f, 985f, 1062f, 1140f, 1215f, 1305f };
    public const float NicheIn = 1.75f, NicheRound = 1.55f;

    static readonly Lazy<Spot[][]> legs = new(Found);
    static readonly Lazy<(Vector3 at, Vector3 into, int leg, int k)[]> niches = new(Hollowed);

    public static (Vector3 at, Vector3 into, int leg, int k)[] Niches => niches.Value;
    static readonly Lazy<Dictionary<long, List<(int leg, int k)>>> near = new(Near);

    public static Spot[][] Legs => legs.Value;

    static float Ground(float x, float z)
    {
        float natural = PeakMountain.Natural(x, z);
        return PeakSeats.Harbour.Within(x, z) > 0f ? PeakSeats.Shelved(PeakSeats.Harbour, x, z, natural) : natural;
    }

    static float Even(float x, float z, Dictionary<(int, int), float> known)
    {
        const float each = 3f;
        int i = Mathf.FloorToInt(x / each), j = Mathf.FloorToInt(z / each);
        float u = x / each - i, v = z / each - j;
        float At(int a, int b)
        {
            if (known.TryGetValue((a, b), out float high)) return high;
            float sum = 0f;
            for (int k = 0; k < 9; k++) sum += Ground((a + (k % 3 - 1) * Evened / each) * each, (b + (k / 3 - 1) * Evened / each) * each);
            return known[(a, b)] = sum / 9f;
        }
        return Mathf.Lerp(Mathf.Lerp(At(i, j), At(i + 1, j), u), Mathf.Lerp(At(i, j + 1), At(i + 1, j + 1), u), v);
    }

    static Spot[][] Found()
    {
        var known = new Dictionary<(int, int), float>();
        Vector2 start = PeakSeats.HarbourCorner + new Vector2(110.5f, 81f), low = PeakSeats.Low, high = PeakSeats.High;
        return new[]
        {
            Laid(Climbs(start, 9.7f, start, low + Beside(low - start, -Aside), low + Out(180f), PeakSeats.LowHigh, 1f, known)),
            Laid(Climbs(low + Out(0f), PeakSeats.LowHigh, low + Beside(high - low, Aside), high + Beside(high - low, Aside), high + Out(0f), PeakSeats.HighHigh, 1f, known)),
        };
    }

    static Vector2 Beside(Vector2 way, float by) => new Vector2(way.y, -way.x).normalized * by;

    static Vector2 Out(float degrees) => new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), -Mathf.Sin(degrees * Mathf.Deg2Rad)) * (PeakSeats.Landing - 0.6f);

    static List<Vector3> Climbs(Vector2 from, float high, Vector2 bandFrom, Vector2 bandTo, Vector2 to, float till, float side, Dictionary<(int, int), float> known)
    {
        var line = new List<Vector3> { new(from.x, high, from.y), new(from.x, high, from.y) };
        var axis = (bandTo - bandFrom).normalized;
        var across = new Vector2(axis.y, -axis.x);
        var at = from;
        for (var on = Onto(from, high, across * side, known); (on - at).magnitude > Every; line.Add(new Vector3(at.x, high, at.y))) at += (on - at).normalized * Every;
        int turned = Laps;
        for (int n = 0; n < 9000 && high < till; n++)
        {
            float off = Vector2.Dot(at - bandFrom, across);
            turned++;
            if (off * side > Band && turned > TurnsFor)
            {
                (side, turned) = (-side, 0);
                Evens(line);
            }
            const float r = 3f;
            var up = new Vector2(Even(at.x + r, at.y, known) - Even(at.x - r, at.y, known), Even(at.x, at.y + r, known) - Even(at.x, at.y - r, known));
            up = up.sqrMagnitude < 1e-4f ? axis : up.normalized;
            float hand = side, least = 0f, most = 150f, next = Mathf.Min(till, high + (turned < TurnsFor || n % RestsEvery < RestsFor ? 0f : Grade * Every));
            for (int k = 0; k < 12; k++)
            {
                float turn = (least + most) * 0.5f;
                var p = at + Turned(up, turn * hand) * Every;
                if (Even(p.x, p.y, known) > next) least = turn;
                else most = turn;
            }
            at += Turned(up, (least + most) * 0.5f * hand) * Every;
            high = next;
            line.Add(new Vector3(at.x, high, at.y));
        }
        for (int n = 0; n < 400 && (to - at).magnitude > Every && !Arrived(at); n++)
        {
            at += (to - at).normalized * Every;
            line.Add(new Vector3(at.x, till, at.y));
        }
        if (!Arrived(at)) line.Add(new Vector3(to.x, till, to.y));
        return line;
    }

    static Vector2 Onto(Vector2 from, float high, Vector2 way, Dictionary<(int, int), float> known)
    {
        if (Mathf.Abs(Even(from.x, from.y, known) - high) < 1.5f) return from;
        var best = from;
        float least = float.MaxValue;
        for (int a = -75; a <= 75; a += 3)
            foreach (float far in new[] { 10f, 14f, 18f })
            {
                var p = from + Turned(way, a) * far;
                float off = Mathf.Abs(Even(p.x, p.y, known) - high) + 0.05f * Mathf.Abs(a);
                if (off < least) (best, least) = (p, off);
            }
        return best;
    }

    static void Evens(List<Vector3> line)
    {
        int last = line.Count - 1, level = Mathf.Max(0, last - LevelBefore), first = Mathf.Max(0, last - RisesOver);
        float from = line[first].y, to = line[last].y;
        for (int i = first; i <= last; i++) line[i] = new Vector3(line[i].x, i >= level ? to : Mathf.Lerp(from, to, (i - first) / (float)Mathf.Max(1, level - first)), line[i].z);
    }

    static bool Arrived(Vector2 at) => Mathf.Min((at - PeakSeats.Low).magnitude, (at - PeakSeats.High).magnitude) < PeakSeats.Landing - 0.8f;

    static Vector2 Turned(Vector2 v, float degrees)
    {
        float s = Mathf.Sin(degrees * Mathf.Deg2Rad), c = Mathf.Cos(degrees * Mathf.Deg2Rad);
        return new Vector2(v.x * c + v.y * s, -v.x * s + v.y * c);
    }

    static void Parts(List<Vector3> line)
    {
        for (int round = 0; round < 60; round++)
        {
            bool moved = false;
            for (int i = 0; i < line.Count; i++)
                for (int j = i + LevelBefore + TurnsFor; j < Mathf.Min(line.Count, i + Looks); j++) moved |= Pushed(line, i, j);
            if (!moved) return;
            for (int i = 1; i < line.Count - 1; i++)
            {
                Vector3 a = line[i - 1], b = line[i], c = line[i + 1];
                line[i] = new Vector3((a.x + b.x * 6f + c.x) * 0.125f, b.y, (a.z + b.z * 6f + c.z) * 0.125f);
            }
        }
    }

    static bool Pushed(List<Vector3> line, int i, int j)
    {
        Vector3 p = line[i], q = line[j];
        float dx = q.x - p.x, dz = q.z - p.z, far = Mathf.Sqrt(dx * dx + dz * dz);
        if (far >= Clear - 0.05f || Mathf.Abs(q.y - p.y) < 0.25f) return false;
        if (far < 0.05f) (dx, dz, far) = (0f, 1f, 1f);
        float by = (Clear - far) * 0.3f / far;
        if (i > 5) line[i] = new Vector3(p.x - dx * by, p.y, p.z - dz * by);
        if (j < line.Count - 6) line[j] = new Vector3(q.x + dx * by, q.y, q.z + dz * by);
        return true;
    }

    static Spot[] Laid(List<Vector3> line)
    {
        for (int round = 0; round < 6; round++)
            for (int i = 1; i < line.Count - 1; i++) line[i] = new Vector3((line[i - 1].x + line[i].x * 2f + line[i + 1].x) * 0.25f, (line[i - 1].y + line[i].y * 2f + line[i + 1].y) * 0.25f, (line[i - 1].z + line[i].z * 2f + line[i + 1].z) * 0.25f);
        Parts(line);
        var spots = new Spot[line.Count];
        float gone = 0f;
        for (int i = 0; i < line.Count; i++)
        {
            Vector3 way = line[Mathf.Min(line.Count - 1, i + 1)] - line[Mathf.Max(0, i - 1)];
            way.y = 0f;
            if (i > 0) gone += new Vector2(line[i].x - line[i - 1].x, line[i].z - line[i - 1].z).magnitude;
            float bend = i < 3 || i > line.Count - 4 ? 0f : Vector2.Angle(new Vector2(line[i].x - line[i - 3].x, line[i].z - line[i - 3].z), new Vector2(line[i + 3].x - line[i].x, line[i + 3].z - line[i].z));
            spots[i] = new Spot(line[i], way.normalized, gone, bend > Turns ? AtATurn : Half);
        }
        return spots;
    }

    static readonly Lazy<(PeakSeats.Seat seat, int leg, int from, int to)[]> runs = new(Covered);

    public static (PeakSeats.Seat seat, int leg, int from, int to)[] Runs => runs.Value;

    public static IEnumerable<PeakSeats.Seat> Reaches
    {
        get
        {
            foreach (var r in runs.Value) yield return r.seat;
        }
    }

    public static int RunAt(float x, float z)
    {
        int best = -1;
        float most = 0f;
        for (int i = 0; i < Runs.Length; i++)
        {
            float within = Runs[i].seat.Within(x, z);
            if (within > most) (best, most) = (i, within);
        }
        return best;
    }

    static int Till(Spot[] spots, int from, out Vector2 middle)
    {
        Vector2 lo = new(spots[from].at.x, spots[from].at.z), hi = lo;
        int to = from;
        for (; to + 1 < spots.Length; to++)
        {
            var p = new Vector2(spots[to + 1].at.x, spots[to + 1].at.z);
            Vector2 l = Vector2.Min(lo, p), h = Vector2.Max(hi, p);
            if (Mathf.Max(h.x - l.x, h.y - l.y) > Size - 2f * Rim) break;
            (lo, hi) = (l, h);
        }
        middle = (lo + hi) * 0.5f;
        return to;
    }

    static (PeakSeats.Seat, int, int, int)[] Covered()
    {
        var all = new List<(PeakSeats.Seat, int, int, int)>();
        for (int leg = 0; leg < Legs.Length; leg++)
        {
            var spots = Legs[leg];
            for (int from = 0, to = 0; to < spots.Length - 1; from = to - Laps)
            {
                to = Till(spots, from, out var middle);
                var corner = middle - Vector2.one * (Size * 0.5f);
                all.Add((new PeakSeats.Seat(new Vector2(Mathf.Round(corner.x), Mathf.Round(corner.y)), Size), leg, from, to));
            }
        }
        return all.ToArray();
    }

    public static Vector3 Uphill(in Spot s)
    {
        Vector3 left = s.at + s.Side * 5f, right = s.at - s.Side * 5f;
        return PeakMountain.Natural(left.x, left.z) > PeakMountain.Natural(right.x, right.z) ? s.Side : -s.Side;
    }

    static (Vector3, Vector3, int, int)[] Hollowed()
    {
        var all = new (Vector3, Vector3, int, int)[StopsAt.Length];
        for (int i = 0; i < all.Length; i++)
        {
            int leg = StopsAt[i] < PeakSeats.LowHigh ? 0 : 1, k = Array.FindIndex(Legs[leg], s => s.at.y >= StopsAt[i] && s.half <= Half);
            var into = Uphill(Legs[leg][k]);
            all[i] = (Legs[leg][k].at + into * NicheIn, into, leg, k);
        }
        return all;
    }

    static long Key(float x, float z) => ((long)Mathf.FloorToInt(x / Cell) << 32) ^ (uint)Mathf.FloorToInt(z / Cell);

    static Dictionary<long, List<(int leg, int k)>> Near()
    {
        var all = new Dictionary<long, List<(int, int)>>();
        for (int leg = 0; leg < Legs.Length; leg++)
            for (int k = 0; k < Legs[leg].Length; k++) Known(all, leg, k);
        return all;
    }

    static void Known(Dictionary<long, List<(int, int)>> all, int leg, int k)
    {
        var p = Legs[leg][k].at;
        for (int n = 0; n < 25; n++)
        {
            long key = Key(p.x + (n % 5 - 2) * Cell, p.z + (n / 5 - 2) * Cell);
            if (!all.TryGetValue(key, out var list)) all[key] = list = new List<(int, int)>();
            list.Add((leg, k));
        }
    }

    public static float Off(float x, float z, out float high)
    {
        float best = float.MaxValue;
        high = 0f;
        if (!near.Value.TryGetValue(Key(x, z), out var some)) return best;
        foreach (var (leg, k) in some)
        {
            var p = Legs[leg][k].at;
            float off = new Vector2(p.x - x, p.z - z).magnitude;
            if (off < best) (best, high) = (off, p.y);
        }
        return best;
    }

    static float Niched(float x, float z, float ground)
    {
        foreach (var n in Niches)
        {
            float off = new Vector2(n.at.x - x, n.at.z - z).magnitude - NicheRound;
            if (off < 8f) ground = Mathf.Min(ground, n.at.y - Under + PeakSeats.CutSteep * 1.5f * Mathf.Max(0f, off));
        }
        return ground;
    }

    public static float Cut(float x, float z, float ground, bool level)
    {
        if (!near.Value.TryGetValue(Key(x, z), out var some)) return ground;
        ground = Niched(x, z, ground);
        float digs = float.MaxValue, clears = float.MaxValue, walls = float.MinValue, best = float.MaxValue, on = 0f;
        foreach (var (leg, k) in some)
        {
            var p = Legs[leg][k].at;
            float far = new Vector2(p.x - x, p.z - z).magnitude, off = far - Legs[leg][k].half - 0.35f, past = Mathf.Max(0f, off);
            if (off <= 0f && far < best) (best, on) = (far, p.y - Under - (PeakStairMet.Gone(Legs[leg][k]) ? PeakStairMet.Hole : 0f));
            digs = Mathf.Min(digs, p.y - Under + PeakSeats.CutSteep * Mathf.Max(0f, off - Verge));
            clears = Mathf.Min(clears, p.y - Under + Sheer * Mathf.Max(0f, off - Verge));
            walls = Mathf.Max(walls, p.y - Under - PeakSeats.WalledSteep * past);
        }
        return best < float.MaxValue ? on : level ? ground : Mathf.Min(Mathf.Max(Mathf.Min(ground, digs), walls), clears);
    }
}
