// The castle island's own sounds mixed as they fall on somebody's ears (#1823), for a first listen without Unity: the game's rules (CastleHeard) and recipes (CastleRecipes), each sound fallen off by its distance and leaned to its side; without the sea, the wind, the hills' and the walls' dulling the game adds.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class ByEar
{
    public static void Write(string file, float hour, float seconds, float wind, Vector3 ear)
    {
        var heard = new CastleHeard(new CastleIsle());
        var clips = CastleRecipes.All.ToDictionary(r => r.recipe.name, r => r.recipe.Once());
        var all = new List<CastleHeard.Heard>();
        int n = (int)((seconds + 6f) * Noise.Rate);
        var left = new float[n];
        var right = new float[n];
        for (double t = 0; t < seconds; t += 0.1)
        {
            all.Clear();
            float h = hour + (float)(t / GameDay.Seconds * 24.0);
            heard.Now(5000 + t, 5000.1 + t, h, h + (float)(0.1 / GameDay.Seconds * 24.0), ear, wind, all);
            foreach (var s in all)
            {
                var way = s.at - ear;
                float far = way.magnitude, loud = s.loud * Mathf.Min(1f, s.near / Mathf.Max(far, 0.1f)) * Mathf.Clamp01((s.far - far) / (s.far * 0.3f)), side = 0.45f * way.x / Mathf.Max(far, 0.1f);
                var clip = clips[s.name];
                int from = (int)((t + s.late) * Noise.Rate);
                for (int i = 0; i + from < n && i * s.pitch < clip.Length - 1; i++)
                {
                    float at = i * s.pitch, x = Mathf.Lerp(clip[(int)at], clip[(int)at + 1], at - (int)at) * loud;
                    left[from + i] += x * (0.7f - side);
                    right[from + i] += x * (0.7f + side);
                }
            }
        }
        using var to = new BinaryWriter(File.Create(file));
        to.Write("RIFF".ToCharArray());
        to.Write(36 + n * 4);
        to.Write("WAVEfmt ".ToCharArray());
        to.Write(16);
        to.Write((short)1);
        to.Write((short)2);
        to.Write(Noise.Rate);
        to.Write(Noise.Rate * 4);
        to.Write((short)4);
        to.Write((short)16);
        to.Write("data".ToCharArray());
        to.Write(n * 4);
        for (int i = 0; i < n; i++)
            foreach (float x in new[] { left[i], right[i] }) to.Write((short)(32000f * (float)Math.Tanh(x * 1.3f)));
        Console.WriteLine($"{file}: {seconds} s from {hour} h");
    }
}
