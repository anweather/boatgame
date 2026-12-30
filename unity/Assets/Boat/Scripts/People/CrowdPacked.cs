using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// One build of the crowd packed for the card (#149, #1647): CrowdMesh's points with where each is painted from, its two bones and how far it moves when seated, and the colours of everybody who wears the build, a row a person; with lighter figures (LighterFolk) beside it, their colours in the same picture (Lighter). Plain sums, so a worker makes them; VillageCrowd only hands them over.
public sealed class CrowdPacked
{
    public readonly CrowdMesh mesh;
    public readonly Vector2[] painted;
    public readonly Vector4[] bones, seated;
    public readonly int wide, high;
    public readonly int[] wearers;
    public readonly Color32[] colours;
    public readonly Lighter[] lighter;

    public sealed class Lighter
    {
        public CrowdMesh mesh;
        public Vector2[] painted;
        public Vector4[] bones, seated;
    }

    static Lighter Laid(PersonShape shape, int from, int wide)
    {
        var mesh = new CrowdMesh(shape);
        var l = new Lighter { mesh = mesh, painted = new Vector2[mesh.Vertices], bones = new Vector4[mesh.Vertices], seated = new Vector4[mesh.Vertices] };
        for (int v = 0; v < mesh.Vertices; v++)
        {
            l.painted[v] = new Vector2((from + mesh.squares[v] + 0.5f) / wide, mesh.parts[v] is PersonPiece.Hat or PersonPiece.Band ? 1f : 0f);
            l.bones[v] = new Vector4(mesh.first[v], mesh.second[v], mesh.share[v], 0f);
            l.seated[v] = new Vector4(mesh.seated[v].x, mesh.seated[v].y, mesh.seated[v].z, 0f);
        }
        return l;
    }

    public CrowdPacked(PersonShape shape, PeopleRows rows, IReadOnlyList<PersonRow> people, bool wet = false, params PersonShape[] lighter)
    {
        var all = new[] { shape }.Concat(lighter).ToArray();
        wide = all.Sum(s => s.painted.Count);
        var laid = new Lighter[all.Length];
        for (int l = 0, from = 0; l < all.Length; from += all[l++].painted.Count) laid[l] = Laid(all[l], from, wide);
        (mesh, painted, bones, seated) = (laid[0].mesh, laid[0].painted, laid[0].bones, laid[0].seated);
        this.lighter = laid.Skip(1).ToArray();
        var wear = new List<int>();
        for (int i = 0; i < people.Count; i++)
            if (people[i].model == shape.name) wear.Add(i);
        wearers = wear.ToArray();
        high = wearers.Length * (wet ? 2 : 1);
        colours = new Color32[wide * high];
        for (int k = 0; k < wearers.Length; k++)
        {
            for (int l = 0, from = 0; l < all.Length; from += all[l++].painted.Count)
            {
                rows.Squares(people[wearers[k]], all[l]).CopyTo(colours, k * wide + from);
                if (wet) rows.Wet(people[wearers[k]], all[l]).CopyTo(colours, (wearers.Length + k) * wide + from);
            }
        }
    }

    public float RowOf(int wearer) => (wearer + 0.5f) / high;

    public CrowdShape[] Shapes(int widest)
    {
        CrowdShape One(CrowdMesh m, Vector2[] at, Vector4[] bones, Vector4[] seated, params int[][] more) => CrowdShape.Of(m, at.Select(uv => new Vector2(uv.x * wide / widest, uv.y)).ToArray(), bones, seated, null, more);
        return new[] { One(mesh, painted, bones, seated, mesh.shade) }.Concat(lighter.Select(l => One(l.mesh, l.painted, l.bones, l.seated))).ToArray();
    }

    public static Dictionary<string, CrowdPacked> All(IReadOnlyDictionary<string, PersonShape> far, PeopleRows rows, IReadOnlyList<PersonRow> people, bool wet = false, LighterFolk lighter = null)
    {
        var all = new Dictionary<string, CrowdPacked>();
        foreach (var p in people)
            if (!all.ContainsKey(p.model)) all[p.model] = new CrowdPacked(far[p.model], rows, people, wet, lighter?.Of(p.model) is { } two ? new[] { two.less, two.afar } : new PersonShape[0]);
        return all;
    }
}
