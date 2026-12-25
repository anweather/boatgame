using System.Collections.Generic;
using UnityEngine;

// How an iceberg looks (X25, docs/design/spells/iceberg.md): each of its lumps (Iceberg.Lumps) a faceted ring of ice round its place, widest just under the water and drawn in to a cut top, at three levels of detail (Whole within 300 m, Plain to 600 m, Block past that: a box a lump), each piece's lumps in one mesh, in the berg's own frame (its middle at the waterline, the world's axes). Its facets above the sea are white, about one in six blue as its cracks, those under it the pale turquoise of its bulk; from cracksFrom the cracks darken (Cracked). The spur is a slab of the same turquoise under the sea on its side. A lump's collider is the convex hull of its plain ring; a growler a small plain lump. The materials are the building kit's sealed look in the ice's colours, as the charm board's paint is.
public static class IcebergShape
{
    static Material ice, crack, cracked, under;

    public static Material Ice => ice != null ? ice : ice = Paint("Iceberg ice", new Color(0.9f, 0.95f, 1f));

    public static Material Crack => crack != null ? crack : crack = Paint("Iceberg crack", new Color(0.42f, 0.68f, 0.88f));

    public static Material Cracked => cracked != null ? cracked : cracked = Paint("Iceberg cracked", new Color(0.12f, 0.3f, 0.5f));

    public static Material Under => under != null ? under : under = Paint("Iceberg under the sea", new Color(0.32f, 0.78f, 0.76f));

    static Material Paint(string name, Color c)
    {
        var kit = BuildingKit.Of(KitLook.Sealed);
        var m = kit != null ? new Material(kit) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.name = name;
        m.hideFlags = HideFlags.DontSave;
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", null);
        if (m.HasProperty("_BumpMap")) m.SetTexture("_BumpMap", null);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.55f);
        return m;
    }

    public static Material[] Materials(bool cracking) => new[] { Ice, cracking ? Cracked : Crack, Under };

    public static Mesh Piece(Iceberg b, int piece, IcebergFacets.Level level, bool withSpur)
    {
        var subs = new[] { new List<int>(), new List<int>(), new List<int>() };
        var verts = IcebergFacets.Piece(b, piece, level, withSpur, subs);
        return Made($"Iceberg piece {piece}, {level}", verts, subs);
    }

    static Mesh Made(string name, List<Vector3> verts, List<int>[] subs)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(verts);
        mesh.subMeshCount = subs.Length;
        for (int s = 0; s < subs.Length; s++) mesh.SetTriangles(subs[s], s);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    public static Mesh Hull(Iceberg b, BergLump l)
    {
        var verts = IcebergFacets.HullPoints(b, l);
        var mesh = new Mesh { name = "Iceberg lump hull", hideFlags = HideFlags.DontSave };
        mesh.SetVertices(verts);
        mesh.SetTriangles(IcebergFacets.HullTriangles(verts.Count), 0);
        return mesh;
    }

    public static Mesh SpurHull(Iceberg b)
    {
        var mesh = new Mesh { name = "Iceberg spur hull", hideFlags = HideFlags.DontSave };
        mesh.SetVertices(IcebergFacets.SpurCorners(b));
        mesh.SetTriangles(IcebergFacets.SpurTriangles, 0);
        return mesh;
    }

    public static Mesh Growler(Iceberg b, int seed, float size)
    {
        var subs = new[] { new List<int>(), new List<int>(), new List<int>() };
        var verts = IcebergFacets.Growler(b, seed, size, subs);
        return Made("Growler", verts, subs);
    }
}
