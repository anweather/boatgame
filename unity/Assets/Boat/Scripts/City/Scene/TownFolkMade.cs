using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of a place at one hour made off the main thread as plain shapes, for TownFolkShown to draw: those who stand, sit and work in one lot, and those who walk as so many steps of one stride, a step's shape made once for everybody of the same dress and size (Dresses) and laid under each; each corner's place across the hour's own small palette beside it. Who draws a body is the place's to say (MadePlace.body).
public sealed class TownFolkMade
{
    public const int Phases = 12, Dresses = 12;

    public sealed class Shape
    {
        public readonly List<Vector3> vertices = new(), normals = new();
        public readonly List<Vector2> uvs = new();
        public readonly List<int> triangles = new();
    }

    public readonly Shape still;
    public readonly PlacePerson[] standing;
    public readonly List<(TownStroll stroll, Shape[] steps)> walkers = new();
    public readonly List<Color> palette = new();

    public static PlacePerson Dressed(PlacePerson p) => new(Vector3.zero, 0f, p.pose, p.number % Dresses, p.Young ? 1.12f : 1.7f, p.cloth, p.old, p.dress);

    public TownFolkMade(MadePlace place, IReadOnlyList<TownPerson> folk)
    {
        var standing = folk.Where(f => !f.Walks).ToArray();
        this.standing = standing.Select(f => f.who).ToArray();
        var walking = folk.Where(f => f.Walks).ToArray();
        var dress = walking.Select(w => Dressed(w.who)).GroupBy(Key).ToDictionary(g => g.Key, g => g.First());
        var keys = dress.Keys.ToArray();
        var skins = new PersonSkins[keys.Length * Phases + standing.Length];
        LowWork.For(0, skins.Length, i =>
        {
            skins[i] = new PersonSkins();
            if (i < keys.Length * Phases) place.body(dress[keys[i / Phases]], skins[i], 2f * Mathf.PI * (i % Phases) / Phases);
            else place.body(standing[i - keys.Length * Phases].who, skins[i], float.NaN);
        });
        var looks = new Dictionary<string, int>();
        foreach (var (look, skin) in skins.SelectMany(s => s.all))
            if (!looks.ContainsKey(look))
            {
                looks[look] = palette.Count;
                palette.Add(skin.colour);
            }
        var steps = new Shape[keys.Length * Phases];
        LowWork.For(0, steps.Length, i => Lay(steps[i] = new Shape(), skins[i], looks));
        still = new Shape();
        for (int i = steps.Length; i < skins.Length; i++) Lay(still, skins[i], looks);
        var of = Enumerable.Range(0, keys.Length).ToDictionary(k => keys[k], k => steps.Skip(k * Phases).Take(Phases).ToArray());
        foreach (var w in walking) walkers.Add((new TownStroll(w), of[Key(Dressed(w.who))]));
    }

    static (PlacePose, int, bool, bool, Color?, PersonDress?) Key(PlacePerson p) => (p.pose, p.number, p.Young, p.old, p.cloth, p.dress);

    void Lay(Shape into, PersonSkins from, Dictionary<string, int> looks)
    {
        foreach (var (look, s) in from.all)
        {
            int first = into.vertices.Count;
            var u = new Vector2((looks[look] + 0.5f) / palette.Count, 0.5f);
            into.vertices.AddRange(s.vertices);
            into.normals.AddRange(s.normals);
            for (int i = 0; i < s.vertices.Count; i++) into.uvs.Add(u);
            foreach (int t in s.triangles) into.triangles.Add(first + t);
        }
    }
}
