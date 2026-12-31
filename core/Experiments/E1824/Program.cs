using System;
using System.IO;
using System.Linq;

// The castle town's own tool (#1824): lays the town from its recipe and tells it. dotnet run --project core/Experiments/E1824 -c Release -- plan <folder> writes the grey plan's numbers, which tools/castle-town/plan.py draws.
static class Program
{
    static int Main(string[] args)
    {
        if (args.Length < 2) return Fail("plan <folder>, or page <folder>");
        Directory.CreateDirectory(args[1]);
        var plan = new CastlePlan(CastleRecipe.Kept("castle"));
        switch (args[0])
        {
            case "plan":
                PlanTold.Write(plan, args[1]);
                Console.WriteLine($"{plan.plots.Count} buildings, {plan.Homes} homes: {string.Join(", ", plan.plots.GroupBy(p => p.use).Select(g => $"{g.Count()} {g.Key}"))}; {plan.plots.Count(p => p.passage != null)} over an alley");
                return 0;
            case "page":
                PagePacked.Write(new CastleTown(plan), args[1], PageMore.Of(plan), args.Length > 2 && args[2] == "quick");
                return 0;
            case "folk":
                var whole = new CastleTown(plan);
                var errands = new CastleErrands(plan, new CastleWalk(plan, whole.Faces, new UnityEngine.Vector2(478f, -22f)));
                byte[] kept = CastleKept.Write(errands.Whole(Console.WriteLine), errands.Beasts());
                File.WriteAllBytes(Path.Combine(args[1], CastleKept.File + ".bytes"), kept);
                Console.WriteLine($"{kept.Length / 1024} KB");
                return 0;
            case "light":
                var lit = new CastleTown(plan);
                new CastlePaving(plan, lit.mason).Lay();
                byte[] light = CastleLightKept.Write(plan.rooms, lit.Faces, (r, box) => Console.WriteLine($"{r.name}: {box.across} by {box.up} by {box.deep}"));
                File.WriteAllBytes(Path.Combine(args[1], CastleLightKept.File + ".bytes"), light);
                Console.WriteLine($"{light.Length / 1024} KB");
                return 0;
            case "weigh":
                foreach (var g in new CastleTown(plan).Faces.Where(f => (f.seen & CastleSeen.Near) != 0 && (new UnityEngine.Vector2(f.a.x, f.a.z) - new UnityEngine.Vector2(150f, 0f)).magnitude < 80f).GroupBy(f => (f.stuff, f.seen, f.indoors)).OrderByDescending(g => g.Count()).Take(26)) Console.WriteLine($"{g.Key}: {g.Sum(f => f.triangle ? 1 : 2)}");
                return 0;
            case "worked":
                foreach (var p in plan.plots.Where(p => p.use is CastlePlan.Use.Inn or CastlePlan.Use.Smithy or CastlePlan.Use.Bakery || p == CastleHomes.OpenedNoble(plan))) Console.WriteLine($"{p.use} at {p.at}, half {p.wide * 0.5f:F2} by {p.deep * 0.5f:F2}, facing {p.facing}, seed {p.seed}");
                return 0;
            case "over":
                var (ox, oz, oy) = (float.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture), float.Parse(args[3], System.Globalization.CultureInfo.InvariantCulture), float.Parse(args[4], System.Globalization.CultureInfo.InvariantCulture));
                foreach (var f in new CastleTown(plan).Faces.Where(f => f.solid && (f.seen & CastleWeight.Solid) != 0))
                {
                    UnityEngine.Vector3 low = UnityEngine.Vector3.Min(UnityEngine.Vector3.Min(f.a, f.b), UnityEngine.Vector3.Min(f.c, f.d)), high = UnityEngine.Vector3.Max(UnityEngine.Vector3.Max(f.a, f.b), UnityEngine.Vector3.Max(f.c, f.d));
                    if (low.x <= ox + 0.2f && high.x >= ox - 0.2f && low.z <= oz + 0.2f && high.z >= oz - 0.2f && low.y < oy + 1.9f && high.y > oy - 0.1f) Console.WriteLine($"{f.stuff} {f.seen} room {f.room} {low - new UnityEngine.Vector3(ox, oy, oz)} {high - new UnityEngine.Vector3(ox, oy, oz)}");
                }
                return 0;
            case "blocks":
                float bx = float.Parse(args[2], System.Globalization.CultureInfo.InvariantCulture), bz = float.Parse(args[3], System.Globalization.CultureInfo.InvariantCulture), by = plan.ground.High(new UnityEngine.Vector2(bx, bz));
                foreach (var f in new CastleTown(plan).Faces.Where(f => f.solid && UnityEngine.Mathf.Min(f.a.x, f.c.x) < bx + 0.9f && UnityEngine.Mathf.Max(f.a.x, f.c.x) > bx - 0.9f && UnityEngine.Mathf.Min(f.a.z, f.c.z) < bz + 0.9f && UnityEngine.Mathf.Max(f.a.z, f.c.z) > bz - 0.9f && UnityEngine.Mathf.Max(f.a.y, f.c.y) > by - 0.3f && UnityEngine.Mathf.Min(f.a.y, f.c.y) < by + 2.2f)) Console.WriteLine($"{f.stuff} {f.seen} {f.a} {f.c} over {by:F1}");
                return 0;
            default:
                return Fail($"no {args[0]}");
        }
    }

    static int Fail(string why)
    {
        Console.Error.WriteLine(why);
        return 1;
    }
}
