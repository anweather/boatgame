// A river's water as one sheet (#1756): on the same half-metre squares as its bed is cut (coarser over a lake's middle), at the water's level, each corner told how deep it is there, which way and how quick it runs, how far it falls and how still it stands, how much foam lies behind a stone there and how much comes down from the quick water above; past its edge, where the shore is gentle, the same sheet lies on the ground for the wet the water leaves; where it drops too far for a sheet to lie it is a fall of its own, leaving the lip on a thrown thing's arc. Drawn by Boat/River Water; in pieces, so that what is out of sight is left out.
using System.Collections.Generic;
using UnityEngine;

public sealed class RiverWater
{
    public const float Fine = 0.5f, Square = 48f, Drop = 1.1f, SeaLeast = -0.45f, WetTo = 0.36f, Over = 0.035f, LeeTo = 5.5f, FrothTo = 14f, Wets = 20f, Steepest = 3.4f, FallsReach = 3.5f, Gone = -0.02f, LowEnd = 0.7f;
    public const int LakeEvery = 4;

    public sealed class Piece
    {
        public readonly List<Vector3> at = new();
        public readonly List<Vector4> run = new(), more = new(), way = new(), pool = new();
        public readonly List<int> tris = new();
        public bool falls;
    }

    public readonly List<Vector2> squares;
    readonly RiverLand land;
    readonly Dictionary<long, List<RiverLies>> standing = new();
    readonly float[][] froth;

    public RiverWater(RiverLand land, List<RiverLies> stones)
    {
        this.land = land;
        foreach (var s in stones)
        {
            if (s.at.y + s.size.y * 0.42f < s.level || s.size.x < 0.28f || s.at.y - s.size.y * 0.5f > s.level) continue;
            long key = KeyOf(s.at.x, s.at.z);
            if (!standing.TryGetValue(key, out var here)) standing[key] = here = new List<RiverLies>();
            here.Add(s);
        }
        froth = land.courses.ConvertAll(Frothing).ToArray();
        squares = Wetted();
    }

    List<Vector2> Wetted()
    {
        var wet = new SortedSet<(int j, int i)>();
        void Round(Vector2 low, Vector2 high)
        {
            for (int j = Mathf.FloorToInt(low.y / Square); j <= Mathf.FloorToInt(high.y / Square); j++)
                for (int i = Mathf.FloorToInt(low.x / Square); i <= Mathf.FloorToInt(high.x / Square); i++) wet.Add((j, i));
        }
        foreach (var course in land.courses)
            for (int k = 0; k < course.steps.Length; k += 6) Round(course.steps[k].at - Vector2.one * Wets, course.steps[k].at + Vector2.one * Wets);
        foreach (var still in land.stills) Round(still.at - still.half - Vector2.one * Wets, still.at + still.half + Vector2.one * Wets);
        var corners = new List<Vector2>();
        foreach (var (j, i) in wet) corners.Add(new Vector2(i, j) * Square);
        return corners;
    }

    public static List<Piece> Whole(RiverLand land, List<RiverLies> stones)
    {
        var water = new RiverWater(land, stones);
        var made = new Piece[water.squares.Count];
        LowWork.For(0, made.Length, k => made[k] = water.Laid(water.squares[k]));
        var pieces = new List<Piece>();
        foreach (var piece in made)
            if (piece.tris.Count > 0) pieces.Add(piece);
        foreach (var fall in land.EveryFall) pieces.Add(water.Falling(fall));
        return pieces;
    }

    static long KeyOf(float x, float z) => ((long)Mathf.FloorToInt(x / LeeTo) << 32) ^ (uint)Mathf.FloorToInt(z / LeeTo);

    static float[] Frothing(RiverCourse course)
    {
        var to = new float[course.steps.Length];
        float held = 0f, keeps = 1f - RiverCourse.Every / FrothTo;
        for (int k = 0; k < to.Length; k++)
        {
            var s = course.steps[k];
            held = Mathf.Max(held * keeps, Mathf.Clamp01(s.quick * 1.6f - 0.25f));
            if (course.falls.Exists(f => k > f.lip && k < f.lip + 6)) held = 1f;
            to[k] = held;
        }
        return to;
    }

    float Froth(in RiverHere h)
    {
        if (h.along <= 0f) return 0f;
        int course = (int)(h.along / 977f), k = Mathf.RoundToInt((h.along - course * 977f) / RiverCourse.Every);
        return course < froth.Length && k < froth[course].Length ? froth[course][k] : 0f;
    }

    bool ByAFall(Vector2 p)
    {
        foreach (var course in land.courses)
            foreach (var fall in course.falls)
                if ((fall.at - p).sqrMagnitude < (FallsReach + fall.half) * (FallsReach + fall.half)) return true;
        return false;
    }

    static float WetReach(in RiverHere h) => 2.9f + RiverGround.SandBeyond * h.sand;

