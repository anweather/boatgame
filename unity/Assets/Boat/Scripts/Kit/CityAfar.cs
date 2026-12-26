using UnityEngine;

// A great city's building past its near line (#1766): plain, its own large parts, the round ones as slim as they look, each face toned by what the whole building shows there (a doorway dark, a round rib as pale as it is); and as a block, the simplest house of its outline (AfarHouse), or its box where its recipe says no block, as a stretch of wall whose neighbours must meet it, toned the same way. Both lie in one skin of tones (KitAfar.Look), so a tile's level is one draw.
public static class CityAfar
{
    const int CheapTo = 12;

    static AfarShape Block(KitRecipe r, AfarWhole whole)
    {
        if (r.block.Count == 0)
        {
            var box = new AfarShape();
            box.Upright(whole.lo, whole.hi);
            return box;
        }
        int now = 0;
        foreach (var s in r.block) now += s.tris;
        return AfarHouse.Fitted(whole, now <= CheapTo);
    }

    public static void Seen(KitRecipe r, KitMesh plain, KitMesh block, Vector3 corner, Quaternion turn, bool mirrored)
    {
        var open = new KitMesh { leavesApart = true };
        open.Add(r, Vector3.zero, Quaternion.identity);
        var whole = new AfarWhole(open);
        var parts = new KitMesh { plain = true, plainBones = true, leavesWithin = true, leavesApart = true, slim = true };
        parts.Add(r, Vector3.zero, Quaternion.identity);
        Lay(plain, KitAfar.Toned(whole, AfarShape.Of(parts)));
        Lay(block, KitAfar.Toned(whole, Block(r, whole), true));

        void Lay(KitMesh into, KitMesh.Skin skin)
        {
            Vector3 Point(Vector3 p) => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
            Vector3 Way(Vector3 n) => turn * (mirrored ? new Vector3(-n.x, n.y, n.z) : n);
            into.Of(KitAfar.Look).Lay(skin, Point, Way, mirrored);
        }
    }
}
