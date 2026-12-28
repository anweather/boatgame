// The white birds of a great cliff (#1660), hundreds of them, each no more than a pair of wings: some sit on its ledges, the others turn before its face in rings of their own, thick by the lowest ledges and ever fewer upward, at their true size, for it is by them that an eye reads how high the rock stands. Where each is at a moment is a plain sum of the clock (At), said again by Shaders/CliffBirds.shader, so all of them are one mesh and one draw. The kinds that fish, roost and are hunted are the colonies' (Colony), not these.
using System.Collections.Generic;
using UnityEngine;

public static class CliffBirds
{
    public struct Bird
    {
        public Vector3 middle, outward;
        public float wide, phase, size;
        public int rounds;
        public bool Sits => wide <= 0f;
    }

    public sealed class Piece
    {
        public Vector3[] middle, outward;
        public Vector2[] corner;
        public Vector4[] ring;
        public int[] tris;
    }

    public const float Period = 3600f, Shallow = 0.5f, Rises = 2.6f, Off = 5f, Speed = 11f, Lowest = 11f, Thins = 62f, Highest = 235f, Least = 0.85f, Most = 1.25f, ShownWithin = 2600f, Beat = 9f, Stroke = 0.45f, Sat = 0.44f, Level = 0.77f, Banked = 0.64f, SeenAt = 0.0024f, SeenMost = 3f, SeaSide = -140f;
    public const int Flying = 2300, Sitting = 1500, Tries = 160000, Each = 6;
    const int Salt = 16680;

    static float U(int k, int what) => Seeded.Unit(Salt, k, what);

    public static List<Bird> Of(DoorRock rock)
    {
        var ledges = new List<Vector3>();
        foreach (var (at, _) in rock.Ledges())
            if (at.y > Lowest && at.y < Highest && Outward(rock, at, out _)) ledges.Add(at);
        var all = new List<Bird>();
        int flying = 0, sitting = 0;
        for (int k = 0; k < Tries && ledges.Count > 0 && (flying < Flying || sitting < Sitting); k++)
        {
            var at = ledges[(int)(U(k, 1) * (ledges.Count - 0.001f))];
            if (U(k, 2) > Crowded(at)) continue;
            Outward(rock, at, out var outward);
            bool sits = U(k, 3) < Sitting / (float)(Sitting + Flying);
            if (sits ? sitting++ >= Sitting : flying++ >= Flying) continue;
            float size = Mathf.Lerp(Least, Most, U(k, 4));
            if (sits)
            {
                var along = new Vector3(-outward.z, 0f, outward.x);
                all.Add(new Bird { middle = at + along * (U(k, 5) - 0.5f) + Vector3.up * (0.4f * Sat), outward = outward, size = size, phase = U(k, 6) });
                continue;
            }
            float wide = Mathf.Lerp(9f, 46f, U(k, 5) * U(k, 7));
            int rounds = Mathf.Max(1, Mathf.RoundToInt(Period * Speed * Mathf.Lerp(0.8f, 1.2f, U(k, 8)) / (6.2832f * wide)));
            all.Add(new Bird { middle = at + outward * (Off + Shallow * wide + 14f * U(k, 9)) + Vector3.up * (10f * U(k, 10) - 2f), outward = outward, wide = wide, phase = U(k, 6), size = size, rounds = U(k, 11) < 0.5f ? rounds : -rounds });
        }
        return all;
    }

    public static float Crowded(Vector3 at) => Mathf.Exp(-(at.y - Lowest) / Thins) * Mathf.Clamp01(3.2f * BrokenCliffs.Noise(at.x / 57f + at.y / 110f, at.z / 57f, 61) - 0.35f) * (at.x < SeaSide ? 1f : 0.3f);

    static bool Outward(DoorRock rock, Vector3 at, out Vector3 outward)
    {
        const float Reach = 9f;
        outward = Vector3.zero;
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            rock.Ground(new Vector2(at.x, at.z) + way * Reach, out float height, out _);
            outward += new Vector3(way.x, 0f, way.y) * (at.y - Mathf.Clamp(height, at.y - 40f, at.y + 40f));
        }
        if (outward.magnitude < 12f) return false;
        outward = outward.normalized;
        return true;
    }

    public static Vector3 At(in Bird b, float clock, out Vector3 ahead)
    {
        var along = new Vector3(-b.outward.z, 0f, b.outward.x);
        if (b.Sits)
        {
            ahead = b.outward;
            return b.middle;
        }
        float turn = 6.2832f * (b.phase + b.rounds * (clock / Period) - Mathf.Floor(b.rounds * (clock / Period))), c = Mathf.Cos(turn), s = Mathf.Sin(turn);
        ahead = ((along * -s + b.outward * (Shallow * c)) * Mathf.Sign(b.rounds)).normalized;
        return b.middle + along * (b.wide * c) + b.outward * (Shallow * b.wide * s) + Vector3.up * (Rises * Mathf.Sin(2f * turn + 6.2832f * b.phase));
    }

    public static float Grown(float away) => Mathf.Clamp(away * SeenAt, 1f, SeenMost);

    public static void Wings(in Bird b, float clock, Vector3 eye, Vector3[] into)
    {
        var at = At(b, clock, out var ahead);
        var right = new Vector3(ahead.z, 0f, -ahead.x);
        float size = b.size < 0f ? -b.size : b.size * Grown((at - eye).magnitude);
        if (!b.Sits) right = right * Level + Vector3.up * (-Banked * Mathf.Sign(b.rounds));
        for (int k = 0; k < Each; k++)
        {
            var c = Corners[k];
            if (b.Sits) into[k] = at + (right * (0.45f * c.x) + Vector3.up * c.y) * (Sat * size);
            else into[k] = at + (right * (0.5f * c.x) + ahead * (0.42f * c.y) + Vector3.up * (Mathf.Abs(c.x) * Stroke * 0.5f * Mathf.Sin(Beat * clock + 40f * b.phase) * Mathf.Clamp01(3f * Mathf.Sin(0.7f * clock + 90f * b.phase)))) * size;
        }
    }

    public static readonly Vector2[] Corners = { new(0f, 0.62f), new(0f, -0.38f), new(-0.42f, 0.36f), new(-1f, -0.24f), new(0.42f, 0.36f), new(1f, -0.24f) };
    public static readonly int[] Faces = { 0, 2, 1, 2, 3, 1, 0, 1, 4, 4, 1, 5 };

    public static Piece Laid(List<Bird> birds)
    {
        int n = birds.Count, all = Faces.Length;
        var p = new Piece { middle = new Vector3[Each * n], outward = new Vector3[Each * n], corner = new Vector2[Each * n], ring = new Vector4[Each * n], tris = new int[all * n] };
        for (int b = 0; b < n; b++)
        {
            for (int k = 0; k < Each; k++)
            {
                p.middle[Each * b + k] = birds[b].middle;
                p.outward[Each * b + k] = birds[b].outward;
                p.corner[Each * b + k] = Corners[k];
                p.ring[Each * b + k] = new Vector4(birds[b].wide, birds[b].phase, birds[b].rounds, birds[b].size);
            }
            for (int t = 0; t < all; t++) p.tris[all * b + t] = Each * b + Faces[t];
        }
        return p;
    }
}
