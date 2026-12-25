using UnityEngine;

// The tundra village laid out (C145): fixed data on the gravel terrace under the south-facing scarp of the moss, the sealers' three huts crowded under the scarp's steepest stretch by the shingle where their boats are hauled up and their fish shed stands, the herders' two houses dug into its gentler western stretch, the headman's house apart by the spring, the stone corral with its wing walls out on the open gravel west, the peat banks in the moss behind, the peat stacked against each house's windward gable, the midden downwind, the paths worn through the moss to the water and the spring.
public static partial class TundraVillage
{
    const float Margin = 0.6f;

    static TundraPad Dug(string name, float x, float z, float length, float depth, float turn, float sunk) => new(name, TundraPadKind.Building, new VillageRect(x, z, length + 2f * Margin, depth + 2f * Margin, turn), 0f, sunk);

    public static readonly TundraPad[] PadPlan =
    {
        Dug("headman", 159f, 219.5f, 9f, 5.5f, -18f, 0.3f),
        Dug("headman store", 149.5f, 222.5f, 4.5f, 3.5f, 70f, 0.4f),
        Dug("west herder", 175f, 215.7f, 8f, 5.5f, -8f, 0.45f),
        Dug("east herder", 186f, 211.4f, 7f, 5f, -15f, 0.45f),
        Dug("first sealer", 197.5f, 207.8f, 7f, 5f, 4f, 0.5f),
        Dug("second sealer", 206f, 208.2f, 6f, 4.6f, 84f, 0.5f),
        Dug("widow", 214f, 206.7f, 5f, 4.2f, -8f, 0.5f),
        new("fish shed", TundraPadKind.Posts, new VillageRect(221.5f, 203.5f, 6.5f + 2f * Margin, 3.5f + 2f * Margin, 30f), 0.6f),
    };

    public static readonly TundraBuilding[] Buildings =
    {
        new("the headman's house", TundraUse.House, "headman", "headman", new VillageRect(159f, 219.5f, 9f, 5.5f, -18f), 2.1f, TundraRoof.Gable, 28f, TundraCovering.Turf, TundraWalling.TurfOnStone, 70, TundraState.Kept),
        new("the headman's store", TundraUse.Store, "headman store", "headman", new VillageRect(149.5f, 222.5f, 4.5f, 3.5f, 70f), 1.9f, TundraRoof.Gable, 28f, TundraCovering.Turf, TundraWalling.Turf, 40, TundraState.Worn),
        new("the west herder's house", TundraUse.House, "west herder", "west herder", new VillageRect(175f, 215.7f, 8f, 5.5f, -8f), 2f, TundraRoof.Gable, 26f, TundraCovering.Turf, TundraWalling.Turf, 110, TundraState.Patched),
        new("the east herder's house", TundraUse.House, "east herder", "east herder", new VillageRect(186f, 211.4f, 7f, 5f, -15f), 1.95f, TundraRoof.Gable, 26f, TundraCovering.Turf, TundraWalling.Turf, 90, TundraState.Worn),
        new("the first sealer's hut", TundraUse.Cottage, "first sealer", "sealers", new VillageRect(197.5f, 207.8f, 7f, 5f, 4f), 1.9f, TundraRoof.Gable, 25f, TundraCovering.Turf, TundraWalling.Turf, 60, TundraState.Patched),
        new("the second sealer's hut", TundraUse.Cottage, "second sealer", "sealers", new VillageRect(206f, 208.2f, 6f, 4.6f, 84f), 1.9f, TundraRoof.Gable, 25f, TundraCovering.Turf, TundraWalling.Turf, 45, TundraState.Worn),
        new("the sealer widow's hut", TundraUse.Cottage, "widow", "sealers", new VillageRect(214f, 206.7f, 5f, 4.2f, -8f), 1.9f, TundraRoof.Gable, 24f, TundraCovering.Turf, TundraWalling.Turf, 80, TundraState.Sagging),
        new("the fish-drying shed", TundraUse.FishShed, "fish shed", "fish shed", new VillageRect(221.5f, 203.5f, 6.5f, 3.5f, 30f), 2f, TundraRoof.Gable, 30f, TundraCovering.Plank, TundraWalling.Driftwood, 25, TundraState.Worn),
    };

