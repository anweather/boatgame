using System.Collections.Generic;
using UnityEngine;

// What comes ashore with a player who was lost at sea (B57; GLOSSARY: wash up, strewn): of the things they held, half (rounded down) are lost to the sea and the rest lie strewn along the beach near where they come to, on dry sand, apart from each other and from what already lies there. Which are lost and where the rest lie are fixed by the world's seed, the place come to and the things themselves (D2: nothing random), so the same loss gives the same beach on every machine. A part of the raft and the village's new mast are never lost: without them there is no going on.
public static class Strewn
{
    public const float Nearest = 5f, Furthest = 40f, Apart = 3f, AboveHighWater = 0.4f, OnSand = 0.5f, Upright = 0.85f, Inland = 16f, InlandStep = 0.5f, AlongStep = 1f, AboveSea = 1f;

    public struct Held
    {
        public int id;
        public bool needed;
    }

    public struct Place
    {
        public Vector3 at;
        public float yaw, fromCameTo, sand;
        public bool onSand;
    }

    public static IslandPlan On(int seed, Vector2 xz)
    {
        var near = new List<IslandPlan>();
        IslandPlan.Near(seed, xz, 200f, near);
        IslandPlan best = null;
        float highest = float.MinValue;
        foreach (var plan in near)
        {
            float h = plan.Height(xz);
            if (h > highest) { highest = h; best = plan; }
        }
        return best;
    }

    public static int LostOf(int held) => held / 2;

    public static List<int> Lost(int seed, Vector2 cameTo, IReadOnlyList<Held> held)
    {
        var can = new List<Held>();
        foreach (var h in held) if (!h.needed) can.Add(h);
        int cx = Mathf.RoundToInt(cameTo.x), cz = Mathf.RoundToInt(cameTo.y);
        can.Sort((a, b) =>
        {
            int k = Unit(seed, cx, cz, a.id).CompareTo(Unit(seed, cx, cz, b.id));
            return k != 0 ? k : a.id.CompareTo(b.id);
        });
        var lost = new List<int>();
        int n = Mathf.Min(LostOf(held.Count), can.Count);
        for (int i = 0; i < n; i++) lost.Add(can[i].id);
        lost.Sort();
        return lost;
    }

    public static bool Edge(IslandPlan plan, Vector2 way, float above, out Vector2 at, float within = float.MaxValue)
    {
        at = default;
        float r = Mathf.Min(plan.half * 1.42f, within);
        bool Land(float d) => plan.Height(plan.centre + way * d) >= above;
        if (Land(r)) r = plan.half * 1.42f;
        while (r > 0f && !(Land(r) && Land(r - 6f) && Land(r - 12f))) r -= 4f;
        if (r <= 0f) return false;
        float sea = r + 4f;
        for (int i = 0; i < 10; i++)
        {
            float mid = (r + sea) * 0.5f;
            if (Land(mid)) r = mid; else sea = mid;
        }
        at = plan.centre + way * r;
        return true;
    }

    public static bool DrySand(IslandPlan plan, Vector2 xz, out float h, out float sand)
    {
        h = plan.Shape(xz, out _, out float rock, out _);
        sand = 0f;
        if (rock > 0f) return false;
        var local = xz - plan.centre;
        if (h < AboveSea || h < LandLook.HighWaterAt(local) + AboveHighWater) return false;
        const float d = 0.5f;
        float dx = (plan.Height(xz + new Vector2(d, 0f)) - plan.Height(xz - new Vector2(d, 0f))) / (2f * d);
        float dz = (plan.Height(xz + new Vector2(0f, d)) - plan.Height(xz - new Vector2(0f, d))) / (2f * d);
        float upright = new Vector3(-dx, 1f, -dz).normalized.y;
        if (upright < Upright) return false;
        sand = LandLook.SandAt(local, h, upright);
        return sand >= OnSand && !ByTheVillage(plan, xz);
    }

