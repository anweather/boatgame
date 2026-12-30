using System.Collections.Generic;
using UnityEngine;

// A great city's ground in play (C38) as plain sums: its streets, squares and quay drawn from its plan (CityPlan) on the island's own ground, each a skin a few centimetres over the ground it lies on, in the island's frame (the plan's own); a street a ribbon along its way's points, as wide as its way, sampled every Step along and every AcrossEvery across (a wide street with only its edges laid sagged under the fill's flat top in its middle, C45), all of it drawn on the island's ground; the plan raises every street by the water to its line (C41), and wet counts the metres whose middle's ground is still under that line, a check that should read 0 (a street set level across, C85, by its own surface there: its bed cuts the ground a few centimetres under it, C92); raised counts the metres whose way the plan laid RaisedOver above the ground as drawn (the ground's grid smooths the plan's narrow fills); a square a grid over its area, the market's alone (CityYard.Square, C42: a pan or a cap is not one); a door's quay (CityEdge.door, C42) a paved ribbon along its line, as a street on its fill; the quay a deck from the landing out to its end at the plan's freeboard. Which surface each takes is its kind: Paved, Trodden or Planked; a paved street has a kerb strip along each edge (Kerb, KerbWide), a lane a worn strip down its middle (Worn, WornShare of its width), a major road its middle worn smoother (Smooth, SmoothShare, C53), and the market's square is its own (Square, C45), so the city's guide can give each its material. Mesh data only: the component (CityGround) makes the meshes. The market's square is paved out to the buildings round it (Reach, C51): on each of ReachBearings bearings from its middle to the first plot (ReachClear off it), the sea's line or ReachBeyond past its radius, smoothed; since C53 that reach is worn earth just under the streets (Earth, EarthUnder) and only the market's floor is paved, FloorBeyond round the market laid (MarketFloor). The play greens are beaten sand and the open plots worn earth over their rectangles (Open, C53). A path from each door that stands back from its street (DoorPaths, C51, the user: "we need a path or something that goes from the road to the houses"): from the door straight out along its front to PathIn inside the first street it meets, within PathLongest, PathWide wide, laid on the ground as the streets are. Since C54 the open ground's edges are soft (Rect's and Grid's soft band: on a 1 m grid each point kept or sunk SoftSink under the ground by its distance in from the edge against a noise of SoftScale, so worn earth and sand thin out into the ground round them, never a straight line; inward only on the street side and round the market's earth); a play green is beaten sand only round its play things and a worn path across the rest; the open ground lies OpenLift under the streets. Since C85 a street the plan set into the ground level across (CityStreet.level, IslandMaker/StreetBeds) is laid at its line's height across its whole width, not on the ground at each corner, and each of its edges is carried down to SideUnder under the ground in its kerb's stuff, or a lane's own (Side), so where the ground's grid falls away from a street's edge a low wall shows and not a gap. Since C84 each small square where the plan's streets meet (CityJoins: a CityArea of kind joint or lane joint) is a disc of rings JointRing apart and JointSpokes round, paved, or trodden where two lanes meet, JointLift over the streets so their kerbs and worn strips stay under it (Joint). C123: a street's surface is its order's floor where its plan gives one (CityStreet.floor: set flint paved, packed chalk and the chalk track trodden), else by its rank as before.
public sealed class CityPaving
{
    public enum Surface { Paved, Trodden, Planked, Kerb, Worn, Square, Path, Green, Bare, Smooth, Wall }

    public const float RaisedOver = 0.1f, Above = 0.05f, AcrossEvery = 1.5f, Step = 2f, SquareStep = 2f, QuayWide = 8f, QuayThick = 0.4f, KerbWide = 0.35f, KerbLift = 0.03f, WornShare = 0.4f, SmoothShare = 0.3f, WornLift = 0.015f, SquareOver = 0.15f;

    public sealed class Skin
    {
        public Surface surface;
        public readonly List<Vector3> vertices = new();
        public readonly List<Vector2> uvs = new();
        public readonly List<int> triangles = new();

        public int Count => vertices.Count;
    }

    public readonly Dictionary<Surface, Skin> skins = new();
    public int streets, squares, doorQuays;
    readonly CityPlan worn;

    public CityPaving(CityPlan plan = null)
    {
        if (CityFloors.Earthen(plan)) worn = plan;
    }

    public float metres, wet, raised;

