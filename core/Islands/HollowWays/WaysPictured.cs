using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// What the game would draw of the kept ways from an eye, written for the dark bench (tools/dark-bench/ways.mjs): the cubes that are seen from there at the fineness the game shows, the water, what lies about, each corner as the shaders read it, the stone's three patterns, the box of light, and the triangles and draws. Usage: hollow-ways-pictured <ways.town> <folder> <views>, a view a line: name, eye, at (the hall's metres), fov, torch at or - - -.
[PlaceTool("hollow-ways-pictured")]
public static class WaysPictured
{
    static void Rock(HollowPictured.Pile to, WaysPiece p, WaysPart part)
    {
        if (part.Empty) return;
        foreach (var (c, i) in part.Corners().Select((c, i) => (c, i)))
        {
            to.Put(c.at + p.foot);
            to.Put(c.look);
            to.Put(c.way);
            to.Put(c.work);
            to.Put(part.light[i], false);
        }
        HollowPictured.Tris(to.Draw("rock", 0f, 0f), part.tris, to.corners, false);
        to.corners += part.at.Length;
    }

    static void Behind(HollowPictured.Pile to, (Vector3[] at, int[] tris) black)
    {
        foreach (var p in black.at)
        {
            to.Put(p);
            to.Put(default(Color32));
            to.Put(new Color32(127, 255, 127, 255));
            to.Put(default(Color32));
            to.Put(LaidCorner.Of(new LaidOne { way = Vector3.up }), false);
        }
        HollowPictured.Tris(to.Draw("rock", 0f, 0f), black.tris, to.corners, false);
        to.corners += black.at.Length;
    }

    static void Water(HollowPictured.Pile to, WaysWater w)
    {
        foreach (var c in w.corners)
        {
            to.Put(c.at + w.foot);
            foreach (var v in new[] { c.uv, c.more })
                foreach (float f in new[] { v.x, v.y, v.z, v.w }) to.Put(f);
        }
        HollowPictured.Tris(to.Draw("water", 0f, 0f), w.tris, to.corners, false);
        to.corners += w.corners.Length;
    }

    public static int Run(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args[2];
        Directory.CreateDirectory(folder);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var kept = WaysKept.Read(args[1], () => clock.Elapsed.TotalSeconds);
        HollowPictured.Palette(Path.Combine(folder, "palette.f32"), TownLot.MostLooks, i => i < kept.looks.Count ? KitGrain.ColourOf(kept.looks[i]) : Color.black);
        foreach (CavePatterns.Sheet sheet in Enum.GetValues(typeof(CavePatterns.Sheet)))
            File.WriteAllBytes(Path.Combine(folder, $"{sheet}.rgba"), CavePatterns.Made(sheet).SelectMany(c => new[] { c.r, c.g, c.b, c.a }).ToArray());
        File.WriteAllBytes(Path.Combine(folder, "beds.f32"), CavePatterns.Beds(HollowWayIn.Seed).SelectMany(v => new[] { v.x, v.y, v.z, v.w }).SelectMany(BitConverter.GetBytes).ToArray());
        HollowPictured.Box(folder, kept.box);
        var painted = new HashSet<string>();
        var views = new List<string>();
        foreach (string line in File.ReadAllLines(args[3]))
        {
            var w = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            float N(int i) => float.Parse(w[i], CultureInfo.InvariantCulture);
            Vector3 eye = new(N(1), N(2), N(3)), at = new(N(4), N(5), N(6));
            HollowPictured.Pile rock = new(Path.Combine(folder, w[0] + "-rock.bin")), water = new(Path.Combine(folder, w[0] + "-water.bin")), things = new(Path.Combine(folder, w[0] + "-things.bin")), mirrored = new(Path.Combine(folder, w[0] + "-mirrored.bin"));
            float level = 0f;
            var shown = new bool[kept.rock.Count];
            bool city = kept.seen.From(eye, shown);
            var turn = Quaternion.LookRotation(at - eye);
            for (int i = 0; i < shown.Length; i++)
            {
                var p = kept.rock[i];
                if (shown[i] && WaysPlace.Mirror(p.foot, p.size) is { } about && HollowCounted.InSight(new Vector3(p.foot.x, 2f * about - p.foot.y, p.foot.z), p.size * 0.87f, eye, turn, N(7), 16f / 9f))
                {
                    level = about;
                    Rock(mirrored, p, p.far.Empty ? p.near : p.far);
                }
                if (shown[i] && HollowCounted.InSight(p.foot, p.size * 0.87f, eye, turn, N(7), 16f / 9f)) Rock(rock, p, (p.foot - eye).magnitude < WaysPlace.NearTo + p.size ? p.near : p.far);
            }
            Behind(rock, WaysPlace.Behind);
            if (!city) Behind(rock, WaysPlace.Beyond);
            foreach (var s in kept.water) if ((s.foot - eye).magnitude < WaysPlace.WaterTo) Water(water, s);
            foreach (var c in kept.cells) if ((c.town.foot - eye).magnitude < WaysPlace.ThingsTo) foreach (var (lot, light) in c.Near.Concat(c.Rooms)) HollowPictured.Lot(things, c, lot, light, false);
            rock.Done(Path.Combine(folder, w[0] + "-rock-tris.bin"));
            mirrored.Done(Path.Combine(folder, w[0] + "-mirrored-tris.bin"));
            water.Done(Path.Combine(folder, w[0] + "-water-tris.bin"));
            things.Done(Path.Combine(folder, w[0] + "-things-tris.bin"));
            foreach (var d in things.draws) if (!d.paint.Contains('|')) painted.Add(d.paint);
            var here = kept.box.At(eye);
            var (triangles, draws, _) = WaysCounted.From(kept, eye, at - eye, N(7));
            Console.WriteLine($"{w[0]}: {triangles / 1000} thousand triangles in {draws} draws{(city ? ", the city beyond" : "")}");
            views.Add(FormattableString.Invariant($"{{\"name\":\"{w[0]}\",\"eye\":{HollowPictured.V(eye)},\"at\":{HollowPictured.V(at)},\"fov\":{N(7)},\"sky\":{here.sky},\"lamps\":{LaidLight.Bright(here.Lamps) / 3f},\"share\":{WaysPlace.HandShareAt(eye)},\"level\":{level},\"mirrored\":{mirrored.Said()},\"rock\":{rock.Said()},\"water\":{water.Said()},\"things\":{things.Said()}}}"));
        }
        foreach (string look in painted) HollowPictured.Painting(folder, look);
        File.WriteAllText(Path.Combine(folder, "ways.json"), $"{{\"views\":[{string.Join(",", views)}],\"box\":{{\"low\":{HollowPictured.V(kept.box.low)},\"size\":{HollowPictured.V(kept.box.size)},\"cells\":[{kept.box.across},{kept.box.up},{kept.box.deep}]}},\"most\":{EyeOpens.Most}}}");
        return 0;
    }
}
