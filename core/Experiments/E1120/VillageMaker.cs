// The village maker of local rules (#1120, Bad North's way without its tile solver): handed only a ground and its seed, it finds a landing, lays the better houses and then the cottages each on a pad scored by slope, aspect away from the weather, height over the shore and walk from the landing and accepted only while a walker can still reach every door from the landing, wears the ways from the doors, lays yards, gardens and walled meadows on the flattest reached ground, gives the unreachable ground near the village a readable cover, checks the finished plan and remakes it from the state saved after the landing with the faulty candidate struck off; it gives the fjord village's own plan words, so FjordVillage.Settlement turns it into the SettlementPlan the drawer takes.
using System;
using System.Collections.Generic;
using UnityEngine;

public enum MadeCover { Cliff, Scree, Trees, Bog }

public sealed class MadeVillage
{
    public FjordVillagePlan plan;
    public Vector2 landing, seaward;
    public int remade, landingsTried, doors, doorsReached, padsOverBar;
    public float deepestCut, deepestFill;
    public readonly List<(Vector2 at, MadeCover kind)> cover = new();
    public readonly List<string> faults = new();
    public List<string> tries = new();
    public readonly List<string> why = new();
    public WalkField walk;
}

public sealed class WalkField
{
    public const float Cell = 2f;
    public readonly Vector2 from;
    public readonly int across;
    public readonly float[] height, grade;
    public readonly bool[] sea, stream;
    public readonly bool[] blocked;
    public readonly float[] reach;
    public readonly int[] back;
    public readonly float[] worn;
    readonly bool[] steep;

    public readonly ISettlementGround ground;

    public WalkField(ISettlementGround g, Vector2 middle, float half)
    {
        ground = g;
        across = Mathf.RoundToInt(2f * half / Cell) + 1;
        from = middle - new Vector2(half, half);
        int n = across * across;
        height = new float[n];
        grade = new float[n];
        sea = new bool[n];
        stream = new bool[n];
        blocked = new bool[n];
        reach = new float[n];
        back = new int[n];
        worn = new float[n];
        for (int j = 0; j < across; j++)
            for (int i = 0; i < across; i++)
            {
                var p = At(i, j);
                int k = j * across + i;
                height[k] = g.Height(p.x, p.y);
                sea[k] = height[k] < g.Water;
                stream[k] = !sea[k] && g.Wet(p.x, p.y);
            }
        steep = new bool[n * 9];
        for (int j = 0; j < across; j++)
            for (int i = 0; i < across; i++)
                for (int dj = -1; dj <= 1; dj++)
                    for (int di = -1; di <= 1; di++)
                    {
                        int bi = i + di, bj = j + dj;
                        if (bi < 0 || bj < 0 || bi >= across || bj >= across || (di == 0 && dj == 0)) continue;
                        var a = At(i, j);
                        var b = At(bi, bj);
                        float run = Vector2.Distance(a, b) * 0.5f, ha = height[j * across + i], hb = height[bj * across + bi], hm = g.Height((a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f);
                        steep[(j * across + i) * 9 + (dj + 1) * 3 + di + 1] = Mathf.Max(Mathf.Abs(hm - ha), Mathf.Abs(hb - hm)) > FjordVillage.PathSteepest * run;
                    }
        for (int j = 0; j < across; j++)
            for (int i = 0; i < across; i++)
            {
                int k = j * across + i;
                float dx = height[j * across + Mathf.Min(i + 1, across - 1)] - height[j * across + Mathf.Max(i - 1, 0)];
                float dz = height[Mathf.Min(j + 1, across - 1) * across + i] - height[Mathf.Max(j - 1, 0) * across + i];
                grade[k] = Mathf.Sqrt(dx * dx + dz * dz) / (2f * Cell);
            }
    }

    public Vector2 At(int i, int j) => from + new Vector2(i, j) * Cell;

    public Vector2 At(int k) => At(k % across, k / across);

    public int Index(Vector2 p)
    {
        int i = Mathf.RoundToInt((p.x - from.x) / Cell), j = Mathf.RoundToInt((p.y - from.y) / Cell);
        return i < 0 || j < 0 || i >= across || j >= across ? -1 : j * across + i;
    }

    public bool Near(Vector2 p)
    {
        int i0 = Mathf.FloorToInt((p.x - from.x) / Cell), j0 = Mathf.FloorToInt((p.y - from.y) / Cell);
        for (int j = j0; j <= j0 + 1; j++)
            for (int i = i0; i <= i0 + 1; i++)
                if (i >= 0 && j >= 0 && i < across && j < across && blocked[j * across + i]) return true;
        return false;
    }

    public float ReachAt(Vector2 p)
    {
        int k = Index(p);
        return k < 0 ? float.MaxValue : reach[k];
    }

    public bool Walkable(int a, int b, int way) => !sea[b] && !blocked[b] && !steep[a * 9 + way];

    public void Spread(int start)
    {
        for (int k = 0; k < reach.Length; k++)
        {
            reach[k] = float.MaxValue;
            back[k] = -1;
        }
        var queue = new PriorityQueue<int, float>();
        reach[start] = 0f;
        queue.Enqueue(start, 0f);
        while (queue.TryDequeue(out int a, out float d))
        {
            if (d > reach[a]) continue;
            int ai = a % across, aj = a / across;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    if (di == 0 && dj == 0) continue;
                    int bi = ai + di, bj = aj + dj;
                    if (bi < 0 || bj < 0 || bi >= across || bj >= across) continue;
                    int b = bj * across + bi;
                    float step = Cell * (di != 0 && dj != 0 ? 1.41421f : 1f);
                    if (!Walkable(a, b, (dj + 1) * 3 + di + 1)) continue;
                    float rise = Mathf.Abs(height[b] - height[a]) / step;
                    float cost = step * (1f + 2.5f * rise / FjordVillage.PathSteepest) * (1f - worn[b]) + (stream[b] && !stream[a] ? 8f : 0f);
                    if (d + cost < reach[b])
                    {
                        reach[b] = d + cost;
                        back[b] = a;
                        queue.Enqueue(b, reach[b]);
                    }
                }
        }
    }

