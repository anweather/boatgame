// A great city's lit windows and lamps at one hour for the ashore bench (#1790): the panes and flames that burn, by the game's own rules for a home seen from afar (CityWindows.Far) and for its lamp posts (CityNight.LitBy), in one mesh, and where its lamps' real lights may stand (CityLamps).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class CityLampsLaid
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Write(string folder, CityPlan plan, CityBlocks blocks, SquaresLaid squares, CityFurniture furniture, List<Vector3> carried, Func<Vector2, float> ground, float hour)
    {
        var night = CityNights.In(plan, CityKinds.NightOf(CityKinds.Find(plan.theme.id)));
        float lit = night.LitBy(hour, PostFlame.ComesOnOver);
        if (lit <= 0f) return null;
        var burning = new List<(KitMesh mesh, Color colour)> { (new KitMesh { plainBones = true }, night.look.window * PostFlame.PaneBright), (new KitMesh { plainBones = true }, new Color(PostFlame.Bright * lit, PostFlame.Bright * lit, PostFlame.Bright * lit, 1f)) };
        var panes = burning[0].mesh.Of(CityLooks.Window);
        var weights = new List<Color>();
        void Lanterns(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored)
        {
            float on = CityLanterns.AlwaysLit(recipe) ? lit : CityWindows.Far(night, CityWindows.SeedOf(new Vector2(corner.x, corner.z)), hour);
            if (on <= 0f) return;
            foreach (var (pane, weight) in CityLanterns.Burning(recipe, night.look))
            {
                burning[0].mesh.Add(pane, corner, turn, mirrored ? recipe.frontage : float.NaN);
                while (weights.Count < panes.vertices.Count) weights.Add(weight * on);
            }
        }
        void Panes(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored)
        {
            if (plan.above != null) Lanterns(recipe, corner, turn, mirrored);
            if (recipe.windows.Count == 0 || CityWindows.Far(night, CityWindows.SeedOf(new Vector2(corner.x, corner.z)), hour) <= 0f) return;
            int seed = CityWindows.SeedOf(new Vector2(corner.x, corner.z)), front = panes.vertices.Count;
            foreach (var w in recipe.windows)
            {
                int first = panes.vertices.Count;
                burning[0].mesh.Add(w, corner, turn, mirrored ? recipe.frontage : float.NaN);
                float low = panes.vertices.Skip(first).Min(v => v.y), high = panes.vertices.Skip(first).Max(v => v.y);
                for (int k = first; k < panes.vertices.Count; k++) weights.Add(CityWindows.Pane(seed, first, first == front, Mathf.InverseLerp(low, high, panes.vertices[k].y)));
            }
        }
        foreach (var k in blocks.kits) Panes(k.recipe, k.corner, k.turn, k.mirrored);
        foreach (var (recipe, corner, turn) in furniture.burning) Panes(recipe, corner, turn, false);
        if (squares != null)
            foreach (var p in squares.squares.SelectMany(q => q.placed)) Panes(p.piece.recipe, p.corner, p.turn, false);
        var burns = burning[1].mesh.Of(CityLooks.Window);
        var flames = new List<Color>();
        var lamps = new List<Vector3>();
        foreach (var head in furniture.placed.Where(p => p.kind == CitySkyline.LampPost).Select(p => new Vector3(p.at.x, ground(p.at), p.at.y) + (p.flame ?? Vector3.up * 0.92f)).Concat(carried))
        {
            lamps.Add(head);
            burning[1].mesh.Add(PostFlame.Shape(head), Vector3.zero, Quaternion.identity);
            for (int k = flames.Count; k < burns.vertices.Count; k++) flames.Add(PostFlame.At(night.look.flame, PostFlame.Up(head, burns.vertices[k])));
        }
        float leaded = KitBuildings.City(plan.theme.kit) is { leaded: true } ? 1f : 0f;
        var corners = new List<float>();
        var tris = new List<int>();
        foreach (var (mesh, colour) in burning)
            foreach (var skin in mesh.skins)
            {
                int from = corners.Count / 10;
                for (int k = 0; k < skin.vertices.Count; k++)
                {
                    var c = colour * (skin == panes ? weights[k] : flames[k]);
                    corners.AddRange(new[] { skin.vertices[k].x, skin.vertices[k].y, skin.vertices[k].z, skin.normals[k].x, skin.normals[k].y, skin.normals[k].z, c.r, c.g, c.b, skin == panes ? leaded : -1f });
                }
                foreach (int t in skin.triangles) tris.Add(from + t);
            }
        Bytes.Write(Path.Combine(folder, "glows.bin"), corners);
        Bytes.Write(Path.Combine(folder, "glows-tris.bin"), tris);
        var light = night.look.light.linear;
        Console.WriteLine($"lamps: {lamps.Count} lit, {tris.Count / 3} triangles of panes and flames");
        return string.Format(Inv, "{{\"at\":[{0}],\"light\":[{1},{2},{3},{4}],\"reach\":{5},\"within\":{6},\"glows\":{7}}}", string.Join(",", lamps.Select(v => string.Format(Inv, "[{0},{1},{2}]", v.x, v.y, v.z))), light.r, light.g, light.b, PostFlame.LightBright * lit, PostFlame.LightReach, PostFlame.LightWithin, tris.Count);
    }
}