    float Lee(Vector2 p, in RiverHere h)
    {
        if (h.quick < 0.04f || h.way == Vector2.zero) return 0f;
        float most = 0f;
        for (int n = 0; n < 9; n++)
        {
            if (!standing.TryGetValue(KeyOf(p.x + (n % 3 - 1) * LeeTo, p.y + (n / 3 - 1) * LeeTo), out var near)) continue;
            foreach (var s in near)
            {
                var off = new Vector2(p.x - s.at.x, p.y - s.at.z);
                float ahead = Vector2.Dot(off, h.way), r = s.size.x * 0.5f, aside = Mathf.Abs(off.x * h.way.y - off.y * h.way.x);
                if (ahead < -r || ahead > LeeTo) continue;
                float past = Mathf.Max(ahead - r, 0f), wide = r * 1.15f + 0.2f + 0.07f * past;
                most = Mathf.Max(most, Mathf.Clamp01(1.25f - aside / wide) * Mathf.Clamp01(1f - past / LeeTo) * Mathf.Clamp01(r * 2.2f));
            }
        }
        return most * Mathf.Clamp01(h.quick * 3f);
    }

    sealed class SquareLaid
    {
        public const int Side = (int)(Square / Fine), Row = Side + 3;
        public readonly Piece piece;
        readonly bool under;
        readonly RiverWater water;
        readonly RiverLand land;
        readonly Vector2 from;
        readonly RiverHere[] here = new RiverHere[Row * Row];
        readonly bool[] asked = new bool[Row * Row];
        readonly Dictionary<int, int> index = new();

        public SquareLaid(RiverWater water, Vector2 from, Piece piece = null) => (this.water, land, this.from, this.piece, under) = (water, water.land, from, piece ?? new Piece(), piece != null);

        RiverHere At(int i, int j)
        {
            int k = (j + 1) * Row + i + 1;
            if (!asked[k]) (here[k], asked[k]) = (under ? land.great.Beneath(from + new Vector2(i, j) * Fine, land) : land.At(from + new Vector2(i, j) * Fine), true);
            return here[k];
        }

        int Corner(int i, int j)
        {
            int k = j * Row + i;
            if (index.TryGetValue(k, out int known)) return known;
            var h = At(i, j);
            var p = from + new Vector2(i, j) * Fine;
            bool ends = (h.level <= h.ground || h.sand > 0.05f || h.level < LowEnd && !water.ByAFall(p)) && !(Wet(i - 1, j - 1) && Wet(i, j - 1) && Wet(i - 1, j) && Wet(i, j));
            float level = h.level > -100f ? h.level : land.LevelBeside(p);
            bool laps = land.great != null && land.great.Laps(p, out _, out float beyond) && (under || beyond >= 0f);
            ends &= !laps;
            float over = laps ? -1f : h.ground - level;
            piece.at.Add(new Vector3(p.x, over > -Over && over < WetTo + 0.14f ? h.ground + Over : level, p.y));
            piece.run.Add(new Vector4(h.aside, h.along, Mathf.Clamp01(h.quick), h.still));
            piece.way.Add(new Vector4(h.way.x, h.way.y, ends ? 1f : h.level > h.ground ? water.Lee(p, h) : RiverNoise.Ease(WetReach(h) * 0.5f, WetReach(h) - 1.4f, h.beyond), water.Froth(h)));
            piece.more.Add(new Vector4(laps ? Mathf.Max(level - h.ground, 0.06f) : ends ? Mathf.Min(level - h.ground, Gone) : level - h.ground, h.coarse, h.sand, IslandWorld.Current.TornFalls ? TornFall.Boils(land.Churned(p)) : land.Churned(p)));
            if (IslandWorld.Current.TornFalls) piece.pool.Add(TornFall.PoolAt(land, p));
            return index[k] = piece.at.Count - 1;
        }

        bool Wet(int i, int j)
        {
            float deepest = -10f, least = float.MaxValue, most = float.MinValue;
            for (int c = 0; c < 4; c++)
            {
                var h = At(i + c % 2, j + c / 2);
                if (h.level < -100f) return false;
                deepest = Mathf.Max(deepest, h.level - h.ground);
                (least, most) = (Mathf.Min(least, h.level), Mathf.Max(most, h.level));
            }
            if (IslandWorld.Current.TornFalls && TornFall.PastTheLip(land, from + new Vector2(i + 0.5f, j + 0.5f) * Fine, least, most, deepest)) return false;
            if (deepest <= -0.02f) return deepest > -WetTo && most - least < 0.3f && most > SeaLeast && Gentle(i, j);
            return most - least < (land.walled && !water.ByAFall(from + new Vector2(i + 0.5f, j + 0.5f) * Fine) ? Steepest : Drop) && most > SeaLeast;
        }

        bool Under(int i, int j) => land.great.Laps(from + new Vector2(i, j) * Fine, out _, out float beyond) && beyond < 0f;

