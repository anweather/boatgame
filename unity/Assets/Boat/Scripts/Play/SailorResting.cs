using System.Collections.Generic;
using UnityEngine;

public partial class Sailor
{
    static List<RestingPlaces.Place> villagePlaces;
    static int placesSeed = int.MinValue;
    static IVillageHomes placesHomes;
    readonly List<Vector3> othersFeet = new();
    bool pointedPlace;

    public int RestingAt => own.restingAt;

    static readonly List<RestingPlaces.Place> noPlaces = new();
    static System.Threading.Tasks.Task<List<RestingPlaces.Place>> placesMaking;
    static int makingSeed;
    static IVillageHomes makingHomes;

    public static IReadOnlyList<RestingPlaces.Place> VillagePlaces
    {
        get
        {
            int seed = Islands.Instance != null ? Islands.Instance.seed : 1;
            var homes = VillageHomes.Laid;
            if (villagePlaces != null && seed == placesSeed && placesHomes == homes) return villagePlaces;
            if (placesMaking == null || makingSeed != seed || makingHomes != homes)
            {
                makingSeed = seed;
                makingHomes = homes;
                placesMaking = System.Threading.Tasks.Task.Run(() => RestingPlaces.Of(seed));
            }
            if (!placesMaking.IsCompleted) return villagePlaces != null && seed == placesSeed ? villagePlaces : noPlaces;
            villagePlaces = placesMaking.Status == System.Threading.Tasks.TaskStatus.RanToCompletion ? placesMaking.Result : new List<RestingPlaces.Place>();
            if (placesMaking.Exception != null) Debug.LogException(placesMaking.Exception.InnerException);
            placesSeed = seed;
            placesHomes = homes;
            placesMaking = null;
            return villagePlaces;
        }
    }

    public static bool InBed(Vector3 feet, Rest.Pose pose)
    {
        return pose == Rest.Pose.Lying && SailorSums.InBed(VillagePlaces, feet, pose);
    }

    public SleepingEyes Eyes { get; } = new();

    double worldWas;

    void Sleeps(float dt)
    {
        double world = GameClock.World;
        bool runsOn = SleepingEyes.RunsOn(world - worldWas, dt);
        worldWas = world;
        Eyes.Step(boat == null && !Knocked.Down && InBed(at, Pose), runsOn, dt);
    }

    Vector3 ducksWas;
    readonly OwnDuck duck = new();

    float Ducks()
    {
        float dt = GameClock.Step;
        var going = dt > 1e-4f ? (at - ducksWas) / dt : Vector3.zero;
        ducksWas = at;
        if (Pose == Rest.Pose.Up && !Swimming && !Flying && Climbing < 0) return duck.Step(standHeight, at, Vector3.ClampMagnitude(going, 6f), Overhead.Over, dt);
        duck.Up();
        return 0f;
    }

    void StandUp() => OwnRest.StandsUp(Numbers, own);

    public const float WakesLooking = -30f;

    public bool Lies => Pose == Rest.Pose.Lying;

    public bool Sits => Pose == Rest.Pose.Sitting;

    public bool Crouches => Pose == Rest.Pose.Crouched;

    public void WakeLying(Vector3 where, float facing)
    {
        Strand(where, facing);
        BodyYaw = facing;
        Pose = Rest.Pose.Lying;
        pitch = WakesLooking;
    }

    bool TakesRestingPlace(bool closed)
    {
        if (pointedPlace) LooseAt = null;
        pointedPlace = false;
        if (!HandsEmpty || view == null || LooseAt != null || Rest.Seated(Pose)) return false;
        othersFeet.Clear();
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) othersFeet.Add(c.Feet);
        Sleepers.Into(othersFeet);
        var eye = view.transform;
        var places = VillagePlaces;
        if (!RestingPlaces.Meets(places, eye.position, eye.forward, othersFeet, out var seat))
        {
            places = TownPlaces(at);
            if (places.Count == 0 && SittingTogether.On) places = LaidPlaces(at);
            if (places.Count == 0 || !RestingPlaces.Meets(places, eye.position, eye.forward, othersFeet, out seat)) return false;
        }
        LooseAt = seat.at;
        pointedPlace = true;
        if (!closed) return false;
        at = seat.at;
        OwnRest.Takes(Numbers, own, seat.facing, seat.pose, seat.edge, places == VillagePlaces ? seat.place : -1);
        transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "REST took the {0} at ({1:0.00}, {2:0.00}, {3:0.00}), {4}", places[seat.place].kind, at.x, at.y, at.z, Pose));
        return true;
    }

    void Settle(bool pressed, bool walking, bool free, System.Func<bool> sitHere, System.Func<bool> lieHere)
    {
        OwnRest.Settles(Numbers, own, Knocked, pressed, walking, Running, free, Carrying == 0, sitHere, lieHere);
    }

    Vector3 Way => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
    Vector3 HeadBack => Quaternion.Euler(0f, BodyYaw, 0f) * Vector3.back * Rest.HeadAt;

    bool SitAshore(float ground)
    {
        if (CarriedElse.Now.Both) return false;
        var from = at;
        var way = Way;
        var sea = theSea;
        float Height(float d)
        {
            var p = from + way * d;
            float g = Ground(p);
            return sea.Here ? Mathf.Max(g, sea.HeightAt(p)) : g;
        }
        if (!Rest.EdgeAt(ground, Height, out float seat)) return false;
        at = from + way * seat;
        at.y = Mathf.Max(Ground(at), ground - Rest.Level);
        return true;
    }

    bool LieAshore(float ground)
    {
        if (CarriedElse.Now.Both) return false;
        var head = at + HeadBack;
        float g = Ground(head), water = theSea.Here ? theSea.HeightAt(head) : -1000f;
        return Rest.CanLie(ground, g) && water - g < Rest.Wet;
    }

    static bool OnBoard(BoatDesign d, Vector3 local) => Mathf.Abs(local.z) <= d.length * 0.5f && AboardSums.OnBoard(d.length, HullShape.HalfWidth(d, local.z), local);

    bool SitAboard()
    {
        var d = boat.design;
        if (!d.awash) return false;
        var way = Way;
        for (float s = Rest.EdgeStep; s <= Rest.EdgeReach + 1e-4f; s += Rest.EdgeStep)
        {
            if (OnBoard(d, feet + way * s)) continue;
            feet += AboardSums.ToTheEdge(way, s, Rest.EdgeIn);
            feet.y = Floor(d);
            return true;
        }
        return false;
    }

    bool LieAboard()
    {
        var d = boat.design;
        var head = feet + HeadBack;
        return OnBoard(d, head) && AboardSums.LiesWithin(head.x, HullShape.HalfWidth(d, head.z), d.awash);
    }
}
