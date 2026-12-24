using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The Evening Door told in plain files for the walk page's maker, from a clone that holds it (feature/1660-the-door-in-rock until it is merged): `doortold <the clone> <the folder of rock.bin> <folder> <days since the landing>` writes door.json (homes and how far each is raised, ways, camp, stream, the way up, trees, people), ground.bin (heights and what the ground is, every two metres), rock.bin (the ring by squares at three finenesses, its fallen stones) and raised.bin (what stands of the camp and the half-raised homes). All in the island's own metres.
public static class Program
{
    const int Side = 641;
    const float Step = 2f, Half = 640f;

    static float R(float v) => float.IsFinite(v) ? Mathf.Round(v * 1000f) / 1000f : 0f;
    static float[] A(Vector2 p) => new[] { R(p.x), R(p.y) };
    static float[] A(Vector3 p) => new[] { R(p.x), R(p.y), R(p.z) };

    public static int Main(string[] args)
    {
        var isle = EveningDoorHanded.Read(Path.Combine(args[0], "unity/Assets/StreamingAssets", EveningDoorHanded.FolderName));
        var rock = DoorRock.Read(args[1]);
        string folder = args[2];
        Directory.CreateDirectory(folder);
        const int seed = 1;
        var scene = new NewVillageScene(isle.Home(seed), isle.VillageGround(seed), double.Parse(args[3], CultureInfo.InvariantCulture), "brings timber");
        var v = scene.plan.village;
        Ground(isle, rock, scene, Path.Combine(folder, "ground.bin"));
        Rock(rock, Path.Combine(folder, "rock.bin"));
        Raised(scene, Path.Combine(folder, "raised.bin"));
        bool Bare(Vector2 p) => !(rock.Ground(p, out _, out bool rocky) && rocky);
        var growth = EveningDoorHanded.Growth(isle, seed);
        var palms = new List<object>();
        var trees = new List<object>();
        foreach (var tile in growth.Every())
        {
            foreach (var p in tile.palms)
                if (scene.Stands(p.Foot) && Bare(p.Foot)) palms.Add(new { at = A(p.foot), high = R(p.height), lean = R(p.lean), turn = R(p.leanTurn) });
            foreach (var t in tile.trees)
            {
                var foot = new Vector2(t.foot.x, t.foot.z);
                if (scene.Trodden(foot) < 0.2f && scene.Stands(foot) && Bare(foot)) trees.Add(new { at = A(t.foot), high = R(t.height), kind = t.kind.ToString() });
            }
        }
        var told = new
        {
            fire = A(v.site.middle), fireHigh = R(v.Ground(v.site.middle)), camp = A(scene.plan.camp.fire), landing = A(EveningDoorIsle.Landing), anchorage = A(EveningDoorIsle.Anchorage), high = A(EveningDoorIsle.High), pool = A(EveningDoorIsle.Pool),
            stream = EveningDoorIsle.Stream.Select(A).ToArray(), wayUp = EveningDoorIsle.WayUp.Select(A).ToArray(), lip = A(EveningDoorIsle.FallLip), foot = A(EveningDoorIsle.FallFoot),
            huts = v.huts.Select(h => new { h.index, h.name, form = h.form.ToString(), raise = h.raise.ToString(), at = A(h.at), door = R(h.doorTo), wide = R(h.wide), deep = R(h.deep), floor = R(h.floor), wall = R(h.wall), peak = R(h.peak), stage = scene.rising.Home(h.index).ToString() }).ToArray(),
            ways = v.ways.Select(w => new { w.name, kind = w.kind.ToString(), wide = R(w.wide), line = w.line.Select(A).ToArray() }).ToArray(),
            people = scene.People().Select(p => new { at = A(p.foot - new Vector3(scene.shift.x, 0f, scene.shift.y)), p.high, p.sitting, turn = R(p.turn) }).ToArray(),
            palms, trees, says = scene.rising.things.Select(t => t.kind.ToString()).ToArray(),
        };
        File.WriteAllText(Path.Combine(folder, "door.json"), JsonSerializer.Serialize(told));
        Console.WriteLine($"door: {v.huts.Count} homes: {string.Join(", ", v.huts.Select(h => $"{h.name} {scene.rising.Home(h.index)}"))}");
        Console.WriteLine($"door: {palms.Count} palms, {trees.Count} trees and bushes, {rock.cubes.Count} squares of rock, faces {string.Join(", ", Enumerable.Range(0, 4).Select(l => rock.cubes.Sum(c => c.levels[l].Faces)))}, {rock.stones.Length} stones");
        return 0;
    }

