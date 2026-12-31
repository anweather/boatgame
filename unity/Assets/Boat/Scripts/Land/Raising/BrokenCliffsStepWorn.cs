// The worn edges of a broken cliff's finest skin (711) in Unity: its corners carry the planes of the faces beyond the sharp edges near them (CliffEdges), and it wears the rock's material with the worn word in place of the plain one; every farther skin, and at low detail this one too, wears the rock's own, in which none of it is compiled.
using UnityEngine;
using UnityEngine.Rendering;

public sealed partial class BrokenCliffsStep
{
    const string WornMassesKeyword = "_ROCK_MASSES_WORN", WornGorgeAndMassesKeyword = "_ROCK_GMASSES_WORN";
    const float WholeShare = 0.6f;

    static readonly int EdgedId = Shader.PropertyToID("_RockEdged");

    static readonly VertexAttributeDescriptor[] WornLayout =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Tangent, VertexAttributeFormat.SNorm16, 4),
        new(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
        new(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4),
        new(VertexAttribute.TexCoord1, VertexAttributeFormat.SNorm16, 4),
        new(VertexAttribute.TexCoord2, VertexAttributeFormat.SNorm16, 4),
        new(VertexAttribute.TexCoord3, VertexAttributeFormat.SNorm16, 4),
    };

    static Material RockLookOf(Made g, CliffKey key) => g.wears && g.wornLook != null && Wears(g.rock, key) ? g.wornLook : g.rockLook;

    static void MakeWorn(Made g)
    {
        g.wears = UnderfootLook.Drawn(Settings.Detail);
        var finest = g.rock.Chunks.At(CliffKey.Finest);
        if (finest.Count == 0 || !Wears(g.rock, finest[0])) return;
        bool gorge = g.rockLook.IsKeywordEnabled(GorgeAndMassesKeyword);
        float till = g.rock.Chunks.Within(finest[0]);
        g.wornLook = new Material(g.rockLook) { hideFlags = HideFlags.DontSave };
        g.wornLook.DisableKeyword(gorge ? GorgeAndMassesKeyword : MassesKeyword);
        g.wornLook.EnableKeyword(gorge ? WornGorgeAndMassesKeyword : WornMassesKeyword);
        g.wornLook.SetVector(EdgedId, new Vector4(till, till * WholeShare, 0f, 0f));
    }

    static void WearsNow(Made g)
    {
        bool wears = UnderfootLook.Drawn(Settings.Detail);
        if (g.wornLook == null || wears == g.wears) return;
        g.wears = wears;
        foreach (var (key, shown) in g.shown)
            if (shown.rock != null && !shown.fading && Wears(g.rock, key)) shown.rock.sharedMaterial = RockLookOf(g, key);
    }

    static void DropWorn(Made g)
    {
        if (g.wornLook == null) return;
        StandInFades.LetGo(g.wornLook);
        RaisedIsland.Destroy(g.wornLook);
        g.wornLook = null;
    }
}
