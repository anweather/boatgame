using System.Collections.Generic;
using UnityEngine;

// Resting places (L16; GLOSSARY: resting place; the user: "sit on little stones, maybe sleep on a bed in a hut and pass time"): the places the village already lays that a player can sit or lie on, worked out from the village's and the huts' own recipes (the four logs round the fire, two sitters on each, all facing the same way round, the bench by the shelter, the three sleeping mats in each hut and every mat in the village's other rooms (C149: the long houses, VillageHomes), the dock's edges and its head's end, and the flat stones by the fire and on the beach where the village's homes are laid, #638) and a boat's thwarts from its design: where each is, which way one faces on it, sitting or lying, and how many it takes. The same for the same seed (D2). An empty hand that meets one in reach settles you on its nearest free spot; moving the feet stands you up as it always did (Rest). Village lays the logs, the bench and the mats by the same numbers (Land/VillageLayout); RestingPlacesTests (core) proves it.
public static class RestingPlaces
{
    public enum Kind { FireLog, Bench, Bed, DockEdge, DockHead, Thwart, Stone }

    public const float BedHips = 0.2f, EdgeApart = 1f, PostClear = 0.6f, BellClear = 0.7f, HeadCorner = 0.6f, StoneFlat = 0.8f;
    public const float ThwartsApart = 1.4f, ThwartsShare = 0.6f;
    public const float Apart = 0.7f, Room = 0.45f, Reach = 2f, LooksWithin = 35f;

    public readonly struct Place
    {
        public readonly Kind kind;
        public readonly Vector3 at;
        public readonly float facing;
        public readonly Rest.Pose pose;
        public readonly int takes, hut;

        public Place(Kind kind, Vector3 at, float facing, Rest.Pose pose, int takes, int hut = -1)
        {
            this.kind = kind;
            this.at = at;
            this.facing = facing;
            this.pose = pose;
            this.takes = takes;
            this.hut = hut;
        }

        public Vector3 Way => Quaternion.Euler(0f, facing, 0f) * Vector3.forward;
        public Vector3 Along => Quaternion.Euler(0f, facing + 90f, 0f) * Vector3.forward;
        public Vector3 Spot(int k) => at + Along * ((k - (takes - 1) * 0.5f) * Apart);
        public bool Edge => kind != Kind.Bed && kind != Kind.Thwart;
        public bool Lying => pose == Rest.Pose.Lying;
        public int Code => Rest.Code(pose, Edge);
    }

    public readonly struct Seat
    {
        public readonly int place, spot;
        public readonly Vector3 at;
        public readonly float facing;
        public readonly Rest.Pose pose;
        public readonly bool edge;

        public Seat(int place, int spot, Place p)
        {
            this.place = place;
            this.spot = spot;
            at = p.Spot(spot);
            facing = p.facing;
            pose = p.pose;
            edge = p.Edge;
        }
    }

    static Vector3 Ahead(float yaw) => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

