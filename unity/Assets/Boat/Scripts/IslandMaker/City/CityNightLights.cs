// A town's own night laid on its plan (#1671): each row of its night look (NightLook.rows, NightRow) as lights, each a place, a colour (its alpha the light's size over a common lamp's), the hours after dark it is lit from and until, and how it moves (depth, period, phase, lift; Boat/Far Lights draws by the same sums as BrightAt and LiftAt). A row along the ways lays a lamp every so far, joined ways never two within half of that; a row on buildings lays one over each floor (or several along it), no two of those buildings nearer than the row's every; a doubled light has a second one mirrored under the sea's level, drawn only near and on calm water (DoubleSeen). The rows are laid in their order till Most, their spacing let out where a row alone would pass its own most, so a town has no more lights than the most a town had before. The same for every machine: the plan and the hour alone.
using System.Collections.Generic;
using UnityEngine;

public readonly struct NightLight
{
    public readonly Vector3 at;
    public readonly Color colour;
    public readonly Vector2 hours;
    public readonly Vector4 moves;
    public readonly int row;

    public NightLight(Vector3 at, Color colour, Vector2 hours, Vector4 moves, int row)
    {
        this.at = at;
        this.colour = colour;
        this.hours = hours;
        this.moves = moves;
        this.row = row;
    }
}

public static class CityNightLights
{
    public const int Most = 300, Salt = 1671;
    public const float DoubleDim = 0.55f, DoubleTo = 4000f, DoubleGone = 6500f, DaySeconds = 1200f, Second = 2.7f, SecondShare = 0.35f;

    public static float BrightAt(Vector4 moves, float seconds)
    {
        if (moves.x <= 0f || moves.y <= 0f) return 1f;
        float turn = seconds / moves.y + moves.z;
        float wave = Mathf.Sin(2f * Mathf.PI * turn) + SecondShare * Mathf.Sin(2f * Mathf.PI * turn * Second);
        return 1f - moves.x * (0.5f + 0.5f * wave / (1f + SecondShare));
    }

    public static float LiftAt(Vector4 moves, float seconds) => moves.y <= 0f ? 0f : moves.w * Mathf.Sin(2f * Mathf.PI * (seconds / moves.y + moves.z));

    public static float DoubleSeen(float away) => Mathf.Clamp01((DoubleGone - away) / (DoubleGone - DoubleTo));

    public static float SecondsOf(float hour) => hour / 24f * DaySeconds;

    public static List<NightLight> Of(CityPlan plan, System.Func<Vector2, float> ground, float seaLevel, CityNight night)
    {
        var laid = new List<NightLight>();
        for (int r = 0; r < night.look.rows.Length; r++)
        {
            var row = night.look.rows[r];
            var places = Places(plan, row, ground, seaLevel);
            int each = row.doubled ? 2 : 1, room = Mathf.Min(row.most, (Most - laid.Count) / each);
            float low = float.MaxValue, high = float.MinValue;
            foreach (var p in places)
            {
                low = Mathf.Min(low, p.y);
                high = Mathf.Max(high, p.y);
            }
            for (int i = 0; i < places.Count && i < room; i++)
            {
                var at = places[i];
                float outAt = Mathf.Lerp(row.outFrom, row.outTo, Mathf.InverseLerp(low, high, at.y));
                var hours = outAt >= 1f ? Vector2.zero : new Vector2(0f, Mathf.Max(0.05f, outAt * night.Long));
                float lift = row.move.lift;
                if (row.move.climbs)
                {
                    at = Foot(plan, at, ground, seaLevel);
                    lift = Mathf.Max(1f, (at.y - seaLevel - row.over) * 0.5f);
                    at.y = seaLevel + row.over + lift;
                }
                float phase = row.move.apart ? Seeded.Unit(Salt, Mathf.RoundToInt(at.x * 4f), Mathf.RoundToInt(at.z * 4f)) : (at.x + at.z) * row.move.ripple;
                var moves = new Vector4(row.move.depth, row.move.period, Mathf.Repeat(phase, 1f), lift);
                var colour = row.colour;
                colour.a = row.size;
                laid.Add(new NightLight(at, colour, hours, moves, r));
                if (!row.doubled) continue;
                var under = new Color(colour.r * DoubleDim, colour.g * DoubleDim, colour.b * DoubleDim, colour.a);
                laid.Add(new NightLight(new Vector3(at.x, 2f * seaLevel - at.y, at.z), under, hours, moves, r));
            }
        }
        return laid;
    }