    static void Ground(EveningDoorIsle isle, DoorRock rock, NewVillageScene scene, string to)
    {
        using var w = new BinaryWriter(File.Create(to));
        for (int j = 0; j < Side; j++)
            for (int i = 0; i < Side; i++)
            {
                var p = new Vector2(i, j) * Step - Vector2.one * Half;
                bool given = rock.Ground(p, out float high, out bool rocky);
                w.Write(given ? rocky ? Mathf.Min(high, isle.Height(p)) : high : isle.Height(p));
                w.Write(given ? high : isle.Surface(p));
                w.Write((byte)isle.shape.GroundAt(p));
                w.Write((byte)((rocky ? 1 : 0) | (given ? 2 : 0)));
                w.Write((byte)(255f * Mathf.Clamp01(scene.Trodden(p))));
            }
    }

    static void Rock(DoorRock rock, string to)
    {
        using var w = new BinaryWriter(File.Create(to));
        void Skin(DoorRockSkin s)
        {
            w.Write(s.at.Length);
            w.Write(s.Faces);
            foreach (var p in s.at)
            {
                w.Write(p.x);
                w.Write(p.y);
                w.Write(p.z);
            }
            foreach (int t in s.tris) w.Write(t);
            w.Write(s.look);
            w.Write(s.open);
        }
        w.Write(rock.cubes.Count);
        foreach (var c in rock.cubes)
        {
            w.Write(c.columns);
            for (int l = 1; l < 4; l++) Skin(c.levels[l]);
        }
        w.Write(rock.shapes.Length);
        for (int s = 0; s < rock.shapes.Length; s++)
        {
            w.Write(rock.shapes[s].Length);
            foreach (var p in rock.shapes[s])
            {
                w.Write(p.x);
                w.Write(p.y);
                w.Write(p.z);
            }
            w.Write(rock.shapeFaces[s].Length);
            foreach (int f in rock.shapeFaces[s]) w.Write(f);
        }
        w.Write(rock.stones.Length);
        foreach (var s in rock.stones)
        {
            foreach (float f in new[] { s.at.x, s.at.y, s.at.z, s.turn.x, s.turn.y, s.turn.z, s.turn.w, s.size }) w.Write(f);
            w.Write((byte)s.shape);
            w.Write(s.fresh);
        }
    }

    static void Raised(NewVillageScene scene, string to)
    {
        var mesh = scene.Near();
        var whole = scene.plan.village.huts.Where(h => scene.rising.Home(h.index) == RisingStage.Whole).ToList();
        using var w = new BinaryWriter(File.Create(to));
        w.Write(mesh.skins.Count);
        foreach (var s in mesh.skins)
        {
            var kept = new List<int>();
            for (int t = 0; t < s.triangles.Count; t += 3)
            {
                var m = (s.vertices[s.triangles[t]] + s.vertices[s.triangles[t + 1]] + s.vertices[s.triangles[t + 2]]) / 3f;
                var p = new Vector2(m.x, m.z) - scene.shift;
                if (!whole.Exists(h => h.Outside(p) < 1.4f)) for (int k = 0; k < 3; k++) kept.Add(s.triangles[t + k]);
            }
            w.Write(s.look);
            w.Write(kept.Count);
            foreach (int k in kept)
            {
                var p = s.vertices[k];
                w.Write(p.x - scene.shift.x);
                w.Write(p.y);
                w.Write(p.z - scene.shift.y);
            }
        }
        var straw = mesh.thatch;
        w.Write(straw.triangles.Count);
        foreach (int k in straw.triangles)
        {
            var p = straw.vertices[k];
            w.Write(p.x - scene.shift.x);
            w.Write(p.y);
            w.Write(p.z - scene.shift.y);
        }
    }
}
