// The faces of a river's cut banks (#1756): where a bend cuts its outer side, what the water has laid bare as a face of its own before the ground: turf hanging over the top, dark mould, loam, a line of stones, sand and old gravel, each column told how high it stands, how far the edge has slumped and where the water is; the roots that hang out of it, the stones that stand out of it and the turf that has fallen before it. Its ends go into the bank. Drawn by RiverBankShape.
using System.Collections.Generic;
using UnityEngine;

public struct RiverBankColumn
{
    public Vector2 at, into;
    public float along, level, high, slump, lined, starts;

    public float Back(float h) => starts + Mathf.Lerp(h / 2.6f, h < 0.5f ? h / 1.5f : h < 0.62f ? Mathf.Lerp(0.33f, 1.9f, (h - 0.5f) / 0.12f) : 1.9f + (h - 0.62f) / 2.4f, slump);
}

public struct RiverRoot
{
    public Vector3 from, to;
    public float thick, level;
    public int salt;
}

public sealed class RiverBanks
{
    public const float Every = 0.4f, Behind = 0.34f, Least = 0.55f, StoneLine = 0.62f, SlumpTells = 0.2f, StepFrom = 0.3f, StepTo = 0.95f;
    public const int FaceSeed = 160;

    public readonly List<List<RiverBankColumn>> faces = new();
    public readonly List<RiverRoot> roots = new();
    public readonly List<RiverLies> stones = new();
    public readonly List<RiverLies> turves = new();
    readonly RiverLand land;

    public RiverBanks(RiverLand land)
    {
        this.land = land;
        for (int c = 0; c < land.courses.Count; c++) Along(c);
        foreach (var face in faces) Dressed(face);
    }

    float U(int a, int b, int what) => RiverNoise.Hash(land.seed + 140 + what, a, b);

    void Along(int c)
    {
        var course = land.courses[c];
        List<RiverBankColumn> open = null;
        float side = 0f;
        for (float along = 0.2f; along < course.Length; along += Every)
        {
            var s = course.At(along);
            float lined = land.Lined(new RiverSpot { course = c, along = along, step = s }), outer = s.bend > 0f ? -1f : 1f;
            if (lined < 0.02f || open != null && outer != side)
            {
                open = null;
                continue;
            }
            var into = new Vector2(-s.way.y, s.way.x) * outer;
            float beyond = 0.35f - 0.6f * land.Torn(c, along), behind = land.Base(s.at + into * (s.half + beyond + 1.2f)) - s.level, high = Mathf.Min(land.Stands(c, along) * 1.04f, behind);
            if (high < Least || StoodOver(s.at + into * (s.half + 0.6f)))
            {
                open = null;
                continue;
            }
            if (open == null) faces.Add(open = new List<RiverBankColumn>());
            side = outer;
            open.Add(new RiverBankColumn { at = s.at + into * s.half, into = into, along = along + c * 53f, level = s.level, high = high, slump = land.Slumped(c, along), lined = lined * RiverNoise.Ease(Least, Least + 0.3f, high), starts = beyond });
        }
    }

    bool StoodOver(Vector2 p)
    {
        foreach (var still in land.stills)
            if (still.Out(p) < 1.5f) return true;
        return false;
    }

    public static Vector3 On(in RiverBankColumn c, float h, float out_)
    {
        var p = c.at + c.into * (c.Back(Mathf.Max(h, 0f)) - out_ + 0.75f * (1f - RiverNoise.Ease(0f, 0.7f, c.lined)));
        return new Vector3(p.x, c.level + h, p.y);
    }

    public static float Hardness(float under, float along, int seed)
    {
        float wavy = under + 0.07f * RiverNoise.Along(seed + 1, along / 1.7f);
        float layer = wavy < 0.2f ? 0.07f : wavy < 0.5f ? 0f : wavy < 0.74f ? 0.05f : wavy < 1.05f ? -0.07f : 0.03f;
        return layer + 0.09f * RiverNoise.At(seed + 2, along / 0.8f, under / 0.45f) + 0.05f * RiverNoise.At(seed + 3, along / 0.33f, under / 0.2f) - 0.12f * RiverNoise.Ease(0.35f, 0.75f, RiverNoise.Along(seed + 4, along / 1.3f));
    }

