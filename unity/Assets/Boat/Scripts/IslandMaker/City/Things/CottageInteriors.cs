using System.Collections.Generic;
using UnityEngine;

// Every lived-in cottage of the valley's fishing quarter and of the six village plans as the interior plan takes it (C147): its walls, door, windows and chimney end exactly as the test grounds draw it (QuarterPieces.Cottage for the quarter, CottageDress for the villages), and its household's trade and standing from its building's household in the settlement plan (SettlementHousehold, set by each maker from its own use of the building: a fisher in the quarter, the cove and the fjord; a farmer, a labourer, the smith or the miller in the field village; a woodman, a charcoal burner or the forester in the forest; a farmer, a quarrier or the miller in the mountains; a reindeer herder (a farmer of the herd) or a sealer (a fisher) on the tundra; the alewife at the cove's alehouse), each laid out by InteriorPlan.
public static class CottageInteriors
{
    public const string Quarter = FishingQuarter.Key;

    public static readonly string[] Places = { Quarter, CoastalVillage.Key, FieldVillage.Key, FjordVillage.Key, ForestVillage.Key, MountainVillage.Key, TundraVillage.Key };

    static readonly Dictionary<string, List<InteriorLayout>> made = new();

    static float U(int a, int b, int c) => 0.5f + 0.5f * TestGround.Hash(a, b, c);

    public static List<InteriorLayout> Of(string place)
    {
        if (made.TryGetValue(place, out var kept)) return kept;
        var list = new List<InteriorLayout>();
        foreach (var c in Cottages(place)) list.Add(InteriorPlan.Lay(c));
        made[place] = list;
        return list;
    }

    public static IEnumerable<InteriorLayout> All()
    {
        foreach (var p in Places)
            foreach (var l in Of(p)) yield return l;
    }

    public static List<InteriorCottage> Cottages(string place) => place switch
    {
        Quarter => QuarterCottages(),
        CoastalVillage.Key or FieldVillage.Key or FjordVillage.Key or ForestVillage.Key or MountainVillage.Key or TundraVillage.Key => Lived(TestGroundVillages.Plan(place)),
        _ => new List<InteriorCottage>(),
    };

    static List<InteriorCottage> QuarterCottages()
    {
        var plan = TestGroundVillages.Quarter;
        var settled = TestGroundVillages.Plan(Quarter);
        var list = new List<InteriorCottage>();
        int n = 0;
        foreach (var h in plan.houses)
        {
            var household = settled.buildings[n++].household;
            var c = new InteriorCottage
            {
                name = household.name,
                place = Quarter,
                corner = h.pad.World(new Vector2(-h.wide * 0.5f, -h.pad.deep * 0.5f + FishingQuarter.Apron)),
                turn = h.pad.turn,
                floor = h.pad.floor,
                wide = h.wide,
                deep = h.deep,
                thick = h.boards ? 0.12f : 0.5f,
                doorAt = h.doorAt,
                hearthLeft = U(h.seed, 2, 703) < 0.5f,
                chimney = h.chimney,
                trade = household.trade,
                standing = household.standing,
                seed = h.seed,
            };
            float window = 0.6f + 0.15f * U(h.seed, 1, 701);
            float other = h.doorAt > h.wide * 0.5f ? Mathf.Max(0.35f, h.doorAt - 1.3f) : Mathf.Min(h.wide - window - 0.35f, h.doorAt + 1.6f);
            c.openings.Add((0, new KitOpening(h.doorAt, 0.9f, 1.85f)));
            if (h.wide > 4.4f) c.openings.Add((0, new KitOpening(other, window, 0.6f, 1f)));
            c.openings.Add((2, new KitOpening((h.deep - 2f * c.thick) * 0.5f - 0.3f, 0.55f, 0.5f, 1.1f)));
            list.Add(c);
        }
        return list;
    }

    static InteriorCottage FromDrawn(SettlementBuilding h, string place)
    {
        float doorAt = CottageDress.DoorAt(h);
        var c = new InteriorCottage
        {
            name = h.household.name,
            place = place,
            corner = CottageDress.Corner(h),
            turn = h.Turn,
            floor = h.floor,
            wide = h.wide,
            deep = h.deep,
            thick = CottageDress.Thick(h.walling),
            doorAt = doorAt,
            hearthLeft = U(h.seed, 2, 703) < 0.5f,
            chimney = h.chimney,
            trade = h.household.trade,
            standing = h.household.standing,
            seed = h.seed,
        };
        foreach (var o in CottageDress.Openings(h, doorAt)) c.openings.Add(o);
        return c;
    }

    static List<InteriorCottage> Lived(SettlementPlan v)
    {
        var list = new List<InteriorCottage>();
        foreach (var b in v.buildings)
            if (b.household.lived && !b.AFrame) list.Add(FromDrawn(b, v.key));
        return list;
    }
}
