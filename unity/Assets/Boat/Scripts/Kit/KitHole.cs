using System.Collections.Generic;
using UnityEngine;

// A dark opening of a building's recipe as a carpenter meets it (#1785): the box that stands for it, where its wall's outer face lies and which way is out, whether feet go through it, whether it is a loft's wide mouth, or only a recess in something solid (a niche, a nest hole); and the boxes laid by its own measure, along it, up from its sill and out from the wall's face. What closes it, its city's dress says (ChalkCityDress, CityDress).
public readonly struct KitHole
{
    public const float LoftWide = 1.15f, LoftOver = 1.7f, DoorLeast = 0.8f, FootTo = 0.12f, RecessLeast = 0.55f, StepOver = 0.75f;

    public readonly int solid;
    public readonly Vector3 lo, hi, along, outward;
    public readonly float face, wide, high;
    public readonly bool door, loft, faced;

    KitHole(int solid, Vector3 lo, Vector3 hi, Vector3 along, Vector3 outward, float face, bool faced, bool door)
    {
        (this.solid, this.lo, this.hi, this.along, this.outward, this.face, this.faced, this.door) = (solid, lo, hi, along, outward, face, faced, door);
        wide = Mathf.Abs(Vector3.Dot(hi - lo, along));
        high = hi.y - lo.y;
        loft = !door && wide > LoftWide && lo.y > LoftOver;
    }

    public bool Recess => !door && (high < RecessLeast && wide < RecessLeast || !faced && high < 1f);

    public float From => Vector3.Dot(lo, along);

    public float Front => Vector3.Dot(outward, outward.x + outward.z > 0f ? hi : lo) - face;

    public Vector3 At(float a, float y, float over) => along * (From + a) + Vector3.up * (lo.y + y) + outward * (face + over);

    public static KitHole? Of(KitRecipe r, int i, bool floors = false)
    {
        r.near[i].Bounds(out var lo, out var hi);
        var size = hi - lo;
        bool alongX = size.x >= size.z;
        Vector3 along = alongX ? Vector3.right : Vector3.forward, across = alongX ? Vector3.forward : Vector3.right, middle = (lo + hi) * 0.5f;
        float thick = 0f, own = Vector3.Dot(middle, across);
        for (int k = 0; k < r.near.Count; k++)
        {
            var s = r.near[k];
            if (s.shape != SolidShape.Box || Mathf.Abs(Vector3.Dot(s.at, across) - own) > 0.01f || Mathf.Abs(Vector3.Dot(s.size, across)) is var t && t is < 0.12f or > 0.8f) continue;
            if (Mathf.Abs(Vector3.Dot(s.at - middle, along)) < Vector3.Dot(s.size + size, along) * 0.5f + 0.05f) thick = Mathf.Max(thick, t);
        }
        bool Inside(Vector3 p) => r.block.Exists(b =>
        {
            b.Bounds(out var a, out var c);
            return b.shape == SolidShape.Box && p.x > a.x && p.x < c.x && p.z > a.z && p.z < c.z;
        });
        float beyond = thick * 0.5f + 0.35f;
        bool before = Inside(middle - across * beyond), behind = Inside(middle + across * beyond);
        var outward = before && !behind ? across : -across;
        if (floors && before == behind) outward = own > Vector3.Dot(new Vector3(r.frontage, 0f, r.depth) * 0.5f, across) ? across : -across;
        bool door = lo.y < FootTo && size.y > DoorLeast || r.doors.Exists(d => Mathf.Abs(d.at.x - middle.x) < 0.4f && Mathf.Abs(d.at.y - lo.y) < 0.3f && size.y > DoorLeast);
        if (floors) door |= size.y > 1.4f && lo.y < StepOver || size.y > 1.7f;
        return new KitHole(i, lo, hi, along, outward, Vector3.Dot(middle, outward) + thick * 0.5f, thick > 0f && (floors || before != behind), door);
    }

    public void Box(KitRecipe r, string look, float a0, float a1, float y0, float y1, float in_, float out_)
    {
        Vector3 p = At(a0, y0, in_), q = At(a1, y1, out_);
        r.Box(look, Vector3.Min(p, q), Vector3.Max(p, q));
    }

    public void Filled(KitRecipe r, string look, float from)
    {
        var s = r.near[solid];
        Vector3 at = lo + Vector3.up * from;
        r.near[solid] = new KitSolid(s.shape, look, s.part, (at + hi) * 0.5f, hi - at, s.turn, s.tris, s.course, s.bone);
        r.PlainBox(look, at, hi);
    }

    public void Leaved(KitRecipe r, string look, float from, int leaves)
    {
        Filled(r, look, from);
        if (leaves == 1) return;
        var s = r.near[solid];
        float each = wide / leaves;
        for (int i = 0; i < leaves; i++)
        {
            Vector3 at = s.at + along * (each * (i + 0.5f) - wide * 0.5f), size = s.size - along * (wide - each);
            if (i == 0) r.near[solid] = new KitSolid(s.shape, look, s.part, at, size, s.turn, s.tris, s.course, s.bone);
            else r.Box(look, at - size * 0.5f, at + size * 0.5f);
        }
    }

    public bool Free(List<KitHole> all, float a0, float a1, float clear = 0.05f)
    {
        foreach (var o in all)
        {
            if (o.solid == solid || Mathf.Abs(o.face - face) > 0.3f || Mathf.Abs(Vector3.Dot(o.outward, outward)) < 0.5f) continue;
            float from = o.From - From - 0.12f - clear, to = from + o.wide + 0.24f + clear * 2f;
            if (a0 < to && a1 > from && o.lo.y - 0.12f < hi.y && o.hi.y + 0.2f > lo.y) return false;
        }
        return true;
    }
}
