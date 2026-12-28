using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// What the game would draw of the kept hollow from an eye, written for the dark bench (tools/dark-bench/hollow.mjs): the same meshes at the same distances as HollowLaid shows them, the hall under its lake once more, its people at an hour, each corner as the shaders are handed it, in draws by what they are painted with; the paintings, the palettes, the box of light, and how far the game's eye opens there. `hollow-pictured <hollow.town> <folder> <eyes.json lines: name x y z tx ty tz fov hour>`.
[PlaceTool("hollow-pictured")]
public static class HollowPictured
{
    public sealed class Pile
    {
        readonly BinaryWriter to;
        public int corners;
        public readonly List<(string paint, float still, float glows, List<int> tris)> draws = new();

        public Pile(string file) => to = new BinaryWriter(new BufferedStream(File.Create(file), 1 << 20));

        public void Put(Vector3 v)
        {
            to.Write(v.x);
            to.Write(v.y);
            to.Write(v.z);
        }

        public void Put(Color32 c)
        {
            foreach (byte b in new[] { c.r, c.g, c.b, c.a }) to.Write(b / 255f);
        }

        public void Put(float v) => to.Write(v);

        public void Put(LaidCorner l, bool under)
        {
            if (under)
            {
                var read = l.Read();
                read.way.y = -read.way.y;
                var turned = LaidCorner.Of(read);
                l.way = new Color32(turned.way.r, turned.way.g, l.way.b, l.way.a);
            }
            foreach (var c in new[] { l.first, l.second, l.way, l.thrown }) Put(c);
        }

        public List<int> Draw(string paint, float still, float glows)
        {
            foreach (var d in draws)
                if (d.paint == paint && d.still == still && d.glows == glows) return d.tris;
            draws.Add((paint, still, glows, new List<int>()));
            return draws[^1].tris;
        }

        public void Done(string file)
        {
            to.Dispose();
            using var f = new BinaryWriter(new BufferedStream(File.Create(file), 1 << 20));
            foreach (var d in draws)
                foreach (int t in d.tris) f.Write((uint)t);
        }

        public string Said()
        {
            int at = 0;
            return "[" + string.Join(",", draws.Select(d =>
            {
                string said = FormattableString.Invariant($"{{\"paint\":\"{d.paint}\",\"smooth\":\"{SmoothOf(d.paint)}\",\"throws\":{(d.still == 0f ? "true" : "false")},\"glows\":{d.glows},\"first\":{at},\"count\":{d.tris.Count}}}");
                at += d.tris.Count;
                return said;
            })) + "]";
        }

        static string SmoothOf(string paint) => paint.StartsWith("palette|") ? paint.Substring(8) : paint is "folk" or "chair" ? "Cloth" : KitMesh.PaintOf(paint);
    }

    static bool low;

    static Vector3 Under(Vector3 v, bool under) => under ? new Vector3(v.x, -v.y, v.z) : v;

    static void Rock(Pile to, HollowRockPiece p, HollowSkinPart part, bool under)
    {
        if (part.Empty) return;
        var corners = part.Corners();
        for (int i = 0; i < corners.Length; i++)
        {
            to.Put(Under(corners[i].at + p.foot, under));
            to.Put(corners[i].look);
            var way = corners[i].way;
            to.Put(under ? new Color32(way.r, (byte)(255 - way.g), way.b, way.a) : way);
            to.Put(part.light.Length > 0 ? part.light[i] : default, under);
        }
        Tris(to.Draw("rock", 0f, 0f), part.tris, to.corners, under);
        to.corners += corners.Length;
    }

    public static void Tris(List<int> into, IReadOnlyList<int> tris, int first, bool under)
    {
        for (int t = 0; t + 2 < tris.Count; t += 3)
        {
            into.Add(first + tris[t]);
            into.Add(first + tris[t + (under ? 2 : 1)]);
            into.Add(first + tris[t + (under ? 1 : 2)]);
        }
    }

    static void Shape(Pile to, Vector3 foot, KitMesh.Skin s, Func<int, Vector2> uv, LaidCorner[] light, string paint, float glows, bool under)
    {
        for (int i = 0; i < s.vertices.Count; i++)
        {
            to.Put(Under(s.vertices[i] + foot, under));
            to.Put(Under(s.normals[i], under));
            var at = uv(i);
            to.Put(at.x);
            to.Put(at.y);
            to.Put(light != null ? light[i] : default, under && light != null);
        }
        Tris(to.Draw(paint, 0f, glows), s.triangles, to.corners, under);
        to.corners += s.vertices.Count;
    }

