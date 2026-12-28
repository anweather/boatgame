// The skin of the way in, sharp where the rock is sharp: one point in every cell the rock's face passes through, drawn on to the edge where two faces meet, only where a coarser look says a face is near; kept as cells, places in them and which of their edges the face crosses, so that the page can sew it.
using System.Collections.Generic;
using UnityEngine;

public sealed class CaveSkinned
{
    const int Block = 4;

    public readonly List<Vector3> at = new();
    public readonly List<int> cell = new();
    public readonly List<byte> crossed = new();
    public readonly HashSet<int> used = new();
    public int quads;

    static readonly int[] EdgeA = { 0, 2, 4, 6, 0, 1, 4, 5, 0, 1, 2, 3 }, EdgeB = { 1, 3, 5, 7, 2, 3, 6, 7, 4, 5, 6, 7 };

    public static CaveSkinned Made(PassageRock rock, Vector3 from, float cell, int cells)
    {
        int m = cells + 4;
        var lo = from - Vector3.one * cell;
        var skin = new CaveSkinned();
        var solid = new float[m * m * m];
        bool any = false, stone = false;
        for (int k = 0; k < m; k += Block)
            for (int j = 0; j < m; j += Block)
                for (int i = 0; i < m; i += Block)
                {
                    var mid = lo + new Vector3(i + 1.5f, j + 1.5f, k + 1.5f) * cell;
                    float here = rock.Air(mid.x, mid.y, mid.z);
                    bool far = Mathf.Abs(here) > 0.75f + cell * 3f;
                    for (int c = k; c < Mathf.Min(m, k + Block); c++)
                        for (int b = j; b < Mathf.Min(m, j + Block); b++)
                            for (int a = i; a < Mathf.Min(m, i + Block); a++)
                            {
                                float air = far ? here : rock.Air(lo.x + a * cell, lo.y + b * cell, lo.z + c * cell);
                                solid[(c * m + b) * m + a] = -air;
                                any |= air > 0f;
                                stone |= air <= 0f;
                            }
                }
        if (!any || !stone) return skin;
        var place = new int[m * m * m];
        System.Array.Fill(place, -1);
        var corner = new float[8];
        var on = new Vector3[12];
        var facing = new Vector3[12];
        for (int k = 0; k < m - 1; k++)
            for (int j = 0; j < m - 1; j++)
                for (int i = 0; i < m - 1; i++)
                {
                    int o = (k * m + j) * m + i, inside = 0;
                    for (int c = 0; c < 8; c++)
                    {
                        corner[c] = solid[o + (c & 1) + (c >> 1 & 1) * m + (c >> 2) * m * m];
                        if (corner[c] > 0f) inside++;
                    }
                    if (inside == 0 || inside == 8) continue;
                    var sum = Vector3.zero;
                    int count = 0;
                    for (int e = 0; e < 12; e++)
                    {
                        float a = corner[EdgeA[e]], b = corner[EdgeB[e]];
                        if (a > 0f == b > 0f) continue;
                        on[count] = Vector3.Lerp(Corner(EdgeA[e]), Corner(EdgeB[e]), a / (a - b));
                        facing[count] = Slope(solid, m, i + on[count].x, j + on[count].y, k + on[count].z);
                        sum += on[count++];
                    }
                    var p = sum / count;
                    for (int turn = 0; turn < 10; turn++)
                    {
                        var pull = Vector3.zero;
                        for (int e = 0; e < count; e++) pull += facing[e] * Vector3.Dot(facing[e], on[e] - p);
                        p += pull * (1.1f / count);
                    }
                    p = new Vector3(Mathf.Clamp(p.x, 0.02f, 0.98f), Mathf.Clamp(p.y, 0.02f, 0.98f), Mathf.Clamp(p.z, 0.02f, 0.98f));
                    place[o] = skin.at.Count;
                    skin.at.Add(lo + (new Vector3(i, j, k) + p) * cell);
                    skin.cell.Add(o);
                    skin.crossed.Add(0);
                }
        for (int k = 1; k <= cells; k++)
            for (int j = 1; j <= cells; j++)
                for (int i = 1; i <= cells; i++)
                {
                    int o = (k * m + j) * m + i;
                    float here = solid[o];
                    int bits = (here > 0f != solid[o + 1] > 0f ? 1 : 0) | (here > 0f != solid[o + m] > 0f ? 2 : 0) | (here > 0f != solid[o + m * m] > 0f ? 4 : 0);
                    if (bits == 0) continue;
                    skin.crossed[place[o]] = (byte)(bits | (here > 0f ? 8 : 0));
                    skin.quads += (bits & 1) + (bits >> 1 & 1) + (bits >> 2);
                    skin.used.Add(place[o]);
                    if ((bits & 1) != 0) skin.Uses(place, o, m, m * m);
                    if ((bits & 2) != 0) skin.Uses(place, o, m * m, 1);
                    if ((bits & 4) != 0) skin.Uses(place, o, 1, m);
                }
        return skin;
    }

    void Uses(int[] place, int o, int u, int v)
    {
        used.Add(place[o - u]);
        used.Add(place[o - v]);
        used.Add(place[o - u - v]);
    }

    static float Read(float[] solid, int m, float x, float y, float z)
    {
        x = Mathf.Clamp(x, 0f, m - 1.001f);
        y = Mathf.Clamp(y, 0f, m - 1.001f);
        z = Mathf.Clamp(z, 0f, m - 1.001f);
        int i = (int)x, j = (int)y, k = (int)z, o = (k * m + j) * m + i;
        float u = x - i, v = y - j, w = z - k;
        float a = Mathf.Lerp(Mathf.Lerp(solid[o], solid[o + 1], u), Mathf.Lerp(solid[o + m], solid[o + m + 1], u), v);
        float b = Mathf.Lerp(Mathf.Lerp(solid[o + m * m], solid[o + m * m + 1], u), Mathf.Lerp(solid[o + m * m + m], solid[o + m * m + m + 1], u), v);
        return Mathf.Lerp(a, b, w);
    }

    static Vector3 Slope(float[] solid, int m, float x, float y, float z)
    {
        const float e = 0.5f;
        var way = new Vector3(Read(solid, m, x + e, y, z) - Read(solid, m, x - e, y, z), Read(solid, m, x, y + e, z) - Read(solid, m, x, y - e, z), Read(solid, m, x, y, z + e) - Read(solid, m, x, y, z - e));
        float long_ = way.magnitude;
        return long_ > 1e-6f ? way / long_ : Vector3.up;
    }

    static Vector3 Corner(int c) => new(c & 1, c >> 1 & 1, c >> 2);
}
