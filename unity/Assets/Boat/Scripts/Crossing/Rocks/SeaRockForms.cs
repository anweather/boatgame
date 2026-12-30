using System.Collections.Generic;
using UnityEngine;

// The faces a rock at sea can have (-sea-on-the-way), as bodies of flat-sided stone: each form is a few leaning blocks set together, some with a piece cut out of them, the water's level at 0 and z ahead. The seed draws its height, its lean and every side of it, so no two are the same and yet the form is known by its outline alone. The stone under them is one for a whole sea (SeaStones); how it is broken is SeaRockBody's.
public enum SeaRockForm { LeaningStack, BrokenTooth, Shelf, Arch, BushSlab, Needles, Anvil, Stair, SplitLoaf, Fin, Saddle, Pile, SealRock }

public sealed class SeaRockShape
{
    public const float FlareFrom = -0.4f, FallenRough = 0.12f;
    public readonly List<RockCut[]> stones = new(), cuts = new(), fallen = new();
    public ArchHollow cave;
    public float top, wide, bed = 1.3f, joint = 1.7f, relief = 0.5f, core = 0.55f, flare, flareTo = 2.4f;
    public Vector3 bush;
    public bool bushy;

    public float At(Vector3 p, out Vector3 n)
    {
        float least = float.MaxValue;
        n = Vector3.up;
        foreach (var stone in stones)
        {
            float most = Over(stone, p, out var side);
            if (most < least) (least, n) = (most, side);
        }
        if (flare > 0f)
        {
            float up = Mathf.Clamp01((p.y - FlareFrom) / (flareTo - FlareFrom));
            least -= flare * (1f - up);
            n.y += up > 0f && up < 1f ? flare / (flareTo - FlareFrom) : 0f;
            n = n.normalized;
        }
        foreach (var block in fallen)
        {
            float most = Over(block, p, out var side);
            if (most < least) (least, n) = (most, side);
        }
        foreach (var cut in cuts)
        {
            float inside = -Over(cut, p, out var side);
            if (inside > least) (least, n) = (inside, -side);
        }
        if (cave != null && cave.Inside(p, out var wall) is var hollow && hollow > least) (least, n) = (hollow, wall);
        return least;
    }

    public bool InACut(Vector3 p)
    {
        foreach (var cut in cuts)
            if (Over(cut, p, out _) < 0f) return true;
        return false;
    }

    public float UnderTheTop(Vector3 p)
    {
        float least = float.MaxValue, under = 0f;
        foreach (var stone in stones)
        {
            float most = Over(stone, p, out _);
            if (most >= least) continue;
            (least, under) = (most, float.MaxValue);
            foreach (var c in stone)
                if (c.n.y > 0.5f) under = Mathf.Min(under, -c.Over(p));
        }
        return under;
    }

    public float Rough(Vector3 p)
    {
        foreach (var block in fallen)
            if (Over(block, p, out _) < 0.25f) return FallenRough;
        return Worn(p);
    }

    float Worn(Vector3 p) => cave == null ? 1f : Mathf.Lerp(ArchHollow.Smooth, 1f, Mathf.Clamp01(-cave.Inside(p, out _) / ArchHollow.SmoothFor));

    static float Over(RockCut[] stone, Vector3 p, out Vector3 n)
    {
        float most = float.MinValue;
        n = Vector3.up;
        foreach (var c in stone)
        {
            float over = c.Over(p);
            if (over > most) (most, n) = (over, c.n);
        }
        return most;
    }
}

public static class SeaRockForms
{
    public const int Count = 13;
    public const float Foot = -5.5f, ArchWide = 8.8f, ArchHigh = 7.7f, Flare = 0.62f;

    static readonly (float least, float most)[] highs = { (7.5f, 12f), (4.5f, 7.5f), (0.75f, 1.15f), (11.2f, 13f), (2.4f, 3.6f), (5.5f, 9f), (3.4f, 5f), (4f, 6.5f), (2.4f, 3.8f), (6f, 9.5f), (3.2f, 5.2f), (3.6f, 5.6f), (2.1f, 2.8f) };