    static List<Vector3> Places(CityPlan plan, NightRow row, System.Func<Vector2, float> ground, float seaLevel)
    {
        Vector3 Over(Vector2 p, float floor) => new(p.x, Mathf.Max(Mathf.Max(ground(p), seaLevel), floor) + row.over, p.y);
        var places = new List<Vector3>();
        switch (row.from)
        {
            case NightFrom.Ways:
                for (float every = row.every; ; every *= 1.12f)
                {
                    places.Clear();
                    foreach (var p in AlongWays(plan, row.of, every)) places.Add(new Vector3(p.x, Mathf.Max(ground(new Vector2(p.x, p.z)), seaLevel) + row.over, p.z));
                    if (places.Count <= row.most) return places;
                }
            case NightFrom.Things:
                foreach (var f in plan.furniture)
                    if (System.Array.IndexOf(row.of, f.kind) >= 0) places.Add(Over(f.at, float.NegativeInfinity));
                break;
            case NightFrom.Buildings:
                var stood = new List<Vector2>();
                foreach (var p in plan.plots)
                {
                    if (System.Array.IndexOf(row.of, p.type.name) < 0 || stood.Exists(o => (o - p.Building).sqrMagnitude < row.every * row.every)) continue;
                    stood.Add(p.Building);
                    Building(p);
                }
                break;
            default:
                var great = plan.great ?? Highest(plan, ground);
                if (great != null) Building(great);
                break;
        }
        return places;

        void Building(CityPlot p)
        {
            var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
            for (int k = 0; k < row.along; k++)
            {
                float share = row.along == 1 ? 0f : k / (row.along - 1f) - 0.5f;
                bool deep = p.BuildingDepth >= p.BuildingWidth;
                var at = Over(p.Building, p.floor);
                var off = (deep ? front * p.BuildingDepth : new Vector2(front.y, -front.x) * p.BuildingWidth) * (share * 0.9f);
                places.Add(new Vector3(at.x + off.x, at.y, at.z + off.y));
            }
        }
    }

    const float FootStep = 4f, FootLow = 4f, FootMost = 300f;

    static Vector3 Foot(CityPlan plan, Vector3 top, System.Func<Vector2, float> ground, float seaLevel)
    {
        var at = new Vector2(top.x, top.z);
        for (float gone = 0f; gone < FootMost && ground(at) > seaLevel + FootLow; gone += FootStep) at += plan.seaward.normalized * FootStep;
        return new Vector3(at.x, top.y, at.y);
    }

    static CityPlot Highest(CityPlan plan, System.Func<Vector2, float> ground)
    {
        CityPlot best = null;
        float high = float.MinValue;
        foreach (var p in plan.plots)
        {
            float h = Mathf.Max(ground(p.Building), p.floor);
            if (p.type.role == BuildingRole.Furniture || h <= high) continue;
            high = h;
            best = p;
        }
        return best;
    }

    static List<Vector3> AlongWays(CityPlan plan, string[] kinds, float every)
    {
        var laid = new List<Vector3>();
        var cells = new HashSet<(int, int)>();
        float cell = every * 0.5f;
        foreach (var s in plan.streets)
        {
            if (System.Array.IndexOf(kinds, s.kind.ToString()) < 0 || s.way == null) continue;
            var pts = s.way.points;
            float next = every * 0.5f, gone = 0f;
            for (int i = 1; i < pts.Count; i++)
            {
                var a = new Vector2(pts[i - 1].x, pts[i - 1].z);
                var b = new Vector2(pts[i].x, pts[i].z);
                float length = Vector2.Distance(a, b);
                for (; next <= gone + length; next += every)
                {
                    var p = Vector2.Lerp(a, b, (next - gone) / Mathf.Max(length, 1e-4f));
                    int cx = Mathf.FloorToInt(p.x / cell), cz = Mathf.FloorToInt(p.y / cell);
                    bool near = false;
                    for (int x = -1; x <= 1; x++)
                        for (int z = -1; z <= 1; z++) near |= cells.Contains((cx + x, cz + z));
                    if (near) continue;
                    cells.Add((cx, cz));
                    laid.Add(new Vector3(p.x, 0f, p.y));
                }
                gone += length;
            }
        }
        return laid;
    }
}
