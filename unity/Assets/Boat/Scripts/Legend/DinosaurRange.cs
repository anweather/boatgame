using System.Collections.Generic;
using UnityEngine;

// The island of dinosaurs as they use it (K44): the stands of trees the long-necks browse, the fresh water they drink at (a stream's bank, or a wallow in the low ground where no stream runs through gentle land), and the pack's lair, fixed by the seed on the island's own ground. The long-necks keep to gentle ground, the pack to any a fox would, and both off the landings, so the beach a crew comes in to is the safest place on it.
public sealed class DinosaurRange
{
    public const float LongNeckCell = 6f, PackCell = 4f, OpenRound = 14f, OpenShare = 0.8f, HeadsHigh = 26f, TreesHigh = 25f, EyeHigh = 2.5f, SeaOff = 300f, RoundTo = 5f, WallowWithin = 90f;
    public const int MostStands = 70, FewestStands = 26, SeaBearings = 16;

    public readonly int worldSeed, key;
    public readonly Vector2 centre;
    public readonly LegendGround wide;
    public LegendGround narrow;
    public readonly LegendSettings settings;
    public readonly PaceSettings pace;
    public readonly float hourShift;
    public readonly List<Vector2> landings;
    public readonly Vector2? anchor;
    public readonly List<int> stands = new(), waters = new();
    readonly Dictionary<int, bool> seen = new();

    public DinosaurRange(int worldSeed, int key, Vector2 centre, LegendGround wide, LegendGround narrow, List<Vector2> landings, Vector2? anchor, PaceSettings pace, float hourShift, LegendSettings settings)
    {
        this.worldSeed = worldSeed;
        this.key = key;
        this.centre = centre;
        this.wide = wide;
        this.narrow = narrow;
        this.landings = landings;
        this.anchor = anchor;
        this.pace = pace;
        this.hourShift = hourShift;
        this.settings = settings;
        var order = new List<(float u, int c)>();
        for (int c = 0; c < wide.Cells; c++)
        {
            if (!wide.Open(c)) continue;
            if (wide.Bank(c)) waters.Add(c);
            if (wide.GroundOf(c) != IslandGround.High && wide.HeightOf(c) > 4f) order.Add((Seeded.Unit(Mix(1), key, c), c));
        }
        order.Sort((a, b) => a.u != b.u ? a.u.CompareTo(b.u) : a.c.CompareTo(b.c));
        Stand(order, settings.packOffTheLanding, OpenShare);
        if (stands.Count < FewestStands) Stand(order, settings.packOffTheLanding * 0.6f, 0.5f);
    }

    void Stand(List<(float u, int c)> order, float offTheLandings, float share)
    {
        for (float apart = settings.standApart; stands.Count < FewestStands && apart > 24f; apart *= 0.75f)
            foreach (var (_, c) in order)
            {
                if (stands.Count >= MostStands) break;
                var p = wide.At(c);
                if (OffTheLandings(p, offTheLandings) && Apart(p, apart) && OpenAbout(c, share)) stands.Add(c);
            }
    }

    public int Mix(int salt) => unchecked(worldSeed * 7919 + 1634 + salt * 104729);

    public double HourSeconds => pace.DaySeconds / 24.0;

    public double DaysAt(double world) => pace.DaysAt(world, hourShift, centre);

    public double WorldAt(double days) => (days - pace.DaysAt(0.0, hourShift, centre)) * pace.DaySeconds;

    public List<int> Wallows()
    {
        var wallows = new List<int>();
        int r = Mathf.CeilToInt(WallowWithin / wide.cell);
        foreach (int s in stands)
        {
            int low = s;
            for (int y = -r; y <= r; y++)
                for (int x = -r; x <= r; x++)
                {
                    int cx = s % wide.n + x, cy = s / wide.n + y;
                    if (x * x + y * y > r * r || cx < 0 || cy < 0 || cx >= wide.n || cy >= wide.n) continue;
                    int c = cy * wide.n + cx;
                    if (wide.Open(c) && wide.HeightOf(c) < wide.HeightOf(low) && OffTheLandings(wide.At(c), settings.packOffTheLanding * 0.6f)) low = c;
                }
            if (!wallows.Contains(low)) wallows.Add(low);
        }
        return wallows;
    }

    public bool OffTheLandings(Vector2 p, float by)
    {
        foreach (var l in landings)
            if ((l - p).sqrMagnitude < by * by) return false;
        return true;
    }

    bool Apart(Vector2 p, float by)
    {
        foreach (int s in stands)
            if ((wide.At(s) - p).sqrMagnitude < by * by) return false;
        return true;
    }

    bool OpenAbout(int c, float share)
    {
        int r = Mathf.CeilToInt(OpenRound / wide.cell), open = 0, all = 0;
        for (int y = -r; y <= r; y++)
            for (int x = -r; x <= r; x++)
            {
                int cx = c % wide.n + x, cy = c / wide.n + y;
                if (cx < 0 || cy < 0 || cx >= wide.n || cy >= wide.n) continue;
                all++;
                if (wide.Open(cy * wide.n + cx)) open++;
            }
        return open >= share * all;
    }

    public bool SeenFromTheSea(int stand)
    {
        if (seen.TryGetValue(stand, out bool known)) return known;
        bool any = anchor.HasValue && Sees(anchor.Value, stand);
        for (int k = 0; k < SeaBearings && !any; k++)
        {
            float a = k * Mathf.PI * 2f / SeaBearings;
            any = Sees(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (wide.half + SeaOff), stand);
        }
        return seen[stand] = any;
    }

    public bool Sees(Vector2 from, int stand)
    {
        var to = wide.At(stand);
        float head = wide.HeightOf(stand) + HeadsHigh, far = (to - from).magnitude;
        for (float d = 4f; d < far - 12f; d += 5f)
        {
            float h = wide.height(Vector2.Lerp(from, to, d / far));
            if ((h > 1f ? h + TreesHigh : h) >= Mathf.Lerp(EyeHigh, head, d / far)) return false;
        }
        return true;
    }

    public List<int> Spots(LegendGround ground, Vector2 middle, int count, float ring, float apart, int salt, bool banks = false)
    {
        var spots = new List<int>();
        float turn = Seeded.Unit(Mix(salt), key, ground.CellAt(middle)) * Mathf.PI * 2f;
        for (float between = apart; spots.Count < count; between *= 0.7f)
        {
            for (int k = 0; k < 48 && spots.Count < count; k++)
            {
                float a = turn + k * 2.39996f, r = k < 4 ? ring : ring * Mathf.Lerp(0.4f, 1.8f, k / 48f);
                int c = ground.NearestOpen(middle + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r, ground.cell * 2f);
                if (c < 0 || (banks && !ground.Bank(c))) continue;
                bool clear = true;
                foreach (int s in spots) clear &= (ground.At(s) - ground.At(c)).magnitude >= between;
                if (clear && ground.Route(middle, ground.At(c), RoundTo * ring) != null) spots.Add(c);
            }
            if (between > 0.5f) continue;
            int at = ground.NearestOpen(middle, ground.cell * 6f);
            while (spots.Count < count) spots.Add(at);
        }
        return spots;
    }
}
