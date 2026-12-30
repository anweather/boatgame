// The turf at the rim of an island's broken cliffs where the rock is in layers (#1660, LayerPage.turfToTheRim): only what lies on the old ground is turf, so it ends at the rim; none at the foot by the sea, none on the brow of a rock with a growth of its own (the geode's crust), and none left in specks. On worn land (BrokenCliffs.shut) what lies flush with the hill's old ground is that ground, however the rock names it, or grey sheets with straight edges lie on the turf beside a cliff.
using System.Collections.Generic;
using UnityEngine;

public static class RimTurf
{
    const float FootMost = 4.5f, LeastTurf = 40f;

    public static void EndAtTheRim(BrokenCliffs of, IReadOnlyList<Vector3> at, IReadOnlyList<int> tris, IList<StoneFace> faces, float slack)
    {
        var low = new bool[at.Count];
        for (int k = 0; k < low.Length; k++) low[k] = at[k].y < of.Drawn(at[k].x, at[k].z) - slack;
        for (int f = 0; f < faces.Count; f++)
        {
            var face = faces[f];
            if (face.side != RockSide.Ground || !low[tris[3 * f]] && !low[tris[3 * f + 1]] && !low[tris[3 * f + 2]]) continue;
            face.side = RockSide.Wall;
            faces[f] = face;
        }
        BareFootAndBrow(of, at, tris, faces);
        DropTheSpecks(of, at, tris, faces, LeastTurf);
    }

    const float OnTheGround = 0.3f, LeastPatch = 5f, Sands = 0.35f, GentleSand = 0.88f;

    public static void LieOnTheOldGround(BrokenCliffs of, IReadOnlyList<Vector3> at, IReadOnlyList<int> tris, IList<StoneFace> faces)
    {
        var on = new bool[at.Count];
        for (int k = 0; k < on.Length; k++) on[k] = Mathf.Abs(at[k].y - of.Drawn(at[k].x, at[k].z)) < OnTheGround && at[k].y > Sands;
        for (int f = 0; f < faces.Count; f++)
        {
            var face = faces[f];
            Vector3 a = at[tris[3 * f]], way = Vector3.Cross(at[tris[3 * f + 1]] - a, at[tris[3 * f + 2]] - a).normalized;
            if (face.side == RockSide.Ground || face.fresh || !on[tris[3 * f]] || !on[tris[3 * f + 1]] || !on[tris[3 * f + 2]] || way.y <= (a.y > FootMost ? CliffPiece.WornTurfFrom : GentleSand)) continue;
            faces[f] = new StoneFace { side = RockSide.Ground };
        }
        DropTheSpecks(of, at, tris, faces, LeastPatch);
    }

    const float FootSwells = 0.7f, Wrinkle = 0.4f;

    public static bool AtTheFoot(BrokenCliffs of, in StoneFace face, Vector3[] at, int[] tris, int f, Vector3 way)
    {
        if (face.side == RockSide.Heap || face.fresh) return false;
        float most = way.y >= CliffPiece.WornTurfFrom ? FootSwells : Wrinkle;
        for (int c = 0; c < 3; c++)
        {
            var p = at[tris[3 * f + c]];
            if (!of.ByAHeap(p.x, p.z) || of.Wall(p.x, p.z) || p.y < Sands || Mathf.Abs(p.y - of.Drawn(p.x, p.z)) > most) return false;
        }
        return true;
    }

    public static bool OnTheLawn(BrokenCliffs of, Vector3 p) => of.ByAHeap(p.x, p.z) && !of.Wall(p.x, p.z) && Mathf.Abs(p.y - of.Drawn(p.x, p.z)) <= FootSwells;

    public static Vector3 LawnSlope(BrokenCliffs of, Vector3 p)
    {
        const float Off = 1.5f;
        return new Vector3(of.Drawn(p.x - Off, p.z) - of.Drawn(p.x + Off, p.z), 2f * Off, of.Drawn(p.x, p.z - Off) - of.Drawn(p.x, p.z + Off)).normalized;
    }

    static void BareFootAndBrow(BrokenCliffs of, IReadOnlyList<Vector3> at, IReadOnlyList<int> tris, IList<StoneFace> faces)
    {
        for (int f = 0; f < faces.Count; f++)
        {
            var face = faces[f];
            var p = (at[tris[3 * f]] + at[tris[3 * f + 1]] + at[tris[3 * f + 2]]) / 3f;
            if (face.side != RockSide.Ground) continue;
            bool foot = !of.feet && p.y <= FootMost && of.Spare(p.x, p.z).Holds(p.y) <= 0.3f;
            if (!foot && !of.OnTheBrow(p.x, p.z)) continue;
            face.side = foot ? RockSide.Heap : RockSide.Wall;
            faces[f] = face;
        }
    }

    static void DropTheSpecks(BrokenCliffs of, IReadOnlyList<Vector3> at, IReadOnlyList<int> tris, IList<StoneFace> faces, float least)
    {
        var up = new int[at.Count];
        for (int k = 0; k < up.Length; k++) up[k] = k;
        int Root(int k)
        {
            while (up[k] != k) k = up[k] = up[up[k]];
            return k;
        }
        for (int f = 0; f < faces.Count; f++)
        {
            if (faces[f].side != RockSide.Ground) continue;
            up[Root(tris[3 * f + 1])] = Root(tris[3 * f]);
            up[Root(tris[3 * f + 2])] = Root(tris[3 * f]);
        }
        var wide = new float[up.Length];
        for (int f = 0; f < faces.Count; f++)
            if (faces[f].side == RockSide.Ground) wide[Root(tris[3 * f])] += 0.5f * Vector3.Cross(at[tris[3 * f + 1]] - at[tris[3 * f]], at[tris[3 * f + 2]] - at[tris[3 * f]]).magnitude;
        var seam = new bool[up.Length];
        var all = new int[tris.Count];
        for (int k = 0; k < all.Length; k++) all[k] = tris[k];
        foreach (var (a, b) in CliffPiece.Open(all).Keys) seam[Root(a)] = seam[Root(b)] = true;
        for (int f = 0; f < faces.Count; f++)
        {
            var face = faces[f];
            if (face.side != RockSide.Ground || wide[Root(tris[3 * f])] >= (seam[Root(tris[3 * f])] ? 0.5f * least : least)) continue;
            face.side = of.feet && of.ByAHeap(at[tris[3 * f]].x, at[tris[3 * f]].z) ? RockSide.Heap : RockSide.Wall;
            faces[f] = face;
        }
    }
}
