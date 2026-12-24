using System.Collections.Generic;
using UnityEngine;

// The grown home island planted as six places, not one green (#202, -home-planted): the shore under the palms, the grove behind the huts where Kas climbs, the gardens at the village's back, the old wood where the stream comes down, the hill's weather side and its lee, and the top; how much of each a place is (HomeShares), worked out once on an 8 m grid; what is laid by hand (the taro, the tall breadfruit, the uncut tree, the seat at the top); and what must stay as it was, which nothing here is laid on: the village and its trees, the dock's way, the hill path and its shrine, the streams, the shores a swimmer comes up on, the home's places, and the lines of sight of HomeWalk. PlantRules.Home lays the rest.
public struct HomeShares
{
    public float shore, grove, wood, weather, lee, top, walked, high, moist;
}

public sealed class HomePlanted
{
    public const string Biome = "home";
    public const float Coarse = 8f, StreamClear = 2.6f, SwimmersShore = 9f, VillageTrees = 46f, DockWay = 9f, RoostTrees = 45f, WoodReach = 92f, HillReach = 300f;
    public const float ShorePalms = 36f, ShoreHigh = 6.5f, TallTree = 23.4f, OldTreeUnderKass = 22.6f, WalkedMost = 0.02f, PalmRoom = 0.6f, CaveDoor = 14f;

    public readonly IslandPlan plan;
    public readonly PlantedIsland planted;
    public HomeWalk walk { get; private set; }
    public HomeGardens gardens { get; private set; }
    public Vector2? oldTree { get; private set; }
    public Vector2 groveAt { get; private set; }

    readonly object gate = new();
    int m;
    HomeShares[] shares;
    float[] ashore, stream;
    List<Vector2> roosts;

    public HomePlanted(IslandPlan plan)
    {
        this.plan = plan;
        planted = new PlantedIsland { biome = Biome, seed = plan.seed * 7 + 41, weatherFrom = GroundLayers.WeatherFrom(plan.seed).normalized, wind = plan.wind, peak = Mathf.Max(plan.Grown.Highest, 1f), home = this };
    }

    public static PlantedIsland For(IslandPlan plan) => plan.Grown == null || plan.path == null ? null : new HomePlanted(plan).planted;

    public float Height(Vector2 p) => plan.Height(plan.centre + p);

    public bool Taken(Vector2 p)
    {
        var world = plan.centre + p;
        if ((world - plan.village).magnitude < plan.VillageReach + 1f) return true;
        if (IslandPlan.VillageStandsOn != null && IslandPlan.VillageStandsOn(plan, world)) return true;
        var v = world - plan.village;
        float along = Vector2.Dot(v, plan.villageWay);
        return along > 0f && along < 80f && (v - plan.villageWay * along).magnitude < DockWay;
    }

    volatile bool ready;

    public void Ready()
    {
        if (ready) return;
        lock (gate)
        {
            if (ready) return;
            Walked();
            Shared();
            ready = true;
        }
    }

    void Walked()
    {
        walk = new HomeWalk(plan, Height);
        gardens = new HomeGardens(walk, Height, Taken, p => plan.path.From(plan.centre + p));
        for (int k = 1; k < walk.path.Count; k++) planted.Add(walk.path[k - 1], walk.path[k], HillPath.Worn);
        planted.rounds.Add(new PlantedIsland.Round { at = walk.top, reach = HillPath.Pad });
        planted.rounds.Add(new PlantedIsland.Round { at = FallsShape.GrownPoolAt(plan.Grown, out _) - plan.centre, reach = CaveDoor });
        if (plan.Places != null)
            foreach (var place in plan.Places.all) planted.rounds.Add(new PlantedIsland.Round { at = place.local, reach = place.clear });
        if (walk.onward.Count > 1)
        {
            planted.trodden.Add(walk.onward);
            for (int k = 1; k < walk.onward.Count; k++) planted.Add(walk.onward[k - 1], walk.onward[k], PlantedIsland.TroddenHalf);
            var end = walk.onward[walk.onward.Count - 1];
            oldTree = Uncut(end, (end - walk.onward[walk.onward.Count - 2]).normalized);
        }
        else if (walk.stream.HasValue) oldTree = Uncut(walk.stream.Value, (walk.stream.Value - walk.top).normalized);
        Seen(walk);
        groveAt = gardens.tree.HasValue ? gardens.tree.Value - walk.toVillage * 8f : walk.village - walk.toVillage * 55f;
    }

