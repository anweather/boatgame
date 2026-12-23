// How much of a chunk of broken rock is seen to change when it changes its fineness (#1660), for any IBrokenRock: chunks of each fineness and the finer ones they give way to, each looked at from where the change is made and from farther and nearer, eight rays to every two dots by two of a 1080 screen, painted plainly by the sun on the face and the face's own look; the share of the dots whose light changes by more than a fifth.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Pops
{
    const float Dot = 0.00107f, Seen = 0.2f;
    const int Chunks = 24, Places = 160, Each = 8;
    static readonly Vector3 sun = new Vector3(-0.55f, 0.45f, 0.7f).normalized;

    sealed class Skin
    {
        readonly Rays rays;
        readonly List<float> light = new();

        public Skin(IEnumerable<CliffPiece> pieces)
        {
            var at = new List<Vector3>();
            var tris = new List<int>();
            foreach (var part in pieces.SelectMany(p => new[] { p.rock, p.ground }))
            {
                int first = at.Count;
                foreach (var c in part.corners) at.Add(c.at);
                for (int t = 0; t < part.curtain; t += 3)
                {
                    for (int k = 0; k < 3; k++) tris.Add(first + part.tris[t + k]);
                    var look = part.corners[part.tris[t]].look;
                    float tone = look.b == CliffPiece.Column ? 0.55f + 0.75f * look.g / 255f : 0.9f + 0.18f * look.g / 255f;
                    light.Add((0.18f * tone + 0.16f * look.r / 255f) * (0.35f + 0.65f * Mathf.Max(0f, Vector3.Dot(part.Way(part.tris[t]), sun))) * (0.5f + 0.5f * look.a / 255f));
                }
            }
            rays = new Rays(at, tris, Enumerable.Range(0, light.Count).ToList());
        }

        public float Light(Vector3 eye, Vector3 way)
        {
            float far = 1e5f;
            int hit = rays.Hit(eye, way, ref far);
            return hit < 0 ? 0.6f : light[rays.mark[hit]];
        }
    }

    public static void Run(IBrokenRock rock, IReadOnlyList<float[]> asked)
    {
        for (int level = 0; level + 1 < CliffKey.Levels; level++)
        {
            var keys = rock.Chunks.At(level).Where(k => rock.Chunks.Under(k).Length > 0 && rock.Piece(k, out _) is { } p && p.rock.curtain > 60 && (p.lo.y + p.hi.y) * 0.5f > 2f).ToList();
            var some = keys.Where((_, k) => k % Math.Max(1, keys.Count / Chunks) == 0).Take(Chunks).ToList();
            var share = new float[asked[level].Length];
            var gate = new object();
            Parallel.ForEach(some, new ParallelOptions { MaxDegreeOfParallelism = 4 }, key =>
            {
                var piece = rock.Piece(key, out _);
                Skin coarse = new(new[] { piece }), fine = new(rock.Chunks.Under(key).Select(k => rock.Piece(k, out _)));
                var outward = Vector3.zero;
                for (int t = 0; t < piece.rock.curtain; t += 3) outward += piece.rock.Way(piece.rock.tris[t]);
                outward = new Vector3(outward.x, 0f, outward.z).normalized;
                if (outward == Vector3.zero) outward = Vector3.right;
                for (int d = 0; d < asked[level].Length; d++)
                {
                    float away = asked[level][d];
                    int changed = 0;
                    var middle = (piece.lo + piece.hi) * 0.5f;
                    var eye = new Vector3(middle.x, 5f, middle.z) + outward * (away + 0.5f * Mathf.Min(piece.hi.x - piece.lo.x, piece.hi.z - piece.lo.z));
                    for (int k = 0; k < Places; k++)
                    {
                        float U(int what) => Seeded.Unit(k, what, key.x * 31 + key.y * 7 + key.z, 1660);
                        int f = (int)(U(1) * (piece.rock.curtain / 3)) * 3;
                        float u = U(2), v = U(3) * (1f - u);
                        Vector3 a = piece.rock.corners[piece.rock.tris[f]].at, b = piece.rock.corners[piece.rock.tris[f + 1]].at, c = piece.rock.corners[piece.rock.tris[f + 2]].at;
                        var way = (a + (b - a) * u + (c - a) * v - eye).normalized;
                        Vector3 side = Vector3.Cross(way, Vector3.up).normalized, up = Vector3.Cross(side, way);
                        float was = 0f, now = 0f;
                        for (int e = 0; e < Each; e++)
                        {
                            var by = (way + side * (2f * Dot * (U(10 + 2 * e) - 0.5f)) + up * (2f * Dot * (U(11 + 2 * e) - 0.5f))).normalized;
                            was += coarse.Light(eye, by);
                            now += fine.Light(eye, by);
                        }
                        if (Mathf.Abs(was - now) > Seen * Mathf.Max(was, now)) changed++;
                    }
                    lock (gate) share[d] += changed / (float)Places / some.Count;
                }
            });
            Console.WriteLine($"level {level} to {level + 1}, {some.Count} chunks: {string.Join(", ", asked[level].Select((d, k) => $"{d:0} m {100f * share[k]:0}% of its dots, {100f * share[k] * 0.034f:0.0}% in a frame"))}");
        }
    }
}
