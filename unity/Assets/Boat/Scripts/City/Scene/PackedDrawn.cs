using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// A packed mesh of the building kit (KitPacked) handed to Unity: one object, one mesh with a part a paint, its corners and indices copied as they are and nothing worked out here but the materials, each made the first time a look is met; the looks' shade and depth are one part more over the same corners (ShadeTogether, 691).
public static class PackedDrawn
{
    const MeshUpdateFlags Quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;

    static readonly VertexAttributeDescriptor[] Plain = { new(VertexAttribute.Position), new(VertexAttribute.Normal) };
    static readonly VertexAttributeDescriptor[] Placed = { new(VertexAttribute.Position), new(VertexAttribute.Normal), new(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2) };

    static Bounds Between(Vector3 least, Vector3 most) => new((least + most) * 0.5f, most - least);

    public static MeshRenderer Raise(Transform root, PackedMesh p, System.Func<string, Material> given = null)
    {
        var go = new GameObject(p.name);
        go.transform.SetParent(root, false);
        var looks = new List<Material>(System.Array.ConvertAll(p.parts, part => Painted(part.paint, given)));
        var runs = ShadeTogether.Runs(looks, k => (p.parts[k].from, p.parts[k].count));
        go.AddComponent<MeshFilter>().sharedMesh = Shape(p, runs);
        var drawn = go.AddComponent<MeshRenderer>();
        drawn.renderingLayerMask = p.layers;
        foreach (var run in runs)
        {
            looks.Add(ShadeTogether.AllButColour(looks[run.first], run.sides));
            for (int k = run.first; k < run.first + run.parts; k++) looks[k] = ShadeTogether.ColourAlone(looks[k]);
        }
        if (looks.Count == 1) drawn.sharedMaterial = looks[0];
        else drawn.sharedMaterials = looks.ToArray();
        if (p.burns) KitDrawn.Burning(drawn);
        return drawn;
    }

    static Mesh Shape(PackedMesh p, List<ShadeRuns.Run> runs)
    {
        var mesh = new Mesh { name = p.name };
        mesh.SetVertexBufferParams(p.Corners, p.placed != null ? Placed : Plain);
        if (p.placed != null) mesh.SetVertexBufferData(p.placed, 0, 0, p.placed.Length, 0, Quick);
        else mesh.SetVertexBufferData(p.plain, 0, 0, p.plain.Length, 0, Quick);
        if (p.few != null)
        {
            mesh.SetIndexBufferParams(p.few.Length, IndexFormat.UInt16);
            mesh.SetIndexBufferData(p.few, 0, 0, p.few.Length, Quick);
        }
        else
        {
            mesh.SetIndexBufferParams(p.many.Length, IndexFormat.UInt32);
            mesh.SetIndexBufferData(p.many, 0, 0, p.many.Length, Quick);
        }
        var all = new SubMeshDescriptor[p.parts.Length + runs.Count];
        for (int i = 0; i < p.parts.Length; i++)
        {
            var part = p.parts[i];
            all[i] = new SubMeshDescriptor(part.from, part.count) { firstVertex = 0, vertexCount = p.Corners, bounds = Between(part.least, part.most) };
        }
        for (int i = 0; i < runs.Count; i++)
            all[p.parts.Length + i] = new SubMeshDescriptor(runs[i].from, runs[i].count) { firstVertex = 0, vertexCount = p.Corners, bounds = Between(p.least, p.most) };
        mesh.SetSubMeshes(all, Quick);
        mesh.bounds = Between(p.least, p.most);
        return mesh;
    }

    public static Mesh Solid(PackedSolid s, string name)
    {
        var mesh = new Mesh { name = name, indexFormat = s.at.Length > KitPacked.MostOfFew ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        mesh.SetVertices(s.at);
        mesh.SetIndices(s.triangles, MeshTopology.Triangles, 0, false);
        mesh.bounds = Between(s.least, s.most);
        return mesh;
    }

    static Material Painted(KitPaintAsk ask, System.Func<string, Material> given) => ask.by switch
    {
        PaintedBy.Even => EvenDrawn.Of(ask.look),
        PaintedBy.Grain => KitDrawn.Grained(ask.look, ask.grain),
        PaintedBy.Shared => Tinted(EvenDrawn.Table(ask.look), ask.looks, look => EvenDrawn.Of(KitTogether.DrawnIn(look))),
        PaintedBy.Together => Tinted(KitDrawn.Coloured(ask.key), ask.looks, KitDrawn.Material),
        PaintedBy.Palette => KitDrawn.Paletted(ask.looks),
        PaintedBy.Given => given(ask.look),
        _ => KitDrawn.Material(ask.look),
    };

    static Material Tinted(ColourTable table, List<string> looks, System.Func<string, Material> tinted)
    {
        if (table == null) return null;
        foreach (string look in looks) table.At(KitMesh.Outdoors(look), tinted(look));
        return table.look;
    }
}
