using System.Collections.Generic;
using UnityEngine;

// The fields beyond the castle town's wall (#1824), as an open-field village ploughs them: furlongs of long narrow strips in ridge and furrow, each strip somebody's own, one furlong in three lying fallow for the sheep, hedges along some of their edges. What lies at a place is asked anywhere; the standing corn, the stooks, the hedges and the windmill are laid by Lay.
public enum CastleCrop : byte { None, Wheat, Barley, Stubble, Beans, Ploughed, Fallow }

public readonly struct CastleFieldAt
{
    public readonly CastleCrop crop;
    public readonly float within, edge, tone, strips;
    public readonly int furlong;

    public CastleFieldAt(CastleCrop crop, float within, float edge, float tone, float strips, int furlong)
    {
        this.strips = strips;
        this.furlong = furlong;
        this.crop = crop;
        this.within = within;
        this.edge = edge;
        this.tone = tone;
    }
}

public sealed class CastleFields
{
    public const float Long = 124f, Broad = 62f, Strip = 8.4f, Balk = 1.1f, Tall = 1.12f;
    static readonly Vector2 Mill = new(20f, -262f);

    readonly CastlePlan plan;
    readonly CastleMason m;
    readonly CastleThings things;

    public CastleFields(CastlePlan plan, CastleMason mason)
    {
        this.plan = plan;
        m = mason;
        things = new CastleThings(plan, mason);
    }

    static Vector2 Warp(Vector2 p) => new((CastleNoise.Rolling(p, 95f, 81) - 0.5f) * 44f, (CastleNoise.Rolling(p, 120f, 82) - 0.5f) * 58f + 9f * Mathf.Sin(p.x / 41f));

    static Vector2 Back(Vector2 q)
    {
        Vector2 p = q;
        for (int k = 0; k < 5; k++) p = q - Warp(p);
        return p;
    }

    readonly struct Furlong
    {
        public readonly int i, j;
        public readonly bool across;
        public readonly float dice;

        public Furlong(Vector2 q)
        {
            i = Mathf.FloorToInt(q.x / Long);
            j = Mathf.FloorToInt((q.y + 23f * (i & 1)) / Broad);
            dice = Seeded.Unit(83, i, j);
            across = Seeded.Unit(84, i, j) < 0.3f;
        }

        public Vector2 Low => new(i * Long, j * Broad - 23f * (i & 1));

        public CastleCrop Of(int strip)
        {
            float d = Seeded.Unit(85, i * 64 + strip, j);
            if (dice < 0.27f) return CastleCrop.Fallow;
            if (dice < 0.66f) return d < 0.42f ? CastleCrop.Wheat : d < 0.68f ? CastleCrop.Stubble : d < 0.88f ? CastleCrop.Barley : CastleCrop.Ploughed;
            return d < 0.34f ? CastleCrop.Beans : d < 0.58f ? CastleCrop.Ploughed : d < 0.82f ? CastleCrop.Barley : CastleCrop.Stubble;
        }
    }

    static CastleFieldAt Asked(Vector2 p)
    {
        Vector2 q = p + Warp(p);
        var f = new Furlong(q);
        Vector2 by = q - f.Low;
        float along = f.across ? by.x : by.y, edge = Mathf.Min(Mathf.Min(by.x, Long - by.x), Mathf.Min(by.y, Broad - by.y)) - Balk;
        int strip = Mathf.FloorToInt(along / Strip);
        float within = Mathf.Repeat(along / Strip, 1f);
        return new CastleFieldAt(f.Of(strip), within, Mathf.Min(edge, Mathf.Min(within, 1f - within) * Strip - 0.25f), Seeded.Unit(86, f.i * 64 + strip, f.j), along / Strip, 1 + (f.i + 64) * 256 + f.j + 64);
    }

    public static CastleFieldAt At(CastlePlan plan, Vector2 p)
    {
        float inside = CastleGrounds.Field(plan, p);
        if (inside < -1f) return default;
        var at = Asked(p);
        return new CastleFieldAt(at.crop, at.within, Mathf.Min(at.edge, inside), at.tone, at.strips, at.furlong);
    }

    bool Grows(Vector2 p, out CastleFieldAt at)
    {
        at = At(plan, p);
        return at.crop is CastleCrop.Wheat or CastleCrop.Barley && at.edge > 0.1f && (p - Mill).magnitude > 14f;
    }

