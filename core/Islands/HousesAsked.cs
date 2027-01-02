// A house asked with the game's own feet (FeetOverSolids) whether its walls stop a body (#1834): from every spot one can stand in and round it a body goes eight ways, walked, and run with a jump, over what the game has as solid there, and wherever it goes through a wall that is drawn, or stops where nothing is drawn, is told. A wall is drawn where every point of the body's breadth, from over its knees to its eyes, meets a drawn face.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class HousesAsked
{
    public const float Apart = 0.6f, Round = 2f, Tall = 1.62f, Near = 0.3f, Clear = 1f, Far = 1.5f;
    static readonly float[] Heights = { 0.6f, 0.85f, 1.1f, 1.35f, 1.6f }, Aside = { -0.15f, 0f, 0.15f };

    public sealed class Answer
    {
        public int spots, went, stopped, doors, doorsStop;
        public readonly List<string> through = new();
        public readonly List<string> nothing = new();
    }

    readonly FeetOverSolids feet;
    readonly Faces drawn = new(), walls = new();

    public HousesAsked(FeetOverSolids feet) => this.feet = feet;

    public void Drawn(string look, IReadOnlyList<Vector3> at, IReadOnlyList<int> triangles, bool house = true)
    {
        foreach (var into in house ? new[] { drawn, walls } : new[] { drawn })
            for (int i = 0; i + 2 < triangles.Count; i += 3) into.Add(at[triangles[i]], at[triangles[i + 1]], at[triangles[i + 2]], look);
    }

    readonly Dictionary<(int, int), List<(Vector3 at, bool[] reached)>> spots = new();
    readonly Queue<(Vector3 at, bool[] reached)> waits = new();
    float between;
    Vector2 from;

    public Answer Asked(Vector2 lo, Vector2 hi, IReadOnlyList<float> levels, IReadOnlyList<Vector3> within, float apart = Apart)
    {
        var a = new Answer();
        spots.Clear();
        (between, from) = (apart, lo - Vector2.one * Round);
        int nx = Mathf.CeilToInt((hi.x - lo.x + 2f * Round) / apart), nz = Mathf.CeilToInt((hi.y - lo.y + 2f * Round) / apart);
        for (int i = 0; i <= nx; i++)
            for (int j = 0; j <= nz; j++)
                spots[(i, j)] = Stood(from + new Vector2(i, j) * apart, levels).Select(at => (at, new bool[1])).ToList();
        for (int i = 0; i <= nx; i++)
            for (int j = 0; j <= nz; j++)
                if (i == 0 || j == 0 || i == nx || j == nz)
                    foreach (var s in spots[(i, j)]) Reach(s);
        foreach (var p in within) Comes(p, SeedOff);
        while (waits.Count > 0)
        {
            var (spot, _) = waits.Dequeue();
            a.spots++;
            for (int k = 0; k < 8; k++)
                foreach (bool jumps in new[] { false, true }) Goes(a, spot, Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward, jumps);
        }
        return a;
    }

    void Reach((Vector3 at, bool[] reached) s)
    {
        if (s.reached[0]) return;
        s.reached[0] = true;
        waits.Enqueue(s);
    }

    const float SeedOff = 1f;

    void Comes(Vector3 p, float high)
    {
        int i = Mathf.RoundToInt((p.x - from.x) / between), j = Mathf.RoundToInt((p.z - from.y) / between);
        if (!spots.TryGetValue((i, j), out var l)) return;
        foreach (var s in l)
            if (Mathf.Abs(s.at.y - p.y) < high) Reach(s);
    }

    public const int WaysAtADoor = 4;

    public bool LetsInByAnyWay(IReadOnlyList<(Vector3 before, Vector3 into)> doors, int door) => doors.Skip(door * WaysAtADoor).Take(WaysAtADoor).Any(w => LetsIn(w.before, w.into));

    public string LastDoor;

    public bool LetsIn(Vector3 before, Vector3 into)
    {
        feet.Stand(new Vector2(before.x, before.z), before.y + 0.5f);
        for (int t = 0; t < 60; t++) feet.Step(into, false, false);
        LastDoor = $"{Said(before)} going {Way(into)} to {Said(feet.body.at)}, by {feet.stoppedBy}";
        return Vector3.Dot(feet.body.at - before, into) > BeforeADoor + 0.5f;
    }

    public void AskDoor(Answer a, Vector3 before, Vector3 into)
    {
        a.doors++;
        feet.Stand(new Vector2(before.x, before.z), before.y);
        for (int t = 0; t < 60; t++) feet.Step(into, false, false);
        if (Vector3.Dot(feet.body.at - before, into) < BeforeADoor + 0.3f) a.doorsStop++;
    }

    public const float BeforeADoor = 1f;

    List<Vector3> Stood(Vector2 at, IReadOnlyList<float> levels)
    {
        var had = new List<Vector3>();
        foreach (float level in levels)
        {
            feet.Stand(at, level);
            float y = feet.body.at.y;
            if (Mathf.Abs(y - level) > 0.6f || had.Exists(h => Mathf.Abs(h.y - y) < 0.2f) || !feet.Fits(0.25f, Tall) || Within(feet.body.at)) continue;
            had.Add(feet.body.at);
        }
        return had;
    }

    bool Within(Vector3 at)
    {
        int within = 0;
        for (int k = 0; k < 4; k++)
            if (drawn.Leaves(at + Vector3.up * 1.1f, Quaternion.Euler(0f, 90f * k + 7f, 0f) * Vector3.forward) > 0) within++;
        return within >= 3;
    }

    void Goes(Answer a, Vector3 start, Vector3 way, bool jumps)
    {
        feet.Stand(new Vector2(start.x, start.z), start.y);
        feet.stoppedBy = "";
        for (int t = 0; t < 50; t++)
        {
            var was = feet.body.at;
            feet.Step(way, jumps, jumps && t == 4);
            var now = feet.body.at;
            float gone = new Vector2(now.x - was.x, now.z - was.z).magnitude;
            if (gone < 1e-4f)
            {
                if (feet.body.inAir) continue;
                a.stopped++;
                if (feet.stoppedBy != "too low" && !Anything(now, way)) a.nothing.Add($"{Said(now)} going {Way(way)}{(jumps ? ", run and jumped" : "")}, by {feet.stoppedBy}");
                return;
            }
            if (Wall(was, way, gone) is { } look)
            {
                a.through.Add($"{Said(was)} going {Way(way)}{(jumps ? ", run and jumped" : "")}, through {look}");
                return;
            }
            if (!feet.body.inAir) Comes(now, 0.3f);
            if (new Vector2(now.x - start.x, now.z - start.z).magnitude > Far) break;
        }
        a.went++;
    }

    static string Said(Vector3 p) => $"({p.x:0.0}, {p.y:0.0}, {p.z:0.0})";

    static string Way(Vector3 w) => $"({w.x:0.0}, {w.z:0.0})";

    string Wall(Vector3 was, Vector3 way, float gone)
    {
        string look = null;
        var side = new Vector3(way.z, 0f, -way.x);
        if (!walls.Hit(was + Vector3.up * 1.1f, way, gone, out _)) return null;
        foreach (float up in Heights)
            foreach (float aside in Aside)
                if (!walls.Hit(was + Vector3.up * up + side * aside - way * Near, way, gone + Near * 2f, out look)) return null;
        return look;
    }

    bool Anything(Vector3 at, Vector3 way)
    {
        var side = new Vector3(way.z, 0f, -way.x);
        for (float up = 0.1f; up < 2.1f; up += 0.1f)
            for (float aside = -0.3f; aside < 0.31f; aside += 0.1f)
                if (drawn.Hit(at + Vector3.up * up + side * aside, way, Clear, out _)) return true;
        for (float ahead = 0f; ahead < Clear; ahead += 0.1f)
            if (drawn.Hit(at + way * ahead + Vector3.up * 0.3f, Vector3.up, 1.5f, out _)) return true;
        return false;
    }

    sealed class Faces
    {
        readonly Dictionary<Vector2Int, List<(Vector3 a, Vector3 b, Vector3 c, string look)>> cells = new();

        public void Add(Vector3 a, Vector3 b, Vector3 c, string look)
        {
            for (int x = Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - 1e-3f); x <= Mathf.FloorToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x)) + 1e-3f); x++)
                for (int z = Mathf.FloorToInt(Mathf.Min(a.z, Mathf.Min(b.z, c.z)) - 1e-3f); z <= Mathf.FloorToInt(Mathf.Max(a.z, Mathf.Max(b.z, c.z)) + 1e-3f); z++)
                {
                    if (!cells.TryGetValue(new Vector2Int(x, z), out var l)) cells[new Vector2Int(x, z)] = l = new();
                    l.Add((a, b, c, look));
                }
        }

        public bool Hit(Vector3 from, Vector3 way, float far, out string look)
        {
            look = null;
            var end = from + way * far;
            for (int x = Mathf.FloorToInt(Mathf.Min(from.x, end.x)); x <= Mathf.FloorToInt(Mathf.Max(from.x, end.x)); x++)
                for (int z = Mathf.FloorToInt(Mathf.Min(from.z, end.z)); z <= Mathf.FloorToInt(Mathf.Max(from.z, end.z)); z++)
                    if (cells.TryGetValue(new Vector2Int(x, z), out var l))
                        foreach (var (a, b, c, of) in l)
                            if (Crosses(from, way, far, a, b, c)) { look = of; return true; }
            return false;
        }

        public int Leaves(Vector3 from, Vector3 way)
        {
            const float most = 60f;
            int left = 0;
            var met = new HashSet<(Vector3, Vector3, Vector3)>();
            for (float d = 0f; d < most; d += 0.4f)
            {
                var at = from + way * d;
                if (!cells.TryGetValue(new Vector2Int(Mathf.FloorToInt(at.x), Mathf.FloorToInt(at.z)), out var l)) continue;
                foreach (var (a, b, c, _) in l)
                    if (Crosses(from, way, most, a, b, c) && met.Add((a, b, c))) left += Vector3.Dot(Vector3.Cross(b - a, c - a), way) > 0f ? 1 : -1;
            }
            return left;
        }

        static bool Crosses(Vector3 o, Vector3 d, float far, Vector3 a, Vector3 b, Vector3 c) => Crosses(o, d, far, a, b, c, out _);

        static bool Crosses(Vector3 o, Vector3 d, float far, Vector3 a, Vector3 b, Vector3 c, out float t)
        {
            t = 0f;
            Vector3 e = b - a, f = c - a, p = Vector3.Cross(d, f);
            float det = Vector3.Dot(e, p);
            if (Mathf.Abs(det) < 1e-9f) return false;
            var s = o - a;
            float u = Vector3.Dot(s, p) / det;
            if (u < -1e-4f || u > 1.0001f) return false;
            var q = Vector3.Cross(s, e);
            float v = Vector3.Dot(d, q) / det;
            if (v < -1e-4f || u + v > 1.0001f) return false;
            t = Vector3.Dot(f, q) / det;
            return t >= 0f && t <= far;
        }
    }

    static Vector3 In(KitRecipe r, bool mirrored, Vector3 p, float y) => new(mirrored ? r.frontage - p.x : p.x, y, p.z);

    public static void Doors(HousesAsked asked, Answer a, CityBlocks blocks)
    {
        foreach (var k in blocks.kits.Where(k => k.plot != null))
            foreach (var d in k.recipe.doors)
            {
                var at = k.corner + k.turn * new Vector3(k.mirrored ? k.recipe.frontage - d.at.x : d.at.x, d.at.y, d.at.z);
                var into = k.turn * Vector3.forward;
                asked.AskDoor(a, at - into * BeforeADoor, into);
            }
    }

    public static HousesAsked Of(SettlementPlan plan, Func<float, float, float> height, out List<(string kind, Vector2 lo, Vector2 hi, List<float> levels, List<(Vector3 before, Vector3 into)> doors, List<Vector3> within)> houses, List<PlaceSolids.Box> boxes = null)
    {
        houses = new();
        var feet = new FeetOverSolids(p => height(p.x, p.y));
        var asked = new HousesAsked(feet);
        foreach (var b in boxes ?? PlaceSolids.Of(plan, height)) feet.Box(b);
        var (at, triangles) = boxes == null ? PlaceSolids.Walls(plan, height) : (new List<Vector3>(), new List<int>());
        feet.Shaped("its wall", at, triangles);
        foreach (var (recipe, corner, turn, mirrored, _) in KitMesh.Gathered(() => QuarterPieces.Village(plan, height)).gathered)
        {
            var seen = new KitMesh { leavesApart = true };
            seen.Add(recipe, corner, turn, mirrored);
            bool house = recipe.rooms.Count > 0 || recipe.storeys.Count > 0;
            foreach (var s in seen.skins) asked.Drawn(s.look, s.vertices, s.triangles, house);
            if (!house) continue;
            Vector3 a = corner, b = corner + turn * new Vector3(recipe.frontage, 0f, recipe.depth), c = corner + turn * new Vector3(recipe.frontage, 0f, 0f), d = corner + turn * new Vector3(0f, 0f, recipe.depth);
            Vector3 lo = Vector3.Min(Vector3.Min(a, b), Vector3.Min(c, d)), hi = Vector3.Max(Vector3.Max(a, b), Vector3.Max(c, d)), middle = (lo + hi) * 0.5f;
            var levels = recipe.rooms.Select(q => corner.y + q.lo.y).Concat(recipe.storeys.Select(q => corner.y + q.lo.y)).Append(corner.y).Append(height(middle.x, middle.z)).Append(height(lo.x, lo.z)).Append(height(hi.x, hi.z));
            houses.Add((recipe.type, new Vector2(lo.x, lo.z), new Vector2(hi.x, hi.z), levels.Select(y => Mathf.Round(y * 10f) * 0.1f).Distinct().ToList(), recipe.thresholds.SelectMany(t =>
            {
                Vector3 At(Vector3 p) => corner + turn * (mirrored ? new Vector3(recipe.frontage - p.x, p.y, p.z) : p);
                var middle = (t.lo + t.hi) * 0.5f;
                return new[] { Vector3.forward, Vector3.back, Vector3.right, Vector3.left }.Select(way =>
                {
                    Vector3 before = new Vector3(middle.x, t.lo.y, middle.z) - way * (BeforeADoor + Mathf.Abs(Vector3.Dot(t.hi - t.lo, way)) * 0.5f);
                    return (At(before), (At(before + way) - At(before)).normalized);
                });
            }).ToList(), recipe.rooms.Select(q => corner + turn * In(recipe, mirrored, (q.lo + q.hi) * 0.5f, q.lo.y)).ToList()));
        }
        return asked;
    }

    public static HousesAsked Of(CityBlocks blocks, Func<Vector2, float> ground, bool shut, out List<float> levels, out List<Vector3> within)
    {
        within = new List<Vector3>();
        var feet = new FeetOverSolids(ground);
        var asked = new HousesAsked(feet);
        levels = new List<float>();
        foreach (var (k, boxes) in blocks.held)
            foreach (var (centre, size, turn) in boxes)
                feet.Box(new PlaceSolids.Box("its shell", blocks.kits[k].corner + blocks.kits[k].turn * centre, size, blocks.kits[k].turn * turn));
        foreach (var b in blocks.blocks.Where(b => !b.open)) feet.Box(new PlaceSolids.Box("its block", b.centre, b.size, Quaternion.Euler(0f, b.yaw, 0f)));
        foreach (var k in blocks.kits)
        {
            levels.Add(k.corner.y);
            levels.Add(ground(new Vector2(k.corner.x, k.corner.z)));
            levels.AddRange(k.recipe.rooms.Select(r => k.corner.y + r.lo.y));
            levels.AddRange(k.recipe.storeys.Select(s => k.corner.y + s.lo.y));
            levels.AddRange(k.recipe.doors.Select(d => k.corner.y + d.at.y));
            within.AddRange(k.recipe.rooms.Select(r => k.corner + k.turn * In(k.recipe, k.mirrored, (r.lo + r.hi) * 0.5f, r.lo.y)));
            within.AddRange(k.recipe.doors.Select(d => k.corner + k.turn * In(k.recipe, k.mirrored, d.at + Vector3.forward * 1.2f, d.at.y)));
            if (k.WalkedInto)
            {
                KitMesh open = new() { plainBones = true, leavesApart = true }, closed = CityBlocks.Closed();
                k.Solid(open, closed);
                foreach (var s in open.skins.Concat(closed.skins)) feet.Shaped(s.look, s.vertices, s.triangles);
            }
            var seen = KitMesh.Made();
            seen.leavesApart = true;
            seen.Add(k.recipe, k.corner, k.turn, k.mirrored);
            foreach (var s in seen.skins) asked.Drawn(s.look, s.vertices, s.triangles);
            foreach (var l in k.recipe.Leaves)
            {
                float turned = shut || l.store ? 0f : l.opens;
                Vector3 At(Vector3 p) => k.corner + k.turn * (k.mirrored ? new Vector3(k.recipe.frontage - p.x, p.y, p.z) : p);
                var by = l.Turn(turned);
                if (k.mirrored) by = new Quaternion(by.x, -by.y, -by.z, by.w);
                feet.Box(new PlaceSolids.Box("a door's leaf", At(l.Place(new Vector3(l.wide * 0.5f, l.high * 0.5f, -l.thick * 0.5f), turned)), new Vector3(l.wide, l.high, l.thick), k.turn * by));
                var leaf = KitMesh.Made();
                foreach (var s in l.At(turned)) leaf.Add(s, k.corner, k.turn, k.mirrored ? k.recipe.frontage : float.NaN);
                foreach (var s in leaf.skins) asked.Drawn("a door's leaf", s.vertices, s.triangles);
            }
        }
        levels = levels.Select(y => Mathf.Round(y * 10f) * 0.1f).Distinct().ToList();
        return asked;
    }
}
