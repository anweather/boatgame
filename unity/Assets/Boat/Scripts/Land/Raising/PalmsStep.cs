using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class PalmsStep : RaisingStep
{
    public sealed class Made
    {
        public List<PalmGroves.Palm> palms;
        public PalmStand stand;
    }

    sealed class Shapes
    {
        public Mesh[] near, far, distant;
        public PalmStand.Shapes stand;
    }

    public const int PalmsAFrame = 40;

    public const int SolidPalms = 1;

    public override int MakeOrder => 10;
    public override bool MadeFromThePlanAlone => true;
    public override int RaiseOrder => 90;
    public override int DrawRound => 1;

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
            shapes.distant = new Mesh[PalmPlan.Shapes];
            for (int i = 0; i < PalmPlan.Shapes; i++)
            {
                shapes.near[i] = PalmShape.Build(PalmPlan.Seed(islands.seed, i), PalmPlan.Height(i), true);
                shapes.far[i] = PalmShape.Build(PalmPlan.Seed(islands.seed, i), PalmPlan.Height(i), false);
                shapes.distant[i] = PalmShape.Build(PalmPlan.Seed(islands.seed, i), PalmPlan.Height(i), PalmShape.Detail.Distant);
            }
        }
        var materials = new[] { islands.palmTrunk, islands.palmFrond != null ? islands.palmFrond : islands.palmLeaf };
        SolidTrunks.Drop(island.plan, SolidPalms);
        if (!TreeLevels.Off) shapes.stand ??= PalmStand.Shapes.Of(shapes.near, shapes.far, shapes.distant, materials[0], materials[1]);
        if (!TreeLevels.Off && shapes.stand != null)
        {
            island.Of<Made>().stand = new PalmStand(shapes.stand, island.root.transform, palms);
            int laid = 0;
            foreach (var p in palms)
            {
                var place = island.root.transform.localToWorldMatrix * Matrix4x4.TRS(p.at, Quaternion.Euler(0f, p.turn, 0f), Vector3.one * p.size);
                Solid(island.plan, place, PalmPlan.Seed(islands.seed, p.shape), PalmPlan.Height(p.shape), p.size);
                if (++laid % PalmsAFrame == 0) yield return null;
            }
            yield break;
        }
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
            Solid(island.plan, palm.transform.localToWorldMatrix, PalmPlan.Seed(islands.seed, p.shape), PalmPlan.Height(p.shape), p.size);
            if (++made % PalmsAFrame == 0) yield return null;
        }
    }

    public override void End(Islands islands)
    {
        var shapes = islands.Kept<Shapes>();
        shapes.stand?.Release();
        shapes.stand = null;
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        if (!island.shown) return;
        island.Of<Made>().stand?.Draw(eye);
    }

    public override void Drop(RaisedIsland island)
    {
        SolidTrunks.Drop(island.plan, SolidPalms);
        var g = island.Of<Made>();
        g.stand?.Release();
        g.stand = null;
    }

    static void Solid(IslandPlan plan, Matrix4x4 palm, int seed, float height, float size)
    {
        float tall = height * size, radius = (0.19f * (height / 7f + 0.4f) + 0.12f) * size;
        Vector3 At(float metres) => palm.MultiplyPoint3x4(PalmPlan.Spine(seed, height, Mathf.Clamp01(metres / tall)));
        SolidTrunks.Add(plan, SolidPalms, At(0f), At(1.2f), radius, "Palm");
        SolidTrunks.Add(plan, SolidPalms, At(1.2f), At(SolidTrunks.High + 0.5f), radius * 0.8f, "Palm", false);
    }
}
