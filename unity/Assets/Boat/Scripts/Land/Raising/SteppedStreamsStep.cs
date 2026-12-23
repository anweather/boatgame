using System.Collections.Generic;
using UnityEngine;

// What stands by a stream whose bed falls in steps (experiment #1151, SteppedStreams), once all else is laid: a few stones across each drop's lip, as a real step is made of its stones (the path kit's, larger), and what was already there set down again: a stone in the stream keeps as much of itself out of the water as it had (one the water would fall over moves up to that drop's lip), a rock, a palm or a plant on a bank that was dug away goes down with the ground, and a palm in the water is left out. With the switch off it is not one of the raising steps at all.
public sealed class SteppedStreamsStep : RaisingStep
{
    public const int MostAtALip = 7;
    public const float SmallestStone = 0.22f, LargestStone = 0.55f, StoneRoom = 0.5f, StandsOut = 0.6f;
    const int Salt = 11510;

    public override bool Taken => SteppedStreams.On;
    public override int MakeOrder => 61;

    public override void Make(RaisedIsland island)
    {
        if (!SteppedStreams.On || island.fine == null || SteppedStreams.Of(island.plan).Count == 0) return;
        AtTheLips(island);
        Rocks(island);
        var palms = island.Of<PalmsStep.Made>().palms;
        palms?.RemoveAll(p => SteppedStreams.WaterAt(island.plan, island.plan.centre + p.Foot, true) != null);
        for (int k = 0; k < (palms?.Count ?? 0); k++)
        {
            var p = palms[k];
            p.at.y -= Dug(island, p.Foot);
            palms[k] = p;
        }
        var plants = island.Of<PlantsStep.Made>();
        for (int k = 0; k < (plants.inland?.Count ?? 0); k++)
        {
            var p = plants.inland[k];
            p.at.y -= Dug(island, p.Local);
            plants.inland[k] = p;
        }
        for (int k = 0; k < (plants.flora?.Count ?? 0); k++)
        {
            var p = plants.flora[k];
            p.at.y -= Dug(island, p.Local);
            plants.flora[k] = p;
        }
    }

    public static float Dug(RaisedIsland island, Vector2 local)
    {
        float grid = WaterfallStep.Drawn(island, island.plan.centre + local);
        return Mathf.Max(0f, grid - SteppedStreams.Drawn(island.fine, local, grid));
    }

    static void AtTheLips(RaisedIsland island)
    {
        var stones = new PathStones();
        int laid = 0, seed = island.plan.seed * 31 + Salt;
        foreach (var stream in SteppedStreams.Of(island.plan))
            foreach (var drop in stream.drops)
            {
                var at = stream.At(drop.lip) - island.plan.centre;
                var side = stream.Side(drop.lip);
                var down = new Vector2(side.y, -side.x);
                side += down * drop.slant;
                float q = -SteppedStream.LipHalf - 0.3f;
                for (int k = 0; k < MostAtALip && q < SteppedStream.LipHalf + 0.4f; k++, laid++)
                {
                    float size = Mathf.Lerp(SmallestStone, LargestStone, Seeded.Unit(seed, laid, 1));
                    var xz = at + side * q + down * Mathf.Lerp(-0.25f, 0.2f, Seeded.Unit(seed, laid, 2));
                    float stands = size * Mathf.Lerp(-0.2f, StandsOut, Seeded.Unit(seed, laid, 3));
                    stones.Bedded(new Vector3(xz.x, drop.lipLevel - size * 0.35f + stands, xz.y), size, seed, laid);
                    q += size + StoneRoom * Mathf.Lerp(0.3f, 1.6f, Seeded.Unit(seed, laid, 4));
                }
            }
        if (stones.verts.Count == 0) return;
        var g = island.Of<PathStonesStep.Made>();
        g.pieces ??= new List<PathStonesStep.Piece>();
        g.pieces.AddRange(PathStonesStep.Cut(stones, PathStonesStep.MostCornersAFrame));
    }

    static void Rocks(RaisedIsland island)
    {
        var g = island.Of<RocksStep.Made>();
        if (g.rocks == null || g.rocks.verts == null) return;
        bool any = false;
        int far = 0;
        for (int k = 0; k < g.rocks.rocks.Count; k++)
        {
            var r = g.rocks.rocks[k];
            var by = Settles(island, r);
            if (by != Vector3.zero)
            {
                any = true;
                r.at += by;
                g.rocks.rocks[k] = r;
                for (int v = r.first; v < r.first + r.count; v++) g.rocks.verts[v] += by;
                if (r.size.x >= IslandRocks.FarFrom)
                    for (int v = far; v < far + r.count; v++) g.rocks.farVerts[v] += by;
            }
            if (r.size.x >= IslandRocks.FarFrom) far += r.count;
        }
        if (any && g.rocks.tris != null) g.cut = RocksStep.CutOf(g.rocks);
    }

    static Vector3 Settles(RaisedIsland island, IslandRocks.Rock r)
    {
        var at = new Vector2(r.at.x, r.at.z);
        if (SteppedStreams.WaterAt(island.plan, island.plan.centre + at, false) is { } stream) return stream.Settles(island.plan.centre + at, xz => WaterfallStep.Drawn(island, xz));
        float down = Dug(island, at), reach = 0.35f * Mathf.Max(r.size.x, r.size.z);
        for (int c = 0; c < 4; c++) down = Mathf.Max(down, Dug(island, at + new Vector2(c == 0 ? reach : c == 1 ? -reach : 0f, c == 2 ? reach : c == 3 ? -reach : 0f)));
        return new Vector3(0f, -down, 0f);
    }
}
