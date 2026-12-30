using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The flames and the smoke of a village's supper fires (#595): the cards of the game's own hearths (HearthFlames) for the few fires near, as high as each burns and as thick as each smokes, in one mesh a layer and the looks the home village's fires are drawn in (Village.HearthLook); a fire that is out or far draws nothing.
public sealed class SupperFlames
{
    sealed class Layer
    {
        public readonly List<Vector3> at = new();
        public readonly List<Color> colours = new();
        public readonly List<Vector4> uvs = new();
        public readonly List<int> triangles = new();
        public Mesh mesh;
        public Material look;
    }

    static readonly Color wood = new(0.16f, 0.1f, 0.06f, 0.42f), steam = new(0.62f, 0.63f, 0.66f, 0.6f), spark = new(1f, 0.62f, 0.24f);
    static readonly HearthFlames.Kind[] kinds = (HearthFlames.Kind[])System.Enum.GetValues(typeof(HearthFlames.Kind));
    static readonly int[] corners = { 0, 2, 1, 1, 2, 3 };
    const float Whole = 0.34f, Smokes = 0.24f;

    readonly Layer[] layers = new Layer[4];
    readonly List<HearthFlames.Card> cards = new();

    public void Begin()
    {
        foreach (var l in layers)
        {
            if (l == null) continue;
            l.at.Clear();
            l.colours.Clear();
            l.uvs.Clear();
            l.triangles.Clear();
        }
    }

    public void Burn(Vector3 bed, in SupperFire fire, double now, int seed, Vector2 wind, Vector3 eye)
    {
        float size = Whole * Mathf.Sqrt(fire.flames);
        foreach (bool flames in new[] { false, true })
        {
            if (flames ? size < 0.03f : fire.smoke < 0.02f) continue;
            HearthFlames.At(cards, bed, flames ? size : Smokes * (1f + fire.hiss), now, seed, wind);
            cards.Sort((a, b) => (b.foot - eye).sqrMagnitude.CompareTo((a.foot - eye).sqrMagnitude));
            foreach (var c in cards)
                if (c.bright > 0f && c.kind == HearthFlames.Kind.Smoke != flames) Lay(c, flames ? 1f : fire.smoke, fire.hiss, eye);
        }
    }

    void Lay(HearthFlames.Card c, float much, float hisses, Vector3 eye)
    {
        var to = layers[(int)c.kind] ??= new Layer { mesh = new Mesh { name = "Supper fire, " + c.kind, hideFlags = HideFlags.DontSave } };
        HearthFlames.Corners(c, eye, out var side, out var up);
        var colour = c.kind == HearthFlames.Kind.Smoke ? Color.Lerp(wood, steam, hisses) : c.kind == HearthFlames.Kind.Spark ? spark : Color.white;
        colour.a = Mathf.Min(0.9f, colour.a * c.bright * (c.kind == HearthFlames.Kind.Smoke ? 1.8f * much : 1f));
        int first = to.at.Count;
        for (int k = 0; k < 4; k++)
        {
            float u = k % 2, v = k / 2;
            to.at.Add(c.foot + side * ((u - 0.5f) * c.wide) + up * (v * c.high));
            to.colours.Add(colour);
            to.uvs.Add(new Vector4(u, v, c.seed, c.age));
        }
        foreach (int i in corners) to.triangles.Add(first + i);
    }

    public int Draw(int layer)
    {
        int drawn = 0;
        foreach (var kind in kinds)
        {
            var l = layers[(int)kind];
            if (l == null) continue;
            l.mesh.Clear();
            if (l.at.Count == 0 || (l.look != null ? l.look : l.look = Village.HearthLook(kind)) == null) continue;
            l.mesh.SetVertices(l.at);
            l.mesh.SetColors(l.colours);
            l.mesh.SetUVs(0, l.uvs);
            l.mesh.SetTriangles(l.triangles, 0);
            Graphics.RenderMesh(new RenderParams(l.look) { layer = layer, worldBounds = l.mesh.bounds, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false }, l.mesh, 0, Matrix4x4.identity);
            drawn++;
        }
        return drawn;
    }

    public void Dispose()
    {
        foreach (var l in layers)
        {
            if (l == null) continue;
            Object.Destroy(l.mesh);
            if (l.look != null) Object.Destroy(l.look);
        }
    }
}
