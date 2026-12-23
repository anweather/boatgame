using System;
using System.Collections.Generic;
using UnityEngine;

// The parts the bone city's landing quarter is built of, as plan shapes over the building kit's: a hump, the pointed curve two whale ribs make when they lean together and cross; a rib along any run of points, thick at its foot; a pair of ribs on their vertebrae with their tips crossed proud of the ridge; kelp laid over a hump in ragged courses to the ground and tied down with cords weighted by hung bones; an end closed by baleen plates over a rye mat; a door of baleen, rye or bought planks in a frame of ribs; a wall of whole vertebrae, their round ends out; awnings, pots, stools and the rest that several kinds share.
public readonly struct BoneHump
{
    public const float Lean = 0.3f;
    public readonly float half, rise;
    readonly float reach, tall;

    public BoneHump(float half, float rise)
    {
        this.half = half;
        this.rise = rise;
        reach = half * (1f + Lean);
        float c = half * Lean / reach;
        tall = rise / Mathf.Sqrt(1f - c * c);
    }

    public float Top => Mathf.Acos(half * Lean / reach);

    public Vector2 At(float t)
    {
        float a = Top * t;
        return new Vector2(reach * Mathf.Cos(a) - half * Lean, tall * Mathf.Sin(a));
    }

    public float HighAt(float x)
    {
        float c = (Mathf.Abs(x) + half * Lean) / reach;
        return c >= 1f ? 0f : tall * Mathf.Sqrt(1f - c * c);
    }

    public float HalfAt(float y)
    {
        float s = y / tall;
        return s >= 1f ? 0f : Mathf.Max(0f, reach * Mathf.Sqrt(1f - s * s) - half * Lean);
    }

    public BoneHump Grown(float by) => new(half + by, rise + by);
}

public readonly struct BoneGap
{
    public readonly float from, to, high;
    public readonly int side;

    public BoneGap(int side, float from, float to, float high)
    {
        this.side = side;
        this.from = from;
        this.to = to;
        this.high = high;
    }
}

public static class BoneParts
{
    public const string Rib = "bone.rib", Vertebra = "bone.vertebra", Sand = "bone.bonesand", Shingle = "bone.shingle", Baleen = "bone.baleen", Kelp = "bone.kelp", Rye = "bone.rye", SplitFish = "bone.fish", Soot = "bone.soot";
    public const string Dyed = Rye + KitMesh.Fine, OldKelp = Kelp + KitMesh.Worn, NewKelp = Kelp + KitMesh.Fine, OldBone = Vertebra + KitMesh.Worn, OldRib = Rib + KitMesh.Worn, Oiled = Rib + KitMesh.Fine, OldRye = Rye + KitMesh.Worn, OldBaleen = Baleen + KitMesh.Worn;
    public const float Floor = 0.02f, Sunk = 0.18f, DoorWide = 0.92f, DoorHigh = 1.98f, KelpThick = 0.09f, FootHigh = 0.34f;

