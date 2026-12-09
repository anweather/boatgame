using System.Collections.Generic;
using UnityEngine;

// How a village house is dressed (C145, the villages' house variety): its walling (bare rubble laid stone by stone, limewashed or cob render, logs, boards, or rubble below and logs above), its door and windows (more of them on a lived-in house, a second row on a tall one, few on a barn), and for a rubble house its faces as stones in rough courses with long and short quoins at the corners, a lintel over each opening and a sill under each window; for a turf roof, grass grown on it. The kit draws the walls behind and the render (QuarterPieces.Cottage); the stones and the grass go in the ground's scatter.
public enum VillageWalling { Rubble, Limewash, Cob, Log, Plank, RubbleAndLog }

public static class CottageDress
{
    public const float Window = 0.7f, Sill = 0.95f, WindowHigh = 0.75f, DoorWide = 0.9f, DoorHigh = 1.85f, Storey = 2.6f, LogFrom = 1.6f;

    static float U(int a, int b, int c) => 0.5f + 0.5f * TestGround.Hash(a, b, c);

    static float H(int a, int b, int c) => TestGround.Hash(a, b, c);

    public static bool Boards(VillageWalling w) => w is VillageWalling.Log or VillageWalling.Plank;

    public static string Look(VillageWalling w, int seed) => w switch
    {
        VillageWalling.Rubble => CityLooks.Damp,
        VillageWalling.Limewash => U(seed, 4, 901) < 0.55f ? CityLooks.Limewash : CityLooks.OldLimewash,
        VillageWalling.Cob => CityLooks.Cob,
        VillageWalling.Log => CityLooks.Log,
        VillageWalling.RubbleAndLog => CityLooks.Damp,
        _ => CityLooks.WornPlank,
    };

    public static float Thick(VillageWalling w) => Boards(w) ? 0.12f : 0.5f;

    public static float DoorAt(VillageHouse h) => Mathf.Lerp(0.5f, Mathf.Max(0.5f, h.wide - 1.5f), U(h.seed, 3, 705));

    public static List<(int side, KitOpening o)> Openings(VillageHouse h, float doorAt)
    {
        var list = new List<(int, KitOpening)> { (0, new KitOpening(doorAt, DoorWide, DoorHigh)) };
        float t = Thick(h.walling);
        int seed = h.seed;
        if (!h.chimney)
        {
            if (h.wide > 4f) list.Add((0, new KitOpening(doorAt > h.wide * 0.5f ? 0.6f : h.wide - 1.1f, 0.45f, 0.4f, 1.3f)));
            return list;
        }
        bool tall = h.eaves > Storey + 1f;
        float window = Window + 0.15f * H(seed, 1, 701);
        var front = new List<float>();
        void Fill(float from, float to)
        {
            float room = to - from;
            if (room < window + 0.2f) return;
            int count = room > 2f * window + 1.6f ? 2 : 1;
            for (int i = 0; i < count; i++) front.Add(from + room * (i + 0.5f) / count - window * 0.5f);
        }
        Fill(0.45f, doorAt - 0.35f);
        Fill(doorAt + DoorWide + 0.35f, h.wide - 0.45f);
        foreach (float x in front)
        {
            list.Add((0, new KitOpening(x, window, WindowHigh, Sill)));
            if (tall) list.Add((0, new KitOpening(x, window * 0.9f, WindowHigh * 0.85f, Storey + Sill * 0.6f)));
        }
        if (tall) list.Add((0, new KitOpening(doorAt + 0.05f, window * 0.9f, WindowHigh * 0.85f, Storey + Sill * 0.6f)));
        if (h.wide > 5f && U(seed, 5, 703) < 0.7f) list.Add((1, new KitOpening(h.wide * (0.3f + 0.4f * U(seed, 6, 703)) - 0.25f, 0.5f, 0.55f, Sill + 0.15f)));
        float end = h.deep - 2f * t;
        list.Add((U(seed, 7, 703) < 0.5f ? 2 : 3, new KitOpening(end * 0.5f - 0.27f, 0.55f, 0.55f, Sill + 0.15f)));
        return list;
    }

    public static KitOpening[] On(List<(int side, KitOpening o)> all, int side) => all.FindAll(p => p.side == side).ConvertAll(p => p.o).ToArray();

    public static Vector2 Corner(VillageHouse h) => h.at - h.Across * (h.wide * 0.5f) + h.front * (h.deep * 0.5f);

    public static void Scatter(TestGroundScatter s, IEnumerable<VillageHouse> houses)
    {
        foreach (var h in houses)
        {
            if (h.walling is VillageWalling.Rubble or VillageWalling.RubbleAndLog) Faces(s, h);
            if (h.roof == CityLooks.Turf) Grass(s, h);
        }
    }

    static Vector3 World(VillageHouse h, Vector3 local)
    {
        var c = Corner(h);
        return new Vector3(c.x, h.floor, c.y) + Quaternion.Euler(0f, h.Turn, 0f) * local;
    }