    public static (float least, float most) HighOf(SeaRockForm form) => highs[(int)form];

    public static bool Tall(SeaRockForm form) => highs[(int)form].most > 8f;

    sealed class Mason
    {
        public readonly SeaRockShape shape = new();
        readonly int seed;
        int drawn;

        public Mason(int seed) => this.seed = seed;

        public float U() => Seeded.Unit(seed, drawn++, 5750);

        public float Of(float least, float most) => Mathf.Lerp(least, most, U());

        public RockCut[] Block(Vector3 foot, Vector3 head, Vector2 footHalf, Vector2 headHalf, int sides, float turn, Vector3 topWay, float ragged = 0.16f)
        {
            var planes = new List<RockCut> { RockCut.Through(topWay.normalized, head), new(Vector3.down, -foot.y), new(Vector3.up, head.y + 0.55f * (Mathf.Abs(topWay.x) * headHalf.x + Mathf.Abs(topWay.z) * headHalf.y)) };
            for (int i = 0; i < sides; i++)
            {
                float a = turn + (i + ragged * 2f * (U() - 0.5f)) * 2f * Mathf.PI / sides, near = 1f - ragged * U(), far = 1f - ragged * U();
                Vector3 way = new(Mathf.Sin(a), 0f, Mathf.Cos(a)), along = new(way.z, 0f, -way.x);
                Vector3 low = foot + new Vector3(way.x * footHalf.x, 0f, way.z * footHalf.y) * near, high = head + new Vector3(way.x * headHalf.x, 0f, way.z * headHalf.y) * far;
                var n = Vector3.Cross(along, high - low).normalized;
                if (Vector3.Dot(n, way) < 0f) n = -n;
                planes.Add(RockCut.Through(n, low));
            }
            return planes.ToArray();
        }

        public void Stand(Vector3 foot, Vector3 head, Vector2 footHalf, Vector2 headHalf, int sides, Vector3 topWay, float turn = float.NaN, float ragged = 0.16f) =>
            shape.stones.Add(Block(foot, head, footHalf, headHalf, sides, float.IsNaN(turn) ? 6.28f * U() : turn, topWay, ragged));

        public void Cut(Vector3 foot, Vector3 head, Vector2 footHalf, Vector2 headHalf, int sides, Vector3 topWay, float turn, float ragged = 0.1f) => shape.cuts.Add(Block(foot, head, footHalf, headHalf, sides, turn, topWay, ragged));

        public void Fall(int many, float size)
        {
            for (int i = 0; i < many; i++)
            {
                float a = (i + 0.7f * U()) * 6.2831853f / many, half = size * Of(0.55f, 1.15f), off = 0f;
                Vector3 way = new(Mathf.Sin(a), 0f, Mathf.Cos(a));
                while (off < 14f && shape.At(way * off, out _) < 0f) off += 0.1f;
                Vector3 middle = way * (off + 0.25f * half) + Vector3.up * Of(-0.35f, 0.2f) * half;
                var turned = Quaternion.Euler(Of(-28f, 28f), 360f * U(), Of(-28f, 28f));
                var planes = new List<RockCut>();
                foreach (var (side, far) in new[] { (Vector3.right, 1.1f), (Vector3.left, 0.95f), (Vector3.up, 0.72f), (Vector3.down, 0.9f), (Vector3.forward, 0.85f), (Vector3.back, 0.9f), (new Vector3(0.6f, 0.62f, 0.5f), 0.98f) })
                {
                    var n = turned * (side + 0.26f * new Vector3(U() - 0.5f, U() - 0.5f, U() - 0.5f)).normalized;
                    planes.Add(RockCut.Through(n, middle + n * (far * half * Of(0.85f, 1.1f))));
                }
                shape.fallen.Add(planes.ToArray());
            }
        }

