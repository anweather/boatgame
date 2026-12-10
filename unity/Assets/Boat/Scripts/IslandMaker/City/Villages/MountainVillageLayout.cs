using UnityEngine;

// The mountain hamlet laid out (C145): fixed data on the meadow bench by the stream, its farms dug into the toe of the east slope with hay terraces stacked above, the headman's farm apart on the dry meadow, the mill at the bench's lip where the stream falls, the quarrymen's row on the shelf under the slate quarry and its spoil, and the mule track zig-zagging down from the quarry to the lane.
public static partial class MountainVillage
{
    public static readonly MountainPad[] PadPlan =
    {
        new("mill", MountainPadKind.Building, new MountainRect(316f, 634.5f, 10f, 9f, 90f), 0.45f),
        new("miller", MountainPadKind.Building, new MountainRect(323f, 575f, 11f, 8f, 0f), 0.5f),
        new("north farmhouse", MountainPadKind.Building, new MountainRect(364f, 575f, 9f, 7.5f, 180f), 0.35f),
        new("north barn", MountainPadKind.Building, new MountainRect(377f, 562f, 11.5f, 8.5f, 88f), 0.15f),
        new("middle farmhouse", MountainPadKind.Building, new MountainRect(365f, 553.5f, 10f, 9f, 78f), 0.3f),
        new("middle barn", MountainPadKind.Building, new MountainRect(377f, 546f, 12f, 8.5f, 100f), 0.2f),
        new("south farm", MountainPadKind.Building, new MountainRect(368f, 531f, 16f, 9f, 74f), 0.3f),
        new("headman", MountainPadKind.Building, new MountainRect(340f, 551f, 12f, 11f, 0f), 0.5f),
        new("headman barn", MountainPadKind.Building, new MountainRect(328.5f, 558f, 16f, 11f, 86f), 0.5f),
        new("bakehouse", MountainPadKind.Building, new MountainRect(362.5f, 566.5f, 6f, 5f, 96f), 0.3f),
        new("quarry row", MountainPadKind.Building, new MountainRect(388.5f, 585f, 16f, 7f, 90f), 0.4f),
        new("splitting shed", MountainPadKind.Building, new MountainRect(395.5f, 585f, 8f, 5.5f, 90f), 0.4f),
        new("field barn", MountainPadKind.Building, new MountainRect(393f, 515f, 7f, 6f, 84f), 0.3f),
        new("north woodshed", MountainPadKind.Building, new MountainRect(363.6f, 580.5f, 8f, 3.5f, 180f), 0.35f),
        new("cart shed", MountainPadKind.Building, new MountainRect(341f, 561f, 7f, 4.5f, 0f), 0.5f),
        new("meadow barn", MountainPadKind.Building, new MountainRect(318f, 522f, 6f, 5f, 0f), 0.4f),
        new("quarry floor", MountainPadKind.QuarryFloor, new MountainRect(418f, 571f, 22f, 10f, 90f), 0.3f),
        Terrace("south terrace 1", 364.5f, 509f, 22f, 86f),
        Terrace("south terrace 2", 369f, 507f, 26f, 84f),
        Terrace("south terrace 3", 373.5f, 510f, 20f, 80f),
        Terrace("south terrace 4", 378f, 506f, 24f, 74f),
        Terrace("south terrace 5", 382.5f, 509f, 18f, 80f),
        Terrace("south terrace 6", 387f, 503f, 12f, 84f),
        Terrace("upper terrace 1", 385f, 532f, 15f, 76f),
        Terrace("upper terrace 2", 385f, 548f, 15f, 86f),
        Terrace("upper terrace 3", 385f, 564f, 13f, 94f),
        Terrace("upper terrace 4", 389.5f, 532f, 15f, 88f),
        Terrace("upper terrace 5", 389.5f, 548f, 15f, 86f),
        Terrace("upper terrace 6", 389.5f, 563f, 13f, 95f),
    };

