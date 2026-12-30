using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

// The sheet the white water round a rock at sea is drawn on (Shaders/SeaRockFoam.shader), from the map of the rock's foot (SeaRockFoot): squares a stride apart wherever the stone is within the foam's reach, lying at rest, for the shader carries them on the sea's waves; and along the stone's edge at the water a fence of short pieces that stands up as a swell strikes, a corner's y 1 at its head and its red how far along the edge it stands. What the shaders are told of the sea at a rock (Tide): the height the waves stand at there, the height they lately reached and whether they fall.
public static class SeaRockFoam
{
    public const float Stride = 1.35f, LatelyFor = 7f;
    public const int CornerBytes = 16;

    [StructLayout(LayoutKind.Sequential)]
    public struct Corner
    {
        public Vector3 at;
        public Color32 look;
    }

    public static (Corner[] corners, int[] tris) Sheet(SeaRockFoot rock)
    {
        var corners = new List<Corner>();
        var tris = new List<int>();
        int n = Mathf.CeilToInt(2f * rock.planHalf / Stride);
        float each = 2f * rock.planHalf / n;
        var place = new int[(n + 1) * (n + 1)];
        int Put(Vector3 at, float along)
        {
            corners.Add(new Corner { at = at, look = new Color32((byte)(255f * Mathf.Clamp01(along)), 0, 0, 255) });
            return corners.Count;
        }
        int At(int i, int j)
        {
            int k = j * (n + 1) + i;
            if (place[k] == 0) place[k] = Put(new Vector3(i * each - rock.planHalf, 0f, j * each - rock.planHalf), 0f);
            return place[k] - 1;
        }
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float x = (i + 0.5f) * each - rock.planHalf, z = (j + 0.5f) * each - rock.planHalf, off = Off(rock, x, z);
                if (off > SeaRockFoot.PlanFar - 0.6f + each || off < 0.01f && High(rock, x, z) > 1.9f && Off(rock, x + each, z) + Off(rock, x - each, z) + Off(rock, x, z + each) + Off(rock, x, z - each) < 0.01f) continue;
                int a = At(i, j), b = At(i + 1, j), c = At(i, j + 1), d = At(i + 1, j + 1);
                tris.AddRange(new[] { a, c, b, b, c, d });
            }
        foreach (var (p, q) in Edge(rock))
        {
            if (High(rock, 0.5f * (p.x + q.x), 0.5f * (p.y + q.y), 1) < 0.7f) continue;
            float Along(Vector2 v) => Mathf.Repeat(Mathf.Atan2(v.x, v.y) / 6.2831853f, 1f);
            int a = Put(new Vector3(p.x, 0.001f, p.y), Along(p)) - 1, b = Put(new Vector3(q.x, 0.001f, q.y), Along(q)) - 1, c = Put(new Vector3(p.x, 1f, p.y), Along(p)) - 1, d = Put(new Vector3(q.x, 1f, q.y), Along(q)) - 1;
            tris.AddRange(new[] { a, c, b, b, c, d });
        }
        return (corners.ToArray(), tris.ToArray());
    }

    static int Cell(SeaRockFoot rock, float v) => Mathf.Clamp(Mathf.FloorToInt((v + rock.planHalf) / (2f * rock.planHalf) * SeaRockFoot.PlanSide), 0, SeaRockFoot.PlanSide - 1);

    public static float Off(SeaRockFoot rock, float x, float z) => rock.plan[2 * (Cell(rock, z) * SeaRockFoot.PlanSide + Cell(rock, x))] / 255f * SeaRockFoot.PlanFar;

    public static float High(SeaRockFoot rock, float x, float z, int round = 0)
    {
        float high = SeaRockFoot.PlanLow;
        for (int j = -round; j <= round; j++)
            for (int i = -round; i <= round; i++)
                high = Mathf.Max(high, Mathf.Lerp(SeaRockFoot.PlanLow, SeaRockFoot.PlanHigh, rock.plan[2 * (Mathf.Clamp(Cell(rock, z) + j, 0, SeaRockFoot.PlanSide - 1) * SeaRockFoot.PlanSide + Mathf.Clamp(Cell(rock, x) + i, 0, SeaRockFoot.PlanSide - 1)) + 1] / 255f));
        return high;
    }

    static IEnumerable<(Vector2, Vector2)> Edge(SeaRockFoot rock)
    {
        const int n = SeaRockFoot.PlanSide / 2;
        float each = 2f * rock.planHalf / n;
        Vector2 P(int i, int j) => new((i + 0.5f) * each - rock.planHalf, (j + 0.5f) * each - rock.planHalf);
        bool In(Vector2 p) => Off(rock, p.x, p.y) < 0.3f;
        for (int k = 0; k < (n - 1) * (n - 1); k++)
        {
            int i = k % (n - 1), j = k / (n - 1);
            var met = Crossed(new[] { P(i, j), P(i + 1, j), P(i + 1, j + 1), P(i, j + 1) }, In);
            for (int m = 0; m + 1 < met.Count; m += 2) yield return (met[m], met[m + 1]);
        }
    }

    static List<Vector2> Crossed(Vector2[] corners, System.Func<Vector2, bool> inside)
    {
        var met = new List<Vector2>(4);
        for (int k = 0; k < 4; k++)
            if (inside(corners[k]) != inside(corners[(k + 1) % 4])) met.Add((corners[k] + corners[(k + 1) % 4]) * 0.5f);
        return met;
    }

    public static Vector4 Tide(float now, float before, float lately, float seconds, float top)
    {
        float left = Mathf.Max(now, now + (lately - now) * Mathf.Exp(-seconds / LatelyFor));
        return new Vector4(now, left, Mathf.Clamp01(0.45f + 1.4f * (left - now)), top);
    }
}
