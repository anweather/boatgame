using System.Collections.Generic;
using UnityEngine;

// The water of a square's fountains and troughs (#1790) as meshes for the game's own stream and fall drawing (Boat/Falls Water): still water a flat sheet drawn as a basin's (kind 3): clear over its floor, the sky in it at a glance, white where a fall strikes it; falling water a narrow ribbon thrown from its lip, drawn as a fall (kind 0), two crossed so that it has a body from any side. The coordinates are that shader's: across and along the run in metres, how white in the first of the second set, how thick in the colour's alpha.
public sealed class SquareWater
{
    public sealed class Piece
    {
        public readonly List<Vector3> at = new(), normals = new();
        public readonly List<Vector2> uv = new();
        public readonly List<Vector4> more = new();
        public readonly List<Color> tint = new();
        public readonly List<int> tris = new();
    }

    public const int Round = 20, FallRows = 7;
    public const float RunsSlow = 0.35f, RingsWithin = 0.85f, StillKind = 3f;

    public readonly Piece still = new(), falling = new();

    public bool Any => still.tris.Count > 0;

    static int Corner(Piece p, Vector3 at, Vector3 normal, Vector2 uv, float white, float thick, float ringed = 0f)
    {
        p.at.Add(at);
        p.normals.Add(normal);
        p.uv.Add(uv);
        p.more.Add(new Vector4(white, ringed, 0f, 0f));
        p.tint.Add(new Color(1f, 1f, 1f, thick));
        return p.at.Count - 1;
    }

    public void Still(in SquarePool pool, Vector3 corner, Quaternion turn)
    {
        int rings = pool.round ? 4 : 1, sides = pool.round ? Round : 4, middle = still.at.Count;
        var m = pool.middle;
        Corner(still, corner + turn * m, Vector3.up, Vector2.zero, 0.04f, 0.92f);
        for (int r = 1; r <= rings; r++)
            for (int k = 0; k < sides; k++)
            {
                float a = Mathf.PI * 2f * (pool.round ? k : k + 0.5f) / sides, reach = pool.round ? r / (float)rings : 1.41421356f;
                var o = new Vector3(Mathf.Cos(a) * pool.wide * 0.5f * reach, 0f, Mathf.Sin(a) * pool.deep * 0.5f * reach);
                Corner(still, corner + turn * (m + o), Vector3.up, new Vector2(o.x, o.z * RunsSlow), 0.02f, 0.92f);
            }
        for (int k = 0; k < sides; k++)
        {
            int n = (k + 1) % sides;
            Tri(still, middle, middle + 1 + n, middle + 1 + k);
            for (int r = 1; r < rings; r++)
            {
                int a = middle + 1 + (r - 1) * sides, b = a + sides;
                Tri(still, a + k, a + n, b + k);
                Tri(still, b + k, a + n, b + n);
            }
        }
    }

    static void Tri(Piece p, int a, int b, int c)
    {
        p.tris.Add(a);
        p.tris.Add(b);
        p.tris.Add(c);
    }

    public void Falls(in SquareFall fall, Vector3 corner, Quaternion turn)
    {
        Vector3 lip = corner + turn * fall.lip, foot = corner + turn * fall.foot, out_ = foot - lip;
        out_.y = 0f;
        var way = out_.sqrMagnitude > 1e-5f ? out_.normalized : turn * Vector3.back;
        foreach (var across in new[] { Vector3.Cross(Vector3.up, way), (Vector3.Cross(Vector3.up, way) + way).normalized })
        {
            int from = falling.at.Count;
            for (int j = 0; j <= FallRows; j++)
            {
                float t = j / (float)FallRows, half = fall.wide * Mathf.Lerp(0.5f, 0.36f, t);
                var at = lip + out_ * t + Vector3.up * ((foot.y - lip.y) * t * t);
                for (int i = 0; i < 2; i++) Corner(falling, at + across * ((i * 2f - 1f) * half), way, new Vector2((i * 2f - 1f) * half * 5f, t * (lip.y - foot.y) * 2f), t, 0.85f);
                if (j == 0) continue;
                int k = from + (j - 1) * 2;
                Tri(falling, k, k + 1, k + 2);
                Tri(falling, k + 2, k + 1, k + 3);
            }
        }
        Splash(foot, Mathf.Clamp(fall.wide * 6f, 0.16f, RingsWithin));
    }

    void Splash(Vector3 at, float within)
    {
        int middle = Corner(still, at + Vector3.up * 0.012f, Vector3.up, Vector2.zero, 1f, 1f, 1f);
        const int sides = 10;
        for (int k = 0; k < sides; k++)
        {
            float a = Mathf.PI * 2f * k / sides;
            var o = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * within;
            Corner(still, at + o + Vector3.up * 0.012f, Vector3.up, new Vector2(o.x, o.z) / within, 0f, 1f, 1f);
        }
        for (int k = 0; k < sides; k++) Tri(still, middle, middle + 1 + (k + 1) % sides, middle + 1 + k);
    }
}
