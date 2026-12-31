using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The ways of whoever sails along between the land and their place aboard (-somebody-comes; PassengerAlive walks them, PassengerPlaces tells the rule how long they are), in the scene's metres: onto a raft straight over her nearest edge; onto the ship by her gangway while it is down, else through the water to her port side, up it and along the deck to where they sit, round her masts, her hatch and all that lies there (DeckWays); and from there over the land as it was found for them (StepsAshore, PassengerSteps). A shore told of is its bare ground (BareShore).
public sealed class BareShore : LiveVillage
{
    readonly Func<Vector2, float> ground;

    public BareShore(Func<Vector2, float> ground) => this.ground = ground;

    public override int Number => PassengerShores.Told;

    public override float High(Vector2 p) => ground(p);
}

public static class PassengerWays
{
    public const float PortInboard = 2.55f, OutOfHerSide = 0.45f, SwimsDeep = 0.62f;

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static Vector3[] Joined(IEnumerable<Vector3> a, IEnumerable<Vector3> b)
    {
        var all = new List<Vector3>(a);
        foreach (var p in b)
            if (all.Count == 0 || (all[^1] - p).sqrMagnitude > 1e-3f) all.Add(p);
        return all.ToArray();
    }

    static readonly DeckWays decks = new();

    public static void Prepare()
    {
        foreach (var seat in PassengerSeats.OnTheShip)
        {
            foreach (float side in new[] { -1f, 1f }) FromThePort(side, seat);
            OverTheDeck(seat, PassengerSeats.RailOf(seat));
        }
        foreach (var rail in PassengerSeats.AtTheRail)
            foreach (float side in new[] { -1f, 1f }) FromThePort(side, rail);
    }

    static Vector3 OnDeck(Vector2 p) => new(p.x, ShipPlan.MainDeck, p.y);

    public static Vector3[] OverTheDeck(Vector2 from, Vector2 to) => decks.Way(OnDeck(from), OnDeck(to)) ?? new[] { OnDeck(from), OnDeck(to) };

    public static Vector3[] FromThePort(float side, Vector2 seat) => OverTheDeck(new Vector2(side * PortInboard, ShipPlan.GangwayPort), seat);

    static Vector3[] AboardHer(PassengerScene g, Vector2 seat)
    {
        float side = seat.x < 0f ? -1f : 1f;
        if (g.gangway != null) side = g.raft.Local(g.gangway[^1]).x < 0f ? -1f : 1f;
        var deck = Array.ConvertAll(FromThePort(side, seat), g.raft.World);
        if (g.gangway != null) return deck;
        float out_ = side * (PassengerSeats.ShipHalfWide + OutOfHerSide);
        var foot = g.raft.World(new Vector3(out_, 0f, ShipPlan.GangwayPort));
        foot.y = g.sea - 0.9f;
        return new[] { foot, g.raft.World(new Vector3(out_, ShipPlan.MainDeck + 0.2f, ShipPlan.GangwayPort)) }.Concat(deck).ToArray();
    }

    public static Vector3[] OntoTheShip(PassengerScene g, Vector3 from, Vector2 seat) => Joined(g.gangway != null ? Joined(new[] { from }, g.gangway) : new[] { from }, AboardHer(g, seat));

    public static Vector3[] OffTheShip(PassengerScene g, Vector2 seat)
    {
        var way = Joined(g.gangway ?? Array.Empty<Vector3>(), AboardHer(g, seat));
        Array.Reverse(way);
        return way;
    }

    public static Vector3 OffHer(PassengerScene g, Vector2 seat)
    {
        if (!g.railed) return g.raft.at;
        return OffTheShip(g, seat)[^1];
    }

    public static float OnHer(PassengerScene g, Vector2 seat) => g.railed ? DeckWays.Length(AboardHer(g, seat)) : 0f;

    public static Vector3[] UpTheShip(PassengerScene g, Vector2 seat) => AboardHer(g, seat);

    public static Vector3 FootOfHerSide(PassengerScene g, Vector2 seat) => AboardHer(g, seat)[0];

    public static float ToTheSeat(PassengerScene g, int shore, Vector2 seat) => g.railed ? DeckWays.Length(OntoTheShip(g, g.asks[shore], seat)) : Mathf.Max(0f, (g.raft.at - g.asks[shore]).magnitude - PassengerPlaces.BesideHer);

    public static float ToThem(PassengerScene g, int shore, Vector2 seat, Vector3 to) => (g.railed ? DeckWays.Length(OffTheShip(g, seat)) : 0f) + PassengerAlive.Metres(g.villages[shore], OffHer(g, seat), to);

    public static StepsAshore Searched(Func<Vector2, float> ground, Func<Vector2, float> free, float sea, float tall, PassengerScene g, Vector2 seat, Vector2 inland, Vector2? to)
    {
        var ahead = Flat(g.raft.turn * Vector3.forward).normalized;
        var at = Flat(g.raft.at);
        var steps = new StepsAshore(ground, g.railed ? p => Mathf.Min(free(p), OffHerHull(p - at, ahead)) : free, sea, tall, g.railed ? Flat(FootOfHerSide(g, seat)) : at, g.railed);
        steps.Find(ahead, g.railed ? 0.1f : PassengerSeats.HalfWide, g.railed ? 0.1f : PassengerSeats.HalfLong, PassengerAlive.RaftHigh, inland.normalized, to);
        return steps;
    }

    public static float OffHerHull(Vector2 off, Vector2 heading) => Mathf.Max(Mathf.Abs(Vector2.Dot(off, new Vector2(heading.y, -heading.x))) - PassengerSeats.ShipHalfWide, Mathf.Abs(Vector2.Dot(off, heading)) - PassengerSeats.ShipHalfLong) + StepsAshore.Room * 0.5f;

    public static bool Swims(float ground, float sea, float tall) => ground < sea - SwimsDeep * tall;
}