    public static readonly TundraLane[] Lanes =
    {
        new("the village path", TundraWay.Path, 1.2f, TundraSurface.WornMoss, P(151.5f, 206.8f), P(160f, 207.5f), P(170f, 206.5f), P(176f, 205.6f), P(181f, 204f), P(188f, 202.6f), P(193f, 203.2f), P(196.5f, 203.7f)),
        new("the short cut by the fire", TundraWay.Path, 0.7f, TundraSurface.WornMoss, P(169f, 206.6f), P(172.5f, 204.2f), P(176f, 203.6f), P(181f, 204f)),
        new("the landing path", TundraWay.Shore, 1.4f, TundraSurface.Shingle, P(204f, 200f), P(205.5f, 195f), P(206.5f, 190.5f), P(207f, 188.5f)),
        new("the herders' water path", TundraWay.Path, 0.9f, TundraSurface.WornMoss, P(181f, 204f), P(181.5f, 199f), P(183f, 190f), P(186f, 185f), P(190.6f, 183.3f)),
        new("the spring path", TundraWay.Path, 0.8f, TundraSurface.WornMoss, P(164.5f, 215f), P(167f, 214.5f), P(168.2f, 213.6f)),
        new("the peat path", TundraWay.Path, 0.9f, TundraSurface.WornMoss, P(155f, 214.5f), P(150.5f, 216.2f), P(146.5f, 219f), P(145.6f, 224f), P(145.5f, 230f)),
        new("the path up the scarp", TundraWay.Path, 0.8f, TundraSurface.WornMoss, P(191f, 205.5f), P(191.8f, 210f), P(193.5f, 214f), P(196f, 219.5f), P(198.5f, 222.6f)),
        new("the reindeer track", TundraWay.Track, 2.5f, TundraSurface.WornMoss, P(112f, 204f), P(98f, 201f), P(80f, 200f)),
        new("the herd way", TundraWay.Track, 3f, TundraSurface.TroddenEarth, P(147.3f, 206.4f), P(149.5f, 206.5f), P(151.5f, 206.8f)),
        new("the headman's door path", TundraWay.Path, 0.8f, TundraSurface.WornMoss, P(160f, 207.5f), P(157.8f, 209.5f), P(156.8f, 212.5f), P(157.6f, 216f)),
        new("the herders' doorstep path", TundraWay.Path, 0.8f, TundraSurface.WornMoss, P(174.4f, 212.2f), P(176.5f, 210f), P(180f, 208.2f), P(182.5f, 207.8f), P(185f, 208.3f)),
        new("the herders' way down", TundraWay.Path, 0.8f, TundraSurface.WornMoss, P(180f, 208.2f), P(180.6f, 206f), P(181f, 204f)),
        new("the sealers' doorstep path", TundraWay.Path, 0.8f, TundraSurface.WornMoss, P(196.5f, 203.7f), P(201f, 203.5f), P(206f, 203.8f), P(210f, 203.5f), P(213.7f, 203.8f), P(216.5f, 202.6f), P(218f, 201.2f)),
        new("the sealers' way down", TundraWay.Path, 0.9f, TundraSurface.WornMoss, P(203f, 203.6f), P(203.6f, 201.8f), P(204f, 200f)),
    };

    public static readonly TundraPlot[] Plots =
    {
        new("headman", TundraStanding.Better, new[] { P(143.8f, 215.2f), P(151.5f, 213.2f), P(165.2f, 211.4f), P(166f, 217.5f), P(167.2f, 224.6f), P(158.5f, 227.5f), P(146f, 228.4f), P(143f, 222f) }, new[] { TundraEdge.TurfDyke, TundraEdge.Open, TundraEdge.TurfDyke, TundraEdge.Open, TundraEdge.TurfDyke, TundraEdge.TurfDyke, TundraEdge.Open, TundraEdge.TurfDyke }),
        new("west herder", TundraStanding.Middling, new[] { P(170.2f, 210.2f), P(176f, 209.4f), P(180.8f, 208.7f), P(181.3f, 213f), P(181.6f, 219.8f), P(176f, 221.2f), P(170.6f, 221.6f), P(169.6f, 216f) }, new[] { TundraEdge.Open, TundraEdge.Open, TundraEdge.TurfDyke, TundraEdge.TurfDyke, TundraEdge.Open, TundraEdge.TurfDyke, TundraEdge.TurfDyke, TundraEdge.Open }),
        new("east herder", TundraStanding.Middling, new[] { P(181.6f, 206.6f), P(186f, 206f), P(190.6f, 205.6f), P(191.2f, 211f), P(190.8f, 216.2f), P(186f, 216.4f), P(182.2f, 216.6f), P(181.9f, 211.5f) }, new[] { TundraEdge.Open, TundraEdge.Open, TundraEdge.Driftwood, TundraEdge.Open, TundraEdge.TurfDyke, TundraEdge.Open, TundraEdge.TurfDyke, TundraEdge.Open }),
        new("sealers", TundraStanding.Poor, new[] { P(192f, 203.6f), P(199f, 203f), P(207f, 203.1f), P(217f, 202.3f), P(217.2f, 207f), P(216.8f, 209.8f), P(211f, 211f), P(204f, 212.3f), P(197f, 212f), P(192.4f, 211.2f), P(191.7f, 207f) }, new[] { TundraEdge.Open, TundraEdge.Open, TundraEdge.Open, TundraEdge.Driftwood, TundraEdge.Driftwood, TundraEdge.Open, TundraEdge.Open, TundraEdge.Open, TundraEdge.Open, TundraEdge.Driftwood, TundraEdge.Open }),
        new("fish shed", TundraStanding.Shared, new[] { P(217.8f, 199.2f), P(227.5f, 202.2f), P(225.5f, 209f), P(217.4f, 208.5f) }, new[] { TundraEdge.Open, TundraEdge.Water, TundraEdge.Open, TundraEdge.Open }),
        new("corral", TundraStanding.Shared, new[] { P(126f, 201f), P(131f, 196.5f), P(139f, 195.5f), P(146f, 198f), P(148.5f, 203.5f), P(146f, 209.5f), P(139f, 212.5f), P(131f, 211f), P(126.5f, 206.5f) }, new[] { TundraEdge.StoneWall, TundraEdge.StoneWall, TundraEdge.StoneWall, TundraEdge.StoneWall, TundraEdge.Open, TundraEdge.StoneWall, TundraEdge.StoneWall, TundraEdge.StoneWall, TundraEdge.Open }),
    };

