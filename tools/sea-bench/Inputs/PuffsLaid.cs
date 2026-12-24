using System;
using System.Collections.Generic;
using UnityEngine;

// The see-through things over the home island as the sea bench draws them (--puffs smoke|cap|both, #1689): the village fire's smoke as VillageFires.Smoke asks Unity's particle system for it (its numbers and curves said again here, its noise a slow sway), and the home island's cloud cap as ForestBeacon.Heaps lays its ten heaps, by the game's own ForestCap and weather, in the grown home every run raises.
public static class PuffsLaid
{
    const float SmokeLasts = 30f, SmokeRise = 3f, SmokePuffs = 6.5f, SmokeSpreads = 10f, SmokeThick = 0.38f, SmokeThin = 0.2f, SmokeStir = 0.6f, SmokeCarried = 0.8f, SmokeCarriedMost = 7f, SmokeFromTips = 1.9f;
    const int Heaps = 10, Round = 32, Up = 16, CapSalt = 7919;
    const float CapAside = 0.3f, HomeCapNear = 120f, HeapsDrift = 0.004f;
    static readonly Vector3 CapFirst = new(150f, 55f, 170f), CapLast = new(260f, 70f, 300f);

    public sealed class Mesh
    {
        public string name;
        public readonly List<float> corners = new();
        public readonly List<int> triangles = new();
        public Vector4 cap;
        public float away;
    }

    static float Curve(float t, params (float at, float is_)[] keys)
    {
        for (int i = 1; i < keys.Length; i++)
            if (t < keys[i].at) return Mathf.Lerp(keys[i - 1].is_, keys[i].is_, Mathf.SmoothStep(0f, 1f, (t - keys[i - 1].at) / (keys[i].at - keys[i - 1].at)));
        return keys[^1].is_;
    }

    static float Straight(float t, params (float at, float is_)[] keys)
    {
        for (int i = 1; i < keys.Length; i++)
            if (t < keys[i].at) return Mathf.Lerp(keys[i - 1].is_, keys[i].is_, (t - keys[i - 1].at) / (keys[i].at - keys[i - 1].at));
        return keys[^1].is_;
    }

    public static Mesh Smoke(int seed, Vector3 eye, Vector3 ahead, Vector2 wind)
    {
        var home = IslandPlan.Home(seed);
        var foot = new Vector3(home.village.x, home.villageLevel + SmokeFromTips, home.village.y);
        var carried = Vector2.ClampMagnitude(wind * SmokeCarried, SmokeCarriedMost);
        var made = new Mesh { name = "smoke" };
        Vector3 right = Vector3.Cross(Vector3.up, ahead).normalized, up = Vector3.Cross(ahead, right);
        for (int i = Mathf.FloorToInt(SmokeLasts * SmokePuffs) - 1; i >= 0; i--)
        {
            float age = (i + 0.5f) / SmokePuffs, t = age / SmokeLasts, rise = 0f, drift = 0f, step = age / 64f;
            for (int k = 0; k < 64; k++)
            {
                float then = (k + 0.5f) * step / SmokeLasts;
                rise += step * SmokeRise * Curve(then, (0f, 1f), (0.1f, 0.75f), (0.3f, 0.35f), (1f, 0.12f));
                drift += step * Curve(then, (0f, 0.08f), (0.12f, 0.35f), (0.35f, 0.85f), (1f, 1f));
            }
            float stir = SmokeStir * 2f * Curve(t, (0f, 0.1f), (0.4f, 1f), (1f, 1f)), u = Seeded.Unit(seed, i), turn = Seeded.Unit(seed, i + 1000) * 6.28f;
            var at = foot + new Vector3(carried.x * drift + stir * Mathf.Sin(age * 0.9f + i * 0.11f), rise + stir * Mathf.Sin(age * 0.7f + 1f + i * 0.13f), carried.y * drift + stir * Mathf.Sin(age * 0.8f + 2f + i * 0.09f));
            float size = Mathf.Lerp(0.9f, 1.4f, u) * SmokeSpreads * Curve(t, (0f, 0.12f), (0.15f, 0.35f), (0.5f, 0.7f), (1f, 1f));
            float alpha = Straight(t, (0f, 0f), (0.03f, SmokeThick), (0.2f, SmokeThin), (0.45f, SmokeThin * 0.35f), (0.75f, SmokeThin * 0.1f), (1f, 0f));
            var tint = new Color(0.8f * Straight(t, (0f, 0.22f), (0.12f, 0.5f), (0.4f, 0.86f)), 0.79f * Straight(t, (0f, 0.2f), (0.12f, 0.48f), (0.4f, 0.86f)), 0.77f * Straight(t, (0f, 0.19f), (0.12f, 0.46f), (0.4f, 0.85f))).linear;
            Vector3 x = (right * Mathf.Cos(turn) + up * Mathf.Sin(turn)) * size, y = (up * Mathf.Cos(turn) - right * Mathf.Sin(turn)) * size;
            int first = made.corners.Count / 9;
            foreach (var (a, b) in new[] { (0f, 0f), (1f, 0f), (1f, 1f), (0f, 1f) })
            {
                var p = at + x * (a - 0.5f) + y * (b - 0.5f);
                made.corners.AddRange(new[] { p.x, p.y, p.z, tint.r, tint.g, tint.b, alpha, a, b });
            }
            made.triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }
        return made;
    }

