using UnityEngine;

// The forest hamlet as fixed data (C145): woodcutters and charcoal burners in the glade on the brook's south bank; the track out west through the trees to a green, the sawpit and its log stacks at the wood's edge, four cottages on rough tofts climbing the slope behind them with terraced gardens, the carter's yard, the burners' turf huts crowded by the clamp's black hearth to the east, downwind; the woodward's house apart across the footbridge on dry ground; the stump field by the track and the ride zig-zagging up to the cut-over.
public static partial class ForestVillage
{
    static Vector2 V(float x, float z) => new(x, z);

    public static readonly Lane[] Lanes =
    {
        new("the track", LaneKind.Track, 3f, V(100f, 151f), V(118f, 153f), V(140f, 154f), V(160f, 151.5f), V(176f, 150.5f), V(188f, 151.4f), V(195.5f, 154.6f), V(203f, 160.2f), V(211f, 157.6f), V(222f, 153.8f)),
        new("the burners' way", LaneKind.Path, 2f, V(222f, 153.8f), V(237f, 156.5f), V(249f, 157f), V(258f, 158f)),
        new("the ride", LaneKind.Ride, 2.4f, V(170f, 151f), V(163f, 148.5f), V(147f, 145f), V(133f, 141f), V(146.5f, 134.5f), V(166.8f, 121.8f), V(142.8f, 122.6f), V(164.4f, 112.1f), V(140.4f, 111.2f)),
        new("the brook path", LaneKind.Path, 1.6f, V(199.5f, 158.5f), V(197f, 166f), V(193.5f, 172f), V(192.5f, 181f), V(189f, 191f), V(186.5f, 200f)),
        new("the ford way", LaneKind.Track, 2.6f, V(209f, 158.5f), V(211f, 168f), V(214f, 177f), V(214.5f, 186f), V(205f, 191f), V(196f, 195.3f)),
        new("the burners' water path", LaneKind.Trodden, 0.9f, V(247f, 160.5f), V(244f, 172f), V(240.5f, 182f), V(238.8f, 190.4f)),
        new("the sawyer's step", LaneKind.Trodden, 0.9f, V(180.3f, 145.8f), V(180.8f, 150.5f)),
        new("the feller's step", LaneKind.Trodden, 0.9f, V(196.4f, 133.7f), V(196.8f, 143.5f), V(193f, 146.8f), V(192.5f, 151.5f)),
        new("the hewer's step", LaneKind.Trodden, 0.9f, V(214.6f, 134.5f), V(211f, 141f), V(210f, 152.5f)),
        new("the carter's step", LaneKind.Trodden, 0.9f, V(231.5f, 146.8f), V(229.5f, 154f)),
        new("between the doors", LaneKind.Trodden, 0.8f, V(184f, 145.8f), V(190.5f, 143.6f), V(196.8f, 143.5f)),
        new("the burners' tread", LaneKind.Trodden, 0.9f, V(256.5f, 155.5f), V(251f, 160f), V(246f, 160f), V(240f, 166f), V(236.5f, 171f)),
        new("the lodge's step", LaneKind.Trodden, 1f, V(186.5f, 200f), V(186f, 202.2f)),
    };

    public static readonly Vector2[] FieldEdge = { V(136f, 157.2f), V(141.5f, 157f), V(171f, 155.6f), V(174.5f, 160.5f), V(169.5f, 166f), V(150f, 167.5f), V(138f, 166.5f), V(133f, 161.5f) };

    public static readonly Vector2[][] CutOver =
    {
        new[] { V(137f, 106f), V(170f, 107f), V(173f, 120f), V(166f, 131f), V(150f, 131.5f), V(138f, 125f) },
        new[] { V(148f, 147f), V(171f, 147f), V(170.5f, 138f), V(160f, 133.5f), V(149f, 136f) },
    };

