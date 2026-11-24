using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The island maker's islands handed to the islands' plan (K02): installed as IslandPlan.Source, it lays a world's islands out once a seed (the seascapes, D33; the great sites and the five cities, D29), makes each island the first time it is asked for (shaped, its sites planned and its ground worked, D28 to D30, D34) and gives it as an IslandPlan whose ground is the made island's own (MadeGround: worked out once, on the ground mesh's own grid, in tiles as they are first asked for, and read between its points as the mesh is drawn), wrapped east to west with the world. Home, the wreck cay and the forest island stay the plan's own. Safe to ask from any thread.
public sealed class MadeGround : IMadeGround
{
    public const int Tile = 32;

    public readonly IslandShape shape;
    public readonly float reach, cell;
    readonly Dictionary<long, float[]> tiles = new();

    public MadeGround(IslandShape shape, float half, float cell)
    {
        this.shape = shape;
        reach = half;
        this.cell = cell;
    }

    public void Warm()
    {
        int points = Mathf.CeilToInt(2f * reach / cell) + 2;
        int tiles = (points + Tile - 1) / Tile;
        for (int tj = 0; tj < tiles; tj++)
            for (int ti = 0; ti < tiles; ti++) TileAt(ti, tj);
    }

    public int TilesMade
    {
        get
        {
            lock (tiles) return tiles.Count;
        }
    }

    public float Peak => Mathf.Max(shape.recipe.peak, 1f);

    public Color Look(MadeLook look) => shape.recipe.biome.Look(GroundOf(look)).colour;

    public Color LookAt(Vector2 local) => shape.recipe.biome.Look(shape.GroundAt(local)).colour;

    public static IslandGround GroundOf(MadeLook look)
    {
        switch (look)
        {
            case MadeLook.Beach: return IslandGround.Beach;
            case MadeLook.Low: return IslandGround.Low;
            case MadeLook.Mid: return IslandGround.Mid;
            case MadeLook.High: return IslandGround.High;
            case MadeLook.Cliff: return IslandGround.Cliff;
            case MadeLook.Road: return IslandGround.Road;
            case MadeLook.Lake: return IslandGround.Lake;
            case MadeLook.River: return IslandGround.River;
            default: return IslandGround.Field;
        }
    }

    public float Exactly(Vector2 local, out float coral, out float rock, out float ashore)
    {
        float h = shape.Height(local, out float inland, out _);
        ashore = inland;
        coral = inland < 0f ? shape.ReefAt(local, inland) : 0f;
        float beach = shape.BeachAt(local);
        rock = inland > -10f ? shape.CliffAt(local, beach) * (1f - IslandShape.Edge(20f, 60f, inland)) : 0f;
        return h;
    }

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
    {
        if (Mathf.Abs(local.x) >= reach || Mathf.Abs(local.y) >= reach) return Exactly(local, out coral, out rock, out ashore);
        float fx = (local.x + reach) / cell, fy = (local.y + reach) / cell;
        int i = (int)fx, j = (int)fy;
        float u = fx - i, v = fy - j;
        var ta = TileAt(i, j, out int ka);
        var tb = TileAt(i + 1, j, out int kb);
        var tc = TileAt(i, j + 1, out int kc);
        var td = TileAt(i + 1, j + 1, out int kd);
        float Mix(int n) => IslandPlan.Between(ta[ka + n], tb[kb + n], tc[kc + n], td[kd + n], u, v);
        coral = Mix(1);
        rock = Mix(2);
        ashore = Mix(3);
        return Mix(0);
    }

    float[] TileAt(int i, int j, out int at)
    {
        int ti = i / Tile, tj = j / Tile;
        at = ((j - tj * Tile) * Tile + (i - ti * Tile)) * 4;
        return TileAt(ti, tj);
    }

    float[] TileAt(int ti, int tj)
    {
        long key = ((long)ti << 32) | (uint)tj;
        lock (tiles)
            if (tiles.TryGetValue(key, out var known)) return known;
        var made = new float[Tile * Tile * 4];
        for (int y = 0; y < Tile; y++)
            for (int x = 0; x < Tile; x++)
            {
                var p = new Vector2((ti * Tile + x) * cell - reach, (tj * Tile + y) * cell - reach);
                int k = (y * Tile + x) * 4;
                made[k] = Exactly(p, out made[k + 1], out made[k + 2], out made[k + 3]);
            }
        lock (tiles)
        {
            if (tiles.TryGetValue(key, out var raced)) return raced;
            tiles[key] = made;
            return made;
        }
    }
}

public sealed class MadeIslands : IIslandSource
{
    sealed class Laid
    {
        public readonly Dictionary<Vector2Int, List<PlacedIsland>> bySquare = new();
        public WorldSites sites;
        public readonly Dictionary<int, IslandPlan> made = new();
        public readonly Dictionary<int, IslandSites> plans = new();
        public readonly Dictionary<int, IslandPlan> outlines = new();
    }

    public const int Workers = 1;
    public const float MakeWithin = 9000f, LookAgainEvery = 0.5f;

    readonly Dictionary<int, Laid> worlds = new();
    readonly List<(Laid w, PlacedIsland p)> waiting = new();
    int working, madeCount;
    bool background;

    public static System.Action<int> Making;

    public int Made => System.Threading.Volatile.Read(ref madeCount);

    public int Waiting
    {
        get
        {
            lock (waiting) return waiting.Count + working;
        }
    }

    public System.Exception Failed { get; private set; }

    public static MadeIslands Use(bool background = false)
    {
        var source = new MadeIslands { background = background };
        IslandPlan.Source = source;
        return source;
    }

    public static void Stop()
    {
        if (IslandPlan.Source is MadeIslands made)
            lock (made.waiting) made.waiting.Clear();
        IslandPlan.Source = null;
    }

    Laid Of(int worldSeed)
    {
        lock (worlds)
        {
            if (worlds.TryGetValue(worldSeed, out var w)) return w;
            w = new Laid();
            var avoid = new List<Vector3>();
            foreach (var p in new[] { IslandPlan.Home(worldSeed), IslandPlan.Wreck(worldSeed), IslandPlan.Forest(worldSeed) }) avoid.Add(new Vector3(p.centre.x, p.centre.y, p.half));
            var placed = IslandLayout.All(worldSeed, avoid);
            foreach (var p in placed)
            {
                var at = new Vector2Int(p.i, p.j);
                if (!w.bySquare.TryGetValue(at, out var list)) w.bySquare[at] = list = new List<PlacedIsland>();
                list.Add(p);
            }
            w.sites = WorldSites.Make(worldSeed, placed);
            worlds[worldSeed] = w;
            return w;
        }
    }

    public IslandSites SitesOf(int worldSeed, int key)
    {
        var w = Of(worldSeed);
        lock (w) return w.plans.TryGetValue(key, out var s) ? s : null;
    }

    public void In(int worldSeed, int i, int j, List<IslandPlan> into)
    {
        long round = World.Rounds(i, 0.0, IslandRecipe.Square, World.SquaresAround);
        int baseI = (int)(i - round * World.SquaresAround);
        var w = Of(worldSeed);
        if (!w.bySquare.TryGetValue(new Vector2Int(baseI, j), out var list)) return;
        foreach (var p in list) into.Add(Plan(w, p).Moved(round * World.Around));
    }

    IslandPlan Plan(Laid w, PlacedIsland p)
    {
        lock (w)
        {
            if (w.made.TryGetValue(p.key, out var known)) return known;
            if (background)
            {
                if (!w.outlines.TryGetValue(p.key, out var outline))
                {
                    w.outlines[p.key] = outline = Outline(p);
                    Ask(w, p);
                }
                return outline;
            }
        }
        return Make(w, p);
    }

    public static IslandPlan Outline(PlacedIsland p)
    {
        var r = p.recipe;
        return new IslandPlan
        {
            kind = r.form == Landform.Shelf ? IslandKind.Cay : IslandKind.High,
            seed = r.seed,
            centre = p.centre,
            half = Mathf.Ceil(r.Reach / 8f) * 8f,
            radius = r.radius,
            stretch = r.stretch,
            turn = r.turn,
            rough = r.rough,
            peak = r.peak,
            reefAt = r.reef == ReefKind.None ? 0f : r.radius + r.reefOut,
            reefWidth = r.reefWidth,
            lagoon = r.lagoon,
            palms = r.biome.id == "palms" ? 1f : 0f,
            rocks = 0,
            outline = true,
        };
    }

    void Ask(Laid w, PlacedIsland p)
    {
        lock (waiting)
        {
            waiting.Add((w, p));
            if (working >= Workers) return;
            working++;
        }
        Task.Run(Work);
    }

    void Work()
    {
        while (true)
        {
            (Laid w, PlacedIsland p) next;
            lock (waiting)
            {
                if (waiting.Count == 0)
                {
                    working--;
                    return;
                }
                var focus = IslandPlan.Focus;
                int best = -1;
                float nearest = MakeWithin;
                for (int k = 0; k < waiting.Count; k++)
                {
                    float d = World.Distance(waiting[k].p.centre, focus) - waiting[k].p.recipe.Reach;
                    if (d < nearest)
                    {
                        nearest = d;
                        best = k;
                    }
                }
                if (best < 0) next = default;
                else
                {
                    next = waiting[best];
                    waiting.RemoveAt(best);
                }
            }
            if (next.w == null)
            {
                System.Threading.Thread.Sleep((int)(LookAgainEvery * 1000f));
                continue;
            }
            try { Make(next.w, next.p); }
            catch (System.Exception e) { Failed = e; }
        }
    }

    IslandPlan Make(Laid w, PlacedIsland p)
    {
        Making?.Invoke(p.key);
        var shape = IslandMaker.Fitted(p.recipe, out _);
        var sites = IslandMaker.Settle(shape, w.sites.GrantOf(p));
        var r = shape.recipe;
        var plan = new IslandPlan
        {
            kind = r.form == Landform.Shelf ? IslandKind.Cay : IslandKind.High,
            seed = r.seed,
            centre = p.centre,
            half = Mathf.Ceil(r.Reach / 8f) * 8f,
            radius = r.radius,
            stretch = r.stretch,
            turn = r.turn,
            rough = r.rough,
            peak = r.peak,
            reefAt = r.reef == ReefKind.None ? 0f : r.radius + r.reefOut,
            reefWidth = r.reefWidth,
            lagoon = r.lagoon,
            palms = r.biome.id == "palms" ? 1f : 0f,
            rocks = 0,
        };
        plan.GridPoints(out float step);
        var ground = new MadeGround(shape, plan.half, step);
        if (background) ground.Warm();
        plan.made = ground;
        lock (w)
        {
            if (w.made.TryGetValue(p.key, out var raced)) return raced;
            w.made[p.key] = plan;
            w.plans[p.key] = sites;
        }
        System.Threading.Interlocked.Increment(ref madeCount);
        IslandPlan.Changed();
        return plan;
    }
}
