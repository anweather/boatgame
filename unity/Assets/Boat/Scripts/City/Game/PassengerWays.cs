using System;
using System.Collections.Generic;
using UnityEngine;

// The ways of whoever sails along between the land and their place aboard (-somebody-comes; PassengerAlive walks them, PassengerPlaces tells the rule how long they are), in the scene's metres: onto a raft straight over her nearest edge; onto the ship by her gangway while it is down, else through the water to her port side, up it and along the deck to where they sit; and from there over the land as it was found for them (StepsAshore, PassengerSteps). A shore told of is its bare ground (BareShore).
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

    static Vector3[] AboardHer(PassengerScene g, Vector2 seat)
    {
        float side = seat.x < 0f ? -1f : 1f;
        if (g.gangway != null) side = g.raft.Local(g.gangway[^1]).x < 0f ? -1f : 1f;
        var port = new Vector3(side * PortInboard, ShipPlan.MainDeck, ShipPlan.GangwayPort);
        var sits = new Vector3(seat.x, ShipPlan.MainDeck, seat.y);
        if (g.gangway != null) return new[] { g.raft.World(port), g.raft.World(sits) };
        float out_ = side * (PassengerSeats.ShipHalfWide + OutOfHerSide);
        var foot = g.raft.World(new Vector3(out_, 0f, ShipPlan.GangwayPort));
        foot.y = g.sea - 0.9f;
        return new[] { foot, g.raft.World(new Vector3(out_, ShipPlan.MainDeck + 0.2f, ShipPlan.GangwayPort)), g.raft.World(port), g.raft.World(sits) };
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

    public static bool Swims(float ground, float sea, float tall) => ground < sea - SwimsDeep * tall;
}
