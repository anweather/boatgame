using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The starting village as play lays it on seed 1 (#1442): its five round huts, the smokehouse and the dock cut into patches where VillagePatches.Make cuts them, and, for the what-if, its three long houses too, which play gives no patches (walls of woven mats and a pitched thatch, by their own plan's sizes). How near each stands to its nearest neighbour, patch to patch.
public sealed class StartingVillage
{
    static readonly int[] RoundOrder = { HomeVillageData.Weaver, HomeVillageData.NetMender, HomeVillageData.Kept, HomeVillageData.Elders, HomeVillageData.ReefFamily };
    const float RackLong = 3.4f, Deck = 1f, DockWide = 2.4f, HeadDeep = 2.6f, EavesOut = 0.6f;

    readonly HomeVillagePlan plan;
    readonly IslandPlan island;
    readonly List<(string name, HutPlan.Hut hut)> round = new();

    public StartingVillage()
    {
        IslandWorld.Current.GrowHome(true);
        HomeVillageLaid.Fill();
        island = IslandPlan.Home(1);
        plan = HomeVillageLaid.PlanOf(island);
        foreach (int i in RoundOrder)
        {
            var h = plan.huts[i];
            round.Add((h.name, new HutPlan.Hut(new Vector3(h.at.x, h.floor - HutPlan.FloorUp, h.at.y), h.Radius, h.wall, h.peak - h.eaves, h.eaves, h.doorTo)));
        }
        if (Smokehouse() is { } s) round.Add(("the smokehouse", s));
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    HutPlan.Hut? Smokehouse()
    {
        var huts = round.Select(r => r.hut).ToList();
        var toSea = new Vector3(island.villageWay.x, 0f, island.villageWay.y);
        float facing = Mathf.Atan2(toSea.x, toSea.z) * Mathf.Rad2Deg;
        var middle = new Vector3(island.village.x, island.villageLevel, island.village.y);
        var houses = new List<(Vector2 at, float reach)>();
        foreach (var h in plan.huts)
            if (h.form == HomeForm.Long) houses.Add((h.at, 0.5f * new Vector2(h.wide, h.deep).magnitude + 0.2f + HutPlan.Overhang));
        var laid = new List<(Vector2 at, float reach)>(houses)
        {
            (Flat(DockPlan.ShelfAt(island, toSea, DockWide)), Moulds.ShelfLength * 0.5f),
            (Flat(DockPlan.MastAt(island, toSea, DockWide)), 0.5f),
            (Flat(DockPlan.RackAt(island, toSea, DockWide)), RackLong * 0.5f),
        };
        if (CanoeBuild.Yard(island, out var yard, out _, out _)) laid.Add((Flat(yard), Haul.TimberLength * 0.5f));
        var paths = island.WornPaths();
        var end = new Vector3(island.dockFrom.x, 0f, island.dockFrom.y);
        return SmokehousePlan.Find(huts, end, facing, p => island.Height(p), laid, SmokehousePlan.ByTheDock, SmokehousePlan.OffTheWalk, paths)
            ?? SmokehousePlan.Find(huts, middle, facing, p => island.Height(p), laid, null, 0f, paths)
            ?? SmokehousePlan.Find(huts, middle, facing, p => island.Height(p), houses);
    }

    static Patches LongHouse(HomeHut h)
    {
        var set = new Patches();
        const float size = PatchShapes.WoodPatch;
        float w = h.wide * 0.5f, d = h.deep * 0.5f, hx = w + EavesOut, hz = d + EavesOut, rise = h.peak - h.eaves, slant = Mathf.Sqrt(hz * hz + rise * rise);
        var walls = new List<Patches.Skin>();
        void Wall(Vector3 from, Vector3 along)
        {
            int cols = PatchShapes.Fit(along.magnitude, size), rows = PatchShapes.Fit(h.wall, size);
            walls.Add(set.AddGrid($"wall {walls.Count}", PatchMaterial.Wattle, from, along / cols, Vector3.up * (h.wall / rows), cols, rows));
        }
        Wall(new Vector3(-w, 0f, -d), new Vector3(2f * w, 0f, 0f));
        Wall(new Vector3(-w, 0f, d), new Vector3(2f * w, 0f, 0f));
        Wall(new Vector3(-w, 0f, -d), new Vector3(0f, 0f, 2f * d));
        Wall(new Vector3(w, 0f, -d), new Vector3(0f, 0f, 2f * d));
        var roofs = new List<Patches.Skin>();
        for (int s = -1; s <= 1; s += 2)
        {
            int cols = PatchShapes.Fit(hx * 2f, size), rows = PatchShapes.Fit(slant, size);
            roofs.Add(set.AddGrid($"thatch {roofs.Count}", PatchMaterial.Thatch, new Vector3(-hx, h.eaves, s * hz), new Vector3(2f * hx / cols, 0f, 0f), new Vector3(0f, rise, -s * hz) / rows, cols, rows));
        }
        for (int a = 0; a < walls.Count; a++)
        {
            for (int b = a + 1; b < walls.Count; b++) set.LinkSkins(walls[a], walls[b], PatchShapes.Touch);
            foreach (var r in roofs) set.LinkSkins(walls[a], r, PatchShapes.Touch + 0.2f);
        }
        set.LinkSkins(roofs[0], roofs[1], PatchShapes.Touch);
        set.Finish();
        return set;
    }

    public List<Standing> Things(bool longHouses)
    {
        var all = new List<Standing>();
        foreach (var (name, hut) in round)
            all.Add(new Standing(name, BuildingPatches.Hut(new HutPlan.Hut(Vector3.zero, hut.r, hut.wall, hut.roofHigh, hut.eaves, hut.doorTo))) { at = hut.middle });
        if (longHouses)
            foreach (var h in plan.huts)
                if (h.form == HomeForm.Long) all.Add(new Standing(h.name, LongHouse(h)) { at = new Vector3(h.at.x, h.floor, h.at.y), turn = Quaternion.Euler(0f, h.doorTo, 0f) });
        float facing = Mathf.Atan2(island.villageWay.x, island.villageWay.y) * Mathf.Rad2Deg;
        all.Add(new Standing("the dock", BuildingPatches.Dock(DockWide, island.dockLength, OwnRaftPlan.HeadHalfWidth * 2f, HeadDeep)) { at = new Vector3(island.dockFrom.x, Deck, island.dockFrom.y), turn = Quaternion.Euler(0f, facing, 0f) });
        return all;
    }

    public static float Between(Standing a, Standing b)
    {
        float best = float.MaxValue;
        for (int i = 0; i < a.set.Count; i++)
        {
            var p = a.World(i);
            if ((p - b.Middle).magnitude - b.Round > best) continue;
            for (int j = 0; j < b.set.Count; j++) best = Mathf.Min(best, (b.World(j) - p).magnitude);
        }
        return best;
    }

    public static bool Lost(Standing s)
    {
        int thatch = 0, burnt = 0;
        foreach (var skin in s.set.Skins)
        {
            if (skin.material.name != PatchMaterial.Thatch.name) continue;
            thatch += skin.Count;
            burnt += s.set.CountOf(i => s.set.BurntShare(i) >= 1f, skin);
        }
        return thatch > 0 && burnt >= thatch * VillagePatchesPlan.ThatchGoneAt;
    }
}
