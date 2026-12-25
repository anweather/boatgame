using System.Collections.Generic;
using UnityEngine;

// Where the field village's parts lie (C145): its lanes, its plots along them and the buildings in each plot's own frame (u metres along its lane from the plot's start, v metres back from its front, q its turn: 0 the ridge along the lane and the door toward it, 90 the gable to the lane and the door along it), fixed data on the field ground.
public static partial class FieldVillage
{
    public const string TheLane = "the lane", MillLane = "mill lane", TheDrive = "the drive";
    public const string LaneLine = "lane", LaneHalf = "lane half", Brook = "brook", Green = "green", GreenReach = "green reach", GreenOak = "green oak", PathFrom = "path from", PathTo = "path to";
    public const float DoorRoom = 1.2f;

    static readonly Vector2[] millLane = { new(289f, 177f), new(285f, 152f), new(278f, 124f), new(273f, 98f), new(270f, 76f) };
    static readonly Vector2[] drive = { new(265f, 191f), new(268f, 214f), new(275f, 242f), new(283f, 266f), new(288f, 281f) };

    static void LayLanes(Plan plan)
    {
        var marks = plan.ground.Marks;
        plan.lanes.Add(new Lane { name = TheLane, kind = LaneKind.Lane, width = marks.NumberOf(LaneHalf) * 2f, line = SettlementSums.Curve(marks.LineOf(LaneLine), 12) });
        plan.lanes.Add(new Lane { name = MillLane, kind = LaneKind.Track, width = 3f, line = SettlementSums.Curve(millLane, 8) });
        plan.lanes.Add(new Lane { name = TheDrive, kind = LaneKind.Drive, width = 3.2f, line = SettlementSums.Curve(drive, 8) });
    }

    static float S(Lane lane, float x, float z) => lane.From(new Vector2(x, z));

    static Plot PlotOn(Plan plan, string name, Holder holder, Lane lane, float s0, float s1, float side, float front, float deepFrom, float deepTo, float bow, Bound frontKind, Bound left, Bound back, Bound right, float slideFrom = 0f, float slideTo = 0f)
    {
        var plot = new Plot { name = name, holder = holder, lane = lane, s0 = s0, s1 = s1, sideOf = side, front = front, deep = Mathf.Min(deepFrom, deepTo) };
        int m = Mathf.Max(1, Mathf.CeilToInt((s1 - s0) / 4f));
        var fronts = new List<Vector2>();
        var backs = new List<Vector2>();
        for (int k = 0; k <= m; k++)
        {
            float t = k / (float)m;
            float u = (s1 - s0) * t;
            fronts.Add(plot.Place(u, 0f));
            backs.Add(plot.Place(u + Mathf.Lerp(slideFrom, slideTo, t), Mathf.Lerp(deepFrom, deepTo, t) + bow * Mathf.Sin(t * Mathf.PI)));
        }
        backs.Reverse();
        var corners = new List<Vector2>(fronts);
        corners.AddRange(backs);
        plot.corners = corners.ToArray();
        plot.sides.Add(new Side(fronts.ToArray(), frontKind));
        plot.sides.Add(new Side(new[] { fronts[m], backs[0] }, right));
        plot.sides.Add(new Side(backs.ToArray(), back));
        plot.sides.Add(new Side(new[] { backs[m], fronts[0] }, left));
        plan.plots.Add(plot);
        return plot;
    }

    static void TheGreen(Plan plan, Lane lane)
    {
        var g = plan.ground.Marks.PointOf(Green);
        float reach = plan.ground.Marks.NumberOf(GreenReach);
        var ring = new List<Vector2>();
        for (int k = 0; k < 36; k++)
        {
            float a = k / 36f * Mathf.PI * 2f;
            var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            var at = g + dir * reach;
            at = g + dir * (reach + 2f * SettlementSums.Noise(at.x / 6f, at.y / 6f, 1107));
            for (int i = 0; i < 40 && lane.Off(at) < LaneFront; i++) at += dir * 0.5f;
            ring.Add(at);
        }
        float s0 = float.MaxValue, s1 = float.MinValue;
        foreach (var r in ring)
            if (lane.Off(r) < LaneFront + 1f)
            {
                s0 = Mathf.Min(s0, lane.From(r));
                s1 = Mathf.Max(s1, lane.From(r));
            }
        var plot = new Plot { name = "the green", holder = Holder.Green, lane = lane, s0 = s0, s1 = s1, sideOf = 1f, front = LaneFront, corners = ring.ToArray() };
        plot.sides.Add(new Side(ring.ToArray(), Bound.None));
        plan.plots.Add(plot);
    }

