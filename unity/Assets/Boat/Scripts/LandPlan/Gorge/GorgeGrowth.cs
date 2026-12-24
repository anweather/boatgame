// What grows in a worn gorge (#203): ferns wherever spray and shade reach a ledge or a bank, thickest by the falls and at the walls' feet, moss cushions between the stones, roots and hanging green from the brows; laid as an island's own plants (IslandPlant), so they are drawn and sway as the rest do, clear of the way and the water.
using System.Collections.Generic;
using UnityEngine;

public static class GorgeGrowth
{
    public const float Every = 0.85f, WayClear = 0.95f;

    public static void Grow(GorgeRock rock, List<PlantedPiece> into)
    {
        var line = rock.line;
        int seed = line.given.seed;
        float U(int a, int b, int what) => GorgeNoise.Hash(a, b, what, seed + 170);
        for (int i = 0; i * Every < line.wallTo + 60f; i++)
            for (int j = -26; j <= 26; j++)
            {
                float s = -6f + (i + U(i, j, 1)) * Every, n = (j + U(i, j, 2)) * Every;
                if (s > line.Length - 6f) continue;
                var p = line.Place(Mathf.Max(s, 0f), n, 0f);
                if (s < 0f) continue;
                float water = line.Water(s), from = rock.solid.Ground(p.x, p.z) + 0.6f;
                for (int layer = 0; layer < 4; layer++)
                {
                    float y = rock.TopAt(p.x, p.z, from);
                    if (y < water + 0.12f) break;
                    var at = new Vector3(p.x, y, p.z);
                    One(rock, at, s, n, water, U(i, j, 3 + layer * 5), U(i, j, 4 + layer * 5), U(i, j, 5 + layer * 5), into);
                    from = Below(rock, at);
                    if (from < water) break;
                }
            }
    }

    static float Below(GorgeRock rock, Vector3 at)
    {
        for (float y = at.y - 0.4f; y > at.y - 45f; y -= 0.7f)
            if (rock.solid.Rock(new Vector3(at.x, y, at.z)) < -0.2f) return y;
        return float.MinValue;
    }

    static void One(GorgeRock rock, Vector3 at, float s, float n, float water, float pick, float grown, float turn, List<PlantedPiece> into)
    {
        var line = rock.line;
        var way = rock.solid.Out(at, 0.3f);
        if (way.y < 0.45f) return;
        rock.solid.Rock(at - Vector3.up * 0.1f, out bool wall);
        if (!wall) return;
        var look = rock.solid.Look(at, way, s, n);
        float wet = look.r / 255f, open = look.a / 255f, h = at.y - water;
        for (int leg = 0; leg < 2; leg++)
            if (n > 0f && line.WayHigh(s, leg, out float high) && Mathf.Abs(at.y - high) < 1f)
            {
                float inner = rock.solid.Kerb(s, leg);
                if (n > inner + 0.2f && n < inner + GorgeLine.WayWide - 0.3f) return;
            }
        int k = Mathf.Clamp((int)s, 0, line.Length - 1);
        float tread = n - (line.steps[k].channel + line.steps[k].half + 1.3f);
        if (h < 2.2f && Mathf.Abs(tread) < WayClear) return;
        if (open < 0.1f || s < 3f && Mathf.Abs(n) < 9f && h < 9f) return;
        bool floor = look.b == GorgeRock.Gravel;
        float lush = wet * 0.9f + 0.25f * GorgeNoise.At(at.x / 4f, at.y / 4f, at.z / 4f, line.given.seed + 171) + (floor ? 0.12f * h - 0.18f : 0.2f);
        float colony = Mathf.Clamp01(0.5f + 1.9f * GorgeNoise.At(at.x / 5.5f, at.y / 6.5f, at.z / 5.5f, line.given.seed + 172));
        if (pick > lush * 1.6f * colony) return;
        if (floor && pick < lush * 0.3f) Put(into, IslandPlant.MossCushion, (int)(turn * 97f) % 2, at, 0.6f + 0.6f * grown, turn, way, 1f);
        else Put(into, IslandPlant.WallFern, (int)(turn * 97f) % 3, at, (floor ? 0.75f : 0.95f) * (0.55f + 0.75f * grown + 0.35f * colony), turn, way, 0.8f);
    }

    static void Put(List<PlantedPiece> into, IslandPlant kind, int shape, Vector3 at, float size, float turn, Vector3 way, float high) =>
        into.Add(new PlantedPiece { kind = kind, shape = (byte)shape, at = at - Vector3.up * 0.04f, size = size, high = size * high, turn = turn * 360f, up = Vector3.Lerp(Vector3.up, way, 0.55f).normalized });
}
