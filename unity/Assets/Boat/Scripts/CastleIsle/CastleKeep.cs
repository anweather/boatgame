using UnityEngine;
using static CastleShape;

// The castle on the island's spur (#1823), copied from the user's tenshu.py and valley.py and made to a walker's measure: a leaning base of fitted stone growing out of the granite, a wall with a tower at each corner, the gatehouse over the steps up from the pond, and the keep: four storeys on a stone foot, each a step narrower, a hall open through three of them with the stairs round it, and a gallery round the top one. Drawn in the court's frame: x east, z north, the court's floor at 0.
public sealed class CastleKeep
{
    public const float Foot = 6f, Storey = 4.6f, Hall = 2.9f, Slab = 0.3f, GateZ = 6f, GateDown = -3.2f, BackZ = 22f;
    public static readonly float[] HalfA = { 10f, 8.4f, 6.7f, 4.9f }, HalfB = { 9f, 7.5f, 5.9f, 4.4f };
    public static readonly Vector2 Court = new(33f, 34f);
    public readonly CastleShape near = new();
    readonly System.Func<Vector2, float> ground;
    static readonly Color tile = CastleColours.Slate, trim = CastleColours.Red;

    public static Vector2 Middle => (CastleIslePlan.CourtMin + CastleIslePlan.CourtMax) * 0.5f;

    public static Vector3 KeepAt => new(2f, 0f, 0f);

    public static float Floor(int storey) => Foot + storey * Storey;

    public CastleKeep(System.Func<Vector2, float> ground)
    {
        this.ground = ground;
        near.fine = new CastleShape { firm = false };
        near.Frame(new Vector3(Middle.x, CastleIslePlan.CourtHigh, Middle.y));
        Base();
        Ring();
        Gatehouse();
        near.Frame(new Vector3(Middle.x + KeepAt.x, CastleIslePlan.CourtHigh, Middle.y + KeepAt.z));
        Keep();
    }

    float Under(float x, float z)
    {
        float low = 0f;
        for (int k = 0; k < 9; k++) low = Mathf.Min(low, ground(new Vector2(Middle.x + x + (k % 3 - 1) * 2f, Middle.y + z + (k / 3 - 1) * 2f)) - CastleIslePlan.CourtHigh);
        return low - 1.2f;
    }

    static float Lean(float depth) => 0.16f * depth + 0.012f * depth * depth;

    void Batter(Vector3 from, Vector3 to, Vector3 out_, float top, System.Func<float, float, float> under, bool cornered0, bool cornered1)
    {
        float l = (to - from).magnitude;
        int n = Mathf.Max(1, Mathf.CeilToInt(l / 5f));
        var along = (to - from) / l;
        const int Rows = 5;
        for (int k = 0; k < n; k++)
        {
            Vector3 a = Vector3.Lerp(from, to, k / (float)n), b = Vector3.Lerp(from, to, (k + 1f) / n);
            float da = top - under(a.x, a.z), db = top - under(b.x, b.z);
            for (int r = 0; r < Rows; r++)
            {
                Vector3 P(Vector3 p, float deep, float share, float corner) => p + out_ * Lean(deep * share) + along * (corner * Lean(deep * share)) + V(0f, top - deep * share, 0f);
                float s0 = r / (float)Rows, s1 = (r + 1f) / Rows, ca = k == 0 && cornered0 ? -1f : 0f, cb = k == n - 1 && cornered1 ? 1f : 0f;
                near.Quad(P(a, da, s1, ca), P(b, db, s1, cb), P(b, db, s0, cb), P(a, da, s0, ca), CastleIsleStuff.Stone, CastleColours.Granite * (0.94f + 0.06f * (1f - s0)), out_ + Vector3.up * 0.2f);
            }
        }
    }

    void Quoins(Vector3 corner, Vector3 a, Vector3 b, float top, float under)
    {
        const float High = 0.62f, Proud = 0.05f, Gap = 0.018f;
        float deep = top - under;
        int many = Mathf.CeilToInt(deep / High);
        for (int k = 0; k < many; k++)
        {
            float d0 = deep * k / many + Gap, d1 = deep * (k + 1f) / many - Gap, u = Seeded.Unit(CastleIsleRock.Seed, k + (int)(corner.x * 7f + corner.z * 13f) + 900, 341), longs = 1.35f + 0.5f * u, shorts = 0.66f + 0.2f * u;
            var c = CastleColours.Granite * (0.86f + 0.2f * u);
            Face(corner, a, b, top, d0, d1, k % 2 == 0 ? longs : shorts, Proud, c);
            Face(corner, b, a, top, d0, d1, k % 2 == 0 ? shorts : longs, Proud, c);
        }
    }

