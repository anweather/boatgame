using System.Collections.Generic;
using UnityEngine;

// What grows and lives on the Valley Island (#1770, -worn-valley), by the rule of -life-first (LivingRule) on the isle's own ground with its river in it: how much of the hill drains through a place, how near the river runs and how high over it the ground lies, how deep the soil, where the wind and the salt come from, and where the herds that drink at the river's low banks keep the meadow open; besides those, where scree ends under a cliff. From it the wood, the thorns, the meadow and the reeds of each place, the tracks the deer tread to the water, the alders and willows on the river's banks and round its lake, a few great old oaks alone, and the ground's own colours.
public sealed class ValleyLife : ILivingGround
{
    public const float Cell = 8f, StreamSees = 110f, ShelterTo = 200f, SaltTo = 380f, RidgeWide = 60f, HollowWide = 22f, OwnBand = 13f, ScreeLong = 34f, CliffFrom = 0.95f, Walks = 520f, DrinksApart = 120f, SteepestTrack = 0.36f, TrackHalf = 0.42f, FootGrows = 0.14f, Groves = 0.5f, Open = 0.17f;
    public const int Seed = 1772, MostDrinks = 7, MostRests = 9, OldOaks = 6;

    public static readonly Vector2 Weather = new Vector2(-80f, 60f).normalized;

    public readonly LandField land, slope, wet, soil, salt, shelter, herds, scree, ridge, toStream, overStream;
    public readonly Grows[] grows;
    public readonly List<Vector2> drinks = new();
    public readonly GrownLand grown;
    readonly RiverGround made;
    readonly IsleFileGround under;
    readonly RiverLand river;
    LandField fromWater;

    public List<LivingStood> Stood => grown.stood;

    public bool Washed => false;

    public ValleyLife(RiverGround made, IsleFileGround under, float half)
    {
        this.under = under;
        this.made = made;
        river = made.land;
        int wide = Mathf.CeilToInt(half * 2f / Cell) + 1;
        var from = new Vector2(-half, -half);
        land = Each(new LandField(wide, Cell, from), c => made.HeightAt(Of(c, wide, from)));
        slope = Each(land.Like(), c => Steep(c));
        toStream = Filled(9999f);
        overStream = Filled(9999f);
        Streams();
        var broad = land.Blurred(RidgeWide);
        var near = land.Blurred(HollowWide);
        ridge = Each(land.Like(), c => Dry(c) ? land.v[c] - broad.v[c] : 0f);
        shelter = Each(land.Like(), Sheltered);
        salt = Salted();
        var gathers = Gathered();
        wet = Each(land.Like(), c => !Dry(c) ? 0f : Mathf.Max(LivingRule.Wet(gathers[c], Cell, slope.v[c], toStream.v[c], overStream.v[c]), Hollow(c, near.v[c]))).Blurred(5f);
        scree = Screes();
        soil = Each(land.Like(), c => Dry(c) ? LivingRule.Soil(slope.v[c], ridge.v[c], 0.16f - 0.2f * scree.v[c], wet.v[c]) : 0f).Blurred(5f);
        Drinks();
        herds = Pressure();
        grows = new Grows[land.v.Length];
        for (int c = 0; c < grows.Length; c++) grows[c] = Best(c);
        Evened();
        var left = new float[grows.Length];
        System.Array.Fill(left, 1f);
        grown = new GrownLand(land, Seed, grows, left, System.Array.ConvertAll(herds.v, GrownLand.Grazes));
        Old();
        Tread();
        Banks();
        Crag();
        LakeSheet.Grow(river, grown.stood);
    }

    static Vector2 Of(int c, int wide, Vector2 from) => from + new Vector2(c % wide, c / wide) * Cell;

    static LandField Each(LandField to, System.Func<int, float> of)
    {
        GridRows.Each(to.wide, j =>
        {
            for (int c = j * to.wide; c < (j + 1) * to.wide; c++) to.v[c] = of(c);
        });
        return to;
    }

    LandField Filled(float with)
    {
        var f = land.Like();
        System.Array.Fill(f.v, with);
        return f;
    }

    bool Dry(int c) => land.v[c] > 0.3f;