        bool AllUnder(int i, int j)
        {
            bool any = false;
            for (int c = 0; c < 4; c++)
            {
                if (At(i + c % 2, j + c / 2).level != land.great.fall.foot) return false;
                any |= Under(i + c % 2, j + c / 2);
            }
            return any;
        }

        public void UnderTheBed()
        {
            for (int j = 0; j < Side; j++)
                for (int i = 0; i < Side; i++)
                    if (AllUnder(i, j)) Lay(i, j, 1);
        }

        bool Gentle(int i, int j)
        {
            float low = float.MaxValue, high = float.MinValue;
            for (int c = 0; c < 4; c++)
            {
                var h = At(i + c % 2, j + c / 2);
                if (h.beyond > WetReach(h)) return false;
                float g = h.ground;
                (low, high) = (Mathf.Min(low, g), Mathf.Max(high, g));
            }
            return high - low < 0.2f;
        }

        void Lay(int i, int j, int every)
        {
            int a = Corner(i, j), b = Corner(i + every, j), c = Corner(i, j + every), d = Corner(i + every, j + every);
            bool level = Mathf.Abs(At(i, j).ground - At(i + every, j + every).ground) < Mathf.Abs(At(i + every, j).ground - At(i, j + every).ground);
            piece.tris.AddRange(level ? new[] { a, c, d, a, d, b } : new[] { a, c, b, b, c, d });
        }

        bool Churns(int i, int j, int every)
        {
            for (int c = 0; c < 9; c++)
                if (land.Churned(from + new Vector2(i - every + every * 1.5f * (c % 3), j - every + every * 1.5f * (c / 3)) * Fine) > 0f) return true;
            return false;
        }

        public void Block(int i, int j)
        {
            const int E = LakeEvery;
            if (!Churns(i, j, E) && Deep(At(i, j)) && Deep(At(i + E, j)) && Deep(At(i, j + E)) && Deep(At(i + E, j + E)))
            {
                Lay(i, j, E);
                return;
            }
            if (!land.WaterNear(from + new Vector2(i + E * 0.5f, j + E * 0.5f) * Fine, RiverGround.SandBeyond + 1f, 5f)) return;
            for (int o = 0; o < E * E; o++)
                if (Wet(i + o % E, j + o / E)) Lay(i + o % E, j + o / E, 1);
        }
    }

    public Piece Laid(Vector2 from)
    {
        var square = new SquareLaid(this, from);
        for (int j = 0; j < SquareLaid.Side; j += LakeEvery)
            for (int i = 0; i < SquareLaid.Side; i += LakeEvery) square.Block(i, j);
        if (land.great != null && land.great.LapsNear(from, SquareLaid.Side * Fine)) new SquareLaid(this, from, square.piece).UnderTheBed();
        return square.piece;
    }

    static bool Deep(in RiverHere h) => h.still >= 1f && h.quick < 0.01f && h.level - h.ground > 1.2f;

    static void Quad(Piece piece, int a, int b, int c, int d) => piece.tris.AddRange(new[] { a, c, b, b, c, d });

    public Piece Falling(RiverFall fall)
    {
        if (IslandWorld.Current.TornFalls) return TornFall.Of(fall, land.seed, TornFall.Peat(land.biome));
        const int Rows = 18, Across = 14;
        const float Speed = 1.35f, Gravity = 9.81f;
        var piece = new Piece { falls = true };
        var side = new Vector2(-fall.way.y, fall.way.x);
        float seconds = Mathf.Sqrt(2f * fall.High / Gravity);
        var strike = land.strikes.Find(s => (s.at - fall.at).sqrMagnitude < 0.01f);
        for (int r = 0; r <= Rows; r++)
            for (int a = 0; a <= Across; a++)
            {
                float t = r / (float)Rows, u = a / (float)Across * 2f - 1f, rag = 0.5f * RiverNoise.Along(land.seed + 51, u * 2.7f) + 0.25f * RiverNoise.Along(land.seed + 52, u * 7f);
                float time = seconds * t, wide = fall.half * (1.12f - 0.07f * t);
                float up = fall.top + 0.03f - (fall.High + 0.08f) * t * t, before = (Speed + 0.5f * rag) * time + 0.25f * t - 0.25f;
                if (strike.wide > 0f) before = strike.Pushes(u * wide, up, before);
                var p = fall.at + side * (u * wide) + fall.way * before;
                piece.at.Add(new Vector3(p.x, up, p.y));
                piece.run.Add(new Vector4(u * wide, t, 1f, 0f));
                piece.way.Add(new Vector4(fall.way.x, fall.way.y, 0f, 1f));
                piece.more.Add(new Vector4((u + 1f) * wide, t * fall.High, Mathf.Clamp01((1f - Mathf.Abs(u)) * 4f), 0.5f + 0.5f * rag));
            }
        for (int r = 0; r < Rows; r++)
            for (int a = 0; a < Across; a++)
            {
                int k = r * (Across + 1) + a;
                Quad(piece, k, k + 1, k + Across + 1, k + Across + 2);
            }
        return piece;
    }
}