    public List<int> Trace(int k)
    {
        var cells = new List<int>();
        while (k >= 0)
        {
            cells.Add(k);
            k = back[k];
        }
        return cells;
    }
}

public static class VillageMaker
{
    public const float Half = 170f, WalkMost = 260f, CutBar = 2.5f, FillBar = 2.5f, PadGap = 1.4f, ShoreSpray = 1.2f, WetClear = 3f, CoverReach = 40f, NearBonus = 0.8f, StepOut = 2.4f, KeepOff = 0.8f;
    public const int LeastDwellings = 8, RemakesMost = 12, LandingsMost = 4;

    enum Kind { House, Cottage }

    public static (int doors, int reached, string missed) Reached(FjordVillagePlan plan, Vector2 landing)
    {
        var walk = new WalkField(plan.ground, landing, Half);
        foreach (var b in plan.buildings) Block(walk, b.pad);
        walk.Spread(walk.Index(landing));
        int doors = 0, reached = 0;
        var missed = new List<string>();
        foreach (var b in plan.buildings)
        {
            if (b.use is FjordUse.BoatShed or FjordUse.Store or FjordUse.Privy) continue;
            doors++;
            if (walk.ReachAt(DoorStep(b.door, b.pad.centre)) <= WalkMost) reached++;
            else missed.Add(b.name);
        }
        return (doors, reached, string.Join(", ", missed));
    }

    public static Vector2 DoorStep(Vector2 door, Vector2 centre) => door + (door - centre).normalized * StepOut;

    readonly struct Candidate
    {
        public readonly Vector2 at;
        public readonly float turn, faces, slope, rise, walk, aspect;
        public readonly int key;

        public Candidate(Vector2 at, float turn, float faces, float slope, float rise, float walk, float aspect, int key)
        {
            this.at = at;
            this.turn = turn;
            this.faces = faces;
            this.slope = slope;
            this.rise = rise;
            this.walk = walk;
            this.aspect = aspect;
            this.key = key;
        }
    }

    public static MadeVillage Make(ISettlementGround g)
    {
        var landings = Landings(g);
        MadeVillage best = null;
        int tried = 0;
        var tries = new List<string>();
        foreach (var (landing, seaward) in landings)
        {
            if (tried >= LandingsMost) break;
            tried++;
            var made = AtLanding(g, landing, seaward);
            made.landingsTried = tried;
            tries.Add($"landing ({landing.x:0}, {landing.y:0}): {Dwellings(made.plan)} dwellings, {made.remade} remakes, {made.faults.Count} faults left{(made.faults.Count > 0 ? " (" + string.Join("; ", made.faults) + ")" : "")}");
            made.tries = tries;
            if (best == null || made.plan.buildings.Count > best.plan.buildings.Count) best = made;
            if (Dwellings(made.plan) >= LeastDwellings && made.faults.Count == 0) return made;
        }
        if (best != null) best.tries = tries;
        return best;
    }

    static int Dwellings(FjordVillagePlan plan) => plan.buildings.FindAll(b => b.use is FjordUse.Cottage or FjordUse.House).Count;

    static float Unit(ISettlementGround g, int i, int k, int salt) => Seeded.Unit(g.Seed * 7919 + salt, i, k);

