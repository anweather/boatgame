// A block of the hard bed that broke off and lies below a great fall (634, 646), as it is drawn: a slab of a few beds with broken corners, each bed standing out or back from the next, leaning as it fell, for River Things' wall.
using System.Collections.Generic;
using UnityEngine;

public static class GreatBlockShape
{
    const float BedOfBlock = 0.62f;

    static List<float> Levels(int salt, float half, int cut, out List<int> beds)
    {
        var all = new List<float>();
        beds = new List<int>();
        float from = -half;
        for (int bed = 0; from < half - 1e-3f; bed++)
        {
            float to = from + BedOfBlock * Mathf.Lerp(0.6f, 1.6f, RiverNoise.Hash(salt, bed, 63));
            if (to > half - 0.3f) to = half;
            for (int k = 0; k <= cut; k++)
            {
                all.Add(Mathf.Lerp(from + (bed > 0 ? GreatFallRock.Parts : 0f), to - (to < half ? GreatFallRock.Parts : 0f), k / (float)cut));
                beds.Add(bed);
            }
            from = to;
        }
        return all;
    }

    static readonly Vector2[] Plan = { new(-1f, -1f), new(1f, -1f), new(1f, 1f), new(-1f, 1f) };

    sealed class Hewn
    {
        public readonly List<Vector3> at = new();
        public readonly List<int> tris = new();
        public readonly List<float> cracks = new();
        readonly int salt, cut;
        readonly Vector3 half;
        readonly float leanX, leanZ;
        readonly List<Vector2> ring = new();
        readonly List<float> levels;
        readonly List<int> beds;

        public Hewn(int salt, Vector3 half, int cut)
        {
            (this.salt, this.half, this.cut) = (salt, half, cut);
            levels = Levels(salt, half.y, cut, out beds);
            (leanX, leanZ) = (0.7f * (Own(1, 64) - 0.5f), 0.6f * (Own(2, 64) - 0.5f));
            Ringed();
            Sides();
            End(0, -half.y, beds[0]);
            End((levels.Count - 1) * ring.Count, half.y, beds[^1]);
        }

        float Own(int k, int row) => RiverNoise.Hash(salt, k, row);