    void Dressed(List<RiverBankColumn> face)
    {
        for (int k = 0; k < face.Count; k++)
        {
            var c = face[k];
            if (c.lined < 0.55f || k + 1 >= face.Count) continue;
            int salt = Mathf.RoundToInt(c.along * 5f);
            var beside = new Vector3(-c.into.y, 0f, c.into.x);
            float thick = RiverNoise.Along(land.seed + 151, c.along / 4.3f);
            for (int n = 0; n < 5; n++)
            {
                if (U(salt, n, 0) > 0.42f + 0.5f * thick) continue;
                float from = c.high - 0.06f - 0.4f * U(salt, n, 1), u = U(salt, n, 2), long_ = Mathf.Lerp(0.18f, 1.15f, u * u);
                var a = On(c, from, -0.03f) + beside * ((U(salt, n, 3) - 0.5f) * Every);
                float falls = Mathf.Min(long_ * (0.75f + 0.25f * U(salt, n, 4)), from - 0.05f), out_ = 0.06f + 0.24f * U(salt, n, 5) * long_;
                var b = On(c, from - falls, out_) + beside * ((U(salt, n, 6) - 0.5f) * 0.9f * long_);
                var hangs = a - new Vector3(c.into.x, 0f, c.into.y) * (0.05f + out_);
                if ((b.x - hangs.x) * c.into.x + (b.z - hangs.z) * c.into.y > 0f) (b.x, b.z) = (hangs.x + beside.x * 0.1f, hangs.z + beside.z * 0.1f);
                roots.Add(new RiverRoot { from = a, to = b, thick = Mathf.Lerp(0.005f, 0.021f, u * U(salt, n, 7)) + 0.003f, level = c.level, salt = salt * 7 + n });
            }
            if (c.high > StoneLine + 0.25f && U(salt, 0, 8) < 0.8f) Stone(c, c.high - StoneLine + 0.08f * (U(salt, 1, 8) - 0.5f), Mathf.Lerp(0.11f, 0.3f, U(salt, 2, 8) * U(salt, 3, 8)), beside, salt * 3);
            if (U(salt, 0, 9) < 0.55f) Stone(c, 0.05f + 0.35f * U(salt, 1, 9), Mathf.Lerp(0.12f, 0.42f, U(salt, 2, 9) * U(salt, 3, 9)), beside, salt * 3 + 1);
            if (c.slump > 0.45f && U(salt, 0, 10) < 0.34f) Turf(c, salt);
        }
    }

    void Stone(in RiverBankColumn c, float h, float size, Vector3 beside, int salt)
    {
        if (c.slump > SlumpTells && h > StepFrom && h < StepTo) return;
        var at = On(c, h, Hardness(c.high - h, c.along, land.seed + FaceSeed) - 0.12f * size) + beside * ((U(salt, 4, 8) - 0.5f) * Every);
        stones.Add(new RiverLies { at = at, size = new Vector3(size, size * 0.72f, size * 0.85f), turn = U(salt, 5, 8), tip = 0.3f * (U(salt, 6, 8) - 0.5f), level = c.level, salt = 1500000 + salt });
    }

    void Turf(in RiverBankColumn c, int salt)
    {
        float size = Mathf.Lerp(0.5f, 1.25f, U(salt, 1, 10)), off = Mathf.Lerp(-0.25f, 1.5f, U(salt, 2, 10));
        var p = c.at + c.into * (c.starts + off);
        float ground = land.At(p).ground;
        turves.Add(new RiverLies { at = new Vector3(p.x, Mathf.Max(ground, c.level - 0.2f) + size * 0.12f, p.y), size = new Vector3(size, size * 0.5f, size * 0.8f), turn = U(salt, 3, 10), tip = 0.7f * (U(salt, 4, 10) - 0.5f), level = c.level, salt = 1600000 + salt, broken = true });
    }
}
