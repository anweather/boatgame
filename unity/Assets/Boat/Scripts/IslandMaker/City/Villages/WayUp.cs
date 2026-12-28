using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The way up to the city above the clouds: the harbour's nine houses at its foot with the lanes between them, the whole way as the maps and tests walk it, and what runs or hangs along it as plain lines (the stream, the water that comes down the wall, the kites far above). Everything is set by hand; no seed.
public static class WayUp
{
    public const string Key = "the-way-up", Main = "the way up";

    static readonly Vector2 South = new(0f, -1f);

    static readonly (string kit, string name, float x, float z, float wide, float deep, float floor, float eaves, bool chimney, Standing standing)[] Homes =
    {
        (PeakHangingKit.LiftHouse, "the basket keeper's house", 112.4f, 59.4f, 5.4f, 4.8f, 1.92f, 2.35f, true, Standing.High),
        (PeakHangingKit.LedgeHouse, "the slate boat's house", 104.8f, 59.4f, 5.4f, 4.7f, 1.92f, 2.3f, true, Standing.Middle),
        (PeakHangingKit.Inn, "the inn under the wall", 74.8f, 59.5f, 7.4f, 5.2f, 1.92f, 2.5f, true, Standing.Middle),
        (PeakHangingKit.LedgeHouse, "the eel smoker's house", 63.6f, 59.4f, 5.2f, 4.6f, 1.92f, 2.2f, true, Standing.Middle),
        (PeakHangingKit.LedgeHouse, "the fern cutter's house", 71f, 68.8f, 5f, 4.4f, 5.52f, 2.2f, true, Standing.Middle),
        (PeakHangingKit.LedgeHouse, "the old pilot's house", 79.4f, 68.9f, 5.2f, 4.4f, 5.52f, 2.25f, false, Standing.High),
        (PeakHangingKit.LedgeHouse, "the salt carrier's house", 99.6f, 68.9f, 5.4f, 4.5f, 5.52f, 2.3f, true, Standing.Middle),
        (PeakHangingKit.LedgeHouse, "the net washer's house", 107.6f, 68.8f, 5f, 4.4f, 5.52f, 2.2f, false, Standing.Middle),
        (PeakHangingKit.LedgeHouse, "the stick lender's house", 76.6f, 80.2f, 5.2f, 4.4f, 9.82f, 2.2f, true, Standing.Middle),
        (PeakHangingKit.LedgeHouse, "the rain counter's house", 99.4f, 80f, 5f, 4.3f, 9.82f, 2.2f, true, Standing.Middle),
    };

    public static readonly (string name, Vector3[] line, float half)[] Lanes =
    {
        ("the quay", new Vector3[] { new(61f, 1.8f, 48f), new(121f, 1.8f, 48f) }, 2.2f),
        ("the quay's back", new Vector3[] { new(62f, 1.8f, 54.6f), new(82f, 1.8f, 54.6f) }, 1.2f), ("the quay's back", new Vector3[] { new(86f, 1.8f, 54.6f), new(114f, 1.8f, 54.6f) }, 1.2f),
        ("the first row", new Vector3[] { new(89f, 5.4f, 64.6f), new(68f, 5.4f, 64.8f) }, 1.1f), ("the first row", new Vector3[] { new(91f, 5.4f, 64.6f), new(110f, 5.4f, 64.8f) }, 1.1f),
        ("the second row", new Vector3[] { new(87.4f, 9.7f, 76f), new(73f, 9.7f, 76.2f) }, 1f), ("the second row", new Vector3[] { new(89f, 9.7f, 76f), new(102f, 9.7f, 76f) }, 1f),
    };

    public static IEnumerable<(string name, Vector3[] line, float half)> Ways => new[] { (Main, WayUpLine.Spots.Where((_, i) => i % 3 == 0).Select(s => s.at).ToArray(), 0.9f) }.Concat(Lanes);

    public static readonly IReadOnlyList<SettlementBuilding> Buildings = Homes.Select((h, i) => new SettlementBuilding(new Vector2(h.x, h.z), South, h.wide, h.deep, h.floor, h.eaves, 1f, PeakParts.Board, PeakParts.Slate, false, h.chimney, 173 * i + 29, new SettlementHousehold(h.name.EndsWith("house") ? "home" : "inn", h.name, true, CottageTrade.Labourer, h.standing), VillageWalling.Plank, h.kit)).ToList();

    public static SettlementPlan Settlement()
    {
        var plan = new SettlementPlan(Key);
        plan.buildings.AddRange(Buildings);
        foreach (var (_, line, half) in Ways) plan.ways.Add((line.Select(p => new Vector2(p.x, p.z)).ToArray(), half));
        plan.pieces.AddRange(WayUpWorks.Pieces());
        return plan;
    }

    public static IEnumerable<(Vector3[] line, float round)> Waters()
    {
        yield return (WayUpRock.Stream, 1.15f);
        var mouth = WayUpRock.Stream[0];
        yield return (new[] { mouth, new Vector3(mouth.x + 3f, mouth.y - 3.4f, mouth.z - 6f), new Vector3(104f, 7.4f, 74.2f), new Vector3(114.6f, 5.6f, 73f), new Vector3(117f, 2.2f, 63f), new Vector3(121.4f, 1.86f, 56f), new Vector3(122f, 1.82f, 41f), new Vector3(122.2f, 0f, 40f) }, 0.7f);
    }

    public static readonly Vector3 Town = new(1168f, 520f, 770f);
}
