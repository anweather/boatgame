using System;
using System.Collections.Generic;
using UnityEngine;

// A body walked through a cave's field (#211): it stands where it fits, steps up no more than a step and no slope steeper than 1 in 2 over a metre, falls any height, and every place it reaches from the door is asked whether it can walk out again.
public sealed class CaveWalk
{
    public const float Cell = 0.25f, Wide = 0.5f, Tall = 1.8f, StepMost = 0.35f, SlopeMost = 0.5f, Rise = 0.1f;
    public const int SlopeCells = 4, Round = 8, OffEdge = 3;

    public readonly List<Vector3> reached = new();
    public readonly List<Vector3> trapped = new();
    readonly Func<Vector3, float> field;
    readonly Dictionary<(int x, int z), List<float>> stands = new();
    readonly float low, high;

    public CaveWalk(CavePlan plan) : this(plan.field.Distance, plan.field.low, plan.field.high, plan.door.World(new Vector2(0f, 0.5f)), xz => plan.door.Local(xz).y >= 0f) { }

    public CaveWalk(Func<Vector3, float> field, Vector3 low, Vector3 high, Vector2 from, Func<Vector2, bool> within)
    {
        this.field = field;
        this.low = low.y;
        this.high = high.y;
        for (int x = Mathf.FloorToInt(low.x / Cell); x <= Mathf.CeilToInt(high.x / Cell); x++)
            for (int z = Mathf.FloorToInt(low.z / Cell); z <= Mathf.CeilToInt(high.z / Cell); z++)
                if (within(new Vector2(x, z) * Cell)) stands[(x, z)] = StandsAt(new Vector2(x, z) * Cell);
        var start = (Mathf.RoundToInt(from.x / Cell), Mathf.RoundToInt(from.y / Cell));
        if (!stands.TryGetValue(start, out var first) || first.Count == 0) return;
        var forward = Flood((start.Item1, start.Item2, 0), false);
        var back = Flood((start.Item1, start.Item2, 0), true);
        foreach (var c in forward)
        {
            var at = new Vector3(c.x * Cell, stands[(c.x, c.z)][c.k], c.z * Cell);
            reached.Add(at);
            if (!back.Contains(c)) trapped.Add(at);
        }
    }

    public bool Reaches(Vector3 place, float within)
    {
        foreach (var p in reached)
            if (new Vector2(p.x - place.x, p.z - place.z).magnitude <= within && Mathf.Abs(p.y - place.y) < Tall) return true;
        return false;
    }

    List<float> StandsAt(Vector2 xz)
    {
        var all = new List<float>();
        float floor = float.NaN, was = low;
        for (float y = low; y <= high + Rise;)
        {
            float d = field(new Vector3(xz.x, y, xz.y));
            bool air = d > 0f;
            if (air && float.IsNaN(floor))
            {
                float a = was, b = y;
                for (int k = 0; k < 8; k++)
                {
                    float m = (a + b) * 0.5f;
                    if (field(new Vector3(xz.x, m, xz.y)) > 0f) b = m;
                    else a = m;
                }
                floor = b;
            }
            else if (!air && !float.IsNaN(floor))
            {
                if (was - floor >= Tall && Fits(xz, floor)) all.Add(floor);
                floor = float.NaN;
            }
            was = y;
            y += Mathf.Max(Rise, Mathf.Abs(d));
        }
        return all;
    }

    bool Fits(Vector2 xz, float floor) => Fits(field, new Vector3(xz.x, floor, xz.y));

    public static bool Fits(Func<Vector3, float> field, Vector3 at)
    {
        for (float up = StepMost + 0.05f; up <= Tall + 1e-3f; up += 0.35f)
            for (int k = 0; k < Round; k++)
            {
                float a = k * Mathf.PI * 2f / Round;
                if (field(at + new Vector3(Mathf.Cos(a) * Wide * 0.5f, up, Mathf.Sin(a) * Wide * 0.5f)) <= 0f) return false;
            }
        return true;
    }

    bool Goes(float from, int x, int z, int dx, int dz, float to)
    {
        if (to - from > StepMost) return false;
        if (to - from <= 0f) return true;
        return Gentle(from, to, x + dx, z + dz, dx, 0) && Gentle(from, to, x + dx, z + dz, 0, dz) && Gentle(from, to, x + dx, z + dz, dx, dz);
    }

    bool Gentle(float from, float to, int x, int z, int dx, int dz)
    {
        if (dx == 0 && dz == 0 || !stands.TryGetValue((x - dx * SlopeCells, z - dz * SlopeCells), out var behind)) return true;
        float most = SlopeMost * SlopeCells * Cell * (dx != 0 && dz != 0 ? 1.4142f : 1f);
        foreach (float was in behind)
            if (from - was < Tall && to - was > most) return false;
        return true;
    }

    bool StepsOff(int x, int z, float from, int dx, int dz, float to)
    {
        if (from - to <= StepMost) return false;
        for (int k = 1; k <= OffEdge; k++)
            if (!Fits(new Vector2(x + dx * (float)k / OffEdge, z + dz * (float)k / OffEdge) * Cell, from)) return false;
        return true;
    }

    HashSet<(int x, int z, int k)> Flood((int x, int z, int k) start, bool back)
    {
        var found = new HashSet<(int x, int z, int k)> { start };
        var queue = new Queue<(int x, int z, int k)>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var c = queue.Dequeue();
            float here = stands[(c.x, c.z)][c.k];
            for (int dx = -OffEdge; dx <= OffEdge; dx++)
                for (int dz = -OffEdge; dz <= OffEdge; dz++)
                {
                    if (dx == 0 && dz == 0 || !stands.TryGetValue((c.x + dx, c.z + dz), out var there)) continue;
                    for (int k = 0; k < there.Count; k++)
                    {
                        bool beside = Mathf.Abs(dx) <= 1 && Mathf.Abs(dz) <= 1;
                        bool goes = !beside ? back ? StepsOff(c.x + dx, c.z + dz, there[k], -dx, -dz, here) : StepsOff(c.x, c.z, here, dx, dz, there[k])
                            : back ? Goes(there[k], c.x + dx, c.z + dz, -dx, -dz, here) : Goes(here, c.x, c.z, dx, dz, there[k]);
                        if (goes && found.Add((c.x + dx, c.z + dz, k))) queue.Enqueue((c.x + dx, c.z + dz, k));
                    }
                }
        }
        return found;
    }
}