    void Face(Vector3 corner, Vector3 out_, Vector3 other, float top, float d0, float d1, float long_, float proud, Color c)
    {
        Vector3 P(float d, float back, float off) => corner + out_ * (Lean(d) + off) + other * (Lean(d) + proud - back) + V(0f, top - d, 0f);
        near.Quad(P(d1, 0f, proud), P(d1, long_, proud), P(d0, long_, proud), P(d0, 0f, proud), CastleIsleStuff.Block, c, out_ + Vector3.up * 0.2f);
        near.Quad(P(d1, long_, proud), P(d1, long_, -0.05f), P(d0, long_, -0.05f), P(d0, long_, proud), CastleIsleStuff.Block, c * 0.5f, -other);
        near.Quad(P(d0, 0f, proud), P(d0, long_, proud), P(d0, long_, -0.05f), P(d0, 0f, -0.05f), CastleIsleStuff.Block, c * 0.9f, Vector3.up);
    }

    void Base()
    {
        float x = Court.x, z = Court.y, y = 0.05f;
        Batter(V(-x, 0f, -z), V(-x, 0f, GateZ - 3.4f), Vector3.left, y, Under, true, false);
        Batter(V(-x, 0f, GateZ + 3.4f), V(-x, 0f, z), Vector3.left, y, Under, false, true);
        Batter(V(x, 0f, -z), V(x, 0f, z), Vector3.right, y, Under, true, true);
        Batter(V(-x, 0f, -z), V(x, 0f, -z), Vector3.back, y, Under, true, true);
        Batter(V(-x, 0f, z), V(x, 0f, z), Vector3.forward, y, Under, true, true);
        foreach (float s in new[] { -1f, 1f })
            foreach (float t in new[] { -1f, 1f }) Quoins(V(s * x, 0f, t * z), V(s, 0f, 0f), V(0f, 0f, t), y, Under(s * x, t * z));
    }

    void Run(bool alongX, float line, float from, float to)
    {
        const float High = 2.5f, Thick = 0.44f;
        int n = Mathf.Max(1, Mathf.RoundToInt((to - from) / 3.2f));
        var holes = new Hole[n];
        for (int k = 0; k < n; k++) holes[k] = new Hole(from + (k + 0.5f) * (to - from) / n, k % 2 == 0 ? 0.34f : 0.26f, 1.15f, k % 2 == 0 ? 0.34f : 0.62f);
        near.Wall(alongX, line, from, to, 0f, High, Thick, CastleIsleStuff.Plaster, CastleColours.White, holes);
        near.Wall(alongX, line, from, to, 0f, 0.62f, Thick + 0.08f, CastleIsleStuff.Stone, CastleColours.Granite);
        foreach (int s in new[] { -1, 1 })
        {
            Vector3 P(float a, float off, float h) => alongX ? V(a, h, line + s * off) : V(line + s * off, h, a);
            near.Quad(P(from, 0.62f, High - 0.02f), P(to, 0.62f, High - 0.02f), P(to, 0f, High + 0.42f), P(from, 0f, High + 0.42f), CastleIsleStuff.Tile, tile, Vector3.up);
            near.Quad(P(from, 0.62f, High - 0.14f), P(to, 0.62f, High - 0.14f), P(to, 0.62f, High - 0.02f), P(from, 0.62f, High - 0.02f), CastleIsleStuff.Edge, tile, P(0f, 1f, 0f) - P(0f, 0f, 0f));
            near.Quad(P(from, 0.62f, High - 0.14f), P(to, 0.62f, High - 0.14f), P(to, 0.2f, High - 0.1f), P(from, 0.2f, High - 0.1f), CastleIsleStuff.Boards, CastleColours.White * 0.9f, Vector3.down);
        }
        if (alongX) near.Box(from, to, High + 0.36f, High + 0.58f, line - 0.11f, line + 0.11f, CastleIsleStuff.Ridge, CastleColours.Ridge, Sides.Lid, false);
        else near.Box(line - 0.11f, line + 0.11f, High + 0.36f, High + 0.58f, from, to, CastleIsleStuff.Ridge, CastleColours.Ridge, Sides.Lid, false);
    }