    public static readonly Plot[] Plots =
    {
        new("the sawyer's toft", "the sawyer", new[] { V(171.5f, 148f), V(189f, 149f), V(190.5f, 139f), V(188f, 128.5f), V(177f, 127f), V(172f, 135f) },
            new[] { Bound.Wattle, Bound.Wattle, Bound.Wattle, Bound.DeadHedge, Bound.DeadHedge, Bound.Wattle }),
        new("the feller's toft", "the feller", new[] { V(191f, 146.8f), V(194f, 146.7f), V(201.5f, 146.2f), V(203f, 138f), V(201f, 123f), V(193f, 121.5f), V(191.5f, 130f) },
            new[] { Bound.Gate, Bound.Hedge, Bound.Wattle, Bound.Wattle, Bound.DeadHedge, Bound.Open, Bound.Wattle }),
        new("the hewer's toft", "the hewer", new[] { V(203.5f, 149.7f), V(209f, 150f), V(212f, 150.2f), V(226f, 151f), V(227.5f, 139f), V(225f, 121f), V(209f, 119.5f), V(204.5f, 131f) },
            new[] { Bound.Hedge, Bound.Open, Bound.Hedge, Bound.Wattle, Bound.Hedge, Bound.Open, Bound.DeadHedge, Bound.Wattle }),
        new("the carter's yard", "the carter", new[] { V(227.5f, 151.4f), V(236.5f, 154.6f), V(241.5f, 146f), V(240f, 133.5f), V(230f, 132f), V(228f, 140f) },
            new[] { Bound.Open, Bound.Pales, Bound.Pales, Bound.DeadHedge, Bound.Wattle, Bound.Hedge }),
        new("the woodward's close", "the woodward", new[] { V(170f, 194.5f), V(184f, 193.5f), V(199f, 195f), V(202.5f, 207f), V(197f, 215.5f), V(181f, 216f), V(168.5f, 209f) },
            new[] { Bound.Pales, Bound.Gate, Bound.Hedge, Bound.Hedge, Bound.Hedge, Bound.Hedge, Bound.Hedge }),
        new("the stump field", "the hamlet", FieldEdge,
            new[] { Bound.Gate, Bound.DeadHedge, Bound.DeadHedge, Bound.DeadHedge, Bound.DeadHedge, Bound.DeadHedge, Bound.DeadHedge, Bound.DeadHedge }),
    };

    public static readonly Building[] Buildings =
    {
        new("the sawyer's cottage", "the sawyer's toft", Use.Cottage, new PadPrint(V(180f, 142.8f), 84f, 8.6f, 5.2f), 2.4f, Roof.Hipped, 48f, Cover.Thatch, Walls.Log, 28, State.Worn),
        new("the sawyer's woodshed", "the sawyer's toft", Use.Woodshed, new PadPrint(V(187.2f, 141.8f), 84f, 2.4f, 4f), 1.9f, Roof.LeanTo, 22f, Cover.Bark, Walls.Open, 9, State.Sagging),
        new("the feller's cottage", "the feller's toft", Use.Cottage, new PadPrint(V(196.8f, 131.4f), 100f, 6.2f, 4.2f), 2.1f, Roof.Gabled, 50f, Cover.Thatch, Walls.Wattle, 14, State.Mended),
        new("the feller's pigsty", "the feller's toft", Use.Pigsty, new PadPrint(V(193.4f, 139.8f), 95f, 3f, 2.6f), 1.2f, Roof.LeanTo, 20f, Cover.Bark, Walls.Log, 12, State.Worn),
        new("the hewer's cottage", "the hewer's toft", Use.Cottage, new PadPrint(V(217.5f, 134f), 170f, 8.8f, 5f), 2.3f, Roof.Gabled, 47f, Cover.Thatch, Walls.Log, 52, State.Sagging),
        new("the hewer's woodshed", "the hewer's toft", Use.Woodshed, new PadPrint(V(221.4f, 133.2f), 170f, 4f, 2.2f), 1.8f, Roof.LeanTo, 22f, Cover.Bark, Walls.Open, 15, State.Worn),
        new("the carter's cottage", "the carter's yard", Use.Cottage, new PadPrint(V(233f, 144.5f), 125f, 7f, 4.6f), 2.3f, Roof.Gabled, 45f, Cover.Shingle, Walls.Plank, 11, State.Kept),
        new("the carter's cart shed", "the carter's yard", Use.CartShed, new PadPrint(V(235.5f, 137f), 100f, 4.4f, 5.2f), 2.3f, Roof.Gabled, 35f, Cover.Shingle, Walls.Open, 7, State.Kept),
        new("the sawpit shed", null, Use.SawpitShed, new PadPrint(V(186f, 157.5f), 90f, 9f, 4.6f), 2.6f, Roof.Gabled, 32f, Cover.Bark, Walls.Open, 18, State.Worn),
        new("the burners' hut", null, Use.BurnersHut, new PadPrint(V(257.5f, 152.5f), 90f, 4.2f, 4.2f, Seat.CutIn), 0f, Roof.Cone, 58f, Cover.Turf, Walls.Open, 3, State.Fresh),
        new("the old burner's hut", null, Use.BurnersHut, new PadPrint(V(263f, 161f), 200f, 3.8f, 3.8f, Seat.CutIn), 0f, Roof.Cone, 56f, Cover.Turf, Walls.Open, 9, State.Sagging),
        new("the charcoal store", null, Use.CharcoalStore, new PadPrint(V(251f, 150.5f), 85f, 4.4f, 3f, Seat.CutIn), 1.9f, Roof.LeanTo, 24f, Cover.Bark, Walls.Plank, 6, State.Worn),
        new("the sawyer's man's hovel", null, Use.Hovel, new PadPrint(V(201.5f, 166.5f), 230f, 4.2f, 3.4f), 1.7f, Roof.Gabled, 52f, Cover.Thatch, Walls.Wattle, 6, State.Sagging),
        new("the woodward's house", "the woodward's close", Use.Lodge, new PadPrint(V(185.5f, 205.5f), 272f, 10f, 6f), 2.8f, Roof.Hipped, 50f, Cover.Thatch, Walls.Log, 60, State.Kept),
        new("the woodward's barn", "the woodward's close", Use.Barn, new PadPrint(V(195f, 201.5f), 200f, 8f, 5f), 2.6f, Roof.Gabled, 48f, Cover.Thatch, Walls.Plank, 40, State.Kept),
    };