        public void Skirt(float x, float z, float turn, float up = -0.3f) => Stand(new Vector3(0f, Foot, 0f), new Vector3(0.3f, up - 0.8f, 0.2f), new Vector2(x * 1.35f, z * 1.35f), new Vector2(x, z), 7, new Vector3(0.07f, 1f, -0.05f), turn, 0.3f);
    }

    public static SeaRockShape Of(SeaRockForm form, int seed)
    {
        var m = new Mason(seed * 13 + (int)form);
        var (least, most) = highs[(int)form];
        float h = m.Of(least, most), side = m.U() < 0.5f ? -1f : 1f;
        var s = m.shape;
        s.top = h;
        Laid(form)(m, s, h, side);
        if (form is SeaRockForm.Shelf or SeaRockForm.SealRock) return s;
        s.flare = Flare;
        s.flareTo = Mathf.Min(2.4f, 0.75f * h);
        if (form == SeaRockForm.Arch) return s;
        for (int k = 0; k < 3 && Lacking(s) is var lacks && lacks > 0f; k++) s.flare += lacks;
        m.Fall(4 + (int)(2.99f * m.U()), Mathf.Lerp(0.8f, 1.15f, Mathf.Clamp01((h - 2f) / 6f)));
        return s;
    }

    static float Lacking(SeaRockShape s)
    {
        const float nearlyAll = 0.95f, felt = 0.62f;
        float broken = 0.25f + 0.3f * s.bed, from = Mathf.Min(1.5f, 0.4f * s.top), lacks = 0f;
        float[] foot = { 99f, 99f, 99f, 99f }, over = new float[4];
        for (float y = 0.1f; y < s.top; y += y < from ? 0.3f : 0.5f)
        {
            var wide = WideAt(s, y);
            for (int k = 0; k < 4; k++)
                if (y < from) foot[k] = Mathf.Min(foot[k], wide[k]);
                else over[k] = Mathf.Max(over[k], wide[k]);
        }
        for (int k = 0; k < 4; k++) lacks = Mathf.Max(lacks, (over[k] * nearlyAll + broken - foot[k]) * 0.5f / felt);
        return lacks;
    }

    static float[] WideAt(SeaRockShape s, float y)
    {
        const int across = 60;
        float half = s.wide * 1.3f + 2f, each = 2f * half / across;
        float[] least = { 99f, 99f, 99f, 99f }, most = { -99f, -99f, -99f, -99f };
        for (int i = 0; i < across * across; i++)
        {
            float x = (i % across + 0.5f) * each - half, z = (i / across + 0.5f) * each - half;
            if (s.At(new Vector3(x, y, z), out _) >= 0f) continue;
            Reach(0, x);
            Reach(1, z);
            Reach(2, 0.7071f * (x + z));
            Reach(3, 0.7071f * (x - z));
        }
        void Reach(int k, float at) => (least[k], most[k]) = (Mathf.Min(least[k], at), Mathf.Max(most[k], at));
        for (int k = 0; k < 4; k++) most[k] = Mathf.Max(0f, most[k] - least[k]);
        return most;
    }

    static System.Action<Mason, SeaRockShape, float, float> Laid(SeaRockForm form) => form switch
    {
        SeaRockForm.LeaningStack => LeaningStack,
        SeaRockForm.BrokenTooth => BrokenTooth,
        SeaRockForm.Shelf => Shelf,
        SeaRockForm.Arch => Arch,
        SeaRockForm.BushSlab => BushSlab,
        SeaRockForm.Needles => Needles,
        SeaRockForm.Anvil => Anvil,
        SeaRockForm.Stair => Stair,
        SeaRockForm.SplitLoaf => SplitLoaf,
        SeaRockForm.Fin => Fin,
        SeaRockForm.Saddle => Saddle,
        SeaRockForm.SealRock => SealRock,
        _ => Pile,
    };

