using UnityEngine;

// The hand that makes a household thing's parts (C146): boxes, slabs, rods, laths, balls, drums, hoops and staves, each a little out of true by `Seeded` (never at load: the same kind and variation is the same thing everywhere), and a mend or a toy's paint marked as such.
public sealed class ThingBuild
{
    public readonly ThingRecipe recipe;
    readonly int seed;
    bool mending;
    int dye = -1;

    public ThingBuild(ThingRecipe recipe)
    {
        this.recipe = recipe;
        seed = 7300 + (int)recipe.kind * 16 + recipe.variation * 2 + (recipe.wall ? 1 : 0);
    }

    public bool Wall => recipe.wall;

    public static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    float Jitter(int k, float amount) => (Seeded.Unit(seed, recipe.parts.Count, k) * 2f - 1f) * amount;

    Quaternion Rough(float most) => Quaternion.Euler(Jitter(0, most), Jitter(1, most * 1.5f), Jitter(2, most));

    Vector3 Nudge() => V(Jitter(3, 0.004f), 0f, Jitter(4, 0.004f));

    void Add(string name, ThingShape shape, ThingStuff stuff, Vector3 at, Vector3 size, Quaternion turn) =>
        recipe.parts.Add(new ThingPart(name, shape, stuff, at, size, turn, mending, dye));

    public ThingBuild Box(string name, ThingStuff stuff, Vector3 lo, Vector3 hi, float rough = 1f)
    {
        Add(name, ThingShape.Box, stuff, (lo + hi) * 0.5f + Nudge(), hi - lo, Rough(rough));
        return this;
    }

    public ThingBuild Slab(string name, ThingStuff stuff, Vector3 at, Vector3 size, Vector3 euler, float rough = 1f)
    {
        Add(name, ThingShape.Box, stuff, at + Nudge(), size, Quaternion.Euler(euler) * Rough(rough));
        return this;
    }

    public ThingBuild Rod(string name, ThingStuff stuff, Vector3 a, Vector3 b, float thick)
    {
        a += Nudge();
        b += Nudge();
        var d = b - a;
        Add(name, ThingShape.Round, stuff, (a + b) * 0.5f, V(thick, d.magnitude, thick), Quaternion.FromToRotation(Vector3.up, d));
        return this;
    }

    public ThingBuild Lath(string name, ThingStuff stuff, Vector3 a, Vector3 b, float wide, float thick, Vector3 face)
    {
        a += Nudge();
        b += Nudge();
        var d = b - a;
        var up = d.normalized;
        var f = face - up * Vector3.Dot(face, up);
        if (f.sqrMagnitude < 1e-6f) f = Vector3.Cross(up, Vector3.right).sqrMagnitude > 1e-6f ? Vector3.Cross(up, Vector3.right) : Vector3.forward;
        Add(name, ThingShape.Box, stuff, (a + b) * 0.5f, V(wide, d.magnitude, thick), Quaternion.LookRotation(f.normalized, up));
        return this;
    }

    public ThingBuild Ball(string name, ThingStuff stuff, Vector3 at, Vector3 size, Vector3 euler = default)
    {
        Add(name, ThingShape.Ball, stuff, at, size, Quaternion.Euler(euler) * Rough(2f));
        return this;
    }

    public ThingBuild Drum(string name, ThingStuff stuff, Vector3 bottom, float wide, float high, float rough = 1f)
    {
        Add(name, ThingShape.Round, stuff, bottom + V(0f, high * 0.5f, 0f) + Nudge(), V(wide, high, wide), Rough(rough));
        return this;
    }

    public ThingBuild Round(string name, ThingStuff stuff, Vector3 at, Vector3 size, Vector3 euler)
    {
        Add(name, ThingShape.Round, stuff, at, size, Quaternion.Euler(euler));
        return this;
    }

    public ThingBuild Hoop(string name, ThingStuff stuff, Vector3 centre, float radius, float thick, Vector3 euler, int pieces = 12, float from = 0f, float to = 360f)
    {
        var turn = Quaternion.Euler(euler);
        for (int k = 0; k < pieces; k++)
        {
            float a0 = (from + (to - from) * k / pieces) * Mathf.Deg2Rad, a1 = (from + (to - from) * (k + 1) / pieces) * Mathf.Deg2Rad;
            var p0 = centre + turn * V(Mathf.Cos(a0) * radius, 0f, Mathf.Sin(a0) * radius);
            var p1 = centre + turn * V(Mathf.Cos(a1) * radius, 0f, Mathf.Sin(a1) * radius);
            var d = p1 - p0;
            Add(name, ThingShape.Round, stuff, (p0 + p1) * 0.5f, V(thick, d.magnitude + thick * 0.6f, thick), Quaternion.FromToRotation(Vector3.up, d));
        }
        return this;
    }

    public ThingBuild Staves(string name, ThingStuff stuff, Vector3 bottom, float foot, float belly, float head, float high, int count, float thick, int missing = -1, int sprung = -1)
    {
        float wide = 2f * Mathf.PI * belly / count * 0.96f;
        for (int k = 0; k < count; k++)
        {
            if (k == missing) continue;
            float a = (k + 0.5f) * Mathf.PI * 2f / count;
            var out_ = V(Mathf.Cos(a), 0f, Mathf.Sin(a));
            float spring = k == sprung ? 0.035f : 0f;
            var p0 = bottom + out_ * foot;
            var p1 = bottom + out_ * (belly + spring) + V(0f, high * 0.5f, 0f);
            var p2 = bottom + out_ * (head + spring * 1.6f) + V(0f, high + (k == sprung ? 0.02f : 0f), 0f);
            Lath(name, stuff, p0, p1, wide * foot / belly, thick, out_);
            Lath(name, stuff, p1, p2, wide * head / belly, thick, out_);
        }
        return this;
    }

    public ThingBuild Mend(System.Action<ThingBuild> make)
    {
        mending = true;
        make(this);
        mending = false;
        return this;
    }

    public ThingBuild Paint(int colour, System.Action<ThingBuild> make)
    {
        int was = dye;
        dye = colour;
        make(this);
        dye = was;
        return this;
    }

    public ThingBuild Laid(Vector3 at, Vector3 euler, System.Action<ThingBuild> make)
    {
        int start = recipe.parts.Count;
        make(this);
        var turn = Quaternion.Euler(euler);
        float lowest = float.MaxValue;
        for (int i = start; i < recipe.parts.Count; i++)
        {
            var p = recipe.parts[i];
            recipe.parts[i] = new ThingPart(p.name, p.shape, p.stuff, turn * p.at, p.size, turn * p.turn, p.mend, p.dye);
            foreach (var corner in ThingMesh.Corners(recipe.parts[i])) lowest = Mathf.Min(lowest, corner.y);
        }
        for (int i = start; i < recipe.parts.Count; i++)
        {
            var p = recipe.parts[i];
            recipe.parts[i] = new ThingPart(p.name, p.shape, p.stuff, p.at + at - V(0f, lowest, 0f), p.size, p.turn, p.mend, p.dye);
        }
        return this;
    }

    public ThingBuild Legs(string name, ThingStuff stuff, float x, float z, float top, float thick, float splay, float shortBy = 0f)
    {
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz += 2)
            {
                float short_ = sx > 0 && sz < 0 ? shortBy : 0f;
                var foot = V(sx * (x + splay), short_, sz * (z + splay * 0.6f));
                Rod(name, stuff, foot, V(sx * x, top, sz * z), thick);
            }
        return this;
    }
}
