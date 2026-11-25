using System.Collections.Generic;
using UnityEngine;

public sealed class PlantsStep : RaisingStep
{
    public sealed class Made
    {
        public List<BeachPlants.Piece> beach;
        public List<InlandPlants.Piece> inland;
        public List<FallenPalms.Log> fallen;
        public PlantStand plants;
    }

    public override int MakeOrder => 50;
    public override int RaiseOrder => 70;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        var plan = island.plan;
        if (plan.tall != null) return;
        var g = island.Of<Made>();
        var palms = island.Of<PalmsStep.Made>().palms;
        g.fallen = FallenPalms.Place(plan, palms, island.heights, island.n, island.step);
        var stems = new List<Vector2>(island.standing);
        foreach (var f in g.fallen) stems.Add(f.Middle);
        g.beach = BeachPlants.Build(plan, island.heights, island.n, island.step, stems);
        var rounds = new List<InlandPlants.Round>();
        foreach (var f in g.fallen)
            for (int k = -2; k <= 2; k++) rounds.Add(new InlandPlants.Round { at = f.Middle + f.Way * (f.length * 0.25f * k), reach = f.length * 0.15f });
        g.inland = InlandPlants.Build(plan, island.heights, island.n, island.step, island.layers, PalmGroves.Shade(palms), g.beach, rounds);
        PlantStand.Prepare();
        g.inland.AddRange(FallenPalms.Ferns(plan, palms, g.fallen, island.heights, island.n, island.step));
    }

    public override void Raise(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.beach == null || g.inland == null || g.fallen == null) return;
        var plan = island.plan;
        var material = island.owner.forestTree;
        if (material != null) g.plants = new PlantStand(plan, g.beach, g.inland, g.fallen, material);
        InlandPlants.Keep(new InlandPlants.Stand(plan, g.inland));
        SolidTrunks.Drop(plan, SolidScrewpines);
        var centre = new Vector3(plan.centre.x, 0f, plan.centre.y);
        foreach (var p in g.inland)
        {
            if (p.kind != InlandPlants.Kind.Screwpine) continue;
            var turn = Quaternion.Euler(0f, p.turn, 0f);
            var foot = centre + p.at;
            SolidTrunks.Add(plan, SolidScrewpines, foot + Vector3.up * (0.08f * p.size.y), foot + turn * Vector3.Scale(new Vector3(0.03f, 0.5f, 0f), p.size), 0.035f * p.size.x + 0.05f, "Screwpine");
        }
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
    }

    public const int SolidScrewpines = 2;

    public override void Drop(RaisedIsland island)
    {
        SolidTrunks.Drop(island.plan, SolidScrewpines);
        var g = island.Of<Made>();
        g.plants?.Release();
        g.plants = null;
        InlandPlants.Drop(island.plan);
    }
}
