using System.Collections.Generic;
using UnityEngine;

// What lives on the living land (#1807) and where it goes: deer drink where a bank is low and the ground beside it open, graze the levelest deep grass within a walk of that water, and lie by day in the wood's lee edge; rabbits dig a dry sunny bank, geese stand by the reeds, the herds go down to a low quiet shore for its salt, gulls nest on bare chalk over the sea. Between where the deer drink, graze and lie they tread the same tracks, the easiest ground for feet, a track trodden once easier the next time: never up a bank too steep, through reeds, or over a stream but where they drink. The Pressure of their teeth is asked before anything is said to grow, for it is what keeps a meadow open.
public enum Haunt : byte { Drink, Graze, Lie, Salt, Warren, Geese, Gulls }

public sealed class BeastPlace
{
    public Haunt haunt;
    public Vector2 at;
    public float reach;
    public string why;
}

public sealed class HauntRow
{
    public Haunt haunt;
    public int most;
    public float apart, reach;
    public string why;
    public System.Func<int, float> worth;
}

public struct HauntShares
{
    public LandField meadow, wood, reed, fromWater;
}

public sealed class BeastTrack
{
    public readonly List<Vector2> line = new();
    public int trod = 1;
    public string from, to;
}

public sealed class LivingHerds
{
    public const float DrinksApart = 110f, DrinkSlope = 0.17f, DrinkOver = 1f, GrazeApart = 120f, GrazeReach = 60f, LieApart = 130f, Walks = 520f, SteepestTrack = 0.36f, TroddenEasier = 0.4f, OverWater = 26f, WarrenApart = 150f, GullsApart = 120f, GeeseApart = 220f, SaltApart = 260f, SaltLee = 1.2f, ToSalt = 1.5f, LineEvery = 5f, AsSteepAs = 1.25f;
    public const int MostDrinks = 9, MostGraze = 8, MostLie = 7, MostWarrens = 6, MostGulls = 6, MostGeese = 2, MostSalt = 4;

    public readonly List<BeastPlace> places = new();
    public readonly List<BeastTrack> tracks = new();
    readonly LivingLand living;
    readonly LandRead read;
    readonly LandField land;
    LandField fromWater;

    public LivingHerds(LivingLand living)
    {
        this.living = living;
        read = living.read;
        land = living.Land;
        Chosen(living.life.Drinks(living));
    }

    void Chosen(HauntRow row) => Chosen(row.haunt, row.most, row.apart, row.reach, row.why, row.worth);

    public IEnumerable<BeastPlace> Of(Haunt haunt) => places.FindAll(p => p.haunt == haunt);

    float U(int c, int salt) => Seeded.Unit(living.Seed, c % land.wide, c / land.wide, salt);

    void Chosen(Haunt haunt, int most, float apart, float reach, string why, System.Func<int, float> worth)
    {
        var found = new List<(float worth, int c)>();
        for (int c = 0; c < land.v.Length; c++)
            if (land.v[c] > 0f && worth(c) is > 0f and var w) found.Add((w + U(c, 1811 + (int)haunt) * 0.15f, c));
        found.Sort((a, b) => a.worth != b.worth ? b.worth.CompareTo(a.worth) : a.c.CompareTo(b.c));
        int many = 0;
        foreach (var (_, c) in found)
        {
            if (many >= most) return;
            var at = land.At(c);
            if (places.Exists(p => p.haunt == haunt && (p.at - at).magnitude < apart)) continue;
            places.Add(new BeastPlace { haunt = haunt, at = at, reach = reach, why = why });
            many++;
        }
    }

    float Feet(int a, int b, float step)
    {
        if (land.v[b] < 0.7f) return float.MaxValue;
        float grade = Mathf.Abs(land.v[b] - land.v[a]) / step;
        if (grade > living.life.SteepestTrack || read.slope.v[b] > living.life.SteepestTrack * AsSteepAs) return float.MaxValue;
        return step * (1f + grade * grade * 60f + read.slope.v[b] * 1.2f + (read.toStream.v[b] < 1f ? OverWater : 0f));
    }

    public LandField Pressure()
    {
        var starts = new List<(int, float)>();
        foreach (var p in places) starts.Add((land.CellOf(p.at), 0f));
        fromWater = land.Walked(starts, Feet, null, Walks);
        var by = land.Like();
        for (int c = 0; c < by.v.Length; c++)
        {
            if (fromWater.v[c] == float.MaxValue) continue;
            float near = Mathf.Clamp01(1.25f - fromWater.v[c] / LivingLand.HerdsFar), level = Mathf.Clamp01(1.3f - read.slope.v[c] / LivingLand.HerdsSlope);
            by.v[c] = near * level * Mathf.Lerp(0.35f, 1.15f, living.Drift(land.At(c) + new Vector2(911f, 407f)));
        }
        return by.Blurred(12f);
    }

