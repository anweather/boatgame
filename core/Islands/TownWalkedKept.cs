// A kept town (TownKept) walked on nothing but its own solid parts and ground, as the game's feet meet it (TownFeet), and never up a ladder but where it says so: where the raft can come from the open sea to a stand on the quay (or a beach, for a place that has none), and from there every way, every door and room, every floor of a home and every stair of the place's plan, each that cannot be come to a fault; then the people put where feet can stand and set walking on the ways, and the eight places the town is judged from.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class TownWalkedKept
{
    public const float RaftRound = 2.2f, RaftOff = 3.3f, Draws = 0.7f, QuayHigh = 2.4f, Grid = 2f, Past = 14f;
    const int Shelving = 7;

    public readonly MadePlace place;
    public readonly TownKept town;
    public readonly TownFeet feet;
    public readonly List<(string kind, string what, Vector3 at)> faults = new();
    public readonly SortedDictionary<string, (int tried, int wrong)> counted = new();
    public bool landed;
    public readonly string took;
    readonly SettlementPlan plan;
    readonly TownLand land;
    readonly Vector2 middle;
    readonly HashSet<ushort> mine = new() { 1 };

    public TownWalkedKept(MadePlace place, TownKept town, bool whole = false)
    {
        this.place = place;
        this.town = town;
        plan = place.Plan;
        land = town.land;
        middle = plan.buildings.Count == 0 ? plan.ways[0].line[plan.ways[0].line.Length / 2] : plan.buildings.Aggregate(Vector2.zero, (s, b) => s + b.at) / plan.buildings.Count;
        var trodden = plan.buildings.Select(b => (b.at - Vector2.one * 9f, b.at + Vector2.one * 9f)).ToList();
        trodden.Add((land.from - Vector2.one * Past, land.from + new Vector2(land.across - 1, land.along - 1) * TownLand.Step + Vector2.one * Past));
        void Tread(Vector2[] line, float half)
        {
            for (int k = 1; k < line.Length; k++)
            {
                int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(line[k - 1], line[k]) / 3f));
                for (int i = 0; i < n; i++)
                {
                    Vector2 a = Vector2.Lerp(line[k - 1], line[k], i / (float)n), b = Vector2.Lerp(line[k - 1], line[k], (i + 1f) / n), o = Vector2.one * (half + 2f);
                    trodden.Add((Vector2.Min(a, b) - o, Vector2.Max(a, b) + o));
                }
            }
        }
        foreach (var (line, half) in Ways()) Tread(line, half);
        if (Beach() is { } beach) Tread(beach, 5f);
        var solid = new List<(int, List<Vector3>)>();
        for (int i = 0; i < town.cells.Count; i++)
        {
            var c = town.cells[i];
            solid.Add((i, !whole ? c.solidTriangles.Select(t => c.solid[t] + c.foot).ToList()
                : new[] { TownPart.Near, TownPart.Rooms, TownPart.Glows }.SelectMany(c.Of).Where(s => place.meets(KitMesh.Outdoors(s.look))).SelectMany(s => s.triangles.Select(t => s.vertices[t] + c.foot)).ToList()));
        }
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var said = new List<string>();
        void Took(string what) => said.Add(FormattableString.Invariant($"{what} {clock.Elapsed.TotalSeconds:0.0}"));
        feet = new TownFeet(solid, trodden, land.Height, land.sea);
        Took("laid");
        if (place.begins is { } begins) Begins(begins.stand, begins.faces);
        else Land();
        Took("landed");
        Climbs();
        Took("climbs");
        foreach (var (line, half) in Ways()) Way(line, half);
        Took("ways");
        foreach (var b in plan.buildings) Home(b);
        Took("homes");
        if (!whole) Folk();
        Took("people");
        if (!whole) Eyes();
        Took("eyes");
        took = string.Join(", ", said);
    }

    IEnumerable<(Vector2[] line, float half)> Ways() => plan.ways.Concat(plan.decks.Select(d => (d.line, d.half)));

    float Top => (place.begins?.stand.y ?? land.sea) + 400f;

    float High(Vector2 p) => land.Height(p.x, p.y) - land.sea;

    Vector2[] Beach()
    {
        var open = Open(out int n, Deep);
        bool Sea(Vector2 p)
        {
            int i = Mathf.RoundToInt((p.x - land.farFrom) / Grid), j = Mathf.RoundToInt((p.y - land.farFrom) / Grid);
            return i >= 0 && j >= 0 && i < n && j < n && open[j * n + i];
        }
        bool By(Vector2 p) => Enumerable.Range(0, 24).Any(k => Sea(p + new Vector2(Mathf.Cos(k * 0.785f), Mathf.Sin(k * 0.785f)) * (4f + k / 8 * 3f)));
        if (Ways().SelectMany(w => w.line).Any(By)) return null;
        var heart = Ways().SelectMany(w => w.line).OrderBy(p => (p - middle).sqrMagnitude).First();
        Vector2[] best = null;
        float least = float.MaxValue;
        for (int k = 0; k < 72; k++)
        {
            float a = k * 5f * Mathf.Deg2Rad;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            var from = heart;
            var line = new List<Vector2> { from };
            float steep = 0f, was = High(from);
            var p = from;
            while ((was > -1.5f || !Sea(p)) && line.Count < 900)
            {
                p += way;
                float h = High(p);
                steep += Mathf.Pow(Mathf.Max(0f, Mathf.Abs(h - was) - 0.35f), 2f) * 12f + 0.01f + (h < 0f ? 0.05f : 0f);
                was = h;
                line.Add(p);
            }
            if (was > -1.5f || !Sea(p) || steep >= least) continue;
            least = steep;
            best = line.ToArray();
        }
        return best;
    }

    static readonly Vector2[] Round = Enumerable.Range(0, 12).Select(k => new Vector2(Mathf.Cos(k * Mathf.PI / 6f), Mathf.Sin(k * Mathf.PI / 6f)) * RaftRound).ToArray();

    bool Deep(Vector2 p)
    {
        if (High(p) >= -Draws) return false;
        foreach (var r in Round) if (High(p + r) >= -0.4f) return false;
        return true;
    }

    bool Floats(Vector2 p)
    {
        if (!Deep(p)) return false;
        foreach (var r in Round)
        {
            Vector2 s = p + r, q = p + r * 0.5f;
            if (feet.Over(new Vector3(s.x, land.sea, s.y), -0.4f, 2.6f) != null || feet.Over(new Vector3(q.x, land.sea, q.y), -0.4f, 2.6f) != null) return false;
        }
        return feet.Over(new Vector3(p.x, land.sea, p.y), -0.4f, 2.6f) == null;
    }

    bool[] Open(out int n, Func<Vector2, bool> floating)
    {
        float reach = land.farStep * (land.farAcross - 1);
        int across = n = Mathf.FloorToInt(reach / Grid);
        var floats = new bool[across * across];
        System.Threading.Tasks.Parallel.For(0, across, j =>
        {
            for (int i = 0; i < across; i++) floats[j * across + i] = floating(new Vector2(land.farFrom + i * Grid, land.farFrom + j * Grid));
        });
        var open = new bool[floats.Length];
        var next = new Queue<int>();
        void Take(int i, int j)
        {
            if (i < 0 || j < 0 || i >= across || j >= across || open[j * across + i] || !floats[j * across + i]) return;
            open[j * across + i] = true;
            next.Enqueue(j * across + i);
        }
        for (int i = 0; i < across; i++)
        {
            Take(i, 0);
            Take(0, i);
            Take(i, across - 1);
            Take(across - 1, i);
        }
        while (next.Count > 0)
        {
            int at = next.Dequeue(), i = at % across, j = at / across;
            Take(i + 1, j);
            Take(i - 1, j);
            Take(i, j + 1);
            Take(i, j - 1);
        }
        return open;
    }

    void Land()
    {
        var open = Open(out int n, Floats);
        bool Comes(Vector2 p)
        {
            int i = Mathf.RoundToInt((p.x - land.farFrom) / Grid), j = Mathf.RoundToInt((p.y - land.farFrom) / Grid);
            for (int a = -1; a <= 1; a++)
                for (int b = -1; b <= 1; b++)
                    if (i + a >= 0 && j + b >= 0 && i + a < n && j + b < n && open[(j + b) * n + i + a]) return Floats(p);
            return false;
        }
        var by = new bool[open.Length];
        int far = Mathf.CeilToInt((RaftOff + 2.5f * Shelving) / Grid) + 1;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
                if (open[j * n + i] && !(i > 0 && open[j * n + i - 1] && i < n - 1 && open[j * n + i + 1] && j > 0 && open[(j - 1) * n + i] && j < n - 1 && open[(j + 1) * n + i]))
                    for (int b = Mathf.Max(0, j - far); b <= Mathf.Min(n - 1, j + far); b++)
                        for (int a = Mathf.Max(0, i - far); a <= Mathf.Min(n - 1, i + far); a++) by[b * n + a] = true;
        bool Shore(Vector3 p) => by[Mathf.Clamp(Mathf.RoundToInt((p.z - land.farFrom) / Grid), 0, n - 1) * n + Mathf.Clamp(Mathf.RoundToInt((p.x - land.farFrom) / Grid), 0, n - 1)];
        var stands = feet.Stood(0.75f, land.sea + 0.12f, land.sea + QuayHigh).Where(s => Shore(s.at)).ToList();
        var berths = new (TownFeet.Spot spot, Vector2 berth)?[stands.Count];
        System.Threading.Tasks.Parallel.For(0, stands.Count, i =>
        {
            var q = stands[i];
            for (int k = 0; k < (q.source >= 0 ? 16 : 16 * Shelving); k++)
            {
                float a = k * Mathf.PI / 8f;
                var p = new Vector2(q.at.x, q.at.z) + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (RaftOff + 2.5f * (k / 16));
                if (Comes(p))
                {
                    berths[i] = (q, p);
                    return;
                }
            }
        });
        var all = berths.Where(b => b != null).Select(b => b.Value).ToList();
        if (all.Count == 0)
        {
            faults.Add(("quay", "the raft can come to no stand from the open sea", new Vector3(middle.x, 0f, middle.y)));
            Count("quay", true);
            return;
        }
        var parts = new Dictionary<ushort, int>();
        foreach (var (spot, _) in all)
        {
            if (feet.PartAt(spot.at) != 0) continue;
            feet.part = (ushort)(parts.Count + 1);
            feet.taken = 0;
            if (!feet.SetDown(spot.at, 0.05f, 0.05f)) continue;
            feet.Walk();
            parts[feet.part] = feet.taken;
        }
        var leads = Ways().SelectMany(w => w.line).Concat(plan.buildings.Select(b => b.front * 1.2f + b.at + b.front * b.deep * 0.5f)).SelectMany(p => feet.Spots(p - Vector2.one * 0.5f, p + Vector2.one * 0.5f, land.sea - 0.6f, Top).Select(s => s.part).Where(k => k != 0).Distinct()).GroupBy(k => k).ToDictionary(g => g.Key, g => g.Count());
        ushort main = parts.OrderByDescending(p => leads.TryGetValue(p.Key, out int n) ? n : 0).ThenByDescending(p => p.Value).First().Key;
        mine.Clear();
        mine.Add(main);
        feet.part = (ushort)(parts.Count + 1);
        var wanted = place.quay ?? middle;
        var best = all.Where(b => feet.PartAt(b.spot.at) == main).OrderBy(b => (new Vector2(b.spot.at.x, b.spot.at.z) - wanted).magnitude + (b.spot.source >= 0 ? 0f : 25f) + 4f * ((b.berth - new Vector2(b.spot.at.x, b.spot.at.z)).magnitude - RaftOff)).First();
        Count("quay", false);
        landed = true;
        Vector3 stand = best.spot.at;
        var over = (best.berth - new Vector2(stand.x, stand.z)).normalized;
        var post = stand;
        for (float r = 0.1f; r < (best.berth - new Vector2(stand.x, stand.z)).magnitude - 1f; r += 0.1f)
        {
            var p = stand + new Vector3(over.x, 0f, over.y) * r;
            var under = feet.Near(new Vector3(p.x, post.y, p.z), 0.1f, 0.25f, 0.25f).Where(q => q.at.y > land.sea - 0.5f).ToList();
            if (under.Count == 0) break;
            if (r > 0.25f) post = new Vector3(p.x - over.x * 0.25f, under[0].at.y, p.z - over.y * 0.25f);
        }
        float yaw = 0f, most = float.MinValue;
        var toTown = (middle - new Vector2(stand.x, stand.z)).normalized;
        for (int k = 0; k < 24; k++)
        {
            float a = k * 15f * Mathf.Deg2Rad;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            float free = 0f;
            for (float r = 0.5f; r < 14f; r += 0.5f, free += 0.5f)
                if (feet.Over(stand + new Vector3(way.x, 0f, way.y) * r, 1.2f, 1.9f) != null) break;
            float worth = free / 14f + 1.4f * Vector2.Dot(way, toTown);
            if (worth > most) (most, yaw) = (worth, k * 15f);
        }
        var side = new Vector2(-over.y, over.x);
        town.start = new TownStart { stand = stand, yaw = yaw, berth = new Vector3(best.berth.x, land.sea + 0.1f, best.berth.y), berthYaw = Mathf.Atan2(side.x, side.y) * Mathf.Rad2Deg, post = post };
    }

    void Begins(Vector3 stand, Vector3 faces)
    {
        feet.part = 1;
        Count("start", !feet.SetDown(stand, 0.4f, 0.4f));
        feet.Walk();
        if (place.chair is { } chair && feet.Near(chair.from, 1.2f, 0.4f, 0.4f).Any(Mine) && feet.SetDown(chair.to, 1.2f, 0.4f)) feet.Walk();
        landed = feet.taken > 0;
        if (!landed) faults.Add(("start", "nobody can stand where one begins" + Why(stand), stand));
        var open = Open(out int n, Deep);
        var berth = Enumerable.Range(0, open.Length).Where(k => open[k]).Select(k => new Vector2(land.farFrom + k % n * Grid, land.farFrom + k / n * Grid)).OrderBy(p => (p - new Vector2(stand.x, stand.z)).sqrMagnitude).DefaultIfEmpty(new Vector2(stand.x, stand.z)).First();
        var over = (berth - middle).normalized;
        town.start = new TownStart { stand = stand, yaw = Mathf.Atan2(faces.x - stand.x, faces.z - stand.z) * Mathf.Rad2Deg, berth = new Vector3(berth.x, land.sea + 0.1f, berth.y), berthYaw = Mathf.Atan2(-over.y, over.x) * Mathf.Rad2Deg, post = new Vector3(berth.x - over.x * RaftOff, land.sea + 0.6f, berth.y - over.y * RaftOff) };
    }

    void Count(string kind, bool wrong)
    {
        counted.TryGetValue(kind, out var c);
        counted[kind] = (c.tried + 1, c.wrong + (wrong ? 1 : 0));
    }

    public bool Mine(TownFeet.Spot s) => mine.Contains(s.part);

    public bool ComesTo(Vector3 at)
    {
        var there = feet.Near(at, 0.2f, 0.1f, 0.1f).Where(s => s.stands).ToList();
        if (there.Count == 0 || there.Exists(Mine)) return false;
        ushort part = there[0].part;
        if (part == 0)
        {
            part = ++feet.part;
            feet.SetDown(there[0].at, 0.05f, 0.05f);
            feet.Walk();
        }
        return mine.Add(part);
    }

    bool Come(Vector3 at, float within, float below, float above) => feet.Near(at, within, below, above).Any(Mine);

    static Vector3 World(Vector3 p, float frontage, bool mirrored, Vector3 corner, Quaternion turn) => corner + turn * (mirrored ? new Vector3(frontage - p.x, p.y, p.z) : p);

    IEnumerable<(KitRecipe r, string name, Vector3 corner, Quaternion turn, bool mirrored)> Built()
    {
        foreach (var b in plan.buildings.Where(b => b.kit != null))
        {
            var (corner, turn) = place.stands(b, 0f);
            yield return (Recipe(b), Named(b), corner, turn, b.mirrored);
        }
        foreach (var (recipe, corner, turn) in plan.pieces) yield return (recipe, recipe.type, corner, Quaternion.Euler(0f, turn, 0f), false);
    }

    readonly Dictionary<SettlementBuilding, KitRecipe> recipes = new();

    KitRecipe Recipe(SettlementBuilding b) => recipes.TryGetValue(b, out var r) ? r : recipes[b] = SettlementKinds.Make(b, CottageDress.Below(b, place.Ground.Height));

    static string Named(SettlementBuilding b) => b.household.name ?? b.kit ?? "a cottage";

    static List<Vector3> Treads(KitRecipe r, int part, ILookup<int, KitSolid> solids)
    {
        var treads = new List<Vector3>();
        foreach (var o in solids[part])
        {
            var axes = new[] { (o.turn * Vector3.right, o.size.x), (o.turn * Vector3.up, o.size.y), (o.turn * Vector3.forward, o.size.z) };
            int up = Enumerable.Range(0, 3).OrderByDescending(i => Mathf.Abs(axes[i].Item1.y)).First();
            float a = Mathf.Abs(axes[(up + 1) % 3].Item2), b = Mathf.Abs(axes[(up + 2) % 3].Item2);
            if (Mathf.Abs(axes[up].Item1.y) < 0.985f || Mathf.Max(a, b) < 0.25f || Mathf.Min(a, b) < 0.025f || a * b < 0.01f) continue;
            treads.Add(o.at + Vector3.up * (Mathf.Abs(axes[up].Item2) * 0.5f));
        }
        return treads.GroupBy(t => Mathf.RoundToInt(t.y * 20f)).OrderBy(g => g.Key).Select(g => g.Aggregate(Vector3.zero, (x, y) => x + y) / g.Count()).ToList();
    }

    void Climbs()
    {
        List<(string name, Vector3 foot, Vector3 head)> stairs = new(), ladders = new();
        foreach (var (r, name, corner, turn, mirrored) in Built())
        {
            Vector3 W(Vector3 p) => World(p, r.frontage, mirrored, corner, turn);
            foreach (var (foot, head, _) in r.ladders) ladders.Add((name, W(foot), W(head)));
            var solids = r.near.Concat(r.within).Concat(r.inside).Where(o => o.part >= 0).ToLookup(o => o.part);
            for (int p = 0; p < r.parts.Count; p++)
            {
                if (r.parts[p] != KitPart.Stair) continue;
                var treads = Treads(r, p, solids);
                if (treads.Count < 2 || treads[^1].y - treads[0].y < 0.45f) continue;
                float run = 0f;
                for (int i = 1; i < treads.Count; i++) run += new Vector2(treads[i].x - treads[i - 1].x, treads[i].z - treads[i - 1].z).magnitude;
                bool byHand = treads[^1].y - treads[0].y > 1.5f * run;
                if (!byHand || r.ladders.Count == 0) (byHand ? ladders : stairs).Add((name, W(treads[0]), W(treads[^1])));
            }
        }
        var up = ladders.Distinct().ToList();
        int before = -1, climbed = 0;
        var walked = new HashSet<ushort>(mine);
        while (climbed != before)
        {
            before = climbed;
            for (int i = up.Count - 1; i >= 0; i--)
            {
                var (_, foot, head) = up[i];
                if (!Come(foot, 0.9f, 0.9f, 0.5f)) continue;
                up.RemoveAt(i);
                climbed++;
                var top = feet.Near(head, 0.9f, 0.4f, 0.7f).Where(s => s.stands && !Mine(s)).ToList();
                if (top.Count == 0) continue;
                ushort part = top[0].part;
                if (part == 0)
                {
                    part = ++feet.part;
                    feet.SetDown(top[0].at, 0.05f, 0.05f);
                    feet.Walk();
                }
                mine.Add(part);
            }
        }
        foreach (var (name, foot, head) in ladders.Distinct())
        {
            Count("ladder", false);
            if (!feet.Near(head, 0.9f, 0.4f, 0.7f).Any(s => walked.Contains(s.part))) byLadder.Add(name);
        }
        foreach (var (name, foot, head) in stairs)
        {
            bool low = Come(foot, 0.8f, 0.6f, 0.4f), high = Come(head, 0.8f, 0.5f, 0.5f);
            Count("stair", !low || !high);
            if (!low || !high) faults.Add(("stair", $"{name}: {(low ? "its head" : high ? "its foot" : "neither end")} cannot be come to{Why(low ? head : foot)}", low ? head : foot));
        }
    }

    public readonly List<string> byLadder = new();

    string Why(Vector3 at) => feet.Near(at, 0.5f, 0.4f, 0.4f).Any(s => s.stands) ? ": it can be stood on, no way leads there" : $" ({feet.Stopped(at + Vector3.up * 0.02f)})";

    void Way(Vector2[] line, float half)
    {
        float run = 0f, worst = 0f;
        Vector2 at = line[0], began = line[0];
        bool any = false;
        for (int k = 1; k < line.Length; k++)
        {
            float far = Vector2.Distance(line[k - 1], line[k]);
            for (float t = 0f; t < far; t += 0.5f)
            {
                var p = Vector2.Lerp(line[k - 1], line[k], t / far);
                if (High(p) < -0.6f && !feet.Spots(p - Vector2.one * half, p + Vector2.one * half, land.sea - 0.3f, Top).Any(s => s.stands))
                {
                    run = 0f;
                    continue;
                }
                bool come = feet.Spots(p - Vector2.one * (half + 0.3f), p + Vector2.one * (half + 0.3f), land.sea - 0.6f, Top).Any(Mine);
                any |= come;
                if (come) run = 0f;
                else
                {
                    if (run == 0f) began = p;
                    run += 0.5f;
                }
                if (run > worst) (worst, at) = (run, began);
            }
        }
        bool wrong = worst > 2f;
        Count("way", wrong);
        if (wrong) faults.Add(("way", $"{worst:0} m of it {(any ? "cannot be walked" : "cut off, none of it can be come to")}", new Vector3(at.x, feet.Spots(at - Vector2.one * half, at + Vector2.one * half, land.sea - 0.6f, Top).Where(s => s.stands).Select(s => s.at.y).DefaultIfEmpty(land.Height(at.x, at.y)).Max(), at.y)));
    }

    void Home(SettlementBuilding b)
    {
        var (corner, turn) = place.stands(b, 0f);
        if (b.kit == null)
        {
            var front = corner + turn * new Vector3(CottageDress.DoorAt(b) + 0.45f, 0f, -0.9f);
            bool come = Come(front, 0.9f, 1.4f, 0.6f);
            Count("door", !come);
            if (!come) faults.Add(("door", $"{Named(b)}: nobody can come to it{Why(front)}", front));
            return;
        }
        var r = Recipe(b);
        Vector3 W(Vector3 p) => World(p, r.frontage, b.mirrored, corner, turn);
        foreach (var d in r.doors.Take(1))
        {
            var front = W(new Vector3(d.at.x, d.at.y, d.at.z - 0.7f));
            bool come = Come(front, 1f, 1.2f, 0.6f);
            Count("door", !come);
            if (!come) faults.Add(("door", $"{Named(b)}: nobody can come to it{Why(front)}", front));
        }
        foreach (var room in r.rooms.Where(x => x.walled))
        {
            Vector3 p = W(room.lo), q = W(room.hi);
            float y = W(room.Middle).y;
            var spots = feet.Spots(new Vector2(Mathf.Min(p.x, q.x), Mathf.Min(p.z, q.z)), new Vector2(Mathf.Max(p.x, q.x), Mathf.Max(p.z, q.z)), y - 0.2f, y + 0.2f).Where(s => s.stands).ToList();
            int come = spots.Count(Mine);
            bool wrong = come * TownFeet.Cell * TownFeet.Cell < 0.4f && come * 2 <= spots.Count;
            Count("room", wrong);
            if (wrong) faults.Add(("room", $"{Named(b)}: {(spots.Count == 0 ? "no floor a body can stand on" : $"{spots.Count * TownFeet.Cell * TownFeet.Cell:0.0} m2 of floor and no way in")}{Why(W(room.Middle))}", W(room.Middle)));
        }
        foreach (var s in r.storeys)
            foreach (var (what, at) in s.stands)
            {
                var p = W(at);
                bool come = Come(p, 0.6f, 0.4f, 0.4f);
                Count("stand", !come);
                if (!come) faults.Add(("stand", $"{Named(b)}, {what}: cannot be come to{Why(p)}", p));
            }
    }

    static float U(int a, int b, int salt) => 0.5f + 0.5f * TestGround.Hash(a, b, salt);

    TownPerson Strolling(PlacePerson p, float side)
    {
        var at = new Vector2(p.at.x, p.at.z);
        var near = Ways().Select(w => (w.line, w.half, off: SettlementSums.Nearest(w.line, at, out _))).Where(w => w.off < w.half + 1.2f).OrderBy(w => w.off - w.half);
        foreach (var (line, half, _) in near)
        {
            var dense = new List<Vector2>();
            for (int k = 1; k < line.Length; k++)
            {
                int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(line[k - 1], line[k]) / 0.4f));
                for (int i = 0; i < n; i++) dense.Add(Vector2.Lerp(line[k - 1], line[k], i / (float)n));
            }
            dense.Add(line[^1]);
            int mid = Enumerable.Range(0, dense.Count).OrderBy(i => (dense[i] - at).sqrMagnitude).First();
            Vector3? Foot(Vector2 q, float y, float up)
            {
                var spots = feet.Near(new Vector3(q.x, y, q.y), 0.5f, up, up).Where(s => s.stands && Mine(s)).OrderBy(s => (s.at - new Vector3(q.x, y, q.y)).sqrMagnitude).ToList();
                return spots.Count == 0 ? null : spots[0].at;
            }
            if (Foot(dense[mid], p.at.y, 1f) is not { } first) continue;
            var path = new LinkedList<Vector3>();
            path.AddFirst(first);
            int before = 0;
            for (int i = mid - 1; i >= 0 && Foot(dense[i], path.First.Value.y, 0.5f) is { } f; i--, before++) path.AddFirst(f);
            for (int i = mid + 1; i < dense.Count && Foot(dense[i], path.Last.Value.y, 0.5f) is { } f; i++) path.AddLast(f);
            if (path.Count < 26) continue;
            var t = new TownPerson(p, path.ToArray(), 0.4f * before + (side < 0f ? 0f : 0.4f * path.Count));
            return t;
        }
        return null;
    }

    static bool Walking(PlacePose pose) => pose is PlacePose.Walk or PlacePose.Carry or PlacePose.Run or PlacePose.Pole;

    PlacePerson? Settled(PlacePerson p)
    {
        if (!place.settles || !landed) return p;
        var spot = feet.Near(p.at, 0.7f, 0.6f, 0.6f).Where(s => s.stands && Mine(s) && Room(s)).OrderBy(s => (s.at - p.at).sqrMagnitude).Select(s => (Vector3?)s.at).FirstOrDefault();
        return spot is { } at ? new PlacePerson(at, p.turn, p.pose, p.number, p.tall, p.cloth, p.old, p.dress) : null;
    }

    void Folk()
    {
        town.folk = new IReadOnlyList<TownPerson>[TownKept.Hours];
        for (int hour = 0; hour < TownKept.Hours; hour++)
        {
            var asked = place.folk != null ? place.folk((PlaceHour)hour).Select(Settled).Where(p => p != null).Select(p => p.Value).ToList() : Everyday((PlaceHour)hour);
            var out_ = new List<TownPerson>();
            foreach (var p in asked)
            {
                var strolls = Walking(p.pose) && landed ? Strolling(p, U(p.number, hour, 9401) - 0.5f) : null;
                var lives = place.lives?.Invoke(p);
                var one = strolls ?? new TownPerson(Walking(p.pose) ? new PlacePerson(p.at, p.turn, PlacePose.Stand, p.number, p.tall, p.cloth, p.old, p.dress) : p);
                if (lives != null) (one.does, one.visit) = (lives.does, Ends(lives.visit, one.who.at));
                out_.Add(one);
            }
            town.folk[hour] = out_;
            if (landed) Runs(out_.Where(p => !p.Walks).ToList());
        }
        if (place.suppers != null) town.suppers = place.suppers();
    }

    static TownVisit Ends(TownVisit v, Vector3 at)
    {
        if (v?.way != null) v.way[^1] = at;
        return v;
    }

    sealed class Solid : IUnderfoot
    {
        readonly TownWalkedKept town;
        readonly ILookup<(int, int), (Vector2 at, float reach, float foot, float high)> crowns;
        const float Wide = 12f;

        static (int, int) Cell(Vector2 p) => (Mathf.FloorToInt(p.x / Wide), Mathf.FloorToInt(p.y / Wide));

        public Solid(TownWalkedKept town)
        {
            this.town = town;
            crowns = town.land.scatter.trees.Where(t => t.Living && t.height > StandingRoom.TallTree).Select(t => (at: new Vector2(t.foot.x, t.foot.z), t.crown * StandingRoom.UnderACrown, t.foot.y, t.height)).ToLookup(t => Cell(t.at));
        }

        public float? Stands(Vector2 at, float near)
        {
            float? best = null;
            foreach (var s in town.feet.Spots(at - Vector2.one * 0.01f, at + Vector2.one * 0.01f, near - FootWays.StepUp, near + FootWays.StepUp))
                if (s.stands && (!town.landed || town.Mine(s)) && s.at.y > town.land.sea + 0.1f && (best is not { } b || Mathf.Abs(s.at.y - near) < Mathf.Abs(b - near))) best = s.at.y;
            return best;
        }

        public bool Dry(Vector2 at, float floor)
        {
            var (x, z) = Cell(at);
            for (int k = 0; k < 9; k++)
                foreach (var t in crowns[(x + k % 3 - 1, z + k / 3 - 1)])
                    if ((t.at - at).sqrMagnitude < t.reach * t.reach && floor > t.foot - 2f && floor < t.foot + t.high * 0.4f) return true;
            bool Over(int k) => town.feet.Over(new Vector3(at.x + 0.2f * (k % 3 - 1), floor, at.y + 0.2f * (k / 3 - 1)), StandingRoom.Low, StandingRoom.High) != null;
            return Over(4) && Enumerable.Range(0, 9).Count(Over) >= StandingRoom.MostOfNine;
        }
    }

    public IUnderfoot Underfoot => new Solid(this);

    IEnumerable<Vector2> Doors()
    {
        foreach (var b in plan.buildings)
            if (DoorOf(b) is { } door) yield return new Vector2(door.x, door.z);
    }

    Vector3? DoorOf(SettlementBuilding b, float before = 0.9f)
    {
        var (corner, turn) = place.stands(b, 0f);
        if (b.kit == null) return corner + turn * new Vector3(CottageDress.DoorAt(b) + 0.45f, 0f, -before);
        var r = Recipe(b);
        if (r.doors.Count == 0) return null;
        var d = r.doors[0].at;
        return World(new Vector3(d.x, d.y, d.z - before), r.frontage, b.mirrored, corner, turn);
    }

    void Runs(List<TownPerson> stood)
    {
        var (runs, dry) = RainRuns.Of(Underfoot, stood.Select(p => p.who).ToArray(), p => p.pose is PlacePose.Swim or PlacePose.Swing or PlacePose.Pole or PlacePose.Sleep, Doors().ToArray());
        for (int i = 0; i < stood.Count; i++) (stood[i].rain, stood[i].dry) = (runs[i], dry[i]);
    }

    List<PlacePerson> Everyday(PlaceHour hour)
    {
        var all = new List<PlacePerson>();
        if (!landed) return all;
        int n = 0;
        foreach (var b in plan.buildings.Where(b => b.household.lived))
        {
            if (DoorOf(b, 1.5f) is not { } door) continue;
            var turn = place.stands(b, 0f).turn;
            float faces = (turn * Vector3.back) is var o ? Mathf.Atan2(o.x, o.z) * Mathf.Rad2Deg : 0f;
            var spots = feet.Near(door, 2.4f, 1.2f, 0.7f).Where(s => s.stands && Mine(s) && Room(s)).OrderBy(s => U(Mathf.RoundToInt(s.at.x * 50f), Mathf.RoundToInt(s.at.z * 50f), 9402)).ToList();
            void Put(PlacePose pose, bool child, Func<TownFeet.Spot, bool> where = null, float? way = null)
            {
                int k = ++n;
                foreach (var s in spots)
                {
                    if (where != null && !where(s) || all.Any(q => (q.at - s.at).magnitude < 0.8f)) continue;
                    all.Add(new PlacePerson(s.at, way ?? faces + 90f * (U(k, 1, 9403) - 0.5f), pose, k + 200 * (int)hour, child ? 1f + 0.25f * U(k, 2, 9404) : 1.6f + 0.18f * U(k, 3, 9405), null, !child && U(k, 4, 9406) < 0.15f));
                    return;
                }
            }
            bool Some(float share, int salt) => U(b.seed, (int)hour, salt) < share;
            switch (hour)
            {
                case PlaceHour.Dawn:
                    Put(PlacePose.Stand, false);
                    if (Some(0.55f, 9411)) Put(PlacePose.Carry, false);
                    break;
                case PlaceHour.Noon:
                    if (Some(0.7f, 9412)) Put(PlacePose.Walk, false);
                    if (Some(0.4f, 9413)) Put(PlacePose.Work, false);
                    if (Some(0.45f, 9414)) Put(PlacePose.Play, true);
                    break;
                default:
                    int first = all.Count;
                    Put(PlacePose.Stand, false);
                    if (all.Count > first && Some(0.6f, 9415))
                    {
                        var one = all[first];
                        Put(PlacePose.Stand, Some(0.3f, 9416), s => (s.at - one.at).magnitude is > 0.85f and < 1.4f);
                        if (all.Count > first + 1)
                        {
                            var to = all[first + 1].at - one.at;
                            float a = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
                            PlacePerson Turned(PlacePerson p, float t) => new(p.at, t, p.pose, p.number, p.tall, p.cloth, p.old);
                            all[first] = Turned(one, a);
                            all[first + 1] = Turned(all[first + 1], a + 180f);
                        }
                    }
                    if (Some(0.4f, 9417)) Put(PlacePose.Walk, false);
                    break;
            }
        }
        return all;
    }

    bool Room(TownFeet.Spot s)
    {
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI * 0.25f;
            if (feet.Over(s.at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.36f, 0.4f, 1.8f) != null) return false;
        }
        return true;
    }

    void Eyes()
    {
        if (!landed) return;
        if (place.eyes != null)
        {
            town.start.eyes = place.eyes.Select(e => (feet.Near(e, 0.5f, 0.6f, 0.6f).Where(s => Mine(s) && s.stands).Select(s => (Vector3?)s.at).FirstOrDefault() ?? throw new ArgumentException($"{place.key}: nobody can stand at its eye {e.x} {e.y} {e.z}")) + Vector3.up * 1.62f).ToArray();
            return;
        }
        var eyes = new List<Vector3> { town.start.stand };
        var along = Ways().SelectMany(w => w.line).Select(p => feet.Spots(p - Vector2.one * 0.3f, p + Vector2.one * 0.3f, land.sea, Top).Where(s => Mine(s) && s.stands).Select(s => (Vector3?)s.at).FirstOrDefault()).Where(p => p != null).Select(p => p.Value).ToList();
        if (along.Count > 0) eyes.Add(along.OrderByDescending(p => p.y).First());
        while (eyes.Count < TownStart.Eyes && along.Count > 0) eyes.Add(along.OrderByDescending(p => eyes.Min(e => (e - p).magnitude) * (1f - 0.3f * Mathf.Clamp01(((new Vector2(p.x, p.z) - middle).magnitude - 60f) / 200f))).First());
        town.start.eyes = eyes.Select(e => e + Vector3.up * 1.62f).ToArray();
    }
}