    public static readonly MountainBuilding[] Buildings =
    {
        new("the mill", MountainUse.Mill, "mill", "mill", new MountainRect(316f, 634.5f, 8f, 6.5f, 90f), 4.5f, MountainRoof.Gable, 30f, MountainCovering.Slate, MountainWalling.Rubble, 140, MountainState.Worn),
        new("the miller's house", MountainUse.MillerHouse, "miller", "miller", new MountainRect(323f, 575.5f, 9.5f, 6.5f, 0f), 5.5f, MountainRoof.Gable, 32f, MountainCovering.Slate, MountainWalling.Rubble, 90, MountainState.Kept),
        new("north farmhouse", MountainUse.House, "north farmhouse", "north farm", new MountainRect(363.6f, 575f, 8f, 6f, 180f), 5.8f, MountainRoof.Gable, 30f, MountainCovering.Slate, MountainWalling.RubbleAndLog, 160, MountainState.Patched),
        new("north barn", MountainUse.BankBarn, "north barn", "north farm", new MountainRect(377.4f, 562f, 10f, 7.5f, 88f), 6f, MountainRoof.Gable, 26f, MountainCovering.Slate, MountainWalling.RubbleAndLog, 120, MountainState.Worn, true),
        new("middle farmhouse", MountainUse.House, "middle farmhouse", "middle farm", new MountainRect(366f, 553.7f, 8.5f, 6.5f, 78f), 5f, MountainRoof.Gable, 28f, MountainCovering.Slate, MountainWalling.Rubble, 200, MountainState.Worn),
        new("middle barn", MountainUse.BankBarn, "middle barn", "middle farm", new MountainRect(377.3f, 546f, 11f, 7.5f, 100f), 5.5f, MountainRoof.Gable, 26f, MountainCovering.Shingle, MountainWalling.RubbleAndLog, 150, MountainState.Sagging, true),
        new("south farm", MountainUse.House, "south farm", "south farm", new MountainRect(368.6f, 531.2f, 14.5f, 7f, 74f), 5f, MountainRoof.Gable, 27f, MountainCovering.Slate, MountainWalling.RubbleAndLog, 230, MountainState.Patched),
        new("the headman's house", MountainUse.House, "headman", "headman", new MountainRect(340f, 552f, 10f, 7f, 0f), 6f, MountainRoof.Gable, 32f, MountainCovering.Slate, MountainWalling.Rubble, 70, MountainState.Kept),
        new("the headman's barn", MountainUse.BankBarn, "headman barn", "headman", new MountainRect(328.5f, 558f, 14f, 9f, 86f), 6f, MountainRoof.Gable, 28f, MountainCovering.Slate, MountainWalling.RubbleAndLog, 70, MountainState.Kept),
        new("the bakehouse", MountainUse.Bakehouse, "bakehouse", "commons", new MountainRect(362.8f, 566.5f, 5f, 4f, 96f), 2.6f, MountainRoof.Gable, 30f, MountainCovering.Slate, MountainWalling.Rubble, 180, MountainState.Worn),
        new("the quarry row", MountainUse.Cottage, "quarry row", "quarry row", new MountainRect(389f, 585f, 14f, 5f, 90f), 3.8f, MountainRoof.Gable, 30f, MountainCovering.Slate, MountainWalling.Rubble, 50, MountainState.Worn),
        new("the splitting shed", MountainUse.SplittingShed, "splitting shed", "quarry row", new MountainRect(396f, 585f, 6.5f, 4f, 90f), 2.8f, MountainRoof.LeanTo, 18f, MountainCovering.Slate, MountainWalling.Log, 30, MountainState.Sagging),
        new("the north woodshed", MountainUse.Woodshed, "north woodshed", "north farm", new MountainRect(363.6f, 580.2f, 7f, 2.6f, 180f), 2.4f, MountainRoof.LeanTo, 20f, MountainCovering.Shingle, MountainWalling.Log, 60, MountainState.Sagging),
        new("the cart shed", MountainUse.Woodshed, "cart shed", "headman", new MountainRect(341f, 561.2f, 6f, 3.5f, 0f), 2.6f, MountainRoof.LeanTo, 20f, MountainCovering.Slate, MountainWalling.Log, 40, MountainState.Kept),
        new("the meadow barn", MountainUse.FieldBarn, "meadow barn", "lower meadow", new MountainRect(318f, 522f, 5f, 4f, 0f), 3.2f, MountainRoof.Gable, 32f, MountainCovering.Shingle, MountainWalling.Log, 110, MountainState.Worn),
        new("the field barn", MountainUse.FieldBarn, "field barn", "south farm", new MountainRect(393.4f, 515f, 5f, 4.5f, 84f), 3f, MountainRoof.Gable, 30f, MountainCovering.Shingle, MountainWalling.Log, 90, MountainState.Sagging, true),
    };

