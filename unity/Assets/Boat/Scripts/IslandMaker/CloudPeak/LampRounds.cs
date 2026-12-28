using System.Collections.Generic;
using UnityEngine;

// The rounds of light LampsInTheGrey hangs about a place's lamps, as four corners each at the lamp itself, which the shader draws apart: only what burns outdoors, no window and no small light of a room, each in its own colour made as bright as the others.
public static class LampRounds
{
    public const float Widest = 6f;

    static readonly Vector2[] Corners = { new(-1f, -1f), new(1f, -1f), new(-1f, 1f), new(1f, 1f) };

    public static (Vector3[] vertices, Vector2[] corners, Color[] colours, int[] triangles) Of(List<CanopyLamp> lamps)
    {
        var lit = new List<CanopyLamp>();
        for (int i = 0; i < lamps.Count; i++)
            if (lamps[i].kind == CanopyLampKind.Outdoors && lamps[i].room == 0) lit.Add(lamps[i]);
        var vertices = new Vector3[lit.Count * 4];
        var corners = new Vector2[lit.Count * 4];
        var colours = new Color[lit.Count * 4];
        var triangles = new int[lit.Count * 6];
        for (int i = 0; i < lit.Count; i++)
        {
            var c = lit[i].colour / Mathf.Max(0.001f, Mathf.Max(lit[i].colour.x, Mathf.Max(lit[i].colour.y, lit[i].colour.z)));
            for (int k = 0; k < 4; k++) (vertices[i * 4 + k], corners[i * 4 + k], colours[i * 4 + k]) = (lit[i].at, Corners[k], new Color(c.x, c.y, c.z, 1f));
            int n = 0;
            foreach (int k in new[] { 0, 2, 1, 1, 2, 3 }) triangles[i * 6 + n++] = i * 4 + k;
        }
        return (vertices, corners, colours, triangles);
    }
}