    public void Settle()
    {
        var meadow = Share(Grows.Meadow, 34f);
        var wood = Share(Grows.Wood, 18f);
        var reed = Share(Grows.Reed, 26f);
        foreach (var row in living.life.Haunts(living, new HauntShares { meadow = meadow, wood = wood, reed = reed, fromWater = fromWater })) Chosen(row);
        Tread();
    }

    public float Quiet(Vector2 p) => Mathf.Clamp01(Vector2.Dot(land.Rises(p, 60f).normalized, read.land.weatherFrom) * 0.5f + 0.5f);

    LandField Share(Grows of, float round)
    {
        var f = land.Like();
        for (int c = 0; c < f.v.Length; c++) f.v[c] = living.grows[c] == of ? 1f : 0f;
        return f.Blurred(round);
    }

    void Tread()
    {
        var trodden = new bool[land.v.Length];
        float Cost(int a, int b, float step)
        {
            float own = Feet(a, b, step);
            if (own == float.MaxValue) return own;
            if (living.grows[b] == Grows.Reed) own *= 5f;
            if (living.grows[b] == Grows.Scrub) own *= 1.3f;
            foreach (var t in living.trees)
                if ((t.at - land.At(b)).sqrMagnitude < 36f) own *= 4f;
            return trodden[b] ? own * TroddenEasier : own;
        }
        foreach (var from in Of(Haunt.Salt)) Walk(from, p => p.haunt == Haunt.Graze, Cost, trodden, Walks * ToSalt);
        var home = places.FindAll(p => p.haunt is Haunt.Graze or Haunt.Lie);
        home.Sort((a, b) => fromWater[a.at] != fromWater[b.at] ? fromWater[a.at].CompareTo(fromWater[b.at]) : a.at.x.CompareTo(b.at.x));
        foreach (var from in home)
        {
            Walk(from, p => p.haunt == Haunt.Drink, Cost, trodden);
            if (from.haunt == Haunt.Lie) Walk(from, p => p.haunt == Haunt.Graze, Cost, trodden);
        }
    }

    void Walk(BeastPlace from, System.Predicate<BeastPlace> to, System.Func<int, int, float, float> cost, bool[] trodden, float most = Walks)
    {
        var ends = new Dictionary<int, BeastPlace>();
        foreach (var p in places)
            if (to(p)) ends[land.CellOf(p.at)] = p;
        var came = new int[land.v.Length];
        int start = land.CellOf(from.at), end = -1;
        land.Walked(new[] { (start, 0f) }, cost, came, most * 1.6f, c =>
        {
            if (!ends.ContainsKey(c)) return false;
            end = c;
            return true;
        });
        if (end < 0 || end == start) return;
        var cells = new List<int>();
        for (int c = end; c != start; c = came[c]) cells.Add(c);
        cells.Add(start);
        cells.Reverse();
        for (int k = 0; k < cells.Count;)
        {
            while (k < cells.Count - 1 && trodden[cells[k]] && trodden[cells[k + 1]])
            {
                Again(land.At(cells[k]));
                k++;
            }
            int first = k;
            while (k < cells.Count - 1 && !(trodden[cells[k]] && trodden[cells[k + 1]])) k++;
            if (k - first >= 2) Lay(cells.GetRange(first, k - first + 1), from.haunt, ends[end].haunt);
            if (k >= cells.Count - 1) break;
        }
        foreach (int c in cells) trodden[c] = true;
    }

    void Again(Vector2 p)
    {
        foreach (var t in tracks)
            if (t.line.Exists(q => (q - p).sqrMagnitude < 9f))
            {
                t.trod++;
                return;
            }
    }

    void Lay(List<int> cells, Haunt from, Haunt to)
    {
        var line = cells.ConvertAll(c => land.At(c));
        line[0] = OnATrack(line[0]);
        line[line.Count - 1] = OnATrack(line[line.Count - 1]);
        var plain = FreshLines.Even(line, LineEvery);
        var track = new BeastTrack { from = from.ToString(), to = to.ToString() };
        for (int passes = 6; passes >= 0; passes -= 2)
        {
            var eased = FreshLines.Even(FreshLines.Eased(line, passes), LineEvery);
            if (passes > 0 && Steepest(eased) > living.life.SteepestTrack) continue;
            track.line.AddRange(passes == 0 ? plain : eased);
            break;
        }
        tracks.Add(track);
    }

    public float Steepest(List<Vector2> line)
    {
        float most = 0f;
        for (int k = 1; k < line.Count; k++) most = Mathf.Max(most, Mathf.Abs(land[line[k]] - land[line[k - 1]]) / Mathf.Max(0.5f, (line[k] - line[k - 1]).magnitude));
        return most;
    }

    Vector2 OnATrack(Vector2 p)
    {
        var best = p;
        float least = 7f;
        foreach (var t in tracks)
            foreach (var q in t.line)
                if ((q - p).magnitude is var d && d < least) (least, best) = (d, q);
        return best;
    }
}
