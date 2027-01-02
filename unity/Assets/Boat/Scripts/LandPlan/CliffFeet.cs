// Nobody is left inside rock when a chunk of broken cliff changes its fineness under them (#1660): from the new skin's own triangles, where feet that stood on the old skin stand now. The first face straight over the feet says it: one looking up is a top the feet are under, so they are lifted onto it, and on again until there is air over them for a head; one looking down is a roof. When a block's own piece takes the place of what was stood on before the stones fell (CliffsLater.TakeFirst), only whoever that change has buried is moved (Buried). Where that would lift them far, a clear place a step or two beside them is taken instead. Finer rock can lie metres off the coarser on a steep lip: how far a change would move somebody who stands there is told beforehand (Moves), and it waits for them to walk on (BrokenCliffsStep).
using System.Collections.Generic;
using UnityEngine;

public static class CliffFeet
{
    public const float Over = 0.03f, Head = 1.75f, Hop = 1.2f, Ring = 0.6f, FreedWithin = 3f;
    const int Rings = 5, Ways = 8;

    public static Vector3 Freed(IReadOnlyList<CliffSolid> skins, Vector3 feet)
    {
        var best = Lifted(skins, feet);
        float least = best.y - feet.y;
        if (least <= Hop) return best;
        for (int r = 1; r <= Rings; r++)
            for (int w = 0; w < Ways; w++)
            {
                float a = w * Mathf.PI * 2f / Ways;
                var at = Lifted(skins, feet + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (Ring * r));
                float far = Ring * r + at.y - feet.y;
                if (far >= least) continue;
                least = far;
                best = at;
            }
        return best;
    }

    public const float MovesMost = 0.6f;
    const float Stands = 0.3f;

    public static float Moves(IReadOnlyList<CliffSolid> before, IReadOnlyList<CliffSolid> now, Vector3 feet)
    {
        if (Under(before, feet + Vector3.up * Stands) is not { } stood || feet.y - stood > Stands) return 0f;
        var freed = Freed(now, feet);
        if (Under(now, freed + Vector3.up * Stands) is not { } then) return float.MaxValue;
        return (new Vector3(freed.x, then, freed.z) - new Vector3(feet.x, stood, feet.z)).magnitude;
    }

    static float? Under(IReadOnlyList<CliffSolid> skins, Vector3 from)
    {
        float? ground = null;
        foreach (var skin in skins)
        {
            if (from.x < skin.lo.x || from.z < skin.lo.z || from.x > skin.hi.x || from.z > skin.hi.z || from.y < skin.lo.y) continue;
            for (int t = 0; t < skin.tris.Length; t += 3)
                if (Crossed(skin, t, from, out float y, out bool top) && top && y <= from.y && !(ground >= y)) ground = y;
        }
        return ground;
    }

    const float Felt = 0.01f;

    public static Vector3? Buried(IReadOnlyList<CliffSolid> before, IReadOnlyList<CliffSolid> now, Vector3 feet)
    {
        var freed = Freed(now, feet);
        return (freed - feet).magnitude > (Freed(before, feet) - feet).magnitude + Felt ? freed : null;
    }

    static Vector3 Lifted(IReadOnlyList<CliffSolid> skins, Vector3 at)
    {
        for (int go = 0; go < 64; go++)
        {
            if (!FirstOver(skins, at + Vector3.up * 0.001f, out float up, out bool top) || !top && up - at.y >= Head) return at;
            at.y = up + Over;
        }
        return at;
    }

    static bool FirstOver(IReadOnlyList<CliffSolid> skins, Vector3 from, out float up, out bool top)
    {
        up = float.MaxValue;
        top = false;
        foreach (var skin in skins)
        {
            if (from.x < skin.lo.x || from.z < skin.lo.z || from.x > skin.hi.x || from.z > skin.hi.z || from.y > skin.hi.y) continue;
            for (int t = 0; t < skin.tris.Length; t += 3)
            {
                if (!Crossed(skin, t, from, out float y, out bool faces) || y <= from.y || y >= up) continue;
                up = y;
                top = faces;
            }
        }
        return up < float.MaxValue;
    }

    static bool Crossed(CliffSolid skin, int t, Vector3 at, out float y, out bool top)
    {
        Vector3 a = skin.at[skin.tris[t]], b = skin.at[skin.tris[t + 1]], c = skin.at[skin.tris[t + 2]];
        float ux = b.x - a.x, uz = b.z - a.z, vx = c.x - a.x, vz = c.z - a.z, det = uz * vx - ux * vz;
        (y, top) = (0f, det > 0f);
        if (Mathf.Abs(det) < 1e-7f) return false;
        float px = at.x - a.x, pz = at.z - a.z, u = (pz * vx - px * vz) / det, v = (uz * px - ux * pz) / det;
        y = a.y + (b.y - a.y) * u + (c.y - a.y) * v;
        return u >= 0f && v >= 0f && u + v <= 1f;
    }
}
