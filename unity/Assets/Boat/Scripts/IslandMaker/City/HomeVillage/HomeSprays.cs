using System;
using UnityEngine;

// The home village's leaves as sprays with a drawn edge (#1709, -cut-leaves): the flame tree's crown, a bush and a taro plant out of a few bent pieces each (World/CutLeaves.cs says how a corner names its place on the sheet), in place of a card a leaf. A piece is two four-sided faces folded across its middle, so it is never seen edge on all at once, cut close to its picture so little empty air is drawn; its corners are lit by the crown they are part of, not by the piece's own face, and say how much sky reaches them and how loosely they hang.
public static class HomeSprays
{
    public const int PerClump = 26, PerFarClump = 9, PerBush = 15, FarBush = 5;

    static float U(int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(1709, k, salt);

    static void Piece(GrownSkin g, LeafSpray spray, Vector3 foot, Vector3 way, Vector3 face, float length, float wide, float fold, float loose, Func<Vector3, (Vector3 n, float open)> lit)
    {
        way = way.normalized;
        var side = Vector3.Cross(way, face).normalized;
        var up = Vector3.Cross(side, way);
        int first = g.vertices.Count;
        for (int j = 0; j < CutLeaves.Rows.Length; j++)
            foreach (float s in new[] { -1f, 1f })
            {
                float v = CutLeaves.Rows[j], half = CutLeaves.HalfWide[j];
                var p = foot + way * (length * v) + side * (s * half * wide) + up * (fold * length * (1f - Mathf.Abs(2f * v - 1f)));
                var (n, open) = lit(p);
                g.vertices.Add(p);
                g.normals.Add(n);
                GrownSkin.Lay(g.uvs, g.vertices.Count - 1, CutLeaves.Corner(spray, 0.5f + s * half, v, open, loose * (0.25f + 0.75f * v)));
            }
        foreach (int i in new[] { 0, 1, 3, 0, 3, 2, 2, 3, 5, 2, 5, 4 }) g.triangles.Add(first + i);
    }

    static GrownSkin Skin(KitRecipe r, GrownShown shown) => new Grown(r) { shown = shown }.Of(CityLooks.CutSpray);

    public static void Clump(KitRecipe r, HomeFlameTree.Clump clump, int c, HomeStorm storm)
    {
        (Vector3, float) Lit(Vector3 p)
        {
            var own = p - clump.at;
            var round = new Vector3(own.x / clump.size.x, own.y / clump.size.y, own.z / clump.size.z);
            var whole = new Vector3(p.x / HomeFlameTree.Spread, (p.y - HomeFlameTree.Under) / (HomeFlameTree.High - HomeFlameTree.Under), p.z / HomeFlameTree.Spread);
            float outer = Mathf.Clamp01(new Vector2(whole.x, whole.z).magnitude), high = Mathf.Clamp01(0.5f + 0.5f * round.y), rise = p.y - HomeFlameTree.CrownAt(outer * HomeFlameTree.Spread);
            var n = (new Vector3(whole.x * 0.75f, 0.45f, whole.z * 0.75f) + new Vector3(round.x * 0.5f, round.y * 0.55f, round.z * 0.5f)).normalized;
            return (n, Mathf.Clamp01(0.16f + 0.5f * high + 0.3f * Mathf.Clamp01(1f + rise / 2.6f) + 0.22f * outer * outer));
        }
        foreach (bool near in new[] { true, false })
        {
            var g = Skin(r, near ? GrownShown.Whole : GrownShown.Plain);
            int count = near ? PerClump : PerFarClump;
            for (int k = 0; k < count; k++)
            {
                int own = c * 100 + k + (near ? 0 : 50);
                if (storm.Fallen > 0f && U(own, 8301) < 0.3f) continue;
                float a = k * 2.39996f + 6.283f * U(c, 8303) + 0.5f * U(own, 8305), up = Mathf.Lerp(-0.55f, 0.95f, (k + 0.5f) / count), round = Mathf.Sqrt(Mathf.Max(0f, 1f - up * up)), deep = near && k % 4 == 0 ? 0.1f : 0.34f + 0.3f * U(own, 8307);
                var out_ = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                var at = clump.at + new Vector3(out_.x * round * clump.size.x * deep, up * clump.size.y * (near ? 0.72f : 0.4f), out_.z * round * clump.size.z * deep);
                float steep = Mathf.Lerp(0.02f, 1.15f, U(own, 8309)) - (up < 0f ? 0.5f : 0f), length = (near ? 2.15f : 3.7f) * (0.8f + 0.4f * U(own, 8311));
                var way = out_ + Vector3.up * steep + new Vector3(U(own, 8313) - 0.5f, 0f, U(own, 8315) - 0.5f) * 0.7f;
                var face = Vector3.up + out_ * 0.45f + new Vector3(U(own, 8317) - 0.5f, 0f, U(own, 8319) - 0.5f) * 1.5f;
                float kept = storm.Fallen > 0f ? HomeFlameTree.FlowersKept : 0.97f, pick = U(own, 8321);
                var spray = up < (near ? -0.3f : -2f) || pick > kept ? LeafSpray.Fronds : pick < kept * 0.72f ? LeafSpray.Flowers : LeafSpray.FlowersGold;
                Piece(g, spray, at - way.normalized * (length * 0.18f), way, face, length, length * 1.02f, near ? 0.09f : 0.05f, 0.5f + 0.5f * U(own, 8323), Lit);
            }
        }
    }

    public static bool Bush(KitRecipe r, Vector3 foot, Vector3 size, string flower, int seed)
    {
        var bare = flower == CityLooks.FlameGold ? LeafSpray.BroadGold : flower == CityLooks.Coral ? LeafSpray.BroadCoral : LeafSpray.Broad;
        var middle = foot + Vector3.up * (size.y * 0.4f);
        (Vector3, float) Lit(Vector3 p)
        {
            var round = new Vector3((p.x - middle.x) / size.x, (p.y - middle.y) / size.y, (p.z - middle.z) / size.z) * 2f;
            return ((round * 0.8f + Vector3.up * 0.55f).normalized, Mathf.Clamp01(0.2f + 0.3f * Mathf.Clamp01((p.y - foot.y) / size.y) + 0.5f * Mathf.Min(1.1f, round.magnitude)));
        }
        foreach (bool near in new[] { true, false })
        {
            var g = Skin(r, near ? GrownShown.Whole : GrownShown.Plain);
            int count = near ? PerBush : FarBush;
            for (int k = 0; k < count; k++)
            {
                int own = seed * 64 + k + (near ? 0 : 40);
                float a = k * 2.39996f + 6.283f * U(seed, 8331), up = Mathf.Lerp(0.12f, 1.45f, Mathf.Pow((k + 0.5f) / count, 0.9f));
                var way = new Vector3(Mathf.Cos(a) * Mathf.Cos(up) * size.x, Mathf.Sin(up) * size.y * 1.15f, Mathf.Sin(a) * Mathf.Cos(up) * size.z);
                float length = Mathf.Lerp(0.6f, way.magnitude * 0.74f, 0.75f) * (0.86f + 0.3f * U(own, 8333)) * Mathf.Min(1f, size.y * 2f);
                var face = Vector3.Cross(way, new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a))) * -1f + new Vector3(U(own, 8335) - 0.5f, U(own, 8337) - 0.2f, U(own, 8339) - 0.5f) * way.magnitude;
                if (face.y < 0f) face = -face;
                var from = foot + new Vector3(way.x, 0f, way.z) * (0.1f + 0.12f * U(own, 8341)) + Vector3.up * (size.y * (0.02f + 0.16f * U(own, 8343)));
                Piece(g, bare != LeafSpray.Broad && k % 3 == 2 ? LeafSpray.Broad : bare, from, way, face, length, length * (near ? 1f : 1.25f), 0.12f, 0.35f + 0.4f * U(own, 8345), Lit);
            }
        }
        return bare != LeafSpray.Broad || flower == null;
    }

    public static void Taro(GrownSkin g, Vector3 top, Vector3 way, float length, float turned, int k)
    {
        way = way.normalized;
        var side = Vector3.Cross(way, Vector3.up).normalized;
        var up = Vector3.Cross(side, way).normalized;
        var spray = k % 5 == 3 ? LeafSpray.TaroTorn : LeafSpray.Taro;
        int first = g.vertices.Count;
        foreach (var (across, along, lift) in CutLeaves.TaroCorners)
        {
            var p = top + side * (across * length) - way * (along * length) + up * (lift * length) + Vector3.up * (turned * across * length);
            g.vertices.Add(p);
            g.normals.Add((up * 0.8f + Vector3.up * 0.3f - side * (across * 1.5f)).normalized);
            GrownSkin.Lay(g.uvs, g.vertices.Count - 1, CutLeaves.Corner(spray, CutLeaves.TaroMiddle + across, CutLeaves.TaroHeld + along, (0.4f + 0.55f * U(k, 8351)) * (1f - 0.35f * Mathf.Max(0f, along)), 0.2f + 0.8f * Mathf.Abs(along)));
        }
        g.triangles.AddRange(Array.ConvertAll(CutLeaves.TaroFaces, i => first + i));
    }
}