    public static void Lot(Pile to, HollowCell c, TownLot l, LaidCorner[] light, bool under)
    {
        if (l == null) return;
        if (l.colours.Count > 0) Shape(to, c.town.foot, l.shape, i => new Vector2((l.colours[i] + 0.5f) / TownLot.MostLooks, 0.5f), light, "palette|" + TownLot.PaintOf(l.shape.look), 0f, under);
        else Shape(to, c.town.foot, l.shape, l.shape.UvOf, light, l.shape.look, 0f, under);
    }

    static void Glow(Pile to, HollowKept k, HollowCell c, TownPart part, bool under)
    {
        foreach (var s in c.town.Of(part)) Shape(to, c.town.foot, s, _ => new Vector2((k.looks.IndexOf(s.look) + 0.5f) / TownLot.MostLooks, 0.5f), null, "palette|Cloth", HollowLookPaint.Said(s.look).glows, under);
    }

    static void Folk(Pile to, MadePlace place, IReadOnlyList<TownPerson> folk, float seconds, Vector3? spot, string folder, string name)
    {
        var made = new TownFolkMade(place, folk);
        var throws = new HashSet<Vector3>();
        foreach (var part in HollowLaying.Parted(folk).Skip(1))
        {
            Vector3 low = part[0].who.at, high = low;
            foreach (var p in part) (low, high) = (Vector3.Min(low, p.who.at), Vector3.Max(high, p.who.at));
            if (HollowLaying.FolkShade(low, high, spot, Vector4.zero)) throws.UnionWith(part.Select(p => p.who.at));
        }
        List<int> Of(bool shade) => to.Draw("folk", shade ? 0f : 1f, 0f);
        void Corners(TownFolkMade.Shape s, Vector3 at, float turn)
        {
            var by = Quaternion.Euler(0f, turn, 0f);
            for (int i = 0; i < s.vertices.Count; i++)
            {
                to.Put(by * s.vertices[i] + at);
                to.Put(by * s.normals[i]);
                to.Put(s.uvs[i].x);
                to.Put(s.uvs[i].y);
                to.Put(default(LaidCorner), false);
            }
        }
        Corners(made.still, Vector3.zero, 0f);
        for (int k = 0; k < made.from.Count; k++)
        {
            int first = made.from[k].triangles, end = k + 1 < made.from.Count ? made.from[k + 1].triangles : made.still.triangles.Count;
            Tris(Of(throws.Contains(made.from[k].who.at)), made.still.triangles.GetRange(first, end - first), to.corners, false);
        }
        to.corners += made.still.vertices.Count;
        foreach (var (stroll, steps) in made.walkers)
        {
            var (at, turn, step) = stroll.At(seconds);
            var shape = steps[Mathf.FloorToInt(Mathf.Repeat(step / (2f * Mathf.PI), 1f) * steps.Length) % steps.Length];
            Corners(shape, at, turn);
            Tris(Of(HollowLaying.SunShades(at, spot)), shape.triangles, to.corners, false);
            to.corners += shape.vertices.Count;
        }
        Palette(Path.Combine(folder, name + "-folk.f32"), made.palette.Count, i => made.palette[i]);
    }

    static void Chair(Pile to, List<string> looks, ChairPictured.Drawn chair, string folder, string name)
    {
        Console.WriteLine($"{name}: {chair.said}");
        Laid(to, looks, chair.things, chair.people, folder, name);
    }

    static void Laid(Pile to, List<string> looks, IEnumerable<(KitMesh.Skin skin, Vector3 at, float turn)> things, List<(Vector3 at, Vector3 way, Color32 colour)> people, string folder, string name)
    {
        foreach (var (skin, at, turn) in things)
        {
            var by = Quaternion.Euler(0f, turn, 0f);
            var moved = new KitMesh.Skin(skin.look);
            moved.Lay(skin, v => by * v + at, n => by * n);
            bool plain = !skin.Painted || KitGrain.Of(skin.look) == null;
            float square = (looks.IndexOf(moved.look) + 0.5f) / TownLot.MostLooks;
            Shape(to, Vector3.zero, moved, i => plain ? new Vector2(square, 0.5f) : moved.UvOf(i), null, plain ? "palette|" + TownLot.PaintOf(moved.look) : moved.look, plain ? Glows(moved.look) : 0f, false);
        }
        if (people.Count == 0) return;
        var colours = people.Select(p => p.colour).Distinct().ToList();
        var number = Enumerable.Range(0, colours.Count).ToDictionary(i => colours[i]);
        foreach (var (at, way, colour) in people)
        {
            to.Put(at);
            to.Put(way);
            to.Put((number[colour] + 0.5f) / colours.Count);
            to.Put(0.5f);
            to.Put(default(LaidCorner), false);
        }
        Tris(to.Draw("chair", 0f, 0f), Enumerable.Range(0, people.Count).ToArray(), to.corners, false);
        to.corners += people.Count;
        Palette(Path.Combine(folder, name + "-chair.f32"), colours.Count, i => colours[i]);
    }