    static void LeaningStack(Mason m, SeaRockShape s, float h, float side)
    {
        float w = h * 0.2f, lean = side * h * m.Of(0.2f, 0.27f);
        s.wide = h * 0.42f;
        m.Skirt(w * 1.9f, w * 1.7f, 0f, -0.1f);
        m.Stand(new Vector3(0f, Foot, 0f), new Vector3(lean * 0.4f, h * 0.6f, 0f), new Vector2(w * 1.95f, w * 1.8f), new Vector2(w * 0.68f, w * 0.78f), 6, new Vector3(-side * 0.2f, 1f, 0f));
        m.Stand(new Vector3(lean * 0.35f, h * 0.5f, 0f), new Vector3(lean * 1.5f, h, m.Of(-0.4f, 0.4f)), new Vector2(w * 0.7f, w * 0.75f), new Vector2(w * 1.15f, w * 0.95f), 5, new Vector3(-side * 0.5f, 1f, 0.12f));
        (s.bed, s.joint, s.relief, s.core) = (1.5f, 1.8f, 0.55f, 0.42f);
    }

    static void BrokenTooth(Mason m, SeaRockShape s, float h, float side)
    {
        float w = h * 0.36f;
        s.wide = h * 0.7f;
        m.Skirt(w * 1.6f, w * 1.5f, 0f);
        m.Stand(new Vector3(0f, Foot, 0f), new Vector3(side * w * 0.35f, h, 0f), new Vector2(w * 1.42f, w * 1.26f), new Vector2(w * 0.3f, w * 0.42f), 6, new Vector3(-side * 1.1f, 1f, 0.2f));
        m.Stand(new Vector3(-side * w * 0.8f, Foot, w * 0.2f), new Vector3(-side * w * 0.95f, h * 0.48f, w * 0.2f), new Vector2(w * 0.9f, w * 0.95f), new Vector2(w * 0.42f, w * 0.6f), 5, new Vector3(-side * 0.5f, 1f, -0.3f));
        (s.bed, s.joint, s.relief) = (1.2f, 1.5f, 0.5f);
    }

    static void Shelf(Mason m, SeaRockShape s, float h, float side)
    {
        float x = m.Of(5.5f, 8f), z = m.Of(3.6f, 5f);
        s.wide = x;
        m.Stand(new Vector3(0f, Foot, 0f), new Vector3(0f, h * 0.62f, 0f), new Vector2(x * 1.15f, z * 1.2f), new Vector2(x, z), 8, new Vector3(side * 0.05f, 1f, 0.02f), ragged: 0.3f);
        m.Stand(new Vector3(side * x * 0.42f, Foot, z * 0.1f), new Vector3(side * x * 0.46f, h, z * 0.1f), new Vector2(x * 0.5f, z * 0.75f), new Vector2(x * 0.36f, z * 0.6f), 6, new Vector3(-side * 0.05f, 1f, 0.04f), ragged: 0.26f);
        m.Stand(new Vector3(-side * x * 0.86f, Foot, -z * 0.3f), new Vector3(-side * x * 0.86f, h * 1.5f, -z * 0.3f), new Vector2(2.4f, 1.9f), new Vector2(0.55f, 0.4f), 5, new Vector3(side * 0.6f, 1f, 0.3f));
        s.top = h * 1.5f;
        (s.bed, s.joint, s.relief) = (0.45f, 1.9f, 0.16f);
    }

