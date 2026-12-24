using System;
using UnityEngine;

// What the things somebody left are made of (Finds, D36), each in its own frame with its length along +z and its middle at nought, the same lying and in a hand (Of: held Over the recipe's own foot, for a recipe lifts what lies under it); and what they lie on: on a shore a flat stone on two others, a driftwood trunk by a cold fire or a low cairn, with a rag on a stick by it, at somebody's landing a plank or a stump with a cup on it (Left, one by the island's seed), and the place aboard a raft or in a canoe (OnRaft, InCanoe).
public static class FindPieces
{
    public const string LeftHere = "something left for whoever comes";
    public const float StoneTop = 0.52f, PlankTop = 0.42f, Over = 0.3f;

    static float U(int k, int salt) => HomeParts.U(1281, k, salt);

    public static KitRecipe Of(Find find)
    {
        var r = KitRecipe.Made("plain", "found: " + find, 0f, 0f);
        r.Begin(KitPart.Tub, CityLooks.Drift);
        Lay(r, find, Vector3.up * Over, Quaternion.identity);
        return r;
    }

    public static void Lay(KitRecipe r, Find find, Vector3 at, Quaternion turn)
    {
        Vector3 P(float x, float y, float z) => at + turn * new Vector3(x, y, z);
        var g = new Grown(r) { at = at, turn = turn };
        switch (find)
        {
            case Find.MarusSail: Sail(g); break;
            case Find.CarvedTern:
                Tern(g);
                Perch(r, P, turn);
                break;
            case Find.MarkedBark: Bark(g); break;
            case Find.RopeFid:
                g.Tube(new[] { new Vector3(0f, 0f, -0.18f), new Vector3(0f, 0f, -0.1f), new Vector3(0f, 0.004f, 0.02f), new Vector3(0f, 0.012f, 0.18f) }, t => 0.024f - 0.019f * t * t, 10, (_, _) => CityLooks.OldBone);
                g.Tube(Turned(-0.13f, 0.027f), _ => 0.005f, 4, (_, _) => CityLooks.OldRope, null, false);
                CloverKnot.Tie(g, new Vector3(0f, 0.03f, -0.13f), Quaternion.Euler(-90f, 0f, 0f), 0.03f);
                break;
            case Find.WarningStick:
                g.Tube(new[] { new Vector3(0f, 0f, -0.31f), new Vector3(0.008f, 0.004f, -0.05f), new Vector3(-0.006f, 0f, 0.31f) }, t => 0.024f - 0.004f * t, 9, (_, j) => j % 2 == 0 ? CityLooks.HullBleached : CityLooks.Drift);
                g.Tube(Coil(-0.14f, 0.12f, 6), _ => 0.006f, 4, (_, _) => CityLooks.DarkWood, null, false);
                g.Tube(Turned(0.17f, 0.025f), _ => 0.009f, 5, (_, _) => CityLooks.OldRed, null, false);
                break;
            case Find.ShellString: Shells(g, r, P, turn); break;
            case Find.NameBoard:
                StiltParts.Slat(r, CityLooks.HullBleached, P(0f, 0f, -0.3f), P(0f, 0f, 0.3f), 0.2f, 0.03f, turn * Vector3.up);
                for (int k = 0; k < 5; k++)
                {
                    float z = -0.2f + 0.1f * k;
                    StiltParts.Slat(r, CityLooks.DarkWood, P(-0.055f, 0.013f, z), P(0.055f, 0.013f, z + 0.03f * (U(k, 1) - 0.5f)), 0.014f, 0.01f, turn * Vector3.up);
                    StiltParts.Slat(r, CityLooks.DarkWood, P(-0.05f + 0.1f * U(k, 2), 0.013f, z), P(0.05f - 0.08f * U(k, 3), 0.013f, z + 0.055f), 0.012f, 0.01f, turn * Vector3.up);
                }
                break;
            case Find.CountCord: Cord(g); break;
            case Find.KnottedWay:
                foreach (float s in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.Drift, P(s * 0.1f, 0f, -0.25f), P(-s * 0.03f, 0.006f * s, 0.25f), 0.016f);
                foreach (float z in new[] { 0.115f, -0.08f }) g.Tube(Turned(z, 0.026f + 0.13f * Mathf.Abs(0.15f - z), 0.012f), _ => 0.006f, 4, (_, _) => CityLooks.OldRope, null, false);
                HomeParts.Bar(r, CityLooks.OldRope, P(-0.07f, 0.01f, -0.16f), P(0.09f, 0.01f, -0.12f), 0.008f);
                r.Add(SolidShape.Dome, CityLooks.Coral, P(0.02f, 0.012f, -0.14f), new Vector3(0.05f, 0.026f, 0.045f), turn);
                r.Add(SolidShape.Dome, CityLooks.OldRed, P(-0.01f, 0.012f, 0.2f), new Vector3(0.04f, 0.022f, 0.036f), turn);
                break;
            case Find.BoatHook:
            case Find.SpareOar: Pole(r, P, find == Find.SpareOar, turn); break;
            case Find.Torch:
                HomeParts.Bar(r, CityLooks.Pole, P(0f, 0f, -0.4f), P(0f, 0f, 0.24f), 0.045f);
                g.Tube(new[] { new Vector3(0f, 0f, 0.18f), new Vector3(0f, 0f, 0.24f), new Vector3(0f, 0f, 0.36f), new Vector3(0f, 0f, 0.4f) }, t => 0.032f + 0.022f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, t * 1.1f)), 9, (_, _) => CityLooks.Soot);
                for (int k = 0; k < 3; k++) g.Tube(Turned(0.21f + 0.06f * k, 0.053f), _ => 0.006f, 4, (_, _) => CityLooks.OldRope, null, false);
                break;
            case Find.Flax:
                for (int k = 0; k < 26; k++)
                {
                    float a = 2.4f * k, out_ = 0.052f * Mathf.Sqrt(k / 26f), l = 0.5f - 0.05f * U(k, 4);
                    g.Tube(new[] { new Vector3(1.35f * out_ * Mathf.Cos(a), out_ * Mathf.Sin(a), -l), new Vector3(out_ * Mathf.Cos(a), out_ * Mathf.Sin(a), 0f), new Vector3(1.6f * out_ * Mathf.Cos(a), 1.2f * out_ * Mathf.Sin(a), l) }, _ => 0.011f, 4, (_, _) => CityLooks.FlaxLeaf);
                }
                foreach (float z in new[] { -0.3f, 0.3f }) g.Tube(Turned(z, 0.07f), _ => 0.012f, 5, (_, _) => CityLooks.OldRope, null, false);
                break;
            default: throw new ArgumentOutOfRangeException(nameof(find), find, "a find with no shape");
        }
    }

    static Vector3[] Turned(float z, float round, float high = 0f)
    {
        var line = new Vector3[13];
        for (int k = 0; k <= 12; k++) line[k] = new Vector3(round * Mathf.Cos(Mathf.PI * k / 6f), (high > 0f ? high : round) * Mathf.Sin(Mathf.PI * k / 6f), z);
        return line;
    }

    static Vector3[] Coil(float from, float to, int turns)
    {
        var line = new Vector3[turns * 10 + 1];
        for (int k = 0; k < line.Length; k++)
        {
            float t = k / (line.Length - 1f), a = 2f * Mathf.PI * turns * t;
            line[k] = new Vector3(0.0235f * Mathf.Cos(a), 0.0235f * Mathf.Sin(a), Mathf.Lerp(from, to, t));
        }
        return line;
    }

    static void Sail(Grown g)
    {
        const int along = 20, round = 18;
        g.Sheet(round, along, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / round, z = -0.8f + 1.6f * j / along, tied = 0f;
            foreach (float t in new[] { -0.52f, 0f, 0.52f }) tied = Mathf.Max(tied, Mathf.Exp(-Mathf.Pow((z - t) / 0.05f, 2f)));
            float s = 0.112f * (1f - 0.17f * tied) + 0.006f * Mathf.Sin(3f * a + 9f * z) + 0.004f * Mathf.Sin(7f * a - 5f * z);
            return new Vector3(s * Mathf.Cos(a), s * Mathf.Sin(a) * 0.92f, z);
        }, (i, j) => j is 2 or 17 ? CityLooks.Saffron : CityLooks.Linen, true, true);
        foreach (float e in new[] { -1f, 1f })
        {
            var curl = new Vector3[21];
            for (int k = 0; k < curl.Length; k++)
            {
                float t = k / 20f, a = 2f * Mathf.PI * 2.2f * t;
                curl[k] = new Vector3(0.105f * t * Mathf.Cos(a), 0.097f * t * Mathf.Sin(a), e * (0.79f + 0.012f * (1f - t)));
            }
            g.Tube(curl, _ => 0.013f, 5, (_, _) => CityLooks.Linen);
        }
        foreach (float z in new[] { -0.52f, 0f, 0.52f })
            foreach (float s in new[] { -0.012f, 0.012f }) g.Tube(Turned(z + s, 0.1f), _ => 0.011f, 5, (_, _) => CityLooks.OldRope, null, false);
        g.Leaf(14, 6, (i, j) =>
        {
            float t = j / 6f, z = -0.46f + 0.92f * i / 14f * (1f - 0.45f * t) + 0.12f * t, x = 0.09f + 0.3f * t;
            return new Vector3(x, Mathf.Lerp(0.05f, -0.092f, Mathf.Min(1f, 1.7f * t)) + 0.012f * (1f + Mathf.Sin(2.1f * i + 3f * t)) * t, z);
        }, CityLooks.Linen);
        var hem = new Vector3[15];
        for (int i = 0; i <= 14; i++) hem[i] = new Vector3(0.39f, -0.08f + 0.012f * (1f + Mathf.Sin(2.1f * i + 3f)), -0.34f + 0.506f * i / 14f);
        g.Tube(hem, _ => 0.009f, 5, (_, _) => CityLooks.Saffron);
        foreach (int i in new[] { 2, 7, 12 }) g.Tube(new[] { hem[i], hem[i] + new Vector3(0.05f, -0.004f, 0.02f), hem[i] + new Vector3(0.09f, -0.008f, -0.01f) }, _ => 0.005f, 4, (_, _) => CityLooks.OldRope);
        CloverKnot.Tie(g, new Vector3(0f, 0.12f, 0f), Quaternion.Euler(-90f, 0f, 0f), 0.07f);
    }

    static void Tern(Grown g)
    {
        Vector3 At(float t) => new(0f, 0.045f * Mathf.Sin(2.6f * t) - 0.01f, -0.13f + 0.27f * t);
        g.Tube(new[] { At(0f), At(0.15f), At(0.35f), At(0.6f), At(0.78f), At(0.9f), At(1f) }, t => 0.034f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp(t * 0.86f + 0.08f, 0f, 1f)), 0.8f) + 0.003f, 10, (_, j) => j > 5 ? CityLooks.DarkWood : CityLooks.HullBleached);
        g.Tube(new[] { At(1f), At(1f) + new Vector3(0f, -0.012f, 0.045f) }, t => 0.008f - 0.006f * t, 5, (_, _) => CityLooks.OldRed);
        foreach (float s in new[] { -1f, 1f })
        {
            g.Tube(new[] { new Vector3(s * 0.022f, 0.026f, 0.05f), new Vector3(s * 0.031f, 0.026f, -0.01f), new Vector3(s * 0.024f, 0.022f, -0.09f), new Vector3(s * 0.008f, 0.02f, -0.16f) }, t => 0.015f - 0.013f * t * t, 7, (_, _) => CityLooks.Drift);
            g.Leaf(3, 1, (i, j) => new Vector3(s * (0.006f + 0.022f * i / 3f), -0.012f, -0.12f - 0.05f * i / 3f - 0.03f * j * (1f - i / 4f)), CityLooks.DarkWood);
        }
    }

    static void Perch(KitRecipe r, Func<float, float, float, Vector3> P, Quaternion turn)
    {
        StiltParts.Slat(r, CityLooks.TreeBark, P(0f, -0.042f, -0.09f), P(0f, -0.042f, 0.09f), 0.075f, 0.022f, turn * Vector3.up);
        foreach (float z in new[] { -0.025f, 0.035f }) HomeParts.Bar(r, CityLooks.DarkWood, P(0f, -0.04f, z), P(0f, 0f, z), 0.012f);
    }

    static void Bark(Grown g)
    {
        Vector3 At(float u, float v, float up) => new(0.15f * u, 0.028f * u * u + 0.006f * Mathf.Sin(5f * v) + up, 0.2f * v + 0.012f * Mathf.Sin(4f * u + 2f));
        g.Leaf(10, 12, (i, j) => At(i / 5f - 1f, j / 6f - 1f, 0f), CityLooks.Drift, CityLooks.TreeBark);
        var shore = new Vector3[25];
        for (int k = 0; k < 25; k++)
        {
            float a = 2f * Mathf.PI * k / 24f, s = 0.36f + 0.09f * Mathf.Sin(3f * a) + 0.05f * Mathf.Sin(5f * a + 1f);
            shore[k] = At(0.12f + s * Mathf.Cos(a) * 1.1f, 0.28f + s * Mathf.Sin(a) * 0.8f, 0.004f);
        }
        g.Tube(shore, _ => 0.0045f, 4, (_, _) => CityLooks.DarkWood, null, false);
        for (int k = 0; k < 6; k++) g.Tube(new[] { At(-0.6f + 0.08f * k, -0.85f + 0.13f * k, 0.004f), At(-0.56f + 0.08f * k, -0.79f + 0.13f * k, 0.004f) }, _ => 0.004f, 4, (_, _) => CityLooks.DarkWood);
        for (int k = 0; k < 3; k++) g.Tube(new[] { At(0.02f + 0.13f * k, 0.36f, 0.005f), At(0.05f + 0.13f * k, 0.5f, 0.005f) }, _ => 0.004f, 4, (_, _) => CityLooks.DarkWood);
    }

    static Vector3 Lies(float t, float wide) => new(wide * Mathf.Sin(2f * Mathf.PI * t), 0.004f * Mathf.Sin(9f * t), 0.2f * Mathf.Cos(2f * Mathf.PI * t * 0.9f));

    static void Shells(Grown g, KitRecipe r, Func<float, float, float, Vector3> P, Quaternion turn)
    {
        var line = new Vector3[31];
        for (int k = 0; k <= 30; k++) line[k] = Lies(k / 30f, 0.085f);
        g.Tube(line, _ => 0.004f, 4, (_, _) => CityLooks.OldRope);
        const int all = 17;
        for (int k = 0; k < all; k++)
        {
            var at = Lies((k + 0.5f) / all, 0.085f);
            bool last = k == all - 1;
            r.Add(SolidShape.Smooth, last ? CityLooks.OldRed : k % 3 == 1 ? CityLooks.OldBone : CityLooks.SaltWhite, P(at.x, at.y + 0.012f, at.z), new Vector3(0.036f, 0.026f, 0.028f) * (last ? 1.35f : 1f), turn * Quaternion.Euler(0f, 64f * k, 0f));
        }
    }

    static void Cord(Grown g)
    {
        Vector3 At(float t) => new(0.055f * Mathf.Sin(5f * Mathf.PI * t), 0.012f + 0.004f * Mathf.Sin(13f * t), -0.22f + 0.44f * t);
        var line = new Vector3[61];
        for (int k = 0; k <= 60; k++) line[k] = At(k / 60f);
        g.Tube(line, _ => 0.0065f, 5, (_, _) => CityLooks.OldRope);
        for (int k = 0; k < 23; k++)
        {
            var at = At((k + 0.7f) / 23.6f);
            string look = k % 7 == 6 ? CityLooks.FlameDeep : CityLooks.Rope;
            g.Tube(new[] { at + new Vector3(-0.011f, 0f, -0.006f), at, at + new Vector3(0.011f, 0f, 0.006f) }, t => 0.007f + 0.008f * Mathf.Sin(Mathf.PI * t), 6, (_, _) => look);
        }
    }

    static void Pole(KitRecipe r, Func<float, float, float, Vector3> P, bool oar, Quaternion turn)
    {
        float half = (oar ? OarLong : HookLong) * 0.5f;
        HomeParts.Bar(r, CityLooks.Pole, P(0f, 0f, -half), P(0f, 0f, half), 0.05f);
        if (oar) StiltParts.Slat(r, CityLooks.Pole, P(0f, 0f, half - 0.7f), P(0f, 0f, half), 0.16f, 0.025f, turn * Vector3.up);
        else
        {
            HomeParts.Bar(r, CityLooks.Opening, P(0f, 0f, half), P(0f, 0f, half + 0.15f), 0.022f);
            HomeParts.Bar(r, CityLooks.Opening, P(0f, 0.02f, half - 0.02f), P(0f, 0.11f, half - 0.09f), 0.022f);
        }
    }

    public const float OarLong = 2.6f, HookLong = 2.4f;

    public static void Left(KitRecipe r, Func<float, float, float, Vector3> on, Vector2 at, float turn, bool byHomes, int seed, string rag)
    {
        Vector3 along = HomeParts.Way(turn), side = HomeParts.Way(turn + 90f), middle = on(at.x, at.y, 0f);
        Vector3 G(float s, float a, float up) => on(at.x + side.x * s + along.x * a, at.y + side.z * s + along.z * a, up);
        int kind = Kind(byHomes, seed);
        r.Begin(KitPart.Plank, byHomes ? CityLooks.WornPlank : CityLooks.Damp);
        float top = middle.y + TopOf(byHomes, seed);
        if (kind is Slab or Plank)
            foreach (float a in new[] { -0.44f, 0.44f })
            {
                var g = G(0f, a, 0f);
                float under = top - 0.06f - g.y;
                HomeParts.Stone(r, new Vector3(g.x, g.y + under * 0.45f, g.z), new Vector3(0.24f, under * 0.56f, 0.2f), 40f * a + seed % 60, seed % 1000 + 3 + (int)(a * 4f), CityLooks.OldCoral);
            }
        else if (kind == Trunk) DriftTrunk(r, middle, along, side, top, seed);
        else if (kind == Cairn) FlatCairn(r, G, middle, along, top, seed);
        else Stump(r, middle, top);
        if (byHomes)
        {
            if (kind == Plank) StiltParts.Slat(r, CityLooks.WornPlank, middle + along * -0.72f + Vector3.up * (PlankTop - 0.03f), middle + along * 0.72f + Vector3.up * (PlankTop - 0.03f), 0.42f, 0.06f, Vector3.up);
            TrailPieces.Bowl(new Grown(r), new Vector3(middle.x, top, middle.z) + (kind == Plank ? along * 0.56f + side * 0.07f : along * 0.05f + side * 0.27f), 0.095f);
            return;
        }
        if (kind == Slab)
        {
            HomeParts.Stone(r, middle + Vector3.up * (StoneTop - 0.06f), new Vector3(0.36f, 0.075f, 0.66f), turn, seed % 1000 + 9, CityLooks.Damp);
            StiltParts.Slat(r, CityLooks.Damp, middle + along * -0.52f + Vector3.up * (StoneTop - 0.07f), middle + along * 0.52f + Vector3.up * (StoneTop - 0.07f), 0.4f, 0.05f, Vector3.up);
        }
        Vector3 foot = G(0.62f, 0.5f, -0.35f), head = G(0.7f, 0.56f, 1.7f);
        HomeParts.Bar(r, CityLooks.HullBleached, foot, head, 0.06f);
        TrailPieces.Cloth(new Grown(r), Vector3.Lerp(foot, head, 0.95f), side + along * 0.4f, 0.6f, 0.22f, rag, seed % 1000);
    }

    const int Slab = 0, Trunk = 1, Cairn = 2, Plank = 3, Block = 4;

    static int Kind(bool byHomes, int seed) => byHomes ? Plank + seed / 7 % 2 : seed / 7 % 3;

    public static float TopOf(bool byHomes, int seed) => Kind(byHomes, seed) switch { Slab => StoneTop, Trunk => 0.46f, Cairn => 0.4f, Plank => PlankTop, _ => 0.48f };

    static void DriftTrunk(KitRecipe r, Vector3 middle, Vector3 along, Vector3 side, float top, int seed)
    {
        var level = new Vector3(middle.x, top - 0.21f, middle.z);
        var g = new Grown(r);
        var line = new Vector3[9];
        for (int k = 0; k <= 8; k++)
        {
            float t = k / 4f - 1f;
            line[k] = level + along * (1.45f * t) + side * (0.12f * t * t) + Vector3.down * (0.07f * t * t);
        }
        g.Tube(line, t => 0.21f - 0.06f * t, 14, (_, j) => j % 3 == 1 ? CityLooks.Drift : CityLooks.HullBleached);
        foreach (float s in new[] { -1f, 1f }) g.Tube(new[] { line[7], line[7] + along * 0.3f + side * (0.32f * s) + Vector3.up * (0.16f + 0.1f * s), line[7] + along * 0.42f + side * (0.6f * s) + Vector3.up * (0.4f + 0.12f * s) }, t => 0.07f - 0.05f * t, 7, (_, _) => CityLooks.HullBleached);
        StiltParts.Slat(r, CityLooks.Drift, level + along * -0.5f + Vector3.up * 0.185f, level + along * 0.5f + Vector3.up * 0.185f, 0.26f, 0.05f, Vector3.up);
        HomeParts.Fire(r, middle + side * -1.35f, 0.7f, seed % 1000, false);
    }

    static void FlatCairn(KitRecipe r, Func<float, float, float, Vector3> G, Vector3 middle, Vector3 along, float top, int seed)
    {
        for (int ring = 0; ring < 3; ring++)
            for (int k = 0; k < 9 - 2 * ring; k++)
            {
                float a = 2f * Mathf.PI * (k + 0.5f * ring) / (9 - 2 * ring), out_ = 0.5f - 0.12f * ring;
                HomeParts.Stone(r, G(out_ * Mathf.Cos(a), out_ * Mathf.Sin(a), 0.07f + 0.115f * ring), new Vector3(0.19f, 0.1f, 0.16f), 57f * k + 20f * ring, seed % 1000 + 11 * ring + k, (k + ring) % 3 == 0 ? CityLooks.OldCoral : CityLooks.Damp);
            }
        var level = new Vector3(middle.x, top - 0.03f, middle.z);
        StiltParts.Slat(r, CityLooks.Drift, level - along * 0.4f, level + along * 0.4f, 0.4f, 0.06f, Vector3.up);
    }

    static void Stump(KitRecipe r, Vector3 middle, float top)
    {
        HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(middle.x, middle.y - 0.3f, middle.z), new Vector3(middle.x, top - 0.012f, middle.z), 0.86f);
        r.Add(SolidShape.Round, CityLooks.WornPlank, new Vector3(middle.x, top - 0.012f, middle.z), new Vector3(0.82f, 0.024f, 0.82f), Quaternion.identity);
    }

    public static (Vector3 at, Quaternion turn) OnLeft(Find find, Vector3 foot, float turn, bool byHomes, int seed)
    {
        float up = TopOf(byHomes, seed) + Thick(find) * 0.5f + (Kind(byHomes, seed) == Slab ? 0.012f : 0f);
        return (foot + Vector3.up * up + HomeParts.Way(turn) * (Kind(byHomes, seed) == Plank ? -0.12f : 0f), Quaternion.Euler(0f, turn + 8f, 0f));
    }

    public static float Thick(Find find) => find switch
    {
        Find.MarusSail => 0.221f,
        Find.Flax => 0.163f,
        Find.Torch => 0.118f,
        Find.CarvedTern => 0.106f,
        Find.WarningStick => 0.067f,
        Find.RopeFid => 0.064f,
        Find.BoatHook or Find.SpareOar => 0.05f,
        Find.KnottedWay => 0.036f,
        Find.NameBoard => 0.03f,
        _ => 0.013f,
    };

    public static (Vector3 at, Quaternion turn) OnRaft(Find find, Vector3 at, float turn, float heel)
    {
        var by = TrailPieces.RaftLies(turn, heel);
        float up = TrailPieces.RaftDeck + Thick(find) * 0.5f;
        return find == Find.BoatHook ? (at + by * new Vector3(-1.95f, up, 0.6f), by * Quaternion.Euler(0f, 4f, 0f))
            : find == Find.MarusSail ? (at + by * new Vector3(0.1f, up, -2.9f), by * Quaternion.Euler(0f, 268f, 0f))
            : (at + by * new Vector3(0.1f, up, -2.94f), by * Quaternion.Euler(0f, 70f, 0f));
    }

    public static (Vector3 at, Quaternion turn) InCanoe(Find find, Vector3 at, float turn)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        float up = TrailPieces.CanoeThwart + Thick(find) * 0.5f;
        return find == Find.SpareOar ? (at + by * new Vector3(0.12f, up, -0.6f), by * Quaternion.Euler(0f, 3f, 0f)) : (at + by * new Vector3(0f, up, 2.21f), by * Quaternion.Euler(0f, 90f, 0f));
    }
}
