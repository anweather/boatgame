using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class PlantsStep : RaisingStep
{
    public sealed class Made
    {
        public List<BeachPlants.Piece> beach;
        public List<InlandPlants.Piece> inland;
        public List<FallenPalms.Log> fallen;
        public List<FloraPiece> flora;
        public PlantStand plants;
        public FloraStand floraStand;
    }

    public override int MakeOrder => 50;
    public override int RaiseOrder => 70;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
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
        if (plan.Grown == null) return;
        var zones = new GrownForest.Zones(plan);
        GrownForest.OutOfTheStreams(plan, zones, g.beach, p => new Vector2(p.at.x, p.at.z));
        GrownForest.OutOfTheStreams(plan, zones, g.flora, p => p.Local);
        GrownForest.OutOfTheStreams(plan, zones, g.inland, p => new Vector2(p.at.x, p.at.z));
    }

    public const double MeshesMsAFrame = 4.0;
    public const string Flora = "PlantsStep.Flora", Plants = "PlantsStep.Plants", Kept = "PlantsStep.Kept", Trunks = "PlantsStep.Trunks";

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.flora == null) yield break;
        var plan = island.plan;
        var material = island.owner.forestTree;
        if (material != null)
        {
            foreach (var _ in FloraStand.MeshesInParts(MeshesMsAFrame)) yield return null;
            using (Cost.Of(Flora)) g.floraStand = new FloraStand(plan, g.flora, material);
            yield return null;
        }
        var centre = new Vector3(plan.centre.x, 0f, plan.centre.y);
        using (Cost.Of(Trunks))
        {
            SolidTrunks.Drop(plan, SolidFloraTrees);
            foreach (var f in g.flora)
            {
                if (f.trunk <= 0f) continue;
                var foot = centre + f.at;
                SolidTrunks.Add(plan, SolidFloraTrees, foot, foot + Vector3.up * Mathf.Min(f.size.y * 0.5f, SolidTrunks.High + 0.5f), f.trunk, f.kind.ToString());
            }
        }
        if (g.beach == null || g.inland == null || g.fallen == null) yield break;
        if (material != null)
        {
            yield return null;
            foreach (var _ in PlantStand.ShapesInParts(MeshesMsAFrame)) yield return null;
            using (Cost.Of(Plants)) g.plants = new PlantStand(plan, g.beach, g.inland, g.fallen, material);
        }
        yield return null;
        using (Cost.Of(Kept)) InlandPlants.Keep(new InlandPlants.Stand(plan, g.inland));
        yield return null;
        using (Cost.Of(Trunks))
        {
            SolidTrunks.Drop(plan, SolidScrewpines);
            foreach (var p in g.inland)
            {
                if (p.kind != InlandPlants.Kind.Screwpine) continue;
                var turn = Quaternion.Euler(0f, p.turn, 0f);
                var foot = centre + p.at;
                SolidTrunks.Add(plan, SolidScrewpines, foot + Vector3.up * (0.08f * p.size.y), foot + turn * Vector3.Scale(new Vector3(0.03f, 0.5f, 0f), p.size), 0.035f * p.size.x + 0.05f, "Screwpine");
            }
        }
        yield return null;
        var logs = new GameObject("Fallen palms") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        logs.transform.SetParent(island.root.transform, false);
        foreach (var f in g.fallen)
        {
            var log = new GameObject("Fallen palm") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
            log.transform.SetParent(logs.transform, false);
            log.transform.SetPositionAndRotation(island.Centre + f.middle, Quaternion.LookRotation(f.way, Vector3.up));
            var c = log.AddComponent<CapsuleCollider>();
            c.direction = 2;
            c.radius = f.across * 0.5f;
            c.height = f.length;
        }
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        if (!island.shown) return;
        island.Of<Made>().plants?.Draw(eye);
        island.Of<Made>().floraStand?.Draw(eye);
    }

    public const int SolidScrewpines = 2, SolidFloraTrees = 3;
    public const float FloraClear = 0.8f;

    public override void Drop(RaisedIsland island)
    {
        SolidTrunks.Drop(island.plan, SolidScrewpines);
        SolidTrunks.Drop(island.plan, SolidFloraTrees);
        var g = island.Of<Made>();
        g.plants?.Release();
        g.plants = null;
        g.floraStand?.Release();
        g.floraStand = null;
        InlandPlants.Drop(island.plan);
    }
}
