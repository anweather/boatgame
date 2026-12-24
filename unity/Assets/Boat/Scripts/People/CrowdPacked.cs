using System.Collections.Generic;
using UnityEngine;

// One build of the crowd packed for the card (#149, #1647): CrowdMesh's points with where each is painted from, its two bones and how far it moves when seated, and the colours of everybody who wears the build, a row a person. Plain sums, so a worker makes them; VillageCrowd only hands them over.
public sealed class CrowdPacked
{
    public readonly CrowdMesh mesh;
    public readonly Vector2[] painted;
    public readonly Vector4[] bones, seated;
    public readonly int wide, high;
    public readonly int[] wearers;
    public readonly Color32[] colours;

    public CrowdPacked(PersonShape shape, PeopleRows rows, IReadOnlyList<PersonRow> people, bool wet = false)
    {
        mesh = new CrowdMesh(shape);
        wide = shape.painted.Count;
        painted = new Vector2[mesh.Vertices];
        bones = new Vector4[mesh.Vertices];
        seated = new Vector4[mesh.Vertices];
        for (int v = 0; v < painted.Length; v++)
        {
            painted[v] = new Vector2((mesh.squares[v] + 0.5f) / wide, mesh.parts[v] is PersonPiece.Hat or PersonPiece.Band ? 1f : 0f);
            bones[v] = new Vector4(mesh.first[v], mesh.second[v], mesh.share[v], 0f);
            seated[v] = new Vector4(mesh.seated[v].x, mesh.seated[v].y, mesh.seated[v].z, 0f);
        }
        var wear = new List<int>();
        for (int i = 0; i < people.Count; i++)
            if (people[i].model == shape.name) wear.Add(i);
        wearers = wear.ToArray();
        high = wearers.Length * (wet ? 2 : 1);
        colours = new Color32[wide * high];
        for (int k = 0; k < wearers.Length; k++)
        {
            rows.Squares(people[wearers[k]], shape).CopyTo(colours, k * wide);
            if (wet) rows.Wet(people[wearers[k]], shape).CopyTo(colours, (wearers.Length + k) * wide);
        }
    }

    public float RowOf(int wearer) => (wearer + 0.5f) / high;

    public static Dictionary<string, CrowdPacked> All(IReadOnlyDictionary<string, PersonShape> far, PeopleRows rows, IReadOnlyList<PersonRow> people, bool wet = false)
    {
        var all = new Dictionary<string, CrowdPacked>();
        foreach (var p in people)
            if (!all.ContainsKey(p.model)) all[p.model] = new CrowdPacked(far[p.model], rows, people, wet);
        return all;
    }
}