    public static readonly MountainLane[] Lanes =
    {
        new("the valley track", MountainWay.Track, 3f, MountainSurface.TroddenEarth,
            P(362f, 639.5f), P(346f, 634f), P(332f, 629.5f), P(322f, 630f), P(317f, 625.5f), P(315.5f, 618f), P(315.5f, 611f), P(316f, 600f), P(321f, 590f), P(333f, 584f), P(345f, 571f), P(355f, 564f), P(357.5f, 552f), P(359f, 544f)),
        new("the south lane", MountainWay.Path, 2f, MountainSurface.Grass, P(359f, 544f), P(360f, 530f), P(360.5f, 514f), P(361f, 494f)),
        new("the mule track", MountainWay.MuleTrack, 1.6f, MountainSurface.TroddenEarth,
            P(361f, 515f), P(368f, 490f), P(378f, 520f), P(382f, 498f), P(390f, 522f), P(392f, 545f), P(392f, 556f), P(397.5f, 533f), P(402.5f, 553f), P(407f, 528f), P(413f, 558f)),
        new("the row's path", MountainWay.Path, 1.2f, MountainSurface.TroddenEarth, P(392f, 556f), P(392.5f, 566f), P(391.5f, 576f)),
        new("the slate steps", MountainWay.Steps, 1f, MountainSurface.Flags, P(400.5f, 590f), P(406f, 587f), P(412.5f, 581.5f)),
        new("the meadow path", MountainWay.Path, 1.5f, MountainSurface.Grass, P(320f, 589f), P(313.5f, 580f), P(313f, 560f), P(315f, 543f), P(316f, 528f)),
        new("the farm path", MountainWay.Path, 1.2f, MountainSurface.Grass, P(357.5f, 553f), P(351f, 552.5f), P(346f, 552.5f)),
        new("the mill bridge", MountainWay.Footbridge, 1.2f, MountainSurface.Flags, P(312f, 629f), P(300f, 629f)),
    };

    public static readonly MountainPlot[] Plots =
    {
        new("mill", MountainStanding.Shared, new[] { P(310f, 628f), P(322f, 628.5f), P(323f, 633f), P(323f, 640f), P(310f, 640f) }, new[] { MountainEdge.Open, MountainEdge.Open, MountainEdge.Open, MountainEdge.Open, MountainEdge.Stream }),
        new("miller", MountainStanding.Better, new[] { P(315.5f, 569f), P(316f, 583f), P(331f, 583f), P(336f, 575f), P(334f, 569f) }, new[] { MountainEdge.Hedge, MountainEdge.DryStoneWall, MountainEdge.DryStoneWall, MountainEdge.Hedge, MountainEdge.PostAndRail }),
        new("north farm", MountainStanding.Middling, new[] { P(357.5f, 569.5f), P(359f, 588f), P(372f, 590f), P(383f, 577f), P(383f, 570f), P(393f, 570f), P(393f, 557f), P(371f, 556f), P(371f, 569.5f) }, new[] { MountainEdge.DryStoneWall, MountainEdge.DryStoneWall, MountainEdge.Hedge, MountainEdge.Wattle, MountainEdge.Hedge, MountainEdge.Open, MountainEdge.PostAndRail, MountainEdge.PostAndRail, MountainEdge.Open }),
        new("commons", MountainStanding.Shared, new[] { P(357.5f, 562.5f), P(357.5f, 569.5f), P(371f, 569.5f), P(371f, 562.5f) }, new[] { MountainEdge.Open, MountainEdge.Open, MountainEdge.Open, MountainEdge.Open }),
        new("middle farm", MountainStanding.Middling, new[] { P(362f, 540.5f), P(357.5f, 562.5f), P(371f, 562.5f), P(371f, 556f), P(393f, 557f), P(393f, 540f), P(375f, 539.5f) }, new[] { MountainEdge.DryStoneWall, MountainEdge.Open, MountainEdge.Open, MountainEdge.PostAndRail, MountainEdge.Open, MountainEdge.Hedge, MountainEdge.PostAndRail }),
        new("south farm", MountainStanding.Middling, new[] { P(362.5f, 492f), P(362f, 540.5f), P(375f, 539.5f), P(393f, 540f), P(397f, 520f), P(396f, 495f), P(375f, 491f) }, new[] { MountainEdge.DryStoneWall, MountainEdge.PostAndRail, MountainEdge.Hedge, MountainEdge.Open, MountainEdge.Open, MountainEdge.DryStoneWall, MountainEdge.DryStoneWall }),
        new("headman", MountainStanding.Better, new[] { P(318f, 545f), P(319f, 568f), P(349f, 568.5f), P(354f, 561f), P(352.5f, 544f), P(335f, 543f) }, new[] { MountainEdge.DryStoneWall, MountainEdge.DryStoneWall, MountainEdge.DryStoneWall, MountainEdge.DryStoneWall, MountainEdge.DryStoneWall, MountainEdge.DryStoneWall }),
        new("lower meadow", MountainStanding.Middling, new[] { P(303f, 506f), P(302.5f, 541f), P(318f, 543.5f), P(334f, 541.5f), P(336f, 506f) }, new[] { MountainEdge.DryStoneWall, MountainEdge.DryStoneWall, MountainEdge.DryStoneWall, MountainEdge.Hedge, MountainEdge.DryStoneWall }),
        new("quarry row", MountainStanding.Poor, new[] { P(384f, 577f), P(384.5f, 594f), P(400f, 594.5f), P(400.5f, 578f) }, new[] { MountainEdge.Wattle, MountainEdge.Open, MountainEdge.Open, MountainEdge.Wattle }),
    };

