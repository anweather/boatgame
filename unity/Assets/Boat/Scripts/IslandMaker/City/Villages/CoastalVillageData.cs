using System.Collections.Generic;
using UnityEngine;

// The coastal hamlet's places chosen by hand on the coastal test ground (C145): Cove Lane from the fish cellars' court up the stream's east bank and on up the valley, its cottages fronting it with their backs to the south-west wind and their walled gardens across it, three more across the footbridge with their backs to the dunes, the better cottages apart on Hill Lane along the hillside's contour, the cellars, boat house, slipway, capstan and boats on the shingle, and the larger house alone on the east headland, up a stepped zig-zag.
public static partial class CoastalVillage
{
    public const float GardenLongest = 14f, GardenShortest = 3f, GardenFromStream = 4.5f, GardenRise = 0.8f, OpeFromStream = 3.6f, TerraceDeepest = 6.5f;
    public const string Cove = "Cove Lane", Hill = "Hill Lane", Water = "Water Path", Bridge = "Bridge Path", Steps = "Headland Steps", Track = "Headland Track", Hard = "The Hard", Back = "Back Row", Yard = "Barking Yard", RowOpe = "Pilchard Ope", WithyOpe = "Withy Ope";

    static void Ways(CoastalVillagePlan plan)
    {
        Way(plan, Cove, CoastalWayKind.Lane, CoastalWaySurface.Earth, 1.6f,
            new(302f, 156f), new(299f, 161f), new(295f, 166.5f), new(291f, 173f), new(289f, 184f), new(287f, 197f), new(259f, 217f), new(246f, 227f), new(234f, 238f), new(225f, 250f), new(219f, 264f), new(214f, 280f),
            new(210f, 290f), new(206f, 300f), new(201.5f, 309f), new(200.5f, 323f), new(199f, 341f), new(200f, 352f), new(199f, 370f), new(199f, 398f));
        Way(plan, Hill, CoastalWayKind.Track, CoastalWaySurface.Grass, 1.3f, new(212f, 285f), new(232f, 288f), new(256f, 290f), new(280f, 290f), new(300f, 289f));
        Way(plan, Water, CoastalWayKind.Path, CoastalWaySurface.Earth, 0.8f, new(205f, 234f), new(214f, 223f), new(224f, 212f), new(230.4f, 207f), new(238f, 200f), new(247f, 192f));
        Way(plan, Steps, CoastalWayKind.Steps, CoastalWaySurface.Stone, 0.6f,
            new(318f, 168f), new(323f, 172f), new(325f, 177f), new(329f, 182f), new(334f, 186f), new(335f, 189f), new(339f, 192f), new(343f, 195f), new(346f, 199f), new(345f, 193f),
            new(348f, 198f), new(347f, 192f), new(350f, 196f), new(351f, 190.5f));
        Way(plan, Track, CoastalWayKind.Track, CoastalWaySurface.Grass, 1.4f, new(365.5f, 199.5f), new(368f, 210f), new(370f, 224f), new(380f, 236f), new(388f, 245f), new(398f, 268f), new(404f, 292f), new(412f, 312f), new(424f, 328f));
        Way(plan, Hard, CoastalWayKind.Hard, CoastalWaySurface.Shingle, 1.5f, new(302f, 156f), new(299f, 145.5f));
        Way(plan, Back, CoastalWayKind.Path, CoastalWaySurface.Earth, 0.9f, new(289f, 186f), new(300f, 203f), new(296f, 212f), new(284f, 221f), new(268f, 232f), new(254f, 240f), new(242f, 234.5f));
        Ope(plan, RowOpe, 85.5f);
        Ope(plan, WithyOpe, 116.5f);
        Bridged(plan, plan.Way(RowOpe));
    }

    static void Ope(CoastalVillagePlan plan, string name, float along)
    {
        var cove = plan.Way(Cove);
        var p = cove.At(along, out var d);
        var down = new Vector2(-d.y, d.x);
        var from = p + down * cove.half;
        var to = from;
        for (float t = 0f; t < 30f; t += 0.5f)
        {
            to = from + down * t;
            StreamBeside(plan.ground, to, out float off);
            if (off < OpeFromStream) break;
        }
        Way(plan, name, CoastalWayKind.Path, CoastalWaySurface.Earth, 0.7f, from, to);
    }

