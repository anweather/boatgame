using System.Collections.Generic;
using UnityEngine;

// An island's plants made off the main thread, the half the core holds: the zone, shore and garden flora, the beach's and inland plants and the fallen palms laid from the plan and the ground round what already stands, kept out of the grown island's streams; raising and drawing them is PlantsStep.cs.
public sealed partial class PlantsStep : RaisingStep
{
    public sealed partial class Made
    {
        public List<BeachPlants.Piece> beach;
        public List<InlandPlants.Piece> inland;
        public List<FallenPalms.Log> fallen;
        public List<FloraPiece> flora;
    }

    public override int MakeOrder => 50;
    public override int RaiseOrder => 70;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (island.Kept.Read("plants", r => (g.beach, g.inland, g.fallen, g.flora) = (Listed(r.Take<BeachPlants.Piece>()), Listed(r.Take<InlandPlants.Piece>()), Listed(r.Take<FallenPalms.Log>()), Listed(r.Take<FloraPiece>()))))
        {
            PlantStand.Prepare();
            if (g.flora != null) FloraStand.Prepare();
            BrokenCliffsStep.PalmsOff(island);
            return;
        }
        Lay(island);
        Bent(island.plan, g.flora);
        BrokenCliffsStep.Seat(island, g);
        BrokenCliffsStep.PalmsOff(island);
        var (beach, inland, fallen, flora) = (g.beach?.ToArray(), g.inland?.ToArray(), g.fallen?.ToArray(), g.flora?.ToArray());
        island.Kept.Keep("plants", w =>
        {
            w.Put(beach);
            w.Put(inland);
            w.Put(fallen);
            w.Put(flora);
        });
    }

    static List<T> Listed<T>(T[] all) => all == null ? null : new List<T>(all);

    static void Bent(IslandPlan plan, List<FloraPiece> flora)
    {
        var blown = flora == null ? null : WindGrown.Over(p => plan.Height(plan.centre + p), plan.wind);
        for (int k = 0; blown != null && k < flora.Count; k++)
        {
            var p = flora[k];
            if (p.trunk <= 0f) continue;
            p.lean = WindCushion.Bent(blown.At(p.Local), plan.wind);
            flora[k] = p;
        }
    }

    static void Lay(RaisedIsland island)
    {
        var plan = island.plan;
        var g = island.Of<Made>();
        if (plan.tall != null)
        {
            g.flora = ZoneFlora.Build(plan, island.heights, island.n, island.step, island.layers, null, island.standing);
            FloraStand.Prepare();
            return;
        }
        var palms = island.Of<PalmsStep.Made>().palms;
        if (IslandPlantsStep.Home(plan))
        {
            Home(island, g, palms);
            return;
        }
        if (IslandPlantsStep.Plants(plan))
        {
            g.fallen = FallenPalms.Place(plan, palms, island.heights, island.n, island.step);
            g.fallen.RemoveAll(f => plan.planted.FromAWay(f.Middle) < f.length * 0.5f);
            g.beach = BeachPlants.Build(plan, island.heights, island.n, island.step, island.standing).FindAll(p => !plan.living && (BeachPlants.IsWrack(p.kind) || plan.palms > 0f));
            g.inland = new List<InlandPlants.Piece>();
            PlantStand.Prepare();
            return;
        }
        g.fallen = FallenPalms.Place(plan, palms, island.heights, island.n, island.step);
        var stems = new List<Vector2>(island.standing);
        foreach (var f in g.fallen) stems.Add(f.Middle);
        g.beach = BeachPlants.Build(plan, island.heights, island.n, island.step, stems);
        var shade = PalmGroves.Shade(palms);
        g.flora = ShoreFlora.Build(plan, island.heights, island.n, island.step, island.layers, shade, g.beach, stems);
        g.flora.AddRange(GardenFlora.Build(plan, island.heights, island.n, island.step, island.layers, shade, stems));
        g.flora.AddRange(ZoneFlora.ClearOf(ZoneFlora.Build(plan, island.heights, island.n, island.step, island.layers, shade, stems), g.flora));
        var rounds = new List<InlandPlants.Round>();
        foreach (var f in g.flora) rounds.Add(new InlandPlants.Round { at = f.Local, reach = f.Reach * FloraClear });
        foreach (var f in g.fallen)
            for (int k = -2; k <= 2; k++) rounds.Add(new InlandPlants.Round { at = f.Middle + f.Way * (f.length * 0.25f * k), reach = f.length * 0.15f });
        g.inland = InlandPlants.Build(plan, island.heights, island.n, island.step, island.layers, shade, g.beach, rounds);
        PlantStand.Prepare();
        FloraStand.Prepare();
        g.inland.AddRange(FallenPalms.Ferns(plan, palms, g.fallen, island.heights, island.n, island.step));
        if (plan.cay != null)
        {
            g.beach.RemoveAll(p => !BeachPlants.IsWrack(p.kind) && plan.cay.Kept(p.Local, p.size.z * 0.8f));
            plan.cay.OffThePlaces(g.flora, p => p.Local, p => p.Reach);
            plan.cay.OffThePlaces(g.inland, p => new Vector2(p.at.x, p.at.z), p => p.Reach);
            plan.cay.OffThePlaces(g.fallen, f => f.Middle, f => f.length * 0.5f);
        }
        OffTheRiver(plan, g);
        if (plan.Grown == null) return;
        var zones = new GrownForest.Zones(plan);
        GrownForest.OutOfTheStreams(plan, zones, g.beach, p => new Vector2(p.at.x, p.at.z));
        GrownForest.OutOfTheStreams(plan, zones, g.flora, p => p.Local);
        GrownForest.OutOfTheStreams(plan, zones, g.inland, p => new Vector2(p.at.x, p.at.z));
        HomePlaces.OffThePlaces(plan, g.beach, p => p.Local, p => Mathf.Max(p.size.x, p.size.z) * 0.5f);
        HomePlaces.OffThePlaces(plan, g.flora, p => p.Local, p => p.Reach);
        HomePlaces.OffThePlaces(plan, g.inland, p => p.Local, p => p.Reach);
        HomePlaces.OffThePlaces(plan, g.fallen, f => f.Middle, f => f.length * 0.5f);
    }

    static void OffTheRiver(IslandPlan plan, Made g)
    {
        if (plan.made is BrookGround brook)
        {
            g.beach.RemoveAll(p => brook.land.Grows(p.Local, 0.4f));
            g.flora.RemoveAll(p => brook.land.Grows(p.Local, 0.5f));
            g.inland.RemoveAll(p => brook.land.Grows(p.Local, 0.5f));
        }
        if (RiverGround.In(plan.made) is not { land: var land }) return;
        g.beach.RemoveAll(p => land.Grows(p.Local, BeachPlants.IsWrack(p.kind) ? 0.5f : RiverGrowth.Wide));
        g.flora.RemoveAll(p => land.Grows(p.Local, RiverGrowth.Wide));
        g.inland.RemoveAll(p => land.Grows(p.Local, RiverGrowth.Wide));
    }

    static void Home(RaisedIsland island, Made g, List<PalmGroves.Palm> palms)
    {
        var plan = island.plan;
        var home = plan.planted.home;
        var hidden = new List<Vector2>(island.standing);
        g.fallen = FallenPalms.Place(plan, palms, island.heights, island.n, island.step);
        g.fallen.RemoveAll(f => home.gardens.Holds(f.Middle, f.length * 0.5f) || plan.planted.FromAWay(f.Middle) < f.length * 0.5f || home.At(f.Middle).shore < 0.3f);
        foreach (var f in g.fallen) hidden.Add(f.Middle);
        var shade = PalmGroves.Shade(palms);
        g.beach = BeachPlants.Build(plan, island.heights, island.n, island.step, hidden);
        g.flora = ShoreFlora.Build(plan, island.heights, island.n, island.step, island.layers, shade, g.beach, hidden);
        g.flora.AddRange(GardenFlora.Build(plan, island.heights, island.n, island.step, island.layers, shade, hidden));
        g.inland = new List<InlandPlants.Piece>();
        PlantStand.Prepare();
        FloraStand.Prepare();
        g.beach.RemoveAll(p => home.FromAStream(p.Local) < GrownForest.StreamClear);
        g.flora.RemoveAll(p => p.trunk > 0f && (p.Local - home.walk.village).magnitude > HomePlanted.VillageTrees && home.walk.Hides(p.Local, p.Reach * 0.8f, p.at.y + p.size.y));
        g.flora.RemoveAll(p => home.FromAStream(p.Local) < GrownForest.StreamClear || home.gardens.Holds(p.Local, 0.6f));
        HomePlaces.OffThePlaces(plan, g.beach, p => p.Local, p => Mathf.Max(p.size.x, p.size.z) * 0.5f);
        HomePlaces.OffThePlaces(plan, g.flora, p => p.Local, p => p.Reach);
        HomePlaces.OffThePlaces(plan, g.fallen, f => f.Middle, f => f.length * 0.5f);
    }

    public const double MeshesMsAFrame = 4.0;
    public const string Flora = "PlantsStep.Flora", Plants = "PlantsStep.Plants", Kept = "PlantsStep.Kept", Trunks = "PlantsStep.Trunks";

    public const int SolidScrewpines = 2, SolidFloraTrees = 3;
    public const float FloraClear = 0.8f;
}
