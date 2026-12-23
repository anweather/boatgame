// Experiment #1339's thunder made from the bolt itself: a crooked channel from the ground up into the cloud and along it, with a few side branches, all from the strike's seed (Seeded, D2); each few metres of it sends a short N-shaped pressure wave that reaches the ear after its own distance over the speed of sound, three or four return strokes along the same channel; where the channel runs across the line of sight many arrive at once and the roll swells into a lump; each wave is dulled by the air it crossed, and from afar the low part of the channel is hidden by the sound bending upward, so far thunder builds later and duller.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class ThunderTrial
{
    public const float SoundSpeed = 343f, Step = 4f, Longest = 22f;
    const int Rate = Noise.Rate, Seed = 1339;

    public readonly struct Piece
    {
        public readonly Vector3 at;
        public readonly float length, weight;

        public Piece(Vector3 at, float length, float weight)
        {
            this.at = at;
            this.length = length;
            this.weight = weight;
        }
    }

    public static List<Piece> Channel(float distance, int strike)
    {
        var pieces = new List<Piece>();
        float bearing = Unit(strike, 0, 0) * 2f * Mathf.PI;
        var ground = new Vector3(Mathf.Cos(bearing), 0f, Mathf.Sin(bearing)) * distance;
        float top = 3500f + 1500f * Unit(strike, 0, 1);
        var heading = Vector3.up;
        var at = ground;
        int n = 0;
        var forks = new List<(Vector3 from, Vector3 heading)>();
        while (at.y < top && n < 4000)
        {
            heading = Bend(heading, strike, n, 1, Vector3.up, 0.35f);
            var next = at + heading * Step;
            pieces.Add(new Piece((at + next) * 0.5f, Step, 1f));
            at = next;
            if (Unit(strike, n, 9) < 0.004f) forks.Add((at, Bend(heading, strike, n, 10, Vector3.down, 1.2f)));
            n++;
        }
        int inCloud = 2 + (int)(Unit(strike, 1, 0) * 2f);
        for (int arm = 0; arm < inCloud; arm++)
        {
            float way = Unit(strike, 1, arm + 1) * 2f * Mathf.PI;
            var along = new Vector3(Mathf.Cos(way), 0f, Mathf.Sin(way));
            float reach = 3000f + 4000f * Unit(strike, 2, arm);
            Walk(pieces, at, along, reach, strike, 10000 * (arm + 1), along, 0.25f, 0.9f);
        }
        for (int f = 0; f < forks.Count; f++)
            Walk(pieces, forks[f].from, forks[f].heading, 200f + 1300f * Unit(strike, 3, f), strike, 50000 + 5000 * f, Vector3.down, 0.3f, 0.3f);
        return pieces;
    }

    static void Walk(List<Piece> pieces, Vector3 from, Vector3 heading, float reach, int strike, int salt, Vector3 toward, float pull, float weight)
    {
        var at = from;
        for (int k = 0; k * Step < reach; k++)
        {
            heading = Bend(heading, strike, salt + k, 2, toward, pull);
            if (at.y + heading.y * Step < 50f) heading.y = Mathf.Abs(heading.y);
            var next = at + heading * Step;
            pieces.Add(new Piece((at + next) * 0.5f, Step, weight));
            at = next;
        }
    }

    static Vector3 Bend(Vector3 heading, int strike, int i, int salt, Vector3 toward, float pull)
    {
        var kick = new Vector3(Unit(strike, i, salt * 3) - 0.5f, Unit(strike, i, salt * 3 + 1) - 0.5f, Unit(strike, i, salt * 3 + 2) - 0.5f);
        return (heading + kick * 0.6f + toward * pull * 0.08f).normalized;
    }

    static float Unit(int strike, int i, int k) => Seeded.Unit(Seed, strike, i, k);

    public static float Hidden(float distance, float height, float across)
    {
        float shadowFrom = Mathf.Clamp01((distance - 2000f) / 6000f) * 6f * Mathf.Deg2Rad;
        if (shadowFrom <= 0f) return 1f;
        float rise = Mathf.Atan2(height, Mathf.Max(across, 1f));
        return Mathf.SmoothStep(0.05f, 1f, Mathf.InverseLerp(0.5f * shadowFrom, 1.5f * shadowFrom, rise));
    }

    public static float Dulled(float metres) => 200f + 8000f * Mathf.Exp(-metres / 1500f);

    public static float[] Roll(float distance, int strike)
    {
        var pieces = Channel(distance, strike);
        int strokes = 3 + (int)(Unit(strike, 4, 0) * 2f);
        var strokeAt = new float[strokes];
        var strokeWeight = new float[strokes];
        for (int s = 0; s < strokes; s++)
        {
            strokeAt[s] = s == 0 ? 0f : strokeAt[s - 1] + 0.04f + 0.05f * Unit(strike, 4, s + 1);
            strokeWeight[s] = s == 0 ? 1f : 0.35f + 0.3f * Unit(strike, 5, s);
        }
        float first = float.MaxValue;
        foreach (var p in pieces) first = Mathf.Min(first, p.at.magnitude / SoundSpeed);
        float begin = first - 0.05f;
        int n = (int)(Longest * Rate);
        var waves = new float[n];
        var reach = new float[n];
        foreach (var p in pieces)
        {
            float r = p.at.magnitude;
            float across = new Vector2(p.at.x, p.at.z).magnitude;
            float loud = p.length * p.weight / r * Hidden(distance, p.at.y, across);
            float half = 0.0012f * Mathf.Pow(1f + r / 1000f, 0.25f);
            int width = Mathf.Max(2, (int)(2f * half * Rate));
            for (int s = 0; s < strokes; s++)
            {
                int start = (int)((r / SoundSpeed + strokeAt[s] - begin) * Rate);
                if (start < 0 || start + width >= n) continue;
                float a = loud * (s == 0 || p.weight >= 1f ? strokeWeight[s] : 0f);
                if (a == 0f) continue;
                for (int i = 0; i < width; i++) waves[start + i] += a * (1f - 2f * i / (float)width);
            }
        }
        var data = new float[n];
        float low1 = 0f, low2 = 0f, high = 0f, peak = 1e-9f;
        float hp = Noise.Pass(25f);
        for (int i = 0; i < n; i++)
        {
            float metres = (begin + i / (float)Rate) * SoundSpeed;
            float k = Noise.Pass(Dulled(metres));
            low1 += (waves[i] - low1) * k;
            low2 += (low1 - low2) * k;
            high += (low2 - high) * hp;
            float tail = Mathf.Clamp01((n - i) / (Rate * 1.5f));
            data[i] = (low2 - high) * tail;
            peak = Mathf.Max(peak, Mathf.Abs(data[i]));
        }
        for (int i = 0; i < n; i++) data[i] *= 0.9f / peak;
        return data;
    }
}
