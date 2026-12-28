using System.Collections.Generic;
using UnityEngine;

// Where feet get to on a city's second level (#1794): the player's own body (as broad, as tall, as high a step: TownStride's numbers) set down where the streets reach a stair's foot and spread a hand's breadth at a time over all that is solid there (CityAboveSolids) and over the ground, never through a rail or a wall, never where its head does not fit. Wherever it could step out over more than Falls of air is told; so is every deck, room and gallery it never came to.
public sealed class AboveWalked
{
    public const float Cell = 0.2f, Body = 0.18f, Tall = 1.68f, StepUp = 0.36f, Falls = 2f, Layer = 0.4f, FootLow = 0.05f, Bucket = 0.5f, GroundFrom = 1f, RoundAStair = 9f, RoundTheQueen = 17f, Stands = 0.6f;

    public readonly List<string> unreached = new();
    public readonly List<(Vector3 at, float drop)> falls = new();
    public readonly int cells;

    readonly Dictionary<(int, int), List<AboveBox>> near = new();
    readonly Dictionary<(int, int), List<float>> stood = new();
    readonly Queue<(int x, int z, float y)> open = new();
    readonly Levelled level;
    readonly CityWalked streets;
    readonly List<(Vector2 at, float round)> stairs = new();

    public AboveWalked(CityAbove above, Levelled level, FreshPlots plots) : this(above, level, plots, CityAboveSolids.Of(above)) { }

    public AboveWalked(CityAbove above, Levelled level, FreshPlots plots, List<AboveBox> solid)
    {
        this.level = level;
        streets = new CityWalked(level, plots);
        foreach (var b in solid) Kept(b);
        foreach (int k in above.Decks())
            if (above.Stair(k)) stairs.Add(k == CityAbove.Queen ? (above.queenAt, RoundTheQueen) : (above.caps[k].at, RoundAStair));
        foreach (var s in stairs) Begun(s);
        while (open.Count > 0) Spread(open.Dequeue());
        foreach (var (key, ys) in stood)
            foreach (float y in ys)
                if (y > level.before[new Vector2(key.Item1 * Cell, key.Item2 * Cell)] + GroundFrom) cells++;
        foreach (int k in above.Decks())
        {
            var (at, round) = above.Deck(k);
            if (!Came(at, round + above.wide, 0.5f)) unreached.Add($"nobody gets to {(k == CityAbove.Queen ? "the queen's deck" : above.caps[k].name + "'s deck")}");
        }
        foreach (var r in above.rooms)
            if (!Came(r.at, 0.5f, 0.3f)) unreached.Add($"nobody gets into the room at {Mathf.RoundToInt(r.at.x)}, {Mathf.RoundToInt(r.at.z)} on {above.caps[r.cap].name}");
        if (above.queenDeck > 0f && !Came(new Vector3(above.queenAt.x, above.queenFloor + CityAbove.Gallery, above.queenAt.y), CityAbove.HerRound * 2f, 0.5f)) unreached.Add("nobody gets to the queen's gallery");
        if (!Came(new Vector3(above.queenAt.x, above.queenFloor, above.queenAt.y), 2f, 0.4f)) unreached.Add("nobody gets into the queen's hall");
    }

    void Kept(AboveBox b)
    {
        float reach = b.size.magnitude * 0.5f + Body;
        for (int j = Mathf.FloorToInt((b.centre.z - reach) / Bucket); j <= Mathf.FloorToInt((b.centre.z + reach) / Bucket); j++)
            for (int i = Mathf.FloorToInt((b.centre.x - reach) / Bucket); i <= Mathf.FloorToInt((b.centre.x + reach) / Bucket); i++)
            {
                if (!near.TryGetValue((i, j), out var list)) near[(i, j)] = list = new List<AboveBox>();
                list.Add(b);
            }
    }

    void Begun((Vector2 at, float round) stem)
    {
        for (float a = 0f; a < Mathf.PI * 2f; a += 0.05f)
        {
            var p = stem.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * stem.round;
            if (!streets.Came(p)) continue;
            int x = Mathf.RoundToInt(p.x / Cell), z = Mathf.RoundToInt(p.y / Cell);
            Into(x, z, level.before[new Vector2(x * Cell, z * Cell)]);
        }
    }

    bool Ground(Vector2 p) => stairs.Exists(s => (s.at - p).magnitude < s.round + 3f);

    bool Fits(List<AboveBox> by, float x, float z, float y)
    {
        if (by == null) return true;
        foreach (var b in by)
            if (b.Between(y + StepUp, y + Tall) && b.Through(x, z, Body, out float low, out float high) && high > y + StepUp && low < y + Tall) return false;
        return true;
    }

    void Spread((int x, int z, float y) from)
    {
        foreach (var (dx, dz) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
        {
            int x = from.x + dx, z = from.z + dz;
            float px = x * Cell, pz = z * Cell;
            var p = new Vector2(px, pz);
            near.TryGetValue((Mathf.FloorToInt(px / Bucket), Mathf.FloorToInt(pz / Bucket)), out var by);
            float ground = level.before[p], top = ground <= from.y + StepUp ? ground : float.MinValue;
            if (by != null)
                foreach (var b in by)
                    if (b.Between(top, from.y + StepUp) && b.Through(px, pz, FootLow, out _, out float high, out float flat) && flat > Stands && high <= from.y + StepUp && high > top) top = high;
            if (top == float.MinValue || !Fits(by, px, pz, Mathf.Max(top, from.y - StepUp))) continue;
            if (from.y - top > Falls) falls.Add((new Vector3(px, from.y, pz), from.y - top));
            if (from.y - top > StepUp || !Fits(by, px, pz, top)) continue;
            if (top <= ground + 0.02f && !Ground(p)) continue;
            Into(x, z, top);
        }
    }

    void Into(int x, int z, float y)
    {
        if (!stood.TryGetValue((x, z), out var ys)) stood[(x, z)] = ys = new List<float>(2);
        foreach (float o in ys)
            if (Mathf.Abs(o - y) < Layer) return;
        ys.Add(y);
        open.Enqueue((x, z, y));
    }

    bool Came(Vector3 at, float within, float off)
    {
        int n = Mathf.CeilToInt(within / Cell), cx = Mathf.RoundToInt(at.x / Cell), cz = Mathf.RoundToInt(at.z / Cell);
        for (int k = 0; k < (2 * n + 1) * (2 * n + 1); k++)
            if (stood.TryGetValue((cx + k % (2 * n + 1) - n, cz + k / (2 * n + 1) - n), out var ys) && ys.Exists(y => Mathf.Abs(y - at.y) < off)) return true;
        return false;
    }
}