        void Ringed()
        {
            var plan = new List<Vector2>();
            for (int c = 0; c < 4; c++)
            {
                Vector2 before = Plan[(c + 3) % 4], here = Plan[c] * new Vector2(0.66f + 0.44f * Own(c, 60), 0.66f + 0.44f * Own(c, 61)), after = Plan[(c + 1) % 4];
                float off = Own(c, 62) < 0.6f ? 0.12f + 0.35f * Own(c, 59) : 0.03f;
                plan.Add(Vector2.Lerp(here, before, off * 0.5f));
                plan.Add(Vector2.Lerp(here, after, off * 0.7f * (0.4f + Own(c, 58))));
            }
            for (int c = 0; c < plan.Count; c++)
            {
                Vector2 a = plan[c], b = plan[(c + 1) % plan.Count];
                int parts = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude * cut));
                for (int k = 0; k < parts; k++) ring.Add(Vector2.Lerp(a, b, k / (float)parts));
            }
        }

        Vector3 Out(Vector2 p, float y, int bed)
        {
            float stands = 1f + 0.16f * (Own(bed, 66) - 0.6f) - 0.06f * Mathf.Abs(y / half.y), broken = Own(bed, 57) < 0.35f && p.x * (Own(bed, 56) - 0.5f) > 0.1f ? 0.82f : 1f;
            var q = new Vector3(p.x * half.x * stands * broken + leanX * y, y, p.y * half.z * stands + leanZ * y);
            return q + new Vector3(p.x, 0f, p.y).normalized * (0.05f * RiverNoise.At(salt + 6, q.x * 1.9f + q.y, q.z * 1.9f - q.y));
        }

        void Sides()
        {
            int many = ring.Count;
            for (int l = 0; l < levels.Count; l++)
            {
                bool parts = l > 0 && beds[l - 1] != beds[l] || l + 1 < levels.Count && beds[l + 1] != beds[l];
                foreach (var p in ring)
                {
                    at.Add(Out(p, levels[l], beds[l]));
                    cracks.Add(parts ? 0.6f : 0f);
                }
            }
            for (int k = 0; k < (levels.Count - 1) * many; k++)
            {
                int next = k % many == many - 1 ? k + 1 - many : k + 1;
                tris.AddRange(new[] { k, k + many, next, next, k + many, next + many });
            }
        }

        void End(int before, float y, int bed)
        {
            bool top = y > 0f;
            int many = ring.Count;
            for (int into = 1; into <= cut + 1; into++)
            {
                int from = at.Count;
                bool middle = into == cut + 1;
                for (int k = 0; k < (middle ? 1 : many); k++)
                {
                    var q = Out(middle ? Vector2.zero : ring[k] * (1f - into / (cut + 1f)), y, bed);
                    if (top) q.y += 0.11f * RiverNoise.At(salt + 8, q.x * 1.1f, q.z * 1.1f) + 0.12f * (Own(3, 64) - 0.5f) * q.x;
                    at.Add(q);
                    cracks.Add(0f);
                }
                for (int k = 0; k < many; k++) Joined(before + k, before + (k + 1) % many, middle ? from : from + k, middle ? from : from + (k + 1) % many, top);
                before = from;
            }
        }

        void Joined(int a, int b, int c, int d, bool top)
        {
            tris.AddRange(top ? new[] { a, c, b } : new[] { a, b, c });
            if (c != d) tris.AddRange(top ? new[] { b, c, d } : new[] { b, d, c });
        }
    }

    public static void Into(RiverPieces.Piece piece, GreatFall fall, in RiverLies s, int cut)
    {
        var half = new Vector3(s.size.x * 0.5f, s.size.y * 0.52f, s.size.z * 0.46f);
        var hewn = new Hewn(s.salt, half, cut);
        float turn = s.turn * 6.2831853f, co = Mathf.Cos(turn), si = Mathf.Sin(turn), tips = 0.62f * (RiverNoise.Hash(s.salt, 5, 64) - 0.35f), leans = 0.44f * (RiverNoise.Hash(s.salt, 6, 64) - 0.5f), tone = RiverNoise.Hash(s.salt, 3, 5), level = s.level;
        var at = new Vector3[hewn.at.Count];
        for (int k = 0; k < at.Length; k++)
        {
            var v = hewn.at[k];
            v.y += v.x * tips + v.z * leans;
            at[k] = new Vector3(v.x * co - v.z * si, v.y, v.x * si + v.z * co) + s.at;
        }
        GreatFallShape.Creased(at, hewn.tris, (k, n) =>
        {
            var local = fall.In(new Vector2(at[k].x, at[k].z));
            float off = new Vector2(Mathf.Max(Mathf.Abs(local.x) - fall.fall.half, 0f), Mathf.Max(local.y - 3f, 0f)).magnitude, up = at[k].y - level;
            piece.at.Add(at[k]);
            piece.normal.Add(n);
            piece.tint.Add(new Vector4(tone, 0f, hewn.cracks[k], RiverThings.Great));
            piece.more.Add(new Vector4(Mathf.Lerp(0.35f, 1f, 0.5f + 0.5f * n.y) * Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(up / 0.8f)), 0f, Mathf.Clamp01(0.42f + 0.5f * n.y + RiverNoise.Ease(9f, 2f, off) * 0.35f) * RiverNoise.Ease(0.1f, 0.5f, up), Mathf.Max(RiverNoise.Ease(0.3f, 0.05f, up), 0.7f * RiverNoise.Ease(5f, 1f, off))));
            return piece.at.Count - 1;
        }, piece.tris);
    }
}