    static void Arch(Mason m, SeaRockShape s, float h, float side)
    {
        float deep = m.Of(3.9f, 4.7f), heavy = m.Of(4.6f, 5.6f), light = m.Of(3.3f, 3.9f), half = ArchWide * 0.5f, middle = side * (heavy - light) * 0.5f, wide = half + (heavy + light) * 0.5f;
        s.wide = half + heavy + 3.2f;
        m.Stand(new Vector3(middle, Foot, 0f), new Vector3(middle + side * 0.7f, h * 0.9f, 0f), new Vector2(wide * 1.14f, deep * 1.35f), new Vector2(wide * 0.8f, deep * 0.72f), 8, new Vector3(-side * 0.2f, 1f, 0.09f), 0.39f, 0.12f);
        m.Stand(new Vector3(side * (half + heavy * 0.75f), Foot, 0.3f), new Vector3(side * (half + heavy * 0.36f), h, 0.2f), new Vector2(heavy * 1.05f, deep * 1.6f), new Vector2(heavy * 0.56f, deep * 0.66f), 7, new Vector3(side * 0.42f, 1f, -0.16f), 0.3f, 0.2f);
        m.Stand(new Vector3(side * (half + heavy * 1.1f), Foot, -0.8f), new Vector3(side * (half + heavy * 1.02f), h * m.Of(0.4f, 0.52f), -0.6f), new Vector2(heavy * 0.8f, deep * 1.2f), new Vector2(heavy * 0.36f, deep * 0.6f), 6, new Vector3(side * 0.7f, 1f, 0.2f), 0.7f, 0.22f);
        m.Stand(new Vector3(-side * (half + light * 0.85f), Foot, 0.5f), new Vector3(-side * (half + light * 0.7f), h * m.Of(0.16f, 0.24f), 0.4f), new Vector2(light * 0.9f, deep * 1.3f), new Vector2(light * 0.6f, deep * 0.8f), 6, new Vector3(-side * 0.55f, 1f, -0.2f), 0.2f, 0.25f);
        s.cave = new ArchHollow(half, ArchHigh, side * 0.35f);
        (s.bed, s.joint, s.relief, s.core) = (1.7f, 2.7f, 0.42f, 0.6f);
    }

    static void BushSlab(Mason m, SeaRockShape s, float h, float side)
    {
        float x = h * 1.35f, z = h * 0.95f;
        s.wide = x * 1.25f;
        m.Skirt(x * 1.1f, z * 1.15f, 0f);
        m.Stand(new Vector3(0f, Foot, 0f), new Vector3(side * x * 0.2f, h * 0.8f, 0f), new Vector2(x * 1.1f, z * 1.1f), new Vector2(x * 0.9f, z * 0.8f), 7, new Vector3(-side * 0.3f, 1f, 0.06f));
        (s.bed, s.joint, s.relief) = (0.8f, 2.3f, 0.36f);
        s.bushy = true;
        s.bush = new Vector3(-side * x * 0.12f, h * 0.72f, 0f);
    }

    static void Needles(Mason m, SeaRockShape s, float h, float side)
    {
        float w = h * 0.18f, apart = h * m.Of(0.26f, 0.34f);
        s.wide = apart + w * 2f;
        m.Skirt(apart + w * 1.6f, w * 2.4f, 0f, -0.05f);
        m.Stand(new Vector3(side * apart * 0.7f, Foot, 0f), new Vector3(side * apart * 0.62f, h, 0.2f), new Vector2(w * 1.9f, w * 1.7f), new Vector2(w * 0.4f, w * 0.5f), 5, new Vector3(side * 0.9f, 1f, 0f));
        m.Stand(new Vector3(-side * apart * 0.75f, Foot, 0.5f), new Vector3(-side * apart * 0.98f, h * m.Of(0.6f, 0.72f), 0.4f), new Vector2(w * 1.65f, w * 1.6f), new Vector2(w * 0.4f, w * 0.46f), 5, new Vector3(-side * 0.8f, 1f, 0.3f));
        m.Stand(new Vector3(-side * apart * 0.05f, Foot, -0.5f), new Vector3(0f, h * 0.27f, -0.5f), new Vector2(w * 1.5f, w * 1.5f), new Vector2(w * 0.5f, w * 0.6f), 5, new Vector3(0.3f, 1f, -0.3f));
        (s.bed, s.joint, s.relief, s.core) = (1.3f, 1.2f, 0.32f, 0.22f);
    }