    static void LayPlots(Plan plan)
    {
        var lane = plan.LaneNamed(TheLane);
        var mill = plan.LaneNamed(MillLane);
        var drive = plan.LaneNamed(TheDrive);
        PlotOn(plan, "hill farm", Holder.Farm, lane, S(lane, 128f, 258f), S(lane, 182f, 228f), 1f, LaneFront, 58f, 66f, 5f, Bound.Picket, Bound.Hedge, Bound.Hedge, Bound.Hedge);
        PlotOn(plan, "lane farm", Holder.Farm, lane, S(lane, 162f, 230f), S(lane, 214f, 205f), -1f, LaneFront, 62f, 54f, -4f, Bound.Picket, Bound.Hedge, Bound.Hedge, Bound.Hedge);
        TheGreen(plan, lane);
        PlotOn(plan, "the croft", Holder.Croft, lane, S(lane, 186f, 226f), S(lane, 213f, 213f), 1f, LaneFront, 28f, 22f, 0f, Bound.Rails, Bound.None, Bound.Hedge, Bound.Rails, 0f, -12f);
        PlotOn(plan, "fork cottage 1", Holder.Cottage, lane, S(lane, 244f, 202f), S(lane, 254f, 198f), -1f, LaneFront, 19f, 21f, 0f, Bound.Picket, Bound.Hurdle, Bound.Hedge, Bound.None);
        PlotOn(plan, "fork cottage 2", Holder.Cottage, lane, S(lane, 254f, 198f), S(lane, 262f, 194f), -1f, LaneFront, 21f, 20f, 0f, Bound.Picket, Bound.Hurdle, Bound.Hedge, Bound.None);
        PlotOn(plan, "fork cottage 3", Holder.Cottage, lane, S(lane, 262f, 194f), S(lane, 272f, 188f), -1f, LaneFront, 20f, 17f, 0f, Bound.Picket, Bound.Hurdle, Bound.Hedge, Bound.Hurdle);
        PlotOn(plan, "the smithy", Holder.Smithy, lane, S(lane, 272f, 188f), S(lane, 286f, 179f), -1f, LaneFront, 17f, 14f, 0f, Bound.None, Bound.None, Bound.DryWall, Bound.None);
        PlotOn(plan, "row cottage 1", Holder.Cottage, lane, S(lane, 270f, 189f), S(lane, 279f, 184f), 1f, LaneFront, 18f, 20f, 0f, Bound.Picket, Bound.Picket, Bound.Hedge, Bound.Hurdle);
        PlotOn(plan, "row cottage 2", Holder.Cottage, lane, S(lane, 279f, 184f), S(lane, 287f, 179f), 1f, LaneFront, 20f, 22f, 0f, Bound.Picket, Bound.None, Bound.Hedge, Bound.Hurdle);
        PlotOn(plan, "row cottage 3", Holder.Cottage, lane, S(lane, 287f, 179f), S(lane, 297f, 172f), 1f, LaneFront, 22f, 19f, 0f, Bound.Picket, Bound.None, Bound.Hedge, Bound.Picket);
        PlotOn(plan, "brook farm", Holder.Farm, lane, S(lane, 300f, 168f), S(lane, 352f, 122f), -1f, LaneFront, 44f, 60f, 4f, Bound.Picket, Bound.Hedge, Bound.Hedge, Bound.Hedge, 31f, 0f);
        PlotOn(plan, "top farm", Holder.Farm, lane, S(lane, 318f, 158f), S(lane, 366f, 114f), 1f, LaneFront, 58f, 50f, 4f, Bound.Picket, Bound.Hedge, Bound.Hedge, Bound.Hedge);
        float end = mill.Length;
        PlotOn(plan, "mill row 1", Holder.Cottage, mill, end - 24f, end - 17f, -1f, TrackFront, 15f, 16f, 0f, Bound.Picket, Bound.Hedge, Bound.Hurdle, Bound.None);
        PlotOn(plan, "mill row 2", Holder.Cottage, mill, end - 17f, end - 10f, -1f, TrackFront, 16f, 15f, 0f, Bound.Picket, Bound.Hurdle, Bound.Hurdle, Bound.None);
        PlotOn(plan, "mill row 3", Holder.Cottage, mill, end - 10f, end - 3f, -1f, TrackFront, 15f, 12f, 0f, Bound.Picket, Bound.Hurdle, Bound.Hurdle, Bound.Hedge);
        PlotOn(plan, "mill cottage 4", Holder.Cottage, mill, end - 31f, end - 22f, 1f, TrackFront, 13f, 14f, 0f, Bound.Picket, Bound.Hedge, Bound.Hurdle, Bound.Hurdle);
        PlotOn(plan, "mill cottage 5", Holder.Cottage, mill, end - 22f, end - 13f, 1f, TrackFront, 14f, 15f, 0f, Bound.Picket, Bound.None, Bound.Hurdle, Bound.Hurdle);
        PlotOn(plan, "the mill", Holder.Mill, mill, end - 13f, end + 18f, 1f, TrackFront, 20f, 24f, 0f, Bound.None, Bound.Hurdle, Bound.Hedge, Bound.None);
        float top = drive.Length;
        PlotOn(plan, "the hall", Holder.Manor, drive, top - 22f, top + 58f, -1f, TrackFront, 68f, 62f, 6f, Bound.Wall, Bound.Wall, Bound.Wall, Bound.Wall);
    }

