using System.Collections.Generic;
using UnityEngine;

// The castle town as it is seen over the sea (#1824), before anybody comes near and after they leave: what of its shapes is to be seen from kilometres off in one draw, and the ocean cliff's coarse skin for the island's own far shape.
public sealed class CastleFar
{
    public const float Every = 6f, LowestRock = 4f;

    public Vector3[] at, ways;
    public Color[] colours;
    public int[] tris;
    public float highest;

    public static CastleFar Of(IReadOnlyList<CastleFace> faces)
    {
        List<Vector3> at = new(), ways = new();
        var colours = new List<Color>();
        var tris = new List<int>();
        float highest = 0f;
        foreach (var f in faces)
        {
            if ((f.seen & CastleSeen.Sky) == 0 || f.step == CastleGatehouse.Up) continue;
            int first = at.Count, many = f.triangle ? 3 : 4;
            Color colour = CastleLooks.Worn(f);
            var corners = new[] { f.a, f.b, f.c, f.d };
            for (int k = 0; k < many; k++)
            {
                at.Add(corners[k]);
                ways.Add(f.normal);
                colours.Add(colour);
                highest = Mathf.Max(highest, corners[k].y);
            }
            bool turned = Vector3.Dot(Vector3.Cross(f.b - f.a, f.c - f.a), f.normal) < 0f;
            for (int k = 1; k + 1 < many; k++) tris.AddRange(new[] { first, first + (turned ? k + 1 : k), first + (turned ? k : k + 1) });
        }
        return new CastleFar { at = at.ToArray(), ways = ways.ToArray(), colours = colours.ToArray(), tris = tris.ToArray(), highest = highest };
    }

    public static FarRock Rock(CastlePlan plan)
    {
        var cliffs = new CastleRock(plan, null).Rock;
        var isle = new IslandCliffs(cliffs);
        var keys = isle.Chunks.At(CliffKey.Coarsest);
        var pieces = new CliffPiece[keys.Count];
        LowWork.For(0, keys.Count, k => pieces[k] = isle.Piece(keys[k], out _));
        List<Vector3> at = new(), ways = new();
        var colours = new List<Color>();
        var tris = new List<int>();
        foreach (var piece in pieces)
        {
            Part(piece.rock, false, at, ways, colours, tris);
            Part(piece.ground, true, at, ways, colours, tris);
        }
        return new FarRock { at = at.ToArray(), ways = ways.ToArray(), colours = colours.ToArray(), tris = tris.ToArray(), bare = p => p.x < CastleRock.East - 1f && cliffs.InHole(p.x, p.y) ? cliffs.Drawn(p.x, p.y) - Every : float.MaxValue };
    }

    static void Part(CliffPiece.Part part, bool turf, List<Vector3> at, List<Vector3> ways, List<Color> colours, List<int> tris)
    {
        var look = CastleHanded.Look;
        for (int t = 0; t < part.tris.Length; t += 3)
        {
            Vector3 a = part.corners[part.tris[t]].at, b = part.corners[part.tris[t + 1]].at, c = part.corners[part.tris[t + 2]].at;
            if (Mathf.Max(a.y, Mathf.Max(b.y, c.y)) < LowestRock || a.x + b.x + c.x > 3f * (CastleRock.East - 1f)) continue;
            for (int k = 0; k < 3; k++)
            {
                var corner = part.corners[part.tris[t + k]];
                Vector4 of = turf ? look.turf : corner.look.b == CliffPiece.Soft ? look.soft : look.old * (0.75f + 0.4f * corner.look.g / 255f);
                tris.Add(at.Count);
                at.Add(corner.at);
                ways.Add(part.Way(part.tris[t + k]));
                colours.Add(new Color(of.x, of.y, of.z, 0f));
            }
        }
    }
}