    public Skin Of(Surface s)
    {
        if (!skins.TryGetValue(s, out var k)) skins[s] = k = new Skin { surface = s };
        return k;
    }

    public const float TileMetres = 4f;

    public static Vector2 Tiled(Vector2 at) => at / TileMetres;

    public static Surface SurfaceOf(CityStreet s) => s.floor switch
    {
        StreetFloor.Set => Surface.Paved,
        StreetFloor.Packed or StreetFloor.Track => Surface.Trodden,
        _ => s.rank == RoadRank.Lane || s.kind == CityStreetKind.Lane ? Surface.Trodden : Surface.Paved,
    };

    public void Street(CityStreet street, System.Func<Vector2, float> ground, float lineHeight = float.NegativeInfinity)
    {
        if (street.way.points.Count < 2) return;
        if (worn == null) Ribbon(street, street.way.points, ground, lineHeight);
        else
            foreach (var run in CityFloors.Runs(worn, street, ground))
                if (run.floor == CityFloor.Stones) Ribbon(street, run.line, ground, lineHeight);
        streets++;
        metres += street.Length;
    }

    void Ribbon(CityStreet street, List<Vector3> pts, System.Func<Vector2, float> ground, float lineHeight)
    {
        float half = Mathf.Max(0.6f, street.way.halfWidth);
        var line = new List<Vector2>();
        var laid = new List<float>();
        line.Add(new Vector2(pts[0].x, pts[0].z));
        laid.Add(pts[0].y);
        for (int i = 1; i < pts.Count; i++)
        {
            var a = new Vector2(pts[i - 1].x, pts[i - 1].z);
            var b = new Vector2(pts[i].x, pts[i].z);
            float len = (b - a).magnitude;
            int n = Mathf.Max(1, Mathf.CeilToInt(len / Step));
            for (int j = 1; j <= n; j++)
            {
                line.Add(Vector2.Lerp(a, b, j / (float)n));
                laid.Add(Mathf.Lerp(pts[i - 1].y, pts[i].y, j / (float)n));
            }
        }
        var dry = new bool[line.Count];
        for (int i = 0; i < line.Count; i++)
        {
            float gm = ground(line[i]);
            if (laid[i] > gm + RaisedOver) raised += Step;
            dry[i] = (street.level ? laid[i] : gm) > lineHeight;
        }
        for (int i = 0; i + 1 < line.Count; i++)
            if (!dry[i] || !dry[i + 1]) wet += (line[i + 1] - line[i]).magnitude;
        var level = street.level ? laid : null;
        int across = Mathf.Max(1, Mathf.CeilToInt(half * 2f / AcrossEvery));
        for (int c = 0; c < across; c++) Strip(line, ground, -half + half * 2f * c / across, -half + half * 2f * (c + 1) / across, SurfaceOf(street), 0f, level);
        bool kerbed = false;
        if (SurfaceOf(street) == Surface.Trodden) Strip(line, ground, -half * WornShare, half * WornShare, Surface.Worn, WornLift, level);
        else if (half > KerbWide * 3f)
        {
            if (street.rank == RoadRank.Major) Strip(line, ground, -half * SmoothShare, half * SmoothShare, Surface.Smooth, WornLift, level);
            Strip(line, ground, -half, -half + KerbWide, Surface.Kerb, KerbLift, level);
            Strip(line, ground, half - KerbWide, half, Surface.Kerb, KerbLift, level);
            kerbed = true;
        }
        if (level != null)
        {
            Side(line, level, ground, -half, Surface.Wall, kerbed ? KerbLift : 0f);
            Side(line, level, ground, half, Surface.Wall, kerbed ? KerbLift : 0f);
        }
    }

