// Three streets of a great city as the game lays it (city-<theme>-<1 to 3>, the theme a city kind's id; with -home after it, in a world where the city lies on its home ground): the city's own plan on its own island, its buildings from their recipes whole, the pieces between them, and the plain houses of the kinds without recipes, seen by a walker on the main street, a side street and a lane, each where most different buildings stand ahead. With far or sea in place of the number, the whole town as the game draws it past 600 m, seen from 600 m short of its nearest house and from 1.8 km out to sea. The ground is plain colours, and people, stalls and trees are left out.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class CityStreetScene : IScene
{
    public const string Prefix = "city-";
    const int Seeds = 60;
    const float EyeHigh = 1.7f, LooksAhead = 24f, Reach = 150f, Every = 6f, Apart = 50f, Beside = 22f, FarOff = 600f, FarHigh = 60f, SeaOff = 1800f, DeckHigh = 5f, FarReach = 1400f, Outskirts = 60f;

    readonly Dictionary<string, Scene.Plain> plain = new();
    readonly IslandShape shape;
    readonly float reach = Reach, groundStep = 2f;
    public readonly KitMesh whole = new() { leavesApart = true };
    public readonly List<(Vector3 at, float size, string look, float much)> lamps = new();
    public readonly Vector3 eye, at;
    public readonly string said;
    public readonly (Vector3 middle, float half) seen;

    public IEnumerable<Scene.Plain> Plains => plain.Values;

    public static bool Has(string key) => key.StartsWith(Prefix) && key != CityWallsScene.Key;

    float Ground(Vector2 p) => Mathf.Max(shape.Height(p), shape.banks.Masonry(p));

    static int SeedWith(string theme, bool atHome)
    {
        foreach (int seed in new[] { 13, 6 }.Concat(Enumerable.Range(1, Seeds)))
        {
            var placed = IslandLayout.All(seed, Horizon.Avoid(seed));
            var world = WorldSites.Make(seed, placed);
            if (world.cityKeys.Any(k => world.ThemeOf(k).id == theme && (!atHome || placed.First(p => p.key == k).recipe.biome.id == world.ThemeOf(k).home))) return seed;
        }
        throw new ArgumentException($"no world of the first {Seeds} has a city of the kind {theme}{(atHome ? " on its home ground" : "")}");
    }

    float Floor(CityStreet street, Vector2 p)
    {
        float floor = Ground(p), nearest = float.MaxValue, own = floor;
        var line = street.way.points;
        for (int i = 1; i < line.Count; i++)
        {
            Vector2 a = Flat(line[i - 1]), b = Flat(line[i]);
            float t = Mathf.Clamp01(Vector2.Dot(p - a, b - a) / Mathf.Max(1e-4f, (b - a).sqrMagnitude)), far = (Vector2.Lerp(a, b, t) - p).magnitude;
            if (far < nearest) (nearest, own) = (far, Mathf.Lerp(line[i - 1].y, line[i].y, t));
        }
        return Mathf.Max(floor, own);
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    Scene.Plain Of(string name, string paint, Color colour)
    {
        if (!plain.TryGetValue(name, out var k)) plain[name] = k = new Scene.Plain { look = name, paint = paint, colour = colour, twoSided = true, even = true };
        return k;
    }

    void Lay(Scene.Plain into, List<Vector3> v, List<int> t, Vector3 eye)
    {
        for (int i = 0; i + 2 < t.Count; i += 3)
        {
            Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]], n = Vector3.Cross(b - a, c - a).normalized;
            if ((a - eye).magnitude > reach || n.sqrMagnitude < 0.5f) continue;
            into.Face(a, b, c, n, n, n);
        }
    }

    public CityStreetScene(string key)
    {
        var asked = key.Substring(Prefix.Length).Split('-');
        var (_, made, sites, _) = CityTool.Settled(SeedWith(asked[0], asked.Length > 2 && asked[2] == "home"), asked[0]);
        shape = made;
        var plan = sites.city;
        const float sea = 0f;
        var blocks = new CityBlocks();
        foreach (var p in plan.plots) blocks.Add(p, Ground, sea, plan.slip);
        blocks.Market(plan, Ground);
        var paving = new CityPaving();
        foreach (var s in plan.streets) paving.Street(s, Ground, (plan.reach > float.NegativeInfinity ? plan.reach : sea) + CityShore.Margin);
        new CityFronts().Lay(plan, blocks, Ground, sea, paving.paths);
        CityStairs.Lay(plan, blocks, Ground);
        if (asked[1] is "far" or "sea")
        {
            var middle = plan.market;
            var out_ = plan.seaward.normalized;
            float edge = plan.plots.Max(p => Vector2.Dot(p.at - middle, out_)), off = asked[1] == "far" ? edge + FarOff : SeaOff;
            var from = middle + out_ * off;
            eye = new Vector3(from.x, Mathf.Max(Ground(from), sea) + (asked[1] == "far" ? FarHigh : DeckHigh), from.y);
            at = new Vector3(middle.x, Ground(middle) + 4f, middle.y);
            (reach, groundStep) = (off + FarReach, 12f);
            seen = (new Vector3(middle.x, 0f, middle.y), plan.plots.Max(p => (p.at - middle).magnitude) + Outskirts);
            Afar(blocks);
            Water(sea);
            said = $"{plan.name}, {plan.theme.id} on {plan.materials.biome}, {plan.materials.Line()}: from {off:0} m off its market";
        }
        else
        {
            var chosen = Chosen(plan, blocks);
            var (street, from, to) = chosen[Math.Clamp(int.Parse(asked[1]) - 1, 0, chosen.Count - 1)];
            eye = new Vector3(from.x, Floor(street, from) + EyeHigh, from.y);
            at = new Vector3(to.x, Floor(street, to) + EyeHigh + 0.8f, to.y);
            seen = (eye, 90f);
            foreach (var k in blocks.kits)
                if ((k.corner - eye).magnitude < Reach) whole.Add(k.recipe, k.corner, k.turn, k.mirrored);
            said = $"{plan.name}, {plan.theme.id} on {plan.materials.biome}, {plan.materials.Line()}: {street.name ?? "a lane"} ({street.rank}) at {from.x:0},{from.y:0}; {blocks.kits.Count} from recipes, {blocks.walls.triangles.Count / 3} triangles of plain walls";
        }
        Lay(Of("plain walls", "Stone", CityColours.Wall(plan)), blocks.walls.vertices, blocks.walls.triangles, eye);
        Lay(Of("plain roofs", "Thatch", CityColours.Roof(plan)), blocks.roofs.vertices, blocks.roofs.triangles, eye);
        Lay(Of("plain doors", "Opening", KitMesh.ColourOf(CityLooks.Opening)), blocks.doors.vertices, blocks.doors.triangles, eye);
        Paved(plan, paving);
        Land();
        foreach (var f in plan.furniture.Where(f => f.kind == "lamp post"))
            lamps.Add((new Vector3(f.at.x, Ground(f.at) + 0.92f, f.at.y), 0.3f, CityLooks.Glow, 1f));
    }

    void Afar(CityBlocks blocks)
    {
        var laid = blocks.kits.Where(k => k.recipe.role != BuildingRole.Furniture).ToList();
        var afar = new CityAfar(laid.ConvertAll(k => new CityAfar.Asked(k.recipe, k.plot != null))).Worked();
        Program.sheet = afar.sheet;
        for (int i = 0; i < laid.Count; i++) afar.Lay(i, whole, laid[i].corner, laid[i].turn, laid[i].mirrored);
    }

    void Water(float sea)
    {
        var into = Of("water", "", new Color(0.2f, 0.4f, 0.45f));
        float wide = reach * 4f;
        Vector3 P(float x, float z) => new(eye.x + x, sea, eye.z + z);
        into.Face(P(-wide, -wide), P(-wide, wide), P(wide, wide), Vector3.up, Vector3.up, Vector3.up);
        into.Face(P(-wide, -wide), P(wide, wide), P(wide, -wide), Vector3.up, Vector3.up, Vector3.up);
    }

    static List<(CityStreet street, Vector2 from, Vector2 to)> Chosen(CityPlan plan, CityBlocks blocks)
    {
        var stands = new List<(Vector2 at, string kind)>();
        foreach (var p in plan.plots) if (CityBlocks.Drawn(p)) stands.Add((p.at, p.type.kit ?? p.type.name));
        var tried = new List<(CityStreet street, Vector2 from, Vector2 to, float worth)>();
        foreach (var s in plan.streets)
        {
            var line = s.way.points.ConvertAll(Flat);
            for (int i = 1; i < line.Count; i++)
            {
                float long_ = (line[i] - line[i - 1]).magnitude;
                for (float t = 0f; t < long_; t += Every)
                    foreach (float way in new[] { 1f, -1f })
                    {
                        Vector2 along = (line[i] - line[i - 1]).normalized * way, from = Vector2.Lerp(line[i - 1], line[i], t / long_);
                        var ahead = stands.Where(b => Vector2.Dot(b.at - from, along) is > 4f and < 45f && Mathf.Abs(Vector2.Dot(b.at - from, new Vector2(along.y, -along.x))) < Beside).ToList();
                        if (blocks.blocks.Any(b => (Flat(b.centre) - from).magnitude < 3f)) continue;
                        tried.Add((s, from, from + along * LooksAhead, ahead.Count + 3f * ahead.Select(b => b.kind).Distinct().Count()));
                    }
            }
        }
        var chosen = new List<(CityStreet, Vector2, Vector2)>();
        foreach (var rank in new[] { RoadRank.Major, RoadRank.Minor, RoadRank.Lane })
        {
            var free = tried.Where(k => chosen.All(c => (c.Item2 - k.from).magnitude > Apart)).ToList();
            var own = free.Where(k => k.street.rank == rank).ToList();
            if (own.Count == 0) own = free;
            var best = own.OrderByDescending(k => k.worth).First();
            chosen.Add((best.street, best.from, best.to));
        }
        return chosen;
    }

    void Paved(CityPlan plan, CityPaving paving)
    {
        var looks = KitBuildings.Face(plan.theme.id)?.Ground;
        foreach (var skin in paving.skins.Values)
        {
            string look = skin.surface switch
            {
                CityPaving.Surface.Trodden => looks?.trodden,
                CityPaving.Surface.Kerb => looks?.kerb,
                CityPaving.Surface.Worn => looks?.worn,
                CityPaving.Surface.Square => looks?.square,
                CityPaving.Surface.Wall => looks?.wall,
                _ => looks?.paved,
            };
            var into = Of("street, " + skin.surface, "", look != null ? KitMesh.ColourOf(look) : KitPalette.SwatchOf(skin.surface == CityPaving.Surface.Trodden ? KitLook.Earth : KitLook.Stone).colour);
            Lay(into, skin.vertices, skin.triangles, eye);
        }
    }

    void Land()
    {
        var into = Of("land", "", new Color(0.44f, 0.42f, 0.33f));
        int n = Mathf.RoundToInt(reach / groundStep);
        Vector3 P(int i, int j)
        {
            var p = new Vector2(eye.x + i * groundStep, eye.z + j * groundStep);
            return new Vector3(p.x, Ground(p) - 0.02f, p.y);
        }
        for (int i = -n; i < n; i++)
            for (int j = -n; j < n; j++)
            {
                Vector3 a = P(i, j), b = P(i, j + 1), c = P(i + 1, j + 1), d = P(i + 1, j), up = Vector3.Cross(b - a, c - a).normalized;
                if (up.y < 0f) up = -up;
                into.Face(a, b, c, up, up, up);
                into.Face(a, c, d, up, up, up);
            }
    }
}
