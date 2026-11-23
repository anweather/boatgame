using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class PalmsStep : RaisingStep
{
    public sealed class Made
    {
        public List<PalmGroves.Palm> palms;
    }

    sealed class Shapes
    {
        public Mesh[] near, far;
    }

    public const int PalmsAFrame = 40;

    public override int MakeOrder => 10;
    public override int RaiseOrder => 90;

    public override void Make(RaisedIsland island)
    {
        var palms = PalmGroves.Place(island.plan, island.worldSeed);
        island.Of<Made>().palms = palms;
        foreach (var p in palms) island.standing.Add(p.Foot);
        island.shade = PalmPlan.Map(PalmGroves.Shade(palms));
    }

    public override IEnumerable Later(RaisedIsland island)
    {
        var islands = island.owner;
        var palms = island.Of<Made>().palms;
        if (islands.palmTrunk == null || islands.palmLeaf == null || palms.Count == 0) yield break;
        var shapes = islands.Kept<Shapes>();
        if (shapes.near == null)
        {
            shapes.near = new Mesh[PalmPlan.Shapes];
            shapes.far = new Mesh[PalmPlan.Shapes];
            for (int i = 0; i < PalmPlan.Shapes; i++)
            {
                shapes.near[i] = PalmShape.Build(PalmPlan.Seed(islands.seed, i), PalmPlan.Height(i), true);
                shapes.far[i] = PalmShape.Build(PalmPlan.Seed(islands.seed, i), PalmPlan.Height(i), false);
            }
        }
        var materials = new[] { islands.palmTrunk, islands.palmFrond != null ? islands.palmFrond : islands.palmLeaf };
        int made = 0;
        foreach (var p in palms)
        {
            var palm = new GameObject("Palm") { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
            palm.transform.SetParent(island.root.transform, false);
            palm.transform.localPosition = p.at;
            palm.transform.localRotation = Quaternion.Euler(0f, p.turn, 0f);
            palm.transform.localScale = Vector3.one * p.size;
            var full = RaisedIsland.Part(palm.transform, "Near", shapes.near[p.shape], null);
            var simple = RaisedIsland.Part(palm.transform, "Far", shapes.far[p.shape], null);
            full.sharedMaterials = materials;
            simple.sharedMaterials = materials;
            var group = palm.AddComponent<LODGroup>();
            group.SetLODs(new[] { new LOD(1f, new Renderer[] { full }), new LOD(0.5f, new Renderer[] { simple }) });
            group.RecalculateBounds();
            islands.Keep(island, new IslandLods { group = group, near = new Renderer[] { full }, far = new Renderer[] { simple }, size = group.size * p.size, nearTo = Reach.PalmNear, farTo = Reach.PalmsSimpleTo });
            full.forceRenderingOff = simple.forceRenderingOff = !island.shown;
            if (++made % PalmsAFrame == 0) yield return null;
        }
    }
}
