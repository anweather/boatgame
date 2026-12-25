// The home village's sleepers seen from inside their houses, with no Unity (453): `sleepers <out.png>` draws the four houses of docs/design/studies/village-by-night/asleep.png at two in the morning, and `sleepers drape` lays the two blankets over the sixteen bodies and writes them as the tables of `PersonThings`, and `sleepers profile` writes how high the bodies under a blanket are along their length and across it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class SleepersTool
{
    public const int Wide = 675, High = 465, Day = 3;

    public static string People
    {
        get
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
            return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People");
        }
    }

    public static PersonActing Acting()
    {
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(Path.Combine(People, "Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        return new PersonActing(moves);
    }

    public static void Triangles(KitRaster k, IReadOnlyList<Vector3> points, IReadOnlyList<Color32> colours, Func<Vector3, Vector3> at, int id)
    {
        for (int i = 0; i + 2 < points.Count; i += 3) k.Quad(at(points[i]), at(points[i + 1]), at(points[i + 2]), at(points[i + 2]), colours[i], id);
    }

    public static void Body(PersonShape shape, PersonPose pose, bool hat, List<Vector3> points, List<Color32> colours, Func<PersonPiece, bool> drawn = null)
    {
        var moved = (Vector3[])shape.points.Clone();
        shape.Moved(moved, PersonShape.Seated, PersonShape.SeatedShare(pose));
        var laid = shape.Laid(pose, moved);
        for (int f = 0; f < shape.Triangles; f++)
        {
            if (!hat && shape.parts[f] is PersonPiece.Hat or PersonPiece.Band || drawn != null && !drawn(shape.parts[f])) continue;
            for (int c = 0; c < 3; c++)
            {
                points.Add(laid[shape.corners[f * 3 + c]]);
                colours.Add(shape.colours[f]);
            }
        }
    }

    static float Over(HeldShape cloth, Vector3 p)
    {
        float most = float.NegativeInfinity;
        for (int t = 0; t < cloth.points.Count; t += 3)
        {
            Vector3 a = cloth.points[t], b = cloth.points[t + 1], c = cloth.points[t + 2];
            float all = (b.x - a.x) * (c.z - a.z) - (b.z - a.z) * (c.x - a.x);
            if (Mathf.Abs(all) < 1e-9f) continue;
            float u = ((p.x - a.x) * (c.z - a.z) - (p.z - a.z) * (c.x - a.x)) / all, v = ((b.x - a.x) * (p.z - a.z) - (b.z - a.z) * (p.x - a.x)) / all;
            if (u >= 0f && v >= 0f && u + v <= 1f) most = Mathf.Max(most, a.y + (b.y - a.y) * u + (c.y - a.y) * v);
        }
        return most;
    }

    static void Profile(PersonActing acting, Dictionary<string, PersonFrame> frames)
    {
        foreach (string said in new[] { "asleep on the back, lying", "asleep on the side, lying" })
        {
            var act = PersonActs.Of(said);
            var cloth = PersonThings.Of(PersonThings.BlanketOver(act));
            var rows = new SortedDictionary<int, (float left, float right, float high, float leftHigh, float rightHigh, int through, int of)>();
            foreach (string file in Directory.GetFiles(Path.Combine(People, "Whole"), "*.bytes"))
            {
                string who = Path.GetFileNameWithoutExtension(file);
                var pose = acting.Lay(new PersonPose(frames[who]), act, 1f, 0f);
                var points = new List<Vector3>();
                Body(new PersonShape(who, File.ReadAllBytes(file)), pose, false, points, new List<Color32>());
                foreach (var q in points)
                {
                    var p = q / frames[who].share;
                    if (p.z < PersonThings.BlanketFrom + 0.05f) continue;
                    int row = Mathf.RoundToInt(p.z * 10f);
                    if (!rows.TryGetValue(row, out var r)) (r.left, r.right) = (9f, -9f);
                    if (p.x < r.left) (r.left, r.leftHigh) = (p.x, p.y);
                    if (p.x > r.right) (r.right, r.rightHigh) = (p.x, p.y);
                    rows[row] = (r.left, r.right, Mathf.Max(r.high, p.y), r.leftHigh, r.rightHigh, r.through + (Over(cloth, p) < p.y ? 1 : 0), r.of + 1);
                }
            }
            Console.WriteLine(said + ": from the hips toward the feet; how far to each side and how high there; the highest; how many corners come through the blanket");
            foreach (var (row, r) in rows) Console.WriteLine($"{row * 0.1f,5:0.0}: {r.left,5:0.00} ({r.leftHigh:0.00}) to {r.right,5:0.00} ({r.rightHigh:0.00}), {r.high:0.00} high, {r.through} of {r.of}");
        }
    }

    const int DrapeRows = 12, DrapeAcross = 9, Turns = 600;
    const float Cell = 0.01f, Reach = 0.8f, FootTo = 1.3f, Clear = 0.012f, Hem = 0.012f, SagsAlong = 0.035f, SagsAcross = 0.03f;

    static Dictionary<(int x, int z), float> Highs(PersonActing acting, Dictionary<string, PersonFrame> frames, PersonAct act)
    {
        var high = new Dictionary<(int, int), float>();
        foreach (string file in Directory.GetFiles(Path.Combine(People, "Whole"), "*.bytes"))
        {
            string who = Path.GetFileNameWithoutExtension(file);
            var pose = acting.Lay(new PersonPose(frames[who]), act, 1f, 0f);
            var points = new List<Vector3>();
            Body(new PersonShape(who, File.ReadAllBytes(file)), pose, false, points, new List<Color32>());
            foreach (var q in points)
            {
                var p = q / frames[who].share;
                if (p.z < PersonThings.BlanketFrom - 0.03f || p.z > FootTo || Mathf.Abs(p.x) > Reach) continue;
                var cell = (Mathf.RoundToInt(p.x / Cell), Mathf.RoundToInt(p.z / Cell));
                if (!high.TryGetValue(cell, out float y) || y < p.y) high[cell] = p.y;
            }
        }
        return high;
    }

    static void Drape(PersonActing acting, Dictionary<string, PersonFrame> frames)
    {
        foreach (string said in new[] { "asleep on the back, lying", "asleep on the side, lying" })
        {
            var high = Highs(acting, frames, PersonActs.Of(said));
            float foot = high.Where(h => h.Value > 0.05f).Max(h => h.Key.z) * Cell;
            var z = new float[DrapeRows];
            for (int i = 0; i < DrapeRows; i++) z[i] = i == DrapeRows - 1 ? foot + 0.11f : Mathf.Lerp(PersonThings.BlanketFrom, foot + 0.02f, i / (DrapeRows - 2f));
            var x = new float[DrapeRows, DrapeAcross];
            var y = new float[DrapeRows, DrapeAcross];
            for (int i = 0; i < DrapeRows; i++)
            {
                var row = high.Where(h => Mathf.Abs(h.Key.z * Cell - Mathf.Min(z[i], foot)) < 0.08f && h.Value > 0.05f).Select(h => h.Key.x * Cell).ToList();
                float left = row.Min() - 0.02f, right = row.Max() + 0.02f;
                for (int j = 0; j < DrapeAcross; j++) (x[i, j], y[i, j]) = (j == 0 ? left - 0.09f : j == DrapeAcross - 1 ? right + 0.09f : Mathf.Lerp(left, right, (j - 1f) / (DrapeAcross - 3f)), Hem);
            }
            for (int turn = 0; turn < Turns; turn++)
            {
                float settles = turn < Turns * 0.9f ? 0.006f * (1f - turn / (Turns * 0.9f)) : 0f;
                for (int i = 0; i < DrapeRows - 1; i++)
                    for (int j = 1; j < DrapeAcross - 1; j++) y[i, j] = Mathf.Max(Hem, y[i, j] - settles);
                foreach (var h in high)
                {
                    float px = h.Key.x * Cell, pz = h.Key.z * Cell, wants = h.Value + Clear;
                    int i = Array.FindLastIndex(z, q => q <= pz);
                    if (i < 0 || i >= DrapeRows - 1) continue;
                    float v = (pz - z[i]) / (z[i + 1] - z[i]);
                    for (int j = 0; j < DrapeAcross - 1; j++)
                    {
                        float a = Mathf.Lerp(x[i, j], x[i + 1, j], v), b = Mathf.Lerp(x[i, j + 1], x[i + 1, j + 1], v);
                        if (px < a || px > b) continue;
                        float u = (px - a) / (b - a), short0 = wants - Mathf.Lerp(Mathf.Lerp(y[i, j], y[i, j + 1], u), Mathf.Lerp(y[i + 1, j], y[i + 1, j + 1], u), v);
                        if (short0 <= 0f) continue;
                        var corners = new (int r, int c, float w)[] { (i, j, (1f - u) * (1f - v)), (i, j + 1, u * (1f - v)), (i + 1, j, (1f - u) * v), (i + 1, j + 1, u * v) }.Where(q => q.c > 0 && q.c < DrapeAcross - 1 && q.r < DrapeRows - 1).ToList();
                        float all = corners.Sum(q => q.w * q.w);
                        if (all > 0.02f) foreach (var (r, c, w) in corners) y[r, c] += short0 * w / all;
                    }
                }
                for (int i = 0; i < DrapeRows - 1; i++)
                    for (int j = 1; j < DrapeAcross - 1; j++)
                    {
                        if (i > 0) y[i, j] = Mathf.Max(y[i, j], (y[i - 1, j] + y[i + 1, j]) * 0.5f - SagsAlong);
                        y[i, j] = Mathf.Max(y[i, j], (y[i, j - 1] + y[i, j + 1]) * 0.5f - SagsAcross);
                    }
            }
            Console.WriteLine(said);
            for (int i = 0; i < DrapeRows; i++) Console.WriteLine(FormattableString.Invariant($"        ({z[i]:0.00}f, {x[i, 1]:0.00}f, {x[i, DrapeAcross - 2]:0.00}f, new[] {{ {string.Join(", ", Enumerable.Range(1, DrapeAcross - 2).Select(j => y[i, j].ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + "f"))} }}),"));
        }
    }

    public static int Run(string[] args)
    {
        var frames = PersonFrame.Read(File.ReadAllText(Path.Combine(People, "bodies.txt")));
        var acting = Acting();
        foreach (var t in new[] { PersonThing.Blanket, PersonThing.BlanketOnTheSide }) Console.WriteLine($"{t}: {PersonThings.Of(t).Triangles} triangles");
        if (args.Length < 2 || args[1] == "profile")
        {
            Profile(acting, frames);
            return 0;
        }
        if (args[1] == "drape")
        {
            Drape(acting, frames);
            return 0;
        }
        HomeVillageLaid.Made = true;
        var rows = new PeopleRows(File.ReadAllText(Path.Combine(People, "people.txt")), File.ReadAllText(Path.Combine(People, "parts.txt")));
        var alive = HomeVillageAlive.Of(IslandPlan.MakeHome(1), rows, frames, Day, null);
        alive.NightLaid();
        var shapes = HomeVillageShapes.Of(alive.plan, null, false, false);
        var beds = HomeNights.Beds(alive.plan);
        var picked = beds.Where(b => b.hut >= 0).GroupBy(b => b.hut).OrderBy(g => g.Key == HomeVillageData.Kept ? 0 : g.Key == HomeVillageData.FisherPair ? 1 : 2).ThenByDescending(g => g.Count()).Take(4).ToList();
        var sheet = new Picture(Wide * 2, High * 2);
        var kept = new Dictionary<string, PersonShape>();
        for (int n = 0; n < picked.Count; n++)
        {
            var hut = alive.plan.huts[picked[n].Key];
            var middle = Vector3.zero;
            foreach (var b in picked[n]) middle += b.at / picked[n].Count();
            var over = new Vector3(hut.at.x, hut.floor + 1.55f, hut.at.y);
            var away = over - middle;
            away.y = 0f;
            var eye = over + (away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward) * 0.35f;
            var k = new KitRaster(Wide, High, 2);
            k.Look(eye, middle + Vector3.up * 0.2f, 58f);
            foreach (var mesh in new[] { shapes.homes, shapes.between, shapes.stops }) k.Draw(mesh, KitMesh.ColourOf, 1);
            foreach (var b in picked[n])
            {
                var p = alive.life.people[b.who];
                var now = alive.life.Now(p, alive.SecondsAt(2f));
                var pose = acting.Lay(new PersonPose(p.frame), now.act, now.actTime, now.seat);
                string model = p.row.model;
                if (!kept.TryGetValue(model, out var shape)) kept[model] = shape = new PersonShape(model, File.ReadAllBytes(Path.Combine(People, "Whole", model + ".bytes")));
                var points = new List<Vector3>();
                var colours = new List<Color32>();
                Body(shape, pose, false, points, colours);
                Triangles(k, points, colours, q => now.at + now.Turned * q, 2);
                var blanket = PersonThings.Of(PersonThings.BlanketOver(now.act));
                Triangles(k, blanket.points, blanket.colours, q => now.at + now.Turned * (q * p.frame.share), 3);
            }
            k.Into(sheet, n % 2 * Wide, n / 2 * High, 1, false);
        }
        sheet.Save(args[1]);
        return 0;
    }
}