    void Ring()
    {
        near.Weathered(0.6f, 2.4f);
        float x = Court.x - 0.5f, z = Court.y - 0.5f, t = 4.6f;
        Run(true, -z, -x + 2f * t, x - 2f * t);
        Run(true, z, -x + 2f * t, x - 2f * t);
        Run(false, -x, -z + 2f * t, GateZ - 5.2f);
        Run(false, -x, GateZ + 5.2f, z - 2f * t);
        Run(false, x, -z + 2f * t, BackZ - 1.6f);
        Run(false, x, BackZ + 1.6f, z - 2f * t);
        Tower(-x + t, -z + t, t, 2, true);
        Tower(x - t, -z + t, t - 0.4f, 1, false);
        Tower(-x + t, z - t, t, 2, false);
        Tower(x - t, z - t, t - 0.4f, 1, true);
        foreach (float s in new[] { -1.45f, 1.45f }) near.Box(x - 0.24f, x + 0.24f, 0f, 3.3f, BackZ + s - 0.2f, BackZ + s + 0.2f, CastleIsleStuff.Wood, CastleColours.Dark);
        near.Box(x - 0.2f, x + 0.2f, 2.75f, 3.15f, BackZ - 2f, BackZ + 2f, CastleIsleStuff.Wood, CastleColours.Dark, Sides.All, false);
        near.Crown(x, BackZ, 0.7f, 1.9f, 3.25f, 0.55f, 0.95f, tile, trim, 0.12f, false, false);
        foreach (float s in new[] { -1f, 1f }) near.Box(x - 1.45f, x - 0.1f, 0.1f, 2.7f, BackZ + s * 1.2f - 0.05f, BackZ + s * 1.2f + 0.05f, CastleIsleStuff.Boards, CastleColours.Cedar);
    }

    void Tower(float cx, float cz, float half, int storeys, bool doorSouth)
    {
        const float High = 3.1f;
        float inX = Mathf.Sign(-cx), inZ = Mathf.Sign(-cz);
        for (int l = 0; l < storeys; l++)
        {
            float h = half - 1.1f * l, y = l * (High + 0.35f), top = y + High;
            near.Weathered(y + 0.8f, top - 0.2f);
            near.Room(cx - h + 0.17f, cx + h - 0.17f, y - 0.1f, top + 0.2f, cz - h + 0.17f, cz + h - 0.17f, 0.4f);
            foreach (int s in new[] { -1, 1 }) TowerSides(cx, cz, h, y, top, s, l == 0 && s == inZ && doorSouth == (cz > 0f), l == 0 && s == inX && doorSouth != (cz > 0f));
            if (l + 1 < storeys)
            {
                near.Eaves(cx, cz, h + 1.05f, h + 1.05f, top - 0.35f, h - 1.12f, h - 1.12f, top + 0.62f, 0.3f, tile, trim);
                near.Box(cx - h + 0.2f, cx + h - 0.2f, top, top + 0.35f, cz - h + 0.2f, cz + h - 0.2f, CastleIsleStuff.Boards, CastleColours.Pale, Sides.Bottom, false);
            }
            else near.Crown(cx, cz, h, h * 0.96f, top - 0.2f, 1.15f, 2.6f, tile, trim, 0.4f);
        }
    }