    static Building Put(Plan plan, string plot, Use use, float u, float v, float along, float across, float q, Age age, State state, string name = null)
    {
        var p = plan.PlotNamed(plot);
        p.Place(u, v, out var t, out var inward);
        float r = q * Mathf.Deg2Rad;
        var ridge = (t * Mathf.Cos(r) + inward * Mathf.Sin(r)).normalized;
        var face = (t * Mathf.Sin(r) - inward * Mathf.Cos(r)).normalized;
        float toFront = Mathf.Abs(Vector2.Dot(ridge, inward)) * along * 0.5f + Mathf.Abs(Vector2.Dot(face, inward)) * across * 0.5f;
        float centre = Mathf.Max(v, toFront + DoorRoom);
        var at = p.Place(u, centre);
        var b = new Building { name = name ?? $"{plot} {use.ToString().ToLowerInvariant()}", use = use, at = at, ridge = ridge, face = face, along = along, across = across, age = age, state = state, plot = p, setback = centre - toFront, behind = centre + toFront };
        Dress(b);
        Weathered(b);
        plan.buildings.Add(b);
        return b;
    }

    static void Dress(Building b)
    {
        (b.eaves, b.roof, b.cover, b.pitch, b.wall, b.open) = b.use switch
        {
            Use.Farmhouse => (4.6f, RoofForm.Gable, Cover.Thatch, 50f, WallOf.Stone, false),
            Use.Barn => (5.2f, RoofForm.Gable, Cover.Thatch, 50f, WallOf.Board, false),
            Use.Byre => (3f, RoofForm.Gable, Cover.Shingle, 40f, WallOf.Stone, false),
            Use.Stable => (3.2f, RoofForm.Gable, Cover.Shingle, 40f, WallOf.Stone, false),
            Use.Cartshed => (2.7f, RoofForm.Lean, Cover.Shingle, 22f, WallOf.Board, true),
            Use.Granary => (3f, RoofForm.Gable, Cover.Shingle, 42f, WallOf.Board, false),
            Use.Pigsty => (1.6f, RoofForm.Lean, Cover.Shingle, 20f, WallOf.Stone, false),
            Use.Henhouse => (1.8f, RoofForm.Lean, Cover.Shingle, 20f, WallOf.Board, false),
            Use.Cottage => (2.5f, RoofForm.Gable, Cover.Thatch, 52f, WallOf.Cob, false),
            Use.Smithy => (2.9f, RoofForm.Gable, Cover.Shingle, 38f, WallOf.Stone, true),
            Use.Mill => (6.8f, RoofForm.Gable, Cover.Shingle, 42f, WallOf.Stone, false),
            Use.MillHouse => (4.4f, RoofForm.Gable, Cover.Thatch, 50f, WallOf.Stone, false),
            Use.Manor => (6.6f, RoofForm.Hip, Cover.StoneSlate, 38f, WallOf.Stone, false),
            Use.CoachHouse => (4f, RoofForm.HalfHip, Cover.StoneSlate, 40f, WallOf.Stone, false),
            Use.Privy => (2f, RoofForm.Lean, Cover.Shingle, 20f, WallOf.Board, false),
            Use.Shelter => (2.4f, RoofForm.Lean, Cover.Shingle, 18f, WallOf.Board, true),
            _ => (2.2f, RoofForm.Lean, Cover.Shingle, 20f, WallOf.Board, true),
        };
    }

