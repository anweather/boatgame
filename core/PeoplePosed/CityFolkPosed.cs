// The people of a great city laid as triangles without Unity (#562): the same outfits, acts, figures by distance, bones and things as the game draws (CityWardrobe, CityFolk, CrowdDrawn, ThingsBaked), a corner a place, a way it faces and a colour, for the benches' pictures; and today's pegs (PeopleShapes) beside them.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class CityFolkPosed
{
    public readonly CityWardrobe wardrobe;
    readonly CrowdMesh[][] meshes;
    readonly CrowdMesh[] cloaks;
    readonly CrowdBake[] bakes;
    readonly ThingsBaked[] things;
    readonly Dictionary<(int, int, int), Color32[]> colours = new();
    public int triangles, held;

    public static string Root
    {
        get
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
            return d.FullName;
        }
    }

    public static string Kept(string city) => Path.Combine(Root, "unity", "Assets", "Resources", CityWardrobe.Folder, city + ".bytes");

    public CityFolkPosed(CityWardrobe wardrobe, bool towns = false)
    {
        var acts = (towns ? CityActs.All.Concat(CityActs.InTowns) : CityActs.All).ToArray();
        cloaks = wardrobe.builds.Select(b => new CrowdMesh(b.cloak)).ToArray();
        this.wardrobe = wardrobe;
        int n = wardrobe.builds.Count;
        (meshes, bakes, things) = (new CrowdMesh[n][], new CrowdBake[n], new ThingsBaked[n]);
        LowWork.For(0, n, i =>
        {
            var b = wardrobe.builds[i];
            var acting = new PersonActing(wardrobe.moves);
            meshes[i] = b.shapes.Select(s => new CrowdMesh(s)).ToArray();
            bakes[i] = new CrowdBake(b.frame, acting, acts);
            things[i] = new ThingsBaked(bakes[i], acting);
        });
    }

    public CrowdMesh Mesh(int build, FolkLevel level) => meshes[build][(int)level];

    public void Lay(in FolkNow f, FolkLevel level, Action<Vector3, Vector3, Color32> corner, Vector3 face = default)
    {
        var build = wardrobe.builds[f.build];
        level = f.Drawn(level, build);
        var mesh = meshes[f.build][(int)level];
        if (!colours.TryGetValue((f.build, (int)level, f.look), out var painted)) colours[(f.build, (int)level, f.look)] = painted = wardrobe.rows.Squares(build.looks[f.look], build.shapes[(int)level]);
        var (at, by, size) = (f.now.at, f.now.Turned, f.size);
        Worn(f, mesh, f.Top(level, build), painted, corner, level == FolkLevel.Near ? face : default, build.shapes[(int)level]);
        if (f.cloaked && level is FolkLevel.Near or FolkLevel.Middle) Worn(f, cloaks[f.build], f.hooded, CityPacked.CloakColours(wardrobe, build).Skip(f.look * build.cloak.painted.Count).ToArray(), corner, default, null);
        var bake = bakes[f.build];
        if (level == FolkLevel.Far) return;
        for (int other = 0; other < 2; other++)
        {
            if (!things[f.build].Has(f.now.act, other)) continue;
            var (on, turn) = things[f.build].At(f.now.act, other, f.now.actTime);
            var thing = ThingsBaked.Thing(f.now.act, other);
            var shape = level is FolkLevel.Less or FolkLevel.Cloaked ? ThingsInTown.Far(thing) : PersonThings.Of(thing);
            float lift = f.now.act.Seated ? f.now.seat - PersonActing.SeatHigh : 0f, share = build.frame.share;
            for (int i = 0; i < shape.points.Count; i++) corner(at + by * ((on + Vector3.up * lift + turn * shape.points[i] * share) * size), by * (turn * shape.normals[i]), shape.colours[i]);
            triangles += shape.Triangles;
            held += shape.Triangles;
        }
        if (f.stand == WorkStand.None) return;
        var worked = WorkStands.Shape(f.stand, wardrobe.cloaks);
        for (int i = 0; i < worked.points.Count; i++) corner(at + by * (worked.points[i] * (build.frame.share * size) - Vector3.up * (build.sole * size)), by * worked.normals[i], worked.colours[i]);
        triangles += worked.Triangles;
        held += worked.Triangles;
    }

    void Worn(in FolkNow f, CrowdMesh mesh, bool top, Color32[] painted, Action<Vector3, Vector3, Color32> corner, Vector3 face, PersonShape faced)
    {
        var one = CrowdDrawn.Of(bakes[f.build], f.now, Vector3.up * wardrobe.builds[f.build].frame.EyeHeight, top);
        var moved = mesh;
        if (face != Vector3.zero)
        {
            var points = (Vector3[])mesh.points.Clone();
            for (int k = 0; k < FolkFace.Shapes.Length; k++)
            {
                var by = mesh.Moves(faced, FolkFace.Shapes[k]);
                for (int v = 0; v < points.Length; v++) points[v] += (Vector3)by[v] * face[k];
            }
            moved = mesh.With(points);
        }
        var (at, turn, size) = (f.now.at, f.now.Turned, f.size);
        var laid = new (Vector3 at, Vector3 way)[mesh.Vertices];
        for (int v = 0; v < laid.Length; v++)
        {
            CrowdDrawn.Point(moved, bakes[f.build], one, v, out var p, out var n);
            laid[v] = (at + turn * (p * size), turn * n);
        }
        foreach (int v in mesh.triangles) corner(laid[v].at, laid[v].way, painted[mesh.squares[v]]);
        triangles += mesh.Triangles;
    }
}
