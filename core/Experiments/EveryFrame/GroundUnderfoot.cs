// The ground's height, which nearly everything asks: through the islands that stand (Islands.HeightAt), at home, on the waking island and out at sea, whole and in broken rock.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class GroundUnderfoot
{
    sealed class Raised { public IslandPlan plan; }

    static string Walls()
    {
        for (var d = new DirectoryInfo(System.AppContext.BaseDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    public static void Time(Timed timed)
    {
        const int Seed = 1;
        var plans = new List<IslandPlan>();
        var home = IslandPlan.Home(Seed);
        IslandPlan.Near(Seed, home.centre, 3000f, plans);
        var built = new Dictionary<int, Raised>();
        foreach (var p in plans) built[built.Count] = new Raised { plan = p };
        System.Console.WriteLine($"islands standing: {string.Join(", ", plans.Select(p => $"({p.centre.x:0}, {p.centre.y:0}) half {p.half:0}"))}");
        float At(Vector2 xz) => IslandPlan.GroundUnder(built.Values, b => b.plan, xz)?.plan.Standing(xz) ?? -100f;
        var wreck = IslandPlan.Wreck(Seed);
        Vector2 Round(Vector2 c, float r, int i) => c + new Vector2(Mathf.Sin(i * 0.7f), Mathf.Cos(i * 0.7f)) * (r * (0.3f + 0.07f * (i % 10)));
        timed.Row("ground at home, whole", 1, i => Timed.Kept = At(Round(home.centre, 300f, i)));
        timed.Row("ground on the waking island", 1, i => Timed.Kept = At(Round(wreck.centre, 40f, i)));
        timed.Row("ground out at sea (none)", 1, i => Timed.Kept = At(Round(home.centre + new Vector2(20000f, 0f), 40f, i)));
        var isle = new BrokenCliffsIsle("1:home");
        var rock = new IslandCliffs(new BrokenCliffs(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(Walls(), isle.Rock), isle.kept));
        timed.Row("ground at home in broken rock, everywhere", 1, i => { var p = Round(default, 300f, i); Timed.Kept = rock.StandsAt(p.x, p.y); });
        var holes = new List<Vector2>();
        for (float x = -isle.half; x < isle.half; x += 7f)
            for (float z = -isle.half; z < isle.half; z += 7f)
                if (rock.InHole(x, z)) holes.Add(new Vector2(x, z));
        timed.Row($"ground at home on a broken cliff ({holes.Count} spots)", 1, i => { var p = holes[i % holes.Count]; Timed.Kept = rock.StandsAt(p.x, p.y); });
    }
}