    public void Lay()
    {
        m.Set(CastleMason.Flat);
        for (int i = -4; i <= 5; i++)
            for (int j = -10; j <= 0; j++)
            {
                var f = new Furlong(new Vector2((i + 0.5f) * Long, (j + 0.5f) * Broad - 23f * (i & 1)));
                if (f.dice < 0.27f) Flock(f);
                else Corn(f);
                if (f.dice >= 0.27f) Stooks(f);
                Hedges(f);
            }
        Windmill();
    }

    Vector2 On(Furlong f, float along, float beside) => Back(f.Low + (f.across ? new Vector2(beside, along) : new Vector2(along, beside)));

    void Corn(Furlong f)
    {
        float length = f.across ? Broad : Long, wide = f.across ? Long : Broad;
        m.Set(CastleMason.Flat);
        m.solid = false;
        Rows(f, length, wide, 0.95f, 3.1f, CastleSeen.Near, true);
        Rows(f, length, wide, Strip * 0.5f, 7.75f, CastleSeen.Far, false);
        Rows(f, length, wide, Strip * 0.5f, 3.1f, CastleSeen.Close, false);
        m.solid = true;
    }

    void Rows(Furlong f, float length, float wide, float apart, float step, CastleSeen when, bool cards)
    {
        int steps = Mathf.RoundToInt(length / step);
        for (float b = Balk + 0.4f; b < wide - Balk; b += apart)
        {
            Vector2 last = On(f, 0f, b);
            for (int k = 1; k <= steps; k++)
            {
                Vector2 next = On(f, k * step, b), mid = (last + next) * 0.5f;
                Vector2 from = last;
                last = next;
                if (!Grows(mid, out var at)) continue;
                float tall = Tall * (at.crop == CastleCrop.Wheat ? 1f : 0.82f), y0 = plan.ground.High(from), y1 = plan.ground.High(next), t = 0.86f + 0.28f * at.tone;
                m.Use(CastleStuff.Corn, at.crop == CastleCrop.Wheat ? new Color32((byte)(205 * t), (byte)(171 * t), (byte)(97 * t), 255) : new Color32((byte)(204 * t), (byte)(178 * t), (byte)(112 * t), 255), when);
                Vector3 up = new(0.1f, 1f, 0f);
                if (cards) Card(from, next, y0, y1, tall, up);
                else Slab(from, next, y0, y1, tall * (when == CastleSeen.Far ? 0.9f : 0.74f), apart * 0.5f, up);
            }
        }
    }

    static Vector3 On(Vector2 p, float y) => new(p.x, y, p.y);

    void Slab(Vector2 a, Vector2 b, float y0, float y1, float tall, float half, Vector3 up)
    {
        Vector2 side = CastleLine.Left((b - a).normalized) * half, mid = (a + b) * 0.5f;
        m.Soft(On(a - side, y0 + tall), On(b - side, y1 + tall), On(b + side, y1 + tall), On(a + side, y0 + tall), up, up, up, up);
        foreach (int s in new[] { -1, 1 })
            if (!Grows(mid + side * 2f * s, out _)) m.Soft(On(a + side * s, y0), On(b + side * s, y1), On(b + side * s, y1 + tall), On(a + side * s, y0 + tall), up, up, up, up);
    }

    void Card(Vector2 a, Vector2 b, float y0, float y1, float tall, Vector3 up)
    {
        float low = Mathf.Min(y0, y1);
        m.wear = p => p.y > low + tall * 0.55f ? (byte)255 : (byte)0;
        m.Soft(On(a, y0 - 0.05f), On(b, y1 - 0.05f), On(b, y1 + tall), On(a, y0 + tall), up, up, up, up);
        m.wear = null;
    }

    void Stooks(Furlong f)
    {
        float length = f.across ? Broad : Long, wide = f.across ? Long : Broad;
        for (float b = Strip * 0.5f; b < wide; b += Strip)
            for (float a = 5f; a < length - 4f; a += 7.5f)
            {
                Vector2 p = On(f, a + 2f * Seeded.Unit(87, (int)(a * 3f), (int)(b * 3f)), b);
                var at = At(plan, p);
                if (at.crop != CastleCrop.Stubble || at.edge < 2f || Seeded.Unit(88, (int)(p.x * 2f), (int)(p.y * 2f)) > 0.7f) continue;
                Stook(p, 180f * Seeded.Unit(89, (int)(p.x * 2f), (int)(p.y * 2f)));
            }
    }