    public static readonly Work[] Works =
    {
        new("the sawpit", WorkKind.Sawpit, new PadPrint(V(186f, 157.5f), 90f, 6.5f, 1.3f), -1.8f),
        new("the log stack", WorkKind.LogStack, new PadPrint(V(177f, 161.5f), 90f, 8f, 3.2f), 1.4f),
        new("the second log stack", WorkKind.LogStack, new PadPrint(V(194.5f, 163f), 80f, 6f, 2.4f), 1.1f),
        new("the clamp", WorkKind.Clamp, new PadPrint(V(246f, 165f), 0f, 9f, 9f), 2.2f),
        new("the old hearth", WorkKind.OldHearth, new PadPrint(V(235.5f, 175f), 0f, 8f, 8f), 0f),
        new("the cordwood by the clamp", WorkKind.Cordwood, new PadPrint(V(254.5f, 168.5f), 120f, 6f, 1.2f), 1.3f),
        new("the cordwood stack", WorkKind.Cordwood, new PadPrint(V(236f, 163f), 90f, 5f, 1.2f), 1.2f),
        new("the stump field", WorkKind.StumpField, new PadPrint(V(153.8f, 161.6f), 90f, 41.5f, 12f), 0f),
        new("the green oak", WorkKind.KeptTree, new PadPrint(V(203.5f, 153.5f), 0f, 10f, 10f), 19f),
        new("the dipping place", WorkKind.Dipping, new PadPrint(V(210f, 175.8f), 100f, 2.2f, 1.4f), 0f),
        new("the ford", WorkKind.Ford, new PadPrint(V(214.3f, 181.5f), 92f, 3.2f, 9f), 0f),
        new("the ford's south ramp", WorkKind.Ramp, new PadPrint(V(214.1f, 175.6f), 92f, 3.2f, 3f, Seat.CutIn), 0f),
        new("the ford's north ramp", WorkKind.Ramp, new PadPrint(V(214.6f, 187.4f), 92f, 3.2f, 3f, Seat.CutIn), 0f),
        new("the footbridge", WorkKind.Bridge, new PadPrint(V(193f, 176.5f), 98f, 1.6f, 8.5f), 0.9f),
        new("the sawyer's garden", WorkKind.Terrace, new PadPrint(V(181f, 132f), 88f, 11f, 5f), 0f),
        new("the feller's garden", WorkKind.Terrace, new PadPrint(V(197.4f, 125.8f), 92f, 7.5f, 3.6f), 0f),
        new("the hewer's garden", WorkKind.Terrace, new PadPrint(V(216.5f, 124.5f), 90f, 10f, 4f), 0f),
    };

    public static readonly Yard[] Yards =
    {
        new("the green", Surface.Trodden, V(195f, 147f), V(206f, 146.5f), V(210f, 152f), V(206f, 158.5f), V(197f, 159f), V(192.5f, 154f)),
        new("the saw yard", Surface.Chips, V(173f, 154.5f), V(192f, 154.5f), V(199f, 160f), V(197f, 166f), V(173f, 165.5f), V(171.5f, 159f)),
        new("the burners' ground", Surface.Ash, V(239f, 159.5f), V(252f, 158.5f), V(258f, 164f), V(256f, 172f), V(244f, 174f), V(236f, 168f)),
        new("the sawyer's toft", Surface.Trodden, V(173f, 147.6f), V(188f, 148.4f), V(188.5f, 145.6f), V(173f, 145.4f)),
        new("the feller's toft", Surface.Trodden, V(191.8f, 146.2f), V(201f, 145.7f), V(202f, 141.4f), V(192f, 141.6f)),
        new("the hewer's toft", Surface.Trodden, V(205f, 148.6f), V(213f, 149f), V(214.6f, 137.4f), V(206f, 136.6f)),
        new("the carter's yard", Surface.Trodden, V(228.5f, 150.8f), V(236f, 153.6f), V(240f, 146f), V(238f, 140f), V(229f, 139.5f)),
        new("the woodward's close", Surface.Garden, V(171f, 197f), V(181f, 196f), V(181f, 202f), V(171f, 203f)),
        new("the woodward's close", Surface.Trodden, V(182.5f, 196f), V(199f, 196.5f), V(199.5f, 199f), V(183f, 201.5f)),
    };