    static Vector2 Crossing(ISettlementGround ground, CoastalWay ope)
    {
        var from = ope.points[^1];
        var down = (from - ope.points[0]).normalized;
        float t = 0.5f, least = float.MaxValue;
        for (; t < 20f; t += 0.25f)
        {
            StreamBeside(ground, from + down * t, out float off);
            least = Mathf.Min(least, off);
            if (off > OpeFromStream && least < 1f) break;
        }
        return from + down * t;
    }

    static void Bridged(CoastalVillagePlan plan, CoastalWay ope)
    {
        var over = Crossing(plan.ground, ope);
        var down = (ope.points[^1] - ope.points[0]).normalized;
        var water = plan.Way(Water);
        var to = over;
        for (float u = 0f; u < 12f; u += 0.25f)
        {
            to = over + down * u;
            if (water.From(to) < water.half * 0.5f) break;
        }
        if (Vector2.Distance(over, to) > 1f) Way(plan, Bridge, CoastalWayKind.Path, CoastalWaySurface.Earth, 0.8f, over, to);
    }

    static void Buildings(CoastalVillagePlan plan)
    {
        var cove = plan.Way(Cove);
        for (int i = 0; i < 4; i++)
            Add(plan, Fronting(cove, 54f + 5.2f * i, 1f, 2.8f, $"Cellar Row {i + 1}", CoastalUse.Cottage, 5.2f, 5f, 2.1f, 40f, CoastalRoofForm.Gable, CoastalRoofCover.Thatch, 150 + 10 * i, i == 2 ? CoastalState.Patched : CoastalState.Weathered));
        Add(plan, Fronting(cove, 78f, 1f, 2.6f, "The Pilchard", CoastalUse.Alehouse, 7.5f, 6f, 4.6f, 35f, CoastalRoofForm.Gable, CoastalRoofCover.Slate, 120, CoastalState.Sound, 2));
        Add(plan, Fronting(cove, 91f, 1f, 3.2f, "Stream Cottage", CoastalUse.Cottage, 6.5f, 5f, 2.2f, 42f, CoastalRoofForm.HalfHipped, CoastalRoofCover.Thatch, 180, CoastalState.Weathered));
        Add(plan, Fronting(cove, 108f, 1f, 3.4f, "Withy Cottage", CoastalUse.Cottage, 7f, 5.2f, 2.2f, 42f, CoastalRoofForm.Gable, CoastalRoofCover.Thatch, 200, CoastalState.Tumbledown));
        Add(plan, Fronting(cove, 124f, 1f, 3.2f, "Mill Cottage", CoastalUse.Cottage, 6f, 5f, 2.3f, 40f, CoastalRoofForm.Gable, CoastalRoofCover.Slate, 90, CoastalState.Sound));
        var back = plan.Way(Back);
        for (int i = 0; i < 3; i++)
            Add(plan, Fronting(back, 33f + 4.8f * i, 1f, 1.0f, $"Back Row {i + 1}", CoastalUse.Cottage, 4.8f, 4.6f, 2f, 42f, CoastalRoofForm.Gable, CoastalRoofCover.Thatch, 190 + 7 * i, i == 1 ? CoastalState.Tumbledown : CoastalState.Patched));
        Add(plan, Fronting(back, 50.5f, 1f, 1.3f, "Back Row 4", CoastalUse.Cottage, 5f, 4.8f, 2f, 42f, CoastalRoofForm.Gable, CoastalRoofCover.Thatch, 170, CoastalState.Weathered));
        Add(plan, Fronting(back, 55.5f, 1f, 1.3f, "Back Row 5", CoastalUse.Cottage, 5f, 4.8f, 2.1f, 40f, CoastalRoofForm.HalfHipped, CoastalRoofCover.Thatch, 165, CoastalState.Weathered));
        Add(plan, Fronting(back, 77f, 1f, 1.6f, "Pound Cottage", CoastalUse.Cottage, 6f, 5f, 2.2f, 40f, CoastalRoofForm.Gable, CoastalRoofCover.Slate, 100, CoastalState.Sound));
        Add(plan, Fronting(back, 12f, -1f, 1.5f, "Barking House", CoastalUse.BarkingHouse, 7f, 5f, 2.6f, 35f, CoastalRoofForm.Gable, CoastalRoofCover.Slate, 90, CoastalState.Weathered));
        Add(plan, Fronting(back, 4.5f, -1f, 1.2f, "Tar Shed", CoastalUse.Store, 4f, 3f, 2f, 18f, CoastalRoofForm.LeanTo, CoastalRoofCover.Boards, 40, CoastalState.Patched));
        Add(plan, Placed("Net Loft", CoastalUse.NetLoft, new(310.5f, 172.8f), new(0f, -1f), 10f, 5f, 4.2f, 38f, CoastalRoofForm.Gable, CoastalRoofCover.Slate, 110, CoastalState.Weathered, 2));

        var water = plan.Way(Water);
        Add(plan, Fronting(water, 12f, -1f, 2.4f, "Dune Cottage", CoastalUse.Cottage, 6.5f, 5f, 2.1f, 45f, CoastalRoofForm.Gable, CoastalRoofCover.Thatch, 210, CoastalState.Patched));
        Add(plan, Fronting(water, 27f, -1f, 2.4f, "Ferry Cottage", CoastalUse.Cottage, 6f, 4.8f, 2.1f, 45f, CoastalRoofForm.Gable, CoastalRoofCover.Thatch, 170, CoastalState.Weathered));
        Add(plan, Fronting(water, 47f, -1f, 2.6f, "Sand Cottage", CoastalUse.Cottage, 7f, 5f, 2.2f, 42f, CoastalRoofForm.HalfHipped, CoastalRoofCover.Thatch, 140, CoastalState.Weathered));

        var hill = plan.Way(Hill);
        Add(plan, Fronting(hill, 21f, -1f, 2.2f, "Gull House", CoastalUse.Cottage, 8.5f, 5.6f, 4.8f, 35f, CoastalRoofForm.Gable, CoastalRoofCover.Slate, 70, CoastalState.Sound, 2, CoastalFloorRule.Front, -7f));
        Add(plan, Fronting(hill, 49f, -1f, 6f, "Hill House", CoastalUse.Cottage, 9f, 6f, 4.8f, 35f, CoastalRoofForm.Hipped, CoastalRoofCover.Slate, 50, CoastalState.Sound, 2, CoastalFloorRule.Front));
        Add(plan, Fronting(hill, 80f, -1f, 2.5f, "Long House", CoastalUse.Cottage, 14f, 5.4f, 2.6f, 40f, CoastalRoofForm.Gable, CoastalRoofCover.Thatch, 130, CoastalState.Weathered, 1, CoastalFloorRule.Front));

        Add(plan, Fronting(hill, 80f, 1f, 2.4f, "Long House barn", CoastalUse.Barn, 9f, 5.5f, 3.2f, 40f, CoastalRoofForm.Gable, CoastalRoofCover.Thatch, 150, CoastalState.Weathered));

        Add(plan, Placed("South Cellar", CoastalUse.FishCellar, new(308f, 147.5f), new(0f, 1f), 12f, 6f, 5f, 32f, CoastalRoofForm.Gable, CoastalRoofCover.Slate, 140, CoastalState.Weathered, 2, CoastalFloorRule.High));
        Add(plan, Placed("East Cellar", CoastalUse.FishCellar, new(321.5f, 162f), new(-1f, 0f), 12f, 6f, 4.6f, 32f, CoastalRoofForm.Gable, CoastalRoofCover.Slate, 160, CoastalState.Patched, 2, CoastalFloorRule.High));
        Add(plan, Placed("Boat House", CoastalUse.BoatHouse, new(290f, 148f), new(-0.35f, -0.94f), 5.2f, 9f, 2.6f, 40f, CoastalRoofForm.Gable, CoastalRoofCover.Boards, 60, CoastalState.Patched, 1, CoastalFloorRule.High));

        Add(plan, Placed("Headland House", CoastalUse.House, new(362f, 194f), new(0.6f, 0.8f), 12f, 8.5f, 5.4f, 30f, CoastalRoofForm.Hipped, CoastalRoofCover.Slate, 40, CoastalState.Sound, 2));
        Add(plan, Placed("Headland House coach house", CoastalUse.Stable, new(375f, 212f), new(-0.8f, 0.6f), 8f, 5.5f, 3.2f, 35f, CoastalRoofForm.Gable, CoastalRoofCover.Slate, 40, CoastalState.Sound));
    }