    Vector2? Uncut(Vector2 end, Vector2 going)
    {
        Vector2? best = null;
        float least = float.MaxValue;
        for (int k = 0; k < 24; k++)
            for (float r = 9f; r <= 26f; r += 3f)
            {
                float a = k * Mathf.PI / 12f;
                var p = end + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                if (plan.Grown.StreamDistance(plan.centre + p) < 7f || planted.FromAWay(p) < 5f) continue;
                float h = Height(p), rise = Mathf.Max(Mathf.Abs(Height(p + new Vector2(3f, 0f)) - h), Mathf.Abs(Height(p + new Vector2(0f, 3f)) - h)) / 3f;
                float cost = rise * 30f + Mathf.Abs(r - 13f) + 6f * (1f - Vector2.Dot((p - end).normalized, going));
                if (h < 2f || cost >= least) continue;
                least = cost;
                best = p;
            }
        return best;
    }

    void Seen(HomeWalk w)
    {
        Vector3 Eye(Vector2 p) => new(p.x, Height(p) + HomeWalk.Eye, p.y);
        var b = w.bends;
        if (b.Count > 1) w.Look("the red tree over the roofs", Eye(b[1].at), w.village, Height(w.village) + 5f, 1.5f, 16f);
        if (b.Count > 0 && gardens.tree.HasValue) w.Look("the tall breadfruit", Eye(b[0].at), gardens.tree.Value, Height(gardens.tree.Value) + TallTree * 0.5f, 1.2f, 3f);
        if (b.Count > 2) w.Look("the way out", Eye(b[2].at), plan.Grown.gap - plan.centre, 0f, 2f, 26f);
        if (b.Count > 0) w.Look("the mountain and its falls", Eye(b[b.Count - 1].at), plan.Grown.FallsAt - plan.centre, plan.Grown.Height(plan.Grown.FallsAt) - 60f, 2.5f, 60f);
    }

    void Shared()
    {
        roosts = new List<Vector2>();
        if (RoostsOf != null)
            foreach (var r in RoostsOf(plan)) roosts.Add(r - plan.centre);
        m = Mathf.CeilToInt(plan.half * 2f / Coarse) + 1;
        string print = PrintOfShares();
        if (WorkKept.Read(print, r => (shares, ashore, stream) = (r.Take<HomeShares>(), r.Take<float>(), r.Take<float>())) && stream?.Length == m * m) return;
        shares = new HomeShares[m * m];
        ashore = new float[m * m];
        stream = new float[m * m];
        GridRows.Each(m, j =>
        {
            for (int i = 0; i < m; i++) shares[j * m + i] = SharesAt(new Vector2(-plan.half + i * Coarse, -plan.half + j * Coarse), out ashore[j * m + i], out stream[j * m + i]);
        });
        WorkKept.Write(print, w =>
        {
            w.Put(shares);
            w.Put(ashore);
            w.Put(stream);
        });
    }

    string PrintOfShares()
    {
        if (!WorkKept.On) return null;
        var print = WorkKept.Print("home's shares", plan);
        print.Add(planted.lines.Count);
        print.Add(walk.bends.Count);
        foreach (var at in new[] { walk.top, walk.village, groveAt, oldTree ?? Vector2.zero }) print.Near(at);
        return print.Said();
    }

    public static System.Func<IslandPlan, List<Vector2>> RoostsOf;

    static float S(float from, float to, float x) => PlantFields.Step(from, to, x);

