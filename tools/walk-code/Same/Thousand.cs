using System.Collections.Generic;
using UnityEngine;

// The same thousand steps for whoever runs them (.NET, the page): somebody walks through a hundred people who go round in circles, bent by SolidFolk; somebody climbs, falls and leaps over boxes by TownStride; and a talk's words are laid out by WordsLaid. Every number that comes of it is handed back, to be held against the others to the last bit.
public static class Thousand
{
    public const int Steps = 1000, People = 100;
    const float Dt = 1f / 60f;

    static readonly string[] lines =
    {
        "Take two. One is an insult.", "The rope is older than the boat, and the boat is older than me. Mind the third step!", "Have you eaten? You look like somebody who has not eaten.",
        "Up the stair, over the two bridges, and then ask again.", "No.", "A storm-lamp costs four shells; the oil is what will ruin you. My mother-in-law sells it.",
    };

    public static List<Vector3> Crowd(int step)
    {
        var all = new List<Vector3>();
        for (int k = 0; k < People; k++)
        {
            float turn = k * 0.7f + step * Dt * (0.4f + k % 5 * 0.1f), far = 0.6f + k % 10 * 0.55f;
            all.Add(new Vector3(k / 10 * 1.3f - 6f + Mathf.Sin(turn) * far, 0f, Mathf.Cos(turn) * far));
        }
        return all;
    }

    public static List<float> Walked()
    {
        var all = new List<float>();
        var at = new Vector3(-8f, 0f, 0.1f);
        for (int n = 0; n < Steps; n++)
        {
            SolidFolk.Stand(lines, Crowd(n));
            float way = Mathf.Sin(n * 0.013f) * 0.9f + (n / 400 % 2 == 0 ? 0f : Mathf.PI);
            at += SolidFolk.Step(at, new Vector3(Mathf.Cos(way), 0f, Mathf.Sin(way)) * (3f * Dt));
            all.Add(at.x);
            all.Add(at.y);
            all.Add(at.z);
        }
        SolidFolk.Forget();
        return all;
    }

    static readonly Vector3[] lows = { new(-10f, -1f, -10f), new(1f, 0f, -2f), new(1.3f, 0f, -2f), new(1.6f, 0f, -2f), new(4f, -4f, -9f) }, highs = { new(4f, 0f, 10f), new(1.3f, 0.2f, 2f), new(1.6f, 0.4f, 2f), new(3f, 0.6f, 2f), new(30f, -3f, 9f) };

    static bool Hits(Vector3 feet)
    {
        const float r = TownStride.Round;
        for (int k = 0; k < lows.Length; k++)
            if (feet.x + r > lows[k].x && feet.x - r < highs[k].x && feet.z + r > lows[k].z && feet.z - r < highs[k].z && feet.y + 1e-4f < highs[k].y && feet.y + TownStride.Tall > lows[k].y) return true;
        return false;
    }

    static Vector3 Slid(Vector3 from, Vector3 by, out bool met)
    {
        const int parts = 20;
        met = false;
        for (int i = 0; i < parts; i++)
        {
            var next = from + by / parts;
            if (Hits(next))
            {
                met = true;
                return from;
            }
            from = next;
        }
        return from;
    }

    static Vector3 Moves(Vector3 from, Vector3 by, float stepUp, out bool below, out bool above)
    {
        below = above = false;
        var up = Slid(from, Vector3.up * stepUp, out _);
        var over = Slid(up, new Vector3(by.x, 0f, by.z), out _);
        var at = Slid(over, Vector3.down * (up.y - from.y), out _);
        at = Slid(at, Vector3.up * by.y, out bool met);
        if (by.y < 0f) below = met;
        if (by.y > 0f) above = met;
        return at;
    }

    public static List<float> Strode()
    {
        var all = new List<float>();
        var stride = new TownStride(Moves);
        var at = Vector3.zero;
        float rise = 0f;
        bool air = false;
        for (int n = 0; n < Steps; n++)
        {
            float way = n < 300 ? 0f : n * 0.02f;
            stride.Steps(at, new Vector3(Mathf.Cos(way), 0f, Mathf.Sin(way)) * (1.4f * Dt), rise, air, !air && n % 170 == 90, 4.4f, Dt);
            (at, rise, air) = (stride.At, stride.Rise, stride.InAir);
            all.Add(at.x);
            all.Add(at.y);
            all.Add(at.z);
            all.Add(stride.Lift);
        }
        return all;
    }

    static float Goes(char c) => c == ' ' ? 0.28f : 0.35f + c % 7 * 0.04f;

    public static List<float> Said()
    {
        var all = new List<float>();
        for (int n = 0; n < Steps; n++)
        {
            float metres = 0.8f + n * 0.004f;
            var block = WordsLaid.Of(lines[n % lines.Length], WordsLaid.WideAt(metres), Goes, n % 2 == 1);
            var last = block.letters[block.letters.Count - 1];
            var head = new Vector3(n * 0.01f, 1.6f, metres);
            var (at, turn) = WordsLaid.Stand(head, new Vector3(0.3f, 1.55f, -0.2f), WordsLaid.LeftOf(head, Vector3.up, Vector3.forward), n * 0.005f);
            foreach (float v in new[] { block.wide, block.high, block.lines, last.x, last.y, last.word, at.x, at.y, at.z, turn.x, turn.y, turn.z, turn.w }) all.Add(v);
        }
        return all;
    }

    public static List<float> All()
    {
        var all = Walked();
        all.AddRange(Strode());
        all.AddRange(Said());
        all.AddRange(Corners.All());
        return all;
    }
}
