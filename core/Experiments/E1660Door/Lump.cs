// Basalt where it has no columns (#1660): the stone cut into blunt lumps with many faces, no two square to each other (the cells round points that stand like a body-centred lattice, shaken), in two sizes; a lump is there or gone whole.
using UnityEngine;

public readonly struct Lump
{
    public readonly int i, j, k;
    public readonly Vector3 middle;

    public Lump(int i, int j, int k, Vector3 middle)
    {
        this.i = i;
        this.j = j;
        this.k = k;
        this.middle = middle;
    }

    public bool Same(in Lump o) => i == o.i && j == o.j && k == o.k;

    public float Own(int what) => RockColumns.Low(RockColumns.Hash(i * 7 + what, j, k + 5000));

    public static Lump At(Vector3 p, float wide)
    {
        const float Shaken = 0.42f;
        var q = new Vector3(0.8f * p.x + 0.36f * p.y - 0.48f * p.z, 0.8f * p.y + 0.6f * p.z, 0.6f * p.x - 0.48f * p.y + 0.64f * p.z) / wide;
        float best = 99f;
        int bi = 0, bj = 0, bk = 0;
        Vector3 at = default;
        for (int half = 0; half < 2; half++)
        {
            float off = 0.5f * half;
            int x = Mathf.FloorToInt(q.x - off), y = Mathf.FloorToInt(q.y - off), z = Mathf.FloorToInt(q.z - off);
            for (int c = 0; c < 8; c++)
            {
                int i = x + (c & 1), j = y + (c >> 1 & 1), k = z + (c >> 2);
                uint h = RockColumns.Hash(2 * i + half, 2 * j + half, 2 * k + half + 700);
                var m = new Vector3(i + off + Shaken * (RockColumns.Low(h) - 0.5f), j + off + Shaken * (RockColumns.High(h) - 0.5f), k + off + Shaken * ((h >> 24) / 256f - 0.5f));
                float d = (m - q).sqrMagnitude;
                if (d >= best) continue;
                best = d;
                (bi, bj, bk, at) = (2 * i + half, 2 * j + half, 2 * k + half, m);
            }
        }
        at *= wide;
        return new Lump(bi, bj, bk, new Vector3(0.8f * at.x + 0.6f * at.z, 0.36f * at.x + 0.8f * at.y - 0.48f * at.z, -0.48f * at.x + 0.6f * at.y + 0.64f * at.z));
    }
}