    public static List<(Vector2 at, Vector2 seaward)> Landings(ISettlementGround g)
    {
        const float step = 4f, around = 100f;
        var min = g.Bounds.min;
        int nx = Mathf.FloorToInt(g.Bounds.Size.x / step), nz = Mathf.FloorToInt(g.Bounds.Size.y / step);
        var h = new float[nx * nz];
        for (int j = 0; j < nz; j++)
            for (int i = 0; i < nx; i++) h[j * nx + i] = g.Height(min.x + i * step, min.y + j * step);
        var flat = new int[(nx + 1) * (nz + 1)];
        var open = new int[(nx + 1) * (nz + 1)];
        for (int j = 0; j < nz; j++)
            for (int i = 0; i < nx; i++)
            {
                int k = j * nx + i;
                bool gentle = false;
                if (i > 0 && j > 0 && i < nx - 1 && j < nz - 1 && h[k] > g.Water + ShoreSpray)
                {
                    float dx = h[k + 1] - h[k - 1], dz = h[k + nx] - h[k - nx];
                    gentle = Mathf.Sqrt(dx * dx + dz * dz) / (2f * step) < FjordVillage.AlleySteepest;
                }
                flat[(j + 1) * (nx + 1) + i + 1] = (gentle ? 1 : 0) + flat[j * (nx + 1) + i + 1] + flat[(j + 1) * (nx + 1) + i] - flat[j * (nx + 1) + i];
                open[(j + 1) * (nx + 1) + i + 1] = (h[k] < g.Water - 3f ? 1 : 0) + open[j * (nx + 1) + i + 1] + open[(j + 1) * (nx + 1) + i] - open[j * (nx + 1) + i];
            }
        int Flat(int[] sum, int i0, int j0, int i1, int j1)
        {
            i0 = Mathf.Clamp(i0, 0, nx); i1 = Mathf.Clamp(i1, 0, nx); j0 = Mathf.Clamp(j0, 0, nz); j1 = Mathf.Clamp(j1, 0, nz);
            return sum[j1 * (nx + 1) + i1] - sum[j0 * (nx + 1) + i1] - sum[j1 * (nx + 1) + i0] + sum[j0 * (nx + 1) + i0];
        }
        var weather = g.Marks.Has(MakerGround.Weather) ? g.Marks.PointOf(MakerGround.Weather).normalized : Vector2.zero;
        var openSea = OpenSea(h, nx, nz, g.Water);
        var found = new List<(Vector2 at, Vector2 seaward, float score)>();
        int r = Mathf.RoundToInt(around / step);
        for (int j = 2; j < nz - 2; j++)
            for (int i = 2; i < nx - 2; i++)
            {
                int k = j * nx + i;
                if (h[k] < g.Water + 0.3f || h[k] > g.Water + 2.5f) continue;
                var at = min + new Vector2(i, j) * step;
                if (g.Wet(at.x, at.y)) continue;
                var seaward = Vector2.zero;
                for (int dj = -2; dj <= 2; dj++)
                    for (int di = -2; di <= 2; di++)
                        if (h[(j + dj) * nx + i + di] < g.Water - 0.3f && openSea[(j + dj) * nx + i + di]) seaward += new Vector2(di, dj);
                if (seaward.sqrMagnitude < 1e-3f) continue;
                seaward.Normalize();
                bool boats = false;
                for (float d = 4f; d <= 30f && !boats; d += 2f)
                {
                    var q = at + seaward * d;
                    boats = g.Height(q.x, q.y) < g.Water - 1.5f;
                }
                if (!boats) continue;
                var back = at - seaward * 10f;
                float behind = Mathf.Abs(g.Height(back.x, back.y) - h[k]) / 10f;
                if (behind > FjordVillage.AlleySteepest) continue;
                float room = Flat(flat, i - r, j - r, i + r + 1, j + r + 1) * step * step;
                float sea = Flat(open, i - r, j - r, i + r + 1, j + r + 1) / (float)((2 * r + 1) * (2 * r + 1));
                float score = room * (0.4f + sea) * (1f - 0.35f * Mathf.Max(0f, Vector2.Dot(seaward, weather))) * (1f + 0.05f * Unit(g, i, j, 11));
                found.Add((at, seaward, score));
            }
        found.Sort((a, b) => b.score.CompareTo(a.score));
        var kept = new List<(Vector2, Vector2)>();
        foreach (var f in found)
        {
            bool near = false;
            foreach (var (k, _) in kept) near |= Vector2.Distance(k, f.at) < 150f;
            if (!near) kept.Add((f.at, f.seaward));
            if (kept.Count >= 8) break;
        }
        return kept;
    }

    static bool[] OpenSea(float[] h, int nx, int nz, float water)
    {
        var label = new int[h.Length];
        var sizes = new List<int> { 0 };
        var stack = new Stack<int>();
        for (int k = 0; k < h.Length; k++)
        {
            if (h[k] >= water || label[k] != 0) continue;
            int id = sizes.Count, size = 0;
            sizes.Add(0);
            label[k] = id;
            stack.Push(k);
            while (stack.Count > 0)
            {
                int a = stack.Pop();
                size++;
                int ai = a % nx, aj = a / nx;
                foreach (var (di, dj) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    int bi = ai + di, bj = aj + dj;
                    if (bi < 0 || bj < 0 || bi >= nx || bj >= nz) continue;
                    int b = bj * nx + bi;
                    if (h[b] >= water || label[b] != 0) continue;
                    label[b] = id;
                    stack.Push(b);
                }
            }
            sizes[id] = size;
        }
        int largest = 0;
        for (int id = 1; id < sizes.Count; id++)
            if (sizes[id] > sizes[largest]) largest = id;
        var open = new bool[h.Length];
        for (int k = 0; k < h.Length; k++) open[k] = largest > 0 && label[k] == largest;
        return open;
    }

    static MadeVillage AtLanding(ISettlementGround g, Vector2 landing, Vector2 seaward)
    {
        var walk = new WalkField(g, landing, Half);
        int start = walk.Index(landing);
        var weather = g.Marks.Has(MakerGround.Weather) ? g.Marks.PointOf(MakerGround.Weather).normalized : Vector2.zero;
        var saved = new FjordVillagePlan(g);
        Landing(saved, walk, landing, seaward);
        var savedBlocked = (bool[])walk.blocked.Clone();
        var struck = new HashSet<int>();
        MadeVillage made = null;
        var why = new List<string>();
        for (int round = 0; round <= RemakesMost; round++)
        {
            Array.Copy(savedBlocked, walk.blocked, savedBlocked.Length);
            Array.Clear(walk.worn, 0, walk.worn.Length);
            var plan = new FjordVillagePlan(g);
            plan.buildings.AddRange(saved.buildings);
            plan.works.AddRange(saved.works);
            plan.yards.AddRange(saved.yards);
            walk.Spread(start);
            var keys = new Dictionary<string, int>();
            Dwell(plan, walk, start, weather, Kind.House, 3, struck, keys);
            Dwell(plan, walk, start, weather, Kind.Cottage, 11 + Mathf.FloorToInt(6f * Unit(g, 1, 0, 21)), struck, keys);
            Ways(plan, walk, start);
            Yards(plan, walk);
            Meadows(plan, walk, start);
            made = new MadeVillage { plan = plan, landing = landing, seaward = seaward, remade = round, walk = walk };
            made.why.AddRange(why);
            Check(made, keys, out int blame);
            if (made.faults.Count == 0 || blame < 0) break;
            why.Add(made.faults[0]);
            struck.Add(blame);
        }
        Cover(made);
        return made;
    }

