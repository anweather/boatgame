using System.Collections.Generic;
using UnityEngine;

// A great city's skyline (F46, D53, C31's far level): the city as it is drawn from the sea beyond its island's hand-over, beside the island's far shape, made from its plan (CityPlan) and its kit's recipes on a worker once the plan is made, from From (12 km) in, shown more by degrees over its first FadesOver (Shown). Every building a roof quad on its block's height (the recipe's block list, KitRecipe.block, its highest point; a type with no recipe its floors and its roof's rise) and, to stand out of the sea seen from a deck, two crossed walls of its footprint's diagonals from under its lowest ground to that height, its walls' colour below and its roof's above (Crossed: drawn from both sides), the largest buildings first while the triangles last (MostTriangles, C31's bar); its landmarks (the great building and anything LandmarkHigh or higher) as their recipes' block lists, placed as the city places them; its lights (the lamp posts along its major roads, the inns' lamps and fires and the fires of its smoky works) as points, each a place and a colour, and its homes' lit windows (F53, CityWindows) as points gathered a Gathered-metre square each, with the hours after dark each is lit from and until (lightHours; a lamp's are none), each light in its city's night's colour and hours (C111, CityNight), or, where the night has rows of its own (#1671, CityNightLights), those in place of the lamps and fires, each with how it moves (lightMoves), and all its lights at most CityNightLights.Most; the lights' triangles are taken from the bar before the walls, the windows only while WallsKept of the plain buildings keep theirs. In the island's frame (x and z from its middle, y up), plain data for the Unity half to make the meshes from.
public sealed class CitySkyline
{
    public const float From = 12000f, FadesOver = 2000f, LandmarkHigh = KitCityCost.LandmarkHigh, FootUnder = 2f, StoreyHigh = 3f, RoofRise = 0.275f, LightOver = 2f, FireOver = 1.5f, FireOut = 0.6f, WallsKept = 0.6f;
    public const int MostTriangles = KitCityCost.FarTrisBar, CrossedTriangles = 4, RecipeSalt = 4611;
    public const string InnLamp = "inn lamp", InnFire = "inn fire", LampPost = "lamp post";

    public readonly List<Vector3> vertices = new(), normals = new();
    public readonly List<Color> colours = new();
    public readonly List<int> triangles = new();
    public readonly List<Vector3> lights = new();
    public readonly List<Color> lightColours = new();
    public readonly List<Vector2> lightHours = new();
    public readonly List<Vector4> lightMoves = new();
    public readonly List<Vector2> mids = new();
    public readonly List<int> of = new();
    public int buildings, crossed, landmarks, windows;
    public float highest;

    public int Triangles => triangles.Count / 3;

    public static float Shown(float away) => Mathf.Clamp01((From - away) / FadesOver);

    sealed class Standing
    {
        public Vector2 mid, front;
        public float w, d, low, floor, high;
        public Color wall, roof;
        public KitRecipe landmark;
        public bool mirrored, lived;
        public int id = -1;
        public float Top => floor + high;
        public Vector2 Side => new(front.y, -front.x);
    }

    readonly struct Look
    {
        public readonly float high;
        public readonly Color wall, roof;

        public Look(float high, Color wall, Color roof)
        {
            this.high = high;
            this.wall = wall;
            this.roof = roof;
        }
    }

    public static CitySkyline Of(CityPlan plan, System.Func<Vector2, float> ground, float seaLevel, bool withWindows = true, CityNight night = null)
    {
        night ??= CityNights.Unlit;
        var s = new CitySkyline();
        if (plan == null) return s;
        var looks = new Dictionary<string, Look>();
        var standing = new List<Standing>();
        foreach (var p in plan.plots)
        {
            if (p.type.role == BuildingRole.Street || p.type.role == BuildingRole.Furniture) continue;
            float w = p.BuildingWidth, d = p.BuildingDepth;
            if (w < 0.5f || d < 0.5f) continue;
            var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
            var b = Stand(plan, p.type, p.Building, front, w, d, p.floor, p == plan.great, ground, seaLevel, looks);
            b.lived = CityWindows.Lived(p.type.role);
            standing.Add(b);
        }
        var market = plan.theme != null ? System.Array.Find(plan.theme.buildings, t => t.role == BuildingRole.Market) : null;
        if (market != null && plan.marketRadius > 0f)
        {
            var toQuay = plan.quay - plan.market;
            var front = toQuay.sqrMagnitude > 1e-6f ? toQuay.normalized : Vector2.up;
            standing.Add(Stand(plan, market, plan.market, front, market.width, market.depth, float.NegativeInfinity, false, ground, seaLevel, looks));
        }
        var plain = s.Lay(standing);
        if (night.look.rows.Length > 0) s.OwnNight(plan, ground, seaLevel, night);
        else s.Light(plan, standing, ground, seaLevel, night.look);
        if (withWindows) s.Windows(standing, plain.Count, night);
        s.Walls(plain);
        return s;
    }