    static float Glows(string look) => look is CityLooks.FlameGold or CityLooks.Flame ? 4f : look is CityLooks.LampPanes or CityLooks.LampGlass ? 2f : 0f;

    public static void Palette(string file, int many, Func<int, Color> colour)
    {
        using var f = new BinaryWriter(File.Create(file));
        for (int i = 0; i < many; i++)
        {
            var c = colour(i).linear;
            foreach (float v in new[] { c.r, c.g, c.b, 1f }) f.Write(v);
        }
    }

    public static string V(Vector3 v) => FormattableString.Invariant($"[{v.x},{v.y},{v.z}]");

    public static int Run(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args[2];
        Directory.CreateDirectory(folder);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var kept = HollowKept.Read(args[1], () => clock.Elapsed.TotalSeconds);
        bool opened = args.Contains("--opened");
        low = args.Contains("--low");
        if (opened) CityOpened.Open(new HollowWays(), kept.rock);
        var brought = File.ReadAllLines(args[3]).Select(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Where(w => w.Length > 9).ToDictionary(w => w[0], w => BroughtPictured.Of(w[9], "HollowFolk"));
        foreach (string look in brought.Values.SelectMany(b => b.things).Select(s => s.look).Distinct())
            if (!kept.looks.Contains(look)) kept.looks.Add(look);
        Palette(Path.Combine(folder, "palette.f32"), TownLot.MostLooks, i => i < kept.looks.Count ? KitGrain.ColourOf(kept.looks[i]) : Color.black);
        var painted = new HashSet<string>();
        var views = new List<string>();
        foreach (string line in File.ReadAllLines(args[3]))
        {
            var w = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            float N(int i) => float.Parse(w[i], CultureInfo.InvariantCulture);
            views.Add(View(kept, opened, folder, w[0], new Vector3(N(1), N(2), N(3)), new Vector3(N(4), N(5), N(6)), N(7), w[8] == "chair" ? 12f : N(8), painted, w[8] == "chair" ? ChairPictured.At(w[0]) : null, brought.GetValueOrDefault(w[0])));
        }
        foreach (string look in painted) Painting(folder, look);
        Box(folder, kept.box);
        var ways = string.Join(",", HollowLaying.Beam.ways.Select(V));
        File.WriteAllText(Path.Combine(folder, "hollow.json"), $"{{\"views\":[{string.Join(",", views)}],\"box\":{{\"low\":{V(kept.box.low)},\"size\":{V(kept.box.size)},\"cells\":[{kept.box.across},{kept.box.up},{kept.box.deep}]}},\"mouth\":{V(HollowSun.Mouth)},\"radius\":{HollowSun.MouthRadius},\"rock\":{{\"old\":{V4(HollowRock.Old)},\"dark\":{V4(HollowRock.Dark)},\"fresh\":{V4(HollowRock.White)},\"soft\":{V4(HollowRock.Soft)},\"turf\":{V4(HollowRock.Turf)}}},\"blackness\":{HollowLaying.Blackness},\"ways\":[{ways}]}}");
        Console.WriteLine($"{views.Count} views in {clock.Elapsed.TotalSeconds:0.0} s");
        return 0;
    }

    static string V4(Vector4 v) => FormattableString.Invariant($"[{v.x},{v.y},{v.z},{v.w}]");

    static string View(HollowKept k, bool opened, string folder, string name, Vector3 eye, Vector3 at, float fov, float hour, HashSet<string> painted, ChairPictured.Drawn chair, BroughtPictured.Drawn brought)
    {
        if (chair != null) (eye, at, hour) = (chair.eye, chair.look, chair.hour);
        var turn = Quaternion.LookRotation(at - eye);
        bool lake = opened || k.lake.From(eye);
        float near = HollowLaying.NearTo;
        Pile rock = new(Path.Combine(folder, name + "-rock.bin")), town = new(Path.Combine(folder, name + "-town.bin"));
        foreach (var p in k.rock)
        {
            if (HollowCounted.InSight(p.foot, HollowRock.Cube * 0.87f, eye, turn, fov, 16f / 9f)) Rock(rock, p, (p.foot - eye).magnitude < StandIns.To(HollowLaying.RockNearTo, low) ? p.near : p.far, false);
            if (lake && p.foot.y > 0f && HollowCounted.InSight(Under(p.foot, true), HollowRock.Cube * 0.87f, eye, turn, fov, 16f / 9f)) Rock(rock, p, p.far, true);
        }
        foreach (var c in k.cells)
        {
            float away = (c.town.foot - eye).magnitude;
            if (HollowCounted.InSight(c.town.foot, 26f, eye, turn, fov, 16f / 9f))
            {
                if (away < near) foreach (var (lot, light) in c.Near) Lot(town, c, lot, light, false);
                else Lot(town, c, c.town.plain, c.plain, false);
                Glow(town, k, c, away < near ? TownPart.Glows : TownPart.FarGlows, false);
                if (away < StandIns.Till(HollowLaying.SmallTo, low, true, AtLow.GoneSooner)) foreach (var (lot, light) in c.Rooms) Lot(town, c, lot, light, false);
            }
            if (!lake || c.town.foot.y <= 0f || !HollowCounted.InSight(Under(c.town.foot, true), 26f, eye, turn, fov, 16f / 9f)) continue;
            Lot(town, c, c.town.plain, c.plain, true);
            Glow(town, k, c, TownPart.FarGlows, true);
        }
        var folk = k.folk[(int)HollowLaying.FolkAt(hour)].Where(p => p.Walks || (p.who.at - eye).magnitude < StandIns.Till(HollowLaying.FolkTo, low, true, AtLow.GoneSooner));
        var shines = chair?.sun.toSun ?? HollowSun.Toward((hour - 12f) * 60f);
        Vector3? spot = HollowLaying.Beam.Open(shines) > 0f ? HollowLaying.Beam.Spot(shines, HollowPlan.MarketHigh) : null;
        Folk(town, k.wardrobe.place, (chair != null ? folk.Where(p => !HollowLaying.InTheCrowd(p.who.number)) : folk).ToArray(), 40f, spot, folder, name);
        if (chair != null) Chair(town, k.looks, chair, folder, name);
        if (brought != null) Laid(town, k.looks, brought.things.Select(s => (s, Vector3.zero, 0f)), brought.people, folder, name);
        rock.Done(Path.Combine(folder, name + "-rock-tris.bin"));
        town.Done(Path.Combine(folder, name + "-town-tris.bin"));
        foreach (var d in town.draws)
            if (!d.paint.Contains('|') && d.paint is not ("folk" or "chair")) painted.Add(d.paint);
        var here = k.box.At(eye);
        float opens = EyeOpens.Wanted(1f, chair != null ? Mathf.Max(here.sky, chair.sun.Fills(eye, eye.y - SunThrown.EyeOver)) : here.sky, LaidLight.Bright(here.Lamps) / 3f * HollowLaying.LampsWeigh, HollowLaying.EyeOpensTo);
        var toSun = HollowSun.Toward((hour - 12f) * 60f);
        var beam = HollowLaying.Beam;
        var weights = beam.Weights(toSun);
        var falls = chair?.sun ?? beam.Now(toSun);
        var seen = HollowCounted.From(k, eye, at - eye, fov, opened: opened, low: low);
        Console.WriteLine(FormattableString.Invariant($"{name}: {seen.Triangles / 1000} thousand triangles in {seen.Draws} draws ({seen.mirrored / 1000} and {seen.mirroredDraws} of them under the lake), the eye opens {opens:0.0}"));
        return FormattableString.Invariant($"{{\"name\":\"{name}\",\"eye\":{V(eye)},\"at\":{V(at)},\"fov\":{fov},\"hour\":{hour},\"burn\":{HollowLaying.Burn(hour)},\"sky\":{here.sky},\"opens\":{opens},\"lake\":{(lake ? 1 : 0)},\"toSun\":{V(toSun)},\"open\":{falls.open},\"mouth\":{V(falls.mouth)},\"radius\":{falls.radius},\"weights\":{V4(weights)},\"rock\":{rock.Said()},\"town\":{town.Said()}}}");
    }

    public static void Painting(string folder, string look)
    {
        var p = KitGrain.Of(look);
        var px = p.Pixels();
        using var f = new BinaryWriter(new BufferedStream(File.Create(Path.Combine(folder, look.Replace(' ', '_') + ".rgb"))));
        f.Write(p.width);
        f.Write(p.height);
        foreach (var c in px)
            foreach (float v in new[] { c.r, c.g, c.b }) f.Write((byte)Mathf.RoundToInt(255f * Mathf.Clamp01(v)));
    }

    public static void Box(string folder, DarkBox box)
    {
        foreach (var (name, all) in new[] { ("light", box.light), ("way", box.way), ("thrown", box.thrown) })
        {
            using var f = new BinaryWriter(new BufferedStream(File.Create(Path.Combine(folder, $"box-{name}.bin"))));
            foreach (var c in all)
                foreach (byte b in new[] { c.r, c.g, c.b, c.a }) f.Write(b / 255f);
        }
    }
}
