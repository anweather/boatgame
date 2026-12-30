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
            case "weigh":
                foreach (var g in new CastleTown(plan).Faces.Where(f => (f.seen & CastleSeen.Near) != 0 && (new UnityEngine.Vector2(f.a.x, f.a.z) - new UnityEngine.Vector2(150f, 0f)).magnitude < 80f).GroupBy(f => (f.stuff, f.seen, f.indoors)).OrderByDescending(g => g.Count()).Take(26)) Console.WriteLine($"{g.Key}: {g.Sum(f => f.triangle ? 1 : 2)}");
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
