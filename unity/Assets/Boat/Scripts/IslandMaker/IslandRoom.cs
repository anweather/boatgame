using System.Collections.Generic;
using UnityEngine;

// Room kept between islands that are given other places than their squares (-no-rows): each body, one island or an archipelago's cluster as one, asks for a place and gets the nearest to it that is clear, the largest first. Places are whole metres and the choosing is in whole numbers, so every machine chooses the same. What never moves (Pinned): the five great cities, whatever reaches within IslandSizes.HomeWaters of home, and the whole cluster of either; nothing comes within home's waters or a city's grown land. An island laid in the Evening Door's quiet water stays in it and no other comes in. An island is as it was laid in all but its place (PlacedIsland.Laid), so its shape, its people and the cities chosen stay the same.
public sealed class IslandRoom
{
    public const int Step = 400, Furthest = 60000, Edge = 125;
    public const float WaterRound = 0.35f;

    public sealed class Body
    {
        public readonly List<PlacedIsland> islands = new();
        public Vector2 middle;
        public float reach;
        public bool pinned;
        public int key;
    }

    struct Disc
    {
        public int x, z, reach;
        public bool vast;
    }

    static readonly Offsets near = new();

    sealed class Offsets
    {
        public readonly List<Vector2Int> all = new();

        public Offsets()
        {
            int most = Furthest / Step;
            for (int j = -most; j <= most; j++)
                for (int i = -most; i <= most; i++)
                    if (i * i + j * j <= most * most) all.Add(new Vector2Int(i, j));
            all.Sort((a, b) =>
            {
                int far = (a.x * a.x + a.y * a.y).CompareTo(b.x * b.x + b.y * b.y);
                return far != 0 ? far : a.y != b.y ? a.y.CompareTo(b.y) : a.x.CompareTo(b.x);
            });
        }
    }

    public readonly List<Body> bodies = new();
    readonly List<Disc> stood = new();
    readonly IList<Vector3> avoid;
    readonly Vector2 home = World.HomeCentre, port;
    public readonly int worldSeed;

    public static int Whole(float metres) => (int)System.Math.Floor(metres + 0.5);

    static int Up(float metres) => (int)System.Math.Ceiling(metres);

    public IslandRoom(int worldSeed, List<PlacedIsland> placed, IList<Vector3> avoid)
    {
        this.worldSeed = worldSeed;
        this.avoid = avoid ?? new List<Vector3>();
        var cities = new HashSet<int>(WorldSites.CitiesOf(worldSeed, placed).cities);
        foreach (var p in placed) p.asLaid = p.centre;
        var clusters = new Dictionary<Vector2Int, Body>();
        float nearest = float.MaxValue;
        port = Vector2.zero;
        foreach (var p in placed)
        {
            Body body = null;
            var square = new Vector2Int(p.i, p.j);
            if (p.sea != Seascape.Archipelago || !clusters.TryGetValue(square, out body))
            {
                body = new Body { key = p.key, middle = p.centre };
                if (p.sea == Seascape.Archipelago) clusters[square] = body;
                bodies.Add(body);
            }
            body.islands.Add(p);
            body.reach = Mathf.Max(body.reach, (p.centre - body.middle).magnitude + p.recipe.LandReach);
            float d = World.Distance(p.centre, home);
            bool city = cities.Contains(p.key);
            body.pinned |= city || d - p.recipe.LandReach < IslandSizes.HomeWaters;
            if (!city) continue;
            float grown = CityIslands.GrownOf(p, placed).LandReach;
            stood.Add(new Disc { x = Whole(p.centre.x), z = Whole(p.centre.y), reach = Up(grown) });
            if (d >= nearest) continue;
            nearest = d;
            port = World.Offset(home, p.centre);
        }
        foreach (var b in bodies)
            if (b.pinned) Stand(b, 0, 0);
        bodies.RemoveAll(b => b.pinned);
        bodies.Sort((a, b) => a.reach != b.reach ? b.reach.CompareTo(a.reach) : a.key.CompareTo(b.key));
    }

