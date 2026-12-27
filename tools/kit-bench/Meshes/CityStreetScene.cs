// Three streets of a great city as the game lays it (city-<theme>-<1 to 3>, the theme a city kind's id; with -home after it, in a world where the city lies on its home ground): the city's own plan on its own island, its buildings from their recipes whole, the pieces between them, and the plain houses of the kinds without recipes, seen by a walker on the main street, a side street and a lane, each where most different buildings stand ahead. With market in place of the number, the market from before it at eye height; with 300, the town in its middle shapes from 300 m short of its nearest house; with 1500, as past 600 m from 1.5 km out to sea. With -s and a number, that seed's world. With -whole last, every kind that waits for a switch is in its own shape (KitBuildings.Waits), from the same eye. With far or sea in place of the number, the whole town as the game draws it past 600 m, seen from 600 m short of its nearest house and from 1.8 km out to sea. The ground is plain colours, and people, stalls and trees are left out.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class CityStreetScene : IScene
{
    public const string Prefix = "city-";
    const int Seeds = 60;
    const float EyeHigh = 1.7f, LooksAhead = 24f, Reach = 150f, Every = 6f, Apart = 50f, Beside = 22f, FarOff = 600f, FarHigh = 60f, SeaOff = 1800f, DeckHigh = 5f, FarReach = 1400f, Outskirts = 60f, NearerOff = 300f, NearerHigh = 25f, OutOff = 1500f, BeforeMarket = 12f, CloseBy = 5f, LitTo = 90f, LitShare = 0.75f, sea = 0f;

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
        var said_at = key.Split('@');
        var asked = said_at[0].Substring(Prefix.Length).Split('-');
        var (_, made, sites, _) = CityTool.Settled(asked.FirstOrDefault(a => a.Length > 1 && a[0] == 's' && a.Skip(1).All(char.IsDigit)) is { } said_ ? int.Parse(said_.Substring(1)) : SeedWith(asked[0], asked.Contains("home")), asked[0]);
        shape = made;
        var plan = sites.city;
        CityBlocks Built(bool all)
        {
            var laid = new CityBlocks { waitingLaid = all };
            foreach (var p in plan.plots) laid.Add(p, Ground, sea, plan.slip);
            laid.Market(plan, Ground);
            laid.Walkways(plan, Ground, sea);
            return laid;
        }
        bool everyKind = asked.Contains("whole");
        var blocks = Built(everyKind);
        var paving = new CityPaving();
        foreach (var s in plan.streets) paving.Street(s, Ground, (plan.reach > float.NegativeInfinity ? plan.reach : sea) + CityShore.Margin);
        paving.DoorPaths(plan, blocks.Doors(undressed: true), Ground);
        paving.DoorPaths(plan, blocks, Ground);
        new CityFronts().Lay(plan, blocks, Ground, sea, paving.paths);
        CityStairs.Lay(plan, blocks, Ground);
        if (asked.Contains("fields"))
        {
            var hinterland = shape.hinterland ?? Hinterland.Plan(shape, new IslandSites { city = plan });
            int from = blocks.kits.Count;
            System.Console.WriteLine(CityFieldWalls.Lay(plan, hinterland, blocks, Ground, shape.ways));
            foreach (var k in blocks.kits.Skip(from).OrderByDescending(k => k.recipe.frontage).Take(6)) System.Console.WriteLine($"a field wall at {k.corner} of {k.recipe.frontage} m, along {k.turn * Vector3.right}");
        }
        blocks.DressPieces();
        if (asked[1] == "market")
        {
            var stands = Built(true);
            (eye, at) = BeforeTheMarket(plan, stands);
            seen = (eye, 90f);
            Whole(blocks);
            Water(sea);
            said = $"{plan.name}, {plan.theme.id} on {plan.materials.biome}: the market at {stands.marketAt.x:0},{stands.marketAt.y:0} from {eye.x:0},{eye.z:0}";
        }
        else if (asked[1] is "far" or "sea" or "300" or "1500")
        {
            var middle = plan.market;
            var out_ = plan.seaward.normalized;
            float edge = plan.plots.Max(p => Vector2.Dot(p.at - middle, out_)), off = asked[1] switch { "far" => edge + FarOff, "300" => edge + NearerOff, "1500" => OutOff, _ => SeaOff };
            var from = middle + out_ * off;
            eye = new Vector3(from.x, Mathf.Max(Ground(from), sea) + (asked[1] == "far" ? FarHigh : asked[1] == "300" ? NearerHigh : DeckHigh), from.y);
            at = new Vector3(middle.x, Ground(middle) + 4f, middle.y);
            (reach, groundStep) = (off + FarReach, 12f);
            seen = (new Vector3(middle.x, 0f, middle.y), plan.plots.Max(p => (p.at - middle).magnitude) + Outskirts);
            Afar(blocks, asked[1] == "300");
            Water(sea);
            said = $"{plan.name}, {plan.theme.id} on {plan.materials.biome}, {plan.materials.Line()}: from {off:0} m off its market";
        }
        else if (asked[1] == "eye")
        {
            var stood = said_at[1].Split('>').Select(x => x.Split(':').Select(y => float.Parse(y, System.Globalization.CultureInfo.InvariantCulture)).ToArray()).ToArray();
            Vector3 On(float[] w) => new(w[0], Mathf.Max(Mathf.Max(Ground(new Vector2(w[0], w[1])), Pathed(paving, new Vector2(w[0], w[1]))), sea) + w[2], w[1]);
            (eye, at) = (On(stood[0]), On(stood[1]));
            seen = (eye, 90f);
            Whole(blocks);
            Lit(blocks, eye, asked.Contains("lit"));
            Water(sea);
            said = $"{plan.name} from {eye} to {at}";
        }
        else if (asked[1] == "at")
        {
            var house = asked.Skip(2).Take(3).ToArray();
            var k = House(blocks, house[0], house[1], plan.market);
            var door = Door(k, out var front);
            var side = new Vector2(front.y, -front.x);
            var stood = house[2] switch
            {
                "front" => door + front * CloseBy,
                "far" => door + front * CloseBy * 1.8f + side * 2.5f,
                "corner" => Edge(k, front, -1f) + (front - side).normalized * CloseBy,
                _ => door + front * 2.2f + side * 0.9f,
            };
            float floor = k.corner.y;
            eye = new Vector3(stood.x, Mathf.Max(Mathf.Max(Ground(stood), Pathed(paving, stood)), Ground(stood) < sea ? sea + CityPlans.Freeboard : sea) + EyeHigh, stood.y);
            var to = house[2] == "door" ? door : (door + Edge(k, front, -1f)) * 0.5f;
            if (house[2] is "front" or "far") to = door;
            at = new Vector3(to.x, floor + (house[2] == "door" ? 1f : 2.9f), to.y);
            seen = (eye, 40f);
            foreach (var each in blocks.kits)
                if ((each.corner - eye).magnitude < Reach) whole.Add(each.recipe, each.corner, each.turn, each.mirrored);
            if (Ground(stood) < sea) Water(sea);
            Lit(blocks, eye, asked.Contains("lit"));
            said = $"{plan.name}: a {k.recipe.type} at {door.x:0},{door.y:0}, floor {floor:0.00}, ground at its door {Ground(door + front * 0.1f):0.00}, 5 m before it {Ground(door + front * 5f):0.00}";
        }
        else
        {
            var chosen = Chosen(plan, everyKind ? Built(false) : blocks);
            var (street, from, to) = chosen[Math.Clamp(int.Parse(asked[1]) - 1, 0, chosen.Count - 1)];
            eye = new Vector3(from.x, Floor(street, from) + EyeHigh, from.y);
            at = new Vector3(to.x, Floor(street, to) + EyeHigh + 0.8f, to.y);
            seen = (eye, 90f);
            Whole(blocks);
            Lit(blocks, eye, asked.Contains("lit"));
            Water(sea);
            said = $"{plan.name}, {plan.theme.id} on {plan.materials.biome}, {plan.materials.Line()}: {street.name ?? "a lane"} ({street.rank}) at {from.x:0},{from.y:0}; {blocks.kits.Count} from recipes, {blocks.walls.triangles.Count / 3} triangles of plain walls";
        }
        if (asked.Contains("fields"))
        {
            var furniture = new CityFurniture();
            furniture.Lay(plan, Ground, blocks.kept, blocks.stallsHeld, blocks.Doors(), sea);
            foreach (var kv in furniture.tiles)
                if ((CityFurniture.MiddleOf(kv.Key.tile) - new Vector3(eye.x, 0f, eye.z)).magnitude < Reach) whole.skins.AddRange(kv.Value.skins);
        }
        if (KitBuildings.Grained(CityThemes.KitOf(plan.theme).id) && asked[1] is not ("far" or "sea" or "300")) KitGrain.LaidAll(whole);
        Lay(Of("plain walls", "Stone", CityColours.Wall(plan)), blocks.walls.vertices, blocks.walls.triangles, eye);
        Lay(Of("plain roofs", "Thatch", CityColours.Roof(plan)), blocks.roofs.vertices, blocks.roofs.triangles, eye);
        Lay(Of("plain doors", "Opening", KitMesh.ColourOf(CityLooks.Opening)), blocks.doors.vertices, blocks.doors.triangles, eye);
        Paved(plan, paving);
        Land();
        foreach (var f in plan.furniture.Where(f => f.kind == "lamp post"))
            lamps.Add((new Vector3(f.at.x, Ground(f.at) + 0.92f, f.at.y), 0.3f, CityLooks.Glow, 1f));
    }

    void Whole(CityBlocks blocks)
    {
        foreach (var k in blocks.kits)
            if ((k.corner - eye).magnitude < Reach) whole.Add(k.recipe, k.corner, k.turn, k.mirrored);
    }

    (Vector3 eye, Vector3 at) BeforeTheMarket(CityPlan plan, CityBlocks blocks)
    {
        float off = Mathf.Max(blocks.marketDeep, blocks.marketWide) * 0.5f + BeforeMarket;
        var best = (worth: float.MinValue, from: blocks.marketAt + blocks.marketFront * off);
        for (int k = 0; k < 24; k++)
        {
            float a = k * Mathf.PI / 12f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            var from = blocks.marketAt + way * off;
            float clear = blocks.made.Min(m => CityBlocks.Distance(m, from)), worth = Mathf.Min(clear, 5f) + Vector2.Dot(way, blocks.marketFront) * 2f - Mathf.Abs(Ground(from) - Ground(blocks.marketAt)) - (Ground(from) < 0.2f ? 4f : 0f);
            for (float t = 2f; t < off - 9f; t += 1f)
                if (blocks.made.Any(m => (m.mid - blocks.marketAt).magnitude > 1f && CityBlocks.Distance(m, from - way * t) < 0.5f)) worth -= 1f;
            if (worth > best.worth) best = (worth, from);
        }
        return (new Vector3(best.from.x, Mathf.Max(Ground(best.from), 0f) + EyeHigh, best.from.y), new Vector3(blocks.marketAt.x, Mathf.Max(Ground(blocks.marketAt), 0f) + 2f, blocks.marketAt.y));
    }

    static Vector2 Door(CityBlocks.Laid k, out Vector2 front)
    {
        var back = k.turn * Vector3.forward;
        front = new Vector2(-back.x, -back.z);
        return KitOnGround.Placed(k.recipe, k.corner, front, k.mirrored, k.recipe.doors[0].at.x, k.recipe.doors[0].at.z);
    }

    static Vector2 Edge(CityBlocks.Laid k, Vector2 front, float hand) => KitOnGround.Placed(k.recipe, k.corner, front, false, hand < 0f ? k.recipe.frontage : 0f, 0.3f);

    static float Pathed(CityPaving paving, Vector2 p)
    {
        float high = float.MinValue;
        foreach (var skin in paving.skins.Values)
            foreach (var v in skin.vertices)
                if ((Flat(v) - p).sqrMagnitude < 0.5f) high = Mathf.Max(high, v.y);
        return high;
    }

    CityBlocks.Laid House(CityBlocks blocks, string kind, string where, Vector2 market, bool anywhere = false)
    {
        CityBlocks.Laid best = default;
        float least = float.MaxValue;
        foreach (var k in blocks.kits)
        {
            if (!k.recipe.type.Replace(" ", "").Contains(kind) || k.recipe.doors.Count == 0 || k.plot == null) continue;
            var door = Door(k, out var front);
            var side = new Vector2(front.y, -front.x);
            var stands = new[] { door + front * CloseBy, Edge(k, front, -1f) + (front - side).normalized * CloseBy, door + front * 2f, Edge(k, front, -1f) + (front - side).normalized * 2f };
            if (!anywhere && stands.Any(p => blocks.blocks.Any(b => Mathf.Abs(Vector2.Dot(p - Flat(b.centre), new Vector2(Mathf.Cos(b.yaw * Mathf.Deg2Rad), -Mathf.Sin(b.yaw * Mathf.Deg2Rad)))) < b.size.x * 0.5f + 0.6f && Mathf.Abs(Vector2.Dot(p - Flat(b.centre), new Vector2(Mathf.Sin(b.yaw * Mathf.Deg2Rad), Mathf.Cos(b.yaw * Mathf.Deg2Rad)))) < b.size.z * 0.5f + 0.6f))) continue;
            if (where == "steep" && (Ground(door + front * CloseBy) > k.corner.y + 1.6f || Ground(door + front * CloseBy) < k.corner.y - 3.2f)) continue;
            float worth = where == "steep" ? -Mathf.Abs(Ground(door + front * 3f) - Ground(door)) : where == "uphill" ? Ground(door) - Ground(door + front * 3f) : (door - market).magnitude;
            if (worth < least) (least, best) = (worth, k);
        }
        return best.recipe == null && !anywhere ? House(blocks, kind, where, market, true) : best;
    }

    void Lit(CityBlocks blocks, Vector3 eye, bool night)
    {
        if (!night) return;
        foreach (var k in blocks.kits)
        {
            if (k.recipe.windows.Count == 0 || (k.corner - eye).magnitude > LitTo || Seeded.Unit(CityWindows.SeedOf(Flat(k.corner)), CityWindows.Salt) > LitShare) continue;
            foreach (var w in k.recipe.windows) whole.Add(w.Looked(CityLooks.WarmPane), k.corner, k.turn, k.mirrored ? k.recipe.frontage : float.NaN);
        }
    }

    void Afar(CityBlocks blocks, bool plainly)
    {
        var laid = blocks.kits.Where(k => k.recipe.role != BuildingRole.Furniture).ToList();
        var afar = new CityAfar(laid.ConvertAll(k => new CityAfar.Asked(k.recipe, k.plot != null))).Worked();
        Program.sheet = afar.sheet;
        for (int i = 0; i < laid.Count; i++)
            if (plainly) afar.Plain(i, whole, laid[i].corner, laid[i].turn, laid[i].mirrored);
            else afar.Lay(i, whole, laid[i].corner, laid[i].turn, laid[i].mirrored);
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
            if (skin.surface == CityPaving.Surface.Wall && KitBuildings.StreetWall(plan.theme.id) is { } own)
            {
                var wall = new Scene.Plain();
                Lay(wall, skin.vertices, skin.triangles, eye);
                var laid = new KitMesh.Skin(own);
                laid.vertices.AddRange(wall.vertices);
                laid.normals.AddRange(wall.normals);
                laid.triangles.AddRange(wall.triangles);
                whole.skins.Add(KitGrain.Laid(laid));
                continue;
            }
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
