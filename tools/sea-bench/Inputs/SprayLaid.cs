using System;
using System.Collections.Generic;
using UnityEngine;

// The spray off the crests as the sea bench draws it: the game's own SprayFlecks thrown from the bench's waves through the seconds before the picture, each speck then moved, grown, faded and laid as a square before the eye or stretched along its flight as Spray.cs asks Unity's particle systems to (Systems says those numbers again; the tests hold them to the game's). A speck's corners carry its alpha, its own fixed number and its age, for spray.hlsl.
public sealed class SprayLaid : ISprayedSea, ISprayDrawn
{
    public const float Step = 1f / 30f, Longest = 3f;

    public readonly struct Kind
    {
        public readonly string name;
        public readonly bool stretched, fades;
        public readonly float falls, velocityScale, lengthScale, grownFrom, grownTo;

        public Kind(string name, bool stretched, bool fades, float falls, float velocityScale, float lengthScale, float grownFrom, float grownTo)
        {
            this.name = name;
            this.stretched = stretched;
            this.fades = fades;
            this.falls = falls;
            this.velocityScale = velocityScale;
            this.lengthScale = lengthScale;
            this.grownFrom = grownFrom;
            this.grownTo = grownTo;
        }
    }

    struct Speck
    {
        public Vector3 at, velocity;
        public float age, life, size, alpha, own;
    }

    readonly SeaWaves waves;
    readonly double originX, originZ;
    readonly Func<Vector3, float> gust;
    readonly Kind[] kinds;
    readonly List<Speck>[] specks;
    int thrown;

    public static Kind[] Kinds(bool torn) => new Kind[]
    {
        torn ? new("puffs", true, true, SprayTorn.PuffFalls, SprayTorn.PuffStretch, 1f, SprayTorn.PuffFrom, SprayTorn.PuffTo) : new("spray", false, true, 0.7f, 0f, 0f, 0.45f, 1f),
        new("rain", false, false, 0f, 0f, 0f, 1f, 1f),
        new("sheets", false, false, 0f, 0f, 0f, 1f, 1f),
        new("drift", true, true, 0.6f, 0.09f, 1f, 1f, 1f),
        new("torn", true, true, 0.7f, 0.09f, 1f, 1f, 1f),
        new(torn ? "veils" : "mist", true, true, 0.03f, 0.25f, 1.2f, 0.5f, 1.6f),
    };

    public SprayLaid(SeaWaves waves, double originX, double originZ, Func<Vector3, float> gust, bool torn)
    {
        this.waves = waves;
        this.originX = originX;
        this.originZ = originZ;
        this.gust = gust;
        kinds = Kinds(torn);
        specks = Array.ConvertAll(kinds, _ => new List<Speck>());
    }

    public float Gust(Vector3 at) => gust(at);
    public float UndrawnHeight(Vector3 at) => 0f;

    public float UndrawnMost(Vector3 eye, float within) => 0f;
    public void BreakingMany(Vector3[] at, int n, float[] into) => Array.Clear(into, 0, n);

    public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        for (int i = 0; i < n; i++) (height[i], velocity[i]) = waves.Sample(new Vector2((float)(places[i].x - originX), (float)(places[i].z - originZ)));
    }

    public void Emit(int system, Vector3 at, Vector3 velocity, float life, float size, float alpha, float rotation) =>
        specks[system].Add(new Speck { at = at, velocity = velocity, life = life, size = size, alpha = alpha, own = Mathf.Repeat(++thrown * 0.618034f, 1f) });

    public void Run(SprayFlecks flecks, Vector3 eye, Vector3 wind, float strength, double world, float seconds)
    {
        int steps = Mathf.RoundToInt(seconds / Step);
        for (int n = steps - 1; n >= 0; n--)
        {
            for (int k = 0; k < kinds.Length; k++)
                for (int i = specks[k].Count - 1; i >= 0; i--)
                {
                    var s = specks[k][i];
                    s.age += Step;
                    s.velocity += Vector3.down * (9.81f * kinds[k].falls * Step);
                    s.at += s.velocity * Step;
                    if (s.age < s.life) specks[k][i] = s;
                    else specks[k].RemoveAt(i);
                }
            waves.Advance(world - n * (double)Step, originX, originZ);
            flecks.Crests(this, this, 0f, eye, wind * gust(eye), strength, waves.SignificantHeight, Step);
        }
    }

    static float Faded(float t) => t < 0.12f ? t / 0.12f : t < 0.5f ? Mathf.Lerp(1f, 0.6f, (t - 0.12f) / 0.38f) : 0.6f * (1f - (t - 0.5f) / 0.5f);

    public (string name, float[] corners, int[] triangles)[] Laid(Vector3 eye, Vector3 ahead)
    {
        var made = new List<(string, float[], int[])>();
        Vector3 right = Vector3.Cross(Vector3.up, ahead).normalized, up = Vector3.Cross(ahead, right);
        for (int k = 0; k < kinds.Length; k++)
        {
            if (specks[k].Count == 0) continue;
            var kind = kinds[k];
            var far = new List<Speck>(specks[k]);
            far.Sort((a, b) => (b.at - eye).sqrMagnitude.CompareTo((a.at - eye).sqrMagnitude));
            var corners = new List<float>();
            var triangles = new List<int>();
            foreach (var s in far)
            {
                float t = s.age / s.life, size = s.size * Mathf.Lerp(kind.grownFrom, kind.grownTo, t), alpha = s.alpha * (kind.fades ? Faded(t) : 1f);
                Vector3 x = right * size, y = up * size, middle = s.at;
                if (kind.stretched)
                {
                    var way = s.velocity.normalized;
                    float longer = size * kind.lengthScale + s.velocity.magnitude * kind.velocityScale;
                    x = way * longer;
                    y = Vector3.Cross((s.at - eye).normalized, way).normalized * size;
                    middle -= way * ((longer - size) * 0.5f);
                }
                int first = corners.Count / 8;
                foreach (var (u, v) in new[] { (0f, 0f), (1f, 0f), (1f, 1f), (0f, 1f) })
                {
                    var p = middle + x * (u - 0.5f) + y * (v - 0.5f);
                    corners.AddRange(new[] { p.x, p.y, p.z, alpha, s.own, t, u, v });
                }
                triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }
            made.Add((kind.name, corners.ToArray(), triangles.ToArray()));
        }
        return made.ToArray();
    }
}
