using System.Collections.Generic;
using UnityEngine;

// A rock at sea as broken stone (-sea-on-the-way): its form (SeaRockForms) parted by the beds and joints of its sea's stone (SeaStones), each block standing a little proud of the form or back from it with a slant of its own and now and then one gone, a soft bed eaten back, and the notch the sea has cut at its level; as RockSkin asks a body of rock, so that every crack is a sharp flat face as in the cliffs.
public sealed class SeaRockBody : IRockBody
{
    const int Salt = 5760;
    const float NotchDeep = 0.14f, NotchPast = 0.15f, HeldFrom = 0.5f, HeldTo = 1.5f, LidDeep = 1.1f, OwnTone = 0.45f, NotchHolds = 0.7f;

    public readonly SeaRockShape shape;
    public readonly SeaStoneKind stone;
    readonly int seed;
    readonly List<float> beds = new();
    readonly List<bool> softs = new();
    readonly Vector3 up, along, across;
    readonly float joint, relief, notch, lid, notchAt = 0.7f, notchHigh = 0.55f;

    public struct Block
    {
        public int bed, i, j;
        public float eaten, tone;
        public Vector3 middle, slant;
        public bool soft;

        public readonly bool Same(in Block o) => bed == o.bed && i == o.i && j == o.j;
    }

    public SeaRockBody(SeaRockForm form, SeaStone stone, int seed)
    {
        shape = SeaRockForms.Of(form, seed);
        this.stone = SeaStones.KindOf(stone);
        this.seed = seed;
        float turn = 6.28f * Seeded.Unit(seed, 1, Salt), dip = this.stone.dip * (form == SeaRockForm.Shelf ? 0.3f : 0.4f + Seeded.Unit(seed, 2, Salt));
        up = new Vector3(Mathf.Sin(turn) * dip, 1f, Mathf.Cos(turn) * dip).normalized;
        float strike = 6.28f * Seeded.Unit(seed, 3, Salt);
        along = Vector3.Cross(up, new Vector3(Mathf.Sin(strike), 0f, Mathf.Cos(strike))).normalized;
        across = Vector3.Cross(along, up);
        joint = shape.joint * this.stone.joint;
        relief = shape.relief * this.stone.relief;
        lid = LidDeep * shape.bed * this.stone.bed;
        if (form == SeaRockForm.Shelf) (notch, notchAt, notchHigh) = (0f, 0.75f, 0.8f);
        else notch = NotchDeep;
        float v = SeaRockForms.Foot - 4f;
        for (int k = 0; v < shape.top + 5f; k++)
        {
            bool soft = k > 0 && !softs[k - 1] && Seeded.Unit(seed, k, Salt + 1) < this.stone.soft;
            beds.Add(v);
            softs.Add(soft);
            v += shape.bed * this.stone.bed * (soft ? 0.35f : 0.6f + 0.9f * Seeded.Unit(seed, k, Salt + 2));
        }
    }

    float Topmost(Vector3 p) => Mathf.Max(0f, lid - Mathf.Max(0f, shape.UnderTheTop(p)));

    public Block In(Vector3 p)
    {
        float v = Vector3.Dot(p, up) - Topmost(p), a = Vector3.Dot(p, along) / joint, b = Vector3.Dot(p, across) / (joint * 1.25f);
        int k = 0;
        for (int most = beds.Count - 1; k < most;)
        {
            int middle = (k + most + 1) / 2;
            if (beds[middle] <= v) k = middle;
            else most = middle - 1;
        }
        int pair = k / 2;
        a += Seeded.Unit(seed, pair, Salt + 3);
        b += Seeded.Unit(seed, pair, Salt + 4);
        int i = Mathf.FloorToInt(a), j = Mathf.FloorToInt(b);
        int own = (k * 71 + i) * 53 + j;
        float U(int n) => Seeded.Unit(seed, own, Salt + 10 + n);
        float stands = U(0);
        var block = new Block { bed = k, i = i, j = j, soft = softs[k], tone = Mathf.Lerp(Seeded.Unit(seed, k, Salt + 5), U(1), OwnTone) };
        block.eaten = softs[k] ? relief * (0.75f + 0.4f * stands) : relief * (stands < 0.13f ? 1.5f : 0.75f * (stands - 0.55f));
        block.slant = new Vector3(U(2) - 0.5f, U(3) - 0.5f, U(4) - 0.5f) * 0.42f;
        float top = k + 1 < beds.Count ? beds[k + 1] : beds[k] + 1f;
        block.middle = up * ((beds[k] + top) * 0.5f) + along * ((i + 0.5f - Seeded.Unit(seed, pair, Salt + 3)) * joint) + across * ((j + 0.5f - Seeded.Unit(seed, pair, Salt + 4)) * joint * 1.25f);
        return block;
    }

    float Over(Vector3 p, in Block b, out Vector3 n)
    {
        float gone = (b.eaten + Vector3.Dot(p - b.middle, b.slant)) * shape.Rough(p), near = 1f - Mathf.Abs(p.y - notchAt) / notchHigh;
        gone *= 1f - NotchHolds * (notch > 0f ? Mathf.Clamp01((HeldTo - p.y) / (HeldTo - HeldFrom)) : Mathf.Max(0f, near));
        if (near <= 0f) return shape.At(p, out n) + Mathf.Min(gone, shape.core);
        return shape.At(p, out n) + Mathf.Min(Mathf.Min(gone, shape.core) + notch * near * near * (3f - 2f * near), shape.core + NotchPast);
    }

    public float Away(Vector3 p) => shape.At(p, out _);

    public bool Solid(Vector3 p) => Over(p, In(p), out _) < 0f && !shape.InACut(p);

    public Vector3 Slope(Vector3 p)
    {
        var b = In(p);
        Over(p, b, out var n);
        float t = (p.y - notchAt) / notchHigh, near = 1f - Mathf.Abs(t);
        if (near > 0f) n.y -= Mathf.Sign(t) * notch * 6f * near * (1f - near) / notchHigh;
        return (n + b.slant).normalized;
    }

    public Vector3 Side(Vector3 rock, Vector3 air, Vector3 at)
    {
        Block inside = In(rock), outside = In(air);
        if (inside.Same(outside) || Over(air, inside, out _) >= 0f) return Slope(rock);
        var n = inside.bed != outside.bed ? up : inside.i != outside.i ? along : across;
        return Vector3.Dot(n, air - rock) >= 0f ? n : -n;
    }

    public bool Near(Vector3 middle, float reach)
    {
        float f = Away(middle), most = reach * 1.3f + relief * 1.6f + notch;
        return f < most && f > -most;
    }

    public void Grid(float step)
    {
    }
}
