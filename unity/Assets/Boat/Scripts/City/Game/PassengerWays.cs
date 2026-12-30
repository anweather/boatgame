using System;
using System.Collections.Generic;
using UnityEngine;

// The ways of whoever sails along between the land and their place aboard (-somebody-comes; PassengerAlive walks them, PassengerPlaces tells the rule how long they are), in the scene's metres: onto a raft straight over her nearest edge; onto the ship by her gangway while it is down, else through the water to her port side, up it and along the deck to where they sit; and on a shore told of, a straight way over bare ground (BareShore), for nobody has laid it for them. Where they step ashore there, and where they do what they came for, is found in the ground alone (Landing), the same on every machine: the nearest dry sand towards the island's middle, then a little along the shore for a thing to fetch, at the water's edge to see, up the beach to stand.
public sealed class BareShore : LiveVillage
{
    readonly Func<Vector2, float> ground;

    public BareShore(Func<Vector2, float> ground) => this.ground = ground;

    public override int Number => PassengerShores.Told;

    public override float High(Vector2 p) => ground(p);
}

public static class PassengerWays
{
    public const float Farthest = 70f, Every = 1f, Dry = 0.25f, Highest = 2.6f, Steepest = 0.75f, AlongFor = 13f, UpFor = 8f, SeesFor = 3f, PortInboard = 2.55f, OutOfHerSide = 0.45f, SwimsDeep = 0.62f;

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static bool Stands(Func<Vector2, float> ground, Vector2 p, float from) => ground(p) is var high && high > Dry && high < Highest && Mathf.Abs(high - from) < Steepest;

    public static bool Landing(Func<Vector2, float> ground, Vector2 boat, Vector2 middle, WantKind kind, out Vector2 lands, out Vector2 does)
    {
        lands = does = boat;
        var toward = middle - boat;
        if (toward.sqrMagnitude < 1f) return false;
        for (int k = 0; k < 9; k++)
        {
            float a = (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 15f * Mathf.Deg2Rad;
            var way = new Vector2(toward.x * Mathf.Cos(a) + toward.y * Mathf.Sin(a), toward.y * Mathf.Cos(a) - toward.x * Mathf.Sin(a)).normalized;
            for (float d = Every; d < Farthest; d += Every)
            {
                if (ground(boat + way * d) < Dry) continue;
                if (ground(boat + way * d) > Highest) break;
                lands = boat + way * (d + Every);
                if (ground(lands) < Dry) lands = boat + way * d;
                does = Goes(ground, lands, way, kind);
                return true;
            }
        }
        return false;
    }

    static Vector2 Goes(Func<Vector2, float> ground, Vector2 from, Vector2 inland, WantKind kind)
    {
        float most = kind == WantKind.Fetch ? AlongFor : kind == WantKind.Stand ? UpFor : SeesFor;
        var along = new Vector2(inland.y, -inland.x);
        var best = from;
        float gone = 0f;
        foreach (var way in kind == WantKind.Stand ? new[] { inland, (inland + along).normalized, (inland - along).normalized } : new[] { (along + inland * 0.3f).normalized, (inland * 0.3f - along).normalized, inland })
        {
            float d = 0f, high = ground(from);
            for (; d < most && Stands(ground, from + way * (d + Every), high); d += Every) high = ground(from + way * (d + Every));
            if (d > gone) (gone, best) = (d, from + way * d);
        }
        return best;
    }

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

    public static float ToTheSeat(PassengerScene g, int shore, Vector2 seat) => g.railed ? DeckWays.Length(OntoTheShip(g, g.asks[shore], seat)) : Mathf.Max(0f, (g.raft.at - g.asks[shore]).magnitude - PassengerPlaces.BesideHer);

    public static float ToThem(PassengerScene g, int shore, Vector2 seat, Vector3 to) => (g.railed ? DeckWays.Length(OffTheShip(g, seat)) : 0f) + PassengerAlive.Metres(g.villages[shore], OffHer(g, seat), to);

    public static bool Swims(float ground, float sea, float tall) => ground < sea - SwimsDeep * tall;
}