    static void Landing(FjordVillagePlan plan, WalkField walk, Vector2 landing, Vector2 seaward)
    {
        var g = plan.ground;
        var foot = landing;
        for (float d = 0f; d < 40f; d += 1f)
        {
            foot = landing + seaward * d;
            if (g.Height(foot.x, foot.y) < g.Water - 1.2f) break;
        }
        var head = landing - seaward * 4f;
        plan.works.Add(new FjordWork("the slipway", FjordWorkKind.Slipway, head, foot, 4f, 0f));
        var along = new Vector2(-seaward.y, seaward.x);
        float turn = Mathf.Atan2(seaward.y, seaward.x) * Mathf.Rad2Deg;
        int sheds = 0;
        foreach (float side in new[] { 1f, -1f, 2f, -2f, 3f, -3f })
        {
            if (sheds >= 2) break;
            var at = landing + along * (side * 9f) - seaward * 3f;
            for (int k = 0; k < 8 && g.Height(at.x, at.y) < g.Water + 0.6f; k++) at -= seaward * 1.5f;
            var pad = FjordVillage.PadOn(g, at, new Vector2(10f, 6f), turn, FjordVillage.Rule.Level);
            if (pad.cut > 1.2f || pad.fill > 1.2f || pad.low < g.Water + 0.2f) continue;
            bool clash = false;
            foreach (var b in plan.buildings) clash |= FjordVillage.Overlap(b.pad, pad, 1f);
            if (clash) continue;
            sheds++;
            var door = at + seaward * 5f;
            plan.buildings.Add(new FjordBuilding(sheds == 1 ? "the boat shed" : "the second boat shed", FjordUse.BoatShed, pad, 2.4f, FjordRoof.Turf, 30f, 1, 60, FjordState.Worn, door));
            Block(walk, pad);
        }
        var yard = new FjordPad(landing - seaward * 6f, new Vector2(10f, 22f), turn, 0f, 0f, 0f, 0f, 0f, Vector2.zero);
        plan.yards.Add(new FjordYard("the shore hard", FjordSurface.Shingle, yard.Corners));
    }

    public static void Block(WalkField walk, FjordPad pad)
    {
        float r = Mathf.Max(pad.size.x, pad.size.y) * 0.75f + KeepOff + WalkField.Cell;
        int i0 = Mathf.FloorToInt((pad.centre.x - r - walk.from.x) / WalkField.Cell), i1 = Mathf.CeilToInt((pad.centre.x + r - walk.from.x) / WalkField.Cell);
        int j0 = Mathf.FloorToInt((pad.centre.y - r - walk.from.y) / WalkField.Cell), j1 = Mathf.CeilToInt((pad.centre.y + r - walk.from.y) / WalkField.Cell);
        for (int j = Mathf.Max(0, j0); j <= Mathf.Min(walk.across - 1, j1); j++)
            for (int i = Mathf.Max(0, i0); i <= Mathf.Min(walk.across - 1, i1); i++)
                if (pad.Holds(walk.At(i, j), KeepOff)) walk.blocked[j * walk.across + i] = true;
    }

    static Vector2 Door(Vector2 at, float faces, Vector2 size, float turn)
    {
        var pad = new FjordPad(at, size, turn, 0f, 0f, 0f, 0f, 0f, Vector2.zero);
        var f = new Vector2(Mathf.Cos(faces * Mathf.Deg2Rad), Mathf.Sin(faces * Mathf.Deg2Rad));
        float a = Vector2.Dot(f, pad.Along), c = Vector2.Dot(f, pad.Across);
        return Mathf.Abs(a) * size.y > Mathf.Abs(c) * size.x ? at + pad.Along * (Mathf.Sign(a) * size.x * 0.5f) : at + pad.Across * (Mathf.Sign(c) * size.y * 0.5f);
    }

    static Vector2 Size(Kind kind, ISettlementGround g, int key) => kind == Kind.House ? new Vector2(10f, 6.5f) : new Vector2(5f + 2.5f * Unit(g, key, 1, 31), 4.2f + 0.8f * Unit(g, key, 2, 31));

    static List<Candidate> Candidates(ISettlementGround g, WalkField walk, Vector2 weather, Kind kind)
    {
        var list = new List<Candidate>();
        for (int k = 0; k < walk.reach.Length; k++)
        {
            if (walk.reach[k] > WalkMost || walk.blocked[k] || walk.stream[k]) continue;
            var at = walk.At(k);
            float rise = walk.height[k] - g.Water;
            if (rise < ShoreSpray + (kind == Kind.House ? 0.7f : 0.5f)) continue;
            var down = SettlementSums.Downhill(g, at.x, at.y);
            float slope = down.magnitude;
            if (slope > FjordVillage.PathSteepest) continue;
            var downWay = slope > 1e-4f ? down / slope : -Vector2.up;
            var contour = new Vector2(-downWay.y, downWay.x);
            float turn = Mathf.Atan2(contour.y, contour.x) * Mathf.Rad2Deg + 4f * (Unit(g, k, 3, 41) - 0.5f);
            float faces = Mathf.Atan2(downWay.y, downWay.x) * Mathf.Rad2Deg;
            list.Add(new Candidate(at, turn, faces, slope, rise, walk.reach[k], Vector2.Dot(downWay, weather) * Mathf.Clamp01(slope / 0.05f), k));
        }
        return list;
    }

    static float Score(ISettlementGround g, Kind kind, Candidate c, FjordVillagePlan plan)
    {
        float s = -6f * c.slope - 0.6f * c.aspect + 0.15f * Unit(g, c.key, 4, 51);
        if (kind == Kind.House)
        {
            s -= c.walk / 90f;
            s += c.rise >= 4f && c.rise <= 20f ? 0.6f : -0.05f * Mathf.Abs(c.rise - 12f);
        }
        else
        {
            s -= c.walk / 70f;
            s -= c.rise < 2.5f ? (2.5f - c.rise) * 0.5f : c.rise > 20f ? (c.rise - 20f) * 0.08f : 0f;
            if (plan == null) return s;
            float nearest = float.MaxValue;
            foreach (var b in plan.buildings)
                if (b.use is FjordUse.Cottage or FjordUse.House) nearest = Mathf.Min(nearest, Vector2.Distance(b.pad.centre, c.at));
            if (nearest < float.MaxValue) s += nearest <= 16f ? NearBonus : nearest > 30f ? -1.5f : 0f;
        }
        return s;
    }

