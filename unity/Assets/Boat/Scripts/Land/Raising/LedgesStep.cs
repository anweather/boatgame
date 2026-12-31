using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The pass through broken ledges raised (704): each quarter of its rock a mesh in the island's own material, laid out as its loose rocks are, changed for a coarser one farther off and gone past SeenTo; a body stands on the finest, baked with the ground. The carved boat is drawn from close by and is nothing one can take.
public sealed partial class LedgesStep : RaisingStep
{
    public sealed class Shown
    {
        public LandLevels square;
        public Mesh[] meshes;
        public MeshRenderer part;
        public MeshFilter filter;
        public int level;
    }

    public sealed partial class Made
    {
        public readonly List<Shown> shown = new();
        public Mesh boatMesh;
        public MeshRenderer boatPart;
    }

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.quarters == null) yield break;
        foreach (var quarter in g.quarters)
        {
            var s = new Shown { square = quarter.square, meshes = new Mesh[quarter.levels.Length] };
            for (int l = 0; l < s.meshes.Length; l++)
            {
                s.meshes[l] = RocksStep.LaidWithLooks("Ledges", quarter.levels[l]);
                yield return null;
            }
            s.part = RaisedIsland.Part(island.root.transform, "Ledges", s.meshes[0], island.owner.material);
            s.filter = s.part.GetComponent<MeshFilter>();
            island.near.Add(s.part);
            g.shown.Add(s);
        }
        g.quarters = null;
        g.boatMesh = PathStepsStep.ThingsOf(g.boat);
        g.boatPart = RaisedIsland.Part(island.root.transform, "A carved boat", g.boatMesh, PathStepsStep.Things);
        g.boat = null;
    }

    public override IEnumerable<Mesh> Solids(RaisedIsland island)
    {
        foreach (var s in island.Of<Made>().shown) yield return s.meshes[0];
    }

    public override IEnumerable<Mesh> DrawnApart(RaisedIsland island)
    {
        foreach (var s in island.Of<Made>().shown)
            foreach (var mesh in s.meshes) yield return mesh;
    }

    public override IEnumerable CollideInParts(RaisedIsland island)
    {
        foreach (var s in island.Of<Made>().shown)
        {
            var on = island.root.AddComponent<MeshCollider>();
            on.sharedMesh = s.meshes[0];
            island.colliders.Add(on);
            yield return null;
        }
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        var g = island.Of<Made>();
        if (eye == null || g.shown.Count == 0) return;
        var from = eye.transform.position - island.Centre;
        foreach (var s in g.shown)
        {
            float away = s.square.Away(from);
            int level = s.square.At(away, s.level);
            if (level != s.level) s.filter.sharedMesh = s.meshes[s.level = level];
            s.part.shadowCastingMode = level < 2 ? ShadowCastingMode.On : ShadowCastingMode.Off;
            s.part.forceRenderingOff = !island.shown || away > SeenTo;
        }
        g.boatPart.forceRenderingOff = !island.shown || (g.boatAt - from).sqrMagnitude > BoatSeenTo * BoatSeenTo;
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        foreach (var s in g.shown)
            foreach (var mesh in s.meshes) RaisedIsland.Destroy(mesh);
        g.shown.Clear();
        RaisedIsland.Destroy(g.boatMesh);
    }
}
