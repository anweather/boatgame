using System.Collections.Generic;
using UnityEngine;

// What grows and lives on the Valley Island (#1770, -worn-valley), by the rule of -life-first (LivingRule) on the isle's own ground with its river in it: how much of the hill drains through a place, how near the river runs and how high over it the ground lies, how deep the soil, where the wind and the salt come from, and where the herds that drink at the river's low banks keep the meadow open; besides those, where scree ends under a cliff. From it the wood, the thorns, the meadow and the reeds of each place, the tracks the deer tread to the water, the alders and willows on the river's banks and round its lake, a few great old oaks alone, and the ground's own colours.
public sealed partial class ValleyLife : ILivingGround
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
        FallSides();
        InTheCracks();
        LakeGrowth.Grow(river, grown.stood);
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

    public float Arm(Vector2 p)
    {
        if (!ValleyIsleDress.InTheValley(p) || land[p] < ValleyFloor.LowFrom) return 0f;
        float lies = RiverNoise.Ease(0.26f, 0.15f, slope[p]) * RiverNoise.Ease(9f, 20f, toStream[p]);
        return lies <= 0f ? 0f : lies * RiverNoise.Ease(ValleyFloor.ArmWide * 0.95f, ValleyFloor.ArmWide * 0.4f, ValleyFloor.Arms(p));
    }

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
            for (int c = land.wide + 1; c < was.Length - land.wide - 1; c++) grows[c] = MostRound(was, c, many);
        }
    }

    Grows MostRound(Grows[] was, int c, int[] many)
    {
        if (was[c] is not (Grows.Meadow or Grows.Scrub or Grows.Wood)) return was[c];
        System.Array.Clear(many, 0, many.Length);
        for (int k = 0; k < 9; k++) many[(int)was[c + (k / 3 - 1) * land.wide + k % 3 - 1]]++;
        for (var g = Grows.Meadow; g <= Grows.Wood; g++)
            if (many[(int)g] >= 5) return g;
        return was[c];
    }

    public LivingHere At(Vector2 p)
    {
        var said = grown.At(p);
        if (!said.any) return said;
        float sand = under.SandIn(p);
        said.bedside = PlantFields.Band(-4f, -1f, 3f, 8f, sand);
        if (sand > -7f && said.grows is (Grows.Meadow or Grows.Wood or Grows.Scrub)) said.left *= RiverNoise.Ease(0f, -6f, sand);
        float arm = Arm(p);
        said.muddy = Mathf.Max(wet[p], 0.72f * arm);
        if (arm > 0.55f && said.grows is (Grows.Meadow or Grows.Scrub)) (said.grows, said.left, said.grazed) = (Grows.Reed, 0.75f, 0f);
        said.stony = scree[p];
        if (river.SandBeside(p) > 0.25f)
        {
            if (said.grows is Grows.Wood or Grows.Reed or Grows.Scrub) said.grows = Grows.Strand;
            if (river.WaterNear(p, RiverGround.SandBeyond, 0f)) said.bedside = 0f;
        }
        if (river.Grows(p, OwnBand)) (said.grows, said.stony, said.left) = (Grows.Nothing, 0f, 0f);
        return said;
    }
}