    static void Weathered(Building b)
    {
        int i = Mathf.RoundToInt(b.at.x * 10f), j = Mathf.RoundToInt(b.at.y * 10f);
        float older = b.age switch { Age.Old => 1f, Age.Young => -1f, _ => 0f };
        b.eaves *= 1f + 0.07f * Hashed(i, j, 1501) - 0.04f * older;
        b.pitch += 3f * Hashed(i, j, 1502) + (b.cover == Cover.Thatch ? 2.5f * older : 0f);
        b.sag = b.state switch { State.Sagging => 0.3f + 0.1f * Hashed(i, j, 1503), State.Worn => 0.08f, _ => 0f };
    }

    static void LayBuildings(Plan plan)
    {
        Put(plan, "hill farm", Use.Barn, 31f, 14f, 24f, 9f, 180f, Age.Old, State.Patched);
        Put(plan, "hill farm", Use.Byre, 14f, 30f, 16f, 6f, 90f, Age.Old, State.Worn);
        Put(plan, "hill farm", Use.Cartshed, 48f, 30f, 10f, 5f, 270f, Age.Middling, State.Sagging);
        Put(plan, "hill farm", Use.Farmhouse, 31f, 44f, 13f, 6.5f, 0f, Age.Old, State.Worn);
        Put(plan, "hill farm", Use.Pigsty, 55f, 16f, 5f, 3f, 270f, Age.Old, State.Patched);

        Put(plan, "the croft", Use.Shelter, 8f, 18f, 7f, 4f, 180f, Age.Middling, State.Worn);

        Put(plan, "lane farm", Use.Farmhouse, 12f, 4f, 12f, 6.5f, 180f, Age.Old, State.Worn);
        Put(plan, "lane farm", Use.Byre, 25.5f, 4f, 14f, 6f, 180f, Age.Old, State.Patched);
        Put(plan, "lane farm", Use.Barn, 44f, 14f, 20f, 9f, 270f, Age.Old, State.Worn);
        Put(plan, "lane farm", Use.Granary, 22f, 32f, 5f, 4f, 12f, Age.Young, State.Sound);
        Put(plan, "lane farm", Use.Henhouse, 8f, 31f, 4f, 2.5f, 80f, Age.Young, State.Worn);

        Put(plan, "fork cottage 1", Use.Cottage, 7.3f, 1f, 7f, 5f, 0f, Age.Old, State.Sagging);
        Put(plan, "fork cottage 2", Use.Cottage, 3.6f, 1f, 7f, 5f, 0f, Age.Old, State.Worn);
        Put(plan, "fork cottage 3", Use.Cottage, 5.5f, 2f, 6.5f, 4.5f, 90f, Age.Middling, State.Patched);
        Put(plan, "the smithy", Use.Smithy, 8f, 6f, 9f, 6f, 0f, Age.Old, State.Worn);
        Put(plan, "the smithy", Use.Woodshed, 3f, 13f, 4f, 2.5f, 180f, Age.Middling, State.Sagging);

        Put(plan, "row cottage 1", Use.Cottage, 5f, 9f, 7f, 4.5f, 4f, Age.Old, State.Worn);
        Put(plan, "row cottage 2", Use.Cottage, 4.4f, 1f, 8.2f, 5f, -3f, Age.Old, State.Patched);
        Put(plan, "row cottage 3", Use.Cottage, 4.5f, 2.5f, 7.5f, 5.5f, 6f, Age.Middling, State.Sound);
        Put(plan, "row cottage 3", Use.Woodshed, 9.7f, 3.5f, 2.6f, 4f, 6f, Age.Middling, State.Worn);

        Put(plan, "brook farm", Use.Farmhouse, 15.5f, 6f, 13f, 7f, 0f, Age.Old, State.Sound);
        Put(plan, "brook farm", Use.Barn, 39f, 14f, 22f, 9f, 180f, Age.Old, State.Worn);
        Put(plan, "brook farm", Use.Byre, 52f, 28f, 16f, 6f, 270f, Age.Middling, State.Worn);
        Put(plan, "brook farm", Use.Stable, 61f, 10f, 10f, 5.5f, 270f, Age.Middling, State.Patched);
        Put(plan, "brook farm", Use.Cartshed, 40f, 40f, 10f, 5f, 180f, Age.Young, State.Sound);

        Put(plan, "top farm", Use.Farmhouse, 36f, 8f, 12f, 6.5f, 8f, Age.Middling, State.Worn);
        Put(plan, "top farm", Use.Barn, 14f, 26f, 22f, 9f, 97f, Age.Old, State.Sagging);
        Put(plan, "top farm", Use.Byre, 34f, 36f, 14f, 6f, 172f, Age.Old, State.Patched);
        Put(plan, "top farm", Use.Pigsty, 44f, 26f, 5f, 3f, 255f, Age.Middling, State.Worn);
        Put(plan, "top farm", Use.Granary, 26f, 46f, 5f, 4f, 30f, Age.Young, State.Sound);

        Put(plan, "mill row 1", Use.Cottage, 3.5f, 1.5f, 7f, 4.5f, 0f, Age.Old, State.Sagging);
        Put(plan, "mill row 2", Use.Cottage, 3.5f, 1.5f, 7f, 4.5f, 0f, Age.Old, State.Worn);
        Put(plan, "mill row 3", Use.Cottage, 3.5f, 1.5f, 7f, 4.5f, 0f, Age.Old, State.Patched);
        Put(plan, "mill cottage 4", Use.Cottage, 4.5f, 1.5f, 7.5f, 4.5f, 0f, Age.Middling, State.Worn);
        Put(plan, "mill cottage 5", Use.Cottage, 4.5f, 2f, 7f, 4.5f, 0f, Age.Old, State.Patched);
        Put(plan, "the mill", Use.Mill, 22f, 7f, 13f, 8f, 90f, Age.Old, State.Worn).floorAtLeast = plan.ground.Water + 1.4f;
        Put(plan, "the mill", Use.MillHouse, 5f, 6f, 9f, 6f, 90f, Age.Middling, State.Sound);
        Put(plan, "the mill", Use.Cartshed, 12f, 17f, 7f, 4.5f, 180f, Age.Middling, State.Worn);

        Put(plan, "the hall", Use.Manor, 34f, 30f, 18f, 10f, 270f, Age.Young, State.Sound);
        Put(plan, "the hall", Use.CoachHouse, 12f, 10f, 12f, 6.5f, 0f, Age.Young, State.Sound);
        Put(plan, "the hall", Use.Stable, 12f, 32f, 10f, 5.5f, 90f, Age.Young, State.Sound);
    }