    void TowerSides(float cx, float cz, float h, float y, float top, int s, bool doorAcross, bool doorAlong)
    {
        Hole[] Openings(float mid, bool door) => door ? new[] { new Hole(mid, 1.3f, 0f, 2.1f) } : new[] { new Hole(mid - h * 0.45f, 0.95f, 1f, 1.05f), new Hole(mid + h * 0.45f, 0.95f, 1f, 1.05f) };
        Hole[] a = Openings(cx, doorAcross), b = Openings(cz, doorAlong);
        near.Wall(true, cz + s * (h - 0.17f), cx - h, cx + h, y, top, 0.34f, CastleIsleStuff.Plaster, CastleColours.White, a);
        near.Wall(false, cx + s * (h - 0.17f), cz - h + 0.34f, cz + h - 0.34f, y, top, 0.34f, CastleIsleStuff.Plaster, CastleColours.White, b);
        foreach (var o in a) if (!o.Door) near.Bars(true, cz + s * (h - 0.17f), o, y, CastleColours.Dark);
        foreach (var o in b) if (!o.Door) near.Bars(false, cx + s * (h - 0.17f), o, y, CastleColours.Dark);
        near.firm = false;
        near.Wall(true, cz + s * (h + 0.02f), cx - h - 0.04f, cx + h + 0.04f, y + 0.02f, y + 0.8f, 0.05f, CastleIsleStuff.Boards, CastleColours.Dark, Doors(a));
        near.Wall(false, cx + s * (h + 0.02f), cz - h, cz + h, y + 0.02f, y + 0.8f, 0.05f, CastleIsleStuff.Boards, CastleColours.Dark, Doors(b));
        near.firm = true;
    }

    void Gatehouse()
    {
        near.Weathered(GateDown + 5f, GateDown + 7.2f);
        float x = -Court.x, z0 = GateZ - 3.4f, z1 = GateZ + 3.4f, floor = GateDown + 4.5f, a = 3.4f, mid = x + 2.6f;
        foreach (float s in new[] { -1f, 1f })
        {
            float inner = GateZ + s * 1.7f, outer = GateZ + s * 5.2f;
            near.Box(x - 0.6f, x + 6.4f, GateDown - 1f, floor - 0.35f, Mathf.Min(inner, outer), Mathf.Max(inner, outer), CastleIsleStuff.Stone, CastleColours.Granite, Sides.Round);
            near.Box(x + 0.4f, x + 0.8f, GateDown, floor - 0.35f, inner - (s > 0f ? 0.4f : 0f), inner + (s > 0f ? 0f : 0.4f), CastleIsleStuff.Wood, CastleColours.Dark);
            near.Box(x + 0.9f, x + 2.4f, GateDown + 0.08f, floor - 0.6f, inner - (s > 0f ? 0.12f : 0f), inner + (s > 0f ? 0f : 0.12f), CastleIsleStuff.Boards, CastleColours.Cedar);
            near.Box(x + 6.4f, x + 14f, GateDown - 1f, 0.02f, Mathf.Min(inner, inner + s * 1.5f), Mathf.Max(inner, inner + s * 1.5f), CastleIsleStuff.Stone, CastleColours.Granite);
        }
        near.Box(x + 0.4f, x + 0.8f, floor - 0.95f, floor - 0.35f, GateZ - 1.7f, GateZ + 1.7f, CastleIsleStuff.Wood, CastleColours.Dark);
        near.Box(x - 0.8f, x + 6.6f, floor - 0.35f, floor, GateZ - 5.4f, GateZ + 5.4f, CastleIsleStuff.Boards, CastleColours.Pale);
        near.Box(x - 4.2f, x + 1.25f, GateDown - 6f, GateDown + 0.02f, GateZ - 2.6f, GateZ + 2.6f, CastleIsleStuff.Stone, CastleColours.Granite, Sides.Lid);
        near.Stairs(x + 1.2f, x + 14f, GateZ - 1.68f, GateZ + 1.68f, GateDown, 0f, CastleIsleStuff.Stone, CastleColours.Granite * 1.05f, 0.2f);
        float top = floor + 3f;
        near.Room(mid - a, mid + a, floor - 0.05f, top + 0.3f, GateZ - 5f, GateZ + 5f, 0.4f);
        near.Room(x + 0.2f, x + 6.4f, GateDown - 0.5f, floor - 0.3f, GateZ - 1.75f, GateZ + 1.75f, 0.5f);
        for (int s = -1; s <= 1; s += 2)
        {
            var w = new[] { new Hole(GateZ - 3.2f, 1.1f, 1f, 1f), new Hole(GateZ, 1.1f, 1f, 1f), new Hole(GateZ + 3.2f, 1.1f, 1f, 1f) };
            near.Wall(false, mid + s * a, GateZ - 5f, GateZ + 5f, floor, top, 0.32f, CastleIsleStuff.Plaster, CastleColours.White, w);
            foreach (var h in w) near.Bars(false, mid + s * a, h, floor, CastleColours.Dark);
            var e = s > 0 ? new[] { new Hole(mid + 1.6f, 1.2f, 0f, 2.1f) } : new[] { new Hole(mid, 1.1f, 1f, 1f) };
            near.Wall(true, GateZ + s * 5f, mid - a, mid + a, floor, top, 0.32f, CastleIsleStuff.Plaster, CastleColours.White, e);
        }
        near.Frame(new Vector3(Middle.x + mid, CastleIslePlan.CourtHigh, Middle.y + GateZ), 90f);
        near.Crown(0f, 0f, 5.1f, a + 0.1f, top - 0.15f, 1.3f, 3f, tile, trim, 0.42f, true);
        near.Frame(new Vector3(Middle.x, CastleIslePlan.CourtHigh, Middle.y));
        near.Stairs(mid + 1.6f - 0.7f + 4.2f, mid + 1.6f + 0.6f, GateZ + 5.2f, GateZ + 6.5f, 0f, floor, CastleIsleStuff.Stone, CastleColours.Granite, 0.2f);
        near.Box(mid + 0.9f, mid + 2.2f, -0.5f, floor, GateZ + 5.16f, GateZ + 6.5f, CastleIsleStuff.Stone, CastleColours.Granite);
    }