    HomeShares SharesAt(Vector2 p, out float ashoreAt, out float streamAt)
    {
        var s = new HomeShares();
        streamAt = 999f;
        ashoreAt = -999f;
        var world = plan.centre + p;
        float h = plan.Shape(world, out _, out _, out float ashore);
        if (h < -1.5f) return s;
        ashoreAt = ashore;
        streamAt = plan.Grown.StreamDistance(world);
        const float broad = 14f;
        var down = new Vector2(Height(p - new Vector2(broad, 0f)) - Height(p + new Vector2(broad, 0f)), Height(p - new Vector2(0f, broad)) - Height(p + new Vector2(0f, broad))) / (2f * broad);
        float faces = Vector2.Dot(down, planted.weatherFrom), fromTop = (p - walk.top).magnitude;
        float hill = S(HillReach + 60f, HillReach - 60f, fromTop);
        s.shore = S(52f, 26f, ashoreAt) * S(8f, 4.5f, h);
        s.top = Mathf.Max(S(30f, 15f, fromTop), S(0.9f, 0.98f, h / planted.peak));
        s.grove = S(62f, 42f, (p - groveAt).magnitude) * S(2.4f, 4f, h);
        float near = oldTree.HasValue ? Mathf.Lerp(0.1f, 1f, S(330f, 200f, (p - oldTree.Value).magnitude)) : 1f;
        s.wood = Mathf.Max(S(WoodReach * near, WoodReach * 0.55f * near, streamAt) * S(110f, 70f, h), oldTree.HasValue ? S(95f, 55f, (p - oldTree.Value).magnitude) : 0f) * S(2f, 4f, h) * (1f - s.shore * 0.7f);
        float open = Mathf.Lerp(S(170f, 230f, h) * 0.7f, S(8f, 12f, h), hill);
        s.weather = Mathf.Clamp01(S(0.02f, 0.2f, faces) + 0.6f * S(-0.02f, 0.06f, faces)) * open * (1f - s.wood) * (1f - s.grove);
        s.lee = S(0.04f, -0.06f, faces) * S(4f, 8f, h) * (1f - s.grove) * (1f - s.wood);
        if (walk.bends.Count > 3)
        {
            float hall = S(34f, 20f, (p - walk.bends[walk.bends.Count - 2].at).magnitude) * (1f - s.top);
            s.lee = Mathf.Max(s.lee, hall);
            s.weather *= 1f - hall;
            s.grove *= 1f - hall;
        }
        s.high = S(190f, 235f, h);
        s.moist = plan.Grown.Wetness(world);
        float people = Mathf.Min(planted.FromAWayWithin(p, 70f), (p - walk.village).magnitude - 40f);
        if (oldTree.HasValue) people = Mathf.Min(people, (p - oldTree.Value).magnitude - 12f);
        s.walked = S(58f, 12f, people);
        return s;
    }