    static Standing Stand(CityPlan plan, BuildingType type, Vector2 mid, Vector2 front, float w, float d, float floor, bool great, System.Func<Vector2, float> ground, float seaLevel, Dictionary<string, Look> looks)
    {
        var b = new Standing { mid = mid, front = front, w = w, d = d };
        var side = b.Side;
        float low = ground(mid);
        for (int i = -1; i <= 1; i += 2)
            for (int j = -1; j <= 1; j += 2) low = Mathf.Min(low, ground(mid + side * (w * 0.5f * i) + front * (d * 0.5f * j)));
        b.low = low;
        b.floor = Mathf.Max(Mathf.Max(low, seaLevel), floor);
        var look = LookOf(plan, type, looks);
        b.high = look.high > 0f ? look.high : Mathf.Max(1, type.floors) * StoreyHigh + d * RoofRise;
        b.wall = look.wall;
        b.roof = look.roof;
        if (great || b.high >= LandmarkHigh)
        {
            int seed = Mathf.FloorToInt(Seeded.Unit(RecipeSalt, Mathf.RoundToInt(mid.x * 4f), Mathf.RoundToInt(mid.y * 4f)) * 1e6f);
            b.landmark = type.kit != null && type.kitCity != null ? KitBuildings.Make(type.kitCity, type.kit, w, d, seed) : null;
            b.mirrored = Seeded.Unit(seed, RecipeSalt) >= 0.5f;
            if (b.landmark != null && b.landmark.block.Count == 0) b.landmark = null;
        }
        return b;
    }

    static Look LookOf(CityPlan plan, BuildingType type, Dictionary<string, Look> looks)
    {
        if (looks.TryGetValue(type.name, out var known)) return known;
        var recipe = type.kit != null && type.kitCity != null ? KitBuildings.Make(type.kitCity, type.kit, type.width, type.depth, RecipeSalt) : null;
        Look look;
        if (recipe == null || recipe.block.Count == 0) look = new Look(0f, CityColours.Wall(plan), CityColours.Roof(plan));
        else
        {
            float high = 0f, lowest = float.MaxValue;
            string wall = null, roof = null;
            foreach (var b in recipe.block)
            {
                float top = b.at.y + b.size.y * 0.5f, bottom = b.at.y - b.size.y * 0.5f;
                if (top >= high)
                {
                    high = top;
                    roof = b.look;
                }
                if (bottom < lowest)
                {
                    lowest = bottom;
                    wall = b.look;
                }
            }
            look = new Look(high, KitMesh.ColourOf(wall), KitMesh.ColourOf(roof));
        }
        looks[type.name] = look;
        return look;
    }

    List<Standing> Lay(List<Standing> standing)
    {
        var plain = new List<Standing>();
        foreach (var b in standing)
        {
            buildings++;
            highest = Mathf.Max(highest, b.Top);
            if (b.landmark == null)
            {
                plain.Add(b);
                continue;
            }
            landmarks++;
            var side = b.Side;
            var corner = b.mid + b.front * (b.d * 0.5f) + side * (b.w * 0.5f);
            var turn = Quaternion.LookRotation(new Vector3(-b.front.x, 0f, -b.front.y));
            var landmark = new KitMesh { plainBones = true, leavesWithin = true, leavesApart = true };
            foreach (var solid in b.landmark.block) landmark.Add(solid, new Vector3(corner.x, b.floor, corner.y), turn, b.mirrored ? b.landmark.frontage : float.NaN);
            Landmark(landmark, b);
        }
        plain.Sort((a, b) => (b.w * b.d * b.high).CompareTo(a.w * a.d * a.high));
        foreach (var b in plain)
        {
            Roof(b);
            Owned(b);
        }
        return plain;
    }

    void Landmark(KitMesh made, Standing b)
    {
        foreach (var skin in made.skins)
        {
            var colour = KitMesh.ColourOf(skin.look);
            int at = vertices.Count;
            vertices.AddRange(skin.vertices);
            normals.AddRange(skin.normals);
            foreach (var v in skin.vertices)
            {
                colours.Add(colour);
                highest = Mathf.Max(highest, v.y);
            }
            foreach (int t in skin.triangles) triangles.Add(at + t);
        }
        Owned(b);
    }

    void Owned(Standing b)
    {
        if (b.id < 0)
        {
            b.id = mids.Count;
            mids.Add(b.mid);
        }
        while (of.Count < vertices.Count) of.Add(b.id);
    }

    public List<int> Without(System.Func<int, bool> stands)
    {
        var left = new List<int>(triangles.Count);
        for (int i = 0; i + 2 < triangles.Count; i += 3)
            if (!stands(of[triangles[i]])) left.AddRange(new[] { triangles[i], triangles[i + 1], triangles[i + 2] });
        return left;
    }

    void Walls(List<Standing> plain)
    {
        int left = MostTriangles - Triangles - lights.Count * 2;
        foreach (var b in plain)
        {
            if (left < CrossedTriangles) break;
            Crossed(b);
            Owned(b);
            crossed++;
            left -= CrossedTriangles;
        }
    }