    void Stook(Vector2 p, float turn)
    {
        things.At(p.x, p.y, turn);
        for (int k = 0; k < 6; k++)
        {
            int side = k % 2 * 2 - 1;
            float z = (k / 2 - 1) * 0.42f;
            Vector3 foot = new(side * 0.44f, -0.05f, z), waist = new(side * 0.17f, 0.66f, z * 0.8f), head = new(side * 0.03f, 1.18f, z * 0.75f);
            m.Use(CastleStuff.Straw, new Color32((byte)(194 + 14 * (k % 3)), (byte)(156 + 10 * (k % 3)), 84, 255), CastleSeen.Close);
            m.Loft(new[] { foot, waist, head }, new[] { new Vector2(0.2f, 0.2f), new Vector2(0.11f, 0.11f), new Vector2(0.22f, 0.2f) }, 6);
        }
        m.Use(CastleStuff.Straw, new Color32(200, 164, 90, 255), CastleSeen.Far);
        m.Drum(0f, 0f, 0.7f, 0.2f, 0f, 1.2f, 5);
    }

    void Hedges(Furlong f)
    {
        for (int side = 0; side < 2; side++)
        {
            if (Seeded.Unit(90 + side, f.i, f.j) > 0.62f) continue;
            float length = side == 0 ? Long : Broad;
            var run = new List<Vector2>();
            for (float t = 1.5f; t <= length - 1.5f; t += 3f)
            {
                Vector2 p = Back(f.Low + (side == 0 ? new Vector2(t, 0f) : new Vector2(0f, t)));
                bool gap = CastleGrounds.Field(plan, p) < -0.4f || Mathf.Abs(t - length * 0.55f) < 2.6f || (p - Mill).magnitude < 16f;
                if (!gap)
                {
                    run.Add(p);
                    continue;
                }
                Hedge(run);
                run.Clear();
            }
            Hedge(run);
        }
    }

    void Hedge(List<Vector2> run)
    {
        if (run.Count < 3) return;
        m.Set(CastleMason.Flat);
        var spine = new List<Vector3>();
        var thick = new List<Vector2>();
        for (int k = 0; k < run.Count; k++)
        {
            Vector2 p = run[k];
            float d = Seeded.Unit(92, (int)(p.x * 5f), (int)(p.y * 5f)), end = k == 0 || k == run.Count - 1 ? 0.55f : 1f;
            spine.Add(new Vector3(p.x, plan.ground.High(p) + 0.6f, p.y));
            thick.Add(new Vector2((0.6f + 0.25f * d) * end, (0.75f + 0.4f * d) * end));
            for (int s = -1; s <= 1; s += 2) plan.bushes.Add((p + new Vector2(0.5f * s, 0.35f * s * (d - 0.5f)), 1.35f + 0.9f * Seeded.Unit(93, (int)(p.x * 5f), s + 2)));
        }
        m.Use(CastleStuff.Leaf, new Color32(78, 100, 48, 255), CastleSeen.Wide);
        m.Loft(spine, thick, 6);
    }

    void Flock(Furlong f)
    {
        var beasts = new CastleBeasts(plan, m);
        for (int k = 0; k < 13; k++)
        {
            Vector2 p = Back(f.Low + new Vector2(Long * (0.12f + 0.76f * Seeded.Unit(94, f.i * 31 + k, f.j)), Broad * (0.15f + 0.7f * Seeded.Unit(95, f.i * 31 + k, f.j))));
            if (CastleGrounds.Field(plan, p) < 3f || (p - Mill).magnitude < 12f) continue;
            if (k > 10) beasts.Cow(p, 360f * Seeded.Unit(96, f.i * 31 + k, f.j), k + f.i);
            else beasts.Sheep(p, 360f * Seeded.Unit(96, f.i * 31 + k, f.j), Seeded.Unit(97, f.i * 31 + k, f.j) < 0.65f, k);
        }
        m.Set(CastleMason.Flat);
    }

