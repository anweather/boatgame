// A harder rock pushed up through an island's older one (#1770): within a few rounds the broken cliffs stand in upright columns of one great flow (StoneLayers), and everywhere else they are the older rock as it was. A column is wholly in the knot or wholly out of it, by where its own middle lies, so the two rocks meet along a crack between columns and never on a straight line.
using UnityEngine;

public sealed class RockKnot
{
    public const float Wanders = 5f, WandersWide = 13f, Beside = 2.5f, Inside = 50f;
    const int WanderSalt = 523;

    public static readonly LayerPage Columns = new()
    {
        name = "columns pushed up", rock = "basalt", like = "the Devils Postpile, Svartifoss",
        thick = 90f, uneven = 0f, dip = 0f, dipEast = 1f, dipNorth = 0f, swell = 0f,
        breaks = LayerBreak.Columns, wide = 1.5f, standing = 0.95f, relief = 0.9f, stubs = 0f,
        upright = 0.5f, ledge = 1.2f, climbs = 0f, nose = 3.5f, noseWide = 17f, gully = 6f, gullyWide = 0.2f, worn = 0.8f, notch = 0.8f,
        flows = new LayerFlows(8f, 110f, 110f, 110f, 110f, 110f, 110f, 110f, 110f) { wanders = 0f, wandersWide = 88f, uprightMost = 4.5f, columnsFrom = 7f, fallen = 0.12f, fallenDeep = 2f, green = 0.2f },
    };

    public readonly StoneLayers stone;
    public readonly Vector4[] rounds;
    readonly Vector4 all = new(float.MaxValue, float.MaxValue, float.MinValue, float.MinValue);

    public RockKnot(int seed, params Vector4[] rounds)
    {
        stone = new StoneLayers(Columns, seed, 0f);
        this.rounds = rounds;
        const float over = Wanders + Beside;
        foreach (var r in rounds) all = new Vector4(Mathf.Min(all.x, r.x - r.z - over), Mathf.Min(all.y, r.y - r.w - over), Mathf.Max(all.z, r.x + r.z + over), Mathf.Max(all.w, r.y + r.w + over));
    }

    float Into(float x, float z)
    {
        float most = -99f;
        foreach (var r in rounds)
        {
            float u = (x - r.x) / r.z, v = (z - r.y) / r.w;
            most = Mathf.Max(most, Mathf.Min(r.z, r.w) * (1f - Mathf.Sqrt(u * u + v * v)));
        }
        return most + Wanders * StoneLayers.Noise(x / WandersWide, z / WandersWide, WanderSalt);
    }

    public bool At(float x, float z)
    {
        if (x < all.x || z < all.y || x > all.z || z > all.w) return false;
        float into = Into(x, z);
        if (into > Beside || into < -Beside) return into > 0f;
        var column = stone.JointAt(stone.At(x, Inside, z), x, z);
        return Into(column.x, column.z) > 0f;
    }

    public static byte ToneOf(in LayerJoint column) => (byte)(StoneLayers.Hash(column.i, column.j, WanderSalt) >> 7 & 7);
}
