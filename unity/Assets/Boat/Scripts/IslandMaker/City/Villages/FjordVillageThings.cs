using UnityEngine;

// What stands about the fjord village's houses (FjordVillage): each household's things and the shore's, laid where nothing else is.
public static partial class FjordVillage
{
    public static void Put(FjordVillagePlan plan, FjordClutterKind kind, float x, float z, string by)
    {
        var at = V(x, z);
        plan.clutter.Add(new FjordClutter(kind, at, 180f * SettlementSums.Hash(Mathf.RoundToInt(x * 4f), Mathf.RoundToInt(z * 4f), 707), by));
    }

    static readonly FjordClutterKind[] CottageThings = { FjordClutterKind.Woodpile, FjordClutterKind.WaterButt, FjordClutterKind.CreelStack, FjordClutterKind.NetHeap, FjordClutterKind.ChoppingBlock, FjordClutterKind.Barrel, FjordClutterKind.Bucket, FjordClutterKind.WashingLine, FjordClutterKind.OarStack, FjordClutterKind.StonePile, FjordClutterKind.Ladder, FjordClutterKind.Bench };

    static readonly FjordClutterKind[] HouseThings = { FjordClutterKind.Woodpile, FjordClutterKind.Bench, FjordClutterKind.WaterButt, FjordClutterKind.Cart, FjordClutterKind.WashingLine, FjordClutterKind.Barrel, FjordClutterKind.Ladder, FjordClutterKind.ChoppingBlock };

    public static bool Free(FjordVillagePlan plan, Vector2 p, float reach)
    {
        foreach (var b in plan.buildings)
            if (b.pad.Holds(p, reach)) return false;
        foreach (var l in plan.lanes)
            if (l.way != FjordWay.Path && ToLine(l.line, p) < l.width * 0.5f + reach) return false;
        foreach (var c in plan.clutter)
            if (Vector2.Distance(c.at, p) < 1.2f) return false;
        return true;
    }

    public static void Household(FjordVillagePlan plan, FjordBuilding b)
    {
        var things = b.use == FjordUse.House ? HouseThings : CottageThings;
        int key = Mathf.RoundToInt(b.pad.centre.x * 7f + b.pad.centre.y * 13f);
        int wanted = 2 + Mathf.RoundToInt(1.5f + 1.5f * SettlementSums.Hash(key, 0, 721));
        var outward = (b.door - b.pad.centre).normalized;
        var side = new Vector2(-outward.y, outward.x);
        float halfAlong = Mathf.Abs(Vector2.Dot(b.pad.Along * b.pad.size.x * 0.5f, side)) + Mathf.Abs(Vector2.Dot(b.pad.Across * b.pad.size.y * 0.5f, side));
        float halfOut = Mathf.Abs(Vector2.Dot(b.pad.Along * b.pad.size.x * 0.5f, outward)) + Mathf.Abs(Vector2.Dot(b.pad.Across * b.pad.size.y * 0.5f, outward));
        var spots = new[]
        {
            b.pad.centre + side * (halfAlong + 0.9f),
            b.pad.centre - side * (halfAlong + 0.9f),
            b.door + side * 1.6f + outward * 0.7f,
            b.door - side * 1.6f + outward * 0.7f,
            b.pad.centre - outward * (halfOut + 1.0f),
            b.pad.centre - outward * (halfOut + 1.0f) + side * (halfAlong * 0.6f),
            b.pad.centre + side * (halfAlong + 0.9f) - outward * (halfOut * 0.7f),
            b.pad.centre - side * (halfAlong + 0.9f) + outward * (halfOut * 0.7f),
        };
        int placed = 0;
        for (int k = 0; k < things.Length * 2 && placed < wanted; k++)
        {
            var kind = things[Mathf.Abs(Mathf.RoundToInt(997f * (SettlementSums.Hash(key, k, 722) + 1f))) % things.Length];
            var at = spots[Mathf.Abs(Mathf.RoundToInt(997f * (SettlementSums.Hash(key, k, 723) + 1f))) % spots.Length];
            bool had = false;
            foreach (var c in plan.clutter)
                if (c.by == b.name && c.kind == kind) had = true;
            if (had || !Free(plan, at, 0.4f)) continue;
            Put(plan, kind, at.x, at.y, b.name);
            placed++;
        }
    }

