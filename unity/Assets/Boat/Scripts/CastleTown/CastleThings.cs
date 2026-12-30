using UnityEngine;

// The small things of the castle town that stand in more than one place (#1824): posts with lamps, crates, carts, wells, fences, woodpiles, washing on a line, hay, benches and boats. Each is laid in the mason's own frame at a place on the ground.
public sealed class CastleThings
{
    public static readonly Color32 Oak = new(108, 80, 54, 255), Pale = new(138, 110, 78, 255), Iron = new(48, 44, 42, 255), Quarried = new(188, 178, 158, 255), Hay = new(196, 168, 96, 255);
    static readonly Color32[] Washes = { new(222, 214, 200, 255), new(196, 204, 214, 255), new(178, 92, 76, 255), new(212, 186, 130, 255), new(108, 132, 150, 255) };

    readonly CastlePlan plan;
    readonly CastleMason m;

    public CastleThings(CastlePlan plan, CastleMason mason)
    {
        this.plan = plan;
        m = mason;
    }

    public void At(float x, float z, float turn = 0f)
    {
        var p = new Vector2(x, z);
        m.Stand(p, plan.ground.High(p), new Vector2(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad)));
    }

    public void Lamp()
    {
        m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
        m.Cube(0f, -0.2f, 0f, 0.14f, 3f, 0.14f, CastleMason.Side.Under);
        m.solid = false;
        m.Beam(new Vector3(0f, 2.65f, 0f), new Vector3(0f, 2.65f, 0.6f), 0.07f, 0.07f);
        m.Use(CastleStuff.Iron, Iron, CastleSeen.Near);
        m.Drum(0f, 0.55f, 0.15f, 0.02f, 2.5f, 2.62f, 6, 0f, false);
        m.Use(CastleStuff.Lamp, new Color32(255, 200, 120, 255), CastleSeen.Close);
        m.Drum(0f, 0.55f, 0.08f, 0.12f, 2.2f, 2.5f, 6, 0f, false, true);
        plan.lamps.Add(m.At(0f, 2.3f, 0.75f));
        m.solid = true;
    }

    public void Lantern(Vector3 at)
    {
        m.Use(CastleStuff.Iron, Iron, CastleSeen.Near);
        m.Beam(at + Vector3.up * 0.4f, at + Vector3.up * 0.18f, 0.02f, 0.02f);
        m.Use(CastleStuff.Lamp, new Color32(255, 190, 110, 255), CastleSeen.Close);
        m.Drum(at.x, at.z, 0.06f, 0.09f, at.y - 0.02f, at.y + 0.18f, 6, 0f, true, true);
        plan.lamps.Add(m.At(at + Vector3.down * 0.1f));
    }

    public void Barrel(float x = 0f, float z = 0f)
    {
        m.Use(CastleStuff.Planks, Pale, CastleSeen.Close);
        m.Drum(x, z, 0.29f, 0.36f, 0f, 0.47f, 8, 0f, false);
        m.Drum(x, z, 0.36f, 0.29f, 0.47f, 0.95f, 8);
    }

    public void Crate(float x = 0f, float z = 0f, float y = 0f, float size = 0.8f)
    {
        m.Use(CastleStuff.Planks, Pale, CastleSeen.Close);
        m.Cube(x, y, z, size, size * 0.8f, size, CastleMason.Side.Under);
        m.Use(CastleStuff.Timber, Oak, CastleSeen.Near);
        foreach (float h in new[] { 0.02f, size * 0.68f }) m.Cube(x, y + h, z, size + 0.05f, size * 0.12f, size + 0.05f);
    }

    public void Cart(bool laden)
    {
        m.Use(CastleStuff.Planks, Pale, CastleSeen.Close);
        m.Box(-0.8f, 0.8f, 0.75f, 0.84f, -1.4f, 1.3f);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Box(s * 0.8f - 0.04f, s * 0.8f + 0.04f, 0.84f, 1.3f, -1.4f, 1.3f);
            m.Beam(new Vector3(s * 0.45f, 0.78f, 1.2f), new Vector3(s * 0.45f, 0.35f, 3.2f), 0.1f, 0.1f);
            var was = m.Within(s * 0.98f, 0.62f, -0.2f, 0f);
            m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
            for (int k = 0; k < 10; k++)
            {
                Vector2 a = CastleMason.Round(0.62f, k * 36f), b = CastleMason.Round(0.62f, k * 36f + 36f);
                m.Beam(new Vector3(0f, a.y, a.x), new Vector3(0f, b.y, b.x), 0.1f, 0.12f, CastleMason.Side.Ends);
                if (k < 5) m.Beam(new Vector3(0f, a.y, a.x), new Vector3(0f, -a.y, -a.x), 0.05f, 0.07f);
            }
            m.Set(was);
            m.Use(CastleStuff.Planks, Pale, CastleSeen.Close);
        }
        if (!laden) return;
        m.Use(CastleStuff.Straw, Hay, CastleSeen.Close);
        m.Pavilion(-0.95f, 0.95f, -1.5f, 1.35f, 0.95f, 2.1f, 0.45f, 0.5f);
    }

    public void Well()
    {
        m.Use(CastleStuff.Rubble, Quarried, CastleSeen.Wide);
        m.Ring(0f, 0f, 0.85f, 1.2f, -0.6f, 0.9f, 12);
        m.Use(CastleStuff.Water, new Color32(40, 62, 66, 255), CastleSeen.Close);
        m.Drum(0f, 0f, 0.86f, 0.86f, 0.1f, 0.2f, 12);
        m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2) m.Cube(s * 1.05f, 0.8f, 0f, 0.18f, 1.9f, 0.18f);
        m.Beam(new Vector3(-1.05f, 2.2f, 0f), new Vector3(1.05f, 2.2f, 0f), 0.2f, 0.2f);
        m.Use(CastleStuff.Tile, new Color32(140, 80, 58, 255), CastleSeen.Wide);
        m.Gable(-1.3f, 1.3f, -1f, 1f, 2.7f, 0.85f, 0.1f, 0.1f, false);
    }

    public void Trough(float half)
    {
        m.Use(CastleStuff.Ashlar, Quarried, CastleSeen.Close);
        m.Box(-half, half, 0f, 0.62f, -0.4f, -0.26f);
        m.Box(-half, half, 0f, 0.62f, 0.26f, 0.4f);
        for (int s = -1; s <= 1; s += 2) m.Box(s * half - 0.07f, s * half + 0.07f, 0f, 0.62f, -0.4f, 0.4f);
        m.Use(CastleStuff.Water, new Color32(58, 84, 88, 255), CastleSeen.Close);
        m.Box(-half, half, 0.4f, 0.52f, -0.27f, 0.27f, CastleMason.Side.Sides);
    }

    public void Fence(Vector2 a, Vector2 b, float high = 1.1f, bool boards = false)
    {
        m.Set(CastleMason.Flat);
        float length = (b - a).magnitude;
        int many = Mathf.Max(1, Mathf.RoundToInt(length / 2.2f));
        for (int k = 0; k < many; k++)
        {
            Vector2 p = Vector2.Lerp(a, b, k / (float)many), q = Vector2.Lerp(a, b, (k + 1f) / many);
            float y = plan.ground.High(p), z = plan.ground.High(q);
            m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
            m.Cube(p.x, y - 0.3f, p.y, 0.13f, high + 0.35f, 0.13f, CastleMason.Side.Under);
            if (!boards)
            {
                foreach (float t in new[] { 0.45f, 0.9f }) m.Beam(new Vector3(p.x, y + high * t, p.y), new Vector3(q.x, z + high * t, q.y), 0.06f, 0.1f, CastleMason.Side.Ends);
                continue;
            }
            m.Use(CastleStuff.Planks, Pale, CastleSeen.Close);
            Vector2 n = CastleLine.Left((q - p).normalized) * 0.03f;
            m.Eight(i => new Vector3(((i & 1) == 0 ? p.x : q.x) + ((i & 4) == 0 ? -n.x : n.x), ((i & 1) == 0 ? y : z) + ((i & 2) == 0 ? -0.2f : high), ((i & 1) == 0 ? p.y : q.y) + ((i & 4) == 0 ? -n.y : n.y)));
        }
    }

    public void Wall(Vector2 a, Vector2 b, float high)
    {
        m.Set(CastleMason.Flat);
        int many = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude / 2.3f));
        Vector2 way = (b - a).normalized, n = CastleLine.Left(way);
        for (int k = 0; k < many; k++)
        {
            Vector2 p = Vector2.Lerp(a, b, k / (float)many), q = Vector2.Lerp(a, b, (k + 1f) / many);
            float y = plan.ground.High(p), z = plan.ground.High(q), top = Mathf.Max(y, z) + high - 0.2f, low = Mathf.Min(y, z) - 0.5f;
            void Course(float half, float from, float to, float over) => m.Eight(i => new Vector3(((i & 1) == 0 ? p.x - way.x * over : q.x + way.x * over) + n.x * ((i & 4) == 0 ? -half : half), (i & 2) == 0 ? from : to, ((i & 1) == 0 ? p.y - way.y * over : q.y + way.y * over) + n.y * ((i & 4) == 0 ? -half : half)), CastleMason.Side.Under);
            m.Use(CastleStuff.Rubble, Quarried, CastleSeen.Wide);
            Course(0.18f, low, top, 0f);
            m.Use(CastleStuff.Rubble, new Color32(164, 154, 136, 255), CastleSeen.Close);
            Course(0.24f, top, top + 0.14f, 0.03f);
        }
    }

    public void Woodpile(float half)
    {
        m.Use(CastleStuff.Timber, Pale, CastleSeen.Close);
        for (int row = 0; row < 4; row++)
            for (float x = -half + 0.1f * (row % 2); x < half; x += 0.24f) m.Box(x, x + 0.2f, row * 0.2f, row * 0.2f + 0.19f, -0.4f, 0.4f, CastleMason.Side.Under);
    }

    public void Hayrick(float r, float high)
    {
        m.Use(CastleStuff.Straw, Hay, CastleSeen.Wide);
        m.Drum(0f, 0f, r * 0.86f, r, -0.2f, high * 0.45f, 9, 0f, false);
        m.Drum(0f, 0f, r, r * 0.12f, high * 0.45f, high, 9);
        m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
        m.Cube(0f, high - 0.2f, 0f, 0.1f, 0.8f, 0.1f);
    }

    public void Washing(Vector3 a, Vector3 b, int seed)
    {
        m.Set(CastleMason.Flat);
        bool was = m.solid;
        m.solid = false;
        const int cuts = 8;
        Vector3 On(float t) => Vector3.LerpUnclamped(a, b, t) + Vector3.down * (0.45f * 4f * t * (1f - t));
        m.Use(CastleStuff.Straw, new Color32(196, 182, 150, 255), CastleSeen.Close);
        for (int k = 0; k < cuts; k++) m.Beam(On(k / (float)cuts), On((k + 1f) / cuts), 0.025f, 0.025f, CastleMason.Side.Ends);
        float length = (b - a).magnitude;
        for (float u = 0.6f; u < length - 0.7f; u += 0.2f + 0.7f * Seeded.Unit(seed, (int)(u * 10f), 2))
        {
            float wide = 0.4f + 0.5f * Seeded.Unit(seed, (int)(u * 10f), 1), fall = 0.5f + 0.7f * Seeded.Unit(seed, (int)(u * 10f), 3);
            Vector3 p = On(u / length), q = On(Mathf.Min(1f, (u + wide) / length)), blown = new Vector3(0.08f, 0f, 0.06f);
            m.Use(CastleStuff.Cloth, Washes[(int)(Seeded.Unit(seed, (int)(u * 10f), 4) * 5f) % 5], CastleSeen.Close);
            m.wear = CastleWalls.Blown(p, fall * 1.7f);
            m.Quad(p, q, q + Vector3.down * fall + blown, p + Vector3.down * fall + blown);
            m.wear = null;
            u += wide;
        }
        m.solid = was;
    }

    public void Bench()
    {
        m.Use(CastleStuff.Planks, Pale, CastleSeen.Close);
        m.Box(-0.9f, 0.9f, 0.42f, 0.5f, -0.2f, 0.2f);
        for (int s = -1; s <= 1; s += 2) m.Cube(s * 0.7f, 0f, 0f, 0.1f, 0.42f, 0.34f, CastleMason.Side.Under);
    }

    public void Boat(float half, float wide, float deep, Color32 paint, float deck = -1f)
    {
        int cuts = half > 6f ? 12 : 7;
        Vector3 Rib(int k, int s, bool low)
        {
            float t = k / (float)cuts * 2f - 1f, w = wide * (1f - Mathf.Pow(Mathf.Abs(t), 2.6f)) * (low ? 0.55f : 1f), sheer = t * t * deep * 0.55f;
            return new Vector3(s * w, low ? -deep * 0.45f + sheer * 0.6f : deep * 0.55f + sheer, t * half * (low ? 0.88f : 1f));
        }
        Vector3 Floor(int k, int s) => deck < 0f ? Rib(k, s, true) : Vector3.Lerp(Rib(k, s, true), Rib(k, s, false), deck);
        for (int k = 0; k < cuts; k++)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                m.Use(CastleStuff.Planks, paint, CastleSeen.Wide);
                Vector3 a = Rib(k, s, true), b = Rib(k + 1, s, true), c = Rib(k + 1, s, false), d = Rib(k, s, false);
                if (s > 0) m.Quad(a, b, c, d);
                else m.Quad(d, c, b, a);
                m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
                m.Beam(c, d, 0.12f, 0.1f, CastleMason.Side.Ends);
            }
            m.Use(CastleStuff.Planks, Oak, CastleSeen.Close);
            m.Quad(Floor(k, -1), Floor(k, 1), Floor(k + 1, 1), Floor(k + 1, -1));
        }
    }
}
