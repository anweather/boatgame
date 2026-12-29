using System;
using System.Collections.Generic;
using UnityEngine;

// The bark of a tree with a drawn edge lies on the same sheet as its leaves, so a form for farther off made from the whole tree took its trunk for one more leaf and drew a stump under a floating crown (#1807): here the bark is told from the leaves by the picture it wears, the leaves alone are gathered in heaps (PlantAfar), and the tree keeps the plain form's own trunk and boughs under them.
public static class LeafedWood
{
    const float TopRing = 0.1f;

    static bool Bark(LeafPicture picture) => picture is LeafPicture.PineBark or LeafPicture.JungleBark or LeafPicture.MangleBark or LeafPicture.OakBark or LeafPicture.DryBark or LeafPicture.ForestBark;

    static bool Wears(LeafSheet sheet, Vector2 cut)
    {
        if (cut == Vector2.zero) return false;
        int across = (int)((cut.x - Mathf.Floor(cut.x)) * CutLeaves.Across), down = (int)((cut.y - Mathf.Floor(cut.y)) * CutLeaves.Down);
        return Bark(IslandLeaves.On(sheet)[down * CutLeaves.Across + across]);
    }

    static (ForestShapes.Shape wood, ForestShapes.Shape leaves) Parted(LeafSheet sheet, ForestShapes.Shape s) => (Only(s, v => Wears(sheet, s.cut[v])), Only(s, v => !Wears(sheet, s.cut[v])));

    static bool Tree(ForestShapes.Shape wood, ForestShapes.Shape leaves) => wood.Tris > 0 && leaves.cut.Exists(c => c != Vector2.zero);

    public static ForestShapes.Shape Without(LeafSheet sheet, ForestShapes.Shape whole)
    {
        if (!whole.Cut) return whole;
        var (wood, leaves) = Parted(sheet, whole);
        return Tree(wood, leaves) ? leaves : whole;
    }

    public static ForestShapes.Shape Kept(LeafSheet sheet, ForestShapes.Shape plain, Func<ForestShapes.Shape, ForestShapes.Shape> afar)
    {
        var made = afar(plain);
        if (made == plain || !plain.Cut) return made;
        var (wood, leaves) = Parted(sheet, plain);
        if (!Tree(wood, leaves)) return made;
        Reaching(wood, made);
        Joined(made, wood);
        made.CutLast();
        return made;
    }

    static ForestShapes.Shape Only(ForestShapes.Shape from, Func<int, bool> wanted)
    {
        var made = new ForestShapes.Shape { cutSheet = from.cutSheet };
        var known = new Dictionary<int, int>();
        for (int t = 0; t < from.tris.Count; t += 3)
        {
            if (!wanted(from.tris[t])) continue;
            for (int k = 0; k < 3; k++)
            {
                int v = from.tris[t + k];
                if (!known.TryGetValue(v, out int here))
                {
                    known[v] = here = made.verts.Count;
                    Corner(made, from, v);
                }
                made.tris.Add(here);
            }
        }
        made.CutLast();
        return made;
    }

    static void Corner(ForestShapes.Shape into, ForestShapes.Shape from, int v)
    {
        into.verts.Add(from.verts[v]);
        into.normals.Add(from.normals[v]);
        into.colors.Add(from.colors[v]);
        into.sway.Add(v < from.sway.Count ? from.sway[v] : Vector4.zero);
        if (from.unders.Count > 0) into.unders.Add(from.unders[v]);
        into.cut.Add(from.cut[v]);
        if (v < from.grew.Count) into.grew.Add(from.grew[v]);
    }

    static void Reaching(ForestShapes.Shape wood, ForestShapes.Shape crown)
    {
        if (crown.verts.Count == 0) return;
        float low = float.MaxValue, top = float.MinValue, middle = 0f;
        foreach (var v in wood.verts) (low, top) = (Mathf.Min(low, v.y), Mathf.Max(top, v.y));
        foreach (var v in crown.verts) middle += v.y / crown.verts.Count;
        float lip = top - (top - low) * TopRing;
        if (top >= middle) return;
        for (int i = 0; i < wood.verts.Count; i++)
            if (wood.verts[i].y > lip) wood.verts[i] += Vector3.up * (middle - top);
    }

    static void Joined(ForestShapes.Shape into, ForestShapes.Shape wood)
    {
        int first = into.verts.Count;
        bool unders = into.unders.Count > 0;
        for (int v = 0; v < wood.verts.Count; v++)
        {
            into.verts.Add(wood.verts[v]);
            into.normals.Add(wood.normals[v]);
            into.colors.Add(wood.colors[v]);
            into.sway.Add(wood.sway[v]);
            if (unders) into.unders.Add(wood.unders.Count > 0 ? wood.unders[v] : wood.colors[v]);
            into.cut.Add(wood.cut[v]);
            if (into.grew.Count > 0) into.grew.Add(v < wood.grew.Count ? wood.grew[v] : 0f);
        }
        foreach (int v in wood.tris) into.tris.Add(first + v);
    }
}
