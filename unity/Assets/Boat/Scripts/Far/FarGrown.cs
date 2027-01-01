using System.Collections.Generic;
using UnityEngine;

// A far shape taking another's place while it may be looked at (#1672): the new one laid with the old one's height, slope and colour at each of its own points, drawn between the two (FarIsland.shader's _StillWas) as long as the change takes, so the outline grows from the one to the other and nothing jumps; its triangles are those of either's dry land. An island nobody can see (under the horizon, in the haze, behind the eye) changes at once. Plain sums for a worker.
public static class FarGrown
{
    public const float LeastSeconds = 1f, PixelsASecond = 2f, BesideTheView = 1.2f;

    public static float Seconds(float moved) => Mathf.Max(LeastSeconds, moved / PixelsASecond);

    public static float Next(float grown, float seconds, float step, bool seen) => !seen ? 1f : Mathf.MoveTowards(grown, 1f, step / Mathf.Max(seconds, 1e-3f));

    public const float LingersFor = 1.5f;

    public static float Lingers(float lingering, bool handing, bool stood, bool seen, float step) => !handing ? (stood ? 1f : 0f) : seen ? Mathf.MoveTowards(lingering, 0f, step / LingersFor) : 0f;

    public static bool MaySee(Vector3 forward, Vector3 toIsland, float half, float fieldOfView, float wideByTall)
    {
        float away = toIsland.magnitude;
        if (away <= half * 1.5f) return true;
        float tall = Mathf.Tan(fieldOfView * 0.5f * Mathf.Deg2Rad);
        float corner = Mathf.Atan(tall * Mathf.Sqrt(1f + wideByTall * wideByTall)) * BesideTheView + Mathf.Asin(Mathf.Clamp01(half * 1.5f / away));
        return Vector3.Dot(forward.normalized, toIsland / away) >= Mathf.Cos(Mathf.Min(corner, Mathf.PI));
    }

    public static ForestFar.Shape From(ForestFar.Shape old, ForestFar.Shape to, float half, float dryFrom)
    {
        int n = to.n;
        var was = new Vector4[to.verts.Length];
        var wasNormals = new Vector3[to.verts.Length];
        bool woodsStood = old.things is { Length: > 0 };
        for (int k = 0; k < was.Length; k++)
        {
            var v = to.verts[k];
            if (woodsStood && k >= n * n + to.finerCorners)
            {
                was[k] = new Vector4(v.y, to.colors[k].r, to.colors[k].g, to.colors[k].b);
                wasNormals[k] = to.normals[k];
                continue;
            }
            float x = Mathf.Clamp((v.x + half) / old.step, 0f, old.n - 1.001f), z = Mathf.Clamp((v.z + half) / old.step, 0f, old.n - 1.001f);
            int i = (int)x, j = (int)z, a = j * old.n + i;
            float u = x - i, w = z - j;
            float h = Mathf.Lerp(Mathf.Lerp(old.verts[a].y, old.verts[a + 1].y, u), Mathf.Lerp(old.verts[a + old.n].y, old.verts[a + old.n + 1].y, u), w);
            var c = Color.Lerp(Color.Lerp(old.colors[a], old.colors[a + 1], u), Color.Lerp(old.colors[a + old.n], old.colors[a + old.n + 1], u), w);
            was[k] = new Vector4(h, c.r, c.g, c.b);
            wasNormals[k] = Vector3.Lerp(Vector3.Lerp(old.normals[a], old.normals[a + 1], u), Vector3.Lerp(old.normals[a + old.n], old.normals[a + old.n + 1], u), w).normalized;
        }
        bool Dry(int k) => to.verts[k].y > dryFrom || was[k].x > dryFrom;
        var tris = new List<int>();
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                int a = j * n + i, b = a + 1, c = a + n, e = c + 1;
                if (to.finerCells != null && to.finerCells[a]) continue;
                bool across = Dry(b) || Dry(c);
                if (across || Dry(a)) { tris.Add(a); tris.Add(c); tris.Add(b); }
                if (across || Dry(e)) { tris.Add(b); tris.Add(c); tris.Add(e); }
            }
        if (to.finer != null) tris.AddRange(to.finer);
        if (to.things != null) tris.AddRange(to.things);
        return new ForestFar.Shape { n = n, step = to.step, verts = to.verts, normals = to.normals, colors = to.colors, things = to.things, tris = tris.ToArray(), highest = Mathf.Max(to.highest, old.highest), smoke = to.smoke, birds = to.birds, lets = to.lets, was = was, wasNormals = wasNormals };
    }

    public static ForestFar.Shape At(ForestFar.Shape changing, float grown)
    {
        var verts = new Vector3[changing.verts.Length];
        for (int k = 0; k < verts.Length; k++)
        {
            var v = changing.verts[k];
            verts[k] = new Vector3(v.x, grown >= 1f ? v.y : Mathf.Lerp(changing.was[k].x, v.y, grown), v.z);
        }
        return new ForestFar.Shape { n = changing.n, step = changing.step, verts = verts, normals = changing.normals, colors = changing.colors, tris = changing.tris, highest = changing.highest };
    }

    public static float Moved(ForestFar.Shape changing, float half, float away, Vector2 toEye, IWorldShape world, float eye, float pixel) => FarSkyline.Moved(FarSkyline.Of(At(changing, 0f), half, away, toEye, world, eye, pixel), FarSkyline.Of(changing, half, away, toEye, world, eye, pixel));

    public static float Over(float eyeHeight, float peak) => Mathf.Max(0f, eyeHeight - Mathf.Max(0f, peak));
}