    void Stand(Body body, int dx, int dz)
    {
        foreach (var p in body.islands)
        {
            var to = Moved(p, dx, dz);
            if (dx != 0 || dz != 0) p.centre = World.Wrap(new Vector2(to.x, to.z));
            stood.Add(to);
        }
    }

    static Disc Moved(PlacedIsland p, int dx, int dz) => new Disc { x = Whole(p.Laid.x) + dx, z = Whole(p.Laid.y) + dz, reach = Up(p.recipe.LandReach), vast = p.recipe.scale == IslandScale.Vast };

    static long Apart(int ax, int az, int bx, int bz)
    {
        const int Around = (int)World.Around;
        int x = (ax - bx) % Around, z = az - bz;
        if (x < 0) x += Around;
        if (x > Around / 2) x = Around - x;
        return (long)x * x + (long)z * z;
    }

    static long Water(int a, int b) => a + b + Mathf.Max((int)IslandLayout.Apart, (int)(WaterRound * Mathf.Max(a, b)));

    bool Clear(PlacedIsland p, int dx, int dz)
    {
        var d = Moved(p, dx, dz);
        if (d.z + d.reach > (int)World.North - Edge || d.z - d.reach < (int)World.South + Edge) return false;
        long off = d.reach + (int)IslandSizes.HomeWaters;
        if (Apart(d.x, d.z, Whole(home.x), Whole(home.y)) < off * off) return false;
        off = d.reach + (int)EveningDoorPlace.Quiet;
        bool quiet = Apart(d.x, d.z, Whole(EveningDoorPlace.Centre.x), Whole(EveningDoorPlace.Centre.y)) <= off * off;
        if (quiet != EveningDoorPlace.InQuiet(p.Laid, p.recipe.LandReach)) return false;
        foreach (var a in avoid)
        {
            off = Up(a.z) + d.reach + (int)IslandLayout.Apart;
            if (Apart(d.x, d.z, Whole(a.x), Whole(a.y)) < off * off) return false;
        }
        foreach (var o in stood)
        {
            off = d.vast && o.vast ? (int)IslandSizes.VastApart : Water(d.reach, o.reach);
            if (Apart(d.x, d.z, o.x, o.z) < off * off) return false;
        }
        return !p.resized || OffTheWayFromHome(new Vector2(d.x, d.z), d.reach);
    }

    bool OffTheWayFromHome(Vector2 at, float reach)
    {
        var to = World.Offset(home, World.Wrap(at));
        float t = port.sqrMagnitude > 1f ? Mathf.Clamp01(Vector2.Dot(to, port) / port.sqrMagnitude) : 0f;
        return (port * t - to).magnitude >= reach + IslandSizes.WayClear + 1f;
    }

    bool Clear(Body b, int dx, int dz)
    {
        foreach (var p in b.islands)
            if (!Clear(p, dx, dz)) return false;
        return true;
    }

    public bool At(Body b, Vector2 wanted)
    {
        int dx = Whole(World.Toward(b.middle.x, wanted.x)), dz = Whole(wanted.y - b.middle.y);
        if (!Clear(b, dx, dz)) return false;
        Stand(b, dx, dz);
        return true;
    }

    public void Near(Body b, Vector2 wanted)
    {
        int dx = Whole(World.Toward(b.middle.x, wanted.x)), dz = Whole(wanted.y - b.middle.y);
        int turned = (int)(Seeded.Unit(worldSeed, b.key, 970) * 8f);
        foreach (var o in near.all)
        {
            int x = (turned & 1) == 0 ? o.x : -o.x, z = (turned & 2) == 0 ? o.y : -o.y;
            if ((turned & 4) != 0) (x, z) = (z, x);
            if (!Clear(b, dx + x * Step, dz + z * Step)) continue;
            Stand(b, dx + x * Step, dz + z * Step);
            return;
        }
        Stand(b, 0, 0);
    }
}