    static Yard YardIn(Plan plan, string plot, YardKind kind, float u0, float v0, float u1, float v1)
    {
        var p = plan.PlotNamed(plot);
        var y = new Yard { kind = kind, plot = p, v0 = v0, corners = new[] { p.Place(u0, v0), p.Place(u1, v0), p.Place(u1, v1), p.Place(u0, v1) } };
        plan.yards.Add(y);
        return y;
    }

    static readonly Dictionary<string, float> cartGates = new() { ["hill farm"] = 47f, ["lane farm"] = 36f, ["brook farm"] = 24.5f, ["top farm"] = 24f };

    static void LayYards(Plan plan)
    {
        YardIn(plan, "hill farm", YardKind.Farmyard, 18f, 20f, 44f, 39f);
        YardIn(plan, "hill farm", YardKind.Stackyard, 2f, 44f, 16f, 58f);
        YardIn(plan, "hill farm", YardKind.Orchard, 44f, 40f, 58f, 58f);
        YardIn(plan, "hill farm", YardKind.Garden, 22f, 49f, 40f, 58f);
        YardIn(plan, "the croft", YardKind.Paddock, 2f, 2f, 22f, 14f);
        YardIn(plan, "lane farm", YardKind.Farmyard, 16f, 12f, 38f, 26f);
        YardIn(plan, "lane farm", YardKind.Garden, 1f, 12f, 14f, 26f);
        YardIn(plan, "lane farm", YardKind.Paddock, 4f, 38f, 30f, 52f);
        YardIn(plan, "the smithy", YardKind.Apron, 0f, -0.5f, 14f, 2.5f);
        YardIn(plan, "brook farm", YardKind.Farmyard, 27f, 20f, 47f, 34f);
        YardIn(plan, "brook farm", YardKind.Orchard, 47f, 44f, 62f, 56f);
        YardIn(plan, "brook farm", YardKind.Stackyard, 54f, 32f, 66f, 42f);
        YardIn(plan, "top farm", YardKind.Farmyard, 22f, 16f, 44f, 28f);
        YardIn(plan, "top farm", YardKind.Garden, 28f, 0.5f, 46f, 3.5f);
        YardIn(plan, "top farm", YardKind.Stackyard, 4f, 40f, 24f, 54f);
        YardIn(plan, "the mill", YardKind.MillYard, 9f, 0.5f, 16f, 13f);
        YardIn(plan, "the hall", YardKind.Court, 6f, 14f, 22f, 26f);
        YardIn(plan, "the hall", YardKind.Garden, 24f, 2f, 44f, 14f);
        foreach (var p in plan.plots)
            if (p.holder == Holder.Cottage)
            {
                var home = plan.buildings.Find(b => b.plot == p && b.use == Use.Cottage);
                if (home.setback > 4f) YardIn(plan, p.name, YardKind.Garden, 0.5f, 0.5f, p.s1 - p.s0 - 0.5f, home.setback - 0.8f);
                if (p.deep - 1f > home.behind + 3f) YardIn(plan, p.name, YardKind.Garden, 0.5f, home.behind + 0.8f, p.s1 - p.s0 - 0.5f, Mathf.Min(p.deep - 1f, home.behind + 9f));
            }
    }