    Vector3 At(Vector2 xz, float y) => new(xz.x, y, xz.y);

    void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 e, Vector3 normal, Color low, Color high)
    {
        int at = vertices.Count;
        vertices.Add(a);
        vertices.Add(b);
        vertices.Add(c);
        vertices.Add(e);
        for (int i = 0; i < 4; i++) normals.Add(normal);
        colours.Add(low);
        colours.Add(low);
        colours.Add(high);
        colours.Add(high);
        triangles.Add(at);
        triangles.Add(at + 1);
        triangles.Add(at + 2);
        triangles.Add(at);
        triangles.Add(at + 2);
        triangles.Add(at + 3);
    }

    void Roof(Standing b)
    {
        var side = b.Side;
        float y = b.Top;
        var l0 = b.mid - side * (b.w * 0.5f) - b.front * (b.d * 0.5f);
        var r0 = b.mid + side * (b.w * 0.5f) - b.front * (b.d * 0.5f);
        var r1 = b.mid + side * (b.w * 0.5f) + b.front * (b.d * 0.5f);
        var l1 = b.mid - side * (b.w * 0.5f) + b.front * (b.d * 0.5f);
        Quad(At(l0, y), At(l1, y), At(r1, y), At(r0, y), Vector3.up, b.roof, b.roof);
    }

    void Crossed(Standing b)
    {
        var side = b.Side;
        float bottom = b.low - FootUnder, top = b.Top;
        var half = side * (b.w * 0.5f);
        var deep = b.front * (b.d * 0.5f);
        foreach (var (from, to) in new[] { (b.mid - half - deep, b.mid + half + deep), (b.mid - half + deep, b.mid + half - deep) })
        {
            var along = to - from;
            var n = new Vector3(-along.y, 0f, along.x).normalized * 0.5f + Vector3.up * 0.85f;
            Quad(At(from, bottom), At(to, bottom), At(to, top), At(from, top), n.normalized, b.wall, b.roof);
        }
    }

    void OwnNight(CityPlan plan, System.Func<Vector2, float> ground, float seaLevel, CityNight night)
    {
        foreach (var l in CityNightLights.Of(plan, ground, seaLevel, night))
        {
            lights.Add(l.at);
            lightColours.Add(l.colour);
            lightHours.Add(l.hours);
            lightMoves.Add(l.moves);
        }
    }

    void Light(CityPlan plan, List<Standing> standing, System.Func<Vector2, float> ground, float seaLevel, NightLook look)
    {
        foreach (var f in plan.furniture)
        {
            if (f.kind != InnLamp && f.kind != InnFire && f.kind != LampPost) continue;
            lights.Add(At(f.at, Mathf.Max(ground(f.at), seaLevel) + LightOver));
            lightColours.Add(f.kind == InnFire ? look.farFire : look.farLamp);
            lightHours.Add(Vector2.zero);
        }
        foreach (var p in plan.plots)
        {
            if (!p.type.smoky) continue;
            var b = standing.Find(x => (x.mid - p.Building).sqrMagnitude < 0.01f);
            if (b == null) continue;
            var at = b.mid + b.front * (b.d * 0.5f + FireOut);
            lights.Add(At(at, b.floor + FireOver));
            lightColours.Add(look.farFire);
            lightHours.Add(Vector2.zero);
        }
    }

    void Windows(List<Standing> standing, int plain, CityNight night)
    {
        var cells = new Dictionary<(int, int), (Vector3 sum, int n)>();
        var order = new List<(int, int)>();
        foreach (var b in standing)
        {
            if (!b.lived) continue;
            var front = b.mid + b.front * (b.d * 0.5f + CityWindows.PointOut);
            var key = CityWindows.Gather(b.mid);
            if (!cells.TryGetValue(key, out var c)) order.Add(key);
            cells[key] = (c.sum + At(front, b.floor + CityWindows.PointOver), c.n + 1);
        }
        int room = (MostTriangles - Triangles - Mathf.CeilToInt(plain * WallsKept) * CrossedTriangles) / 2 - lights.Count;
        bool own = lightMoves.Count > 0;
        if (own) room = Mathf.Min(room, CityNightLights.Most - lights.Count);
        foreach (var key in order)
        {
            if (room-- <= 0) break;
            var (sum, n) = cells[key];
            int seed = CityWindows.SeedOf(new Vector2(key.Item1, key.Item2) * CityWindows.Gathered);
            lights.Add(sum / n);
            var w = night.look.window;
            float dim = night.look.farWindows;
            lightColours.Add(new Color(w.r * dim, w.g * dim, w.b * dim, w.a));
            lightHours.Add(new Vector2(CityWindows.FarFrom(seed), CityWindows.FarUntil(night, seed)));
            if (own) lightMoves.Add(Vector4.zero);
            windows++;
        }
    }
}
