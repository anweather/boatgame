// A place's buildings one by one as the game draws them by distance, three things a building in turn: whole, plain and block, each about its own middle on the ground, for the measure of how alike they are (levels.mjs). "home" is the home village's houses, "home-before" as the game drew them from afar until #1766; "<city>=<kind>,<kind>" a city's, with "before" among them as they were.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class LevelsScene
{
    public static int Made(string folder, string asked)
    {
        var things = asked == "home" ? Home(true) : asked == "home-before" ? Home(false) : City(asked.Split('=')[0], asked.Split('=')[1].Split(','));
        Directory.CreateDirectory(folder);
        Program.Write(folder, things);
        return 0;
    }

    static IEnumerable<Program.Thing> Levels(string name, KitRecipe r, KitMesh whole, KitMesh plain, KitMesh block, bool city)
    {
        foreach (var (level, mesh) in new[] { ("whole", whole), ("plain", plain), ("block", block) })
            yield return new Program.Thing { what = name + "|" + level, mesh = mesh, frontage = r.frontage, depth = r.depth, door = "", paletted = city && level != "whole", bare = city, metred = !city && level != "whole" };
    }

    static List<Program.Thing> Home(bool now)
    {
        if (PlaceList.Find(HomeVillageMade.Key) == null) HomeIslandGround.Fill();
        var plan = HomeVillageMade.Plan;
        var made = HomeVillageMade.Settlement(plan);
        var sheet = new AfarSheet();
        var laid = new List<Action>();
        var things = made.buildings.SelectMany(b =>
        {
            var r = made.Make(b, CottageDress.Below(b, (x, z) => plan.Ground(new Vector2(x, z))));
            var corner = new Vector3(-r.frontage * 0.5f, 0f, -r.depth * 0.5f);
            var whole = KitMesh.Made();
            whole.Add(r, corner, Quaternion.identity, b.mirrored);
            if (!now)
            {
                var (plain, block) = Before(b, plan, r, corner);
                return Levels($"{b.kit} {b.seed}", r, whole, plain, block, false);
            }
            var far = new KitMesh();
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var seen = KitAfar.Pictured(new AfarWhole(KitMesh.Of(r)), HomeAfar.Of(b, plan, CottageDress.Below(b, (x, z) => plan.Ground(new Vector2(x, z)))), sheet);
            laid.Add(() => far.Of(AfarSheet.Look).Lay(seen, p => corner + p));
            Console.WriteLine($"{b.kit} {b.seed}: {seen.Triangles} triangles from afar, made in {clock.ElapsedMilliseconds} ms");
            return Levels($"{b.kit} {b.seed}", r, whole, far, far, false);
        }).ToList();
        if (!now) return things;
        sheet.Pack();
        foreach (var lay in laid) lay();
        Program.sheet = sheet;
        Console.WriteLine($"the village from afar: a picture of {AfarSheet.Wide} by {sheet.High}");
        return things;
    }

    static (KitMesh plain, KitMesh block) Before(SettlementBuilding b, HomeVillagePlan plan, KitRecipe r, Vector3 corner)
    {
        KitMesh plain = new(), block = new();
        if (b.seed < 0 || !plan.huts[b.seed].Round)
        {
            foreach (var m in new[] { plain, block }) m.AddBlock(r, corner, Quaternion.identity, b.mirrored);
            return (plain, block);
        }
        var h = plan.huts[b.seed];
        var hut = new HutPlan.Hut(Vector3.down * HutPlan.FloorUp, h.Radius, h.wall, h.peak - h.eaves, h.eaves, 0f);
        var wall = new VillageLevels.Shape();
        VillageLevels.Hut(wall, hut);
        var mat = block.Of(CityLooks.Mat);
        mat.vertices.AddRange(wall.vertices);
        mat.normals.AddRange(wall.normals);
        mat.triangles.AddRange(wall.triangles);
        Straw(plain, ThatchShape.Build(20, 1), hut);
        Straw(block, ThatchShape.Plain(20), hut);
        return (plain, block);
    }

    static void Straw(KitMesh into, ForestShapes.Shape cone, HutPlan.Hut h)
    {
        var skin = into.Of(KitAfar.Look);
        for (int t = 0; t < cone.tris.Count; t += 3)
        {
            var light = Vector3.zero;
            for (int c = 0; c < 3; c++)
            {
                var straw = cone.colors[cone.tris[t + c]].linear;
                light += new Vector3(straw.r, straw.g, straw.b) / 3f;
            }
            for (int c = 0; c < 3; c++)
            {
                int v = cone.tris[t + c];
                skin.triangles.Add(skin.vertices.Count);
                skin.vertices.Add(h.middle + new Vector3(cone.verts[v].x * h.RoofReach, h.eaves + cone.verts[v].y * h.roofHigh, cone.verts[v].z * h.RoofReach));
                skin.normals.Add(cone.normals[v]);
                skin.uvs.Add(Tones.At(light));
            }
        }
    }

    static (string kind, KitRecipe recipe) Asked(KitCity city, string asked)
    {
        var said = asked.Split(':');
        string kind = said[0];
        int form = said.Length > 1 ? int.Parse(said[1]) : 0;
        var t = Array.Find(city.types, k => k.name == kind) ?? throw new ArgumentException($"{kind}: one of {string.Join(", ", city.types.Select(k => k.name))}");
        if (!KitBlueprints.Has(kind)) return (asked, KitBuildings.Make(city, t, 13, form * KitVariant.Ages));
        var plot = KitBlueprints.PlotFor(kind, form, t.frontage, t.depth);
        return (asked, KitBlueprints.Make(city.id, kind, plot.x, plot.y, 13, form));
    }

    static IEnumerable<string> Every(KitCity city) => city.types.Where(t => t.role != BuildingRole.Street).SelectMany(t => KitBlueprints.Has(t.name) ? Enumerable.Range(0, KitBlueprints.Count).Select(b => $"{t.name}:{b}") : new[] { t.name });

    static List<Program.Thing> City(string name, string[] kinds)
    {
        var city = KitBuildings.City(name);
        bool before = kinds.Contains("before");
        if (kinds.Contains("street")) return Street(before);
        var recipes = (kinds.Contains("all") ? Every(city) : kinds.Where(k => k != "before")).Select(k => Asked(city, k)).ToList();
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var asked = recipes.ConvertAll(r => new CityAfar.Asked(r.recipe, false));
        var afar = before ? null : new CityAfar(asked).Worked();
        if (afar != null)
        {
            Program.sheet = afar.sheet;
            Console.WriteLine($"{city.id}: {afar.made.Count} painted from far off in {clock.ElapsedMilliseconds} ms, a picture of {AfarSheet.Wide} by {afar.sheet.High}");
        }
        return recipes.SelectMany((k, i) =>
        {
            var r = k.recipe;
            var corner = new Vector3(-r.frontage * 0.5f, 0f, -r.depth * 0.5f);
            var tile = new CityTile();
            tile.whole.Add(r, corner, Quaternion.identity);
            if (before)
            {
                tile.plain.Add(r, corner, Quaternion.identity);
                tile.block.AddBlock(r, corner, Quaternion.identity);
            }
            else
            {
                afar.Plain(i, tile.plain, corner, Quaternion.identity, false);
                afar.Lay(i, tile.block, corner, Quaternion.identity, false);
                Console.WriteLine($"{k.kind}: {tile.plain.Triangles} and {tile.block.Triangles} triangles from afar");
            }
            foreach (var level in new[] { tile.whole, tile.plain, tile.block }) KitDoorDark.Lay(level, r, corner);
            return Levels(k.kind.Replace(':', ' '), r, tile.whole, tile.plain, tile.block, true);
        }).ToList();
    }

    static List<Program.Thing> Street(bool before)
    {
        const int Houses = 20;
        var kinds = new[] { "rib house", "rib house", "kelp hut", "rib house", "workshop" };
        var laid = Enumerable.Range(0, Houses).Select(i =>
        {
            string kind = kinds[i % kinds.Length];
            int seed = 100 + i * 37, form = i * 7 % KitBlueprints.Count;
            var t = Array.Find(BoneKit.City.types, k => k.name == kind);
            var plot = KitBlueprints.Has(kind) ? KitBlueprints.PlotFor(kind, form, t.frontage, t.depth) : new Vector2(t.frontage, t.depth);
            return (recipe: KitBlueprints.Has(kind) ? KitBlueprints.Make(BoneKit.City.id, kind, plot.x, plot.y, seed, form) : KitBuildings.Make(BoneKit.City, t, seed), mirrored: i % 3 == 1);
        }).ToList();
        var asked = laid.ConvertAll(h => new CityAfar.Asked(h.recipe, true));
        var afar = before ? null : new CityAfar(asked).Worked();
        if (afar != null) Program.sheet = afar.sheet;
        var tile = new CityTile();
        float x = -laid.Sum(h => h.recipe.frontage + 1f) * 0.5f;
        for (int i = 0; i < laid.Count; i++)
        {
            var (r, mirrored) = laid[i];
            var corner = new Vector3(x, 0f, -r.depth * 0.5f);
            x += r.frontage + 1f;
            tile.whole.Add(r, corner, Quaternion.identity, mirrored);
            if (before)
            {
                tile.plain.Add(r, corner, Quaternion.identity, mirrored);
                tile.block.AddBlock(r, corner, Quaternion.identity, mirrored);
            }
            else
            {
                afar.Plain(i, tile.plain, corner, Quaternion.identity, mirrored);
                afar.Lay(i, tile.block, corner, Quaternion.identity, mirrored);
            }
            foreach (var level in new[] { tile.whole, tile.plain, tile.block }) KitDoorDark.Lay(level, r, corner, mirrored);
        }
        return Levels("street", laid[0].recipe, tile.whole, tile.plain, tile.block, true).ToList();
    }

    sealed class CityTile
    {
        public readonly KitMesh whole = new() { leavesApart = true }, plain = new() { plain = true, plainBones = true, leavesWithin = true, leavesApart = true }, block = new() { plain = true, plainBones = true, leavesWithin = true, leavesApart = true };
    }
}