    static void Anvil(Mason m, SeaRockShape s, float h, float side)
    {
        s.wide = h * 1.2f;
        m.Skirt(h * 0.95f, h * 0.8f, 0f, -0.15f);
        m.Stand(new Vector3(-side * h * 0.06f, Foot, 0f), new Vector3(-side * h * 0.04f, h * 0.66f, 0f), new Vector2(h * 1.12f, h * 0.95f), new Vector2(h * 0.74f, h * 0.62f), 7, new Vector3(side * 0.1f, 1f, 0f));
        m.Stand(new Vector3(side * h * 0.02f, h * 0.3f, 0f), new Vector3(side * h * 0.16f, h, 0f), new Vector2(h * 0.62f, h * 0.55f), new Vector2(h * 0.92f, h * 0.66f), 7, new Vector3(-side * 0.1f, 1f, 0.05f), ragged: 0.16f);
        (s.bed, s.joint, s.relief, s.core) = (1f, 1.9f, 0.36f, 0.3f);
    }

    static void Stair(Mason m, SeaRockShape s, float h, float side)
    {
        float w = h * 0.36f;
        s.wide = w * 3f;
        m.Skirt(w * 2.7f, w * 1.5f, 0f);
        for (int k = 0; k < 4; k++)
        {
            float up = h * (1f - 0.24f * k - 0.07f * m.U()), x = side * w * (-1.35f + 1.05f * k);
            m.Stand(new Vector3(x, Foot, 0f), new Vector3(x, up, m.Of(-0.3f, 0.3f)), new Vector2(w * 0.95f, w * 1.32f), new Vector2(w * 0.72f, w * 0.85f), 6, new Vector3(side * 0.12f, 1f, 0.08f), 0.5f, 0.1f);
        }
        (s.bed, s.joint, s.relief) = (1.1f, 1.3f, 0.34f);
    }

    static void SplitLoaf(Mason m, SeaRockShape s, float h, float side)
    {
        float x = h * 1.15f, z = h;
        s.wide = x * 1.3f;
        m.Skirt(x * 1.2f, z * 1.2f, 0f);
        m.Stand(new Vector3(side * x * 0.5f, Foot, 0f), new Vector3(side * x * 0.52f, h, 0f), new Vector2(x * 0.66f, z * 1.15f), new Vector2(x * 0.3f, z * 0.6f), 8, new Vector3(side * 0.18f, 1f, 0f));
        m.Stand(new Vector3(-side * x * 0.52f, Foot, 0f), new Vector3(-side * x * 0.66f, h * 0.84f, 0.2f), new Vector2(x * 0.6f, z), new Vector2(x * 0.3f, z * 0.5f), 8, new Vector3(-side * 0.35f, 1f, 0.1f));
        m.Cut(new Vector3(0f, -0.4f, 0f), new Vector3(-side * 0.35f, h * 1.6f, 0f), new Vector2(0.26f, 20f), new Vector2(0.75f, 20f), 4, Vector3.up, 0f, 0f);
        (s.bed, s.joint, s.relief) = (1.7f, 2.6f, 0.3f);
    }

    static void Fin(Mason m, SeaRockShape s, float h, float side)
    {
        float x = h * 0.52f, thin = h * 0.13f;
        s.wide = x * 1.5f;
        m.Skirt(x * 1.35f, thin * 3f, 0f, -0.1f);
        m.Stand(new Vector3(0f, Foot, 0f), new Vector3(side * x * 0.62f, h, 0f), new Vector2(x * 1.35f, thin * 2f), new Vector2(x * 0.2f, thin * 0.55f), 6, new Vector3(-side * 1.3f, 1f, 0f), 0.52f, 0.1f);
        m.Stand(new Vector3(-side * x * 0.7f, Foot, 0f), new Vector3(-side * x * 0.8f, h * 0.36f, 0f), new Vector2(x * 0.6f, thin * 1.7f), new Vector2(x * 0.24f, thin), 5, new Vector3(-side * 0.4f, 1f, 0.1f));
        (s.bed, s.joint, s.relief, s.core) = (1.6f, 1.4f, 0.34f, 0.3f);
    }

