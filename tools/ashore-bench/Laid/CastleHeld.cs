// What the castle town keeps in plain memory (582), step by step as the game makes it: its plan, its faces, the pieces it is cut into, and what is left once the town's own faces are let go and all is hung. `castle-held`.
using System;
using System.Linq;

public static class CastleHeld
{
    static double was;

    static void Mb(string what)
    {
        GC.Collect(2, GCCollectionMode.Forced, true, true);
        GC.WaitForPendingFinalizers();
        double now = GC.GetTotalMemory(true) / 1048576.0;
        Console.WriteLine($"{what}: {now:0} MB ({now - was:+0;-0;0})");
        was = now;
    }

    static CastleTown Town(CastlePlan plan)
    {
        var town = new CastleTown(plan);
        new CastlePaving(plan, town.mason).Lay();
        return town;
    }

    static CastlePieces Cut(CastlePlan plan)
    {
        var town = Town(plan);
        Mb($"the town's {town.Faces.Count} faces");
        var pieces = new CastlePieces(town.Faces, plan, true);
        Mb("cut into pieces");
        return pieces;
    }

    public static int Said()
    {
        Mb("before");
        var plan = new CastlePlan(CastleRecipe.Kept("castle"));
        Mb("the plan");
        var pieces = Cut(plan);
        Mb("the town's own faces let go");
        Console.WriteLine($"of it the faces as they are kept {pieces.Kept / 1048576} MB");
        GC.KeepAlive(pieces);
        pieces = null;
        Mb("the pieces let go too");
        GC.KeepAlive(plan);
        return 0;
    }
}
