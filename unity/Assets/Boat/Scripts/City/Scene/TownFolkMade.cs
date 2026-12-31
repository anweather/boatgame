using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of a place at one hour made off the main thread as plain shapes, for TownFolkShown to draw: those who stand, sit and work in one lot, and those who walk as so many steps of one stride, a step's shape made once for everybody of the same dress and size (Dresses) and laid under each; each corner's place across the hour's own small palette beside it. Where people talk, whoever stands can be taken out of the one lot (Without) and turned by themselves (Own), and has a second shape with a hand held out (handsOut). Who draws a body is the place's to say (MadePlace.body). Where the town has a wardrobe (TownDress.On) no shape is made at all: only who, where and which way they walk; what they do is read from the town's file (Wears), for to work it out again would stop the game for most of a minute.
public struct TownStoodOne
{
    public Vector3 at;
    public float turn, tall;
    public PlacePose pose;
    public bool here, walks;
}

public sealed class TownFolkMade
{
    public const int Phases = 12, Dresses = 12, InAPart = 16;
    public const float Cell = 32f;

    public sealed class Shape
    {
        public readonly List<Vector3> vertices = new(), normals = new();
        public readonly List<Vector2> uvs = new();
        public readonly List<int> triangles = new();
    }

    public readonly Shape still;
    public readonly PlacePerson[] standing;
    public readonly TownPerson[] those;
    public readonly List<(PlacePerson who, int vertices, int triangles)> from = new();
    public readonly Dictionary<int, Shape> handsOut = new();
    public readonly List<(TownStroll stroll, Shape[] steps)> walkers = new();
    public readonly List<Color> palette = new();
    public readonly MadePlace place;
    public readonly bool dressed;
    public readonly Vector3 middle;
    public readonly TownStroll[] strolls;

    public static IReadOnlyList<TownPerson>[] ByPlace(IReadOnlyList<TownPerson> folk, float cell, float high, int most)
    {
        var parts = new List<IReadOnlyList<TownPerson>> { folk.Where(p => p.Walks).ToArray() };
        foreach (var here in folk.Where(p => !p.Walks).GroupBy(p => (x: Mathf.FloorToInt(p.who.at.x / cell), z: Mathf.FloorToInt(p.who.at.z / cell), y: Mathf.FloorToInt(p.who.at.y / high))).OrderBy(g => g.Key.x).ThenBy(g => g.Key.z).ThenBy(g => g.Key.y))
            foreach (var part in here.Select((p, i) => (p, i)).GroupBy(c => c.i / most)) parts.Add(part.Select(c => c.p).ToArray());
        return parts.ToArray();
    }

    public static TownFolkMade[] Parted(MadePlace place, IReadOnlyList<TownPerson> folk, bool talks = false, Func<PlacePerson, PlacePerson> handOut = null) => Middle(folk) is var middle ? ByPlace(folk, Cell, Cell, InAPart).Select(p => new TownFolkMade(place, p, talks, handOut, middle)).ToArray() : null;

    static Vector3 Middle(IReadOnlyList<TownPerson> folk) => folk.Count == 0 ? Vector3.zero : folk.Aggregate(Vector3.zero, (sum, p) => sum + p.who.at) / folk.Count;

    public static bool Low(PlacePerson p) => p.pose is PlacePose.Sit or PlacePose.Floor or PlacePose.Mend;

    public static PlacePerson Dressed(PlacePerson p) => new(Vector3.zero, 0f, p.pose, p.number % Dresses, p.Young ? 1.12f : 1.7f, p.cloth, p.old, p.dress);

    public TownFolkMade(MadePlace place, IReadOnlyList<TownPerson> folk, bool talks = false, Func<PlacePerson, PlacePerson> handOut = null, Vector3? middle = null)
    {
        this.middle = middle ?? Middle(folk);
        var standing = folk.Where(f => !f.Walks).ToArray();
        those = standing;
        this.standing = standing.Select(f => f.who).ToArray();
        this.place = place;
        var walking = folk.Where(f => f.Walks).ToArray();
        dressed = TownDress.On(place);
        strolls = dressed ? walking.Select(w => new TownStroll(w)).ToArray() : Array.Empty<TownStroll>();
        still = new Shape();
        if (dressed) return;
        var dress = walking.Select(w => Dressed(w.who)).GroupBy(Key).ToDictionary(g => g.Key, g => g.First());
        var keys = dress.Keys.ToArray();
        var gives = talks ? standing.Where(f => Upright(f.who)).Select(f => f.who).ToArray() : Array.Empty<PlacePerson>();
        int stood = keys.Length * Phases, all = stood + standing.Length;
        var skins = new PersonSkins[all + gives.Length];
        LowWork.For(0, skins.Length, i =>
        {
            skins[i] = new PersonSkins();
            if (i < stood) place.body(dress[keys[i / Phases]], skins[i], 2f * Mathf.PI * (i % Phases) / Phases);
            else place.body(i < all ? standing[i - stood].who : HandOut(handOut != null ? handOut(gives[i - all]) : gives[i - all]), skins[i], float.NaN);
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
        for (int i = stood; i < all; i++)
        {
            from.Add((standing[i - stood].who, still.vertices.Count, still.triangles.Count));
            Lay(still, skins[i], looks);
        }
        for (int i = all; i < skins.Length; i++) Lay(handsOut[gives[i - all].number] = new Shape(), skins[i], looks);
        var of = Enumerable.Range(0, keys.Length).ToDictionary(k => keys[k], k => steps.Skip(k * Phases).Take(Phases).ToArray());
        foreach (var w in walking) walkers.Add((new TownStroll(w), of[Key(Dressed(w.who))]));
    }

    public static Func<PlacePerson, (string outfit, string act)> Wears(MadePlace place, TownPerson p) => place.lives != null ? _ => (null, p.does) : place.wears;

    public static bool Upright(PlacePerson p) => !p.Young && p.pose is PlacePose.Stand or PlacePose.Wave or PlacePose.Give or PlacePose.Reach or PlacePose.Work;

    static PlacePerson HandOut(PlacePerson p) => new(Vector3.zero, 0f, p.pose == PlacePose.BothOut ? PlacePose.BothOut : PlacePose.HandOut, p.number, p.tall, p.cloth, p.old, p.dress);

    public Shape Own(int k)
    {
        var (who, first, tri) = from[k];
        int until = k + 1 < from.Count ? from[k + 1].vertices : still.vertices.Count, end = k + 1 < from.Count ? from[k + 1].triangles : still.triangles.Count;
        var back = Quaternion.Euler(0f, -who.turn, 0f);
        var own = new Shape();
        for (int i = first; i < until; i++)
        {
            own.vertices.Add(back * (still.vertices[i] - who.at));
            own.normals.Add(back * still.normals[i]);
            own.uvs.Add(still.uvs[i]);
        }
        for (int i = tri; i < end; i++) own.triangles.Add(still.triangles[i] - first);
        return own;
    }

    public List<int> Without(ICollection<int> numbers)
    {
        var left = new List<int>(still.triangles.Count);
        for (int k = 0; k < from.Count; k++)
        {
            int end = k + 1 < from.Count ? from[k + 1].triangles : still.triangles.Count;
            if (!numbers.Contains(from[k].who.number)) left.AddRange(still.triangles.GetRange(from[k].triangles, end - from[k].triangles));
        }
        return left;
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
