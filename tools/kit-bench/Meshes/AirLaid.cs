// The flames and the smoke of a scene as cards for the kit bench, a set a frame, laid by the game's own numbers (World/FireOption.Bonfire and Licks, Land/VillageFires.Smoke) with a hash in place of Unity's particles: three broad flames and five quick licks on each fire, a puff of smoke at a time from each hearth that smokes, rising slower as it cools, carried by the wind and spreading. A flame's vertex holds its seed, its age and how much it shows; a puff's its grey, how warm it is and how much it shows.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class AirLaid
{
    public const int Broad = 3, Licks = 5;
    public const float BroadLife = 3f, LickLife = 1.2f, BroadPivot = 0.36f, LickPivot = 0.38f, FireLow = 0.25f, FireUp = 0.35f, SmokeLife = 30f, SmokeRise = 3f, SmokeSpreads = 10f, CarriedMost = 7f;

    static float U(int k, int n, int salt) => 0.5f + 0.5f * TestGround.Hash(k * 7919 + n, salt, 15101);

    static float Keyed(float x, params (float at, float v)[] keys)
    {
        for (int i = 1; i < keys.Length; i++)
            if (x <= keys[i].at) return Mathf.Lerp(keys[i - 1].v, keys[i].v, (x - keys[i - 1].at) / (keys[i].at - keys[i - 1].at));
        return keys[^1].v;
    }

    static void Card(Scene.Plain to, Vector3 middle, Vector3 right, Vector3 up, Vector3 numbers)
    {
        int at = to.vertices.Count;
        foreach (var (x, y) in new[] { (0f, 0f), (1f, 0f), (1f, 1f), (0f, 1f) })
        {
            to.vertices.Add(middle + right * (x - 0.5f) + up * (y - 0.5f));
            to.normals.Add(numbers);
            to.uvs.Add(new Vector2(x, y));
        }
        foreach (int i in new[] { 0, 1, 2, 0, 2, 3 }) to.triangles.Add(at + i);
    }

    public static void Flames(Scene.Plain broad, Scene.Plain licks, List<(Vector3 foot, float size)> fires, Vector3 eye, float time)
    {
        for (int f = 0; f < fires.Count; f++)
        {
            var (foot, size) = fires[f];
            var right = Vector3.Cross(Vector3.up, foot - eye).normalized;
            foreach (var (to, many, life, pivot, low) in new[] { (broad, Broad, BroadLife, BroadPivot, FireUp), (licks, Licks, LickLife, LickPivot, FireUp - FireLow) })
                for (int k = 0; k < many; k++)
                {
                    float gone = time + 100f + life * k / many;
                    int born = Mathf.FloorToInt(gone / life), own = f * 64 + k + (to == licks ? 32 : 0);
                    float age = gone / life - born, wide = to == broad ? Mathf.Lerp(2.45f, 2.94f, U(own, born, 1)) : Mathf.Lerp(0.75f, 1.1f, U(own, born, 1)), high = to == broad ? Mathf.Lerp(1.65f, 2.39f, U(own, born, 2)) : Mathf.Lerp(1.5f, 2.3f, U(own, born, 2));
                    float a = 6.283f * U(own, born, 3), off = (to == broad ? 0.22f : 0.3f) * Mathf.Sqrt(U(own, born, 4)) * size;
                    var at = foot + Vector3.up * (low * size) + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * off;
                    float shows = to == broad ? 0.62f * Keyed(age, (0f, 0f), (0.25f, 1f), (0.7f, 1f), (1f, 0f)) : 0.62f * Keyed(age, (0f, 0f), (0.2f, 1f), (0.6f, 1f), (1f, 0f));
                    Card(to, at + Vector3.up * (pivot * high * size), right * (wide * size), Vector3.up * (high * size), new Vector3(U(own, born, 5), age, shows));
                }
        }
    }

    public static void Smoke(Scene.Plain to, List<(Vector3 at, float puffs, float since)> hearths, Vector2 wind, Vector3 eye, float time)
    {
        var cards = new List<(float far, Vector3 at, float wide, Vector3 numbers)>();
        var blown = Vector2.ClampMagnitude(wind * 0.8f, CarriedMost);
        const int parts = 24;
        for (int h = 0; h < hearths.Count; h++)
        {
            var (at, puffs, since) = hearths[h];
            int first = Mathf.CeilToInt((time - Mathf.Min(SmokeLife, since)) * puffs), last = Mathf.FloorToInt(time * puffs);
            for (int n = first; n <= last; n++)
            {
                float age = (time - n / puffs) / SmokeLife, rise = 0f, drift = 0f;
                if (age is < 0f or >= 1f) continue;
                for (int i = 0; i < parts; i++)
                {
                    float u = age * (i + 0.5f) / parts;
                    rise += Keyed(u, (0f, 1f), (0.1f, 0.75f), (0.3f, 0.35f), (1f, 0.12f));
                    drift += Keyed(u, (0f, 0.08f), (0.12f, 0.35f), (0.35f, 0.85f), (1f, 1f));
                }
                float seconds = age * SmokeLife / parts, a = 6.283f * U(h, n, 11), stirs = 3.5f * age;
                var p = at + new Vector3(blown.x * drift * seconds + Mathf.Cos(a) * stirs, SmokeRise * rise * seconds + 0.8f * stirs * (U(h, n, 12) - 0.5f), blown.y * drift * seconds + Mathf.Sin(a) * stirs);
                float wide = Mathf.Lerp(0.9f, 1.4f, U(h, n, 13)) * SmokeSpreads * Keyed(age, (0f, 0.12f), (0.15f, 0.35f), (0.5f, 0.7f), (1f, 1f));
                float shows = Keyed(age, (0f, 0f), (0.03f, 0.38f), (0.2f, 0.2f), (0.45f, 0.07f), (0.75f, 0.02f), (1f, 0f)) * (puffs > 5f ? 1.25f : 0.8f), grey = Keyed(age, (0f, 0.22f), (0.12f, 0.5f), (0.4f, 0.86f), (1f, 0.86f));
                cards.Add(((p - eye).sqrMagnitude, p, wide, new Vector3(grey, age, shows)));
            }
        }
        cards.Sort((a, b) => b.far.CompareTo(a.far));
        foreach (var c in cards)
        {
            var way = (c.at - eye).normalized;
            var right = Vector3.Cross(Vector3.up, way).normalized;
            Card(to, c.at, right * c.wide, Vector3.Cross(way, right) * c.wide, c.numbers);
        }
    }
}