    public static readonly TundraYard[] Yards =
    {
        new("headman's yard", "headman", TundraSurface.TroddenEarth, P(153.5f, 214.5f), P(163f, 211.8f), P(164f, 215f), P(155f, 217.5f)),
        new("west herder's yard", "west herder", TundraSurface.TroddenEarth, P(171f, 210.5f), P(179.5f, 209.5f), P(180f, 212.3f), P(171.5f, 213.2f)),
        new("sealers' yard", "sealers", TundraSurface.TroddenEarth, P(193f, 203.8f), P(216f, 202.6f), P(216f, 204.1f), P(193f, 205f)),
    };

    public static readonly TundraWork[] Works =
    {
        new("the corral", TundraWorkKind.Corral, 1f, P(126f, 201f), P(131f, 196.5f), P(139f, 195.5f), P(146f, 198f), P(148.5f, 203.5f)),
        new("the corral's north wall", TundraWorkKind.Corral, 1f, P(146f, 209.5f), P(139f, 212.5f), P(131f, 211f), P(126.5f, 206.5f)),
        new("the north wing wall", TundraWorkKind.Corral, 0.8f, P(126.5f, 206.5f), P(119f, 211f), P(112f, 218f), P(104f, 222f)),
        new("the south wing wall", TundraWorkKind.Corral, 0.8f, P(126f, 201f), P(119f, 198.5f), P(113f, 194f)),
        new("the sorting pen", TundraWorkKind.Corral, 1f, P(139.5f, 195.6f), P(140.5f, 190.5f), P(146.5f, 191.5f), P(146.2f, 197.9f)),
        new("the spring", TundraWorkKind.Spring, 1f, P(168.5f, 213.8f)),
        new("the midden", TundraWorkKind.Midden, 0.8f, P(184f, 198.5f), P(189f, 197.5f), P(190f, 200.2f), P(185.5f, 201.2f)),
        new("the peat bank", TundraWorkKind.PeatBank, 0.6f, P(138f, 231f), P(152f, 229f), P(152.5f, 231f), P(138.5f, 233f)),
        new("the peat stacks", TundraWorkKind.PeatStack, 1.6f, P(147.5f, 226.5f)),
        new("the sealers' peat bank", TundraWorkKind.PeatBank, 0.5f, P(199f, 224.5f), P(208f, 223.2f), P(208.3f, 225f), P(199.3f, 226.3f)),
        new("the sealers' peat stacks", TundraWorkKind.PeatStack, 1.4f, P(203.5f, 221.5f)),
        new("the landing", TundraWorkKind.Landing, 3f, P(205.5f, 193f), P(207f, 188.5f)),
        new("the fish racks", TundraWorkKind.DryingRack, 1.8f, P(194.5f, 198.5f), P(193f, 194f)),
        new("the middle fish rack", TundraWorkKind.DryingRack, 1.8f, P(199f, 197.5f), P(198f, 194.5f)),
        new("the fish racks by the shed", TundraWorkKind.DryingRack, 1.8f, P(213f, 197.5f), P(211.5f, 194f)),
        new("the skin frames", TundraWorkKind.SkinFrame, 1.5f, P(171f, 204.5f), P(175f, 203.5f)),
        new("the meat cache", TundraWorkKind.MeatCache, 1.4f, P(164f, 223f)),
        new("the seal cache", TundraWorkKind.MeatCache, 1.2f, P(209.5f, 192f)),
        new("the blubber hearth", TundraWorkKind.Hearth, 0.6f, P(202f, 196.5f)),
        new("the meat rack", TundraWorkKind.DryingRack, 2f, P(165f, 201.5f), P(169.5f, 200.5f)),
        new("the herders' hearth", TundraWorkKind.Hearth, 0.5f, P(174.5f, 201.5f)),
    };