    void Keep()
    {
        float a = HalfA[0] + 0.5f, b = HalfB[0] + 0.5f;
        System.Func<float, float, float> flat = (x, z) => -0.6f;
        Batter(V(-a, 0f, -b), V(-a, 0f, b), Vector3.left, Foot, flat, true, true);
        Batter(V(a, 0f, -b), V(a, 0f, b), Vector3.right, Foot, flat, true, true);
        Batter(V(-a, 0f, -b), V(a, 0f, -b), Vector3.back, Foot, flat, true, true);
        Batter(V(-a, 0f, b), V(a, 0f, b), Vector3.forward, Foot, flat, true, true);
        foreach (float s in new[] { -1f, 1f })
            foreach (float t in new[] { -1f, 1f }) Quoins(V(s * a, 0f, t * b), V(s, 0f, 0f), V(0f, 0f, t), Foot, -0.6f);
        near.Quad(V(-a, Foot, -b), V(a, Foot, -b), V(a, Foot, b), V(-a, Foot, b), CastleIsleStuff.Boards, CastleColours.Pale, Vector3.up);
        near.Solid(-a, a, -1f, Foot, -b, b);
        near.Solid(-a - Lean(Foot) * 0.6f, a + Lean(Foot) * 0.6f, -1f, 2.4f, -b - Lean(Foot) * 0.6f, b + Lean(Foot) * 0.6f);
        Porch(a);
        for (int l = 0; l < 4; l++) StoreyOf(l);
        for (int l = 0; l < 3; l++) Climb(l);
        foreach (float x in new[] { -Hall - 0.2f, Hall + 0.2f })
            foreach (float z in new[] { -Hall - 1.75f, Hall + 1.75f }) near.Box(x - 0.2f, x + 0.2f, Foot, Floor(3) - Slab, z - 0.2f, z + 0.2f, CastleIsleStuff.Wood, CastleColours.Dark, Sides.Round);
    }

    void Porch(float a)
    {
        near.Weathered(0f, -1f);
        near.Stairs(-a - 10.8f, -a - 1.2f, -1.9f, 1.9f, 0f, Foot, CastleIsleStuff.Stone, CastleColours.Granite * 1.06f, 0.2f);
        near.Box(-a - 1.2f, -a + 0.1f, -0.5f, Foot, -2.6f, 2.6f, CastleIsleStuff.Stone, CastleColours.Granite, Sides.Lid);
        foreach (float s in new[] { -1f, 1f })
        {
            near.Box(-a - 1.1f, -a - 0.8f, Foot, Foot + 2.9f, s * 2.2f - 0.15f, s * 2.2f + 0.15f, CastleIsleStuff.Wood, CastleColours.Dark);
            near.Box(-a - 1.15f, -a - 0.75f, Foot + 2.55f, Foot + 2.9f, -2.5f, 2.5f, CastleIsleStuff.Wood, CastleColours.Dark, Sides.All, false);
        }
        near.Gable(V(-a - 1.25f, Foot + 3.05f, 0f), 180f, 2.9f, 1.15f, 2.6f, true, tile, trim);
    }

