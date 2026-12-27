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
    const float PaneBright = 0.45f, FlameBright = 2.4f, FlameWide = 0.12f, FlameHigh = 0.2f, ComesOnOver = 0.25f, Reach = 11f, Bright = 2.2f, Within = 45f;

    public static string Write(string folder, CityPlan plan, CityBlocks blocks, SquaresLaid squares, CityFurniture furniture, Func<Vector2, float> ground, float hour)
    {
        var night = CityKinds.NightOf(CityKinds.Find(plan.theme.id));
        float lit = night.LitBy(hour, ComesOnOver);
        if (lit <= 0f) return null;
        var burning = new List<(KitMesh mesh, Color colour)> { (new KitMesh { plainBones = true }, night.look.window * PaneBright), (new KitMesh { plainBones = true }, night.look.flame * (FlameBright * lit)) };
        void Panes(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored)
        {
            if (recipe.windows.Count == 0 || CityWindows.Far(night, CityWindows.SeedOf(new Vector2(corner.x, corner.z)), hour) <= 0f) return;
            foreach (var w in recipe.windows) burning[0].mesh.Add(w, corner, turn, mirrored ? recipe.frontage : float.NaN);
        }
        foreach (var k in blocks.kits) Panes(k.recipe, k.corner, k.turn, k.mirrored);
        if (squares != null)
            foreach (var p in squares.squares.SelectMany(q => q.placed)) Panes(p.piece.recipe, p.corner, p.turn, false);
        var lamps = new List<Vector3>();
        foreach (var p in furniture.placed.Where(p => p.kind == CitySkyline.LampPost))
        {
            var head = new Vector3(p.at.x, ground(p.at), p.at.y) + (p.flame ?? Vector3.up * 0.92f);
            lamps.Add(head);
            burning[1].mesh.Add(new KitSolid(SolidShape.Round, CityLooks.Window, -1, head, new Vector3(FlameWide, FlameHigh, FlameWide), Quaternion.identity, 0, 0f, BoneForm.Plain), Vector3.zero, Quaternion.identity);
        }
        var corners = new List<float>();
        var tris = new List<int>();
        foreach (var (mesh, colour) in burning)
            foreach (var skin in mesh.skins)
            {
                int from = corners.Count / 10;
                for (int k = 0; k < skin.vertices.Count; k++) corners.AddRange(new[] { skin.vertices[k].x, skin.vertices[k].y, skin.vertices[k].z, skin.normals[k].x, skin.normals[k].y, skin.normals[k].z, colour.r, colour.g, colour.b, 1f });
                foreach (int t in skin.triangles) tris.Add(from + t);
            }
        Bytes.Write(Path.Combine(folder, "glows.bin"), corners);
        Bytes.Write(Path.Combine(folder, "glows-tris.bin"), tris);
        var light = night.look.light.linear;
        Console.WriteLine($"lamps: {lamps.Count} lit, {tris.Count / 3} triangles of panes and flames");
        return string.Format(Inv, "{{\"at\":[{0}],\"light\":[{1},{2},{3},{4}],\"reach\":{5},\"within\":{6},\"glows\":{7}}}", string.Join(",", lamps.Select(v => string.Format(Inv, "[{0},{1},{2}]", v.x, v.y, v.z))), light.r, light.g, light.b, Bright * lit, Reach, Within, tris.Count);
    }
}