    static void Plots(CoastalVillagePlan plan)
    {
        var cove = plan.Way(Cove);
        foreach (var b in plan.buildings)
        {
            if (b.use != CoastalUse.Cottage && b.use != CoastalUse.Alehouse) continue;
            bool hill = b.rule == CoastalFloorRule.Front;
            float deep = hill ? 9f + 4f * (Jitter(b.at, 961) * 0.5f + 0.5f) : Reach(plan, b);
            float wide = Joined(plan, b) ? b.width - 0.1f : b.width + 0.6f + 2.2f * (Jitter(b.at, 962) * 0.5f + 0.5f);
            float slide = (wide - b.width) * 0.5f * Jitter(b.at, 963);
            var middle = b.at + b.Along * slide + b.Back * (b.depth * 0.5f + b.apron + deep * 0.5f);
            if (Overlaps(Rect(middle, b.Along, wide, deep), plan))
            {
                wide = b.width - 0.1f;
                slide = 0f;
                middle = b.at + b.Back * (b.depth * 0.5f + b.apron + deep * 0.5f);
            }
            var kind = hill ? CoastalBound.DryStoneWall : b.use == CoastalUse.Alehouse ? CoastalBound.Wattle : CoastalBound.HedgeBank;
            var plot = new CoastalPlot
            {
                name = b.name + " garden",
                owner = b.name,
                use = CoastalPlotUse.Garden,
                corners = Rect(middle, b.Along, wide, deep),
                bounds = new[] { kind, kind, kind, CoastalBound.Open },
                high = new[] { 1.1f, 1.1f, 1.1f, 0f },
            };
            if (!hill)
            {
                plan.plots.Add(plot);
                continue;
            }
            int steps = Mathf.CeilToInt(deep / TerraceDeepest);
            for (int k = 0; k < steps; k++)
            {
                var m = b.at + b.Along * slide + b.Back * (b.depth * 0.5f + b.apron + deep * (k + 0.5f) / steps);
                plan.plots.Add(new CoastalPlot
                {
                    name = $"{b.name} garden {k + 1}",
                    owner = b.name,
                    use = CoastalPlotUse.Garden,
                    corners = Rect(m, b.Along, wide, deep / steps),
                    bounds = new[] { kind, kind, k == 0 ? CoastalBound.Open : kind, k == 0 ? CoastalBound.Open : kind },
                    high = new[] { 1.1f, 1.1f, 1.1f, 1.1f },
                    pad = new CoastalPad(),
                });
            }
        }
        var back = plan.Way(Back);
        plan.plots.Add(new CoastalPlot
        {
            name = "Drying Green",
            owner = "Back Row",
            use = CoastalPlotUse.Yard,
            corners = Between(back, cove, 62f, 71f, 1f),
            bounds = new[] { CoastalBound.Open, CoastalBound.DryStoneWall, CoastalBound.Gate, CoastalBound.DryStoneWall },
            high = new[] { 0f, 0.9f, 0.9f, 0.9f },
        });

        var hillHouse = plan.Building("Hill House");
        var along = hillHouse.Along;
        var ahead = hillHouse.front;
        float hw = hillHouse.width * 0.5f + 0.8f, near = hillHouse.depth * 0.5f + hillHouse.apron, far = hillHouse.depth * 0.5f + 5.4f;
        plan.plots.Add(new CoastalPlot
        {
            name = "Hill House front garden",
            owner = "Hill House",
            use = CoastalPlotUse.Garden,
            corners = new[]
            {
                hillHouse.at + along * hw + ahead * near, hillHouse.at + along * hw + ahead * far, hillHouse.at + along * 0.7f + ahead * far,
                hillHouse.at - along * 0.7f + ahead * far, hillHouse.at - along * hw + ahead * far, hillHouse.at - along * hw + ahead * near,
            },
            bounds = new[] { CoastalBound.DryStoneWall, CoastalBound.DryStoneWall, CoastalBound.Gate, CoastalBound.DryStoneWall, CoastalBound.DryStoneWall, CoastalBound.Open },
            high = new[] { 0.9f, 0.9f, 0.9f, 0.9f, 0.9f, 0f },
        });
        plan.plots.Add(new CoastalPlot
        {
            name = Yard,
            owner = "Barking House",
            use = CoastalPlotUse.Yard,
            corners = new Vector2[] { new(305f, 184f), new(314f, 184.5f), new(315f, 198f), new(305.5f, 199f) },
            bounds = new[] { CoastalBound.Open, CoastalBound.DryStoneWall, CoastalBound.DryStoneWall, CoastalBound.Open },
            high = new[] { 0f, 1.2f, 1.2f, 0f },
        });
        plan.plots.Add(new CoastalPlot
        {
            name = "Cellar Court",
            owner = "South Cellar",
            use = CoastalPlotUse.Court,
            corners = new Vector2[] { new(303.5f, 151.5f), new(318f, 151.5f), new(318f, 169.5f), new(303.5f, 169.5f) },
            bounds = new[] { CoastalBound.Open, CoastalBound.Open, CoastalBound.Open, CoastalBound.Open },
            high = new[] { 0f, 0f, 0f, 0f },
        });
        plan.plots.Add(new CoastalPlot
        {
            name = "Headland House grounds",
            owner = "Headland House",
            use = CoastalPlotUse.Grounds,
            corners = new Vector2[] { new(350f, 178f), new(371f, 176f), new(380f, 196f), new(381f, 222f), new(366f, 226f), new(352f, 202f), new(351.6f, 193.5f), new(351.4f, 188f) },
            bounds = new[] { CoastalBound.MortaredWall, CoastalBound.MortaredWall, CoastalBound.HedgeBank, CoastalBound.Gate, CoastalBound.MortaredWall, CoastalBound.MortaredWall, CoastalBound.Gate, CoastalBound.MortaredWall },
            high = new[] { 1.8f, 1.8f, 1.4f, 1.4f, 1.8f, 1.8f, 1.4f, 1.8f },
        });
    }