    public static readonly MountainYard[] Yards =
    {
        new("mill yard", "mill", MountainSurface.TroddenEarth, P(319.5f, 630f), P(322f, 630f), P(322.5f, 639f), P(319.5f, 639f)),
        new("north farmyard", "north farm", MountainSurface.TroddenEarth, P(359.5f, 571f), P(359.5f, 579f), P(367.5f, 579f), P(367.5f, 578.2f), P(359.8f, 578f), P(359.8f, 571f)),
        new("middle farmyard", "middle farm", MountainSurface.TroddenEarth, P(360f, 549f), P(359.5f, 559f), P(362.2f, 558.5f), P(362.8f, 549.5f)),
        new("south farmyard", "south farm", MountainSurface.TroddenEarth, P(362.3f, 525f), P(362.2f, 538f), P(364.5f, 537.5f), P(362.8f, 525f)),
        new("headman's garden", "headman", MountainSurface.Beds, P(346.5f, 554.5f), P(351.8f, 554.5f), P(352.5f, 563f), P(346.5f, 563f)),
        new("headman's yard", "headman", MountainSurface.Cobbles, P(335f, 546f), P(345f, 546f), P(345f, 548.3f), P(335f, 548.3f)),
        new("splitting floor", "quarry row", MountainSurface.Spoil, P(392.5f, 588f), P(399.5f, 588f), P(399.5f, 593.5f), P(392.5f, 593.5f)),
    };

    public static readonly MountainWork[] Works =
    {
        new("the weir", MountainWorkKind.Weir, 0.6f, P(308f, 606f), P(313f, 607f)),
        new("the leat", MountainWorkKind.Leat, 0.8f, P(313f, 607f), P(314f, 616f), P(313.5f, 624f), P(312f, 630f)),
        new("the flume", MountainWorkKind.Flume, 0.6f, P(312f, 630f), P(311.5f, 632f)),
        new("the wheel", MountainWorkKind.Wheel, 3.6f, P(311.5f, 632f), P(311.5f, 637f)),
        new("the tailrace", MountainWorkKind.Tailrace, 1f, P(311.5f, 637f), P(307f, 640f)),
        new("the quarry face", MountainWorkKind.QuarryFace, 8f, P(423.5f, 560f), P(424f, 571f), P(423.5f, 582f)),
        new("the spoil heap", MountainWorkKind.SpoilHeap, 4f, P(413f, 582.5f), P(419f, 582.5f), P(416f, 593f), P(409f, 603f), P(400f, 606f), P(397f, 598f), P(404f, 590f)),
        new("the spring", MountainWorkKind.Spring, 0.5f, P(366f, 565f)),
    };

