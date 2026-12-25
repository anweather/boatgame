using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The town in the caps by night, by the rule of every village's (City/Game/Nights): as the evening goes on whoever is out goes home, one after another, a few late and the lookout never, and lies in a bed of their own house till first light; nobody goes or comes while somebody looks at them. A sleeper is a body lying still, drawn only from a few metres off.
public readonly struct CapSleeper
{
    public readonly Vector3 at;
    public readonly Vector2 feet;
    public readonly bool child;
    public readonly int number, party;

    public CapSleeper(Vector3 at, Vector2 feet, bool child, int number, int party)
    {
        this.at = at;
        this.feet = feet;
        this.child = child;
        this.number = number;
        this.party = party;
    }
}

public static class CapNights
{
    public const float InFrom = 20.2f, InTo = 22.3f, LateTo = 23.6f, UpFrom = 4.1f, UpTo = 6.4f, Walks = 0.25f, LateShare = 0.07f, Shown = 16f, Unseen = 55f, Height = 1f, Apart = 0.2f, Sinks = 0.08f, Middle = 0.88f;
    public const int Parties = 10, Salt = 14943;

    static float U(int number, int salt) => Seeded.Unit(Salt, number, salt);

    public static bool Watches(CapFolk f) => f.pose == CapPose.Stand && !f.child && f.at.y > CapLanding.HeightAt(f.at.x, f.at.z) + Height;

    public static float GoesIn(int number, bool child) => child ? InFrom - 0.8f * U(number, 1) : U(number, 2) < LateShare ? Mathf.Lerp(InTo, LateTo, U(number, 3)) : Mathf.Lerp(InFrom, InTo, U(number, 1));

    public static float ComesOut(int number) => Mathf.Lerp(UpFrom, UpTo, U(number, 4));

    public static bool Out(CapFolk f, float hour) => Watches(f) || Out(f.number, f.child, hour);

    public static bool Out(int number, bool child, float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        return hour >= 12f ? hour < GoesIn(number, child) : hour >= ComesOut(number);
    }

    public static bool Abed(int number, bool child, float hour)
    {
        hour = Mathf.Repeat(hour, 24f);
        return hour >= 12f ? hour > GoesIn(number, child) + Walks : hour < ComesOut(number) - Walks;
    }

    public static bool MayChange(Vector3 at, Vector3 eye, Vector3 looks) => (at - eye).magnitude > Unseen || Vector3.Dot(at + Vector3.up - eye, looks) < 0f;

    public static List<List<CapFolk>> PartiesOf(IReadOnlyList<CapFolk> standing)
    {
        var all = new List<List<CapFolk>>();
        int last = -1, k = 0;
        foreach (var f in standing.OrderBy(f => Watches(f) ? 99f : GoesIn(f.number, f.child)))
        {
            int party = Watches(f) ? Parties : k * Parties / Math.Max(1, standing.Count);
            if (party != last) all.Add(new List<CapFolk>());
            all[^1].Add(f);
            last = party;
            k++;
        }
        return all;
    }

    public static bool PartyOut(IReadOnlyList<CapFolk> party, float hour) => party.Count(f => Out(f, hour)) * 2 >= party.Count;

    public static List<CapSleeper> Sleepers(IEnumerable<(IReadOnlyList<(Vector3 at, float facing, int takes)> beds, int grown, int children)> homes)
    {
        var all = new List<CapSleeper>();
        int home = 0, number = 0;
        foreach (var (beds, grown, children) in homes)
        {
            int left = grown + children, put = 0;
            foreach (var (at, facing, takes) in beds.OrderByDescending(b => b.takes))
                for (int k = 0; k < takes && put < left; k++, put++)
                {
                    float a = facing * Mathf.Deg2Rad;
                    var feet = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                    var side = new Vector3(feet.y, 0f, -feet.x) * (takes < 2 ? 0f : k == 0 ? Apart : -Apart);
                    all.Add(new CapSleeper(at + side, feet, put >= grown, number++, home));
                }
            home++;
        }
        return all;
    }

    public static List<CapSleeper> Of(SettlementPlan plan, Func<float, float, float> ground)
    {
        var homes = new List<(IReadOnlyList<(Vector3 at, float facing, int takes)> beds, int grown, int children)>();
        foreach (var b in plan.buildings)
        {
            var h = Array.Find(CapHousehold.All, o => o.home == b.household.name);
            if (h == null) continue;
            homes.Add((BedsOf(b, ground), h.grown, h.children));
        }
        return Sleepers(homes);
    }

    public static List<(Vector3 at, float facing, int takes)> BedsOf(SettlementBuilding b, Func<float, float, float> ground)
    {
        var r = SettlementKinds.Make(b, CottageDress.Below(b, ground));
        var (corner, turn) = PlaceList.Find(CapLanding.Key)?.stands(b, 0f) ?? MadePlace.Upright(b);
        var beds = new List<(Vector3 at, float facing, int takes)>();
        foreach (var rest in r.rests)
            if (rest.lying) beds.Add((corner + turn * (b.mirrored ? new Vector3(r.frontage - rest.at.x, rest.at.y, rest.at.z) : rest.at), KitRest.Bearing(turn, b.mirrored ? -rest.facing : rest.facing), Mathf.Clamp(rest.takes, 1, 2)));
        return beds;
    }

    public static (Vector3 at, Quaternion turn) Lying(CapSleeper s)
    {
        var feet = new Vector3(s.feet.x, 0f, s.feet.y);
        return (s.at + feet * (Middle * (s.child ? 0.7f : 1f)) + Vector3.down * Sinks, Quaternion.LookRotation(Vector3.up, -feet));
    }
}