    public static float U(int seed, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(seed, k, salt);

    public static void Limb(KitRecipe r, string look, Vector3 a, Vector3 b, float from, float to)
    {
        var d = b - a;
        float l = d.magnitude;
        if (l < 1e-3f) return;
        r.near.Add(new KitSolid(SolidShape.Round, look, r.parts.Count - 1, (a + b) * 0.5f, new Vector3(from * 2f, l + Mathf.Min(0.06f, from * 0.35f), from * 2f), Quaternion.FromToRotation(Vector3.up, d / l), 28, Mathf.Clamp(to / from, 0.05f, 1f), KitMesh.Unworn(look) == Rib ? BoneForm.Rib : BoneForm.Fitted));
    }

    public static void Along(KitRecipe r, string look, IReadOnlyList<Vector3> line, float from, float to, KitPart part = KitPart.Arch)
    {
        r.Begin(part, look);
        for (int i = 1; i < line.Count; i++)
            Limb(r, look, line[i - 1], line[i], Mathf.Lerp(from, to, (i - 1f) / (line.Count - 1)), Mathf.Lerp(from, to, i / (line.Count - 1f)));
    }

    public static void Bowed(KitRecipe r, string look, Vector3 a, Vector3 b, Vector3 bow, float from, float to, int steps = 4, KitPart part = KitPart.Post)
    {
        var line = new List<Vector3>();
        for (int i = 0; i <= steps; i++)
        {
            float t = i / (float)steps;
            line.Add(Vector3.Lerp(a, b, t) + bow * (4f * t * (1f - t)));
        }
        Along(r, look, line, from, to, part);
    }

    public static void Cord(KitRecipe r, Vector3 a, Vector3 b, float thick = 0.03f)
    {
        r.Begin(KitPart.Lashing, CityLooks.Rope);
        var d = b - a;
        r.Add(SolidShape.Box, CityLooks.Rope, (a + b) * 0.5f, new Vector3(thick, d.magnitude, thick), Quaternion.FromToRotation(Vector3.up, d.normalized));
    }

    public static void Block(KitRecipe r, KitPart part, string look, Vector3 lo, Vector3 hi)
    {
        r.Begin(part, look);
        var form = r.Bones;
        r.Bones = BoneForm.Plain;
        r.Box(look, lo, hi);
        r.Bones = form;
    }

    public static void Slab(KitRecipe r, string look, Vector3 at, Vector3 size, Quaternion turn, KitPart part = KitPart.Panel)
    {
        r.Begin(part, look);
        r.near.Add(new KitSolid(SolidShape.Box, look, r.parts.Count - 1, at, size, turn, 0, 0f, BoneForm.Plain));
    }

    public static void Drum(KitRecipe r, string look, Vector3 foot, float wide, float high, float turn = 0f, bool whole = false)
    {
        r.Begin(KitPart.Footing, look);
        r.near.Add(new KitSolid(SolidShape.Round, look, r.parts.Count - 1, foot + Vector3.up * (high * 0.5f), new Vector3(wide, high, wide), Quaternion.Euler(0f, turn, 0f), 0, 0f, whole ? BoneForm.Whole : BoneForm.AlongY));
    }

    public static void EndOn(KitRecipe r, string look, Vector3 at, float across, float deep, Quaternion turn)
    {
        r.Begin(KitPart.Footing, look);
        r.near.Add(new KitSolid(SolidShape.Round, look, r.parts.Count - 1, at, new Vector3(across, across, deep), turn, 44, 0f, BoneForm.AlongZ));
    }

    public static void Canal(KitRecipe r, Vector3 at, float across, Quaternion turn)
    {
        var back = turn * Vector3.back;
        var lie = turn * Quaternion.Euler(90f, 0f, 0f);
        r.Begin(KitPart.Footing, OldBone);
        r.Add(SolidShape.Smooth, OldBone, at + back * 0.05f, new Vector3(across * 0.62f, 0.12f, across * 0.62f), lie);
        r.Add(SolidShape.Smooth, Vertebra, at + back * 0.08f, new Vector3(across * 0.46f, 0.12f, across * 0.46f), lie);
        r.Add(SolidShape.Smooth, CityLooks.Opening, at + back * 0.1f + turn * Vector3.up * across * 0.06f, new Vector3(across * 0.15f, 0.12f, across * 0.15f), lie);
    }

    public static List<Vector3> RibLine(float mid, float z, BoneHump h, int side, float foot, float past, float lean = 0f, int steps = 7, float topAt = 1f)
    {
        var line = new List<Vector3>();
        float a0 = 0f;
        while (h.At(a0).y < foot && a0 < 0.4f) a0 += 0.01f;
        for (int i = 0; i <= steps; i++)
        {
            float t = Mathf.Lerp(a0, topAt, i / (float)steps);
            var p = h.At(t);
            line.Add(new Vector3(mid + side * p.x, p.y, z + lean * t));
        }
        if (past <= 0f) return line;
        var last = line[line.Count - 1];
        var way = (last - line[line.Count - 2]).normalized;
        for (int i = 1; i <= 2; i++)
        {
            way = (way + Vector3.up * 0.42f).normalized;
            last += way * (past * 0.5f);
            line.Add(last);
        }
        return line;
    }

    public static void Pair(KitRecipe r, float mid, float z, BoneHump h, float thick, float past, int seed, string look = Rib, string foot = Vertebra, float footHigh = FootHigh, int steps = 7)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            float wide = thick * 3.6f;
            if (footHigh > 0f) Drum(r, foot, new Vector3(mid + side * h.half, -Sunk, z), wide, footHigh + Sunk, 360f * U(seed, side + 3, 7101), true);
            float own = past <= 0f ? 0f : past * (0.75f + 0.5f * U(seed, side + 5, 7103));
            Along(r, look, RibLine(mid, z + side * thick * 0.45f, h, side, footHigh * 0.8f, own, 0f, steps), thick, thick * 0.42f);
        }
    }

    static string KelpOf(int seed, int k, Standing s)
    {
        float u = U(seed, k, 7111), old = s == Standing.Low ? 0.3f : s == Standing.High ? 0.04f : 0.1f;
        return u < old ? OldKelp : u > (s == Standing.Low ? 0.85f : 0.62f) ? NewKelp : Kelp;
    }

    public static void Roof(KitRecipe r, float mid, float z0, float z1, BoneHump under, int seed, Standing standing, float from = 0f, BoneGap? gap = null, bool corded = true, int courses = 0)
    {
        var h = under.Grown(0.1f);
        r.Begin(KitPart.ShingleRoof, Kelp);
        float run = 0f;
        for (int i = 0; i < 12; i++) run += Vector2.Distance(h.At(i / 12f), h.At((i + 1) / 12f));
        int n = courses > 0 ? courses : Mathf.Max(4, Mathf.RoundToInt(run * (1f - from) / 0.72f)), k = 0;
        for (int side = -1; side <= 1; side += 2)
            for (int c = 0; c < n; c++)
            {
                float t0 = Mathf.Lerp(from, 1f, c / (float)n), t1 = Mathf.Lerp(from, 1f, (c + 1f) / n);
                Vector2 a = h.At(t0), b = h.At(t1), d = b - a;
                float length = d.magnitude, turn = Mathf.Atan2(d.y, side * d.x) * Mathf.Rad2Deg;
                bool cut = gap is { } hole && hole.side == side && (a.y + b.y) * 0.5f < hole.high;
                var lit = Quaternion.Euler(0f, 0f, turn);
                var up = lit * Vector3.up * -side;
                void Sheet(float s0, float s1)
                {
                    if (s1 - s0 < 0.05f) return;
                    r.Begin(KitPart.ShingleRoof, Kelp);
                    float over = c == n - 1 ? 0.1f : 0.06f;
                    r.near.Add(new KitSolid(SolidShape.Box, NewKelp, r.parts.Count - 1, new Vector3(mid + side * (a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f - (c == 0 && from <= 0f ? 0.05f : 0f), (s0 + s1) * 0.5f), new Vector3(length + over, KelpThick, s1 - s0), lit, 0));
                }
                if (cut)
                {
                    Sheet(z0, gap.Value.from);
                    Sheet(gap.Value.to, z1);
                }
                else Sheet(z0, z1);
                for (float z = z0 - 0.04f; z < z1; k++)
                {
                    float wide = 0.13f + 0.24f * U(seed, k, 7113), end = Mathf.Min(z + wide, z1 + 0.06f), at = (z + end) * 0.5f;
                    if (z1 - end < 0.15f) end = z1 + 0.04f + 0.08f * U(seed, k, 7115);
                    bool out_ = cut && end > gap.Value.from && z < gap.Value.to;
                    if (!out_)
                    {
                        float hang = c == 0 && from <= 0f ? 0.02f : 0.1f + 0.62f * U(seed, k, 7117) * U(seed, k, 7118), kick = 2f + 5f * U(seed, k, 7119), l = length + hang;
                        var along = lit * Vector3.right;
                        var centre = new Vector3(mid + side * (a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f, at) - along * (hang * 0.5f) + up * (KelpThick * 0.5f + 0.02f + 0.05f * U(seed, k, 7121));
                        r.near.Add(new KitSolid(SolidShape.Box, KelpOf(seed, k, standing), r.parts.Count - 1, centre, new Vector3(l, 0.045f, end - z + 0.02f), Quaternion.Euler(0f, 0f, turn + side * kick) * Quaternion.Euler(0f, 7f * KitNoise.Hash(seed, k, 7122), 0f), 0));
                    }
                    if (!out_ && U(seed, k, 7124) < 0.22f && c > 0)
                    {
                        float l = length * (1.2f + 0.9f * U(seed, k, 7126));
                        var along = lit * Vector3.right;
                        r.near.Add(new KitSolid(SolidShape.Box, U(seed, k, 7128) < 0.5f ? Kelp : OldRye, r.parts.Count - 1, new Vector3(mid + side * (a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f, z + 0.1f) - along * (l * 0.25f) + up * (KelpThick * 0.5f + 0.11f), new Vector3(l, 0.03f, 0.05f), Quaternion.Euler(0f, 0f, turn + side * 3f) * Quaternion.Euler(0f, 16f * KitNoise.Hash(seed, k, 7130), 0f), 0));
                    }
                    z = end;
                }
            }
        for (float z = z0; z < z1; k++)
        {
            float wide = 0.5f + 0.4f * U(seed, k, 7123), end = Mathf.Min(z1 + 0.05f, z + wide);
            r.Add(SolidShape.Box, KelpOf(seed, k, standing), new Vector3(mid, h.rise + 0.03f + 0.05f * U(seed, k, 7125), (z + end) * 0.5f), new Vector3(0.5f + 0.2f * U(seed, k, 7127), 0.13f, end - z + 0.05f), Quaternion.Euler(6f * (U(seed, k, 7129) - 0.5f), 0f, 10f * (U(seed, k, 7131) - 0.5f)));
            z = end;
        }
        if (!corded) return;
        int cords = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / 1.7f));
        var over_ = h.Grown(0.21f);
        for (int i = 0; i < cords; i++)
        {
            float z = Mathf.Lerp(z0, z1, (i + 0.5f) / cords) + 0.25f * (U(seed, i, 7133) - 0.5f);
            for (int side = -1; side <= 1; side += 2)
            {
                if (gap is { } hole && hole.side == side && z > hole.from - 0.2f && z < hole.to + 0.2f) continue;
                float low = Mathf.Lerp(from + 0.12f, from + 0.27f, U(seed, i * 2 + side, 7135));
                for (int s = 0; s < 4; s++)
                {
                    Vector2 p = over_.At(Mathf.Lerp(low, 1f, s / 4f)), q = over_.At(Mathf.Lerp(low, 1f, (s + 1f) / 4f));
                    Cord(r, new Vector3(mid + side * p.x, p.y, z), new Vector3(mid + side * q.x, q.y, z), 0.035f);
                }
                var hung = over_.At(low);
                EndOn(r, U(seed, i, 7137) < 0.4f ? OldBone : Vertebra, new Vector3(mid + side * (hung.x + 0.06f), hung.y - 0.1f, z), 0.26f + 0.08f * U(seed, i + side, 7139), 0.2f, Quaternion.Euler(0f, 90f, 0f));
            }
        }
    }

    public static void Screen(KitRecipe r, float mid, float z, BoneHump inner, int outward, int seed, Standing standing, float door = float.NaN, float doorWide = DoorWide, float doorHigh = DoorHigh, float hatch = float.NaN, float foot = 0f, bool swags = false)
    {
        string plate = standing == Standing.Low ? OldBaleen : standing == Standing.High ? Baleen + KitMesh.Fine : Baleen, mat = standing == Standing.High ? Dyed : standing == Standing.Low ? OldRye : Rye;
        r.Begin(KitPart.Screen, Baleen);
        float half = inner.half, clear = doorWide * 0.5f + 0.09f;
        int k = 0;
        for (float x = -half; x < half - 0.03f; k++)
        {
            float wide = 0.15f + 0.09f * U(seed, k, 7141), end = Mathf.Min(half, x + wide), a = mid + x, b = mid + end;
            float top = Mathf.Min(inner.HighAt(x), inner.HighAt(end)) - 0.02f - 0.1f * U(seed, k, 7143) - (k % 2) * 0.05f, proud = 0.03f * (k % 2), y = foot;
            void Plate(float y0, float y1)
            {
                if (y1 - y0 > 0.06f) r.Box(U(seed, k, 7145) < 0.18f ? OldBaleen : plate, new Vector3(a + 0.006f, y0, z + outward * proud - 0.025f), new Vector3(b - 0.006f, y1, z + outward * proud + 0.025f));
            }
            bool atDoor = !float.IsNaN(door) && b > door - clear && a < door + clear;
            if (atDoor && a < door - clear - 0.05f) { b = door - clear; Plate(y, top); }
            else if (atDoor && b > door + clear + 0.05f) { a = door + clear; Plate(y, top); }
            else if (atDoor)
            {
                float over = doorHigh + 0.12f;
                if (float.IsNaN(hatch) || top < hatch) Plate(over, top);
                else
                {
                    Plate(over, hatch);
                    Plate(hatch + 1.2f, top);
                }
            }
            else Plate(y, top);
            x = end;
        }
        r.Begin(KitPart.Panel, mat);
        const int strips = 14;
        for (int i = 0; i < strips; i++)
        {
            float x0 = -half + 2f * half * i / strips, x1 = x0 + 2f * half / strips, top = Mathf.Min(inner.HighAt(x0 * 0.97f), inner.HighAt(x1 * 0.97f)) + 0.03f, a = mid + x0, b = mid + x1, m = z - outward * 0.07f;
            if (top < 0.1f) continue;
            void Mat(float p, float q, float y0, float y1)
            {
                if (q - p > 0.01f && y1 - y0 > 0.03f) r.Box(mat, new Vector3(p, y0, m - 0.015f), new Vector3(q, y1, m + 0.015f));
            }
            if (float.IsNaN(door) || b <= door - clear || a >= door + clear) Mat(a, b, foot, top);
            else
            {
                Mat(a, Mathf.Min(b, door - clear), foot, top);
                Mat(Mathf.Max(a, door + clear), b, foot, top);
                Mat(Mathf.Max(a, door - clear), Mathf.Min(b, door + clear), doorHigh + 0.1f, top);
            }
        }
        float rail = foot + 1.02f, reach = inner.HalfAt(rail) - 0.06f, lie = z + outward * 0.08f;
        if (reach > 0.2f)
        {
            if (float.IsNaN(door)) Bowed(r, Rib, new Vector3(mid - reach, rail, lie), new Vector3(mid + reach, rail + 0.05f, lie), Vector3.up * 0.05f, 0.05f, 0.035f, 2, KitPart.Beam);
            else
            {
                if (door - clear - (mid - reach) > 0.2f) Bowed(r, Rib, new Vector3(mid - reach, rail, lie), new Vector3(door - clear, rail + 0.03f, lie), Vector3.zero, 0.05f, 0.04f, 1, KitPart.Beam);
                if (mid + reach - door - clear > 0.2f) Bowed(r, Rib, new Vector3(mid + reach, rail, lie), new Vector3(door + clear, rail + 0.03f, lie), Vector3.zero, 0.05f, 0.04f, 1, KitPart.Beam);
            }
        }
        if (inner.rise > 3.9f && float.IsNaN(hatch))
        {
            float high = inner.rise * 0.66f, w = inner.HalfAt(high) - 0.05f;
            Bowed(r, Rib, new Vector3(mid - w, high, lie), new Vector3(mid + w, high, lie), Vector3.up * 0.1f, 0.055f, 0.04f, 2, KitPart.Beam);
        }
        if (!float.IsNaN(hatch))
        {
            Slab(r, CityLooks.WornPlank, new Vector3(mid, hatch + 0.58f, z + outward * 0.02f), new Vector3(0.8f, 1.05f, 0.05f), Quaternion.identity);
            foreach (float s in new[] { -1f, 1f }) Bowed(r, Rib, new Vector3(mid + s * 0.46f, hatch - 0.05f, lie), new Vector3(mid + s * 0.4f, hatch + 1.28f, lie), Vector3.right * s * 0.04f, 0.05f, 0.035f, 2);
            Bowed(r, Rib, new Vector3(mid - 0.62f, hatch - 0.03f, lie), new Vector3(mid + 0.62f, hatch, lie), Vector3.zero, 0.055f, 0.05f, 1, KitPart.Beam);
        }
        if (!swags) return;
        for (int i = 0; i < 5; i++)
        {
            float x = mid + (i - 2) * 0.22f, y = inner.HighAt(0f) - 0.5f - Mathf.Abs(i - 2) * 0.12f;
            Slab(r, Dyed, new Vector3(x, y - 0.2f, z + outward * 0.12f), new Vector3(0.17f, 0.4f + 0.12f * U(seed, i, 7147), 0.02f), Quaternion.identity);
        }
    }

    public static void Doorway(KitRecipe r, float door, float z, float roomFrom, BoneDoors.Stuff stuff, Standing standing, float wide = DoorWide, float high = DoorHigh, float face = float.NaN, bool crossed = true)
    {
        string rib = standing == Standing.High ? Oiled : standing == Standing.Low ? OldRib : Rib;
        float jamb = 0.065f, out_ = z - 0.09f, top = high + 0.06f;
        foreach (float s in new[] { -1f, 1f })
        {
            float x = door + s * (wide * 0.5f + jamb);
            var line = new List<Vector3> { new(x, -Sunk, out_), new(x + s * 0.04f, 1f, out_), new(x, top, out_) };
            if (crossed) line.AddRange(new[] { new Vector3(door + s * wide * 0.12f, top + 0.42f, out_), new Vector3(door - s * wide * 0.22f, top + 0.66f, out_ - 0.03f * s) });
            Along(r, rib, line, jamb, crossed ? 0.03f : jamb * 0.8f, KitPart.Post);
        }
        Bowed(r, rib, new Vector3(door - wide * 0.5f - 0.2f, top + 0.05f, out_ - 0.06f), new Vector3(door + wide * 0.5f + 0.2f, top + 0.07f, out_ - 0.06f), Vector3.up * 0.04f, 0.06f, 0.045f, 2, KitPart.Beam);
        if (float.IsNaN(face)) face = out_ - 0.12f;
        r.Door(door, wide, high, face, Floor);
        Hang(r, stuff, door, z + 0.12f + BoneDoors.Thick, wide, high, face, crossed ? KitLeaf.Most : AgainstAWallOfDrums);
        r.Threshold(new Vector3(door - wide * 0.5f + 0.11f, Floor, face), new Vector3(door + wide * 0.5f - 0.11f, high - 0.04f, roomFrom + 0.02f), face);
    }

    const float AgainstAWallOfDrums = 100f;

    public static void Hang(KitRecipe r, BoneDoors.Stuff stuff, float middle, float plane, float wide, float high, float face, float widest)
    {
        float half = wide * 0.5f;
        KitLeaf Make(int side, float share = 1f)
        {
            float w = wide * share - KitLeaf.Gap * 2f, h = high - Floor - 0.05f;
            var l = new KitLeaf(BoneDoors.Leaf(stuff, w, h, r.seed), new Vector3(side > 0 ? middle - half + KitLeaf.Gap : middle + half - KitLeaf.Gap, Floor + 0.02f, plane), side, 1, w, h, BoneDoors.Thick, face, false);
            l.cord.Add(new KitSolid(SolidShape.Box, CityLooks.Rope, -1, new Vector3(w - 0.12f, 0.95f, -BoneDoors.Thick - 0.0125f), new Vector3(0.025f, 0.3f, 0.025f), Quaternion.identity, 0));
            l.bar.Add(new KitSolid(SolidShape.Box, Rib, -1, new Vector3(middle, 0.95f, face - 0.06f), new Vector3(wide + 0.3f, 0.08f, 0.08f), Quaternion.identity, 0));
            return l;
        }
        var choice = new KitLeaf.Choice { enough = 90f, widest = widest };
        int first = U(r.seed, 1, 7151) < 0.5f ? 1 : -1;
        choice.ways.Add(new[] { Make(first) });
        choice.ways.Add(new[] { Make(-first) });
        choice.ways.Add(new[] { Make(1, 0.5f), Make(-1, 0.5f) });
        r.Hang(choice);
    }

    public static void InnerFloor(KitRecipe r, float x0, float z0, float x1, float z1, string look = Shingle)
    {
        r.Within = true;
        r.Begin(KitPart.Floor, look);
        r.within.Add(new KitSolid(SolidShape.Box, look, r.parts.Count - 1, new Vector3((x0 + x1) * 0.5f, Floor - 0.02f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, 0.04f, z1 - z0), Quaternion.identity, 0, 0f, BoneForm.Plain));
        r.Within = false;
    }

    public static void Merge(KitRecipe r, KitRecipe piece, Vector3 to, float turn)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        int first = r.parts.Count;
        r.parts.AddRange(piece.parts);
        r.partLooks.AddRange(piece.partLooks);
        foreach (var s in piece.near) r.near.Add(s.Moved(by, to, s.part + first));
        foreach (var s in piece.within) r.within.Add(s.Moved(by, to, s.part + first));
    }

    public static KitRecipe Piece(string type, int seed) => new("bone", type, BuildingRole.Street, false, 1f, 1f, seed);

    public static void Wall(KitRecipe r, Vector3 from, Vector3 to, Func<float, float> foot, Func<float, float> top, float deep, float bone, int seed, Func<float, float, bool> gap = null, bool endsOut = true, float worn = 0.25f, bool backed = true)
    {
        var d = to - from;
        d.y = 0f;
        float length = d.magnitude;
        if (length < 0.1f) return;
        d /= length;
        var turn = Quaternion.LookRotation(Vector3.Cross(d, Vector3.up), Vector3.up);
        float lowest = float.MaxValue, highest = float.MinValue;
        for (float x = 0f; x <= length + 0.01f; x += 0.5f)
        {
            lowest = Mathf.Min(lowest, foot(Mathf.Min(x, length)));
            highest = Mathf.Max(highest, top(Mathf.Min(x, length)));
        }
        float row = bone * 0.82f, step = endsOut ? bone * 0.93f : bone * 1.75f;
        int j = 0;
        for (float y = highest - bone * 0.5f; y > lowest - bone * 0.5f; y -= row, j++)
        {
            int i = 0;
            for (float x = j % 2 == 0 ? step * 0.5f : 0.06f * bone; x < length - step * 0.2f; x += step, i++)
            {
                float at = Mathf.Clamp(x + 0.08f * bone * KitNoise.Hash(seed + j, i, 7161), 0.3f * step, length - 0.3f * step);
                if (y > top(at) - bone * 0.3f || y < foot(at) - bone * 0.6f || (gap != null && gap(at, y))) continue;
                float size = bone * (0.93f + 0.2f * U(seed + j, i, 7163)), u = U(seed + j, i, 7165), push = 0.07f * KitNoise.Hash(seed + j, i, 7167);
                var p = from + d * at + Vector3.up * (y - from.y) + turn * Vector3.forward * push;
                if (endsOut) EndOn(r, u < worn ? OldBone : u > 0.93f ? Rib : Vertebra, p, size, deep, turn);
                else
                {
                    r.Begin(KitPart.Wall, Vertebra);
                    r.near.Add(new KitSolid(SolidShape.Round, u < worn ? OldBone : Vertebra, r.parts.Count - 1, p, new Vector3(step * 1.04f, size * 1.24f, deep * 1.36f), turn, 44, 0f, BoneForm.AlongX));
                }
            }
        }
        if (!backed) return;
        r.Begin(KitPart.Wall, Shingle);
        float piece = gap != null ? 0.22f : 0.7f;
        int n = Mathf.Max(1, Mathf.CeilToInt(length / piece));
        for (int i = 0; i < n; i++)
        {
            float a = length * i / n, b = length * (i + 1f) / n, m = (a + b) * 0.5f;
            var cuts = new List<(float y0, float y1)>();
            float start = float.NaN, lo = foot(m) - 0.1f, hi = top(m) - bone * 0.3f;
            for (float y = lo; y < hi + 0.09f; y += 0.1f)
            {
                bool solid = y < hi && (gap == null || !(gap(a + 0.05f, y) || gap(m, y) || gap(b - 0.05f, y)));
                if (solid && float.IsNaN(start)) start = y;
                if (!solid && !float.IsNaN(start))
                {
                    cuts.Add((start, Mathf.Min(y, hi)));
                    start = float.NaN;
                }
            }
            foreach (var (y0, y1) in cuts)
                r.near.Add(new KitSolid(SolidShape.Box, Shingle + KitMesh.Worn, r.parts.Count - 1, from + d * m + Vector3.up * ((y0 + y1) * 0.5f - from.y), new Vector3(b - a + 0.01f, y1 - y0, deep * 0.62f), turn, 0, 0f, BoneForm.Plain));
        }
    }

    public static void Awning(KitRecipe r, float x0, float x1, float z0, float z1, float front, float back, int seed, Standing standing, string dyed = null, float middle = 0f)
    {
        r.Begin(KitPart.ShingleRoof, Kelp);
        float slope = Mathf.Atan2(back - front, z1 - z0) * Mathf.Rad2Deg, run = Mathf.Sqrt((z1 - z0) * (z1 - z0) + (back - front) * (back - front));
        int k = 0;
        for (float x = x0; x < x1 - 0.05f; k++)
        {
            float wide = 0.24f + 0.26f * U(seed, k, 7171), end = x1 - x < wide + 0.12f ? x1 : x + wide, m = (x + end) * 0.5f, belly = middle * Mathf.Sin(Mathf.PI * (m - x0) / (x1 - x0));
            string look = dyed != null && k % 3 == 1 ? dyed : KelpOf(seed, k, standing);
            float more = 0.12f * U(seed, k, 7173);
            r.Add(SolidShape.Box, look, new Vector3(m, (front + back) * 0.5f + belly + 0.03f * (k % 2), (z0 + z1) * 0.5f - more * 0.5f), new Vector3(end - x + 0.03f, 0.05f, run + more), Quaternion.Euler(-slope, 0f, 0f));
            float hang = 0.14f + 0.36f * U(seed, k, 7175);
            r.Add(SolidShape.Box, look, new Vector3(m, front + belly - hang * 0.5f + 0.02f, z0 - more), new Vector3((end - x) * 0.86f, hang, 0.03f), Quaternion.Euler(5f * (U(seed, k, 7177) - 0.3f), 0f, 6f * (U(seed, k, 7179) - 0.5f)));
            x = end;
        }
    }

    public static void Pot(KitRecipe r, Vector3 foot, float wide, float high, int seed, bool lidded = false, string look = null)
    {
        Drum(r, look ?? (U(seed, 1, 7181) < 0.35f ? OldBone : Vertebra), foot, wide, high, 360f * U(seed, 2, 7183));
        r.Begin(KitPart.Tub, Baleen);
        if (lidded) r.Add(SolidShape.Round, Rye, foot + Vector3.up * (high + 0.015f), new Vector3(wide * 0.72f, 0.05f, wide * 0.72f), Quaternion.identity);
        else r.Add(SolidShape.Round, CityLooks.Opening, foot + Vector3.up * (high + 0.002f), new Vector3(wide * 0.52f, 0.012f, wide * 0.52f), Quaternion.identity);
    }

    public static void Basket(KitRecipe r, Vector3 foot, float wide, float high, int seed, string filled = null)
    {
        r.Begin(KitPart.Tub, Rye);
        r.Add(SolidShape.Round, U(seed, 1, 7185) < 0.5f ? Rye : OldRye, foot + Vector3.up * (high * 0.5f), new Vector3(wide, high, wide), Quaternion.identity);
        r.Add(SolidShape.Round, OldRye, foot + Vector3.up * (high * 0.93f), new Vector3(wide * 1.08f, high * 0.16f, wide * 1.08f), Quaternion.identity);
        if (filled == null)
        {
            r.Add(SolidShape.Round, CityLooks.Opening, foot + Vector3.up * (high + 0.012f), new Vector3(wide * 0.86f, 0.012f, wide * 0.86f), Quaternion.identity);
            return;
        }
        for (int i = 0; i < 6; i++)
        {
            float a = 60f * i + 40f * U(seed, i, 7187);
            r.Add(SolidShape.Box, filled, foot + new Vector3(Mathf.Cos(a) * wide * 0.2f, high + 0.03f + 0.02f * i, Mathf.Sin(a) * wide * 0.2f), new Vector3(wide * 0.62f, 0.05f, wide * 0.18f), Quaternion.Euler(12f * U(seed, i, 7189), 67f * i, 8f));
        }
    }

    public static void Split(KitRecipe r, Vector3 hang, float size, float turn, int seed)
    {
        r.Begin(KitPart.Panel, SplitFish);
        var by = Quaternion.Euler(0f, turn, 0f);
        float swing = 5f * (U(seed, 1, 7191) - 0.5f);
        foreach (float s in new[] { -1f, 1f })
            r.Add(SolidShape.Box, SplitFish, hang + by * new Vector3(s * size * 0.12f, -size * 0.46f, s * 0.004f), new Vector3(size * 0.22f, size * 0.86f, 0.018f), by * Quaternion.Euler(swing, s * 14f, s * 3f));
        r.Add(SolidShape.Pyramid, SplitFish, hang + by * new Vector3(0f, -size * 0.96f, 0f), new Vector3(size * 0.3f, size * 0.2f, 0.02f), by * Quaternion.Euler(0f, 0f, 180f));
    }

    public static void Fronds(KitRecipe r, Vector3 a, Vector3 b, float drop, int seed, Standing standing = Standing.Middle, float full = 0.86f, string look = null)
    {
        r.Begin(KitPart.Panel, Kelp);
        var d = b - a;
        float length = new Vector2(d.x, d.z).magnitude, turn = Mathf.Atan2(-d.z, d.x) * Mathf.Rad2Deg;
        int n = Mathf.Max(1, Mathf.RoundToInt(length / 0.17f));
        for (int i = 0; i < n; i++)
        {
            if (U(seed, i, 7193) > full) continue;
            float t = (i + 0.5f) / n, l = drop * (0.55f + 0.6f * U(seed, i, 7195)), wide = 0.1f + 0.1f * U(seed, i, 7197);
            var p = Vector3.Lerp(a, b, t);
            var by = Quaternion.Euler(0f, turn, 0f);
            r.Add(SolidShape.Box, look ?? KelpOf(seed, i, standing), p + by * new Vector3(0f, -l * 0.5f, 0.05f * (i % 2 == 0 ? 1f : -1f)), new Vector3(wide, l, 0.03f), by * Quaternion.Euler(3f * (i % 2 == 0 ? 1f : -1f), 24f * (U(seed, i, 7199) - 0.5f), 8f * (U(seed, i, 7201) - 0.5f)));
        }
    }

    public static void Lamp(KitRecipe r, Vector3 foot, float turn, float high = 2.5f, bool lit = true)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        Drum(r, Vertebra, foot - Vector3.up * Sunk, 0.44f, 0.3f + Sunk, turn, true);
        var line = new List<Vector3> { new(0f, 0.2f, 0f), new(-0.08f, high * 0.5f, 0f), new(0f, high * 0.86f, 0f), new(0.26f, high, 0f), new(0.56f, high - 0.06f, 0f) };
        for (int i = 0; i < line.Count; i++) line[i] = foot + by * line[i];
        Along(r, Rib, line, 0.075f, 0.03f, KitPart.Post);
        Hung(r, foot + by * new Vector3(0.5f, high - 0.06f, 0f), 0.42f, lit);
    }

    public static void Hung(KitRecipe r, Vector3 from, float drop, bool lit = true)
    {
        Cord(r, from, from - Vector3.up * drop, 0.02f);
        r.Begin(KitPart.Tub, Vertebra);
        r.near.Add(new KitSolid(SolidShape.Round, Vertebra, r.parts.Count - 1, from - Vector3.up * (drop + 0.06f), new Vector3(0.26f, 0.14f, 0.26f), Quaternion.identity, 0, 0f, BoneForm.AlongY));
        if (lit) r.Add(SolidShape.Cone, CityLooks.Ember, from - Vector3.up * (drop - 0.07f), new Vector3(0.09f, 0.16f, 0.09f), Quaternion.identity);
    }

    public static void Gull(KitRecipe r, Vector3 foot, float turn, int seed)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        float tip = 8f * U(seed, 1, 7203);
        r.Begin(KitPart.Panel, CityLooks.WhiteBoard);
        void Part(SolidShape shape, string look, Vector3 at, Vector3 size, float pitch) => r.Add(shape, look, foot + by * at, size, by * Quaternion.Euler(pitch, 0f, 0f));
        Part(SolidShape.Dome, CityLooks.WhiteBoard, new Vector3(0f, 0.2f, 0f), new Vector3(0.17f, 0.17f, 0.42f), -tip);
        Part(SolidShape.Box, Soot, new Vector3(0f, 0.25f, 0.08f), new Vector3(0.17f, 0.07f, 0.44f), 8f - tip);
        Part(SolidShape.Dome, CityLooks.WhiteBoard, new Vector3(0f, 0.36f, -0.17f), new Vector3(0.12f, 0.13f, 0.14f), 0f);
        Part(SolidShape.Box, CityLooks.OchreBoard, new Vector3(0f, 0.35f, -0.28f), new Vector3(0.03f, 0.03f, 0.1f), 12f);
        foreach (float s in new[] { -0.04f, 0.04f }) Part(SolidShape.Box, CityLooks.OchreBoard, new Vector3(s, 0.06f, 0f), new Vector3(0.015f, 0.14f, 0.015f), 0f);
    }

    public static void Sign(KitRecipe r, Vector3 from, float turn, string kind, int seed)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        Vector3 At(float x, float y, float z) => from + by * new Vector3(x, y, z);
        Bowed(r, Rib, At(0f, -0.15f, 0f), At(0f, 0.12f, -0.95f), Vector3.up * 0.12f, 0.05f, 0.025f, 3, KitPart.Beam);
        foreach (float z in new[] { -0.4f, -0.8f }) Cord(r, At(0f, 0.1f, z), At(0f, -0.2f, z), 0.018f);
        Slab(r, Rib, At(0f, -0.42f, -0.6f), new Vector3(0.05f, 0.44f, 0.62f), by);
        void Mark(Vector3 at, Vector3 size, float roll)
        {
            foreach (float s in new[] { -1f, 1f }) Slab(r, Soot, At(s * 0.03f, at.y, at.z), new Vector3(0.012f, size.y, size.z), by * Quaternion.Euler(roll, 0f, 0f));
        }
        switch (kind)
        {
            case "fishmonger":
                Mark(new Vector3(0f, -0.42f, -0.62f), new Vector3(0f, 0.12f, 0.32f), 0f);
                Mark(new Vector3(0f, -0.42f, -0.4f), new Vector3(0f, 0.18f, 0.08f), 0f);
                break;
            case "inn":
                Mark(new Vector3(0f, -0.42f, -0.62f), new Vector3(0f, 0.26f, 0.18f), 0f);
                Mark(new Vector3(0f, -0.42f, -0.46f), new Vector3(0f, 0.14f, 0.06f), 0f);
                break;
            case "oil seller":
                Mark(new Vector3(0f, -0.5f, -0.6f), new Vector3(0f, 0.08f, 0.26f), 0f);
                Mark(new Vector3(0f, -0.36f, -0.6f), new Vector3(0f, 0.14f, 0.07f), 0f);
                break;
            case "baleen maker":
                Mark(new Vector3(0f, -0.32f, -0.6f), new Vector3(0f, 0.07f, 0.36f), 0f);
                for (int i = 0; i < 5; i++) Mark(new Vector3(0f, -0.45f, -0.46f - 0.07f * i), new Vector3(0f, 0.2f, 0.03f), 0f);
                break;
            default:
                Mark(new Vector3(0f, -0.42f, -0.52f), new Vector3(0f, 0.06f, 0.24f), 24f);
                Mark(new Vector3(0f, -0.42f, -0.7f), new Vector3(0f, 0.05f, 0.2f), -24f);
                break;
        }
    }
}
