// A river's water as one sheet (#1756): on the same half-metre squares as its bed is cut (coarser over a lake's middle), at the water's level, each corner told how deep it is there, which way and how quick it runs, how far it falls and how still it stands; where it drops too far for a sheet to lie it is a fall of its own, leaving the lip on a thrown thing's arc. Drawn by Boat/River Water; in pieces, so that what is out of sight is left out.
using System.Collections.Generic;
using UnityEngine;

public sealed class RiverWater
{
    public const float Fine = 0.5f, Square = 48f, Under = 0.35f, Drop = 1.1f, SeaMost = 0.02f;
    public const int LakeEvery = 4;

    public sealed class Piece
    {
        public readonly List<Vector3> at = new();
        public readonly List<Vector4> run = new(), more = new();
        public readonly List<Vector2> way = new();
        public readonly List<int> tris = new();
        public bool falls;
    }

    public readonly List<Piece> pieces = new();
    readonly RiverLand land;

    public RiverWater(RiverLand land)
    {
        this.land = land;
        int i0 = Mathf.FloorToInt((land.low.x - 6f) / Square), i1 = Mathf.FloorToInt((land.high.x + 6f) / Square), j0 = Mathf.FloorToInt((land.low.y - 6f) / Square), j1 = Mathf.FloorToInt((land.high.y + 6f) / Square), wide = i1 - i0 + 1;
        var made = new Piece[wide * (j1 - j0 + 1)];
        GridRows.Each(made.Length, k => made[k] = Laid(new Vector2((i0 + k % wide) * Square, (j0 + k / wide) * Square)));
        foreach (var piece in made)
            if (piece.tris.Count > 0) pieces.Add(piece);
        foreach (var course in land.courses)
            foreach (var fall in course.falls) pieces.Add(Falling(fall));
    }

    Piece Laid(Vector2 from)
    {
        const int Side = (int)(Square / Fine), Row = Side + 1;
        var here = new RiverHere[Row * Row];
        var asked = new bool[Row * Row];
        RiverHere At(int i, int j)
        {
            int k = j * Row + i;
            if (!asked[k])
            {
                here[k] = land.At(from + new Vector2(i, j) * Fine);
                asked[k] = true;
            }
            return here[k];
        }
        var piece = new Piece();
        var index = new Dictionary<int, int>();
        int Corner(int i, int j)
        {
            int k = j * Row + i;
            if (index.TryGetValue(k, out int known)) return known;
            var h = At(i, j);
            var p = from + new Vector2(i, j) * Fine;
            float level = h.level > -100f ? h.level : land.LevelBeside(p);
            piece.at.Add(new Vector3(p.x, level, p.y));
            float steep = Mathf.Clamp01(h.quick);
            piece.run.Add(new Vector4(h.aside, h.along, steep, h.still));
            piece.way.Add(h.way);
            piece.more.Add(new Vector4(level - h.ground, h.coarse, h.sand, land.Churned(p)));
            return index[k] = piece.at.Count - 1;
        }
        bool Wet(int i, int j, int every)
        {
            float deepest = -10f, least = float.MaxValue, most = float.MinValue;
            for (int c = 0; c < 4; c++)
            {
                var h = At(i + c % 2 * every, j + c / 2 * every);
                if (h.level < -100f) return false;
                deepest = Mathf.Max(deepest, h.level - h.ground);
                (least, most) = (Mathf.Min(least, h.level), Mathf.Max(most, h.level));
            }
            return deepest > -0.02f && most - least < Drop && most > SeaMost;
        }
        for (int j = 0; j < Side; j += LakeEvery)
            for (int i = 0; i < Side; i += LakeEvery)
            {
                if (Deep(At(i, j)) && Deep(At(i + LakeEvery, j)) && Deep(At(i, j + LakeEvery)) && Deep(At(i + LakeEvery, j + LakeEvery)))
                {
                    Quad(piece, Corner(i, j), Corner(i + LakeEvery, j), Corner(i, j + LakeEvery), Corner(i + LakeEvery, j + LakeEvery));
                    continue;
                }
                if (!land.WaterNear(from + new Vector2(i + LakeEvery * 0.5f, j + LakeEvery * 0.5f) * Fine)) continue;
                for (int b = j; b < j + LakeEvery; b++)
                    for (int a = i; a < i + LakeEvery; a++)
                        if (Wet(a, b, 1)) Quad(piece, Corner(a, b), Corner(a + 1, b), Corner(a, b + 1), Corner(a + 1, b + 1));
            }
        return piece;
    }

    static bool Deep(in RiverHere h) => h.still >= 1f && h.quick < 0.01f && h.level - h.ground > 1.2f;

    static void Quad(Piece piece, int a, int b, int c, int d) => piece.tris.AddRange(new[] { a, c, b, b, c, d });

    Piece Falling(RiverFall fall)
    {
        const int Rows = 18, Across = 14;
        const float Speed = 1.35f, Gravity = 9.81f;
        var piece = new Piece { falls = true };
        var side = new Vector2(-fall.way.y, fall.way.x);
        float seconds = Mathf.Sqrt(2f * fall.High / Gravity);
        for (int r = 0; r <= Rows; r++)
            for (int a = 0; a <= Across; a++)
            {
                float t = r / (float)Rows, u = a / (float)Across * 2f - 1f, rag = 0.5f * RiverNoise.Along(land.seed + 51, u * 2.7f) + 0.25f * RiverNoise.Along(land.seed + 52, u * 7f);
                float time = seconds * t, wide = fall.half * (0.92f - 0.05f * t);
                var p = fall.at - fall.way * 0.25f + side * (u * wide) + fall.way * ((Speed + 0.5f * rag) * time + 0.25f * t);
                piece.at.Add(new Vector3(p.x, fall.top + 0.03f - (fall.High + 0.08f) * t * t, p.y));
                piece.run.Add(new Vector4(u * wide, t, 1f, 0f));
                piece.way.Add(fall.way);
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