    public static bool ByTheVillage(IslandPlan plan, Vector2 xz)
    {
        if (plan.villageRound <= 0f) return false;
        if ((xz - plan.village).magnitude < plan.villageRound * 1.7f) return true;
        var along = plan.DockHead - plan.dockFrom;
        float t = along.sqrMagnitude > 1e-4f ? Mathf.Clamp01(Vector2.Dot(xz - plan.dockFrom, along) / along.sqrMagnitude) : 0f;
        return (xz - (plan.dockFrom + along * t)).magnitude < 8f;
    }

    public static List<Place> Places(IslandPlan plan, Vector2 cameTo, int seed, int count, IReadOnlyList<Vector2> lying = null)
    {
        var found = new List<Place>();
        if (count <= 0 || plan == null) return found;
        var from = cameTo - plan.centre;
        float r = Mathf.Max(from.magnitude, 10f);
        float middle = Mathf.Atan2(from.x, from.y);
        float span = Mathf.Min(Mathf.PI, (Furthest + Inland) * 2f / r);
        int steps = Mathf.Max(8, Mathf.CeilToInt(span * 2f * r / AlongStep));
        var candidates = new List<(Place place, float key)>();
        int cx = Mathf.RoundToInt(cameTo.x), cz = Mathf.RoundToInt(cameTo.y);
        for (int k = 0; k <= steps; k++)
        {
            float a = middle - span + 2f * span * k / steps;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            if (!Edge(plan, way, AboveSea, out var edge, r + Furthest + Inland + 20f)) continue;
            for (float inland = 0f; inland <= Inland; inland += InlandStep)
            {
                var xz = edge - way * inland;
                float away = (xz - cameTo).magnitude;
                if (away > Furthest + 0.01f) continue;
                if (away < Nearest || !DrySand(plan, xz, out float h, out float sand)) continue;
                float yaw = Mathf.Atan2(way.y, -way.x) * Mathf.Rad2Deg + (Unit(seed, cx, cz, 1000 + k) - 0.5f) * 50f;
                candidates.Add((new Place { at = new Vector3(xz.x, h, xz.y), yaw = yaw, fromCameTo = away, sand = sand, onSand = true }, Unit(seed, cx, cz, k)));
                break;
            }
        }
        candidates.Sort((p, q) => p.key.CompareTo(q.key));
        foreach (var (place, _) in candidates)
        {
            if (found.Count >= count) break;
            bool clear = true;
            if (lying != null)
                foreach (var l in lying)
                    if ((l - new Vector2(place.at.x, place.at.z)).magnitude < Apart) clear = false;
            foreach (var f in found)
            {
                var d = new Vector2(f.at.x - place.at.x, f.at.z - place.at.z);
                if (d.magnitude < Apart) clear = false;
            }
            if (clear) found.Add(place);
        }
        var shore = new Vector2(from.y, -from.x).normalized;
        for (int i = found.Count, j = 0; i < count; i++, j++)
        {
            var xz = cameTo + shore * ((j / 2 + 1) * 1.2f * (j % 2 == 0 ? 1f : -1f));
            found.Add(new Place { at = new Vector3(xz.x, plan.Height(xz), xz.y), yaw = Mathf.Atan2(shore.x, shore.y) * Mathf.Rad2Deg, fromCameTo = (xz - cameTo).magnitude, onSand = false });
        }
        return found;
    }

    static float Unit(int seed, int i, int j, int k)
    {
        unchecked
        {
            uint h = (uint)seed * 0x9E3779B1u ^ (uint)i * 0x85EBCA77u ^ (uint)j * 0xC2B2AE3Du ^ (uint)(k + 7) * 0x27D4EB2Fu;
            h ^= h >> 15;
            h *= 0x2C1B3C6Du;
            h ^= h >> 12;
            h *= 0x297A2D39u;
            h ^= h >> 15;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }
}
