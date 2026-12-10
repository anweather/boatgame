using System.Collections.Generic;
using UnityEngine;

// Every lived-in cottage of the valley's fishing quarter and of the six village plans as the interior plan takes it (C147): its walls, door, windows and chimney end exactly as the test grounds draw it (QuarterPieces.Cottage for the quarter, CottageDress for the villages), and its household's trade and standing from the plan's own use of the building (a fisher in the quarter, the cove and the fjord; a farmer, a labourer, the smith or the miller in the field village; a woodman, a charcoal burner or the forester in the forest; a farmer, a quarrier or the miller in the mountains; a reindeer herder (a farmer of the herd) or a sealer (a fisher) on the tundra; the alewife at the cove's alehouse), each laid out by InteriorPlan.
public static class CottageInteriors
{
    public const string Quarter = FishingQuarter.Key;

    public static readonly string[] Places = { Quarter, CoastalVillageDrawn.Key, FieldVillageDrawn.Key, FjordVillageDrawn.Key, ForestVillageDrawn.Key, MountainVillageDrawn.Key, TundraVillageDrawn.Key };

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
        CoastalVillageDrawn.Key => Coastal(),
        FieldVillageDrawn.Key => Field(),
        FjordVillageDrawn.Key => Fjord(),
        ForestVillageDrawn.Key => Forest(),
        MountainVillageDrawn.Key => Mountain(),
        TundraVillageDrawn.Key => Tundra(),
        _ => new List<InteriorCottage>(),
    };

    static List<InteriorCottage> QuarterCottages()
    {
        var plan = FishingQuarter.Plan(TestGrounds.Of(TestGrounds.Valley));
        var list = new List<InteriorCottage>();
        int n = 0;
        foreach (var h in plan.houses)
        {
            n++;
            var c = new InteriorCottage
            {
                name = $"quarter row {h.row} house {n}",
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
                trade = U(h.seed, 5, 1401) < 0.8f ? CottageTrade.Fisher : CottageTrade.Labourer,
                standing = Standing.Low,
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

    static InteriorCottage FromDrawn(VillageHouse h, string place, string name, CottageTrade trade, Standing standing)
    {
        float doorAt = CottageDress.DoorAt(h);
        var c = new InteriorCottage
        {
            name = name,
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
            trade = trade,
            standing = standing,
            seed = h.seed,
        };
        foreach (var o in CottageDress.Openings(h, doorAt)) c.openings.Add(o);
        return c;
    }

    static List<InteriorCottage> Matched<T>(VillageDrawing v, string place, IEnumerable<T> buildings, System.Func<T, Vector2> at, System.Func<T, (bool home, string name, CottageTrade trade, Standing standing)> what)
    {
        var list = new List<InteriorCottage>();
        foreach (var b in buildings)
        {
            var (home, name, trade, standing) = what(b);
            if (!home) continue;
            var p = at(b);
            int best = -1;
            float near = 0.05f;
            for (int i = 0; i < v.houses.Count; i++)
            {
                float d = Vector2.Distance(v.houses[i].at, p);
                if (d < near) { near = d; best = i; }
            }
            if (best >= 0 && !v.houses[best].AFrame) list.Add(FromDrawn(v.houses[best], place, name, trade, standing));
        }
        return list;
    }

    static Standing Of(CoastalStanding s) => s switch { CoastalStanding.Poor => Standing.Low, CoastalStanding.Middling => Standing.Middle, _ => Standing.High };

    static List<InteriorCottage> Coastal()
    {
        var plan = CoastalVillage.Plan();
        return Matched(CoastalVillageDrawn.Of(plan), CoastalVillageDrawn.Key, plan.buildings, b => b.at, b => (b.use is CoastalUse.Cottage or CoastalUse.House or CoastalUse.Alehouse, b.name, b.use == CoastalUse.Alehouse ? CottageTrade.Alewife : CottageTrade.Fisher, Of(b.standing)));
    }

    static List<InteriorCottage> Field()
    {
        var plan = FieldVillage.Make();
        return Matched(FieldVillageDrawn.Of(plan), FieldVillageDrawn.Key, plan.buildings, b => b.at, b =>
        {
            var holder = b.plot != null ? b.plot.holder : FieldVillage.Holder.Cottage;
            return b.use switch
            {
                FieldVillage.Use.Farmhouse => (true, b.name, CottageTrade.Farmer, Standing.Middle),
                FieldVillage.Use.Manor => (true, b.name, CottageTrade.Farmer, Standing.High),
                FieldVillage.Use.MillHouse => (true, b.name, CottageTrade.Miller, Standing.Middle),
                FieldVillage.Use.Cottage => (true, b.name, holder switch
                {
                    FieldVillage.Holder.Smithy => CottageTrade.Smith,
                    FieldVillage.Holder.Mill => CottageTrade.Miller,
                    FieldVillage.Holder.Croft => CottageTrade.Farmer,
                    _ => CottageTrade.Labourer,
                }, Standing.Low),
                _ => (false, b.name, CottageTrade.Labourer, Standing.Low),
            };
        });
    }

    static List<InteriorCottage> Fjord()
    {
        var plan = FjordVillage.Plan;
        return Matched(FjordVillageDrawn.Of(plan), FjordVillageDrawn.Key, plan.buildings, b => b.pad.centre, b => (b.use is FjordUse.Cottage or FjordUse.House, b.name, CottageTrade.Fisher, b.use == FjordUse.House ? Standing.Middle : Standing.Low));
    }

    static List<InteriorCottage> Forest() => Matched(ForestVillageDrawn.Of(), ForestVillageDrawn.Key, ForestVillage.Buildings, b => b.print.at, b => b.use switch
    {
        ForestVillage.Use.Cottage or ForestVillage.Use.Hovel => (true, b.name, CottageTrade.Woodman, Standing.Low),
        ForestVillage.Use.Lodge => (true, b.name, CottageTrade.Forester, Standing.Middle),
        ForestVillage.Use.BurnersHut => (true, b.name, CottageTrade.Collier, Standing.Low),
        _ => (false, b.name, CottageTrade.Woodman, Standing.Low),
    });

    static List<InteriorCottage> Mountain() => Matched(MountainVillageDrawn.Of(), MountainVillageDrawn.Key, MountainVillage.Buildings, b => b.footprint.centre, b => b.use switch
    {
        MountainUse.House => (true, b.name, CottageTrade.Farmer, Standing.Middle),
        MountainUse.Cottage => (true, b.name, CottageTrade.Quarrier, Standing.Low),
        MountainUse.MillerHouse => (true, b.name, CottageTrade.Miller, Standing.Middle),
        _ => (false, b.name, CottageTrade.Quarrier, Standing.Low),
    });

    static List<InteriorCottage> Tundra() => Matched(TundraVillageDrawn.Of(), TundraVillageDrawn.Key, TundraVillage.Buildings, b => b.footprint.centre, b => b.use switch
    {
        TundraUse.House => (true, b.name, CottageTrade.Farmer, TundraVillage.Plot(b.plot).standing == TundraStanding.Better ? Standing.Middle : Standing.Low),
        TundraUse.Cottage => (true, b.name, CottageTrade.Fisher, Standing.Low),
        _ => (false, b.name, CottageTrade.Fisher, Standing.Low),
    });
}