    public static List<Mesh> Cap(int seed, Vector3 eye, double world, Vector2 drifted, WeatherCells.Systems systems)
    {
        var home = IslandsSeen.Home(seed);
        var top = home.GrownHighestAt;
        var c = ForestCap.OfHome(home, WeatherCells.At(seed, top, drifted, systems), WeatherCells.Wind(seed, top, systems));
        float grown = Mathf.Lerp(0.55f, 1f, c.amount), drift = (float)(world % 4000.0), capBase = ForestCap.HomeBase(home);
        Console.WriteLine($"the home island's cap: {c.amount} thick, {c.length} m long, over {c.over.x} {c.over.y}, its foot {capBase} m up, toward {Mathf.Atan2(c.downwind.x, c.downwind.y) * Mathf.Rad2Deg} degrees");
        var way = new Vector3(c.downwind.x, 0f, c.downwind.y);
        var across = Vector3.Cross(Vector3.up, way);
        var all = new List<Mesh>();
        for (int i = 0; i < Heaps; i++)
        {
            float k = (float)i / (Heaps - 1);
            var size = Vector3.Lerp(CapFirst, CapLast, k) * grown;
            var aside = new Vector3(-way.z, 0f, way.x) * ((Seeded.Unit(seed + CapSalt, i) - 0.5f) * 2f * CapAside * size.x);
            var at = new Vector3(c.over.x, capBase + size.y * (0.1f + 0.3f * Seeded.Unit(seed + CapSalt, i + 50)) - 30f * k, c.over.y) + way * (c.length * 0.85f * k) + aside;
            var made = new Mesh { name = $"cap{i}", cap = new Vector4(c.amount * (1f - 0.75f * k), drift * HeapsDrift + i * 3.7f, HomeCapNear, 0f), away = (at - eye).magnitude };
            Ball(made, at, across, way, size);
            all.Add(made);
        }
        all.Sort((a, b) => b.away.CompareTo(a.away));
        return all;
    }

    static void Ball(Mesh made, Vector3 at, Vector3 across, Vector3 way, Vector3 size)
    {
        var own = new Vector3[(Round + 1) * (Up + 1)];
        var facing = new Vector3[own.Length];
        for (int j = 0; j <= Up; j++)
            for (int i = 0; i <= Round; i++) own[j * (Round + 1) + i] = ForestCap.HeapPoint(2f * Mathf.PI * i / Round, Mathf.PI * ((float)j / Up - 0.5f), true);
        for (int j = 0; j < Up; j++)
            for (int i = 0; i < Round; i++)
            {
                int a = j * (Round + 1) + i, b = a + 1, c = a + Round + 1, d = c + 1;
                foreach (var (p, q, r) in new[] { (a, c, b), (b, c, d) })
                {
                    var n = Vector3.Cross(own[q] - own[p], own[r] - own[p]).normalized;
                    facing[p] += n;
                    facing[q] += n;
                    facing[r] += n;
                    made.triangles.AddRange(new[] { p, q, r });
                }
            }
        for (int i = 0; i < own.Length; i++)
        {
            var p = at + across * (own[i].x * size.x) + Vector3.up * (own[i].y * size.y) + way * (own[i].z * size.z);
            var f = facing[i].normalized;
            var n = (across * (f.x / size.x) + Vector3.up * (f.y / size.y) + way * (f.z / size.z)).normalized;
            made.corners.AddRange(new[] { p.x, p.y, p.z, n.x, n.y, n.z, own[i].y, 0f, 0f });
        }
    }
}
