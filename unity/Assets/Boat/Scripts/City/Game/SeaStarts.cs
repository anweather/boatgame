using System;
using System.Collections.Generic;
using UnityEngine;

// The places the ship can be put to sea before, a row each (SailTo does it): what the Debug page calls it and where among its rows, whether it stands in this game and whether the game opens there, how far off she lies and, found on a worker for a world's seed, her berth. A staged one is come to by a dark screen, under sail, in a fair afternoon held. Before the Evening Door she is turned a little aside, so the arch is seen past the sail from her wheel; under an island on a stem she lies outside the crack, where the hole in the land is overhead.
public sealed class SeaStart
{
    public sealed class OffShore
    {
        public Vector3 at;
        public float bearing;
        public Func<MountainCloud> cloud;
    }

    public string name, row, what, where;
    public int rows;
    public float off;
    public bool stands, starts, staged = true;
    public Func<int, OffShore> finds;
}

public static class SeaStarts
{
    public const float DoorOff = 1500f, LandingOff = 420f, CrackOff = 34f, DoorAside = 43f, LandingAside = 25f;

    public static List<SeaStart> All(string[] given)
    {
        bool door = DoorRockSwitch.On(given);
        bool Asks(string flag) => Array.IndexOf(given, flag) >= 0;
        var all = new List<SeaStart>
        {
            new() { name = "SAIL TO THE DOOR", row = "Sail to the Evening Door", where = "west of its middle", rows = 160, off = DoorOff, stands = door, starts = door && Asks("-door-start"), finds = ToTheDoor },
            new() { name = "SAIL UNDER THE STEM", row = "Sail under an island on a stem", what = "island", where = "outside the crack", rows = 162, off = CrackOff, stands = StemSwitch.On, starts = StemSwitch.Starts, staged = false, finds = UnderTheStem },
            new() { name = "SAIL TO THE POOLS", row = "Sail to the nearest island of pools", what = "island of pools", where = "off the landing", rows = 168, off = LandingOff, stands = PoolSwitch.On, starts = PoolSwitch.On && Asks(PoolSwitch.StartFlag), finds = ToThePools },
        };
        foreach (SpireSize size in Enum.GetValues(typeof(SpireSize)))
        {
            var to = size;
            all.Add(new() { name = "SAIL TO THE SPIRES", row = "Sail to a " + to.ToString().ToLowerInvariant() + " island of spires", what = to + " island", where = "off the landing", rows = 161, off = LandingOff, stands = SpireSwitch.On, starts = SpireSwitch.On && SpireSwitch.StartOf(given) == to, finds = seed => ToTheSpires(seed, to) });
        }
        return all;
    }

    static SeaStart.OffShore Lying(Vector2 at, float bearing) => new() { at = new Vector3(at.x, 0f, at.y), bearing = bearing };

    static SeaStart.OffShore OffTheLanding(Vector2 landing, float bearing) => Lying(landing + IslandShape.Compass(bearing) * LandingOff, bearing + 180f + LandingAside);

    public static SeaStart.OffShore ToTheDoor(int seed) => Lying(EveningDoorPlace.Centre + Vector2.left * DoorOff, 90f + DoorAside);

    public static SeaStart.OffShore ToTheSpires(int seed, SpireSize size)
    {
        if (SpireIslesHanded.Current.Nearest(seed, size, World.HomeCentre) is not { } isle) return null;
        var berth = OffTheLanding(isle.LandingInWorld, isle.Shape.landingBearing);
        if (isle.Shape.Great) berth.cloud = () => CloudOver(isle);
        return berth;
    }

    public static SeaStart.OffShore ToThePools(int seed) => PoolIslesHanded.Current.Nearest(seed, World.HomeCentre) is { } isle ? OffTheLanding(isle.LandingInWorld, isle.Shape.landingBearing) : null;

    public static SeaStart.OffShore UnderTheStem(int seed) => StemIslesHanded.Current.Nearest(seed, World.HomeCentre) is { } isle
        ? new() { at = isle.MooredInWorld + new Vector3(isle.Shape.crackWay.x, 0f, isle.Shape.crackWay.y) * CrackOff, bearing = isle.Shape.crackBearing + 180f } : null;

    public static MountainCloud CloudOver(SpireIslesHanded.Isle isle) => MountainCloud.Of(isle.place.centre, isle.Shape.reach, isle.Shape.Highest);
}
