using System.Collections.Generic;
using UnityEngine;

// The castle town's part by the water (#1824): the quay's wall, two jetties with cogs at them, the boats' basin behind its own water gate, and the light wall about it all.
public sealed class CastleDocks
{
    public const float GateHalf = 4f, GateSpring = 3.6f, Front = 489f;

    static readonly Color32 Stone = new(182, 172, 152, 255), Dressed = new(208, 198, 178, 255);

    static readonly float[] seaSteps = { -88f, 68f };

    readonly CastlePlan plan;
    readonly CastleMason m;
    readonly CastleThings things;

    public CastleDocks(CastlePlan plan, CastleMason mason)
    {
        this.plan = plan;
        m = mason;
        things = new CastleThings(plan, mason);
    }

    public void Lay()
    {
        (m.panels, m.panelled) = (plan.ground.High, CastleSeen.Away);
        m.wear = p => (byte)(CastleMason.Plain - 84f * Mathf.Clamp01(1f - (p.y + 0.6f) / 3f));
        Edges();
        LightWall(CastleLine.Pairs(plan.recipe.docks.wall));
        LightWall(CastleLine.Pairs(plan.recipe.docks.south));
        WaterGate();
        (m.panels, m.panelled) = (null, CastleSeen.Far);
        m.wear = null;
        foreach (float z in new[] { -40f, -70f }) Jetty(z);
        Ships();
        OnTheQuay();
    }

