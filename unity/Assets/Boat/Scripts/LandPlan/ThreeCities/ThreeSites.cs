// Where the three cities nobody has seen stand in a world (D67, proposed; -three-cities near or far, off): one of each in every world, worked out from the seed's own islands and moving none of them. The peak takes the place of one big ordinary island by the way home from a far city the song sends every crew to, as far from home as the setting says, or stands in empty sea when no such island will do; the hollow has an island of its own beside the way between home and the city that builds ships; the deep a drowned bank with no land near, under the way to the Evening Door and outside its quiet water. A rule that cannot be held whole is loosened one step at a time, in the order of ThreeEased, and the site says which step it took. A pure sum of what it is handed (ThreeWorld), in the browser's subset.
using System.Collections.Generic;
using UnityEngine;

public enum ThreeEased
{
    None,
    EmptySea,
    LongerWay,
    AnotherCity,
    AnyDistance,
    WiderAside,
    TighterWater,
    LandNearer,
    Nowhere,
}

public sealed class ThreeSite
{
    public Vector2 at;
    public float reach, top, faces, way;
    public int insteadOf = -1, by = -1;
    public ThreeEased eased;

    public bool Stands => eased != ThreeEased.Nowhere;
}

public sealed class ThreeSites
{
    public const string Near = "near", Far = "far";

    public readonly ThreeWorld world;
    public readonly bool far;
    public readonly ThreeSite peak, hollow, deep;

    public ThreeSites(ThreeWorld world, bool far)
    {
        this.world = world;
        this.far = far;
        hollow = Hollow();
        deep = Deep();
        peak = Peak();
    }

    static Vector2 Home => World.HomeCentre;

    public float About => far ? ThreeNumbers.PeakFarAbout : ThreeNumbers.PeakNearAbout;

    public float From => far ? ThreeNumbers.PeakFarFrom : ThreeNumbers.PeakNearFrom;

    public float To => far ? ThreeNumbers.PeakFarTo : ThreeNumbers.PeakNearTo;

    public static float Turn(Vector2 a, Vector2 by, Vector2 b) => (World.Distance(a, by) + World.Distance(by, b)) / World.Distance(a, b);

    public static float Bearing(Vector2 from, Vector2 to)
    {
        var off = World.Offset(from, to);
        return Mathf.Repeat(Mathf.Atan2(off.x, off.y) * Mathf.Rad2Deg, 360f);
    }

