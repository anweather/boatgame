using UnityEngine;

// What a city's dress adds to a building that no recipe of it has (CityDress, #1785): the building's body (the largest box of its block and all that stands on the same foot), a pitched roof of thatch over it with its gables filled, a skirt of thatch round a flat roof one walks on, and windows on the walls the recipe left blind because it was drawn to stand against rock.
public static class CityDressParts
{
    public const float RoofThick = 0.3f, Over = 0.6f, StandsOver = 0.6f, SameFoot = 0.7f, WindowWide = 0.8f, WindowHigh = 1.05f, StoreyHigh = 2.8f, PaneProud = 0.02f;

    static float Foot(Vector3 size) => size.x * size.z;

    public static bool Body(KitRecipe r, out Vector3 lo, out Vector3 hi)
    {
        (lo, hi) = (Vector3.zero, Vector3.zero);
        float most = 0f;
        foreach (var b in r.block)
        {
            if (b.shape != SolidShape.Box) continue;
            b.Bounds(out var a, out var c);
            if (Foot(c - a) <= most) continue;
            (most, lo, hi) = (Foot(c - a), a, c);
        }
        if (most <= 0f) return false;
        foreach (var b in r.block)
        {
            if (b.shape != SolidShape.Box) continue;
            b.Bounds(out var a, out var c);
            if (Foot(c - a) > most * SameFoot) (lo.y, hi.y) = (Mathf.Min(lo.y, a.y), Mathf.Max(hi.y, c.y));
        }
        return true;
    }

    public static bool Wall(KitRecipe r, out Vector3 lo, out Vector3 hi)
    {
        (lo, hi) = (Vector3.one * float.MaxValue, Vector3.one * float.MinValue);
        foreach (var s in r.near)
        {
            if (r.parts[Mathf.Max(0, s.part)] != KitPart.Panel || s.shape != SolidShape.Box || s.size.y < 1.2f || Mathf.Max(s.size.x, s.size.z) < 1f || Mathf.Abs(s.turn.w) < 0.999f) continue;
            s.Bounds(out var a, out var b);
            (lo, hi) = (Vector3.Min(lo, a), Vector3.Max(hi, b));
        }
        return hi.y > lo.y;
    }

    public static float TopIn(KitRecipe r, Vector3 lo, Vector3 hi)
    {
        float top = float.MinValue;
        foreach (var s in r.near)
        {
            if (s.at.x < lo.x || s.at.x > hi.x || s.at.z < lo.z || s.at.z > hi.z) continue;
            s.Bounds(out _, out var c);
            top = Mathf.Max(top, c.y);
        }
        return top;
    }

    public static void Gabled(KitRecipe r, string thatch, string gable, string pole, Vector3 lo, Vector3 hi, float pitch)
    {
        Vector3 size = hi - lo, mid = new((lo.x + hi.x) * 0.5f, hi.y, (lo.z + hi.z) * 0.5f);
        bool alongZ = size.z >= size.x;
        float wide = alongZ ? size.x : size.z, long_ = alongZ ? size.z : size.x, half = wide * 0.5f, rise = half * pitch, a = Mathf.Atan2(rise, half), slope = (half + Over) / Mathf.Cos(a);
        var turn = alongZ ? Quaternion.identity : Quaternion.Euler(0f, 90f, 0f);
        r.Begin(KitPart.Pitch, thatch);
        foreach (int hand in new[] { -1, 1 })
        {
            var tilt = Quaternion.Euler(0f, 0f, -hand * a * Mathf.Rad2Deg);
            Vector3 middle = new Vector3(hand * (half + Over) * 0.5f, rise - (half + Over) * 0.5f * pitch, 0f) + tilt * new Vector3(0f, RoofThick * 0.5f, 0f);
            r.Add(SolidShape.Box, thatch, mid + turn * middle, new Vector3(slope, RoofThick, long_ + Over * 1.4f), turn * tilt);
        }
        r.Add(SolidShape.Box, thatch, mid + turn * new Vector3(0f, rise + RoofThick * 0.9f, 0f), new Vector3(0.62f, 0.24f, long_ + Over * 1.6f), turn);
        r.Begin(KitPart.Wall, gable);
        foreach (int end in new[] { -1, 1 }) r.Add(SolidShape.Prism, gable, mid + turn * new Vector3(0f, rise * 0.5f, end * (long_ * 0.5f - 0.15f)), new Vector3(wide, rise, 0.3f), turn);
        foreach (int hand in new[] { -1, 1 })
            foreach (float at in new[] { 0.35f, 0.75f })
            {
                float x = hand * half * at;
                Vector3 p = new(x, rise - Mathf.Abs(x) * pitch + RoofThick / Mathf.Cos(a), 0f), end = Vector3.forward * (long_ * 0.5f + Over * 0.6f);
                KitParts.Beam(r, pole, mid + turn * (p - end), mid + turn * (p + end), 0.07f);
            }
        Vector3 reach = alongZ ? new Vector3(half + Over * 0.7f, 0f, long_ * 0.5f + Over * 0.5f) : new Vector3(long_ * 0.5f + Over * 0.5f, 0f, half + Over * 0.7f);
        r.Block(SolidShape.Prism, thatch, mid - reach + Vector3.down * 0.2f, mid + reach + Vector3.up * (rise + RoofThick), alongZ ? 0f : 90f);
    }