    static float Estimate(ISettlementGround g, Vector2 at, Vector2 size, float turn, bool level, out float fill)
    {
        var along = new Vector2(Mathf.Cos(turn * Mathf.Deg2Rad), Mathf.Sin(turn * Mathf.Deg2Rad));
        var across = new Vector2(-along.y, along.x);
        float low = float.MaxValue, high = float.MinValue;
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++)
            {
                var p = at + along * (i * size.x * 0.5f) + across * (j * size.y * 0.5f);
                float h = g.Height(p.x, p.y);
                low = Mathf.Min(low, h);
                high = Mathf.Max(high, h);
            }
        float floor = level ? (low + high) * 0.5f : high + FjordVillage.FootingHigh;
        fill = floor - low;
        return Mathf.Max(0f, high - floor);
    }

    static void Dwell(FjordVillagePlan plan, WalkField walk, int start, Vector2 weather, Kind kind, int wanted, HashSet<int> struck, Dictionary<string, int> keys)
    {
        var g = plan.ground;
        var candidates = Candidates(g, walk, weather, kind);
        var fixedScore = new float[candidates.Count];
        for (int c = 0; c < candidates.Count; c++) fixedScore[c] = Score(g, kind, candidates[c], null);
        var order = new int[candidates.Count];
        for (int c = 0; c < order.Length; c++) order[c] = c;
        Array.Sort(order, (a, b) => fixedScore[b].CompareTo(fixedScore[a]));
        var dead = new bool[candidates.Count];
        int placed = 0;
        while (placed < wanted)
        {
            int best = -1;
            float top = float.MinValue;
            foreach (int c in order)
            {
                if (dead[c]) continue;
                if (fixedScore[c] + NearBonus < top) break;
                float s = Score(g, kind, candidates[c], plan);
                if (s > top)
                {
                    top = s;
                    best = c;
                }
            }
            if (best < 0) return;
            dead[best] = true;
            var cand = candidates[best];
            if (struck.Contains(cand.key * 2 + (int)kind)) continue;
            var size = Size(kind, g, cand.key);
            float cut = Estimate(g, cand.at, size, cand.turn, kind == Kind.House, out float fill);
            if (cut > CutBar || fill > FillBar) continue;
            var footprint = new FjordPad(cand.at, size, cand.turn, 0f, 0f, 0f, 0f, 0f, Vector2.zero);
            bool clash = false;
            foreach (var b in plan.buildings) clash |= FjordVillage.Overlap(b.pad, footprint, b.use == FjordUse.BoatShed ? 3f : PadGap);
            foreach (var w in plan.works) clash |= FjordVillage.ToLine(new[] { w.from, w.to }, cand.at) < Mathf.Max(size.x, size.y) * 0.5f + 3f;
            if (clash) continue;
            bool wet = false;
            for (float a = 0f; a < 360f && !wet; a += 45f)
            {
                var p = cand.at + new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)) * (Mathf.Max(size.x, size.y) * 0.5f + WetClear);
                wet = g.Wet(p.x, p.y) || g.Height(p.x, p.y) < g.Water + 0.5f;
            }
            if (wet) continue;
            var door = Door(cand.at, cand.faces, size, cand.turn);
            var step = DoorStep(door, cand.at);
            if (walk.ReachAt(step) > WalkMost) continue;
            var blockedBefore = (bool[])walk.blocked.Clone();
            var pad = FjordVillage.PadOn(g, cand.at, size, cand.turn, kind == Kind.House ? FjordVillage.Rule.Level : FjordVillage.Rule.OnGround);
            Block(walk, pad);
            walk.Spread(start);
            bool all = walk.ReachAt(step) <= WalkMost;
            foreach (var b in plan.buildings)
                if (b.use != FjordUse.BoatShed) all &= walk.ReachAt(DoorStep(b.door, b.pad.centre)) <= WalkMost;
            if (!all)
            {
                Array.Copy(blockedBefore, walk.blocked, blockedBefore.Length);
                walk.Spread(start);
                continue;
            }
            placed++;
            string name = kind == Kind.House ? $"house {placed}" : $"cottage {placed}";
            keys[name] = cand.key * 2 + (int)kind;
            int age = 30 + Mathf.FloorToInt(120f * Unit(g, cand.key, 5, 61));
            var state = (FjordState)Mathf.FloorToInt(3.99f * Unit(g, cand.key, 6, 61));
            if (kind == Kind.House) plan.buildings.Add(new FjordBuilding(name, FjordUse.House, pad, 4.6f, FjordRoof.Slate, 38f, 2, age, state, door));
            else plan.buildings.Add(new FjordBuilding(name, FjordUse.Cottage, pad, 2.1f + 0.2f * Unit(g, cand.key, 7, 61), FjordRoof.Turf, 28f + 4f * Unit(g, cand.key, 8, 61), 1, age, state, door));
        }
    }

    static void Ways(FjordVillagePlan plan, WalkField walk, int start)
    {
        var doors = new List<(FjordBuilding b, int cell)>();
        foreach (var b in plan.buildings)
        {
            if (b.use == FjordUse.BoatShed) continue;
            int k = walk.Index(DoorStep(b.door, b.pad.centre));
            if (k >= 0 && walk.reach[k] < float.MaxValue) doors.Add((b, k));
        }
        doors.Sort((a, b) => walk.reach[b.cell].CompareTo(walk.reach[a.cell]));
        var used = new int[walk.reach.Length];
        var traced = new List<(FjordBuilding b, List<int> cells)>();
        foreach (var (b, cell) in doors)
        {
            walk.Spread(start);
            var cells = walk.Trace(cell);
            var piece = new List<int>();
            foreach (int k in cells)
            {
                piece.Add(k);
                if (used[k] > 0) break;
            }
            foreach (int k in cells) used[k]++;
            foreach (int k in piece) walk.worn[k] = 0.6f;
            traced.Add((b, piece));
        }
        walk.Spread(start);
        foreach (var (b, piece) in traced)
        {
            int load = used[piece[piece.Count / 2]];
            var points = new List<Vector2> { b.door };
            foreach (int k in piece) points.Add(walk.At(k));
            var line = Simplify(walk, points);
            if (load >= 6) plan.lanes.Add(new FjordLane($"{b.name}'s lane", FjordWay.Lane, FjordSurface.TroddenEarth, 3f, line));
            else if (load >= 3) plan.lanes.Add(new FjordLane($"{b.name}'s alley", FjordWay.Alley, FjordSurface.TroddenEarth, 1.6f, line));
            else plan.lanes.Add(new FjordLane($"{b.name}'s worn path", FjordWay.Path, FjordSurface.TroddenEarth, 1.1f, line));
        }
    }

    static Vector2[] Simplify(WalkField walk, List<Vector2> points)
    {
        var keep = new List<Vector2> { points[0] };
        int i = 0;
        while (i < points.Count - 1)
        {
            int j = Math.Min(points.Count - 1, i + 1);
            for (int t = points.Count - 1; t > i + 1; t--)
                if (Straight(walk, points, i, t))
                {
                    j = t;
                    break;
                }
            keep.Add(points[j]);
            i = j;
        }
        return keep.ToArray();
    }

    static bool Straight(WalkField walk, List<Vector2> points, int a, int b)
    {
        for (int m = a + 1; m < b; m++)
            if (FjordVillage.ToLine(new[] { points[a], points[b] }, points[m]) > 1.2f) return false;
        float len = Vector2.Distance(points[a], points[b]);
        for (float s = 0f; s <= len; s += 0.5f)
        {
            var p = Vector2.Lerp(points[a], points[b], len > 0f ? s / len : 0f);
            if (s > StepOut && walk.Near(p)) return false;
            var q = Vector2.Lerp(points[a], points[b], len > 0f ? Mathf.Min(len, s + 1f) / len : 0f);
            if (Mathf.Abs(walk.ground.Height(q.x, q.y) - walk.ground.Height(p.x, p.y)) > FjordVillage.PathSteepest * Mathf.Max(0.01f, Vector2.Distance(p, q)) && s > 1.5f) return false;
        }
        return true;
    }

    static void Yards(FjordVillagePlan plan, WalkField walk)
    {
        var g = plan.ground;
        int n = 0;
        foreach (var b in plan.buildings.ToArray())
        {
            n++;
            if (b.use == FjordUse.Cottage)
            {
                var pad = b.pad;
                var f = (b.door - pad.centre).normalized;
                var c = pad.Corners;
                var edge = new Vector2[4];
                for (int i = 0; i < 4; i++)
                {
                    var d = c[i] - pad.centre;
                    var side = d - f * Vector2.Dot(d, f);
                    edge[i] = c[i] + side.normalized * 0.6f + (Vector2.Dot(d, f) > 0f ? f * 0.4f : -f * 2f);
                }
                float u = Unit(g, n, 9, 71);
                var bound = u < 0.45f ? FjordBound.None : u < 0.8f ? FjordBound.WattleFence : FjordBound.PalingFence;
                plan.plots.Add(new FjordPlot($"{b.name}'s yard", b.name, FjordUse.Cottage, Hull(edge), new[] { bound, bound, bound, bound }));
            }
            else if (b.use == FjordUse.House)
            {
                var size = new Vector2(9f, 6f);
                FjordPad bestPad = default;
                float least = float.MaxValue;
                foreach (float a in new[] { 0f, 90f, 180f, 270f })
                    foreach (float r in new[] { 9f, 12f })
                    {
                        var dir = new Vector2(Mathf.Cos((b.pad.turn + a) * Mathf.Deg2Rad), Mathf.Sin((b.pad.turn + a) * Mathf.Deg2Rad));
                        var at = b.pad.centre + dir * r;
                        var garden = FjordVillage.PadOn(g, at, size, b.pad.turn, FjordVillage.Rule.Level);
                        if (walk.ReachAt(at) > WalkMost || Taken(plan, garden, b)) continue;
                        float spread = garden.high - garden.low;
                        if (spread < least)
                        {
                            least = spread;
                            bestPad = garden;
                        }
                    }
                if (least == float.MaxValue || least > 2f * CutBar) continue;
                plan.terraces.Add(bestPad);
                var corners = new List<Vector2>();
                foreach (var pad in new[] { b.pad, bestPad })
                    foreach (var c in new FjordPad(pad.centre, pad.size + new Vector2(3f, 3f), pad.turn, 0f, 0f, 0f, 0f, 0f, Vector2.zero).Corners) corners.Add(c);
                var edge = FjordVillage.ConvexHull(corners);
                var bounds = new FjordBound[edge.Length];
                for (int i = 0; i < edge.Length; i++)
                {
                    var d = edge[(i + 1) % edge.Length] - edge[i];
                    var normal = new Vector2(d.y, -d.x).normalized;
                    float facing = Vector2.Dot(normal, b.pad.downhill);
                    bounds[i] = facing > 0.5f ? FjordBound.RetainingWall : facing < -0.5f ? FjordBound.DryStoneWall : FjordBound.Hedge;
                }
                plan.plots.Add(new FjordPlot($"{b.name}'s ground", b.name, FjordUse.House, edge, bounds));
            }
        }
    }

    static bool Taken(FjordVillagePlan plan, FjordPad pad, FjordBuilding except = default)
    {
        foreach (var b in plan.buildings)
            if (b.name != except.name && FjordVillage.Overlap(b.pad, pad, 1f)) return true;
        foreach (var t in plan.terraces)
            if (FjordVillage.Overlap(t, pad, 0.5f)) return true;
        var corners = pad.Corners;
        foreach (var p in plan.plots)
            if (p.owner != except.name && Apart(p.edge, corners) < 0.1f) return true;
        foreach (var y in plan.yards)
            if (Apart(y.edge, corners) < 0.5f) return true;
        return false;
    }

    static float Apart(Vector2[] a, Vector2[] b)
    {
        float most = float.MinValue;
        foreach (var poly in new[] { a, b })
            for (int i = 0; i < poly.Length; i++)
            {
                var d = poly[(i + 1) % poly.Length] - poly[i];
                var axis = new Vector2(-d.y, d.x).normalized;
                float a0 = float.MaxValue, a1 = float.MinValue, b0 = float.MaxValue, b1 = float.MinValue;
                foreach (var c in a)
                {
                    a0 = Mathf.Min(a0, Vector2.Dot(c, axis));
                    a1 = Mathf.Max(a1, Vector2.Dot(c, axis));
                }
                foreach (var c in b)
                {
                    b0 = Mathf.Min(b0, Vector2.Dot(c, axis));
                    b1 = Mathf.Max(b1, Vector2.Dot(c, axis));
                }
                most = Mathf.Max(most, Mathf.Max(b0 - a1, a0 - b1));
            }
        return most;
    }

    public const int MeadowsMost = 6;
    static readonly Vector2 MeadowSize = new(24f, 18f);

    static void Meadows(FjordVillagePlan plan, WalkField walk, int start)
    {
        var g = plan.ground;
        var middle = Vector2.zero;
        int lived = 0;
        foreach (var b in plan.buildings)
            if (b.use is FjordUse.Cottage or FjordUse.House)
            {
                middle += b.pad.centre;
                lived++;
            }
        if (lived == 0) return;
        middle /= lived;
        var spots = new List<(Vector2 at, float turn, float score)>();
        for (int k = 0; k < walk.reach.Length; k += 2)
        {
            if (walk.reach[k] > WalkMost * 0.7f || walk.blocked[k] || walk.stream[k] || walk.sea[k]) continue;
            var at = walk.At(k);
            var down = SettlementSums.Downhill(g, at.x, at.y);
            if (down.magnitude > FjordVillage.LaneSteepest || walk.height[k] < g.Water + ShoreSpray) continue;
            float turn = down.sqrMagnitude > 1e-6f ? Mathf.Atan2(down.x, -down.y) * Mathf.Rad2Deg : 0f;
            spots.Add((at, turn, MeadowScore(g, down.magnitude, at, middle, k)));
        }
        spots.Sort((a, b) => b.score.CompareTo(a.score));
        var laid = new List<FjordPad>();
        while (laid.Count < MeadowsMost)
        {
            FjordPad best = default;
            float top = float.MinValue;
            int slot = 0;
            foreach (var m in laid)
                foreach (var way in new[] { m.Along * (MeadowSize.x + 0.3f), -m.Along * (MeadowSize.x + 0.3f), m.Across * (MeadowSize.y + 0.3f), -m.Across * (MeadowSize.y + 0.3f) })
                {
                    slot++;
                    var pad = new FjordPad(m.centre + way, MeadowSize, m.turn, 0f, 0f, 0f, 0f, 0f, Vector2.zero);
                    if (!Fits(plan, walk, pad, out float slope)) continue;
                    float score = MeadowScore(g, slope, pad.centre, middle, slot);
                    if (score > top)
                    {
                        top = score;
                        best = pad;
                    }
                }
            if (top == float.MinValue)
                foreach (var (at, turn, _) in spots)
                {
                    var pad = new FjordPad(at, MeadowSize, turn, 0f, 0f, 0f, 0f, 0f, Vector2.zero);
                    if (!Fits(plan, walk, pad, out _)) continue;
                    best = pad;
                    top = 0f;
                    break;
                }
            if (top == float.MinValue) return;
            laid.Add(best);
            int n = laid.Count;
            plan.plots.Add(new FjordPlot($"meadow {n}", "the village", FjordUse.HayBarn, best.Corners, new[] { FjordBound.DryStoneWall, FjordBound.DryStoneWall, FjordBound.DryStoneWall, FjordBound.DryStoneWall }));
            plan.works.Add(new FjordWork($"meadow {n}'s hay rack", FjordWorkKind.HayRack, best.centre - best.Along * 7f + best.Across * 4f, best.centre + best.Along * 7f + best.Across * 4f, 0.5f, 1.7f));
        }
    }

    static float MeadowScore(ISettlementGround g, float slope, Vector2 at, Vector2 middle, int key) => -8f * slope - Vector2.Distance(at, middle) / 60f + 0.1f * Unit(g, key, 10, 81);

    static bool Fits(FjordVillagePlan plan, WalkField walk, FjordPad pad, out float slope)
    {
        var g = plan.ground;
        slope = 0f;
        if (Taken(plan, pad)) return false;
        float low = float.MaxValue, high = float.MinValue;
        for (float x = -0.5f * pad.size.x; x <= 0.5f * pad.size.x; x += 1f)
            for (float z = -0.5f * pad.size.y; z <= 0.5f * pad.size.y; z += 1f)
            {
                var p = pad.centre + pad.Along * x + pad.Across * z;
                int k = walk.Index(p);
                if (k < 0 || walk.sea[k] || walk.stream[k] || walk.blocked[k] || walk.reach[k] > WalkMost || g.Wet(p.x, p.y) || walk.height[k] < g.Water + ShoreSpray) return false;
                float h = g.Height(p.x, p.y);
                low = Mathf.Min(low, h);
                high = Mathf.Max(high, h);
            }
        slope = (high - low) / pad.size.x;
        if (slope > FjordVillage.LaneSteepest) return false;
        foreach (var w in plan.works)
            if (w.kind == FjordWorkKind.Slipway && FjordVillage.ToLine(new[] { w.from, w.to }, pad.centre) < 16f) return false;
        return true;
    }

    static Vector2[] Hull(Vector2[] four)
    {
        var mid = (four[0] + four[1] + four[2] + four[3]) * 0.25f;
        var list = new List<Vector2>(four);
        list.Sort((a, b) => Mathf.Atan2(a.y - mid.y, a.x - mid.x).CompareTo(Mathf.Atan2(b.y - mid.y, b.x - mid.x)));
        return list.ToArray();
    }

    static void Check(MadeVillage made, Dictionary<string, int> keys, out int blame)
    {
        blame = -1;
        var plan = made.plan;
        var walk = made.walk;
        walk.Spread(walk.Index(made.landing));
        foreach (var b in plan.buildings)
        {
            if (b.use == FjordUse.BoatShed) continue;
            made.doors++;
            float reach = FjordVillage.DoorReach(plan, b.door);
            bool reached = walk.ReachAt(DoorStep(b.door, b.pad.centre)) <= WalkMost && reach <= FjordVillage.WornFrom;
            if (reached) made.doorsReached++;
            else
            {
                made.faults.Add($"{b.name}'s door is not reached ({reach:0.0} m from a way)");
                if (blame < 0 && keys.TryGetValue(b.name, out int k)) blame = k;
            }
        }
        foreach (var pad in plan.Pads)
        {
            made.deepestCut = Mathf.Max(made.deepestCut, pad.cut);
            made.deepestFill = Mathf.Max(made.deepestFill, pad.fill);
            if (pad.cut <= CutBar && pad.fill <= FillBar) continue;
            made.padsOverBar++;
            foreach (var b in plan.buildings)
                if (b.pad.centre == pad.centre)
                {
                    made.faults.Add($"{b.name}'s pad is cut {pad.cut:0.00} m and filled {pad.fill:0.00} m, over the bar");
                    if (blame < 0 && keys.TryGetValue(b.name, out int k)) blame = k;
                }
        }
        foreach (var l in plan.lanes)
        {
            foreach (var b in plan.buildings)
                if (FjordVillage.Crosses(l, b.pad, 1.5f) && !l.name.StartsWith(b.name + "'s"))
                {
                    made.faults.Add($"{l.name} crosses {b.name}");
                    string owner = keys.ContainsKey(b.name) ? b.name : l.name.Substring(0, Math.Max(0, l.name.IndexOf("'s", StringComparison.Ordinal)));
                    if (blame < 0 && keys.TryGetValue(owner, out int k)) blame = k;
                }
            float steepest = Steepest(plan.ground, l, StepOut);
            if (steepest <= FjordVillage.PathSteepest * 1.15f) continue;
            made.faults.Add($"{l.name} is 1 in {1f / steepest:0.0} at its steepest, at ({l.line[0].x:0}, {l.line[0].y:0}) to ({l.line[l.line.Length - 1].x:0}, {l.line[l.line.Length - 1].y:0})");
            foreach (var b in plan.buildings)
                if (blame < 0 && l.name.StartsWith(b.name + "'s") && keys.TryGetValue(b.name, out int k)) blame = k;
        }
    }

    public static float Steepest(ISettlementGround g, FjordLane lane, float skip = 0f)
    {
        float worst = 0f, run = 0f;
        for (int i = 1; i < lane.line.Length; i++)
        {
            var a = lane.line[i - 1];
            var b = lane.line[i];
            int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(a, b) / 2f));
            for (int k = 0; k < n; k++)
            {
                var p = Vector2.Lerp(a, b, k / (float)n);
                var q = Vector2.Lerp(a, b, (k + 1) / (float)n);
                float step = Vector2.Distance(p, q);
                run += step;
                if (run - step < skip) continue;
                worst = Mathf.Max(worst, Mathf.Abs(g.Height(q.x, q.y) - g.Height(p.x, p.y)) / Mathf.Max(0.01f, step));
            }
        }
        return worst;
    }

    static void Cover(MadeVillage made)
    {
        var plan = made.plan;
        var g = plan.ground;
        var walk = made.walk;
        var near = new List<Vector2>();
        foreach (var b in plan.buildings) near.Add(b.pad.centre);
        foreach (var p in plan.plots)
            if (p.use == FjordUse.HayBarn) near.Add((p.edge[0] + p.edge[2]) * 0.5f);
        for (int k = 0; k < walk.reach.Length; k++)
        {
            if (walk.sea[k] || walk.blocked[k] || walk.reach[k] < float.MaxValue) continue;
            var at = walk.At(k);
            bool close = false;
            foreach (var c in near) close |= (c - at).sqrMagnitude < CoverReach * CoverReach;
            if (!close) continue;
            MadeCover kind;
            if (walk.stream[k]) kind = MadeCover.Bog;
            else if (walk.grade[k] > 1f) kind = MadeCover.Cliff;
            else if (walk.grade[k] > FjordVillage.PathSteepest && g.Look(at.x, at.y).rock > 0.3f) kind = MadeCover.Scree;
            else kind = MadeCover.Trees;
            made.cover.Add((at, kind));
        }
    }
}