    public void Strip(List<Vector2> line, System.Func<Vector2, float> ground, float from, float to, Surface surface, float lift, List<float> level = null)
    {
        var k = Of(surface);
        int first = k.Count;
        float along = 0f;
        for (int i = 0; i < line.Count; i++)
        {
            var dir = (i + 1 < line.Count ? line[i + 1] : line[i]) - (i > 0 ? line[i - 1] : line[i]);
            if (dir.sqrMagnitude < 1e-6f) dir = Vector2.up;
            dir.Normalize();
            var side = new Vector2(dir.y, -dir.x);
            if (i > 0) along += (line[i] - line[i - 1]).magnitude;
            var l = line[i] + side * from;
            var r = line[i] + side * to;
            k.vertices.Add(new Vector3(l.x, (level != null ? level[i] : ground(l)) + Above + lift, l.y));
            k.vertices.Add(new Vector3(r.x, (level != null ? level[i] : ground(r)) + Above + lift, r.y));
            k.uvs.Add(Tiled(l));
            k.uvs.Add(Tiled(r));
        }
        for (int i = 0; i + 1 < line.Count; i++)
        {
            int a = first + i * 2;
            k.triangles.Add(a); k.triangles.Add(a + 2); k.triangles.Add(a + 1);
            k.triangles.Add(a + 1); k.triangles.Add(a + 2); k.triangles.Add(a + 3);
        }
    }

    public const float SideUnder = 0.3f, WalledOver = 0.3f;
    public float walled;

    public void Side(List<Vector2> line, List<float> level, System.Func<Vector2, float> ground, float at, Surface surface, float lift)
    {
        var k = Of(surface);
        int first = k.Count;
        float along = 0f;
        bool right = at > 0f;
        var before = Vector2.zero;
        for (int i = 0; i < line.Count; i++)
        {
            var dir = (i + 1 < line.Count ? line[i + 1] : line[i]) - (i > 0 ? line[i - 1] : line[i]);
            if (dir.sqrMagnitude < 1e-6f) dir = Vector2.up;
            dir.Normalize();
            var p = line[i] + new Vector2(dir.y, -dir.x) * at;
            if (i > 0) along += (p - before).magnitude;
            before = p;
            float top = level[i] + Above + lift, foot = Mathf.Min(ground(p), top) - SideUnder;
            if (i > 0 && top - foot - SideUnder > WalledOver) walled += (line[i] - line[i - 1]).magnitude;
            var high = new Vector3(p.x, top, p.y);
            var low = new Vector3(p.x, foot, p.y);
            k.vertices.Add(right ? high : low);
            k.vertices.Add(right ? low : high);
            k.uvs.Add(new Vector2(along / TileMetres, (right ? top : foot) / TileMetres));
            k.uvs.Add(new Vector2(along / TileMetres, (right ? foot : top) / TileMetres));
        }
        for (int i = 0; i + 1 < line.Count; i++)
        {
            int a = first + i * 2;
            k.triangles.Add(a); k.triangles.Add(a + 2); k.triangles.Add(a + 1);
            k.triangles.Add(a + 1); k.triangles.Add(a + 2); k.triangles.Add(a + 3);
        }
    }

    public static bool Paved(CityArea area) => area.kind == CityYard.Square;

    public const float JointLift = 0.04f, JointRing = 1.5f;
    public const int JointSpokes = 32;
    public int joints;

    bool Trodden(CityArea area) => worn != null && CityFloors.Of(worn, area) is (CityFloor.Worn or CityFloor.Flags);

    public void Joint(CityArea area, System.Func<Vector2, float> ground)
    {
        if (!CityJoins.IsJoint(area) || area.radius <= 0f || Trodden(area)) return;
        var k = Of(area.kind == CityJoins.LaneJoint ? Surface.Trodden : Surface.Paved);
        int first = k.Count, rings = Mathf.Max(1, Mathf.CeilToInt(area.radius / JointRing));
        k.vertices.Add(new Vector3(area.at.x, Mathf.Max(ground(area.at), area.top) + Above + JointLift, area.at.y));
        k.uvs.Add(Tiled(area.at));
        for (int r = 1; r <= rings; r++)
            for (int j = 0; j < JointSpokes; j++)
            {
                float t = j * Mathf.PI * 2f / JointSpokes;
                var spoke = new Vector2(Mathf.Cos(t), Mathf.Sin(t));
                var p = area.at + spoke * ((area.shelf != null ? Mathf.Min(area.radius, area.shelf.Reach(spoke) - 0.1f) : area.radius) * r / rings);
                k.vertices.Add(new Vector3(p.x, Mathf.Max(ground(p), LevelPlaces.TopAt(area, p)) + Above + JointLift, p.y));
                k.uvs.Add(Tiled(p));
            }
        for (int j = 0; j < JointSpokes; j++)
        {
            int next = (j + 1) % JointSpokes;
            k.triangles.Add(first); k.triangles.Add(first + 1 + next); k.triangles.Add(first + 1 + j);
        }
        for (int r = 1; r < rings; r++)
            for (int j = 0; j < JointSpokes; j++)
            {
                int next = (j + 1) % JointSpokes;
                int inJ = first + 1 + (r - 1) * JointSpokes + j, inN = first + 1 + (r - 1) * JointSpokes + next;
                int outJ = inJ + JointSpokes, outN = inN + JointSpokes;
                k.triangles.Add(inJ); k.triangles.Add(inN); k.triangles.Add(outJ);
                k.triangles.Add(outJ); k.triangles.Add(inN); k.triangles.Add(outN);
            }
        joints++;
    }