    static void Works(CoastalVillagePlan plan)
    {
        plan.works.Add(new CoastalWork { name = "Slipway", kind = CoastalWorkKind.Slipway, points = new Vector2[] { new(297f, 137.5f), new(284.5f, 100f) }, width = 4f });
        plan.works.Add(new CoastalWork { name = "Capstan", kind = CoastalWorkKind.Capstan, points = new Vector2[] { new(298f, 141.5f) }, width = 1.6f, facing = new Vector2(-0.35f, -0.94f) });
        Boat(plan, "Seine Boat", new(288.5f, 128f), 9.5f, 2.6f, new(0.25f, 0.97f));
        Boat(plan, "Gig", new(304.5f, 130f), 7f, 1.8f, new(0.45f, 0.89f));
        Boat(plan, "Crabber", new(300f, 124.2f), 5.5f, 1.9f, new(0.15f, 0.99f));
        Boat(plan, "Punt", new(285f, 137.5f), 4f, 1.4f, new(0.5f, 0.87f));
        plan.works.Add(new CoastalWork { name = "Net Rack by the court", kind = CoastalWorkKind.NetRack, points = new Vector2[] { new(310f, 180f), new(322f, 182f) }, width = 0.4f });
        plan.works.Add(new CoastalWork { name = "Net Rack on the green", kind = CoastalWorkKind.NetRack, points = new Vector2[] { new(270f, 222f), new(264f, 226.5f) }, width = 0.4f });
        var withy = plan.Way(WithyOpe);
        plan.works.Add(new CoastalWork { name = WithyOpe + " dipping place", kind = CoastalWorkKind.DippingPlace, points = new[] { withy.points[1], withy.points[1] + (withy.points[1] - withy.points[0]).normalized * 2f }, width = 1.4f });
        plan.works.Add(new CoastalWork { name = "Footbridge", kind = CoastalWorkKind.Footbridge, points = new[] { plan.Way(RowOpe).points[^1], Crossing(plan.ground, plan.Way(RowOpe)) }, width = 1.2f });
        plan.works.Add(new CoastalWork { name = "Spring", kind = CoastalWorkKind.Spring, points = new Vector2[] { new(222f, 256f) }, width = 1f });
        plan.works.Add(new CoastalWork { name = "Wrack Heap", kind = CoastalWorkKind.Kelp, points = new Vector2[] { new(312f, 137f) }, width = 3f });
    }