    static void Clutter(FjordVillagePlan plan)
    {
        foreach (var b in plan.buildings)
            if (b.use == FjordUse.Cottage || b.use == FjordUse.House) Household(plan, b);
        Put(plan, FjordClutterKind.UpturnedBoat, 440f, 544f, "the shore");
        Put(plan, FjordClutterKind.UpturnedBoat, 455f, 545.5f, "the boat stand");
        Put(plan, FjordClutterKind.UpturnedBoat, 462f, 544f, "the boat stand");
        Put(plan, FjordClutterKind.UpturnedBoat, 427f, 615f, "the bank");
        Put(plan, FjordClutterKind.UpturnedBoat, 424.5f, 577f, "the slipway");
        Put(plan, FjordClutterKind.UpturnedBoat, 423.5f, 584f, "the shed landing");
        Put(plan, FjordClutterKind.UpturnedBoat, 445f, 543.5f, "the shore");
        Put(plan, FjordClutterKind.NetHeap, 436f, 618f, "the bank meadow's wall");
        Put(plan, FjordClutterKind.NetHeap, 461.5f, 604f, "the byre field's wall");
        Put(plan, FjordClutterKind.CreelStack, 470.5f, 547.5f, "the boat stand");
        Put(plan, FjordClutterKind.CreelStack, 471.5f, 549f, "the boat stand");
        Put(plan, FjordClutterKind.Barrel, 480f, 551.5f, "the bank shed");
        Put(plan, FjordClutterKind.Trestle, 466.5f, 541.5f, "the boat stand");
        Put(plan, FjordClutterKind.OarStack, 474f, 542.5f, "the bank shed's hard");
        Put(plan, FjordClutterKind.CreelStack, 438f, 586f, "the long boat shed");
        Put(plan, FjordClutterKind.CreelStack, 437.5f, 597f, "the north boat shed");
        Put(plan, FjordClutterKind.CreelStack, 483f, 551.5f, "the bank shed");
        Put(plan, FjordClutterKind.NetHeap, 445f, 548f, "the west net rack");
        Put(plan, FjordClutterKind.NetHeap, 491f, 548.5f, "the east net rack");
        Put(plan, FjordClutterKind.OarStack, 437.5f, 574.5f, "the slip shed");
        Put(plan, FjordClutterKind.Trestle, 433f, 579.5f, "the slipway");
        Put(plan, FjordClutterKind.Trestle, 436f, 580f, "the slipway");
        Put(plan, FjordClutterKind.Anchor, 426f, 597f, "the shed landing");
        Put(plan, FjordClutterKind.Barrel, 437f, 551f, "the fish store");
        Put(plan, FjordClutterKind.Barrel, 437.5f, 552.5f, "the fish store");
        Put(plan, FjordClutterKind.Barrel, 438.5f, 551.5f, "the fish store");
        Put(plan, FjordClutterKind.Bucket, 486f, 543f, "the gut heap");
        Put(plan, FjordClutterKind.Cart, 486f, 596.5f, "the cow byre");
        Put(plan, FjordClutterKind.WashingLine, 463f, 577.5f, "the cottagers' yard");
        Put(plan, FjordClutterKind.WashingLine, 476f, 582.5f, "the cottagers' yard");
        Put(plan, FjordClutterKind.Bench, 470f, 558.5f, "the shore lane");
        Put(plan, FjordClutterKind.StonePile, 486f, 628f, "the south meadow");
        Put(plan, FjordClutterKind.StonePile, 492f, 657f, "the middle meadow");
        Put(plan, FjordClutterKind.Ladder, 449.3f, 592f, "the smokehouse");
    }
}
