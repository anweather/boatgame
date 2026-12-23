// The island tool's pictures of the valley isle's five places (#1557): `valley-places <folder> [pixels]` lays them on the isle's drawn ground and draws each from its door at 3 m, from 30 m, inside from its door, further in and from the sea (at the stand each is drawn at in play: whole near, plain from the sea), and the five on the isle's hillshade; then one sheet of them all (a row a place, numbered by its circle; its columns 3 m, 30 m, inside, further in (upstairs, the roof, the mine from outside), the sea, and last the hillshade), and prints each one's place, turn, level, rooms, triangles, solids and how far its sea view stands off.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class ValleyPlacesTool
{
    const float Eye = 1.6f, Deck = 2.5f, SeaOff = 500f, Blows = 7f;

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "valley-places";
        int wide = args.Length > 2 ? int.Parse(args[2]) : 480, high = wide * 5 / 8;
        Directory.CreateDirectory(folder);
        var laid = ValleyIslePlaces.Of(ValleyIsleDress.Of(IsleFileGround.Read(Path.Combine("unity", "Assets", "StreamingAssets", "ValleyIsle"))));
        var plan = IslandPlan.MakeValley(1, laid.Ground);
        int n = plan.GridPoints(out float step);
        var nodes = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) nodes[j * n + i] = plan.Height(plan.centre + new Vector2(i * step - plan.half, j * step - plan.half));
        var rows = new Picture[laid.all.Count][];
        System.Threading.Tasks.Parallel.For(0, laid.all.Count, k => rows[k] = Views(laid, laid.all[k], nodes, n, step, plan.half, wide, high));
        const int Gap = 6;
        int side = laid.all.Count * (high + Gap) - Gap;
        var hill = Hillshade(laid, nodes, n, step, plan.half, side);
        hill.Save(Path.Combine(folder, "isle.png"));
        var sheet = new Picture(5 * (wide + Gap) + side, side);
        for (int k = 0; k < rows.Length; k++)
        {
            var p = laid.all[k];
            for (int v = 0; v < 5; v++)
            {
                rows[k][v].Save(Path.Combine(folder, $"{p.of.circle + 1}-{p.place.type.id}-{new[] { "3m", "30m", "inside", "beyond", "sea" }[v]}.png"));
                Put(sheet, rows[k][v], v * (wide + Gap), k * (high + Gap));
            }
            sheet.Number(8, k * (high + Gap) + 8, p.of.circle + 1, 5);
            Console.WriteLine($"{p.of.circle + 1} {p.place.type.name}: at ({p.at.x:0}, {p.at.y:0}) m, its front to {Mathf.Repeat(p.yaw + 180f, 360f):0} degrees, level {p.level:0.0} m; {string.Join(", ", p.place.rooms.ConvertAll(r => r.name))}; {p.place.WholeTriangles} triangles whole, {p.place.PlainTriangles} plain, {p.place.BlockTriangles} block, {p.place.solids.Count} solids; {p.place.FarthestFromMiddle():0.0} m round of {p.place.type.radius:0}");
        }
        Put(sheet, hill, 5 * (wide + Gap), 0);
        sheet.Save(Path.Combine(folder, "sheet.png"));
        Console.WriteLine($"{Path.Combine(folder, "sheet.png")}: a row a place by its circle's number; 3 m, 30 m, inside, further in, from the sea; the isle, north up");
        return 0;
    }

    static void Put(Picture onto, Picture from, int ox, int oy)
    {
        for (int y = 0; y < from.height; y++) Array.Copy(from.rgb, y * from.width * 3, onto.rgb, ((oy + y) * onto.width + ox) * 3, from.width * 3);
    }

    static Picture[] Views(ValleyIslePlaces laid, PlacedSite p, float[] nodes, int n, float step, float half, int wide, int high)
    {
        var wind = new Vector2(Mathf.Sin(250f * Mathf.Deg2Rad), Mathf.Cos(250f * Mathf.Deg2Rad)) * Blows;
        var sails = new MillSails(_ => wind);
        float TurnOf(PlaceMoving m) => m.name == "cap" ? sails.Cap(47.0, p.yaw) : sails.Sails(47.0);
        var whole = Stood(p, p.place.Drawn(false, TurnOf));
        var plain = Stood(p, p.place.Drawn(true, TurnOf));
        float Ground(Vector2 at)
        {
            float fx = (at.x + half) / step, fz = (at.y + half) / step;
            int i = Mathf.Clamp(Mathf.FloorToInt(fx), 0, n - 2), j = Mathf.Clamp(Mathf.FloorToInt(fz), 0, n - 2);
            return IslandPlan.Between(nodes[j * n + i], nodes[j * n + i + 1], nodes[(j + 1) * n + i], nodes[(j + 1) * n + i + 1], Mathf.Clamp01(fx - i), Mathf.Clamp01(fz - j));
        }
        var door = p.Stands(p.place.door);
        var front = p.Turn * Vector3.back;
        var aside = p.Turn * Vector3.right;
        Vector3 Over(Vector3 at, float up) => new Vector3(at.x, Mathf.Max(0f, Ground(new Vector2(at.x, at.z))) + up, at.z);
        var middle = new Vector3(p.at.x, p.level, p.at.y);
        float tall = Mathf.Max(4f, Tall(p.place));
        Picture Draw(Vector3 eye, Vector3 at, float fov, KitMesh mesh, float reach)
        {
            var r = new KitRaster(wide, high);
            r.Look(Vector3.zero, at - eye, fov);
            Land(r, laid, nodes, n, step, half, eye, reach);
            foreach (var skin in mesh.skins)
            {
                var c = KitMesh.ColourOf(skin.look);
                for (int t = 0; t + 2 < skin.triangles.Count; t += 3) r.Quad(skin.vertices[skin.triangles[t]] - eye, skin.vertices[skin.triangles[t + 1]] - eye, skin.vertices[skin.triangles[t + 2]] - eye, skin.vertices[skin.triangles[t + 2]] - eye, c, 2);
            }
            return r.Picture();
        }
        var near = Draw(Over(door + front * 3f + aside * 0.7f, Eye), door + Vector3.up * 1.7f, 70f, whole, 260f);
        var far = Draw(Over(door + front * 28f + aside * 11f, Eye), new Vector3(middle.x, p.level + tall * 0.4f, middle.z), 45f, whole, 420f);
        var inside = Draw(p.Stands(p.place.insideEye), p.Stands(p.place.insideAt), 70f, whole, 120f);
        var beyond = Draw(p.Stands(p.place.beyondEye), p.Stands(p.place.beyondAt), 70f, whole, 400f);
        float Sea(Vector2 at) => Mathf.Abs(at.x) >= half || Mathf.Abs(at.y) >= half ? -10f : Ground(at);
        float top = p.level + Tall(p.place);
        var sea = SeaEye(Sea, p, top, out float off, out float shows);
        var from = new Vector3(sea.x, Deck, sea.y);
        Console.WriteLine($"{p.place.type.id}: its sea view stands {off:0} m off, where {shows:0.0} m of it shows; 2 m or more of it shows from {SeenFrom(Sea, p, top, 2000f)}, {SeenFrom(Sea, p, top, 3000f)}");
        return new[] { near, far, inside, beyond, Draw(from, new Vector3(middle.x, p.level + tall * 0.5f, middle.z), 16f, plain, off + 700f) };
    }

    static float Tall(SitePlace place)
    {
        float top = 0f;
        foreach (var skin in place.Drawn(true).skins)
            foreach (var v in skin.vertices) top = Mathf.Max(top, v.y);
        return top;
    }

    static KitMesh Stood(PlacedSite p, KitMesh mesh)
    {
        var turn = p.Turn;
        var corner = p.Corner;
        foreach (var skin in mesh.skins)
            for (int k = 0; k < skin.vertices.Count; k++)
            {
                skin.vertices[k] = corner + turn * skin.vertices[k];
                skin.normals[k] = turn * skin.normals[k];
            }
        return mesh;
    }

    static float Shows(Func<Vector2, float> ground, Vector2 eye, Vector2 to, float foot, float top)
    {
        float far = (to - eye).magnitude, over = float.MinValue;
        for (float d = 4f; d < far - 24f; d += 4f) over = Mathf.Max(over, (ground(Vector2.Lerp(eye, to, d / far)) - Deck) / d);
        return Mathf.Clamp(top - Mathf.Max(foot, Deck + over * far), 0f, top - foot);
    }

    static string SeenFrom(Func<Vector2, float> ground, PlacedSite p, float top, float far)
    {
        int seen = 0, all = 0;
        for (int k = 0; k < 72; k++)
        {
            var eye = p.at + Bearing(k * 5f) * far;
            if (ground(eye) > -1f) continue;
            all++;
            if (Shows(ground, eye, p.at, p.level, top) >= 2f) seen++;
        }
        return $"{seen} of {all} bearings from {far / 1000f:0.0} km";
    }

    static Vector2 Bearing(float degrees) => new Vector2(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad));

    static Vector2 SeaEye(Func<Vector2, float> ground, PlacedSite p, float top, out float off, out float shows)
    {
        var best = p.at;
        off = 0f;
        shows = 0f;
        float most = float.MinValue;
        for (int k = 0; k < 72; k++)
        {
            float r = 20f, sea = 0f;
            for (; sea < SeaOff && r < 3000f; r += 6f) sea = ground(p.at + Bearing(k * 5f) * r) < -1f ? sea + 6f : 0f;
            var eye = p.at + Bearing(k * 5f) * r;
            float here = Shows(ground, eye, p.at, p.level, top), score = here / r;
            if (score <= most) continue;
            most = score;
            best = eye;
            off = r;
            shows = here;
        }
        return best;
    }

    static void Land(KitRaster r, ValleyIslePlaces laid, float[] nodes, int n, float step, float half, Vector3 eye, float reach)
    {
        int Node(float v) => Mathf.Clamp(Mathf.FloorToInt((v + half) / step), 0, n - 1);
        for (int j = Node(eye.z - reach); j < Node(eye.z + reach); j++)
            for (int i = Node(eye.x - reach); i < Node(eye.x + reach); i++)
            {
                Vector3 P(int a, int b) => new Vector3((i + a) * step - half, nodes[(j + b) * n + i + a], (j + b) * step - half) - eye;
                var c = laid.Ground.LookAt(new Vector2((i + 0.5f) * step - half, (j + 0.5f) * step - half));
                r.Quad(P(0, 0), P(0, 1), P(1, 0), P(1, 0), c, 1);
                r.Quad(P(1, 0), P(0, 1), P(1, 1), P(1, 1), c, 1);
            }
        const float Tile = 150f;
        const int Tiles = 24;
        for (int j = -Tiles; j < Tiles; j++)
            for (int i = -Tiles; i < Tiles; i++)
                r.Quad(new Vector3(i * Tile, -eye.y, j * Tile), new Vector3(i * Tile, -eye.y, (j + 1) * Tile), new Vector3((i + 1) * Tile, -eye.y, (j + 1) * Tile), new Vector3((i + 1) * Tile, -eye.y, j * Tile), new Color(0.16f, 0.36f, 0.44f), 3);
    }

    static Picture Hillshade(ValleyIslePlaces laid, float[] nodes, int n, float step, float half, int px)
    {
        var pic = new Picture(px, px);
        float metres = half * 2f / px;
        for (int y = 0; y < px; y++)
            for (int x = 0; x < px; x++)
            {
                var at = new Vector2(-half + (x + 0.5f) * metres, half - (y + 0.5f) * metres);
                int i = Mathf.Clamp(Mathf.FloorToInt((at.x + half) / step), 1, n - 2), j = Mathf.Clamp(Mathf.FloorToInt((at.y + half) / step), 1, n - 2);
                float h = nodes[j * n + i], shade = h > 0f ? Mathf.Clamp(1f + (h - nodes[j * n + i - 1] + h - nodes[(j + 1) * n + i]) / step * 0.9f, 0.5f, 1.4f) : 1f;
                var c = laid.Ground.LookAt(at);
                pic.Set(x, y, c.r * shade, c.g * shade, c.b * shade);
            }
        int Px(float east) => Mathf.RoundToInt((east + half) / metres);
        int Py(float north) => Mathf.RoundToInt((half - north) / metres);
        foreach (var circle in ValleyIsleDress.Circles)
            for (int k = 0; k < 1440; k++)
            {
                float a = k * Mathf.PI / 720f;
                pic.Dot(Px(circle.middle.x + Mathf.Cos(a) * circle.half.x), Py(circle.middle.y + Mathf.Sin(a) * circle.half.y), 1, 0.9f, 0.1f, 0.1f);
            }
        float v = ValleyIsleDress.ValleyHalf;
        for (float t = -v; t <= v; t += metres)
            foreach (float edge in new[] { -v, v })
            {
                pic.Set(Px(t), Py(edge), 1f, 1f, 1f);
                pic.Set(Px(edge), Py(t), 1f, 1f, 1f);
            }
        foreach (var p in laid.all)
        {
            pic.Dot(Px(p.at.x), Py(p.at.y), Mathf.Max(4, Mathf.RoundToInt(p.place.type.radius / metres)), 1f, 0.85f, 0.1f);
            pic.Number(Px(p.at.x) + 14, Py(p.at.y) - 14, p.of.circle + 1, 5);
        }
        return pic;
    }
}
