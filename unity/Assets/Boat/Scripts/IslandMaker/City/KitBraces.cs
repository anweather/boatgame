using System.Collections.Generic;
using UnityEngine;

// What hangs in the air in a building's recipe is held (#1785): a sign, a rack's pole or a string of goods that touches nothing which stands on the ground is given one short arm, in its own first look, to the nearest part that does stand, or a foot to the ground where that is nearer; nothing is moved. A thing farther than Longest from everything is left as it is, for a test to name.
public static class KitBraces
{
    public const float Touches = 0.06f, Longest = 2.6f, Thick = 0.06f, TurnedWorse = 0.4f;

    const int Held = 1;

    readonly struct Part
    {
        public readonly string look;
        public readonly Vector3 lo, hi;
        public readonly bool square;

        public Part(KitSolid s)
        {
            look = s.look;
            square = s.shape == SolidShape.Round || s.shape == SolidShape.Box && Mathf.Abs(s.turn.w) > 0.999f;
            s.Bounds(out lo, out hi);
        }

        public bool Meets(in Part b) => lo.x <= b.hi.x + Touches && b.lo.x <= hi.x + Touches && lo.y <= b.hi.y + Touches && b.lo.y <= hi.y + Touches && lo.z <= b.hi.z + Touches && b.lo.z <= hi.z + Touches;
    }

    static List<Part> PartsOf(KitRecipe r) => r.near.ConvertAll(s => new Part(s));

    static void Spread(List<Part> all, int[] group, int from, int as_)
    {
        var next = new Stack<int>();
        group[from] = as_;
        next.Push(from);
        while (next.Count > 0)
        {
            var a = all[next.Pop()];
            for (int j = 0; j < all.Count; j++)
            {
                if (group[j] == as_ || group[j] == Held || !a.Meets(all[j])) continue;
                group[j] = as_;
                next.Push(j);
            }
        }
    }

    static int[] Grouped(List<Part> all, out int groups)
    {
        var group = new int[all.Count];
        for (int i = 0; i < all.Count; i++)
            if (group[i] == 0 && all[i].lo.y <= OnTheGround) Spread(all, group, i, Held);
        groups = 1;
        for (int i = 0; i < all.Count; i++)
            if (group[i] == 0) Spread(all, group, i, ++groups);
        return group;
    }

    public const float OnTheGround = 0.05f;

    public static int InTheAir(KitRecipe r)
    {
        Grouped(PartsOf(r), out int groups);
        return groups - 1;
    }

    static (float a, float b) Nearest(float alo, float ahi, float blo, float bhi)
    {
        if (ahi < blo) return (ahi, blo);
        if (bhi < alo) return (alo, bhi);
        float mid = (Mathf.Max(alo, blo) + Mathf.Min(ahi, bhi)) * 0.5f;
        return (mid, mid);
    }

    readonly struct Arm
    {
        public readonly float worth;
        public readonly int loose;
        public readonly string look;
        public readonly Vector3 from, to;

        public Arm(float worth, int loose, string look, Vector3 from, Vector3 to)
        {
            this.worth = worth;
            this.loose = loose;
            this.look = look;
            this.from = from;
            this.to = to;
        }
    }

    static Arm ToTheGround(in Part a, int loose)
    {
        var from = new Vector3((a.lo.x + a.hi.x) * 0.5f, a.lo.y + Thick * 0.5f, (a.lo.z + a.hi.z) * 0.5f);
        return new Arm(a.lo.y > Longest ? float.MaxValue : a.lo.y, loose, a.look, from, new Vector3(from.x, 0f, from.z));
    }

    static Arm To(in Part a, in Part b, int loose)
    {
        var (ax, bx) = Nearest(a.lo.x, a.hi.x, b.lo.x, b.hi.x);
        var (ay, by) = Nearest(a.lo.y, a.hi.y, b.lo.y, b.hi.y);
        var (az, bz) = Nearest(a.lo.z, a.hi.z, b.lo.z, b.hi.z);
        float far = new Vector3(bx - ax, by - ay, bz - az).magnitude;
        return new Arm(far > Longest ? float.MaxValue : far + (b.square ? 0f : TurnedWorse), loose, a.look, new Vector3(ax, ay, az), new Vector3(bx, by, bz));
    }

    static Arm Shortest(List<Part> all, int[] group)
    {
        var best = new Arm(float.MaxValue, 0, null, default, default);
        for (int i = 0; i < all.Count; i++)
        {
            if (group[i] == Held) continue;
            var down = ToTheGround(all[i], group[i]);
            if (down.worth < best.worth) best = down;
            for (int j = 0; j < all.Count; j++)
            {
                if (group[j] != Held) continue;
                var arm = To(all[i], all[j], group[i]);
                if (arm.worth < best.worth) best = arm;
            }
        }
        return best;
    }

    public static int Hold(KitRecipe r)
    {
        var all = PartsOf(r);
        var group = Grouped(all, out int groups);
        int arms = 0;
        for (; groups > 1; groups--)
        {
            var arm = Shortest(all, group);
            if (arm.loose == 0) return arms;
            var way = (arm.to - arm.from).normalized;
            KitParts.Beam(r, arm.look, arm.from - way * Thick, arm.to + (arm.to.y > 0.01f ? way * Thick : Vector3.zero), Thick, false);
            arms++;
            for (int i = 0; i < all.Count; i++)
                if (group[i] == arm.loose) group[i] = Held;
            all.Add(new Part(r.near[r.near.Count - 1]));
            System.Array.Resize(ref group, all.Count);
            group[all.Count - 1] = Held;
        }
        return arms;
    }
}
