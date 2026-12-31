// What stood as a basalt column, as one broken mass (676), and the numbers a great outcrop shares with it (its own shape is CragBlocks', 684): leaning blocks of very unlike size, cut by the same two joints and one tilted bed, their tops snapped off aslant and stepping down to one side. How they are broken is the loose rock's own four ways (RockForm) at a greater size: worn into rounded backs, parted by one leaning cleft, lying in tilted beds, or crumbled into steps. No joint stands plumb and none is parallel to another block's, so no two sides mirror each other and no mass is a row of pipes.
using System.Collections.Generic;
using UnityEngine;

public static class RockCrag
{
    public const float GreatFrom = 4.7f, StandsMost = 1.75f, FootWider = 1.55f, UndercutMost = -0.12f, LeansInMost = 0.4f, Bluntest = 0.1f, CornerOut = 1.2f, CornerLeft = 0.36f, Blunt = 0.16f, OutcropStands = 0.86f, SoilRound = 0.07f, SoilAbove = 1.6f, LedgeFrom = 0.62f, LedgeWhole = 0.86f, LedgeMoss = 0.75f;
    public const int GreatBudget = 124, StandingBudget = 44, StandingBulges = 33;

    readonly struct Way
    {
        public readonly float lean, dip, chips, step, tall;

        public Way(float lean, float dip, float chips, float step, float tall)
        {
            this.lean = lean;
            this.dip = dip;
            this.chips = chips;
            this.step = step;
            this.tall = tall;
        }
    }

    static Way Of(RockShape shape) => shape switch
    {
        RockShape.Split => new Way(0.32f, 0.34f, 1.05f, 0.62f, 1f),
        RockShape.Slabs => new Way(0.3f, 0.52f, 0.7f, 0.7f, 0.86f),
        RockShape.Crumbled => new Way(0.34f, 0.24f, 0.85f, 0.56f, 0.96f),
        _ => new Way(0.5f, 0.2f, 1.35f, 0.68f, 0.92f),
    };

    public static bool Is(IslandRocks.Kind kind, Vector3 size) => kind == IslandRocks.Kind.Column || kind == IslandRocks.Kind.Outcrop && size.x >= GreatFrom;

    public static Vector3 Drawn(IslandRocks.Kind kind, Vector3 size) => kind == IslandRocks.Kind.Column ? new Vector3(size.x * FootWider, Mathf.Min(size.y, size.x * StandsMost), size.z * FootWider) : new Vector3(size.x, size.y * OutcropStands, size.z);

    public static int Before(IslandRocks.Kind kind) => kind switch
    {
        IslandRocks.Kind.Outcrop => 70,
        IslandRocks.Kind.Boulder => 64,
        IslandRocks.Kind.Block => 20,
        _ => 36,
    };

    public static float LichenIn(Vector3 at) => Mathf.Lerp(0.2f, 1f, Mathf.Clamp01(0.5f + 0.42f * Mathf.Sin(at.x * 0.9f + 1.7f * Mathf.Sin(at.z * 0.5f)) + 0.38f * Mathf.Sin(at.z * 1.1f + at.y * 0.8f + 2f)));

