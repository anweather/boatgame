// The Evening Door from far off (#1660): the island's far shape with the squares its rock stands on taken out and the whole ring at its coarsest put in their place, so the light is seen under the arch from the horizon as it is from near; each corner coloured by what the near shader paints there on average (old or fresh stone, a column's own tone, turf on what faces up, the black wet band), darker where it lies closed in.
using System.Collections.Generic;
using UnityEngine;

public static class DoorFar
{
    public const float WetTo = 2f, TurfFrom = 9f, TurfFacing = 0.62f;

    public static ForestFar.Shape Of(IslandSeen seen, ForestFar.Shape ground) => seen.plan is IslandPlan plan && DoorRockHanded.Of(plan) is { } rock ? With(rock, ground) : null;

    public static ForestFar.Shape With(DoorRock rock, ForestFar.Shape ground)
    {
        var heights = new float[ground.verts.Length];
        var rocky = new bool[heights.Length];
        for (int k = 0; k < heights.Length; k++)
        {
            heights[k] = ground.verts[k].y;
            rocky[k] = DoorCliffs.Rocky(rock, ground.verts[k].x, ground.verts[k].z);
        }
        DoorCliffs.Tuck((x, z) => DoorCliffs.Rocky(rock, x, z), heights, ground.n, ground.step, -ground.verts[0].x);
        var verts = new List<Vector3>(ground.verts);
        for (int k = 0; k < heights.Length; k++) verts[k] = new Vector3(verts[k].x, heights[k], verts[k].z);
        var normals = new List<Vector3>(ground.normals);
        var colors = new List<Color>(ground.colors);
        var tris = new List<int>();
        for (int t = 0; t < ground.tris.Length; t += 3)
        {
            int a = ground.tris[t], b = ground.tris[t + 1], c = ground.tris[t + 2];
            if (rocky[a] && rocky[b] && rocky[c]) continue;
            tris.Add(a);
            tris.Add(b);
            tris.Add(c);
        }
        var ring = DoorRock.Shell(rock.far);
        int first = verts.Count;
        float highest = 0f;
        for (int k = 0; k < ring.vertices.Length; k++)
        {
            verts.Add(ring.vertices[k]);
            normals.Add(ring.normals[k]);
            colors.Add(Painted(CliffLook.Door, ring.vertices[k], ring.normals[k], ring.looks[k], ring.open[k] / 255f));
            highest = Mathf.Max(highest, ring.vertices[k].y);
        }
        foreach (int t in ring.triangles) tris.Add(first + t);
        return new ForestFar.Shape { n = ground.n, step = ground.step, verts = verts.ToArray(), normals = normals.ToArray(), colors = colors.ToArray(), tris = tris.ToArray(), highest = highest };
    }

    static Color Painted(CliffLook look, Vector3 at, Vector3 n, Color32 marks, float lies)
    {
        float fresh = marks.r / 255f, tone = marks.g / 255f;
        bool column = marks.a is > 64 and < 192;
        Vector3 Three(Vector4 v) => new(v.x, v.y, v.z);
        var c = Three(look.old) * (column ? 0.55f + 0.75f * tone : 0.9f + 0.18f * tone);
        c = Vector3.Lerp(c, new Vector3(0.135f, 0.128f, 0.115f) * (column ? 1f : 0.9f + 0.18f * tone), RockColumns.Charcoal(at));
        c = Vector3.Lerp(c, Three(look.dark), 0.26f * Mathf.Clamp01(1.15f - Mathf.Abs(n.y)) * (1f - fresh));
        c = Vector3.Lerp(c, Three(look.fresh), 0.8f * fresh);
        if (n.y > TurfFacing && at.y > TurfFrom) c = Vector3.Lerp(c, Three(look.turf), 0.85f * (1f - 0.95f * fresh));
        c *= Mathf.Lerp(0.62f, 1.04f, lies * lies);
        if (at.y < WetTo) c = Vector3.Lerp(c, new Vector3(0.013f, 0.013f, 0.012f), 0.9f);
        return new Color(c.x, c.y, c.z, IslandFar.DullsFar);
    }
}
