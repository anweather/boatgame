using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// Writes a castle town's plan as numbers for the page and the pictures (#1824): plan.json, and the heights before and after as raw floats.
static class PlanTold
{
    static float[] Pair(Vector2 p) => new[] { p.x, p.y };
    static float[][] Pairs(Vector2[] line) => line.Select(Pair).ToArray();

    public static void Write(CastlePlan plan, string folder)
    {
        using (var to = new BinaryWriter(File.Create(Path.Combine(folder, "before.f32"))))
            for (int j = 0; j < CastleLand.Wide; j++)
                for (int i = 0; i < CastleLand.Wide; i++) to.Write(plan.land.High(new Vector2(CastleLand.Low + i * CastleLand.Cell, CastleLand.Low + j * CastleLand.Cell)));
        using (var to = new BinaryWriter(File.Create(Path.Combine(folder, "after.f32"))))
            for (int j = 0; j < CastleGround.Deep; j++)
                for (int i = 0; i < CastleGround.Wide; i++) to.Write(plan.ground.At(i, j));
        File.WriteAllText(Path.Combine(folder, "plan.json"), JsonSerializer.Serialize(Told(plan)));
    }

    public static object Told(CastlePlan plan) => new
    {
        plan.recipe.name,
        plan.recipe.line,
        townWall = Pairs(plan.townWall.points),
        holdWall = Pairs(plan.holdWall.points),
        stream = Pairs(plan.land.stream.points),
        middle = Pair(plan.middle),
        hold = plan.recipe.castle.ground,
        docks = new { wall = plan.recipe.docks.wall, plan.recipe.docks.south, plan.recipe.docks.basin, plan.recipe.docks.watergate, plan.recipe.docks.quay },
        gates = plan.gates.Select(g => new { g.name, g.why, at = Pair(g.at), outward = Pair(g.outward), g.wet, g.level }),
        ways = plan.ways.Select(w => new { w.name, w.why, w.half, w.main, w.alley, line = Pairs(w.line.points), high = w.line.points.Select(p => plan.ground.High(p)) }),
        squares = plan.squares.Select(s => new { s.name, s.level, ring = Pairs(s.ring) }),
        plots = plan.plots.Select(p => new { use = p.use.ToString(), at = Pair(p.at), facing = Pair(p.facing), p.wide, p.deep, p.floor, p.homes, p.passage }),
        parts = plan.recipe.parts.Select(p => new { p.name, p.at, p.wide, p.paint, p.why }),
        homes = plan.Homes,
    };
}