    static void Saddle(Mason m, SeaRockShape s, float h, float side)
    {
        float w = h * 0.42f;
        s.wide = w * 2.7f;
        m.Skirt(w * 2.3f, w * 1.6f, 0f);
        m.Stand(new Vector3(0f, Foot, 0f), new Vector3(0f, h * 0.42f, 0f), new Vector2(w * 2f, w * 1.3f), new Vector2(w * 1.5f, w * 0.85f), 7, new Vector3(0f, 1f, 0.1f));
        m.Stand(new Vector3(side * w * 1.15f, Foot, 0f), new Vector3(side * w * 1.5f, h, 0f), new Vector2(w * 0.9f, w * 1.1f), new Vector2(w * 0.42f, w * 0.5f), 5, new Vector3(-side * 0.7f, 1f, 0.2f));
        m.Stand(new Vector3(-side * w * 1.2f, Foot, 0.2f), new Vector3(-side * w * 1.45f, h * m.Of(0.74f, 0.86f), 0.2f), new Vector2(w * 0.85f, w), new Vector2(w * 0.44f, w * 0.52f), 5, new Vector3(side * 0.35f, 1f, -0.2f));
        (s.bed, s.joint, s.relief, s.core) = (1.1f, 1.5f, 0.36f, 0.28f);
    }

    static void SealRock(Mason m, SeaRockShape s, float h, float side)
    {
        float x = m.Of(4.6f, 6f), z = m.Of(3.2f, 4.2f);
        s.wide = x * 1.1f;
        m.Skirt(x * 1.15f, z * 1.2f, 0f, -0.75f);
        m.Stand(new Vector3(0f, Foot, 0f), new Vector3(side * x * 0.12f, h * 0.72f, 0f), new Vector2(x * 1.25f, z * 1.3f), new Vector2(x * 0.72f, z * 0.62f), 8, new Vector3(-side * 0.24f, 1f, 0.05f), ragged: 0.22f);
        m.Stand(new Vector3(-side * x * 0.42f, Foot, z * 0.1f), new Vector3(-side * x * 0.46f, h * 0.52f, z * 0.1f), new Vector2(x * 0.8f, z), new Vector2(x * 0.42f, z * 0.52f), 7, new Vector3(-side * 0.16f, 1f, -0.05f), ragged: 0.22f);
        (s.bed, s.joint, s.relief, s.core) = (0.9f, 2.6f, 0.12f, 0.12f);
    }

    static void Pile(Mason m, SeaRockShape s, float h, float side)
    {
        float w = h * 0.36f, up = 0f, x = 0f;
        s.wide = w * 2.4f;
        m.Skirt(w * 1.9f, w * 1.8f, 0f, -0.1f);
        foreach (var (tall, low, high, over, tip) in new[] { (0.34f, 2f, 1.2f, 0f, 0.1f), (0.2f, 0.84f, 0.8f, 0.14f, -0.1f), (0.3f, 0.95f, 1f, -0.3f, 0.2f), (0.2f, 0.74f, 0.52f, 0.3f, -0.16f) })
        {
            float next = x + side * over * w;
            m.Stand(new Vector3(x, up > 0f ? up - 1.5f : Foot, m.Of(-0.2f, 0.2f)), new Vector3(next, up + tall * h, m.Of(-0.2f, 0.2f)), new Vector2(low * w, low * w) * (up > 0f ? 1f : 1.2f), new Vector2(high * w, high * w * 0.84f), 7, new Vector3(side * tip, 1f, m.Of(-0.15f, 0.15f)), ragged: 0.2f);
            (up, x) = (up + tall * h, next);
        }
        s.top = up;
        (s.bed, s.joint, s.relief, s.core) = (2.2f, 2.6f, 0.2f, 0.25f);
    }
}