    static void Faces(TestGroundScatter s, VillageHouse h)
    {
        var openings = Openings(h, DoorAt(h));
        float t = Thick(h.walling);
        float top = h.walling == VillageWalling.RubbleAndLog ? Mathf.Min(h.eaves, LogFrom) : h.eaves;
        bool gabled = h.roof != CityLooks.Thatch && !h.lean;
        float houseTone = 0.25f * H(h.seed, 9, 911);
        for (int side = 0; side < 4; side++)
        {
            bool alongX = side < 2;
            float length = alongX ? h.wide : h.deep;
            float shift = alongX ? 0f : t;
            var holes = new List<KitOpening>();
            foreach (var (sd, o) in openings) if (sd == side) holes.Add(new KitOpening(o.at + shift, o.wide, o.high, o.sill));
            bool end = !alongX && gabled && h.walling == VillageWalling.Rubble;
            float y = -QuarterPieces.Sunk;
            int row = 0;
            while (true)
            {
                float course = Mathf.Lerp(0.1f, 0.21f, U(row, h.seed * 4 + side, 921)) * (row == 0 ? 1.4f : 1f);
                float ceiling = end ? top + h.rise : top;
                if (ceiling - y < 0.05f) break;
                course = Mathf.Min(course, ceiling - y);
                bool quoinLong = (row + side) % 2 == 0;
                float x = -0.06f, last = length + 0.06f;
                int k = 0;
                while (last - x > 0.01f)
                {
                    int id = row * 211 + k++;
                    bool first = k == 1;
                    float size = first ? (quoinLong ? 0.55f : 0.28f) : Mathf.Lerp(0.18f, 0.5f, Mathf.Pow(U(id, h.seed * 4 + side, 923), 1.6f));
                    float from = x, to = x + size;
                    if (last - to < 0.15f) to = last;
                    x = to;
                    float lift = end ? h.rise * (1f - Mathf.Abs((from + to) * 0.5f - length * 0.5f) / (length * 0.5f + 0.35f)) : 0f;
                    if (y + course * 0.5f > top + lift - 0.02f) continue;
                    float high = course * (0.84f + 0.16f * U(id, h.seed, 925));
                    Cut(s, h, side, holes, from, to, y, high, row == 0, id, houseTone, length, t);
                }
                y += course;
                row++;
            }
            foreach (var o in holes)
            {
                float lintel = o.sill + o.high;
                Stone(s, h, side, o.at - 0.18f, o.at + o.wide + 0.18f, lintel, 0.2f, 0.06f, 0.4f, 0.75f + 0.2f * houseTone, length, t);
                if (!o.IsDoor) Stone(s, h, side, o.at - 0.06f, o.at + o.wide + 0.06f, o.sill - 0.08f, 0.08f, 0.09f, 0.3f, 0.8f, length, t);
            }
        }
    }

    static void Cut(TestGroundScatter s, VillageHouse h, int side, List<KitOpening> holes, float from, float to, float y, float high, bool foot, int id, float houseTone, float length, float t)
    {
        var pieces = new List<(float, float)> { (from, to) };
        foreach (var o in holes)
        {
            float lo = o.sill, hi = o.sill + o.high + 0.2f;
            if (y + high <= lo + 0.02f || y >= hi - 0.02f) continue;
            var next = new List<(float, float)>();
            foreach (var (a, b) in pieces)
            {
                if (b <= o.at || a >= o.at + o.wide) { next.Add((a, b)); continue; }
                if (a < o.at) next.Add((a, o.at));
                if (b > o.at + o.wide) next.Add((o.at + o.wide, b));
            }
            pieces = next;
        }
        float tone = Mathf.Clamp01(U(id, h.seed * 4 + side, 927) * 0.75f + houseTone);
        float proud = 0.035f + 0.02f * U(id, h.seed, 929) + (foot ? 0.08f : 0f);
        foreach (var (a, b) in pieces)
            if (b - a > 0.07f) Stone(s, h, side, a, b, y, high, proud, foot ? 0.34f : 0.2f, tone, length, t);
    }

    static void Stone(TestGroundScatter s, VillageHouse h, int side, float from, float to, float y, float high, float proud, float depth, float tone, float length, float t)
    {
        float mid = (from + to) * 0.5f;
        float into = depth * 0.5f - proud;
        Vector3 local = side switch
        {
            0 => new Vector3(mid, 0f, into),
            1 => new Vector3(mid, 0f, h.deep - into),
            2 => new Vector3(into, 0f, mid),
            _ => new Vector3(h.wide - into, 0f, mid),
        };
        local.y = y + high * 0.5f;
        var w = World(h, local);
        float turn = h.Turn + (side < 2 ? 0f : -90f) + 2.5f * H((int)(mid * 97f), side, 931);
        s.stones.Add(new TestStone(new Vector3(w.x, w.y + high * 0.35f, w.z), (to - from) * 0.97f, high / Mathf.Max(0.05f, (to - from) * 0.97f), turn, tone, TestGroundScatter.Shapes + Mathf.Abs((int)(mid * 31f) + side) % TestGroundScatter.Slabs, depth));
    }

    static void Grass(TestGroundScatter s, VillageHouse h)
    {
        float span = h.deep * 0.5f + 0.35f;
        int n = 0;
        for (float x = -0.2f; x < h.wide + 0.2f; x += 0.42f)
            for (float d = 0.1f; d < span - 0.1f; d += 0.42f)
                for (int side = -1; side <= 1; side += 2)
                {
                    n++;
                    float u = U(n, h.seed, 941), v = U(n, h.seed, 943);
                    if (u < 0.25f) continue;
                    float along = x + 0.3f * H(n, h.seed, 945), down = d + 0.3f * H(n, h.seed, 947);
                    float z = h.deep * 0.5f + side * (span - down);
                    float y = h.eaves - 0.05f + h.rise * down / span + 0.08f;
                    var w = World(h, new Vector3(along, y, z));
                    var kind = v < 0.08f ? TestTuftKind.Fern : TestTuftKind.Tussock;
                    s.tufts.Add(new TestTuft(w, 0.3f + 0.35f * v, 0.18f + 0.3f * u, 360f * u, 0.15f + 0.75f * v, kind));
                }
    }
}
