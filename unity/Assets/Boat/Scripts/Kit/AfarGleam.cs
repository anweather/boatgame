using System.Collections.Generic;
using UnityEngine;

// The light a building is judged in (AfarLight) looked up and not worked out (#477): what every sun and the sky throw back from a facing, kept for facings a degree or two apart, and the gleam of a whole building's stuff toward one way it is looked at from (Toward), so that a whole city's houses are painted in the time some tens took.
public sealed class AfarGleam
{
    const int Fine = 24, Coarse = 8;

    static readonly Vector3[] lit = Sunned(), sky = Sky();
    static readonly List<(Vector3 toward, AfarGleam gleam)> known = new();

    readonly Vector3[] sunned = new Vector3[6 * Coarse * Coarse * AfarLight.Suns], shaded = new Vector3[6 * Coarse * Coarse];

    AfarGleam(Vector3 toward)
    {
        for (int cell = 0; cell < shaded.Length; cell++)
        {
            var n = Way(cell, Coarse);
            shaded[cell] = AfarLight.Gloss(0, n, toward, AfarTold.WholeSmooth, false);
            for (int sun = 0; sun < AfarLight.Suns; sun++) sunned[cell * AfarLight.Suns + sun] = AfarLight.Gloss(sun, n, toward, AfarTold.WholeSmooth, true);
        }
    }

    public static AfarGleam Toward(Vector3 toward)
    {
        lock (known)
        {
            foreach (var k in known)
                if (k.toward == toward) return k.gleam;
            var g = new AfarGleam(toward);
            known.Add((toward, g));
            return g;
        }
    }

    static Vector3[] Sky()
    {
        var all = new Vector3[6 * Fine * Fine];
        for (int cell = 0; cell < all.Length; cell++) all[cell] = AfarLight.Sky(Way(cell, Fine)) * AfarLight.Matt;
        return all;
    }

    static Vector3[] Sunned()
    {
        var all = new Vector3[6 * Fine * Fine * AfarLight.Suns];
        for (int cell = 0; cell < 6 * Fine * Fine; cell++)
            for (int sun = 0; sun < AfarLight.Suns; sun++) all[cell * AfarLight.Suns + sun] = AfarLight.Light(sun, Way(cell, Fine));
        return all;
    }

    static int Cell(Vector3 n, int fine)
    {
        float x = Mathf.Abs(n.x), y = Mathf.Abs(n.y), z = Mathf.Abs(n.z);
        int c = x >= y && x >= z ? 0 : y >= z ? 1 : 2;
        float most = Mathf.Max(1e-6f, Mathf.Max(x, Mathf.Max(y, z)));
        int On(float v) => Mathf.Clamp((int)((v / most + 1f) * 0.5f * fine), 0, fine - 1);
        return (((n[c] < 0f ? 1 : 0) + c * 2) * fine + On(n[(c + 1) % 3])) * fine + On(n[(c + 2) % 3]);
    }

    static Vector3 Way(int cell, int fine)
    {
        int side = cell / (fine * fine), c = side / 2;
        var n = Vector3.zero;
        n[c] = side % 2 == 1 ? -1f : 1f;
        n[(c + 1) % 3] = (cell / fine % fine + 0.5f) / fine * 2f - 1f;
        n[(c + 2) % 3] = (cell % fine + 0.5f) / fine * 2f - 1f;
        return n.normalized;
    }

    public static int Cell(Vector3 n) => Cell(n, Fine) * AfarLight.Suns;

    public static Vector3 Thrown(int cell, int sun) => lit[cell + sun];

    public int GleamCell(Vector3 n) => Cell(n, Coarse) * AfarLight.Suns;

    public Vector3 Gleam(int cell, int sun) => sunned[cell + sun];

    public void Add(Vector3[] thrown, Vector3 colour, Vector3 facing, float shade, float counts)
    {
        int fine = Cell(facing, Fine), coarse = Cell(facing, Coarse) * AfarLight.Suns;
        colour *= counts;
        if (shade > 0f)
        {
            var back = (AfarLight.Times(colour, sky[fine]) + shaded[coarse / AfarLight.Suns] * counts) * shade;
            for (int sun = 0; sun < thrown.Length; sun++) thrown[sun] += back;
            return;
        }
        fine *= AfarLight.Suns;
        for (int sun = 0; sun < thrown.Length; sun++)
        {
            Vector3 l = lit[fine + sun], g = sunned[coarse + sun], t = thrown[sun];
            thrown[sun] = new Vector3(t.x + colour.x * l.x + g.x * counts, t.y + colour.y * l.y + g.y * counts, t.z + colour.z * l.z + g.z * counts);
        }
    }
}