    static MountainPad Terrace(string name, float x, float z, float length, float turn) => new(name, MountainPadKind.Terrace, new MountainRect(x, z, length, 4.5f, turn), 0.5f);

    public static readonly MountainClutter[] Clutter =
    {
        new(MountainClutterKind.Millstone, 321f, 638f, 15f),
        new(MountainClutterKind.Sacks, 320.6f, 635f),
        new(MountainClutterKind.Cart, 323f, 633f, 80f),
        new(MountainClutterKind.Woodpile, 329.5f, 573f, 90f),
        new(MountainClutterKind.Skep, 332f, 577f),
        new(MountainClutterKind.WashLine, 321f, 570.5f, 0f),
        new(MountainClutterKind.Woodpile, 361f, 582f, 90f),
        new(MountainClutterKind.Midden, 369.5f, 569f),
        new(MountainClutterKind.HaySledge, 381f, 571f, 90f),
        new(MountainClutterKind.ChoppingBlock, 361f, 570.3f),
        new(MountainClutterKind.Trough, 364f, 563.8f, 0f),
        new(MountainClutterKind.Bench, 359.2f, 565.5f, 96f),
        new(MountainClutterKind.Logs, 360.8f, 560f, 90f),
        new(MountainClutterKind.Woodpile, 369.5f, 558f, 0f),
        new(MountainClutterKind.Midden, 370f, 547f),
        new(MountainClutterKind.Barrel, 361f, 552f),
        new(MountainClutterKind.Churns, 361.2f, 553.2f),
        new(MountainClutterKind.Ladder, 381f, 554f, 92f),
        new(MountainClutterKind.Woodpile, 362.6f, 521.5f, 80f),
        new(MountainClutterKind.Grindstone, 361.5f, 536f),
        new(MountainClutterKind.WashLine, 362f, 540f, 92f),
        new(MountainClutterKind.Wheelbarrow, 372f, 526f, 30f),
        new(MountainClutterKind.Cart, 336f, 546f, 10f),
        new(MountainClutterKind.Bench, 340f, 547.8f, 0f),
        new(MountainClutterKind.HayRick, 322f, 548f),
        new(MountainClutterKind.HayRick, 310f, 530f),
        new(MountainClutterKind.HayRick, 327f, 515f),
        new(MountainClutterKind.HaySledge, 321.5f, 519f, 0f),
        new(MountainClutterKind.Logs, 361.5f, 584.5f, 90f),
        new(MountainClutterKind.Midden, 322f, 565f),
        new(MountainClutterKind.Skep, 348f, 546f),
        new(MountainClutterKind.Skep, 349f, 546.2f),
        new(MountainClutterKind.DryingRack, 349.5f, 565.5f, 0f),
        new(MountainClutterKind.Woodpile, 320.4f, 556f, 86f),
        new(MountainClutterKind.Bench, 341f, 557f, 0f),
        new(MountainClutterKind.Wheelbarrow, 347.5f, 560f, 120f),
        new(MountainClutterKind.Gate, 353.3f, 552.8f, 86f),
        new(MountainClutterKind.WaysideShrine, 357f, 571f),
        new(MountainClutterKind.Stile, 381f, 540f, 92f),
        new(MountainClutterKind.HayRick, 390f, 540f),
        new(MountainClutterKind.SlateStack, 397f, 590f),
        new(MountainClutterKind.SlateStack, 399f, 592.5f),
        new(MountainClutterKind.SlateStack, 393.5f, 592f),
        new(MountainClutterKind.WashLine, 383f, 591f, 90f),
        new(MountainClutterKind.Bucket, 384f, 578f),
        new(MountainClutterKind.Woodpile, 389.5f, 577f, 90f),
        new(MountainClutterKind.Wheelbarrow, 412f, 572f, 200f),
        new(MountainClutterKind.SlateStack, 420f, 570f),
        new(MountainClutterKind.Hurdles, 372f, 585f, 40f),
    };
}