    public static List<Place> Of(int seed, float deck = VillageLayout.DeckUp, float dockWide = VillageLayout.DockWide)
    {
        var places = new List<Place>();
        var plan = IslandPlan.Home(seed);
        if (plan.villageRound <= 0f) return places;
        var middle = new Vector3(plan.village.x, plan.villageLevel, plan.village.y);
        var toSea = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y);
        float facing = Mathf.Atan2(toSea.x, toSea.z) * Mathf.Rad2Deg;
        FireLogs(places, middle, facing);
        places.Add(new Place(Kind.Bench, middle + Ahead(facing + 90f) * VillageLayout.BenchOut + Ahead(facing - 90f) * (VillageLayout.BenchDeep * 0.5f - Rest.EdgeIn) + Vector3.up * VillageLayout.BenchTop, facing - 90f, Rest.Pose.Sitting, 3));
        var huts = HutPlan.All(seed, middle, facing);
        for (int i = 0; i < huts.Count; i++) Beds(places, seed, huts[i], i);
        if (VillageHomes.Laid?.Rooms(seed) is { } rooms)
            for (int k = 0; k < rooms.Count; k++)
                foreach (var (at, way) in rooms[k].beds)
                    places.Add(new Place(Kind.Bed, at, way, Rest.Pose.Lying, 1, huts.Count + k));
        Dock(places, plan, deck, dockWide, toSea, facing);
        if (VillageHomes.Laid?.Stones(seed) is { } stones)
            foreach (var s in stones) places.Add(OnStone(s));
        return places;
    }

    public static Place OnStone(SeatStone s) => new(Kind.Stone, s.top + s.Way * (s.along * StoneFlat - Rest.EdgeIn), s.facing, Rest.Pose.Sitting, 1);

    static void FireLogs(List<Place> places, Vector3 middle, float facing)
    {
        float top = VillageLayout.LogUp + VillageLayout.LogThick * 0.5f;
        for (int i = 0; i < VillageLayout.Logs; i++)
        {
            float a = VillageLayout.LogAngle(facing, i);
            var mid = middle + Ahead(a) * VillageLayout.LogOut + Vector3.up * top;
            float way = VillageLayout.LogSitsToward(facing, i);
            places.Add(new Place(Kind.FireLog, mid + Ahead(way) * (VillageLayout.LogThick * 0.5f - Rest.EdgeIn), way, Rest.Pose.Sitting, 2));
        }
    }

    static void Beds(List<Place> places, int seed, HutPlan.Hut h, int i)
    {
        if (h.beds != null)
        {
            foreach (var (at, way) in h.beds) places.Add(new Place(Kind.Bed, at, way, Rest.Pose.Lying, 1, i));
            return;
        }
        for (int m = 0; m < VillageLayout.BedsAHut; m++)
        {
            float a = VillageLayout.BedAngle(seed, h.doorTo, i, m);
            var at = VillageLayout.BedMiddle(h, a) + Ahead(a + 180f) * BedHips;
            at.y = VillageLayout.BedTop(h);
            places.Add(new Place(Kind.Bed, at, a + 180f, Rest.Pose.Lying, 1, i));
        }
    }

    static void Dock(List<Place> places, IslandPlan plan, float deck, float dockWide, Vector3 toSea, float facing)
    {
        var from = new Vector3(plan.dockFrom.x, deck, plan.dockFrom.y);
        float length = plan.dockLength;
        var side = Ahead(facing + 90f);
        float post = length * OwnRaftPlan.WalkPost;
        for (float z = EdgeApart; z <= length - EdgeApart * 0.5f; z += EdgeApart)
        {
            if (Mathf.Abs(z - post) < PostClear) continue;
            for (int s = -1; s <= 1; s += 2)
            {
                var edge = from + toSea * z + side * (s * dockWide * 0.5f);
                var below = edge + side * (s * Rest.EdgeReach * 0.5f);
                if (deck - plan.Height(new Vector2(below.x, below.z)) <= Rest.EdgeDrop) continue;
                places.Add(new Place(Kind.DockEdge, edge - side * (s * Rest.EdgeIn), facing + s * 90f, Rest.Pose.Sitting, 1));
            }
        }
        float half = OwnRaftPlan.HeadHalfWidth, end = length + VillageLayout.HeadLong;
        var bell = new Vector2(VillageLayout.BellAcross, length + VillageLayout.BellIn);
        for (float x = -half + HeadCorner + EdgeApart * 0.5f; x <= half - HeadCorner; x += EdgeApart)
        {
            if ((new Vector2(x, end - Rest.EdgeIn) - bell).magnitude < BellClear) continue;
            places.Add(new Place(Kind.DockHead, from + toSea * (end - Rest.EdgeIn) + side * x, facing, Rest.Pose.Sitting, 1));
        }
        for (float z = length + HeadCorner; z <= end - HeadCorner; z += EdgeApart)
            for (int s = -1; s <= 1; s += 2)
                places.Add(new Place(Kind.DockHead, from + toSea * z + side * (s * (half - Rest.EdgeIn)), facing + s * 90f, Rest.Pose.Sitting, 1));
    }

    public static List<Place> Thwarts(BoatDesign d)
    {
        var places = new List<Place>();
        if (d == null || d.rowers <= 0 || d.levels) return places;
        int n = d.rowers;
        float apart = Mathf.Min(ThwartsApart, d.WaterlineLength * ThwartsShare / n);
        for (int k = 0; k < n; k++)
            places.Add(new Place(Kind.Thwart, new Vector3(0f, 0f, (k - (n - 1) * 0.5f) * apart), 0f, Rest.Pose.Sitting, 1));
        return places;
    }

    public static bool Taken(Vector3 spot, IReadOnlyList<Vector3> others)
    {
        if (others == null) return false;
        foreach (var o in others)
            if (new Vector2(o.x - spot.x, o.z - spot.z).magnitude < Room && Mathf.Abs(o.y - spot.y) < 1f) return true;
        return false;
    }

    public static int FreeSpot(Place p, IReadOnlyList<Vector3> others)
    {
        for (int k = 0; k < p.takes; k++)
            if (!Taken(p.Spot(k), others)) return k;
        return -1;
    }

    public static bool Meets(IReadOnlyList<Place> places, Vector3 eye, Vector3 look, IReadOnlyList<Vector3> others, out Seat seat, float reach = Reach)
    {
        seat = default;
        float best = LooksWithin;
        bool found = false;
        if (places == null || look.sqrMagnitude < 1e-8f) return false;
        for (int i = 0; i < places.Count; i++)
            for (int k = 0; k < places[i].takes; k++)
            {
                var spot = places[i].Spot(k);
                var to = spot - eye;
                if (to.magnitude > reach || Taken(spot, others)) continue;
                float angle = Vector3.Angle(look, to);
                if (angle >= best) continue;
                best = angle;
                seat = new Seat(i, k, places[i]);
                found = true;
            }
        return found;
    }
}