    static float Mix(float a, float b, float c, float d, float u, float v) => Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);

    int Cell(Vector2 p, out float u, out float v)
    {
        float x = Mathf.Clamp((p.x + plan.half) / Coarse, 0f, m - 1.001f), y = Mathf.Clamp((p.y + plan.half) / Coarse, 0f, m - 1.001f);
        int i = (int)x, j = (int)y;
        u = x - i;
        v = y - j;
        return j * m + i;
    }

    public HomeShares At(Vector2 p)
    {
        int k = Cell(p, out float u, out float v);
        HomeShares a = shares[k], b = shares[k + 1], c = shares[k + m], d = shares[k + m + 1];
        return new HomeShares
        {
            shore = Mix(a.shore, b.shore, c.shore, d.shore, u, v),
            grove = Mix(a.grove, b.grove, c.grove, d.grove, u, v),
            wood = Mix(a.wood, b.wood, c.wood, d.wood, u, v),
            weather = Mix(a.weather, b.weather, c.weather, d.weather, u, v),
            lee = Mix(a.lee, b.lee, c.lee, d.lee, u, v),
            top = Mix(a.top, b.top, c.top, d.top, u, v),
            walked = Mix(a.walked, b.walked, c.walked, d.walked, u, v),
            high = Mix(a.high, b.high, c.high, d.high, u, v),
            moist = Mix(a.moist, b.moist, c.moist, d.moist, u, v),
        };
    }

    public float WalkedNear(Vector2 p)
    {
        int k = Cell(p, out _, out _);
        return Mathf.Max(Mathf.Max(shares[k].walked, shares[k + 1].walked), Mathf.Max(shares[k + m].walked, shares[k + m + 1].walked));
    }

    public float Ashore(Vector2 p)
    {
        int k = Cell(p, out float u, out float v);
        return Mix(ashore[k], ashore[k + 1], ashore[k + m], ashore[k + m + 1], u, v);
    }

    public float FromAStream(Vector2 p)
    {
        int k = Cell(p, out float u, out float v);
        float about = Mix(stream[k], stream[k + 1], stream[k + m], stream[k + m + 1], u, v);
        return about < 20f ? plan.Grown.StreamDistance(plan.centre + p) : about;
    }

    public MadeLook GroundAt(Vector2 p, float h, float upright)
    {
        if (h < 0f) return MadeLook.Sea;
        if (FromAStream(p) < StreamClear) return MadeLook.River;
        if (LandLook.GreenAt(p - plan.AnchorShift, h, upright + GrownGroundLook.SteeperAt(GrownGroundLook.Of(plan), h)) < (h < 5f ? 0.45f : 0.12f)) return h < 5f ? MadeLook.Beach : MadeLook.Cliff;
        return h < 40f ? MadeLook.Low : h < 180f ? MadeLook.Mid : MadeLook.High;
    }

    public bool Refuses(Vector2 p, float stem, float crown, float top, float ground)
    {
        if (gardens.Holds(p, crown > 1.4f ? 2.5f + crown * 0.5f : 0.4f) || Taken(p)) return true;
        if (stem > 0f && Ashore(p) < SwimmersShore) return true;
        if (gardens.tree.HasValue && (gardens.tree.Value - p).magnitude < 2f + crown * 0.8f) return true;
        if (oldTree.HasValue && (oldTree.Value - p).magnitude < 4f + crown) return true;
        if ((walk.seat - p).magnitude < 1.5f + crown) return true;
        return top - ground > 0.7f && walk.Hides(p, crown * 0.85f, top);
    }

    public bool Beside(Vector2 p, float reach, float top)
    {
        if (gardens.Holds(p, reach + 2f) || walk.Hides(p, reach, top) || (walk.seat - p).magnitude < reach + 6f) return true;
        for (int k = 0; k < 4; k++)
            if (Taken(p + new Vector2(k == 0 ? reach : k == 1 ? -reach : 0f, k == 2 ? reach : k == 3 ? -reach : 0f))) return true;
        return false;
    }

    public bool KeepsPalm(PalmGroves.Palm palm)
    {
        var p = palm.Foot;
        if ((p - walk.village).magnitude < VillageTrees) return true;
        foreach (var r in roosts)
            if ((r - p).magnitude < RoostTrees) return true;
        if (gardens.Holds(p, 2.5f) || walk.Hides(p, palm.crown * 0.8f, palm.at.y + palm.height)) return false;
        if (gardens.tree.HasValue && (gardens.tree.Value - p).magnitude < 9f) return false;
        if (oldTree.HasValue && (oldTree.Value - p).magnitude < 16f) return false;
        if (Ashore(p) > ShorePalms || palm.at.y > ShoreHigh) return false;
        bool ours = (p - walk.village).magnitude < 420f;
        return PlantFields.At(planted.seed, 81, p, 34f) > (ours ? 0.49f : 0.58f);
    }

    public struct FarCrown
    {
        public Vector2 at;
        public float foot, high, crown;
        public Color leaf;
    }

    static Color Leaf(IslandPlant kind) => kind switch
    {
        IslandPlant.Breadfruit or IslandPlant.TallBreadfruit => new Color(0.09f, 0.21f, 0.03f, 1f),
        IslandPlant.Candlenut => new Color(0.245f, 0.335f, 0.155f, 1f),
        IslandPlant.Bamboo => new Color(0.25f, 0.33f, 0.06f, 1f),
        IslandPlant.Ironwood => new Color(0.12f, 0.17f, 0.11f, 1f),
        IslandPlant.ButtressTree or IslandPlant.UncutTree => new Color(0.08f, 0.14f, 0.03f, 1f),
        _ => new Color(0.1f, 0.17f, 0.034f, 1f),
    };

    volatile List<FarCrown> crowns;

    public void Crowned(List<PlantedPiece> pieces)
    {
        var made = new List<FarCrown>();
        foreach (var rule in PlantRules.Of(Biome))
            foreach (var p in pieces)
                if (p.kind == rule.kind && rule.crown > 2f && WindCushion.Stood(p) >= rule.firstShape && WindCushion.Stood(p) < rule.firstShape + rule.shapes) made.Add(new FarCrown { at = WindPruned.TopOver(p, rule.tall * p.high), foot = p.at.y - p.sunk, high = rule.tall * p.high, crown = rule.crown * p.size, leaf = Leaf(p.kind) });
        crowns = made;
    }

    public static bool WoodsKnown(IslandPlan plan) => plan.planted?.home is not { crowns: null };

    public static List<FarCrown> FarCrowns(IslandPlan plan)
    {
        var home = plan.planted?.home;
        if (home == null) return new List<FarCrown>();
        if (home.crowns == null)
        {
            var palms = PalmGroves.Place(home.plan, home.plan.seed);
            Thinned(home.plan, palms);
            var solid = new List<Vector3>();
            foreach (var p in palms) solid.Add(new Vector3(p.at.x, p.at.z, PalmRoom));
            IslandPlanting.Lay(home.planted, null, BeachPlants.Heights(home.plan, out int n, out float step), n, step, home.plan.half, solid, true);
        }
        return home.crowns;
    }

    public static void Thinned(IslandPlan plan, List<PalmGroves.Palm> palms)
    {
        var home = plan.planted?.home;
        if (home == null) return;
        home.Ready();
        palms.RemoveAll(p => !home.KeepsPalm(p));
    }

    public List<PlantedPiece> ByHand(System.Func<Vector2, float> height)
    {
        var pieces = new List<PlantedPiece>();
        gardens.Lay(planted.seed, height, p => Taken(p) || planted.FromAWay(p) < 0.4f, pieces);
        PlantedPiece One(IslandPlant kind, Vector2 p, float size, float turn, float stem, float sunk = 0.1f, int shape = 0) => new() { kind = kind, shape = (byte)shape, at = new Vector3(p.x, height(p) - sunk, p.y), size = size, high = size, turn = Mathf.Repeat(turn, 360f), stem = stem, up = Vector3.up };
        static float Toward(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
        if (gardens.tree.HasValue)
        {
            var t = gardens.tree.Value;
            var toPath = walk.bends.Count > 0 ? (walk.bends[0].at - t).normalized : Vector2.up;
            pieces.Add(One(IslandPlant.TallBreadfruit, t, 1f, Toward(toPath), 0.62f, 0.2f));
            pieces.Add(One(IslandPlant.PickingPole, t + toPath * 1.0f + new Vector2(-toPath.y, toPath.x) * 0.5f, 1f, Toward(-toPath), 0f, 0.02f));
            for (int k = 0; k < 5; k++)
            {
                float a = k * 2.4f + 0.6f;
                pieces.Add(One(IslandPlant.FallenFruit, t + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (2.2f + 0.7f * k), 1f, a * 57f, 0f, 0.01f, k % 2));
            }
        }
        if (oldTree.HasValue)
        {
            var toward = walk.onward.Count > 0 ? (walk.onward[walk.onward.Count - 1] - oldTree.Value).normalized : Vector2.up;
            pieces.Add(One(IslandPlant.UncutTree, oldTree.Value, 1f, Toward(toward), 2.1f, 0.25f));
        }
        pieces.Add(One(IslandPlant.SeatStone, walk.seat, 1f, Toward((walk.village - walk.seat).normalized), 0f, 0.06f));
        return pieces;
    }

    public void Coloured(GroundLayers.Map map, System.Func<Vector2, float> height)
    {
        GridRows.Each(map.height, j =>
        {
            for (int i = 0; i < map.width; i++)
            {
                var p = new Vector2(map.corner.x + (i + 0.5f) * map.texel, map.corner.y + (j + 0.5f) * map.texel);
                if (height(p) < 1f) continue;
                int k = (j * map.width + i) * 4;
                var s = At(p);
                float lush = map.rgba[k] / 255f, dry = map.rgba[k + 1] / 255f, worn = map.rgba[k + 3] / 255f;
                float bed = PlantFields.At(planted.seed, 3, p, PlantFields.Bed), glade = PlantFields.At(planted.seed, 2, p, PlantFields.Glade);
                lush = Mathf.Lerp(lush, 0.75f + 0.25f * glade, s.wood * 0.9f);
                lush = Mathf.Lerp(lush, 0.45f + 0.3f * glade, s.lee * 0.6f);
                dry = Mathf.Lerp(dry, 0f, Mathf.Max(s.wood, s.grove * 0.8f));
                float blown = Mathf.Max(s.weather, s.top * 0.7f);
                dry = Mathf.Lerp(dry, 0.45f + 0.5f * glade, blown * 0.85f);
                lush = Mathf.Lerp(lush, 0.1f, blown * 0.8f);
                worn = Mathf.Max(worn * (1f - s.wood), Mathf.Max(0.75f * s.wood * S(0.4f, 0.62f, bed), 0.6f * s.grove * S(0.5f, 0.66f, bed)));
                if (gardens.Holds(p, 0.7f)) worn = 1f;
                float sat = (p - walk.seat).magnitude;
                worn = Mathf.Max(worn, S(2.6f, 0.9f, sat));
                worn = Mathf.Max(worn, 0.45f * S(13f, 5f, (p - walk.top).magnitude) * S(0.4f, 0.6f, bed));
                map.rgba[k] = (byte)Mathf.RoundToInt(Mathf.Clamp01(lush) * 255f);
                map.rgba[k + 1] = (byte)Mathf.RoundToInt(Mathf.Clamp01(dry) * 255f);
                map.rgba[k + 3] = (byte)Mathf.RoundToInt(Mathf.Clamp01(worn) * 255f);
            }
        });
    }
}