    void Edges()
    {
        const float top = CastleGround.QuayTop + 0.06f, low = -4.5f;
        var b = plan.recipe.docks.basin;
        void Edge(float x0, float x1, float z0, float z1)
        {
            m.Set(CastleMason.Flat);
            m.Use(CastleStuff.Ashlar, Stone, CastleSeen.Wide);
            m.Box(x0, x1, low, top - 0.3f, z0, z1, CastleMason.Side.Under | CastleMason.Side.Top);
            m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
            m.Box(x0 - 0.12f, x1 + 0.12f, top - 0.3f, top, z0 - 0.12f, z1 + 0.12f, CastleMason.Side.Under);
        }
        Edge(Front - 1.4f, Front + 0.9f, -112f, b[1]);
        Edge(Front - 1.4f, Front + 0.9f, b[3], 112f);
        Edge(b[0] - 1.6f, b[0] + 0.6f, b[1] - 1.6f, b[3] + 1.6f);
        Edge(b[0], Front, b[1] - 1.6f, b[1] + 0.6f);
        Edge(b[0], Front, b[3] - 0.6f, b[3] + 1.6f);
        const int steps = 12;
        m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Close);
        for (int k = 0; k < steps; k++) m.Box(b[0] + 6f + k * 0.42f, b[0] + 6.42f + k * 0.42f, low, top - (k + 1f) * 0.2f, b[1] + 0.6f, b[1] + 2.6f, CastleMason.Side.Under);
        foreach (float z in seaSteps)
            for (int k = 0; k < steps; k++) m.Box(Front + 0.9f, Front + 2.7f, low, top - (k + 1f) * 0.2f, z + k * 0.42f, z + 0.42f + k * 0.42f, CastleMason.Side.Under);
        m.Use(CastleStuff.Timber, CastleThings.Oak, CastleSeen.Close);
        for (float z = -80f; z < 6f; z += 9.5f) m.Drum(Front - 0.4f, z, 0.2f, 0.24f, top - 0.2f, top + 0.8f, 8);
        for (float x = b[0] + 14f; x < Front - 4f; x += 9f) m.Drum(x, b[1] - 0.8f, 0.18f, 0.22f, top - 0.2f, top + 0.7f, 8);
    }

    void LightWall(Vector2[] line)
    {
        const float high = 4.2f, half = 0.6f;
        for (int k = 0; k + 1 < line.Length; k++)
        {
            Vector2 a = line[k], b = line[k + 1];
            if (IsGate(a, b)) continue;
            int cuts = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude / 5f));
            Vector2 way = (b - a).normalized, n = CastleLine.Left(way) * half;
            m.Set(CastleMason.Flat);
            for (int i = 0; i < cuts; i++)
            {
                Vector2 p = Vector2.Lerp(a, b, i / (float)cuts), q = Vector2.Lerp(a, b, (i + 1f) / cuts);
                bool stream = plan.land.stream.Off((p + q) * 0.5f) < 3.4f;
                float yp = Base(p), yq = Base(q), low = stream ? 1.3f : -5f;
                m.Use(CastleStuff.Rubble, Stone);
                m.Eight(j => new Vector3(((j & 1) == 0 ? p.x : q.x) + ((j & 4) == 0 ? -n.x : n.x), (j & 2) == 0 ? low : (j & 1) == 0 ? yp + high : yq + high, ((j & 1) == 0 ? p.y : q.y) + ((j & 4) == 0 ? -n.y : n.y)), CastleMason.Side.Under);
                m.seen = CastleSeen.Wide;
                int merlons = Mathf.Max(1, Mathf.RoundToInt((q - p).magnitude / 2f));
                for (int t = 0; t < merlons; t++)
                {
                    Vector2 c = Vector2.Lerp(p, q, (t + 0.25f) / merlons), d = Vector2.Lerp(p, q, (t + 0.8f) / merlons);
                    float y = Mathf.Lerp(yp, yq, (t + 0.5f) / merlons) + high;
                    m.Eight(j => new Vector3(((j & 1) == 0 ? c.x : d.x) + ((j & 4) == 0 ? -n.x * 0.6f : n.x), y + ((j & 2) == 0 ? -0.1f : 0.8f), ((j & 1) == 0 ? c.y : d.y) + ((j & 4) == 0 ? -n.y * 0.6f : n.y)), CastleMason.Side.Under);
                }
            }
        }
    }

    float Base(Vector2 p) => p.x > Front - 3f ? CastleGround.QuayTop : plan.ground.High(p);

    static bool IsGate(Vector2 a, Vector2 b) => a.x > Front - 1f && Mathf.Min(a.y, b.y) > 30f && Mathf.Max(a.y, b.y) < 44f || a.y < -108f && b.y < -108f && Mathf.Min(a.x, b.x) > 430f;

    void WaterGate()
    {
        m.Stand(new Vector2(Front, plan.recipe.docks.watergate), 0f, new Vector2(1f, 0f));
        const float half = 1.6f, top = 9.6f;
        for (int k = 0; k < 10; k++)
        {
            Vector2 a = On(k, 0f), b = On(k + 1, 0f), c = On(k, 0.6f), d = On(k + 1, 0.6f);
            m.Use(CastleStuff.Rubble, Stone);
            m.Quad(new Vector3(a.x, a.y, half), new Vector3(b.x, b.y, half), new Vector3(b.x, top, half), new Vector3(a.x, top, half));
            m.Quad(new Vector3(b.x, b.y, -half), new Vector3(a.x, a.y, -half), new Vector3(a.x, top, -half), new Vector3(b.x, top, -half));
            m.Quad(new Vector3(a.x, a.y, -half), new Vector3(b.x, b.y, -half), new Vector3(b.x, b.y, half), new Vector3(a.x, a.y, half));
            m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Close);
            m.Quad(new Vector3(a.x, a.y, half + 0.07f), new Vector3(b.x, b.y, half + 0.07f), new Vector3(d.x, d.y, half + 0.07f), new Vector3(c.x, c.y, half + 0.07f));
        }
        m.Use(CastleStuff.Rubble, Stone);
        m.Box(-GateHalf, GateHalf, top - 0.2f, top, -half - 0.2f, half + 0.2f);
        for (float x = -3f; x < 4f; x += 2f) m.Cube(x, top, half - 0.2f, 1.1f, 0.9f, 0.6f);
        for (int s = -1; s <= 1; s += 2) Turret(s * (GateHalf + 2.5f));
        m.solid = false;
        m.Use(CastleStuff.Iron, new Color32(38, 36, 34, 255), CastleSeen.Close);
        for (float x = -3.7f; x < 3.8f; x += 0.5f) m.Box(x - 0.05f, x + 0.05f, 6.2f, GateSpring + Mathf.Sqrt(Mathf.Max(0f, GateHalf * GateHalf - x * x)) + 0.1f, -0.05f, 0.05f, CastleMason.Side.Top);
        m.Box(-2.9f, 2.9f, 6.3f, 6.4f, -0.08f, 0.08f);
        m.solid = true;

        Vector2 On(int k, float grow) => new(-(GateHalf + grow) * Mathf.Cos(Mathf.PI * k / 10f), GateSpring + (GateHalf + grow) * Mathf.Sin(Mathf.PI * k / 10f));
    }

    void Turret(float x)
    {
        const float r = 2.6f, top = 12f;
        m.Use(CastleStuff.Rubble, Stone);
        m.Drum(x, 0f, r + 0.6f, r, -5f, 2.5f, 12, 0f, false);
        m.Drum(x, 0f, r, r, 2.5f, top - 0.6f, 12, 0f, false);
        m.Use(CastleStuff.Ashlar, Dressed);
        m.Drum(x, 0f, r, r + 0.4f, top - 0.6f, top, 12);
        m.Use(CastleStuff.Rubble, Stone, CastleSeen.Wide);
        for (int k = 0; k < 12; k++) m.Slice(x, 0f, r - 0.2f, r + 0.4f, k * 30f + 5f, k * 30f + 25f, top, top + 1f, CastleMason.Side.Under);
        m.Use(CastleStuff.Slate, new Color32(84, 84, 92, 255));
        m.Drum(x, 0f, r + 0.1f, 0.05f, top + 0.1f, top + 6.6f, 12, 0f, false);
    }

    void Jetty(float z)
    {
        const float from = Front + 0.8f, to = Front + 34f, top = CastleGround.QuayTop + 0.02f;
        m.Set(CastleMason.Flat);
        m.Use(CastleStuff.Planks, CastleThings.Pale, CastleSeen.Wide);
        m.Box(from, to, top - 0.16f, top, z - 1.9f, z + 1.9f);
        m.Use(CastleStuff.Timber, CastleThings.Oak, CastleSeen.Close);
        for (float x = from + 2f; x < to; x += 4.4f)
            for (int s = -1; s <= 1; s += 2)
            {
                m.Drum(x, z + s * 1.95f, 0.2f, 0.18f, -6f, top + 0.7f, 7);
                if (s > 0) m.Box(x - 0.12f, x + 0.12f, top - 0.4f, top - 0.16f, z - 1.9f, z + 1.9f);
            }
    }

    void Ships()
    {
        var ships = new CastleShips(m);
        ships.Cog(new Vector2(Front + 21f, -47.6f), 90f, new Color32(116, 84, 56, 255), new Color32(214, 204, 180, 255));
        ships.Cog(new Vector2(Front + 19f, -62.4f), 270f, new Color32(98, 70, 50, 255), new Color32(168, 72, 58, 255));
        foreach (var (x, z, turn, half, tint) in new[] { (450f, 53f, 84f, 2.8f, new Color32(92, 116, 128, 255)), (459f, 55.4f, 95f, 2.5f, new Color32(150, 84, 62, 255)), (470f, 54.6f, 88f, 3f, new Color32(134, 118, 82, 255)), (496f, -14f, 4f, 3f, new Color32(110, 126, 96, 255)), (524f, -30f, 66f, 2.6f, new Color32(150, 128, 92, 255)) })
        {
            m.Stand(new Vector2(x, z), 0.12f, new Vector2(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad)));
            things.Boat(half, half * 0.33f, 0.75f, tint);
            m.Use(CastleStuff.Planks, CastleThings.Pale, CastleSeen.Close);
            foreach (float t in new[] { -0.9f, 0.6f }) m.Box(-half * 0.3f, half * 0.3f, 0.18f, 0.24f, t - 0.14f, t + 0.14f);
        }
        Raft(new Vector2(461f, 34f), 90f);
    }

    void Raft(Vector2 at, float turn)
    {
        m.Stand(at, 0f, new Vector2(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad)));
        m.Use(CastleStuff.Timber, new Color32(142, 112, 78, 255), CastleSeen.Wide);
        for (int k = 0; k < 8; k++) m.Beam(new Vector3(-1.05f + k * 0.3f, 0.12f, -2f), new Vector3(-1.05f + k * 0.3f, 0.12f, 2f), 0.28f, 0.28f);
        m.Beam(new Vector3(0f, 0.2f, 0.9f), new Vector3(0f, 4.3f, 0.9f), 0.16f, 0.16f);
        m.Beam(new Vector3(-1.5f, 3.6f, 0.95f), new Vector3(1.5f, 3.6f, 0.95f), 0.09f, 0.09f);
        m.Use(CastleStuff.Cloth, new Color32(214, 200, 168, 255), CastleSeen.Wide);
        m.Eight(i => new Vector3((i & 1) == 0 ? -1.4f : 1.4f, (i & 2) == 0 ? 3.2f : 3.62f, (i & 4) == 0 ? 0.98f : 1.22f));
    }

    void OnTheQuay()
    {
        things.At(482f, -33f, 20f);
        for (int k = 0; k < 4; k++) things.Barrel(k % 2 * 0.75f, k / 2 * 0.75f);
        things.At(483.5f, -57f, -12f);
        foreach (var (x, z, y) in new[] { (0f, 0f, 0f), (0.95f, 0.1f, 0f), (0.4f, 0.05f, 0.64f), (-0.2f, 1.1f, 0f) }) things.Crate(x, z, y);
        things.At(484f, -78f, 40f);
        foreach (var (x, z, y) in new[] { (0f, 0f, 0f), (0.9f, 0.2f, 0f), (1.8f, -0.1f, 0f) }) things.Crate(x, z, y);
        Heaps();
        things.At(470f, -28.6f, 88f);
        things.Cart(true);
        foreach (var (x, z, t) in new[] { (485.5f, -12f, -90f), (485.5f, -34f, -90f), (485.5f, -64f, -90f), (433.5f, 24f, 90f), (433.5f, 52f, 90f), (452f, 11.5f, 0f) })
        {
            things.At(x, z, t);
            things.Lamp();
        }
        Crane(new Vector2(484.5f, -46f));
        m.solid = false;
        foreach (var (x, z) in new[] { (442f, 64f), (450f, 64.4f) })
        {
            things.At(x, z, 0f);
            m.Use(CastleStuff.Timber, CastleThings.Oak, CastleSeen.Close);
            for (int s = -1; s <= 1; s += 2) m.Cube(s * 2.6f, 0f, 0f, 0.12f, 2.2f, 0.12f);
            m.Beam(new Vector3(-2.7f, 2.1f, 0f), new Vector3(2.7f, 2.1f, 0f), 0.09f, 0.09f);
            m.Use(CastleStuff.Cloth, new Color32(116, 106, 84, 255), CastleSeen.Close);
            for (int k = 0; k < 6; k++) m.Quad(new Vector3(-2.5f + k * 0.84f, 2.1f, 0f), new Vector3(-1.7f + k * 0.84f, 2.1f, 0f), new Vector3(-1.7f + k * 0.84f, 0.5f + 0.35f * (k % 3), 0.2f), new Vector3(-2.5f + k * 0.84f, 0.7f, 0.2f));
        }
        m.solid = true;
    }

    void Heaps()
    {
        foreach (var (x, z, t, kind) in new[] { (483.6f, -29f, 90f, 0), (483.9f, -38f, 88f, 1), (483.7f, -61.5f, 90f, 0), (484.2f, -67f, 90f, 2), (483.6f, -73f, 92f, 1), (483.9f, -84f, 0f, 3), (483.4f, -14.6f, 90f, 2), (497f, -41.2f, 0f, 1), (508f, -39f, 90f, 2) })
        {
            things.At(x, z, t);
            if (x > Front) m.Stand(new Vector2(x, z), CastleGround.QuayTop + 0.02f, new Vector2(Mathf.Sin(t * Mathf.Deg2Rad), Mathf.Cos(t * Mathf.Deg2Rad)));
            if (kind == 0)
                for (int k = 0; k < 6; k++) Sack(k % 3 * 0.62f - 0.6f, k / 3 * 0.55f, k * 40f);
            if (kind == 1)
                for (int k = 0; k < 6; k++) things.Crate(k % 3 * 0.88f, k / 3 * 0.3f, k / 3 * 0.64f, 0.8f);
            if (kind == 2)
                for (int k = 0; k < 5; k++) things.Barrel(k % 3 * 0.72f, k / 3 * 0.7f);
            if (kind != 3) continue;
            m.Use(CastleStuff.Timber, new Color32(150, 116, 80, 255), CastleSeen.Wide);
            for (int k = 0; k < 9; k++) m.Beam(new Vector3(k % 5 * 0.34f + (k > 4 ? 0.17f : 0f), k > 4 ? 0.46f : 0.16f, -2.4f), new Vector3(k % 5 * 0.34f + (k > 4 ? 0.17f : 0f), k > 4 ? 0.46f : 0.16f, 2.4f), 0.3f, 0.3f);
        }
    }

    void Sack(float x, float z, float turn)
    {
        var was = m.Within(x, 0f, z, turn);
        m.Use(CastleStuff.Cloth, new Color32(190, 172, 134, 255), CastleSeen.Close);
        m.Loft(new[] { new Vector3(0f, 0.02f, 0f), new Vector3(0f, 0.32f, 0f), new Vector3(0.03f, 0.62f, 0f), new Vector3(0.05f, 0.76f, 0f) }, new[] { new Vector2(0.27f, 0.24f), new Vector2(0.31f, 0.27f), new Vector2(0.2f, 0.17f), new Vector2(0.09f, 0.08f) }, 8);
        m.Set(was);
    }

    void Crane(Vector2 at)
    {
        things.At(at.x, at.y, 90f);
        m.Use(CastleStuff.Planks, new Color32(124, 98, 70, 255), CastleSeen.Wide);
        m.Box(-1.9f, 1.9f, 0f, 3.6f, -4.4f, -0.8f, CastleMason.Side.Under);
        m.Use(CastleStuff.Tile, new Color32(142, 82, 58, 255), CastleSeen.Wide);
        m.Pavilion(-2.2f, 2.2f, -4.7f, -0.5f, 3.6f, 6.4f, 1.9f, 1.8f);
        m.solid = false;
        m.Use(CastleStuff.Timber, CastleThings.Oak, CastleSeen.Wide);
        for (int s = -1; s <= 1; s += 2) m.Beam(new Vector3(s * 0.5f, 2.6f, -1f), new Vector3(s * 0.12f, 9.4f, 5.6f), 0.26f, 0.32f);
        m.Beam(new Vector3(0f, 5.8f, -2.6f), new Vector3(0f, 9.2f, 5.2f), 0.14f, 0.14f);
        m.Use(CastleStuff.Straw, new Color32(170, 148, 108, 255), CastleSeen.Close);
        m.Beam(new Vector3(0f, 9.3f, 5.6f), new Vector3(0f, 3.4f, 5.6f), 0.06f, 0.06f);
        things.Crate(0f, 5.6f, 2.7f, 0.9f);
        m.solid = true;
    }
}