    float Steep(int c)
    {
        int i = Mathf.Clamp(c % land.wide, 1, land.wide - 2), k = Mathf.Clamp(c / land.wide, 1, land.wide - 2) * land.wide + i;
        float x = land.v[k + 1] - land.v[k - 1], y = land.v[k + land.wide] - land.v[k - land.wide];
        return Mathf.Sqrt(x * x + y * y) / (2f * Cell);
    }

    void Streams()
    {
        foreach (var course in river.courses)
            for (int k = 0; k < course.steps.Length; k += 8) Wets(course.steps[k].at, Vector2.one * course.steps[k].half, course.steps[k].level);
        foreach (var still in river.stills) Wets(still.at, still.half, still.level);
    }

    void Wets(Vector2 at, Vector2 half, float level)
    {
        float far = StreamSees + Mathf.Max(half.x, half.y);
        int i0 = Mathf.Max(0, (int)((at.x - far - land.from.x) / Cell)), i1 = Mathf.Min(land.wide - 1, (int)((at.x + far - land.from.x) / Cell)), j0 = Mathf.Max(0, (int)((at.y - far - land.from.y) / Cell)), j1 = Mathf.Min(land.wide - 1, (int)((at.y + far - land.from.y) / Cell));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                int c = j * land.wide + i;
                var off = land.At(c) - at;
                float u = off.x / half.x, v = off.y / half.y, r = Mathf.Sqrt(u * u + v * v), d = r <= 1f ? 0f : off.magnitude * (1f - 1f / r);
                if (d < toStream.v[c]) (toStream.v[c], overStream.v[c]) = (d, land.v[c] - level);
            }
    }

    float Sheltered(int c)
    {
        if (!Dry(c)) return 0f;
        var p = land.At(c);
        float most = 0f;
        for (float d = 16f; d <= ShelterTo; d += 16f) most = Mathf.Max(most, (land[p + Weather * d] - land.v[c] - 2f) / d);
        return Mathf.Clamp01(most * 5f);
    }

    LandField Salted()
    {
        var starts = new List<(int, float)>();
        for (int c = 0; c < land.v.Length; c++)
            if (land.v[c] <= 0f) starts.Add((c, 0f));
        var toSea = land.Walked(starts, (a, b, step) => land.v[b] > 0f ? step : float.MaxValue, null, SaltTo);
        return Each(land.Like(), c =>
        {
            if (!Dry(c)) return 1f;
            var p = land.At(c);
            float upwind = SaltTo;
            for (float d = 14f; d < SaltTo && upwind == SaltTo; d += 14f)
                if (land[p + Weather * d] <= 0f) upwind = d;
            return LivingRule.Salt(Mathf.Min(toSea.v[c], SaltTo), upwind, shelter.v[c]);
        });
    }

    float[] Gathered()
    {
        var water = Filled(Cell * Cell).v;
        var order = new int[water.Length];
        for (int c = 0; c < order.Length; c++) order[c] = c;
        System.Array.Sort(System.Array.ConvertAll(order, c => -land.v[c]), order);
        foreach (int c in order)
        {
            int i = c % land.wide, j = c / land.wide, to = -1;
            if (!Dry(c) || i == 0 || j == 0 || i == land.wide - 1 || j == land.wide - 1) continue;
            float most = 0f;
            for (int k = 0; k < 9; k++)
            {
                int o = c + (k / 3 - 1) * land.wide + k % 3 - 1;
                float falls = (land.v[c] - land.v[o]) * ((k & 1) == 1 ? 1f : 0.70710678f);
                if (falls > most) (most, to) = (falls, o);
            }
            if (to >= 0) water[to] += water[c];
        }
        return water;
    }

    float Hollow(int c, float round) => slope.v[c] > 0.2f ? 0f : RiverNoise.Ease(0.12f, 0.7f, round - land.v[c]) * RiverNoise.Ease(2.6f, 0.4f, overStream.v[c]) * 0.95f;

    LandField Screes()
    {
        var starts = new List<(int, float)>();
        for (int c = 0; c < land.v.Length; c++)
            if (slope.v[c] > CliffFrom) starts.Add((c, 0f));
        var under = land.Walked(starts, (a, b, step) => land.v[b] < land.v[a] - 0.08f * step ? step : float.MaxValue, null, ScreeLong * 1.4f);
        return Each(land.Like(), c => !Dry(c) || under.v[c] > ScreeLong * 1.3f ? 0f : RiverNoise.Ease(ScreeLong * 1.3f, ScreeLong * 0.3f, under.v[c] + ScreeLong * 0.45f * RiverNoise.At(Seed + 1, land.At(c).x / 27f, land.At(c).y / 27f)));
    }

    float U(int c, int what) => RiverNoise.Hash(Seed + what, c % land.wide, c / land.wide);

    void Drinks()
    {
        var found = new List<(float worth, int c)>();
        for (int c = 0; c < land.v.Length; c++)
            if (toStream.v[c] is > 1f and < 11f && overStream.v[c] is > 0f and < 1.6f && slope.v[c] < 0.17f && land.v[c] > 1.2f) found.Add((1f + soil.v[c] * 0.5f - slope.v[c] * 4f - salt.v[c] + 0.15f * U(c, 11), c));
        found.Sort((a, b) => a.worth != b.worth ? b.worth.CompareTo(a.worth) : a.c.CompareTo(b.c));
        foreach (var (_, c) in found)
            if (drinks.Count < MostDrinks && !drinks.Exists(d => (d - land.At(c)).magnitude < DrinksApart)) drinks.Add(land.At(c));
    }

    float Feet(int a, int b, float step)
    {
        if (land.v[b] < 0.7f) return float.MaxValue;
        float grade = Mathf.Abs(land.v[b] - land.v[a]) / step;
        if (grade > SteepestTrack || slope.v[b] > SteepestTrack * 1.25f) return float.MaxValue;
        return step * (1f + grade * grade * 60f + slope.v[b] * 1.2f + (toStream.v[b] < 1f ? 26f : 0f));
    }

    LandField Pressure()
    {
        fromWater = land.Walked(drinks.ConvertAll(d => (land.CellOf(d), 0f)), Feet, null, Walks);
        return Each(land.Like(), c => fromWater.v[c] == float.MaxValue ? 0f : LivingRule.Grazed(fromWater.v[c], slope.v[c]) * Mathf.Lerp(0.35f, 1.15f, GrownLand.Drift(Seed, land.At(c) + new Vector2(911f, 407f), 75f))).Blurred(12f);
    }

    Grows Best(int c)
    {
        if (!Dry(c)) return Grows.Nothing;
        if (made.GroundAt(land.At(c)) == MadeLook.Beach) return Grows.Strand;
        if (slope.v[c] < LivingRule.ReedSlope * 1.4f && wet.v[c] > LivingRule.ReedWet && overStream.v[c] < 1.1f && salt.v[c] < 0.75f && GrownLand.Drift(Seed + 7, land.At(c), 24f) > 0.52f) return Grows.Reed;
        float foot = FootGrows * RiverNoise.Ease(0.08f, 0.22f, slope.v[c]) * RiverNoise.Ease(0.75f, 0.45f, slope.v[c]) * RiverNoise.Ease(75f, 35f, land.v[c]) + Groves * (GrownLand.Drift(Seed + 9, land.At(c), 48f) - 0.5f) - Open;
        float wood = LivingRule.Wood(soil.v[c], wet.v[c], shelter.v[c], 0.5f + 1.5f * (land.Uphill(land.At(c), 8f).y), salt.v[c], ridge.v[c], GrownLand.Drift(Seed, land.At(c), 75f)) + foot;
        return LivingRule.Best(slope.v[c], soil.v[c], wood, herds.v[c]);
    }

    void Evened()
    {
        var many = new int[8];
        for (int pass = 0; pass < 2; pass++)
        {
            var was = (Grows[])grows.Clone();
            for (int c = land.wide + 1; c < was.Length - land.wide - 1; c++)
            {
                if (was[c] is not (Grows.Meadow or Grows.Scrub or Grows.Wood)) continue;
                System.Array.Clear(many, 0, many.Length);
                for (int k = 0; k < 9; k++) many[(int)was[c + (k / 3 - 1) * land.wide + k % 3 - 1]]++;
                for (var g = Grows.Meadow; g <= Grows.Wood; g++)
                    if (many[(int)g] >= 5) grows[c] = g;
            }
        }
    }

    float Round(int c, Grows of, int reach)
    {
        int found = 0, all = 0, i = c % land.wide, j = c / land.wide;
        for (int y = Mathf.Max(0, j - reach); y <= Mathf.Min(land.wide - 1, j + reach); y++)
            for (int x = Mathf.Max(0, i - reach); x <= Mathf.Min(land.wide - 1, i + reach); x++, all++)
                if (grows[y * land.wide + x] == of) found++;
        return found / (float)all;
    }

    void Old()
    {
        var found = new List<(float worth, int c)>();
        for (int c = 0; c < grows.Length; c++)
            if (grows[c] == Grows.Meadow && soil.v[c] > 0.5f && slope.v[c] < 0.2f && land.v[c] > 3f && toStream.v[c] is > 17f and < 200f && Round(c, Grows.Meadow, 3) > 0.9f) found.Add((soil.v[c] + 0.4f * herds.v[c] + 0.6f * U(c, 21), c));
        found.Sort((a, b) => a.worth != b.worth ? b.worth.CompareTo(a.worth) : a.c.CompareTo(b.c));
        var at = new List<Vector2>();
        foreach (var (_, c) in found)
        {
            var p = land.At(c) + new Vector2(U(c, 22) - 0.5f, U(c, 23) - 0.5f) * Cell;
            if (at.Count >= OldOaks) break;
            if (at.Exists(q => (q - p).magnitude < 75f)) continue;
            at.Add(p);
            Stand(IslandPlant.Oak, p, Mathf.Lerp(1.5f, 2.1f, U(c, 24)), 0.45f, 5.4f, c, 0.2f, true);
        }
    }

    void Stand(IslandPlant kind, Vector2 p, float size, float stem, float crown, int salted, float sunk, bool old = false) => grown.stood.Add(new LivingStood { kind = kind, shape = (byte)(U(salted, 31) * 2.99f), at = p, size = size, high = size * Mathf.Lerp(0.92f, 1.1f, U(salted, 32)), turn = 360f * U(salted, 33), stem = stem * size, crown = crown * size, sunk = sunk, old = old, footed = !old, foot = river.At(p).ground });

    void Tread()
    {
        var trodden = new bool[land.v.Length];
        float Cost(int a, int b, float step)
        {
            float own = Feet(a, b, step);
            return own == float.MaxValue ? own : own * (grows[b] == Grows.Reed ? 4f : grows[b] == Grows.Scrub ? 1.3f : 1f) * (trodden[b] ? 0.4f : 1f);
        }
        var rests = new List<(float worth, int c)>();
        for (int c = 0; c < grows.Length; c++)
            if (grows[c] == Grows.Wood && fromWater.v[c] is > 60f and < Walks && slope.v[c] < 0.3f && Round(c, Grows.Wood, 2) is > 0.35f and < 0.8f) rests.Add((shelter.v[c] + 0.5f * U(c, 41), c));
        rests.Sort((a, b) => a.worth != b.worth ? b.worth.CompareTo(a.worth) : a.c.CompareTo(b.c));
        var taken = new List<Vector2>();
        var ends = new HashSet<int>(drinks.ConvertAll(d => land.CellOf(d)));
        foreach (var (_, c) in rests)
        {
            if (taken.Count >= MostRests) break;
            if (taken.Exists(q => (q - land.At(c)).magnitude < 90f)) continue;
            taken.Add(land.At(c));
            Walk(c, ends, Cost, trodden);
        }
        for (int k = 1; k < drinks.Count; k++) Walk(land.CellOf(drinks[k]), new HashSet<int>(drinks.GetRange(0, k).ConvertAll(d => land.CellOf(d))), Cost, trodden);
    }

    void Walk(int start, HashSet<int> ends, System.Func<int, int, float, float> cost, bool[] trodden)
    {
        var came = new int[land.v.Length];
        int end = -1;
        land.Walked(new[] { (start, 0f) }, cost, came, Walks * 1.6f, c =>
        {
            if (!ends.Contains(c)) return false;
            end = c;
            return true;
        });
        if (end < 0 || end == start) return;
        var cells = new List<int>();
        for (int c = end; c != start; c = came[c]) cells.Add(c);
        cells.Add(start);
        var line = new List<Vector2>();
        for (int k = 0; k < cells.Count; k++)
        {
            bool known = trodden[cells[k]];
            if (toStream.v[cells[k]] >= 1.5f) line.Add(land.At(cells[k]));
            bool wetFeet = toStream.v[cells[k]] < 1.5f;
            if (wetFeet || known && (k + 1 == cells.Count || trodden[cells[k + 1]]) || k + 1 == cells.Count)
            {
                Lay(line);
                line = wetFeet ? new List<Vector2>() : new List<Vector2> { land.At(cells[k]) };
            }
        }
        foreach (int c in cells) trodden[c] = true;
    }

    void Lay(List<Vector2> line)
    {
        if (line.Count < 3) return;
        for (int pass = 0; pass < 3; pass++)
        {
            var next = new List<Vector2> { line[0] };
            for (int k = 1; k < line.Count; k++)
            {
                next.Add(Vector2.Lerp(line[k - 1], line[k], 0.25f));
                next.Add(Vector2.Lerp(line[k - 1], line[k], 0.75f));
            }
            next.Add(line[line.Count - 1]);
            line = next;
        }
        for (int k = 1; k < line.Count - 1; k++) line[k] += 1.3f * new Vector2(RiverNoise.At(Seed + 51, line[k].x / 13f, line[k].y / 13f), RiverNoise.At(Seed + 52, line[k].x / 13f, line[k].y / 13f));
        var track = new GrownTrack { half = TrackHalf };
        foreach (var p in line)
            if (!river.WaterNear(p, 0f, 0.6f) && (track.line.Count == 0 || (track.line[track.line.Count - 1] - p).magnitude > 2.2f)) track.line.Add(p);
        if (track.line.Count > 2) grown.tracks.Add(track);
    }

    void Banks()
    {
        for (int c = 0; c < river.courses.Count; c++)
        {
            var course = river.courses[c];
            float grown = course.steps[course.steps.Length / 2].half;
            for (float along = 5f; along < course.Length - 5f; along += 3.1f)
                for (int side = -1; side <= 1; side += 2)
                {
                    int salted = c * 40009 + (int)(along * 10f) * 2 + (side + 1) / 2;
                    var s = course.At(along);
                    if (s.sand > 0.2f || s.fall > 0.6f) continue;
                    var p = s.at + new Vector2(-s.way.y, s.way.x) * (side * (s.half + Mathf.Lerp(1.8f, grown > 1.4f ? 13f : 7f, U(salted, 61) * U(salted, 62) + 0.15f * U(salted, 63))));
                    float grove = RiverNoise.At(Seed + 5, p.x / 37f, p.y / 37f) + 0.4f * RiverNoise.At(Seed + 6, p.x / 11f, p.y / 11f);
                    if (grove < 0.02f + 0.5f * U(salted, 64)) continue;
                    bool willow = s.quick < 0.35f && U(salted, 65) < 0.22f;
                    Bank(p, willow, salted, 0.35f);
                }
        }
        foreach (var still in river.stills)
            if (still.kind == RiverStill.Kind.Lake)
                for (int k = 0; k < 72; k++)
                {
                    int salted = 900001 + still.seed * 101 + k;
                    float turn = (k + 0.7f * U(salted, 66)) / 72f, wide = 1.02f + 0.16f * U(salted, 67);
                    var p = still.at + new Vector2(RiverNoise.Wave(turn + 0.25f) * still.half.x, RiverNoise.Wave(turn) * still.half.y) * wide;
                    if (RiverNoise.At(Seed + 5, p.x / 37f, p.y / 37f) > -0.05f) Bank(p, U(salted, 68) < 0.5f, salted, 0.3f);
                }
    }

    void Crag()
    {
        var wall = river.walls.Find(w => w.hollowDeep > 1f);
        if (wall == null) return;
        for (int k = 1; k < wall.line.Count; k++)
        {
            Vector2 a = wall.line[k - 1], along = wall.line[k] - a, behind = new Vector2(-along.y, along.x).normalized;
            for (float gone = 0f; gone < along.magnitude; gone += 1.05f)
            {
                int salted = 700001 + k * 997 + (int)(gone * 10f);
                bool stone = U(salted, 71) < 0.5f;
                var p = a + along.normalized * gone + behind * (8.5f + 5f * U(salted, 72));
                float ground = river.At(p).ground, size = stone ? 1.6f + 4.2f * U(salted, 73) * U(salted, 77) : 0.75f + 0.5f * U(salted, 73);
                var kind = stone ? IslandPlant.MossBoulder : U(salted, 74) < 0.55f ? IslandPlant.Ash : U(salted, 74) < 0.85f ? IslandPlant.Hawthorn : IslandPlant.Gorse;
                if (kind == IslandPlant.Ash) size *= 0.55f;
                grown.stood.Add(new LivingStood { kind = kind, shape = (byte)(U(salted, 75) * 1.99f), at = p, size = size, high = size, turn = 360f * U(salted, 76), stem = kind == IslandPlant.Hawthorn ? 0.16f * size : kind == IslandPlant.Ash ? 0.45f * size : 0f, crown = kind == IslandPlant.Hawthorn ? 2f * size : kind == IslandPlant.Ash ? 5.4f * size : 0f, sunk = stone ? 0.12f * size : 0.1f, old = true, footed = true, foot = ground });
            }
        }
    }

    void Bank(Vector2 p, bool willow, int salted, float over)
    {
        var here = river.At(p);
        float up = here.ground - river.LevelBeside(p);
        if (here.bare > 0.2f || here.sand > 0.25f || up < over || up > 3.4f || here.Deep > -0.2f) return;
        if (Mathf.Abs(river.At(p + Vector2.right).ground - river.At(p - Vector2.right).ground) > 1.3f || Mathf.Abs(river.At(p + Vector2.up).ground - river.At(p - Vector2.up).ground) > 1.3f) return;
        foreach (var t in grown.stood)
            if ((t.at - p).sqrMagnitude < (willow || t.kind != IslandPlant.Alder ? 42f : 7.8f)) return;
        if (willow) Stand(IslandPlant.Willow, p, Mathf.Lerp(0.7f, 1.05f, U(salted, 69)), 0.42f, 4.4f, salted, 0.12f);
        else Stand(IslandPlant.Alder, p, Mathf.Lerp(0.6f, 1.05f, U(salted, 69)), 0.24f, 2.6f, salted, 0.12f);
    }

    public LivingHere At(Vector2 p)
    {
        var said = grown.At(p);
        if (!said.any) return said;
        float sand = under.SandIn(p);
        said.bedside = PlantFields.Band(-4f, -1f, 3f, 8f, sand);
        if (sand > -1f && said.grows is Grows.Meadow or Grows.Wood or Grows.Scrub) said.left *= RiverNoise.Ease(0f, -6f, sand);
        said.muddy = wet[p];
        said.stony = scree[p];
        if (river.Grows(p, OwnBand)) (said.grows, said.stony, said.left) = (Grows.Nothing, 0f, 0f);
        return said;
    }

    static readonly Color Straw = new(0.60f, 0.58f, 0.31f), Close = new(0.40f, 0.57f, 0.26f), Lush = new(0.33f, 0.50f, 0.22f), Mould = new(0.35f, 0.35f, 0.21f), Rush = new(0.45f, 0.47f, 0.24f), Thorny = new(0.38f, 0.46f, 0.25f), Rubble = new(0.46f, 0.44f, 0.37f);

    public Color Covered(MadeLook look, Color colour, Vector2 p)
    {
        if (look is not (MadeLook.Low or MadeLook.Mid or MadeLook.High or MadeLook.Field)) return colour;
        var said = grown.At(p);
        if (!said.any) return colour;
        float wide = PlantFields.At(Seed, 1, p, PlantFields.Wide), bed = PlantFields.At(Seed, 3, p, PlantFields.Bed), damp = PlantFields.Step(0.42f, 0.7f, wet[p]);
        colour = said.grows switch
        {
            Grows.Meadow => Color.Lerp(Color.Lerp(colour, Close, 0.7f * said.grazed), Straw, (1f - said.grazed) * 0.75f * PlantFields.Step(0.36f, 0.6f, wide) * PlantFields.Step(0.25f, 0.55f, bed)),
            Grows.Wood => Color.Lerp(colour, Mould, 0.5f + 0.3f * PlantFields.Step(0.35f, 0.6f, bed)),
            Grows.Scrub => Color.Lerp(colour, Thorny, 0.7f),
            Grows.Reed => Color.Lerp(colour, Rush, 0.8f),
            _ => colour,
        };
        colour = Color.Lerp(colour, Lush, 0.6f * damp * (said.grows == Grows.Reed ? 0.3f : 1f));
        return Color.Lerp(colour, Rubble, 0.75f * scree[p] * PlantFields.Step(0.34f, 0.6f, bed));
    }
}