    static readonly (CoastalClutterKind kind, int most)[] ByCottage =
    {
        (CoastalClutterKind.Woodpile, 1), (CoastalClutterKind.WaterButt, 1), (CoastalClutterKind.LobsterPots, 6), (CoastalClutterKind.Nets, 1),
        (CoastalClutterKind.WashingLine, 1), (CoastalClutterKind.Bench, 1), (CoastalClutterKind.Oars, 2), (CoastalClutterKind.CrabPots, 4), (CoastalClutterKind.Floats, 12),
    };

    static void Clutter(CoastalVillagePlan plan)
    {
        int k = 0;
        foreach (var b in plan.buildings)
        {
            if (b.use != CoastalUse.Cottage && b.use != CoastalUse.Alehouse) continue;
            int many = 2 + (int)((Jitter(b.at, 901) * 0.5f + 0.5f) * 2.99f);
            for (int i = 0; i < many; i++)
            {
                var (kind, most) = ByCottage[(k++ * 5 + (int)((Jitter(b.at, 902 + i) * 0.5f + 0.5f) * 3f)) % ByCottage.Length];
                bool front = kind == CoastalClutterKind.Bench || kind == CoastalClutterKind.LobsterPots || kind == CoastalClutterKind.Oars;
                float side = (i % 2 == 0 ? 1f : -1f) * (b.width * 0.5f - 0.7f) * (0.4f + 0.6f * (Jitter(b.at, 910 + i) * 0.5f + 0.5f));
                var at = b.at + b.Along * side + (front ? b.front * (b.depth * 0.5f + 0.7f) : b.Back * (b.depth * 0.5f + b.apron + 1.2f));
                if (!Clear(plan, ref at, b.Along)) continue;
                int count = 1 + (int)((Jitter(at, 920) * 0.5f + 0.5f) * (most - 0.01f));
                plan.clutter.Add(new CoastalClutter(kind, at, Jitter(at, 921) * 180f, count));
            }
        }
        Pile(plan, CoastalClutterKind.LobsterPots, new(301.5f, 154f), 3, 8);
        Pile(plan, CoastalClutterKind.LobsterPots, new(308f, 140.5f), 4, 6);
        Pile(plan, CoastalClutterKind.Barrels, new(315.5f, 154f), 4, 3);
        Pile(plan, CoastalClutterKind.Barrels, new(316f, 165f), 2, 4);
        Pile(plan, CoastalClutterKind.FishBoxes, new(306.5f, 154.5f), 3, 5);
        Pile(plan, CoastalClutterKind.Nets, new(311f, 168.5f), 2, 1);
        Pile(plan, CoastalClutterKind.Floats, new(313f, 170f), 1, 20);
        Pile(plan, CoastalClutterKind.RopeCoil, new(297.5f, 141f), 2, 1);
        Pile(plan, CoastalClutterKind.Anchor, new(295f, 138f), 1, 1);
        Pile(plan, CoastalClutterKind.TarPot, new(296f, 151.5f), 1, 1);
        Pile(plan, CoastalClutterKind.OldBoat, new(288f, 156f), 1, 1);
        Pile(plan, CoastalClutterKind.Oars, new(297f, 152.5f), 2, 3);
        Pile(plan, CoastalClutterKind.Mast, new(290.5f, 152f), 1, 2);
        Pile(plan, CoastalClutterKind.Barrow, new(302f, 145f), 1, 1);
        Pile(plan, CoastalClutterKind.Midden, new(297f, 194f), 1, 1);
        Pile(plan, CoastalClutterKind.Cart, new(267f, 213.5f), 1, 1);
        Pile(plan, CoastalClutterKind.Bench, new(262f, 213f), 1, 1);
        Pile(plan, CoastalClutterKind.Barrels, new(259f, 211f), 2, 2);
        Pile(plan, CoastalClutterKind.Cart, new(372f, 218f), 1, 1);
        Pile(plan, CoastalClutterKind.Woodpile, new(378f, 208f), 1, 1);
        Pile(plan, CoastalClutterKind.Ladder, new(321f, 154f), 1, 1);
        Pile(plan, CoastalClutterKind.Copper, new(308f, 190f), 1, 1);
        Pile(plan, CoastalClutterKind.BarkStack, new(311.5f, 195.5f), 2, 1);
        Pile(plan, CoastalClutterKind.Barrels, new(312f, 188f), 3, 2);
        Pile(plan, CoastalClutterKind.Nets, new(307f, 197.5f), 2, 1);
        Pile(plan, CoastalClutterKind.Woodpile, new(313.5f, 192f), 1, 1);
        Pile(plan, CoastalClutterKind.OldBoat, new(318.5f, 191f), 1, 1);
        Pile(plan, CoastalClutterKind.TarPot, new(292f, 191f), 1, 1);
    }

