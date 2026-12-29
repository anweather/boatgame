// What the valley isle's river adds to the wait until the isle stands (#1756): `ashorelaid.dll river-wait`: its ground read and dressed and every raising step made, without the river and with it, twice each, the slower steps by name; and the triangles it brings.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

public static class RiverWait
{
    public static void Say()
    {
        UnderfootLook.On = true;
        CutLeaves.On = true;
        for (int round = 0; round < 2; round++)
            foreach (bool river in new[] { false, true })
            {
                var clock = Stopwatch.StartNew();
                var world = new IslandWorld();
                ValleyIsleDress.HandIn(world, "unity/Assets/StreamingAssets/ValleyIsle", river);
                double read = clock.Elapsed.TotalSeconds;
                var island = new RaisedIsland(world.Valley(1), 1);
                var steps = new List<(string name, double seconds)>();
                foreach (var step in RaisingStep.ByMake)
                {
                    double from = clock.Elapsed.TotalSeconds;
                    step.Make(island);
                    steps.Add((step.GetType().Name, clock.Elapsed.TotalSeconds - from));
                }
                Console.WriteLine(FormattableString.Invariant($"{(river ? "with the river" : "without")}: {clock.Elapsed.TotalSeconds:0.00} s in all, {read:0.00} read and dressed; {string.Join(", ", steps.OrderByDescending(s => s.seconds).Take(7).Select(s => $"{s.name} {s.seconds:0.00}"))}"));
                if (!river || round == 0) continue;
                var g = island.Of<RiverRaisingStep.Made>();
                Console.WriteLine($"the bed and banks {island.Of<GroundStep.Made>().skin.tris.Length / 3} triangles; the water {g.river.water.pieces.Sum(p => p.tris.Count) / 3} in {g.river.water.pieces.Count} pieces; stones, wood and rock {string.Join(", ", g.river.laid.Select(l => l.Sum(p => p.tris.Count) / 3))} at the three finenesses; {g.river.grown.Count} plants");
            }
    }
}