    public static readonly Clutter[] Things =
    {
        new(ClutterKind.Woodpile, V(174.4f, 142.6f), 84f),
        new(ClutterKind.ChoppingBlock, V(177.2f, 146.6f), 0f),
        new(ClutterKind.WaterButt, V(184.8f, 145f), 0f),
        new(ClutterKind.Bench, V(182.4f, 146f), -6f),
        new(ClutterKind.Grindstone, V(174.6f, 146.8f), 30f),
        new(ClutterKind.Sawhorse, V(186.8f, 147.2f), 10f),
        new(ClutterKind.Kindling, V(189f, 137.5f), 0f),
        new(ClutterKind.Woodpile, V(200.8f, 135.6f), 100f),
        new(ClutterKind.ChoppingBlock, V(194f, 145.6f), 0f),
        new(ClutterKind.WaterButt, V(199.8f, 140.6f), 0f),
        new(ClutterKind.Washing, V(199.4f, 141.4f), 4f),
        new(ClutterKind.Bucket, V(193.2f, 137.4f), 0f),
        new(ClutterKind.HenCoop, V(200f, 143.4f), 90f),
        new(ClutterKind.Barrow, V(208f, 140.2f), 60f),
        new(ClutterKind.ChoppingBlock, V(211.6f, 136.4f), 0f),
        new(ClutterKind.Kindling, V(207.2f, 145.4f), 0f),
        new(ClutterKind.Barrel, V(214.2f, 138.8f), 0f),
        new(ClutterKind.Bench, V(214.2f, 131.4f), 80f),
        new(ClutterKind.Woodpile, V(212.4f, 128.4f), 100f),
        new(ClutterKind.Cart, V(237.6f, 148.6f), 108f),
        new(ClutterKind.Barrow, V(229.6f, 142.4f), 20f),
        new(ClutterKind.WaterButt, V(229.4f, 146.2f), 0f),
        new(ClutterKind.Woodpile, V(237.8f, 142f), 18f),
        new(ClutterKind.Ladder, V(239.4f, 139.6f), 100f),
        new(ClutterKind.Sledge, V(181.5f, 154.8f), 92f),
        new(ClutterKind.Trestle, V(191.8f, 160.5f), 90f),
        new(ClutterKind.Sawhorse, V(197f, 157.6f), 70f),
        new(ClutterKind.Kindling, V(174.5f, 157f), 0f),
                new(ClutterKind.Barrel, V(194.5f, 157.4f), 0f),
        new(ClutterKind.Rake, V(250.8f, 161.2f), 40f),
        new(ClutterKind.Ladder, V(241.2f, 161.8f), 120f),
        new(ClutterKind.CharcoalSacks, V(248.5f, 153.6f), 0f),
        new(ClutterKind.CharcoalSacks, V(254.2f, 147.2f), 10f),
        new(ClutterKind.Basket, V(252.6f, 155.4f), 0f),
        new(ClutterKind.Bucket, V(254.4f, 157.6f), 0f),
        new(ClutterKind.Kindling, V(260.2f, 157f), 0f),
        new(ClutterKind.Barrel, V(244f, 170.5f), 0f),
        new(ClutterKind.Bucket, V(210.6f, 174.5f), 0f),
        new(ClutterKind.Bucket, V(238.4f, 187.8f), 0f),
        new(ClutterKind.Bucket, V(240.4f, 188.4f), 0f),
        new(ClutterKind.Sledge, V(222f, 168.5f), 40f),
        new(ClutterKind.Basket, V(250.5f, 166.8f), 0f),
        new(ClutterKind.Hurdle, V(139f, 158.6f), 80f),
        new(ClutterKind.RingBench, V(203.5f, 153.5f), 0f),
        new(ClutterKind.Trough, V(207.6f, 156.8f), 20f),
        new(ClutterKind.Woodpile, V(198.4f, 168.6f), 230f),
        new(ClutterKind.Bucket, V(203.6f, 163.8f), 0f),
        new(ClutterKind.Skep, V(172.5f, 205f), 0f),
        new(ClutterKind.Skep, V(173.6f, 206.4f), 0f),
        new(ClutterKind.Skep, V(174.8f, 205.2f), 0f),
        new(ClutterKind.HenCoop, V(198.4f, 205.6f), 20f),
        new(ClutterKind.Bench, V(185f, 201.4f), 2f),
        new(ClutterKind.WaterButt, V(191.2f, 203.6f), 0f),
        new(ClutterKind.Woodpile, V(179.4f, 207f), 92f),
        new(ClutterKind.Cart, V(196f, 197.4f), 15f),
    };
}