    public void DoorQuay(CityEdge e, System.Func<Vector2, float> ground)
    {
        if (!e.door || e.kind == CityEdgeKind.Boardwalk || e.line.Count < 2) return;
        var k = Of(Surface.Paved);
        int first = k.Count;
        float along = 0f, half = Mathf.Max(0.6f, e.half);
        for (int i = 0; i < e.line.Count; i++)
        {
            var dir = (i + 1 < e.line.Count ? e.line[i + 1] : e.line[i]) - (i > 0 ? e.line[i - 1] : e.line[i]);
            if (dir.sqrMagnitude < 1e-6f) dir = Vector2.up;
            dir.Normalize();
            var side = new Vector2(dir.y, -dir.x) * half;
            if (i > 0) along += (e.line[i] - e.line[i - 1]).magnitude;
            var l = e.line[i] - side;
            var r = e.line[i] + side;
            k.vertices.Add(new Vector3(l.x, ground(l) + Above, l.y));
            k.vertices.Add(new Vector3(r.x, ground(r) + Above, r.y));
            k.uvs.Add(Tiled(l));
            k.uvs.Add(Tiled(r));
        }
        for (int i = 0; i + 1 < e.line.Count; i++)
        {
            int a = first + i * 2;
            k.triangles.Add(a); k.triangles.Add(a + 2); k.triangles.Add(a + 1);
            k.triangles.Add(a + 1); k.triangles.Add(a + 2); k.triangles.Add(a + 3);
        }
        doorQuays++;
    }

    public const int ReachBearings = 72;
    public const float ReachBeyond = CityBare.SquareBeyond, ReachStep = 1f, ReachClear = 1.5f, ReachOnLand = 0.3f;

    public static float[] Reach(CityPlan plan, CityArea area, System.Func<Vector2, float> ground, float sea)
    {
        if (area.radius <= 0f) return null;
        var reach = new float[ReachBearings];
        for (int i = 0; i < ReachBearings; i++)
        {
            float a = i * Mathf.PI * 2f / ReachBearings;
            var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float r = area.radius;
            while (r < area.radius + ReachBeyond)
            {
                var q = area.at + dir * (r + ReachStep);
                if (ground(q) < sea + ReachOnLand) break;
                bool hit = false;
                foreach (var p in plan.plots)
                {
                    if (!CityBlocks.Drawn(p) || (p.at - q).sqrMagnitude > (p.width + p.depth) * (p.width + p.depth)) continue;
                    var f = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
                    if (CityBlocks.Distance((p.at, f, p.width, p.depth), q) < ReachClear) { hit = true; break; }
                }
                if (hit) break;
                r += ReachStep;
            }
            reach[i] = r;
        }
        var smooth = new float[ReachBearings];
        for (int i = 0; i < ReachBearings; i++)
            smooth[i] = Mathf.Min(reach[i], (reach[(i + ReachBearings - 1) % ReachBearings] + reach[i] * 2f + reach[(i + 1) % ReachBearings]) * 0.25f);
        return smooth;
    }

    static float ReachAt(float[] reach, Vector2 dir)
    {
        float t = Mathf.Repeat(Mathf.Atan2(dir.y, dir.x) / (Mathf.PI * 2f), 1f) * reach.Length;
        int i = Mathf.FloorToInt(t) % reach.Length;
        return Mathf.Lerp(reach[i], reach[(i + 1) % reach.Length], t - Mathf.Floor(t));
    }

    public const float PathWide = 1.1f, PathLongest = 14f, PathFrom = 0.6f, PathStep = 0.5f, PathIn = 0.3f;
    public readonly List<(Vector2 from, Vector2 to)> paths = new();
    public float pathMetres;
    public const float StandsMost = 0.7f;
    public int leftOut;

