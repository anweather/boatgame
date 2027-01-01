using System;
using System.Collections.Generic;
using UnityEngine;

// A flight of steps laid on an island's own grid of heights (704), by itself and with the island's others, as plain sums: how far it reaches, the trodden path along it, how deep the ground's fine skin lies under it, which of the grid's cells are dug for it what the ground is there and what lies round it to build with, and its stone and wood told to their shader corner by corner. Which paths get one, and raising it, is PathStepsStep.
public sealed class FlightLaid
{
    public const float Reach = 3.4f, WornEvery = 0.6f, WornBeside = 0.42f;

    public PathFlight of;
    public StepsPlace place;
    public StepStuff stuff;
    public StepsLaid laid;
    public Vector2 low, high;
    public float leaves;
    public bool onRock, dug;

    public bool Near(Vector2 local, float past) => local.x > low.x - past && local.y > low.y - past && local.x < high.x + past && local.y < high.y + past;

    public FlightLaid Bounded()
    {
        (low, high) = (Vector2.one * float.MaxValue, Vector2.one * float.MinValue);
        of.path.Bounds(ref low, ref high, Reach);
        return this;
    }

    public bool Digs(Vector2 low, float wide)
    {
        int across = Mathf.Max(2, Mathf.CeilToInt(wide / FineGround.Step));
        for (int k = 0; k < (across + 1) * (across + 1); k++)
            if (laid.Under(low + new Vector2(k % (across + 1), k / (across + 1)) * (wide / across)) > 0f) return true;
        return false;
    }

    public WornPath Worn(Vector2 centre)
    {
        var own = new WornPath { wear = of.path.wear, ground = of.path.ground, seed = of.path.seed };
        foreach (var s in laid.stretches)
            for (float along = s.from; along < s.to; along += WornEvery)
            {
                own.line.Add(laid.Point(along) + centre);
                own.halfWide.Add(Mathf.Min(laid.HalfAt(along) + WornBeside, PathNear.MostHalfWide));
            }
        return own;
    }
}

public sealed class StepsForm
{
    public Vector3[] verts, normals;
    public Color[] colors;
    public Vector4[] looks, overs, tints, tells;
    public Vector2[] grains;
    public int[] tris;
}

public static class FlightsLaid
{
    public const float SquaredShare = 0.62f;

    public static float Under(List<FlightLaid> flights, Vector2 local)
    {
        float most = 0f;
        foreach (var f in flights)
            if (!f.dug && f.Near(local, 0f)) most = Mathf.Max(most, f.laid.Under(local));
        return most;
    }

    public static Func<int, int, bool> Cells(int n, float step, float half, Vector2 centre, List<FlightLaid> flights, List<FineArea> into)
    {
        var taken = new HashSet<int>();
        foreach (var f in flights)
        {
            if (f.onRock) continue;
            int i0 = Mathf.Max(0, Mathf.FloorToInt((f.low.x + half) / step)), i1 = Mathf.Min(n - 2, Mathf.FloorToInt((f.high.x + half) / step));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((f.low.y + half) / step)), j1 = Mathf.Min(n - 2, Mathf.FloorToInt((f.high.y + half) / step));
            int wide = i1 - i0 + 1;
            for (int k = 0; k < wide * (j1 - j0 + 1); k++)
            {
                int i = i0 + k % wide, j = j0 + k / wide;
                var low = new Vector2(-half + i * step, -half + j * step);
                if (taken.Contains(j * n + i) || !f.Digs(low, step)) continue;
                taken.Add(j * n + i);
                into.Add(new FineArea(centre + low + Vector2.one * (0.5f * step), 0.1f, 0.1f, 0f, true));
            }
        }
        return (i, j) => taken.Contains(j * n + i);
    }

    public static FineGround.Truth Truth(Func<int, int, bool> kept, Func<Vector2, float> ground, float step, float half, Vector2 centre, FineGround.Truth before)
    {
        return (Vector2 world, out float coral, out float rock) =>
        {
            float truly = before(world, out coral, out rock);
            var local = world - centre;
            float fx = (local.x + half) / step, fz = (local.y + half) / step;
            int i = Mathf.FloorToInt(fx), j = Mathf.FloorToInt(fz);
            if (kept(i, j) || fx - i < 1e-3f && kept(i - 1, j) || fz - j < 1e-3f && kept(i, j - 1)) return ground(local);
            return truly;
        };
    }

    public static bool Broken(Func<int, int, bool> broken, int n, float step, float half, Vector2 local)
    {
        int i = Mathf.FloorToInt((local.x + half) / step), j = Mathf.FloorToInt((local.y + half) / step);
        for (int k = 0; k < 9; k++)
        {
            int a = i + k % 3 - 1, b = j + k / 3 - 1;
            if (a >= 0 && b >= 0 && a < n - 1 && b < n - 1 && broken(a, b)) return true;
        }
        return false;
    }

    public static StepsPlace Place(PathFlight flight, Func<Vector2, float> ground, Func<Vector2, (float rock, float sand)> bare, float wood)
    {
        float rock = 0f, sand = 0f, wide = 0f, beach = 160f;
        var line = flight.path.line;
        foreach (var p in line)
        {
            var (r, s) = bare(p);
            rock += r / line.Count;
            sand += s / line.Count;
        }
        for (int k = 0; k < 24; k++)
        {
            float turn = k * 2.399f, far = 3f + 11f * k / 23f;
            wide += bare(flight.middle + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * far).rock / 24f;
        }
        for (int k = 0; k < 12; k++)
            for (float far = 6f; far < beach; far += 6f)
                if (ground(flight.middle + new Vector2(Mathf.Cos(k * Mathf.PI / 6f), Mathf.Sin(k * Mathf.PI / 6f)) * far) < 1.4f) beach = far;
        return new StepsPlace { ground = sand > 0.5f ? PathGround.Sand : rock > 0.6f ? PathGround.Rock : PathGround.ForestFloor, bareRock = rock, ledges = Mathf.Clamp01(wide * 1.6f), wood = wood, fromBeach = beach, tools = Seeded.Unit(flight.path.maker, 7042, 1) < SquaredShare };
    }

    public static StepsForm Lying(StepsShapes shape, FlightLaid f, StepsPaint paint)
    {
        int many = shape.verts.Count;
        var form = new StepsForm { verts = shape.verts.ToArray(), normals = shape.normals.ToArray(), tris = shape.tris.ToArray(), tints = new Vector4[many], tells = new Vector4[many], grains = shape.grain.ToArray() };
        for (int k = 0; k < many; k++)
        {
            var told = shape.told[k];
            var c = paint.Under(told.a, f.stuff);
            form.tints[k] = new Vector4(c.r, c.g, c.b, told.a);
            form.tells[k] = new Vector4(told.r, told.g, told.b, f.place.fromBeach < 40f ? 0f : 1f);
        }
        return form;
    }
}
