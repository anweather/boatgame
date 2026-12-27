using UnityEngine;

// The people's town told of the squares lived in (#1790): the plan's own stalls, seats and wells there give way to the squares' counters, benches and fountains, the things a body goes round are in its way, and the squares call for whom they want (SquareCalls). Done once on the crowd's worker, before the crowd is made.
public static class SquaresTold
{
    public const float CounterIn = 0.45f, TreeSeatOut = 1.15f, TreeRound = 1f;

    public static void To(TalkTown town, SquaresKnown squares)
    {
        var g = town.ground;
        if (g == null || squares == null) return;
        g.stalls.RemoveAll(s => squares.Holds("stall", s.at));
        g.benches.RemoveAll(s => squares.Holds("bench", s.at));
        g.wells.RemoveAll(s => squares.Holds("well-head", s.at));
        town.spots.RemoveAll(s => s.kind == TalkSpotKind.Well && squares.Holds("well-head", s.at));
        SquareCalls.Of(squares, town);
        foreach (var q in squares.squares)
            foreach (var t in q.things) Thing(town, t, q.site.use == SquareUse.Market);
        foreach (var (kind, on) in squares.inTheWay) g.things.Add(new TalkBox { at = on.mid, front = on.front, width = on.wide, depth = on.deep, what = kind });
    }

    static void Thing(TalkTown town, in SquareThing t, bool market)
    {
        var g = town.ground;
        var on = t.on;
        switch (t.kind)
        {
            case SquareKind.ClothStall when market && !t.shut:
                g.stalls.Add(new TalkThing { at = on.mid + on.front * CounterIn, facing = on.front, what = t.kind });
                break;
            case SquareKind.WallBench:
                g.benches.Add(new TalkThing { at = on.mid, facing = on.front, what = t.kind });
                break;
            case SquareKind.Table:
                foreach (float side in new[] { 1f, -1f }) g.benches.Add(new TalkThing { at = on.mid + on.front * (side * SquareLaying.SitsOut), facing = -on.front * side, what = t.kind });
                break;
            case SquareKind.TreeBench:
                foreach (var way in new[] { on.front, -on.front, on.Side, -on.Side }) g.benches.Add(new TalkThing { at = on.mid + way * TreeSeatOut, facing = way, what = t.kind });
                g.things.Add(new TalkBox { at = on.mid, front = on.front, width = TreeRound, depth = TreeRound, what = t.kind });
                break;
            case SquareKind.Fountain:
            case SquareKind.WallFountain:
                var by = SquareCalls.AtTheWater(t, 0f);
                town.spots.Add(new TalkSpot { kind = TalkSpotKind.Well, zone = TalkZone.Market, name = "the well", at = by });
                g.wells.Add(new TalkThing { at = by, facing = (on.mid - by).normalized });
                break;
        }
    }
}
