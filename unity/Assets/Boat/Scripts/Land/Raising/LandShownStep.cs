using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// What of an island's near land is shown (#1647) in Unity: each square of its ground, its rocks and its path's stones drawn in the shape its distance asks for (LandLevels), and what the island's own hills hide from the eye left to throw its shadow only. The plants' and the cliffs' drawers ask the same hills. Every square's shapes are one renderer's meshes, changed over at distances where nothing they differ by is as wide as a dot.
public sealed partial class LandShownStep : RaisingStep
{
    sealed class Square
    {
        public LandLevels of;
        public MeshRenderer drawn;
        public MeshFilter filter;
        public Mesh[] meshes;
        public ShadowCastingMode shadows;
        public int level;
        public bool hidden;
    }

    public sealed partial class Made
    {
        readonly List<Square> squares = new();
        readonly HiddenBoxes hidden = new();
        Vector3 looked = Vector3.one * float.MaxValue;

        public int Count => squares.Count;

        public void Add(LandLevels of, MeshRenderer drawn, Mesh[] meshes)
        {
            squares.Add(new Square { of = of, drawn = drawn, filter = drawn.GetComponent<MeshFilter>(), meshes = meshes, shadows = drawn.shadowCastingMode });
        }

        public void Look(Vector3 eye, Vector3 centre)
        {
            bool again = hidden.Look(hills, squares.Count);
            if (!again && (eye - looked).sqrMagnitude < LooksPast * LooksPast) return;
            looked = eye;
            foreach (var s in squares)
            {
                int level = s.of.At(s.of.Away(eye - centre), s.level);
                if (level != s.level) s.filter.sharedMesh = s.meshes[s.level = level];
                bool hides = hills != null && hills.Hides(s.of.lo + centre, s.of.hi + centre);
                if (hides == s.hidden) continue;
                s.hidden = hides;
                Hide(s.drawn, hides, s.shadows);
            }
        }

        public void Drop()
        {
            foreach (var s in squares)
                foreach (var mesh in s.meshes) RaisedIsland.Destroy(mesh);
            squares.Clear();
        }
    }

    public const float LooksPast = 1f;

    public static void Hide(Renderer drawn, bool hidden, ShadowCastingMode shadows)
    {
        if (shadows == ShadowCastingMode.Off) drawn.enabled = !hidden;
        else drawn.shadowCastingMode = hidden ? ShadowCastingMode.ShadowsOnly : shadows;
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        if (eye == null || !island.shown) return;
        using var cost = Cost.Of("LandShownStep.Draw");
        var g = island.Of<Made>();
        var at = eye.transform.position;
        g.hills?.Look(at, GameClock.Scripted || !Application.isPlaying);
        g.Look(at, island.Centre);
    }

    public override void Drop(RaisedIsland island)
    {
        var g = island.Of<Made>();
        g.Drop();
        g.hills = null;
    }
}