    static void LayWorks(Plan plan, ISettlementGround ground)
    {
        var green = ground.Marks.PointOf(Green);
        float floor = ground.Height(green.x, green.y);
        var pond = new List<Vector2>();
        var pondAt = green + new Vector2(4f, -7f);
        for (int k = 0; k < 14; k++)
        {
            float a = k / 14f * Mathf.PI * 2f;
            float r = 1f + 0.12f * Hashed(k, 0, 1451);
            pond.Add(pondAt + new Vector2(Mathf.Cos(a) * 6f * r, Mathf.Sin(a) * 4f * r));
        }
        plan.works.Add(new Work { kind = WorkKind.Pond, shape = pond.ToArray(), level = floor - 0.55f, closed = true });
        var lane = plan.LaneNamed(TheLane);
        var toLane = (lane.At(lane.From(pondAt)) - pondAt).normalized;
        plan.works.Add(new Work { kind = WorkKind.Wade, shape = new[] { pondAt + toLane * 2.5f, pondAt + toLane * 8.5f }, width = 3.5f, level = floor - 0.55f });
        var mill = plan.buildings.Find(b => b.use == Use.Mill);
        var wheel = mill.Local(0f, -mill.across * 0.5f - 1.2f);
        plan.works.Add(new Work { kind = WorkKind.WheelPit, shape = new[] { mill.Local(-3f, -mill.across * 0.5f - 0.2f), mill.Local(3f, -mill.across * 0.5f - 0.2f), mill.Local(3f, -mill.across * 0.5f - 2.2f), mill.Local(-3f, -mill.across * 0.5f - 2.2f) }, level = ground.Water - 0.6f, closed = true });
        plan.works.Add(new Work { kind = WorkKind.Leat, shape = new[] { new Vector2(196f, 50f), new Vector2(214f, 54f), new Vector2(232f, 60f), new Vector2(246f, 63f) }, width = 2f, level = ground.Water + 0.9f });
        var pondShape = new List<Vector2>();
        var millPond = new Vector2(250f, 64f);
        for (int k = 0; k < 12; k++)
        {
            float a = k / 12f * Mathf.PI * 2f;
            pondShape.Add(millPond + new Vector2(Mathf.Cos(a) * 7f, Mathf.Sin(a) * 4f));
        }
        plan.works.Add(new Work { kind = WorkKind.MillPond, shape = pondShape.ToArray(), level = ground.Water + 0.9f, closed = true });
        plan.works.Add(new Work { kind = WorkKind.Sluice, shape = new[] { millPond + new Vector2(6.5f, -1.5f), wheel }, width = 1.2f, level = ground.Water + 0.9f });
        var bend = wheel + new Vector2(6f, -4f);
        var outfall = bend;
        foreach (var b in SettlementSums.Curve(ground.Marks.LineOf(Brook), 12))
            if (Vector2.Distance(b, bend + new Vector2(4f, 0f)) < Vector2.Distance(outfall, bend + new Vector2(4f, 0f)) || outfall == bend) outfall = b;
        plan.works.Add(new Work { kind = WorkKind.Tailrace, shape = new[] { wheel, bend, outfall }, width = 1.8f, level = ground.Water });
        var smithy = plan.buildings.Find(b => b.use == Use.Smithy);
        plan.works.Add(new Work { kind = WorkKind.Forge, shape = new[] { smithy.Local(-2.5f, -1f), smithy.Local(-1f, -1f), smithy.Local(-1f, -2.5f), smithy.Local(-2.5f, -2.5f) }, closed = true });
    }