    public static void Rooms(CastleShape s)
    {
        for (int l = 0; l < 4; l++) s.Room(-HalfA[l] + 0.2f, HalfA[l] - 0.2f, Floor(l) - Slab, Floor(l) + Storey - Slab + 0.05f, -HalfB[l] + 0.2f, HalfB[l] - 0.2f, l == 3 ? 0.55f : 0.34f);
    }

    void StoreyOf(int l)
    {
        float a = HalfA[l], b = HalfB[l], y = Floor(l), top = y + Storey - Slab;
        bool last = l == 3;
        near.Weathered(y + 0.9f, top - (last ? 0.35f : 0.75f));
        near.Room(-a + 0.2f, a - 0.2f, y - Slab, top + 0.05f, -b + 0.2f, b - 0.2f, last ? 0.55f : 0.34f);
        for (int s = -1; s <= 1; s += 2)
        {
            Hole[] x = Windows(a, l, l == 3), z = l == 0 && s < 0 ? new[] { new Hole(-5.6f, 1.3f, 1f, 1.25f), new Hole(0f, 2.2f, 0f, 2.4f), new Hole(5.6f, 1.3f, 1f, 1.25f) } : Windows(b, l, l == 3);
            near.Wall(true, s * (b - 0.2f), -a, a, y, top, 0.4f, CastleIsleStuff.Plaster, CastleColours.White, x);
            near.Wall(false, s * (a - 0.2f), -b + 0.4f, b - 0.4f, y, top, 0.4f, CastleIsleStuff.Plaster, CastleColours.White, z);
            foreach (var h in x) if (!h.Door) { near.Bars(true, s * (b - 0.2f), h, y, CastleColours.Dark, 6); Lit(true, s * (b - 0.31f), h, y, l); }
            foreach (var h in z) if (!h.Door) { near.Bars(false, s * (a - 0.2f), h, y, CastleColours.Dark, 6); Lit(false, s * (a - 0.31f), h, y, l); }
            near.firm = false;
            near.Wall(true, s * (b + 0.03f), -a - 0.06f, a + 0.06f, y + (l > 0 ? 0.4f : 0.02f), y + 0.95f, 0.06f, CastleIsleStuff.Boards, CastleColours.Dark, Doors(x));
            near.Wall(false, s * (a + 0.03f), -b, b, y + (l > 0 ? 0.4f : 0.02f), y + 0.95f, 0.06f, CastleIsleStuff.Boards, CastleColours.Dark, Doors(z));
            near.firm = true;
            Trimmed(true, s * (b + 0.06f), s, a + 0.06f, y + (l > 0 ? 0.4f : 0.02f), y + 0.95f, y, x);
            Trimmed(false, s * (a + 0.06f), s, b + 0.06f, y + (l > 0 ? 0.4f : 0.02f), y + 0.95f, y, z);
        }
        if (last)
        {
            Gallery(a, b, y);
            near.Crown(0f, 0f, a, b, top - 0.35f, 2.15f, 5f, tile, trim, 0.75f, true);
            foreach (float s in new[] { 90f, 270f }) near.Gable(V(0f, top + 0.2f, (s < 180f ? 1f : -1f) * (b + 1.15f)), s, 2.1f, 1.05f, 1.3f, true, tile, trim);
            near.Quad(V(-a, top, -b), V(a, top, -b), V(a, top, b), V(-a, top, b), CastleIsleStuff.Boards, CastleColours.Cedar, Vector3.down);
            return;
        }
        float na = HalfA[l + 1], nb = HalfB[l + 1], over = 1.9f - 0.1f * l;
        near.Eaves(0f, 0f, a + over, b + over, top - 0.75f, na - 0.02f, nb - 0.02f, top + Slab + (l == 2 ? 0f : 0.42f), 0.62f, tile, trim);
        if (l == 0)
        {
            foreach (float s in new[] { 0f, 180f }) near.Gable(V((s < 90f ? 1f : -1f) * (a + 0.75f), top - 0.15f, 0f), s, 3.4f, 2.9f, a + 0.75f - na, false, tile, trim);
            foreach (float s in new[] { 90f, 270f })
                foreach (float x in new[] { -4.4f, 4.4f }) near.Gable(V(x, top - 0.15f, (s < 180f ? 1f : -1f) * (b + 0.75f)), s, 2.3f, 1.9f, b + 0.75f - nb, false, tile, trim);
        }
        if (l == 1)
        {
            foreach (float s in new[] { 90f, 270f }) near.Gable(V(0f, top - 0.15f, (s < 180f ? 1f : -1f) * (b + 0.7f)), s, 3.4f, 2.7f, b + 0.7f - nb, false, tile, trim);
            foreach (float s in new[] { 0f, 180f }) near.Gable(V((s < 90f ? 1f : -1f) * (a + 0.8f), top + 0.1f, 0f), s, 2.5f, 1.05f, a + 0.8f - na, true, tile, trim);
        }
        Open(l, a, b, top);
    }