    void Windmill()
    {
        things.At(Mill.x, Mill.y, 118f);
        m.Use(CastleStuff.Earth, new Color32(122, 120, 72, 255));
        m.Drum(0f, 0f, 9f, 4.6f, -1.4f, 0.9f, 14, 0f, true);
        m.Use(CastleStuff.Rubble, CastleThings.Quarried, CastleSeen.Wide);
        for (int k = 0; k < 4; k++) m.Cube(CastleMason.Round(2.5f, 45f + k * 90f).x, 0.8f, CastleMason.Round(2.5f, 45f + k * 90f).y, 0.9f, 0.7f, 0.9f);
        m.Use(CastleStuff.Timber, CastleThings.Oak, CastleSeen.Wide);
        m.Beam(new Vector3(0f, 1f, 0f), new Vector3(0f, 5f, 0f), 0.7f, 0.7f);
        for (int k = 0; k < 4; k++)
        {
            Vector2 a = CastleMason.Round(2.5f, 45f + k * 90f);
            m.Beam(new Vector3(a.x, 1.5f, a.y), new Vector3(a.x * 0.1f, 4.2f, a.y * 0.1f), 0.32f, 0.32f);
        }
        m.Use(CastleStuff.Planks, new Color32(150, 126, 96, 255));
        m.Box(-1.9f, 1.9f, 4.3f, 9.6f, -2.5f, 2.3f);
        m.GableEnd(-1.9f, 1.9f, 9.6f, 2.5f, 2.3f, true);
        m.GableEnd(-1.9f, 1.9f, 9.6f, 2.5f, -2.5f, false);
        m.Use(CastleStuff.Planks, new Color32(104, 88, 70, 255));
        m.Gable(-1.9f, 1.9f, -2.5f, 2.3f, 9.6f, 2.5f, 0.35f, 0.14f, true);
        new CastleFront(m, new Vector2(-1.9f, -2.5f), new Vector2(1.9f, -2.5f)).Door(1.9f, 4.4f, 1f, 1.9f, new Color32(96, 72, 50, 255), false);
        m.Use(CastleStuff.Timber, CastleThings.Oak, CastleSeen.Close);
        for (int k = 0; k < 15; k++) m.Box(-0.6f, 0.6f, 4.2f - k * 0.27f, 4.26f - k * 0.27f, -2.8f - k * 0.26f, -2.52f - k * 0.26f);
        m.solid = false;
        for (int s = -1; s <= 1; s += 2) m.Beam(new Vector3(s * 0.65f, 4.3f, -2.6f), new Vector3(s * 0.65f, 0.4f, -6.5f), 0.12f, 0.16f);
        m.Beam(new Vector3(0f, 4.4f, -2.5f), new Vector3(0f, 1.1f, -9.4f), 0.22f, 0.22f);
        m.solid = true;
        plan.turning.Add(new CastleTurning { at = m.At(0f, 8.6f, 3f), axis = m.At(0f, 8.6f, 4f) - m.At(0f, 8.6f, 3f), pace = 26f, first = m.faces.Count });
        Sails(3f, 8.6f);
        plan.turning[^1].last = m.faces.Count;
    }

    void Sails(float z, float y)
    {
        m.solid = false;
        m.Use(CastleStuff.Timber, CastleThings.Oak, CastleSeen.All);
        m.Beam(new Vector3(0f, y, z - 1f), new Vector3(0f, y, z + 0.4f), 0.5f, 0.5f);
        for (int k = 0; k < 4; k++)
        {
            Vector2 way = CastleMason.Round(1f, 20f + k * 90f), side = CastleLine.Left(way);
            Vector3 P(float out_, float across, float off = 0f) => new(way.x * out_ + side.x * across, y + way.y * out_ + side.y * across, z + 0.25f + off);
            m.Use(CastleStuff.Timber, CastleThings.Oak, CastleSeen.All);
            m.Beam(P(0f, 0f), P(8f, 0f), 0.2f, 0.2f);
            m.seen = CastleSeen.Close;
            for (float t = 1.6f; t < 8f; t += 0.8f) m.Beam(P(t, 0f), P(t, 1.7f, 0.12f), 0.07f, 0.07f);
            m.Beam(P(1.6f, 1.7f, 0.12f), P(7.9f, 1.7f, 0.12f), 0.07f, 0.07f);
            m.Use(CastleStuff.Cloth, new Color32(224, 212, 186, 255), CastleSeen.All);
            m.Quad(P(1.7f, 0.1f, 0.05f), P(7.8f, 0.1f, 0.05f), P(7.8f, 1.65f, 0.16f), P(1.7f, 1.65f, 0.16f));
        }
        m.solid = true;
    }
}

public enum CastlePart : byte { Turns, Flies, Leaf, Chain, Crank }

public sealed class CastleTurning
{
    public CastlePart part;
    public int gate = -1;
    public float swing;
    public Vector3 other;
    public Vector3 at, axis;
    public Vector3 travel;
    public float pace, every, phase;
    public int first, last;
}