    public void DoorPaths(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground)
    {
        foreach (var (kit, door, front, floor) in blocks.Sills())
        {
            float length = PathFor(plan, door, front);
            if (length <= 0f) continue;
            paths.Add((door, door + front * length));
            pathMetres += length;
            var way = CityDoorSteps.Way(door, front, floor, length, ground);
            if (worn != null && CityDoorSteps.Stands(way, door, front, ground) > StandsMost)
            {
                leftOut++;
                continue;
            }
            if (worn == null || way.Exists(p => p.Step)) CityDoorSteps.Lay(Of(Surface.Path), way, door, front, ground);
            var laid = blocks.kits[kit];
            var solid = CityDoorSteps.Solid(way, door, front, laid.corner, laid.turn);
            if (blocks.held.TryGetValue(kit, out var known)) known.AddRange(solid);
            else blocks.held[kit] = solid;
        }
    }

    public static float PathFor(CityPlan plan, Vector2 door, Vector2 front)
    {
        for (float t = 0f; t <= PathLongest; t += PathStep)
            foreach (var st in plan.streets)
                if (st.way.Nearest(door + front * t, out _) < st.way.halfWidth - PathIn) return t;
        return 0f;
    }

    public void DoorPaths(CityPlan plan, IEnumerable<(Vector2 door, Vector2 front)> doors, System.Func<Vector2, float> ground)
    {
        foreach (var (door, front) in doors)
        {
            float t = 0f;
            bool reached = false;
            while (t <= PathLongest && !reached)
            {
                var q = door + front * t;
                foreach (var st in plan.streets)
                    if (st.way.Nearest(q, out _) < st.way.halfWidth - PathIn) { reached = true; break; }
                if (!reached) t += PathStep;
            }
            if (!reached || t < PathFrom) continue;
            var to = door + front * t;
            paths.Add((door, to));
            pathMetres += t;
            if (worn != null) continue;
            var k = Of(Surface.Path);
            var side = new Vector2(front.y, -front.x) * (PathWide * 0.5f);
            int n = Mathf.Max(1, Mathf.CeilToInt(t / AcrossEvery));
            int first = k.Count;
            for (int i = 0; i <= n; i++)
            {
                var m = Vector2.Lerp(door, to, i / (float)n);
                var l = m - side;
                var r = m + side;
                k.vertices.Add(new Vector3(l.x, ground(l) + Above + WornLift, l.y));
                k.vertices.Add(new Vector3(r.x, ground(r) + Above + WornLift, r.y));
                k.uvs.Add(Tiled(l));
                k.uvs.Add(Tiled(r));
                if (i == 0) continue;
                int a = first + (i - 1) * 2;
                k.triangles.Add(a); k.triangles.Add(a + 2); k.triangles.Add(a + 1);
                k.triangles.Add(a + 1); k.triangles.Add(a + 2); k.triangles.Add(a + 3);
            }
        }
    }

    public const float OpenStep = 2f, OpenLift = -0.01f, SoftBand = 1.6f, SoftStep = 1f, SoftSink = 0.3f, SoftScale = 2.5f, SoftFine = 0.35f;
    public const int SoftFrom = 161;
    public int greens, openPlots;
    public float greenArea, openArea, greenSand, greenPaths;

    public void Open(CityPlan plan, System.Func<Vector2, float> ground)
    {
        if (worn != null) return;
        foreach (var a in plan.areas)
        {
            if (a.kind != CityOpen.Green) continue;
            if (CityOpen.PlayGround(plan, a, out var at, out var w, out var d))
            {
                Rect(at, a.front, w, d, ground, Surface.Green, OpenLift, SoftBand);
                greenSand += w * d;
                var (from, to) = CityOpen.PlayPath(plan, a);
                var along = to - from;
                if (along.sqrMagnitude > 1e-4f)
                {
                    Rect((from + to) * 0.5f, new Vector2(-along.y, along.x).normalized, along.magnitude, CityOpen.PlayPathWide, ground, Surface.Worn, OpenLift, SoftBand * 0.4f);
                    greenPaths += along.magnitude;
                }
            }
            else Rect(a.at, a.front, a.width, a.depth, ground, Surface.Green, OpenLift, SoftBand);
            greens++;
            greenArea += a.width * a.depth;
        }
        foreach (var p in plan.open)
        {
            if (Steep(p, ground)) continue;
            Rect(p.at, p.front, p.width, p.depth, ground, Surface.Bare, OpenLift, SoftBand);
            openPlots++;
            openArea += p.width * p.depth;
        }
    }