    void Trimmed(bool alongX, float line, float s, float half, float low, float high, float y, Hole[] holes)
    {
        var to = near.fine;
        var c = new Color(0.24f, 0.18f, 0.14f);
        void Bar(float from, float till, float y0, float y1, float thick, Color tint)
        {
            float a = Mathf.Min(line - s * 0.03f, line + s * thick), b = Mathf.Max(line - s * 0.03f, line + s * thick);
            if (alongX) to.Box(from, till, y0, y1, a, b, CastleIsleStuff.Wood, tint);
            else to.Box(a, b, y0, y1, from, till, CastleIsleStuff.Wood, tint);
        }
        bool Clear(float t) => System.Array.TrueForAll(holes, h => !h.Door || Mathf.Abs(t - h.mid) > h.wide * 0.5f + 0.08f);
        int many = Mathf.RoundToInt(2f * half / 0.55f);
        for (int k = 0; k <= many; k++) if (Clear(k * 2f * half / many - half)) Bar(k * 2f * half / many - half - 0.035f, k * 2f * half / many - half + 0.035f, low, high, 0.045f, c);
        for (int k = 0; k < many; k++) if (Clear((k + 0.5f) * 2f * half / many - half)) Bar(k * 2f * half / many - half, (k + 1f) * 2f * half / many - half, high - 0.02f, high + 0.09f, 0.075f, c * 1.2f);
        foreach (var h in holes)
        {
            if (h.Door) continue;
            float l = h.mid - h.wide * 0.5f, r = h.mid + h.wide * 0.5f, foot = y + h.sill, head = foot + h.high;
            Bar(l - 0.1f, r + 0.1f, foot - 0.1f, foot, 0.10f, c);
            Bar(l - 0.12f, r + 0.12f, head, head + 0.12f, 0.12f, c);
            Bar(l - 0.1f, l, foot, head, 0.06f, c);
            Bar(r, r + 0.1f, foot, head, 0.06f, c);
        }
    }

    static Hole[] Doors(Hole[] all) => System.Array.FindAll(all, h => h.Door);

    static Hole[] Windows(float half, int l, bool last)
    {
        if (last) return new[] { new Hole(-half * 0.62f, 1.3f, 0.95f, 1.35f), new Hole(0f, 1.5f, 0f, 2.25f), new Hole(half * 0.62f, 1.3f, 0.95f, 1.35f) };
        int n = l == 0 ? 4 : l == 1 ? 4 : 3;
        var w = new Hole[n];
        for (int k = 0; k < n; k++) w[k] = new Hole(((k + 0.5f) / n * 2f - 1f) * (half - 0.9f), 1.25f, 1.1f, 1.2f);
        return w;
    }

    void Lit(bool alongX, float line, Hole h, float y, int l)
    {
        if (l == 3 || (Mathf.RoundToInt(h.mid * 2f) + l) % 2 == 0) return;
        float low = y + h.sill, a = h.mid - h.wide * 0.5f, b = h.mid + h.wide * 0.5f;
        if (alongX) near.Box(a, b, low, low + h.high, line - 0.02f, line + 0.02f, CastleIsleStuff.Paper, CastleColours.Paper, Sides.North | Sides.South, false);
        else near.Box(line - 0.02f, line + 0.02f, low, low + h.high, a, b, CastleIsleStuff.Paper, CastleColours.Paper, Sides.East | Sides.West, false);
    }

