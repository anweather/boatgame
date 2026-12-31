using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class PlantsStep : RaisingStep
{
    public sealed partial class Made
    {
        public PlantStand plants;
        public FloraStand floraStand;
    }

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        var plan = island.plan;
        var material = island.owner.forestTree;
        var centre = new Vector3(plan.centre.x, 0f, plan.centre.y);
        if (g.flora != null)
            foreach (var _ in FloraRaised(island, g, material, centre)) yield return null;
        if (g.beach == null || g.inland == null || g.fallen == null) yield break;
        if (material != null)
        {
            yield return null;
            foreach (var _ in PlantStand.ShapesInParts(MeshesMsAFrame)) yield return null;
            using (Cost.Of(Plants)) g.plants = new PlantStand(plan, BeachLook.Shown > 0f ? g.beach.FindAll(p => p.kind != BeachPlants.Kind.Weed) : g.beach, g.inland, g.fallen, material);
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

    static IEnumerable FloraRaised(RaisedIsland island, Made g, Material material, Vector3 centre)
    {
        var plan = island.plan;
        if (material != null)
        {
            foreach (var _ in FloraStand.MeshesInParts(MeshesMsAFrame)) yield return null;
            using (Cost.Of(Flora)) g.floraStand = new FloraStand(plan, g.flora, material);
            yield return null;
        }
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
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        if (!island.shown) return;
        var g = island.Of<Made>();
        var hills = island.Of<LandShownStep.Made>().hills;
        if (g.plants != null)
        {
            g.plants.hills = hills;
            g.plants.Draw(eye);
        }
        if (g.floraStand == null) return;
        g.floraStand.hills = hills;
        g.floraStand.Draw(eye);
    }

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