    public static readonly TundraClutter[] Clutter =
    {
        new(TundraClutterKind.Boat, 210.5f, 190.5f, 120f),
        new(TundraClutterKind.UpturnedBoat, 215f, 196.8f, 125f),
        new(TundraClutterKind.Oars, 208.5f, 192.5f, 100f),
        new(TundraClutterKind.Kayak, 199.5f, 192f, 115f),
        new(TundraClutterKind.NetHeap, 202f, 201.8f),
        new(TundraClutterKind.Harpoons, 209.5f, 204.7f, 90f),
        new(TundraClutterKind.Barrel, 217.8f, 205.8f),
        new(TundraClutterKind.Tub, 224.5f, 200.6f),
        new(TundraClutterKind.Basket, 223.5f, 201.3f),
        new(TundraClutterKind.Driftwood, 215.5f, 193.5f, 30f),
        new(TundraClutterKind.Driftwood, 226f, 207.5f, 60f),
        new(TundraClutterKind.PeatStack, 164.1f, 217.8f, -18f),
        new(TundraClutterKind.PeatStack, 179.9f, 215f, -8f),
        new(TundraClutterKind.PeatStack, 190.3f, 210.3f, -15f),
        new(TundraClutterKind.PeatStack, 201.9f, 208.1f, 4f),
        new(TundraClutterKind.PeatStack, 209.6f, 209.8f, 84f),
        new(TundraClutterKind.PeatStack, 217f, 206.3f, -8f),
        new(TundraClutterKind.Bones, 188f, 199.2f),
        new(TundraClutterKind.Stones, 199.5f, 204.7f),
        new(TundraClutterKind.ChoppingBlock, 194.2f, 204.6f),
        new(TundraClutterKind.Bucket, 210.9f, 204.6f),
        new(TundraClutterKind.Bench, 201.8f, 204.6f, 4f),
        new(TundraClutterKind.Sledge, 180f, 212f, 80f),
        new(TundraClutterKind.Sledge, 166f, 216.5f, 70f),
        new(TundraClutterKind.Antlers, 173f, 211.8f),
        new(TundraClutterKind.Antlers, 162f, 215f),
        new(TundraClutterKind.SkinFrame, 189.5f, 207.2f, 80f),
        new(TundraClutterKind.Hurdles, 150.5f, 203f, 75f),
        new(TundraClutterKind.Trough, 152.2f, 209.2f, 20f),
        new(TundraClutterKind.Pot, 156.5f, 215.2f),
        new(TundraClutterKind.Bench, 162.5f, 214.2f, -18f),
        new(TundraClutterKind.Basket, 177f, 211.8f),
        new(TundraClutterKind.Logs, 183.5f, 207.5f, 170f),
        new(TundraClutterKind.NetHeap, 158.6f, 213f),
        new(TundraClutterKind.PeatStack, 155.2f, 214f, 80f),
        new(TundraClutterKind.Tub, 161.9f, 212.6f),
        new(TundraClutterKind.NetHeap, 174f, 209.6f),
        new(TundraClutterKind.Sledge, 171f, 210.2f, 15f),
        new(TundraClutterKind.Stones, 212.3f, 201.8f),
        new(TundraClutterKind.Tub, 216.4f, 202f),
        new(TundraClutterKind.NetHeap, 213f, 203.1f),
        new(TundraClutterKind.Ladder, 166.5f, 221f, 80f),
        new(TundraClutterKind.Bucket, 169.6f, 212.6f),
        new(TundraClutterKind.Pot, 202.8f, 195.6f),
        new(TundraClutterKind.Barrel, 203.6f, 197.6f),
        new(TundraClutterKind.Sledge, 162.5f, 203.5f, 78f),
        new(TundraClutterKind.Sledge, 165.8f, 204.2f, 84f),
        new(TundraClutterKind.Sledge, 176.5f, 199.5f, 30f),
        new(TundraClutterKind.Antlers, 178.3f, 201.2f),
        new(TundraClutterKind.Antlers, 171.5f, 199.8f),
        new(TundraClutterKind.Pot, 175.3f, 200.8f),
        new(TundraClutterKind.Bench, 173.2f, 202.2f, 10f),
        new(TundraClutterKind.Bones, 167.5f, 199f),
    };
}