    void Open(int l, float a, float b, float y)
    {
        float top = y + Slab, side = l % 2 == 0 ? 1f : -1f, strip = Hall + 1.5f;
        void Plate(float x0, float x1, float z0, float z1)
        {
            near.Box(x0, x1, y, top, z0, z1, CastleIsleStuff.Boards, CastleColours.Pale, Sides.Bottom);
            near.Quad(V(x0, top, z0), V(x1, top, z0), V(x1, top, z1), V(x0, top, z1), CastleIsleStuff.Mat, CastleColours.Mat, Vector3.up);
        }
        float na = HalfA[l + 1], nb = HalfB[l + 1];
        a = Mathf.Max(a - 0.4f, na);
        b = Mathf.Max(b - 0.4f, nb);
        Plate(-a, -Hall, -b, b);
        Plate(Hall, a, -b, b);
        Plate(-Hall, Hall, side > 0f ? -b : -b, side > 0f ? (l == 2 ? strip - 1.5f : -Hall) : -strip);
        Plate(-Hall, Hall, side > 0f ? strip : (l == 2 ? -strip + 1.5f : Hall), b);
        foreach (float x in new[] { -Hall, Hall }) near.Box(x - 0.06f, x + 0.06f, y - 0.05f, top + 0.03f, -strip, strip, CastleIsleStuff.Wood, CastleColours.Dark, Sides.East | Sides.West | Sides.Top, false);
    }

    void Climb(int l)
    {
        float side = l % 2 == 0 ? 1f : -1f, z0 = side > 0f ? Hall + 0.15f : -Hall - 1.35f, z1 = z0 + 1.2f, low = Floor(l), high = Floor(l + 1), strip = Hall + 1.5f;
        near.Stairs(-side * Hall, side * Hall, z0, z1, low, high, CastleIsleStuff.Wood, CastleColours.Cedar, 0.215f, true);
        var c = CastleColours.Red;
        near.Rail(V(-side * (Hall - 0.6f), low + 0.35f, z0), V(side * Hall, high, z0), 0.95f, CastleIsleStuff.Lacquer, c, 1.2f);
        near.Rail(V(-side * (Hall - 0.6f), low + 0.35f, z1), V(side * Hall, high, z1), 0.95f, CastleIsleStuff.Lacquer, c, 1.2f);
        float from = -side * (Hall + 0.03f);
        near.Rail(V(from, high, side * strip), V(from, high, side * Hall), 0.95f, CastleIsleStuff.Lacquer, c);
        near.Rail(V(-Hall, high, side * (strip + 0.03f)), V(Hall, high, side * (strip + 0.03f)), 0.95f, CastleIsleStuff.Lacquer, c);
        if (l == 2)
        {
            near.Rail(V(-Hall, high, side * (Hall - 0.03f)), V(Hall, high, side * (Hall - 0.03f)), 0.95f, CastleIsleStuff.Lacquer, c);
            return;
        }
        near.Rail(V(-Hall, high, -side * (Hall + 0.03f)), V(Hall, high, -side * (Hall + 0.03f)), 0.95f, CastleIsleStuff.Lacquer, c);
        foreach (float x in new[] { -Hall - 0.03f, Hall + 0.03f }) near.Rail(V(x, high, -Hall), V(x, high, Hall), 0.95f, CastleIsleStuff.Lacquer, c);
    }

    void Gallery(float a, float b, float y)
    {
        float w = 1.25f, top = y - 0.02f;
        near.Box(-a - w, a + w, top - 0.18f, top, -b - w, -b + 0.05f, CastleIsleStuff.Boards, CastleColours.Cedar);
        near.Box(-a - w, a + w, top - 0.18f, top, b - 0.05f, b + w, CastleIsleStuff.Boards, CastleColours.Cedar);
        near.Box(-a - w, -a + 0.05f, top - 0.18f, top, -b, b, CastleIsleStuff.Boards, CastleColours.Cedar);
        near.Box(a - 0.05f, a + w, top - 0.18f, top, -b, b, CastleIsleStuff.Boards, CastleColours.Cedar);
        float x = a + w - 0.12f, z = b + w - 0.12f;
        foreach (float s in new[] { -1f, 1f })
        {
            near.Rail(V(-x, top, s * z), V(x, top, s * z), 0.95f, CastleIsleStuff.Lacquer, CastleColours.Red, 1.3f, 0.06f);
            near.Rail(V(s * x, top, -z), V(s * x, top, z), 0.95f, CastleIsleStuff.Lacquer, CastleColours.Red, 1.3f, 0.06f);
        }
    }
}
