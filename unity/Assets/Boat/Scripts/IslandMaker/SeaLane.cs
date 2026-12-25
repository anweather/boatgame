using System.Collections.Generic;
using UnityEngine;

// A sea lane between two great cities and its ships' timetable (D29, #1558). The straight line (a, b, km) is what the cities' regions and the fjord island's place read; way is what the ships sail, laid by WorldSites.LayWays. By the game's own clock (seconds of play, GameClock.World): from each end a ship leaves every LeavesEvery (two game days), sails the way at BoatPace.Ship and lies in port at the other end at least InPort (six hours of the game's day); a lane has as many ships as that takes, and what is left of their round is shared between the two ports. Which departure a ship is on is a division, so where she is at a moment and which ships are on a stretch of the way are sums, with no ship asked in turn. A lane no way was found for has no ships.
public readonly struct TraderPlace
{
    public readonly SeaLane lane;
    public readonly int trader, from, to;
    public readonly Vector2 at, heading;
    public readonly bool docked;
    public readonly double sailed;

    public TraderPlace(SeaLane lane, int trader, bool outward, Vector2 at, Vector2 heading, bool docked, double sailed)
    {
        this.lane = lane;
        this.trader = trader;
        this.at = at;
        this.heading = heading;
        this.docked = docked;
        this.sailed = sailed;
        from = outward ? lane.fromKey : lane.toKey;
        to = outward ? lane.toKey : lane.fromKey;
    }

    public int SailedOnDay => (int)System.Math.Floor(GameDay.Of(sailed));

    public string[] GoodsFrom => from == lane.fromKey ? lane.fromGoods : lane.toGoods;
}

public sealed class SeaLane
{
    public const float Pace = BoatPace.Ship;
    public const double InPort = GameDay.Seconds / 4.0, LeavesEvery = 2.0 * GameDay.Seconds;

    public Vector2Int from, to;
    public int fromKey, toKey;
    public string[] fromGoods, toGoods;
    public Vector2 a, b;
    public float km;
    public SeaWay way;
    public int traders;
    public double firstLeaves;

    public double Sailing => way.length / (double)Pace;

    public double Round => traders * LeavesEvery;

    public double Port => 0.5 * Round - Sailing;

    public void Sail(SeaWay laid, double firstLeaves)
    {
        way = laid;
        traders = 0;
        if (way == null) return;
        traders = (int)System.Math.Ceiling(2.0 * (Sailing + InPort) / LeavesEvery);
        this.firstLeaves = firstLeaves;
    }

    public TraderPlace At(int trader, double time)
    {
        double since = time - firstLeaves - trader * LeavesEvery;
        double left = time - (since - System.Math.Floor(since / Round) * Round);
        return Place(trader, left, time - left);
    }

    TraderPlace Place(int trader, double left, double since)
    {
        double sailing = Sailing, back = sailing + Port;
        bool outward = since < back, docked = since >= sailing && since < back || since >= back + sailing;
        double metres = docked ? (outward ? way.length : 0.0) : (outward ? since : sailing - (since - back)) * Pace;
        var at = way.At((float)metres, out var heading);
        bool ahead = docked ? !outward : outward;
        return new TraderPlace(this, trader, outward, World.Wrap(at), ahead ? heading : -heading, docked, outward ? left : left + back);
    }

    public void Near(Vector2 at, float within, double time, List<TraderPlace> into)
    {
        if (way == null || !way.Within(at, within, out float first, out float last)) return;
        double sailing = Sailing, back = sailing + Port;
        Between(first / Pace, last / Pace, at, within, time, into);
        Between(back + sailing - last / Pace, back + sailing - first / Pace, at, within, time, into);
        if (last >= way.length - 1f) Between(sailing, back, at, within, time, into);
        if (first <= 1f) Between(back + sailing, Round, at, within, time, into);
    }

    void Between(double earliest, double latest, Vector2 at, float within, double time, List<TraderPlace> into)
    {
        double since = time - firstLeaves;
        long last = (long)System.Math.Floor((since - earliest) / LeavesEvery);
        for (long leaving = (long)System.Math.Ceiling((since - latest) / LeavesEvery); leaving <= last; leaving++)
        {
            var place = Place((int)((leaving % traders + traders) % traders), firstLeaves + leaving * LeavesEvery, since - leaving * LeavesEvery);
            if (World.Distance(at, place.at) > within) continue;
            bool known = false;
            foreach (var p in into) known |= p.lane == this && p.trader == place.trader;
            if (!known) into.Add(place);
        }
    }
}