    public static float MossOnALedge(float place, Vector3 normal) => place * LedgeMoss * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(LedgeFrom, LedgeWhole, normal.y));

    public const float DarkStone = 0.04f, PaleStone = 0.12f, DarkGives = 1.8f, PaleTakes = 0.5f;

    public static Vector4 Toned(Vector4 stone, float tone)
    {
        float by = tone * Mathf.Lerp(DarkGives, PaleTakes, Mathf.InverseLerp(DarkStone, PaleStone, 0.3f * stone.x + 0.59f * stone.y + 0.11f * stone.z));
        return new Vector4(stone.x * by, stone.y * by, stone.z * by, stone.w);
    }

    public static float MossTold(float place, float told) => told * Mathf.Lerp(0.45f, 1f, place);

    internal static List<HewnFace> Faces(System.Func<float, float, float> R, RockShape shape, float x, float z, float high)
    {
        var way = Of(shape);
        var mass = new Mass(R, way, x, z, high);
        float down = mass.leans + R(-0.5f, 0.5f);
        _ = R(0f, 1f) + R(0f, 1f);
        Vector2 At(float a, float share) => new Vector2(Mathf.Cos(a) * x, Mathf.Sin(a) * z) * share;
        mass.Block(At(down, -0.16f), 0.74f, 0.66f, way.tall, 1);
        mass.Block(At(down, 0.42f), 0.56f, 0.6f, way.tall * way.step * R(0.55f, 0.85f), 0);
        return mass.faces;
    }

    sealed class Mass
    {
        public readonly List<HewnFace> faces = new();
        public readonly float leans;
        readonly System.Func<float, float, float> R;
        readonly float x, z, high, turned, open, chipped;
        readonly Vector2 lean;
        readonly Vector3 bed;
        readonly float[] sides;

        public Mass(System.Func<float, float, float> R, Way way, float x, float z, float high)
        {
            (this.R, this.x, this.z, this.high, chipped) = (R, x, z, high, way.chips);
            turned = R(0f, 6.28f);
            leans = R(0f, 6.28f);
            float dips = leans + R(-0.7f, 0.7f);
            open = R(1.36f, 1.72f);
            lean = new Vector2(Mathf.Cos(leans), Mathf.Sin(leans)) * (way.lean * R(0.7f, 1.15f));
            bed = new Vector3(Mathf.Cos(dips) * way.dip * R(0.7f, 1.2f), 1f, Mathf.Sin(dips) * way.dip * R(0.7f, 1.2f));
            sides = new[] { turned, turned + open, turned + Mathf.PI + R(-0.3f, 0.3f), turned + open + Mathf.PI + R(-0.3f, 0.3f) };
        }

        float Far(Vector2 to) => Mathf.Sqrt(x * x * to.x * to.x + z * z * to.y * to.y);

        public void Block(Vector2 middle, float wide, float deep, float top, int chips)
        {
            var cut = new HewnStone(x * 4f, z * 4f, 0f, high * 1.6f);
            var walls = new (Vector3 way, float off)[sides.Length];
            for (int k = 0; k < sides.Length; k++)
            {
                float a = sides[k] + R(-0.17f, 0.17f);
                var to = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var side = new Vector3(to.x, Mathf.Clamp(R(0.02f, 0.2f) - Vector2.Dot(to, lean), UndercutMost, LeansInMost), to.y);
                walls[k] = (side.normalized, Along(side, Vector2.Dot(to, middle) + Far(to) * (k % 2 == 0 ? wide : deep) * R(0.84f, 1.08f)));
                cut.By(walls[k].way, walls[k].off);
            }
            var lid = new Vector3(bed.x + R(-0.12f, 0.12f), 1f, bed.z + R(-0.12f, 0.12f));
            float over = Along(lid, lid.x * middle.x + lid.z * middle.y + high * top);
            lid = lid.normalized;
            cut.By(lid, over);
            foreach (var (to, off) in walls)
                if (Vector3.Dot(to, lid) < Bluntest)
                {
                    float both = (to + lid).magnitude;
                    cut.By(to + lid, (off + over) / both - Blunt * Mathf.Min(x, high) * R(0.7f, 1.3f));
                }
            for (int k = 0; k < chips; k++)
            {
                float a = turned + open * 0.5f + (k * 2.3f + R(-0.6f, 0.6f)), up = chipped * R(0.7f, 1.3f);
                var to = new Vector3(Mathf.Cos(a), up, Mathf.Sin(a));
                float reach = Far(new Vector2(to.x, to.z)) * (wide + deep) * 0.5f;
                cut.By(to, Along(to, to.x * middle.x + to.z * middle.y + Mathf.Max(reach * R(0.5f, 0.75f) + up * high * top * R(0.6f, 0.74f), reach * CornerOut + up * high * top * CornerLeft)));
            }
            faces.AddRange(cut.faces.FindAll(f => !f.rim.TrueForAll(p => p.y <= 1e-3f)));
        }
    }

    static float Along(Vector3 way, float off) => off / way.magnitude;
}
