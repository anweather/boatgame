using System;
using System.Collections.Generic;
using UnityEngine;

// What feet and hands meet of a settlement laid light (docs/building-kit.md, "Underfoot"): every thing's own shapes thinned as one stuff, so no border between two colours holds a corner, to within Tolerance of where they stand; a thing smaller than Square its own box; what hangs wholly over a head to within Overhead only; what gives way or is too slight to stop a body (rope, net, cloth, leaves, fish) left out, but where a recipe says a hand rail stands (KitRecipe.rails) one upright face, seen from both sides, stops a body; and doors left to their own hinges. Rooms are in it, always. Kept in cells of Cell, for a game to hand its physics the cells round a player only.
public sealed class TownFooting
{
    public const float Cell = 20f, Tolerance = 0.06f, Least = 0.7f, Thinnest = 0.215f, Square = 1.9f, Overhead = 0.5f, SoftTolerance = 0.25f, SoftLeast = 1.7f, SoftSquare = 4.5f;
    public const string Stuff = CityLooks.Stone;

    static readonly HashSet<string> gives = new()
    {
        CityLooks.Rope, CityLooks.OldRope, CityLooks.RopeSkin, CityLooks.Net, CityLooks.Cloth, CityLooks.Linen, CityLooks.Woad, CityLooks.Madder, CityLooks.SailLook, CityLooks.OldSail, CityLooks.TanSail,
        CityLooks.Leafage, CityLooks.Grass, CityLooks.Stockfish, CityLooks.Leaf, CityLooks.LeafLight, CityLooks.LeafDeep, CityLooks.Flame, CityLooks.FlameDeep, CityLooks.FlameGold, RookeryParts.Feather,
    };

    public static readonly KitThinning By = new(1f, Tolerance / KitThinning.Pixel(1f), false, true, Least / KitThinning.Pixel(1f), Thinnest / KitThinning.Pixel(1f), Square, Overhead);
    static readonly KitThinning BySoft = new(1f, SoftTolerance / KitThinning.Pixel(1f), false, true, SoftLeast / KitThinning.Pixel(1f), Thinnest / KitThinning.Pixel(1f), SoftSquare, Overhead);

    public static KitThinning For(KitRecipe r) => r.soft ? BySoft : By;

    public readonly Dictionary<Vector2Int, KitMesh.Skin> cells = new();

    public static string As(string look) => gives.Contains(KitMesh.Unworn(KitMesh.Unsheltered(KitMesh.Outdoors(look)))) ? null : Stuff;

    public TownFooting(SettlementPlan plan, Func<float, float, float> height)
    {
        var things = KitMesh.Gathered(() => QuarterPieces.Village(plan, height)).gathered;
        foreach (var t in things) _ = t.recipe.Leaves;
        if (things.Count > 0) _ = height(things[0].corner.x, things[0].corner.z);
        var made = new KitThinned[things.Count];
        System.Threading.Tasks.Parallel.For(0, things.Count, i => made[i] = new KitThin(things[i].recipe, false, null, KitLeaf.Drawn.Open, As).At(For(things[i].recipe), new KitShapes()));
        for (int i = 0; i < things.Count; i++)
        {
            var (r, corner, turn, mirrored, _) = things[i];
            Vector3 World(Vector3 p) => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
            foreach (var o in made[i].outside)
                foreach (var k in o.skins.all) Put(k, World, mirrored);
            foreach (var k in made[i].rooms.all) Put(k, World, mirrored);
            foreach (var (from, to, high) in r.rails) Rail(World(from), World(to), high);
        }
    }

    void Rail(Vector3 from, Vector3 to, float high)
    {
        var way = new Vector3(to.x - from.x, 0f, to.z - from.z);
        if (way.sqrMagnitude < 1e-4f) return;
        var k = new KitMesh.Skin(Stuff);
        int parts = Mathf.Max(1, Mathf.CeilToInt(way.magnitude / Cell));
        for (int i = 0; i < parts; i++)
        {
            int first = k.vertices.Count;
            foreach (var p in new[] { Vector3.Lerp(from, to, i / (float)parts), Vector3.Lerp(from, to, (i + 1f) / parts) })
                foreach (float up in new[] { 0f, high })
                {
                    k.vertices.Add(p + Vector3.up * up);
                    k.normals.Add(Vector3.up);
                }
            foreach (int c in new[] { 0, 1, 3, 0, 3, 2, 0, 3, 1, 0, 2, 3 }) k.triangles.Add(first + c);
        }
        Put(k, p => p, false);
    }

    void Put(KitMesh.Skin k, Func<Vector3, Vector3> world, bool mirrored)
    {
        var placed = new Dictionary<(Vector2Int, int), int>();
        for (int f = 0; f < k.triangles.Count; f += 3)
        {
            var cell = KitMesh.CellAt(world((k.vertices[k.triangles[f]] + k.vertices[k.triangles[f + 1]] + k.vertices[k.triangles[f + 2]]) / 3f), Cell);
            if (!cells.TryGetValue(cell, out var into)) cells[cell] = into = new KitMesh.Skin(Stuff);
            for (int c = 0; c < 3; c++)
            {
                int v = k.triangles[f + (mirrored && c > 0 ? 3 - c : c)];
                if (!placed.TryGetValue((cell, v), out int at))
                {
                    placed[(cell, v)] = at = into.vertices.Count;
                    into.vertices.Add(world(k.vertices[v]));
                    into.normals.Add(Vector3.up);
                }
                into.triangles.Add(at);
            }
        }
    }

    public int Within(Vector3 at, float reach)
    {
        int n = 0;
        foreach (var (cell, k) in cells)
        {
            float x = Mathf.Max(0f, Mathf.Max(cell.x * Cell - at.x, at.x - (cell.x + 1) * Cell)), z = Mathf.Max(0f, Mathf.Max(cell.y * Cell - at.z, at.z - (cell.y + 1) * Cell));
            if (x * x + z * z <= reach * reach) n += k.Triangles;
        }
        return n;
    }
}
