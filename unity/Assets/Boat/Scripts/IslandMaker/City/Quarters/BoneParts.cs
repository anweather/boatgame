using System;
using System.Collections.Generic;
using UnityEngine;
using static BoneHumps;

// The parts the bone city's landing quarter is built of, as plan shapes over the building kit's: a hump, the pointed curve two whale ribs make when they lean together and cross; a rib along any run of points, thick at its foot; a pair of ribs on their vertebrae with their tips crossed proud of the ridge; kelp laid over a hump in ragged courses to the ground and tied down with cords weighted by hung bones; an end closed by baleen plates over a rye mat; a door of baleen, rye or bought planks in a frame of ribs; a wall of whole vertebrae, their round ends out; awnings, pots, stools and the rest that several kinds share.
public static class BoneParts
{
    public const string Rib = "bone.rib", Vertebra = "bone.vertebra", Sand = "bone.bonesand", Shingle = "bone.shingle", Baleen = "bone.baleen", Kelp = "bone.kelp", Rye = "bone.rye", SplitFish = "bone.fish", Soot = "bone.soot";
    public const string OldKelp = Kelp + KitMesh.Worn, NewKelp = Kelp + KitMesh.Fine, OldBone = Vertebra + KitMesh.Worn, OldRib = Rib + KitMesh.Worn, Oiled = Rib + KitMesh.Fine, OldRye = Rye + KitMesh.Worn, OldBaleen = Baleen + KitMesh.Worn;
    public const float Floor = 0.02f, Sunk = 0.18f, DoorWide = 0.92f, DoorHigh = 1.98f;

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

    public static void Basket(KitRecipe r, Vector3 foot, float wide, float high, int seed, string filled = null) => SmallThings.Basket(new Grown(r) { shown = GrownShown.Whole, within = r.Within }, foot, wide, high, U(seed, 1, 7185) < 0.5f ? Rye : OldRye, OldRye, filled);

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