    public const float SteepestYard = 0.12f;

    static bool Steep(CityPlot p, System.Func<Vector2, float> ground)
    {
        Vector2 on = p.front.normalized * (p.depth * 0.5f), side = new Vector2(p.front.y, -p.front.x).normalized * (p.width * 0.5f);
        return Mathf.Abs(ground(p.at + on) - ground(p.at - on)) > SteepestYard * p.depth || Mathf.Abs(ground(p.at + side) - ground(p.at - side)) > SteepestYard * 2f * p.width;
    }

    public static float Noise(Vector2 p)
    {
        float gx = p.x / SoftScale, gz = p.y / SoftScale;
        int ix = Mathf.FloorToInt(gx), iz = Mathf.FloorToInt(gz);
        float fx = gx - ix, fz = gz - iz;
        fx = fx * fx * (3f - 2f * fx);
        fz = fz * fz * (3f - 2f * fz);
        float a = Mathf.Lerp(Seeded.Unit(SoftFrom, ix, iz), Seeded.Unit(SoftFrom, ix + 1, iz), fx);
        float b = Mathf.Lerp(Seeded.Unit(SoftFrom, ix, iz + 1), Seeded.Unit(SoftFrom, ix + 1, iz + 1), fx);
        float fine = Seeded.Unit(SoftFrom + 1, Mathf.RoundToInt(p.x * 2f), Mathf.RoundToInt(p.y * 2f));
        return (Mathf.Lerp(a, b, fz) * 2f - 1f) * (1f - SoftFine) + (fine * 2f - 1f) * SoftFine;
    }

    public static bool Kept(Vector2 p, float edge, float soft, bool inwardOnly = false) => soft <= 0f || (inwardOnly ? edge > soft * 0.5f * (1f + Noise(p)) : edge + soft * Noise(p) > 0f);

    public int sunk;

    public void Rect(Vector2 at, Vector2 front, float w, float d, System.Func<Vector2, float> ground, Surface surface, float lift = OpenLift, float soft = 0f)
    {
        if (w <= 0f || d <= 0f) return;
        var k = Of(surface);
        front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        float step = soft > 0f ? SoftStep : OpenStep, ww = w + soft * 2f, back = d * 0.5f + soft, fore = d * 0.5f;
        int nx = Mathf.Max(1, Mathf.CeilToInt(ww / step)), nz = Mathf.Max(1, Mathf.CeilToInt((back + fore) / step));
        int first = k.Count;
        for (int z = 0; z <= nz; z++)
            for (int x = 0; x <= nx; x++)
            {
                float lx = (x / (float)nx - 0.5f) * ww, lz = -back + (back + fore) * z / nz;
                var p = at + side * lx + front * lz;
                float sides = Mathf.Min(w * 0.5f - Mathf.Abs(lx), d * 0.5f + lz), fromFront = d * 0.5f - lz;
                bool kept = Kept(p, sides, soft) && Kept(p, fromFront, soft, true);
                if (!kept) sunk++;
                k.vertices.Add(new Vector3(p.x, kept ? ground(p) + Above + lift : ground(p) - SoftSink, p.y));
                k.uvs.Add(Tiled(p));
            }
        for (int z = 0; z < nz; z++)
            for (int x = 0; x < nx; x++)
            {
                int a = first + z * (nx + 1) + x;
                k.triangles.Add(a); k.triangles.Add(a + nx + 1); k.triangles.Add(a + 1);
                k.triangles.Add(a + 1); k.triangles.Add(a + nx + 1); k.triangles.Add(a + nx + 2);
            }
    }

    public const float FloorBeyond = 4f, EarthUnder = -0.02f;
    public float squareArea, earthArea;

    public void MarketFloor(Vector2 at, Vector2 front, float wide, float deep, System.Func<Vector2, float> ground)
    {
        if (wide <= 0f || deep <= 0f || worn != null) return;
        float w = wide + FloorBeyond * 2f, d = deep + FloorBeyond * 2f;
        Rect(at, front, w, d, ground, Surface.Square, SquareOver - Above);
        squareArea += w * d;
        squares++;
    }

