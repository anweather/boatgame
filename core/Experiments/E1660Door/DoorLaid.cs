// The ring's fallen stones laid down (#1660): each from where it rolled to, the biggest first, on the skin as it is drawn from near by (read back from the file, for a place and a turn are kept roundly), on the ground beside the rock and on the stones already lying (StoneRest), and pressed in by a thumb's breadth. What finds no place to lie is left out.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class DoorLaid
{
    const float Sea = -9f, Wide = 12f, Course = 1.2f;
    const int Tries = 3;

    readonly Func<float, float, float, float> bed;
    public readonly Dictionary<string, int> fates = new();

    readonly Dictionary<RockPiece, RestingStone> standing = new();

    public StonesLie Asked(List<RockPiece> laid)
    {
        while (true)
        {
            var said = StonesLie.Of(laid.Select(p => standing[p]).ToList(), bed);
            if (said.faults.Count == 0) return said;
            var wrong = new HashSet<Vector3>(said.faults.Select(f => f.at));
            laid.RemoveAll(p => wrong.Contains(standing[p].at));
        }
    }

    public DoorLaid(Func<float, float, float, float> bed) => this.bed = bed;

    readonly Dictionary<(int, int), List<RestingStone>> near = new();

    public void Already(IEnumerable<RestingStone> stones)
    {
        foreach (var s in stones)
        {
            s.Stand();
            Beside(s);
        }
    }

    void Beside(RestingStone s)
    {
        var key = (Mathf.FloorToInt(s.at.x / Wide), Mathf.FloorToInt(s.at.z / Wide));
        if (!near.TryGetValue(key, out var there)) near[key] = there = new List<RestingStone>();
        there.Add(s);
    }

    string Fate(RockPiece p, int again, Func<RockPiece, Vector3, bool> mayLie, out RestingStone s)
    {
        s = RestingStone.Of(DoorStones.All[p.leaf], DoorStones.Middle(p.leaf), Mathf.Pow(p.volume / DoorStones.Volume(p.leaf), 0.33333f));
        (s.at, s.right, s.up, s.ahead) = (p.at, p.turn * Vector3.right, p.turn * Vector3.up, p.turn * Vector3.forward);
        if (again > 0)
        {
            s.Tip(s.right, 1.3f * again);
            s.at += s.ahead * (0.5f * s.round);
            s.at.y = p.at.y + 0.3f * s.round;
        }
        var rest = new StoneRest(bed);
        int i = Mathf.FloorToInt(p.at.x / Wide), k = Mathf.FloorToInt(p.at.z / Wide);
        for (int c = 0; c < 25; c++)
            if (near.TryGetValue((i + c % 5 - 2, k + c / 5 - 2), out var some))
                foreach (var o in some)
                    if (new Vector2(o.at.x - s.at.x, o.at.z - s.at.z).magnitude < o.round + 6f * s.round) rest.near.Add(o);
        return !rest.Settle(s, 0.4f + 0.5f * s.round) || !AsKept(s, rest) ? "found no rest" : s.at.y < Sea ? "sank" : !mayLie(p, s.at) ? "in the way" : Lies;
    }

    static bool AsKept(RestingStone s, StoneRest rest)
    {
        var turn = Quaternion.LookRotation(s.ahead, s.up);
        for (int k = 0; k < 6; k++) turn = DoorLight.Kept(turn);
        (s.right, s.up, s.ahead) = (turn * Vector3.right, turn * Vector3.up, turn * Vector3.forward);
        (s.at.x, s.at.z) = (Mathf.RoundToInt(s.at.x * 32f) / 32f, Mathf.RoundToInt(s.at.z * 32f) / 32f);
        return rest.Settles(s, s.at.y + 0.2f * s.round);
    }

    const string Lies = "lie";

    public List<RockPiece> Lay(IEnumerable<RockPiece> pieces, Func<RockPiece, Vector3, bool> mayLie, bool fromBelow = false)
    {
        var laid = new List<RockPiece>();
        foreach (var p in pieces.OrderBy(p => fromBelow ? Mathf.Floor(p.at.y / Course) : 0f).ThenByDescending(p => p.volume).ThenBy(p => p.at.x).ThenBy(p => p.at.z))
        {
            RestingStone s = null;
            string fate = null;
            for (int again = 0; again < Tries && fate != Lies; again++) fate = Fate(p, again, mayLie, out s);
            fates[fate] = fates.GetValueOrDefault(fate) + 1;
            if (fate != Lies) continue;
            StoneRest.Press(s);
            s.at.y = Mathf.FloorToInt(s.at.y * 32f + 0.5f) / 32f;
            s.Stand();
            p.at = s.at;
            p.turn = Quaternion.LookRotation(s.ahead, s.up);
            Beside(s);
            standing[p] = s;
            laid.Add(p);
        }
        return laid;
    }
}
