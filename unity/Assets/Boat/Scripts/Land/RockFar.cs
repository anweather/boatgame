// An island from far off whose rock stands higher or steeper than a height map can say (brief 406): the shape its rock brings with it (RockHanded.far) laid over the island's own far shape, whose ground is let down to the bare land where the rock's cores stood in it.
using System;
using UnityEngine;

public static class RockFar
{
    public static ForestFar.Shape Of(IslandSeen seen, ForestFar.Shape ground) => seen.plan is IslandPlan plan && RockHanded.Of(plan)?.far is { } far ? With(far(), ground) : null;

    static T[] Joined<T>(T[] a, T[] b)
    {
        var all = new T[a.Length + b.Length];
        Array.Copy(a, all, a.Length);
        Array.Copy(b, 0, all, a.Length, b.Length);
        return all;
    }

    public static ForestFar.Shape With(FarRock rock, ForestFar.Shape ground)
    {
        int first = ground.verts.Length;
        var verts = Joined(ground.verts, rock.at);
        var colours = Joined(ground.colors, rock.colours);
        float highest = 0f;
        for (int k = 0; k < verts.Length; k++)
        {
            if (k < first) verts[k].y = Mathf.Min(verts[k].y, Mathf.Max(rock.bare(new Vector2(verts[k].x, verts[k].z)), ForestFar.Under));
            else colours[k].a = IslandFar.DullsFar;
            highest = Mathf.Max(highest, verts[k].y);
        }
        return new ForestFar.Shape { n = ground.n, step = ground.step, verts = verts, normals = Joined(ground.normals, rock.ways), colors = colours, tris = Joined(ground.tris, Array.ConvertAll(rock.tris, t => first + t)), highest = highest };
    }
}
