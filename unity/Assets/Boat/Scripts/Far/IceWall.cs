using System.Collections.Generic;
using UnityEngine;

// The ice wall along the world's northern edge (W03, unity/docs/sky-and-light.md "The ice wall"): its face's line in bays and headlands and its height, fixed by the seed and the same each time round the world (D2); the signs as it nears, the sea's cold share from 30 km and a mist from 12 km that thickens toward its foot, to 450 m when it lies thick and 9 km when thin, coming and going over quarter hours along it; and its strip as mesh data round a place for the drawing, the same on every machine. A limit to read and respect: no boat passes it.
public static class IceWall
{
    public const float Back = 900f, BayDeep = 420f, Ragged = 90f, Lowest = 110f, Highest = 210f, Jag = 16f;
    public const float ColdFrom = 30000f, ColdFull = 1500f, MistFrom = 12000f, MistSee = 450f, MistThinnest = 9000f, ClearSee = 60000f, MistTime = 900f, MistCell = 8000f;
    public const float Step = 20f, Span = 32000f, MoveBy = 4000f, SeenFrom = 50000f;
    const float BayCell = 6000f, RagCell = 750f, HighCell = 4000f, JagCell = 160f;
    const int BaySalt = 7301, RagSalt = 7302, HighSalt = 7303, JagSalt = 7304, MistSalt = 7305;

    public static float Line => World.North - Back;

    static float Smooth(int seed, float x, float cell, int salt)
    {
        int around = Mathf.RoundToInt(World.Around / cell);
        float u = (x - World.West) / cell;
        float whole = Mathf.Floor(u);
        float f = u - whole;
        int i = (int)World.Column((long)whole, around), j = (i + 1) % around;
        float a = Seeded.Unit(seed, i, salt), b = Seeded.Unit(seed, j, salt);
        return Mathf.Lerp(a, b, f * f * (3f - 2f * f)) * 2f - 1f;
    }

    public static float FaceZ(int seed, float x) => Line + BayDeep * Smooth(seed, x, BayCell, BaySalt) + Ragged * Smooth(seed, x, RagCell, RagSalt);

    public static float Height(int seed, float x)
    {
        float big = 0.5f + 0.5f * Smooth(seed, x, HighCell, HighSalt);
        return Mathf.Lerp(Lowest, Highest, big) + Jag * Smooth(seed, x, JagCell, JagSalt);
    }

    public static float Off(int seed, Vector2 at) => FaceZ(seed, at.x) - at.y;

    public static float Cold(float z) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Line - ColdFrom, Line - ColdFull, z));

    public static float Thick(int seed, float x, double world)
    {
        double t = world / MistTime;
        double whole = System.Math.Floor(t);
        float f = (float)(t - whole);
        int g = (int)(((long)whole % 100000 + 100000) % 100000);
        float a = 0.5f + 0.5f * Smooth(seed, x, MistCell, MistSalt + 2 * g), b = 0.5f + 0.5f * Smooth(seed, x, MistCell, MistSalt + 2 * g + 2);
        return Mathf.SmoothStep(0f, 1f, Mathf.Lerp(a, b, f * f * (3f - 2f * f)));
    }

    public static float See(int seed, Vector2 at, double world)
    {
        float off = Line - at.y;
        if (off >= MistFrom) return float.PositiveInfinity;
        float atLine = Mathf.Exp(Mathf.Lerp(Mathf.Log(MistThinnest), Mathf.Log(MistSee), Thick(seed, at.x, world)));
        return atLine * Mathf.Pow(ClearSee / atLine, Mathf.Max(0f, off) / MistFrom);
    }

    public static bool Near(Vector2 at) => Line - at.y < SeenFrom;

    public static float StripMiddle(float x, float held) => Mathf.Abs(World.Toward(held, x)) < MoveBy ? held : Mathf.Round(x / Step) * Step;

    static readonly Vector2[] Profile =
    {
        new(14f, -14f), new(0f, -0.5f), new(-1.5f, 0.08f), new(-4f, 0.35f), new(-2.5f, 0.62f), new(-7f, 0.86f), new(-12f, 1f),
        new(-70f, 1.04f), new(-900f, 1.18f),
    };

    public static int Rows => Profile.Length;

    public static void Strip(int seed, float middle, List<Vector3> points, List<Vector2> uv, List<int> triangles)
    {
        points.Clear();
        uv.Clear();
        triangles.Clear();
        int columns = Mathf.RoundToInt(2f * Span / Step) + 1;
        for (int c = 0; c < columns; c++)
        {
            float x = middle - Span + c * Step;
            float face = FaceZ(seed, x), high = Height(seed, x);
            float lean = 9f * Smooth(seed, x, JagCell * 0.5f, JagSalt + 1) + 3f * Smooth(seed, x, Step * 2f, JagSalt + 3);
            for (int r = 0; r < Profile.Length; r++)
            {
                var p = Profile[r];
                float y = p.y <= 0f ? p.y : p.y * high;
                float outward = p.x + (r > 0 && r < 7 ? lean * p.y : 0f);
                points.Add(new Vector3(x, y, face - outward));
                uv.Add(new Vector2(x, r));
            }
            if (c == 0) continue;
            int a = (c - 1) * Profile.Length, b = c * Profile.Length;
            for (int r = 0; r + 1 < Profile.Length; r++)
            {
                triangles.Add(a + r); triangles.Add(a + r + 1); triangles.Add(b + r);
                triangles.Add(b + r); triangles.Add(a + r + 1); triangles.Add(b + r + 1);
            }
        }
    }
}
