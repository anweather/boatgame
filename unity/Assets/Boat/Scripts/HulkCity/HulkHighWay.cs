using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The ways over the decks of a city of hulks (#1794): from the flagship's rail a plank to the ship beside her and on from deck to deck along a row, and at the far end of the chain a stair of cleated planks down the last ship's stern to the row, so that the high way leads somewhere and is walked, never climbed.
public static class HulkHighWay
{
    public const string Down = "the stern stair of ";
    const float Longest = 7f, At = 10f, StairRun = 9.5f, OffTheFlag = 10f;

    public static void Lay(HulkPack pack)
    {
        var p = pack.plan;
        var flag = p.Hull(HulkLanding.Flag);
        float deck = flag.floor;
        Vector2 V(float x, float z) => new(x, z);
        p.ways.Add(new HulkWay("the gangway", HulkWayKind.Gangway, 1.05f, 0.9f, new[] { V(311.6f, 296.6f), V(308.7f, 296.6f), V(308.7f, 311.6f), V(306.4f, 312.6f) }, new[] { HulkLanding.StreetUp + 0.1f, HulkLanding.StreetUp + 0.3f, deck - 0.05f, deck }));
        p.ways.Add(new HulkWay("the west gangway", HulkWayKind.Gangway, 1.05f, 0.9f, new[] { V(288.4f, 299f), V(291.3f, 299f), V(291.3f, 314f), V(293.6f, 315f) }, new[] { HulkLanding.StreetUp + 0.1f, HulkLanding.StreetUp + 0.3f, deck - 0.05f, deck }));
        var fore = pack.tiers[0];
        var ends = new List<string>();
        foreach (int side in new[] { -1, 1 })
        {
            var first = p.buildings.Where(b => b.kit == HulkLandingKit.Broadside && (b.at.x - HulkLanding.FlagAt.x) * side > 0f && b.at.y > fore.z0 && b.at.y < fore.z1).OrderBy(b => Mathf.Abs(b.at.x - HulkLanding.FlagAt.x)).FirstOrDefault();
            if (first.household.name == null) continue;
            float s = Meets(first, HulkLandingKit.FormOf(first), flag.at.y - 25f + OffTheFlag - 0.4f);
            p.spans.Add((new HulkGate(HulkLanding.Flag, OffTheFlag, side), new HulkGate(first.household.name, s, -side), 0.75f));
            string at = first.household.name;
            for (int k = 0; k < 6; k++)
            {
                var on = pack.beside.Where(b => b.a == at || b.b == at).Select(b => b.a == at ? b.b : b.a).Select(p.Hull).Where(b => (b.at.x - p.Hull(at).at.x) * side > 0f).ToList();
                if (on.Count == 0) break;
                SettlementBuilding from = p.Hull(at), to = on[0];
                float z = Mathf.Lerp(from.at.y, to.at.y, 0.5f);
                p.spans.Add((new HulkGate(at, Meets(from, HulkLandingKit.FormOf(from), z), side), new HulkGate(to.household.name, Meets(to, HulkLandingKit.FormOf(to), z), -side), 0.65f));
                at = to.household.name;
            }
            ends.Add(at);
        }
        p.ways.Add(HulkLanding.DeckOf(p, HulkLanding.Flag, OffTheFlag - 0.4f, 33f));
        foreach (string hull in p.spans.SelectMany(s => new[] { s.from, s.to }).Where(g => g.hull != HulkLanding.Flag).Select(g => g.hull).Distinct())
        {
            var form = HulkLandingKit.FormOf(p.Hull(hull));
            var at = p.spans.SelectMany(s => new[] { s.from, s.to }).Where(g => g.hull == hull).Select(g => g.Along(form)).ToList();
            p.ways.Add(HulkLanding.DeckOf(p, hull, at.Min() - 0.8f, at.Max() + 0.8f));
        }
        foreach (var (from, to, half) in p.spans)
        {
            Vector3 a = HulkLanding.Gate(p, from, HulkSwell.Calm), b = HulkLanding.Gate(p, to, HulkSwell.Calm);
            p.ways.Add(new HulkWay($"the plank from {from.hull} to {to.hull}", HulkWayKind.Bridge, half, half - 0.1f, new[] { new Vector2(a.x, a.z), new Vector2(b.x, b.z) }, new[] { a.y, b.y }));
        }
    }

    static float Meets(SettlementBuilding b, HullForm h, float z)
    {
        float best = At, off = float.MaxValue;
        for (float s = 6f; s <= h.length * 0.56f; s += 0.2f)
        {
            float far = Mathf.Abs(HulkLanding.Stand(b, HulkSwell.Calm).World(h.On(s, 3f, 0f)).z - z);
            if (far < off) (best, off) = (s, far);
        }
        return best;
    }
}