    static bool Clear(CoastalVillagePlan plan, ref Vector2 at, Vector2 along)
    {
        for (int k = 0; k < 9; k++)
        {
            var p = at + along * ((k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 1.2f);
            bool free = plan.buildings.TrueForAll(o => !Inside(Rect(o.at, o.Along, o.width + 0.8f, o.depth + 0.8f), p));
            free &= plan.ways.TrueForAll(w => w.From(p) > w.half + 0.2f);
            if (!free) continue;
            at = p;
            return true;
        }
        return false;
    }

    static void Pile(CoastalVillagePlan plan, CoastalClutterKind kind, Vector2 at, int places, int count)
    {
        for (int i = 0; i < places; i++)
        {
            var place = at + new Vector2(Jitter(at, 930 + i), Jitter(at, 940 + i)) * 1.2f;
            if (Clear(plan, ref place, Vector2.right)) plan.clutter.Add(new CoastalClutter(kind, place, Jitter(at, 950 + i) * 180f, count));
        }
    }

    static void Boat(CoastalVillagePlan plan, string name, Vector2 at, float length, float beam, Vector2 facing)
    {
        var f = facing.normalized;
        plan.works.Add(new CoastalWork { name = name, kind = CoastalWorkKind.Boat, points = new[] { at - f * (length * 0.5f), at + f * (length * 0.5f) }, width = beam, length = length, facing = f });
    }

    static void Outbuildings(CoastalVillagePlan plan)
    {
        var homes = plan.buildings.FindAll(b => b.use == CoastalUse.Cottage || b.use == CoastalUse.Alehouse);
        foreach (var b in homes)
        {
            bool forced = b.name == "Hill House";
            if (forced || Jitter(b.at, 971) > -0.1f)
            {
                float wide = Mathf.Min(b.width - 1f, 2.4f + 1.2f * (Jitter(b.at, 972) * 0.5f + 0.5f));
                float slide = (b.width - wide) * 0.5f * Jitter(b.at, 973);
                var lean = Placed(b.name + (forced || Jitter(b.at, 974) > 0f ? " wash-house" : " lean-to"), forced || Jitter(b.at, 974) > 0f ? CoastalUse.WashHouse : CoastalUse.Store,
                    b.at + b.Along * slide + b.Back * (b.depth * 0.5f + 1f), b.front, wide, 2f, 1.9f, 20f, CoastalRoofForm.LeanTo, Jitter(b.at, 975) > 0.3f ? CoastalRoofCover.Slate : CoastalRoofCover.Boards, b.age - 20, b.state);
                lean.apron = 0.3f;
                lean.standing = b.standing;
                lean.pad = Shape(plan.ground, lean.name, Rect(lean.at, lean.Along, lean.width + 0.6f, lean.depth + 0.6f), b.pad.level);
                Add(plan, lean);
            }
            CoastalPlot garden = null;
            float farthest = -1f;
            foreach (var p in plan.plots)
            {
                if (p.owner != b.name || p.use != CoastalPlotUse.Garden) continue;
                float off = Vector2.Distance(b.at, (p.corners[0] + p.corners[2]) * 0.5f);
                if (off <= farthest) continue;
                farthest = off;
                garden = p;
            }
            if (garden == null || Jitter(b.at, 976) < -0.15f) continue;
            var far = (garden.corners[0] + garden.corners[1]) * 0.5f;
            bool sty = Jitter(b.at, 977) > 0.2f;
            float w = sty ? 2.6f : 1.3f, d = sty ? 2.2f : 1.3f;
            var at = far + b.front * (d * 0.5f + 0.4f) + b.Along * ((Vector2.Distance(garden.corners[0], garden.corners[1]) * 0.5f - w * 0.5f - 0.4f) * (Jitter(b.at, 978) > 0f ? 1f : -1f));
            var small = Placed(b.name + (sty ? " pigsty" : " privy"), sty ? CoastalUse.Pigsty : CoastalUse.Privy, at, b.front, w, d, sty ? 1.4f : 1.9f, 20f, CoastalRoofForm.LeanTo, sty ? CoastalRoofCover.Slate : CoastalRoofCover.Boards, b.age - 30, b.state);
            small.apron = 0.3f;
            small.standing = b.standing;
            Add(plan, small);
        }
        foreach (var b in plan.buildings)
            if (b.pad == null) b.pad = PadFor(plan.ground, b);
    }

    static bool Joined(CoastalVillagePlan plan, CoastalBuilding b)
    {
        foreach (var o in plan.buildings)
        {
            if (o == b) continue;
            var d = o.at - b.at;
            if (Mathf.Abs(Vector2.Dot(d, b.front)) < 0.5f && Mathf.Abs(Mathf.Abs(Vector2.Dot(d, b.Along)) - (b.width + o.width) * 0.5f) < 0.5f) return true;
        }
        return false;
    }

    static bool Overlaps(Vector2[] corners, CoastalVillagePlan plan)
    {
        bool any = false;
        Over(corners, 0f, p =>
        {
            foreach (var o in plan.plots) any |= Inside(o.corners, p);
        });
        return any;
    }

    static void Stand(CoastalVillagePlan plan)
    {
        foreach (var b in plan.buildings)
            b.standing = b.use == CoastalUse.House ? CoastalStanding.Gentry : System.Array.IndexOf(BetterHomes, b.name) >= 0 ? CoastalStanding.Better : System.Array.IndexOf(MiddlingHomes, b.name) >= 0 ? CoastalStanding.Middling : CoastalStanding.Poor;
    }

    static readonly string[] BetterHomes = { "Gull House", "Hill House", "Headland House coach house" };
    static readonly string[] MiddlingHomes = { "The Pilchard", "Stream Cottage", "Withy Cottage", "Mill Cottage", "Sand Cottage", "Pound Cottage", "Long House", "Long House barn" };

    static float Reach(CoastalVillagePlan plan, CoastalBuilding b)
    {
        float from = b.depth * 0.5f + b.apron;
        float reach = 0f;
        for (float d = 0.5f; d <= GardenLongest; d += 0.5f)
        {
            var p = b.at + b.Back * (from + d);
            bool stop = StreamBeside(plan.ground, p, out float off) > float.NegativeInfinity && off < GardenFromStream;
            stop |= Ground(plan.ground, p) - b.pad.level > GardenRise;
            foreach (var w in plan.ways) stop |= w.From(p) < w.half + 0.6f;
            foreach (var o in plan.buildings) stop |= o != b && Inside(o.pad.corners, p);
            if (stop) break;
            reach = d;
        }
        return Mathf.Max(GardenShortest, reach - 0.8f * (Jitter(b.at, 964) * 0.5f + 0.5f));
    }

    static Vector2[] Between(CoastalWay way, CoastalWay other, float from, float to, float setback)
    {
        var a = way.At(from, out var da);
        var b = way.At(to, out var db);
        var na = new Vector2(-da.y, da.x);
        var nb = new Vector2(-db.y, db.x);
        return new[] { a + na * setback, b + nb * setback, Reaching(other, b + nb * setback, nb), Reaching(other, a + na * setback, na) };
    }

    static Vector2 Reaching(CoastalWay other, Vector2 from, Vector2 toward)
    {
        var p = from;
        for (float t = 0f; t < 40f; t += 0.25f)
        {
            p = from + toward * t;
            if (other.From(p) < other.half + 0.6f) break;
        }
        return p;
    }

    static void Way(CoastalVillagePlan plan, string name, CoastalWayKind kind, CoastalWaySurface surface, float half, params Vector2[] points) =>
        plan.ways.Add(new CoastalWay { name = name, kind = kind, surface = surface, half = half, points = points });

    static void Add(CoastalVillagePlan plan, CoastalBuilding b) => plan.buildings.Add(b);

    static CoastalBuilding Fronting(CoastalWay way, float along, float side, float setback, string name, CoastalUse use, float width, float depth, float eaves, float pitch,
        CoastalRoofForm roof, CoastalRoofCover cover, int age, CoastalState state, int storeys = 1, CoastalFloorRule rule = CoastalFloorRule.Middle, float turn = 0f)
    {
        var p = way.At(along, out var d);
        var normal = new Vector2(-d.y, d.x) * side;
        float c = Mathf.Cos(turn * Mathf.Deg2Rad), s = Mathf.Sin(turn * Mathf.Deg2Rad);
        var front = new Vector2(-normal.x * c + normal.y * s, -normal.x * s - normal.y * c);
        return Placed(name, use, p + normal * (way.half + setback + depth * 0.5f), front, width, depth, eaves, pitch, roof, cover, age, state, storeys, rule);
    }

    static CoastalBuilding Placed(string name, CoastalUse use, Vector2 at, Vector2 front, float width, float depth, float eaves, float pitch,
        CoastalRoofForm roof, CoastalRoofCover cover, int age, CoastalState state, int storeys = 1, CoastalFloorRule rule = CoastalFloorRule.Middle) =>
        new()
        {
            name = name,
            use = use,
            at = at,
            front = front.normalized,
            width = width,
            depth = depth,
            eaves = eaves,
            pitch = pitch,
            roof = roof,
            cover = cover,
            age = age,
            state = state,
            storeys = storeys,
            rule = rule,
            walls = use == CoastalUse.House ? "dressed stone" : "rubble stone, limewashed",
        };
}