    public static Vector2 Toward(float bearing) => new Vector2(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));

    int BestCity(Vector2 at, bool anyCity, out float turn)
    {
        int nearest = NearestCity(), best = -1;
        turn = float.PositiveInfinity;
        for (int c = 0; c < world.cities.Count; c++)
        {
            if (c == nearest || !anyCity && !world.called.Contains(c)) continue;
            float t = Turn(world.cities[c], at, Home);
            if (t >= turn) continue;
            turn = t;
            best = c;
        }
        return best;
    }

    int NearestCity()
    {
        int nearest = -1;
        float least = float.PositiveInfinity;
        for (int c = 0; c < world.cities.Count; c++)
        {
            float d = World.Distance(world.cities[c], Home);
            if (d >= least) continue;
            least = d;
            nearest = c;
        }
        return nearest;
    }

    bool PeakMayStand(Vector2 at, int but, float from, float to)
    {
        float away = World.Distance(at, Home);
        if (away < from || away > to) return false;
        if (EveningDoorPlace.Off(at) <= ThreeNumbers.PeakOffTheDoor) return false;
        if (World.North - at.y < ThreeNumbers.PeakOffTheIce || at.y - World.South < ThreeNumbers.PeakOffTheSand) return false;
        foreach (var c in world.cities)
            if (World.Distance(c, at) <= ThreeNumbers.PeakOffACity) return false;
        if (World.Distance(at, hollow.at) < ThreeNumbers.PeakReach + ThreeNumbers.HollowReach + ThreeNumbers.HollowClear) return false;
        if (world.stormy != null && world.stormy(at)) return false;
        return world.Shore(at, but) >= ThreeNumbers.PeakReach + ThreeNumbers.Apart && world.Lane(at) >= ThreeNumbers.PeakReach + ThreeNumbers.OffALane;
    }

    float PeakWorth(Vector2 at, float turn) => turn + Mathf.Abs(World.Distance(at, Home) - About) / ThreeNumbers.PeakDistanceWorth;

    ThreeSite Peak()
    {
        float home = ThreeNumbers.PeakNearFrom, edge = World.Half + World.NorthSouth;
        return OnAnIsle(ThreeNumbers.PeakByTheWay) ?? InEmptySea(ThreeNumbers.PeakByTheWay, From, To, ThreeEased.EmptySea)
            ?? InEmptySea(ThreeNumbers.PeakLongerWay, From, To, ThreeEased.LongerWay) ?? InEmptySea(ThreeNumbers.PeakLongerWay, From, To, ThreeEased.AnotherCity)
            ?? InEmptySea(ThreeNumbers.PeakLongerWay, home, edge, ThreeEased.AnyDistance)
            ?? new ThreeSite { eased = ThreeEased.Nowhere };
    }

    ThreeSite OnAnIsle(float mostTurn)
    {
        ThreeSite best = null;
        float least = float.PositiveInfinity;
        foreach (var i in world.isles)
        {
            if (!i.big || !i.ordinary) continue;
            int by = BestCity(i.at, false, out float turn);
            float worth = PeakWorth(i.at, turn);
            if (by < 0 || turn >= mostTurn || worth >= least || !PeakMayStand(i.at, i.key, From, To)) continue;
            least = worth;
            best = new ThreeSite { at = i.at, reach = ThreeNumbers.PeakReach, top = ThreeNumbers.PeakTop, way = turn, by = by, insteadOf = i.key, faces = Bearing(i.at, Home) };
        }
        return best;
    }

    ThreeSite InEmptySea(float mostTurn, float from, float to, ThreeEased eased)
    {
        ThreeSite best = null;
        float least = float.PositiveInfinity;
        for (float z = World.South + ThreeNumbers.PeakOffTheSand; z <= World.North - ThreeNumbers.PeakOffTheIce; z += ThreeNumbers.PeakStep)
            for (float x = World.West; x < World.East; x += ThreeNumbers.PeakStep)
            {
                var at = new Vector2(x, z);
                int by = BestCity(at, eased >= ThreeEased.AnotherCity, out float turn);
                float worth = PeakWorth(at, turn);
                if (by < 0 || turn >= mostTurn || worth >= least || !PeakMayStand(at, -1, from, to)) continue;
                least = worth;
                best = new ThreeSite { at = at, reach = ThreeNumbers.PeakReach, top = ThreeNumbers.PeakTop, way = turn, by = by, eased = eased, faces = Bearing(at, Home) };
            }
        return best;
    }

    ThreeSite Hollow() => BesideTheWay(ThreeNumbers.HollowFrom, ThreeNumbers.HollowTo, ThreeNumbers.HollowMostAside, ThreeNumbers.HollowClear, ThreeEased.None)
        ?? BesideTheWay(ThreeNumbers.HollowWiderFrom, ThreeNumbers.HollowWiderTo, ThreeNumbers.HollowWiderAside, ThreeNumbers.HollowClear, ThreeEased.WiderAside)
        ?? BesideTheWay(ThreeNumbers.HollowWiderFrom, ThreeNumbers.HollowWiderTo, ThreeNumbers.HollowWiderAside, ThreeNumbers.Apart, ThreeEased.TighterWater)
        ?? new ThreeSite { eased = ThreeEased.Nowhere };

    ThreeSite BesideTheWay(float from, float to, float mostAside, float clear, ThreeEased eased)
    {
        var way = World.Offset(Home, world.yard);
        var across = new Vector2(-way.y, way.x).normalized;
        ThreeSite best = null;
        float least = float.PositiveInfinity;
        for (int step = 0; from + step * 0.02f <= to + 0.001f; step++)
            for (float aside = ThreeNumbers.HollowReach + ThreeNumbers.HollowOffTheWay; aside <= mostAside; aside += 200f)
                for (int side = -1; side <= 1; side += 2)
                {
                    float along = from + step * 0.02f;
                    var on = Home + way * along;
                    var at = World.Wrap(on + across * (aside * side));
                    float worth = aside + Mathf.Abs(along - 0.5f) * way.magnitude * 0.5f;
                    if (worth >= least || world.Shore(at, -1) < ThreeNumbers.HollowReach + clear || world.Lane(at) < ThreeNumbers.HollowReach + ThreeNumbers.OffALane) continue;
                    least = worth;
                    best = new ThreeSite { at = at, reach = ThreeNumbers.HollowReach, top = ThreeNumbers.HollowHill, way = Turn(world.yard, at, Home), eased = eased, faces = Bearing(at, World.Wrap(on)) };
                }
        return best;
    }

    ThreeSite Deep() => UnderTheWay(ThreeNumbers.DeepNoLand, ThreeEased.None) ?? UnderTheWay(ThreeNumbers.DeepLeastNoLand, ThreeEased.LandNearer) ?? new ThreeSite { eased = ThreeEased.Nowhere };

    ThreeSite UnderTheWay(float noLand, ThreeEased eased)
    {
        ThreeSite best = null;
        float least = float.PositiveInfinity;
        for (float back = 0f; back <= ThreeNumbers.DeepMostBack; back += 250f)
            for (float aside = -ThreeNumbers.DeepMostAside; aside <= ThreeNumbers.DeepMostAside; aside += 250f)
            {
                var at = EveningDoorPlace.Centre + new Vector2(-(EveningDoorPlace.Quiet + ThreeNumbers.DeepOffQuiet + back), aside);
                float worth = back + Mathf.Abs(aside);
                if (worth >= least || world.Shore(at, -1) < ThreeNumbers.DeepReach + noLand) continue;
                least = worth;
                best = new ThreeSite { at = at, reach = ThreeNumbers.DeepReach, top = -ThreeNumbers.DeepTop, way = Turn(EveningDoorPlace.Centre, at, Home), eased = eased, faces = Drop(at) };
            }
        return best;
    }

    float Drop(Vector2 at)
    {
        float best = 180f, most = float.NegativeInfinity;
        for (float bearing = 90f; bearing <= 270f; bearing += 15f)
        {
            float open = Mathf.Min(world.Shore(World.Wrap(at + Toward(bearing) * 4000f), -1), 6000f) - Mathf.Abs(bearing - 180f) * 10f;
            if (open <= most) continue;
            most = open;
            best = bearing;
        }
        return best;
    }

    public string Sound()
    {
        if (!peak.Stands || !hollow.Stands || !deep.Stands) return "one of the three stands nowhere";
        if (World.Distance(peak.at, hollow.at) < peak.reach + hollow.reach || World.Distance(peak.at, deep.at) < peak.reach + deep.reach || World.Distance(hollow.at, deep.at) < hollow.reach + deep.reach) return "two of the three stand in one place";
        return "";
    }
}
