// The home island's cave in pictures (#211): cave <folder> [seed] lays it by the pool under the falls and draws cave-plan.png (its floor plan on the hillshade), cave-section.png (a cut along the way in, a body standing every 4 m), three views inside by a torch and one of its door by day, all on cave-sheet.png, and prints its rock over it, its walk, its mesh and its cost.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class CaveTool
{
    public const float PlanPixel = 0.05f, PlanHalf = 21f, CutPixel = 0.05f, CutBelow = 3f, CutAbove = 27f;
    public const int ViewWide = 840, ViewHigh = 520, StripHigh = 230, Gap = 10;

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "cave";
        int seed = args.Length > 2 ? int.Parse(args[2]) : GrownHome.Shaped;
        Directory.CreateDirectory(folder);
        var island = IslandPlan.MakeGrownHome(1);
        HomeCave cave = null;
        CaveMesh fine = null;
        double planMs = double.MaxValue, meshMs = double.MaxValue;
        for (int k = 0; k < 5; k++)
        {
            var timer = Stopwatch.StartNew();
            cave = HomeCave.Of(island, CaveNumbers.Home, seed);
            planMs = Math.Min(planMs, timer.Elapsed.TotalMilliseconds);
            if (cave == null)
            {
                Console.WriteLine($"seed {seed}: refused, no plan keeps {CavePlan.RockOver} m of rock over it");
                return 1;
            }
            timer.Restart();
            fine = CaveMesh.Of(cave.plan, 0.5f);
            meshMs = Math.Min(meshMs, timer.Elapsed.TotalMilliseconds);
        }
        var plan = cave.plan;
        var walk = new CaveWalk(plan);
        var from = cave.door.at - cave.pool;
        Console.WriteLine($"seed {seed}: the door {new Vector2(from.x, from.z).magnitude:0.0} m from the pool's middle and {from.y:0.0} m over its water, {plan.numbers.doorWide} by {plan.numbers.doorHigh} m; laid at try {plan.tries}, {plan.deeper} m deeper than asked; {plan.leastOver:0.00} m of rock at the least");
        foreach (var room in plan.chambers) Console.WriteLine($"  a chamber {room.length:0.0} by {room.width:0.0} m, {room.height:0.0} m high, its floor {room.middle.y - cave.door.at.y:0.0} m over the door's; walked into: {walk.Reaches(room.middle, 0.5f)}");
        Console.WriteLine($"  walked: {walk.reached.Count} places, {walk.trapped.Count} with no way back");
        Console.WriteLine($"  mesh: {fine.Triangles} triangles at 0.5 m, {CaveMesh.Of(plan, 1f).Triangles} at 1 m; planned in {planMs:0} ms, meshed in {meshMs:0} ms, one thread");
        foreach (var thing in plan.things) Console.WriteLine($"  {thing.kind} at {thing.at}, {thing.size:0.00} m");

        var way = WayIn(plan);
        var floor = FloorPlan(cave, way);
        var section = Section(cave, way);
        floor.Save(Path.Combine(folder, "cave-plan.png"));
        section.Save(Path.Combine(folder, "cave-section.png"));
        var outer = plan.chambers[0];
        var inner = plan.Innermost;
        var narrow = plan.passages[^1];
        var entry = plan.passages[0];
        var picture = new CavePicture(cave);
        Vector3 Eye(Vector3 at) => plan.field.Floor(new Vector2(at.x, at.z), plan.field.FloorPlanned(new Vector2(at.x, at.z)) + 1f) + Vector3.up * 1.6f;
        var inside = Eye(cave.door.at + Up(cave.door.inward) * 1.5f);
        var views = new[]
        {
            picture.Torch(inside, Eye(entry.line[^1]) + Vector3.down * 0.3f, ViewWide, ViewHigh),
            picture.Torch(Eye(outer.middle - Up(outer.along) * 1.6f), Eye(narrow.line[0]) + Vector3.down * 0.3f, ViewWide, ViewHigh),
            picture.Torch(Eye(inner.middle - Up(inner.along) * 2.3f - Up(plan.shelf.along) * 1.1f), Eye(inner.middle + Up(inner.along) * 1.2f + Up(plan.shelf.along) * 0.6f) + Vector3.down * 0.7f, ViewWide, ViewHigh),
            picture.Day(Outside(cave), cave.door.at + Vector3.up * 1.6f, ViewWide, ViewHigh),
        };
        var hands = plan.things.Where(t => t.kind <= CaveThingKind.RightHand).Select(t => t.at).ToList();
        var among = hands.Aggregate(Vector3.zero, (sum, at) => sum + at) / hands.Count;
        var close = picture.Torch(among - Up(inner.along) * 1.7f + Vector3.up * 0.1f, among, ViewWide, StripHigh);
        close.Save(Path.Combine(folder, "cave-view-hands.png"));
        var names = new[] { "cave-view-way-in.png", "cave-view-outer.png", "cave-view-inner.png", "cave-view-door.png" };
        for (int k = 0; k < views.Length; k++) views[k].Save(Path.Combine(folder, names[k]));

        int wide = ViewWide * 2 + Gap, top = Math.Max(floor.height, section.height);
        var sheet = new Picture(wide, top + (ViewHigh + Gap) * 2);
        Array.Fill(sheet.rgb, (byte)255);
        Paste(sheet, floor, 0, 0);
        Paste(sheet, section, floor.width + Gap, 0);
        Paste(sheet, close, floor.width + Gap, section.height + Gap);
        for (int k = 0; k < views.Length; k++) Paste(sheet, views[k], (k % 2) * (ViewWide + Gap), top + Gap + (k / 2) * (ViewHigh + Gap));
        sheet.Save(Path.Combine(folder, "cave-sheet.png"));
        return 0;
    }

    static Vector3 Up(Vector2 way) => new(way.x, 0f, way.y);

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static Vector3 Outside(HomeCave cave)
    {
        var at = cave.door.World(new Vector2(3f, -9f));
        return new Vector3(at.x, Mathf.Max(cave.Drawn(at) + 1.7f, cave.door.at.y + 1.2f), at.y);
    }

    static List<Vector2> WayIn(CavePlan plan)
    {
        var way = new List<Vector2> { plan.door.World(new Vector2(0f, -4f)), Flat(plan.door.at) };
        for (int k = 0; k < plan.passages.Count; k++)
        {
            for (int i = k == 0 ? 2 : 0; i < plan.passages[k].line.Count; i++) way.Add(Flat(plan.passages[k].line[i]));
            way.Add(Flat(plan.chambers[k].middle));
        }
        var last = plan.Innermost;
        way.Add(Flat(last.middle) + last.along * (last.length * 0.5f + 2f));
        return way;
    }

    static Picture FloorPlan(HomeCave cave, List<Vector2> way)
    {
        var plan = cave.plan;
        int size = (int)(PlanHalf * 2f / PlanPixel);
        var corner = (Flat(plan.field.low) + Flat(plan.field.high)) * 0.5f - Vector2.one * PlanHalf;
        var heights = new float[size * size];
        for (int j = 0; j < size; j++)
            for (int i = 0; i < size; i++) heights[j * size + i] = cave.Drawn(corner + new Vector2(i, j) * PlanPixel);
        var picture = new Picture(size, size);
        var light = new Vector3(0.45f, 0.8f, -0.4f).normalized;
        Parallel.For(0, size, j =>
        {
            for (int i = 0; i < size; i++)
            {
                var xz = corner + new Vector2(i, j) * PlanPixel;
                int k = j * size + i, x1 = Math.Min(i + 4, size - 1), y1 = Math.Min(j + 4, size - 1);
                float gx = (heights[j * size + x1] - heights[k]) / (4f * PlanPixel), gz = (heights[y1 * size + i] - heights[k]) / (4f * PlanPixel);
                float lit = Mathf.Max(0f, Vector3.Dot(new Vector3(-gx, 1f, -gz).normalized, light)) * 0.7f + 0.3f;
                (float r, float g, float b) c = (0.62f * lit, 0.72f * lit, 0.5f * lit);
                if (i > 0 && j > 0 && ((int)(heights[k] / 5f) != (int)(heights[k - 1] / 5f) || (int)(heights[k] / 5f) != (int)(heights[k - size] / 5f))) c = (0.3f, 0.33f, 0.25f);
                if ((xz - Flat(cave.pool)).magnitude < FallsShape.GrownPool || GrownHome.Nearest(cave.island.Grown.falls, xz + cave.island.centre, out _) < GrownHome.StreamHalf) c = (0.35f, 0.55f, 0.75f);
                float floor = plan.field.FloorPlanned(xz);
                bool within = plan.door.Local(xz).y >= 0f;
                float low = plan.field.Distance(new Vector3(xz.x, floor + 0.3f, xz.y)), waist = plan.field.Distance(new Vector3(xz.x, floor + 1f, xz.y)), shelf = plan.field.Distance(new Vector3(xz.x, plan.shelf.middle.y, xz.y));
                if (within && shelf > 0f && floor > plan.Innermost.middle.y - 0.05f) c = (0.75f, 0.6f, 0.45f);
                if (within && waist > 0f)
                {
                    float up = Mathf.Clamp01((floor - cave.door.at.y) / 0.7f);
                    c = (0.8f + 0.18f * up, 0.7f + 0.2f * up, 0.45f + 0.2f * up);
                    if (low <= 0f) c = (0.5f, 0.45f, 0.4f);
                }
                if (within && Mathf.Abs(waist) < 0.05f) c = (0.12f, 0.1f, 0.08f);
                picture.Set(i, size - 1 - j, c.r, c.g, c.b);
            }
        });
        (int x, int y) At(Vector2 xz) => ((int)((xz.x - corner.x) / PlanPixel), size - 1 - (int)((xz.y - corner.y) / PlanPixel));
        for (int k = 1; k < way.Count; k++)
            for (float d = 0f; d < 1f; d += 0.35f / (way[k] - way[k - 1]).magnitude)
            {
                var (x, y) = At(Vector2.Lerp(way[k - 1], way[k], d));
                picture.Dot(x, y, 1, 0.85f, 0.15f, 0.1f);
            }
        foreach (var thing in plan.things)
        {
            var (x, y) = At(Flat(thing.at));
            bool hand = thing.kind is CaveThingKind.LeftHand or CaveThingKind.RightHand;
            if (thing.kind == CaveThingKind.Hearth) picture.Dot(x, y, 8, 0.1f, 0.1f, 0.1f);
            else picture.Dot(x, y, 3, hand ? 0.8f : 0.2f, hand ? 0.2f : 0.25f, hand ? 0.1f : 0.7f);
        }
        Bar(picture, 20, size - 24, (int)(10f / PlanPixel), 10);
        return picture;
    }

    static Picture Section(HomeCave cave, List<Vector2> way)
    {
        var plan = cave.plan;
        var marks = new List<float> { 0f };
        for (int k = 1; k < way.Count; k++) marks.Add(marks[^1] + (way[k] - way[k - 1]).magnitude);
        Vector2 At(float s)
        {
            int k = 1;
            while (k < way.Count - 1 && marks[k] < s) k++;
            return Vector2.Lerp(way[k - 1], way[k], Mathf.InverseLerp(marks[k - 1], marks[k], s));
        }
        int width = (int)(marks[^1] / CutPixel), height = (int)((CutBelow + CutAbove) / CutPixel);
        float low = cave.door.at.y - CutBelow;
        var tops = new float[width];
        for (int x = 0; x < width; x++) tops[x] = cave.Drawn(At(x * CutPixel));
        var picture = new Picture(width, height);
        Parallel.For(0, width, x =>
        {
            var xz = At(x * CutPixel);
            bool within = plan.door.Local(xz).y >= 0f;
            for (int y = 0; y < height; y++)
            {
                float level = low + (height - 1 - y) * CutPixel;
                bool hollow = within && plan.field.Distance(new Vector3(xz.x, level, xz.y)) > 0f;
                (float r, float g, float b) c = level > tops[x] ? (0.88f, 0.93f, 1f) : (0.55f, 0.5f, 0.45f);
                if (level <= tops[x] && level > tops[x] - 0.3f) c = (0.4f, 0.55f, 0.3f);
                if (hollow && level <= tops[x]) c = (0.16f, 0.13f, 0.12f);
                picture.Set(x, y, c.r, c.g, c.b);
            }
        });
        int Row(float level) => height - 1 - (int)((level - low) / CutPixel);
        for (float s = marks[1] + 1.5f; s < marks[^1] - 2.5f; s += 4f)
        {
            var xz = At(s);
            float floor = plan.field.Floor(xz, plan.field.FloorPlanned(xz) + 1f).y;
            for (float up = 0f; up < 1.8f; up += CutPixel)
                for (float a = -0.25f; a < 0.25f; a += CutPixel) picture.Set((int)((s + a) / CutPixel), Row(floor + up), 0.95f, 0.65f, 0.25f);
        }
        Bar(picture, 20, 40, (int)(10f / CutPixel), 10);
        return picture;
    }

    static void Bar(Picture picture, int x, int y, int length, int metres)
    {
        for (int i = 0; i < length; i++)
            for (int j = 0; j < 5; j++) picture.Set(x + i, y + j, 0f, 0f, 0f);
        for (int i = -2; i < 22; i++)
            for (int j = -2; j < 18; j++) picture.Set(x + i, y - 20 + j, 0f, 0f, 0f);
        picture.Number(x, y - 20, metres, 3);
    }

    static void Paste(Picture sheet, Picture from, int x, int y)
    {
        for (int j = 0; j < from.height; j++)
        {
            if (y + j >= sheet.height) break;
            int wide = Math.Min(from.width, sheet.width - x);
            if (wide > 0) Array.Copy(from.rgb, j * from.width * 3, sheet.rgb, ((y + j) * sheet.width + x) * 3, wide * 3);
        }
    }
}
