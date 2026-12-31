using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// What of an island's near land is shown (#1647) in Unity: each square of its ground, its rocks and its path's stones drawn in the shape its distance asks for (LandLevels), what the island's own hills hide from the eye left to throw its shadow only, and what can throw none where a shadow is drawn (ShadeThrown) not handed over for one. The near shapes are a square's own mesh; the far ones are joined with their neighbours' (JoinedDrawn), a square's own far shape then throwing the shade alone. The plants' and the cliffs' drawers ask the same hills. The shapes change over at distances where nothing they differ by is as wide as a dot.
public sealed partial class LandShownStep : RaisingStep
{
    sealed class Square
    {
        public LandLevels of;
        public MeshRenderer drawn;
        public MeshFilter filter;
        public Mesh[] meshes;
        public IJoinedDrawn joined;
        public int[] pieces;
        public bool casts, castsFar, looked;
        public int level;
    }

    public sealed partial class Made
    {
        readonly List<Square> squares = new();
        readonly List<IJoinedDrawn> joins = new();
        readonly List<(MeshRenderer drawn, Vector3 lo, Vector3 hi)> thrown = new();
        readonly HiddenBoxes hidden = new();
        Vector3 looked = Vector3.one * float.MaxValue;
        ShadeThrown shade;

        public int Count => squares.Count;

        public IEnumerable<Mesh> Shapes
        {
            get
            {
                foreach (var s in squares)
                    foreach (var mesh in s.meshes) yield return mesh;
                foreach (var (drawn, _, _) in thrown)
                    if (drawn != null) yield return drawn.GetComponent<MeshFilter>().sharedMesh;
            }
        }

        public void Add(LandLevels of, MeshRenderer drawn, Mesh[] meshes, IJoinedDrawn joined = null, int[] pieces = null, bool castsFar = false)
        {
            squares.Add(new Square { of = of, drawn = drawn, filter = drawn.GetComponent<MeshFilter>(), meshes = meshes, joined = joined, pieces = pieces, casts = drawn.shadowCastingMode != ShadowCastingMode.Off, castsFar = castsFar });
            if (joined != null && !joins.Contains(joined)) joins.Add(joined);
        }

        public void Throws(MeshRenderer drawn)
        {
            var box = drawn.GetComponent<MeshFilter>().sharedMesh.bounds;
            thrown.Add((drawn, box.min, box.max));
        }

        public void Look(Vector3 eye, Vector3 centre)
        {
            for (int k = hidden.Known(hills, squares.Count); k < squares.Count; k++) hidden.Add(squares[k].of.lo + centre, squares[k].of.hi + centre);
            bool again = hidden.Changed();
            var light = MainLight;
            if (!again && !shade.Turned(light) && (eye - looked).sqrMagnitude < LooksPast * LooksPast) return;
            looked = eye;
            shade = new ShadeThrown(eye - centre, light);
            for (int k = 0; k < squares.Count; k++) Show(squares[k], eye - centre, hidden[k]);
            foreach (var (drawn, lo, hi) in thrown) drawn.enabled = shade.Falls(lo, hi);
            foreach (var j in joins) j.Hand();
        }

        void Show(Square s, Vector3 eye, bool hides)
        {
            int was = s.level, level = s.of.At(s.of.Away(eye), was);
            int own = Mathf.Min(level, s.meshes.Length - 1);
            if (level != was || !s.looked)
            {
                s.filter.sharedMesh = s.meshes[own];
                s.level = level;
            }
            bool joined = level >= s.meshes.Length;
            if (s.joined != null)
                for (int l = s.meshes.Length; l < s.pieces.Length; l++)
                    if (s.pieces[l] >= 0) s.joined.Show(s.pieces[l], l == level && !hides);
            s.looked = true;
            Hide(s.drawn, hides || joined, s.casts && (!joined || s.castsFar) && shade.Falls(s.of.lo, s.of.hi));
        }

        public void Drop()
        {
            foreach (var s in squares)
                foreach (var mesh in s.meshes) RaisedIsland.Destroy(mesh);
            foreach (var (drawn, _, _) in thrown)
                if (drawn != null) RaisedIsland.Destroy(drawn.GetComponent<MeshFilter>().sharedMesh);
            thrown.Clear();
            squares.Clear();
            joins.Clear();
        }
    }

    public const float LooksPast = 1f;

    static readonly int MainLightId = Shader.PropertyToID("_MainLightPosition");

    public static Vector3 MainLight
    {
        get
        {
            Vector3 to = Shader.GetGlobalVector(MainLightId);
            return to.sqrMagnitude > 0.5f ? to.normalized : Vector3.right;
        }
    }

    public static void Hide(Renderer drawn, bool hidden, bool casts)
    {
        var mode = !casts ? ShadowCastingMode.Off : hidden ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
        bool on = casts || !hidden;
        if (drawn.enabled != on) drawn.enabled = on;
        if (drawn.shadowCastingMode != mode) drawn.shadowCastingMode = mode;
    }

    public static bool Within(PictureEnds seen, Vector3 eye, float reach)
    {
        if (Islands.Instance == null) return false;
        foreach (var island in Islands.Instance.Raised)
            if (island.shown && island.Of<Made>().hills?.near is { } ground && seen.All(ground, eye - island.Centre, reach)) return true;
        return false;
    }

    public override IEnumerable<Mesh> DrawnApart(RaisedIsland island) => island.Of<Made>().Shapes;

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
