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
                PagePacked.Write(new CastleTown(plan), args[1], PageMore.Of(plan));
                return 0;
            case "weigh":
                foreach (var g in new CastleTown(plan).Faces.Where(f => (f.seen & CastleSeen.Sky) != 0).GroupBy(f => (f.step, f.stuff)).OrderByDescending(g => g.Count())) Console.WriteLine($"{g.Key}: {g.Sum(f => f.triangle ? 1 : 2)}");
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