    public void Earth(CityArea area, System.Func<Vector2, float> ground, float[] reach)
    {
        if (worn != null || !Paved(area) || reach == null || area.radius <= 0f || area.form != null) return;
        Grid(area, ground, reach, Surface.Bare, Above + EarthUnder, SoftStep, SoftBand * 1.5f);
        int n = reach.Length;
        for (int i = 0; i < n; i++) earthArea += 0.5f * reach[i] * reach[(i + 1) % n] * Mathf.Sin(Mathf.PI * 2f / n);
    }

    public float squareReach;

    public void Square(CityArea area, System.Func<Vector2, float> ground, float[] reach = null)
    {
        if (!Paved(area) || Trodden(area)) return;
        if (Grid(area, ground, reach, Surface.Square, SquareOver)) squares++;
    }

    bool Grid(CityArea area, System.Func<Vector2, float> ground, float[] reach, Surface surface, float over, float step = SquareStep, float soft = 0f)
    {
        var k = Of(surface);
        var front = area.front.sqrMagnitude > 1e-6f ? area.front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        float most = area.radius;
        if (reach != null) foreach (float r in reach) most = Mathf.Max(most, r);
        squareReach = Mathf.Max(squareReach, most);
        float w = area.radius > 0f ? most * 2f : area.width, d = area.radius > 0f ? most * 2f : area.depth;
        if (w <= 0f || d <= 0f) return false;
        int nx = Mathf.Max(1, Mathf.CeilToInt(w / step)), nz = Mathf.Max(1, Mathf.CeilToInt(d / step));
        int first = k.Count;
        for (int z = 0; z <= nz; z++)
            for (int x = 0; x <= nx; x++)
            {
                float u = x / (float)nx - 0.5f, v = z / (float)nz - 0.5f, ring = 0f;
                if (area.radius > 0f)
                {
                    var q = new Vector2(u, v) * 2f;
                    float m = Mathf.Max(Mathf.Abs(q.x), Mathf.Abs(q.y));
                    ring = m;
                    if (q.sqrMagnitude > 1e-6f) q = q.normalized * m;
                    u = q.x * 0.5f;
                    v = q.y * 0.5f;
                }
                var p = area.at + side * (u * w) + front * (v * d);
                if (reach != null && area.radius > 0f)
                {
                    var off = side * (u * 2f) + front * (v * 2f);
                    p = area.at + (off.sqrMagnitude > 1e-8f ? off * ReachAt(reach, off.normalized) : Vector2.zero);
                }
                if (soft > 0f && reach != null && area.radius > 0f)
                {
                    var dir = p - area.at;
                    float r = dir.sqrMagnitude > 1e-8f ? ReachAt(reach, dir.normalized) : area.radius;
                    if (!Kept(p, (1f - ring) * r, soft, true))
                    {
                        sunk++;
                        k.vertices.Add(new Vector3(p.x, ground(p) - SoftSink, p.y));
                        k.uvs.Add(Tiled(p));
                        continue;
                    }
                }
                k.vertices.Add(new Vector3(p.x, Mathf.Max(ground(p), LevelPlaces.TopAt(area, p)) + over, p.y));
                k.uvs.Add(Tiled(p));
            }
        for (int z = 0; z < nz; z++)
            for (int x = 0; x < nx; x++)
            {
                int a = first + z * (nx + 1) + x;
                k.triangles.Add(a); k.triangles.Add(a + nx + 1); k.triangles.Add(a + 1);
                k.triangles.Add(a + 1); k.triangles.Add(a + nx + 1); k.triangles.Add(a + nx + 2);
            }
        return true;
    }

    public static float QuayDeck(float seaLevel) => seaLevel + CityPlans.Freeboard;

    public static (Vector2 from, Vector2 to) QuayLine(CityPlan plan) => (plan.quay - plan.seaward * QuayWide * 0.5f, plan.quayEnd);

    public static IEnumerable<Vector2> Piles(CityPlan plan, float apart = 4f)
    {
        var (from, to) = QuayLine(plan);
        var along = to - from;
        float len = along.magnitude;
        if (len < 1e-3f) yield break;
        var dir = along / len;
        var side = new Vector2(dir.y, -dir.x) * (QuayWide * 0.5f - 0.3f);
        for (float s = 0f; s <= len + 0.01f; s += apart)
        {
            var p = from + dir * s;
            yield return p - side;
            yield return p + side;
        }
    }
}