    static readonly (float x, float z, int count, float wide)[] hallClumps =
    {
        (-4f, -27f, 9, 9f), (-25f, -6f, 7, 6f), (21f, -12f, 6, 4f), (-22f, 18f, 2, 3f), (19f, 20f, 2, 2f), (5f, 28f, 1, 1f), (-30f, 14f, 1, 2f),
    };

    static void LayTrees(Plan plan)
    {
        var hall = plan.buildings.Find(b => b.use == Use.Manor);
        int n = 0;
        foreach (var (x, z, count, wide) in hallClumps)
            for (int k = 0; k < count; k++, n++)
            {
                var at = hall.Local(x + wide * Hashed(n, 1, 1461), z + wide * Hashed(n, 2, 1462));
                plan.trees.Add(new Tree(at, Hashed(n, 3, 1463) > 0.25f ? Wood.Beech : Wood.Lime, 18f + 5f * Hashed(n, 4, 1464)));
            }
        var drive = plan.LaneNamed(TheDrive);
        var foot = drive.Frame(4f, out var up);
        var across = new Vector2(-up.y, up.x);
        plan.trees.Add(new Tree(foot + across * 4.2f, Wood.Lime, 17f));
        plan.trees.Add(new Tree(foot - across * 4.4f + up * 1.5f, Wood.Lime, 16f));
        foreach (var y in plan.yards)
        {
            if (y.kind != YardKind.Orchard) continue;
            var a = y.corners[0];
            var u = y.corners[1] - a;
            var v = y.corners[3] - a;
            int nu = Mathf.Max(1, Mathf.FloorToInt(u.magnitude / 6f)), nv = Mathf.Max(1, Mathf.FloorToInt(v.magnitude / 6f));
            for (int i = 0; i < nu; i++)
                for (int j = 0; j < nv; j++)
                {
                    var at = a + u * ((i + 0.5f + 0.15f * Hashed(i, j, 1464)) / nu) + v * ((j + 0.5f + 0.15f * Hashed(i, j, 1465)) / nv);
                    plan.trees.Add(new Tree(at, Wood.Apple, 4.5f + 1.2f * Hashed(i, j, 1466)));
                }
        }
        var mill = plan.buildings.Find(b => b.use == Use.Mill);
        for (int k = 0; k < 5; k++) plan.trees.Add(new Tree(mill.at + new Vector2(-18f + 9f * k, -9f + 2f * Hashed(k, 4, 1467)), k % 2 == 0 ? Wood.Willow : Wood.Alder, 9f + 3f * Hashed(k, 5, 1468)));
        plan.trees.Add(new Tree(plan.buildings.Find(b => b.use == Use.Smithy).Local(7f, 4f), Wood.Ash, 14f));
    }
}