    public static void Skirt(KitRecipe r, string thatch, Vector3 lo, Vector3 hi, float at, float out_, float drop)
    {
        float a = Mathf.Atan2(drop, out_) * Mathf.Rad2Deg, slope = Mathf.Sqrt(out_ * out_ + drop * drop);
        Vector3 mid = (lo + hi) * 0.5f, size = hi - lo;
        r.Begin(KitPart.Pitch, thatch);
        for (int k = 0; k < 4; k++)
        {
            var turn = Quaternion.Euler(0f, 90f * k, 0f);
            float deep = (k % 2 == 0 ? size.z : size.x) * 0.5f, wide = k % 2 == 0 ? size.x : size.z;
            r.Add(SolidShape.Box, thatch, new Vector3(mid.x, at, mid.z) + turn * new Vector3(0f, -drop * 0.5f, deep + out_ * 0.5f), new Vector3(wide + out_ * (k % 2 == 0 ? 1.5f : 0.7f), 0.2f, slope), turn * Quaternion.Euler(a, 0f, 0f));
        }
        r.Block(SolidShape.Box, thatch, new Vector3(lo.x - out_, at - drop, lo.z - out_), new Vector3(hi.x + out_, at, hi.z + out_));
    }

    public static void Seen(KitRecipe r, Vector3 lo, Vector3 hi, int house, bool back = true)
    {
        float base_ = lo.y > 0.7f || hi.y - lo.y < 2.6f ? lo.y : 0f, sill = hi.y - base_ < 2.6f ? Mathf.Max(0.3f, hi.y - base_ - WindowHigh - 0.35f) : 1.05f;
        int storeys = Mathf.Max(1, Mathf.FloorToInt((hi.y - base_ - 0.4f) / StoreyHigh));
        r.Begin(KitPart.Wall, CityLooks.Opening);
        for (int side = 0; side < (back ? 3 : 2); side++)
        {
            bool alongZ = side < 2;
            float from = alongZ ? lo.z : lo.x, run = (alongZ ? hi.z : hi.x) - from;
            int across = Mathf.Max(1, Mathf.FloorToInt(run / 2.9f));
            for (int k = 0; k < storeys * across; k++)
            {
                int s = k / across, i = k % across, own = house + side * 911 + s * 37 + i * 7;
                float at = from + run * (i + 0.5f) / across + (Seeded.Unit(own, 6122) - 0.5f) * 0.5f, y = base_ + s * StoreyHigh + sill;
                if (k > 0 && Seeded.Unit(own, 6121) < 0.22f || y + WindowHigh > hi.y - 0.3f) continue;
                float face = side switch { 0 => lo.x, 1 => hi.x, _ => hi.z }, in_ = side == 0 ? face - PaneProud : face - 0.01f, out_ = side == 0 ? face + 0.01f : face + PaneProud;
                Vector3 p = alongZ ? new Vector3(in_, y, at - WindowWide * 0.5f) : new Vector3(at - WindowWide * 0.5f, y, in_), q = alongZ ? new Vector3(out_, y + WindowHigh, at + WindowWide * 0.5f) : new Vector3(at + WindowWide * 0.5f, y + WindowHigh, out_);
                r.Box(CityLooks.Opening, p, q);
                r.Window(p - Vector3.one * 0.01f, q + Vector3.one * 0.01f);
            }
        }
    }
}
