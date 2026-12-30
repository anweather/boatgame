// What of the first hours is new to a crew (PlayedVoyage.FirstEvenings): every place, kind of thing to do, person and sight with the minute it was first met, and every minute under sail with whether that water had been crossed before; read half an hour at a time, one crew's (EveningsNew) or the mean of several (Mean).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum NewKind { Place, Deed, Person, Sight }

public sealed class EveningsNew
{
    public const float SameWater = 700f, Mark = 250f;
    public const double HalfHour = 1800.0;

    readonly Dictionary<(NewKind, string), double> first = new();
    readonly List<Vector2> crossed = new();
    readonly List<(double at, double seconds, bool known)> marked = new();
    readonly SortedDictionary<int, double> sailed = new(), again = new();
    readonly Dictionary<(Vector2Int, Vector2Int), bool> ways = new();
    public int crossedAgain, inAnotherLight, inAnotherWind;
    readonly Dictionary<(Vector2Int, Vector2Int), float> winds = new();

    public IEnumerable<(double at, NewKind kind, string what)> Firsts => first.OrderBy(f => f.Value).Select(f => (f.Value, f.Key.Item1, f.Key.Item2));

    public bool Meets(NewKind kind, string what, double played) => first.TryAdd((kind, what), played);

    public double? When(NewKind kind, string what) => first.TryGetValue((kind, what), out double at) ? at : null;

    public int Count(NewKind kind, int half) => first.Count(f => f.Key.Item1 == kind && (int)(f.Value / HalfHour) == half);

    public double SailedIn(double from, double to) => marked.Where(m => m.at > from && m.at <= to).Sum(m => m.seconds);

    public double AgainIn(double from, double to) => marked.Where(m => m.known && m.at > from && m.at <= to).Sum(m => m.seconds);

    public double Sailed(int half) => sailed.GetValueOrDefault(half) / 60.0;

    public double Again(int half) => again.GetValueOrDefault(half) / 60.0;

    public void Sails(Vector2 from, Vector2 to, double left, double seconds)
    {
        var way = World.Offset(from, to);
        int marks = Mathf.Max(1, Mathf.CeilToInt(way.magnitude / Mark));
        int before = crossed.Count;
        for (int k = 0; k < marks; k++)
        {
            var at = from + way * ((k + 0.5f) / marks);
            bool known = false;
            for (int n = 0; n < before && !known; n++) known = World.Distance(crossed[n], at) < SameWater;
            int half = (int)((left + seconds * (k + 0.5) / marks) / HalfHour);
            sailed[half] = sailed.GetValueOrDefault(half) + seconds / marks;
            if (known) again[half] = again.GetValueOrDefault(half) + seconds / marks;
            marked.Add((left + seconds * (k + 0.5) / marks, seconds / marks, known));
            crossed.Add(at);
        }
    }

    static Vector2Int Square(Vector2 p) => new(Mathf.RoundToInt(p.x / SameWater), Mathf.RoundToInt(p.y / SameWater));

    public void Crossing(Vector2 from, Vector2 to, bool dark, float wind)
    {
        Vector2Int a = Square(from), b = Square(to);
        var way = a.x < b.x || a.x == b.x && a.y < b.y ? (a, b) : (b, a);
        if (ways.TryGetValue(way, out var was))
        {
            crossedAgain++;
            if (was != dark) inAnotherLight++;
            if (Mathf.Abs(winds[way] - wind) >= 1f) inAnotherWind++;
        }
        ways[way] = dark;
        winds[way] = wind;
    }

    public static string Row(string name, IReadOnlyList<EveningsNew> crews, int halves)
    {
        string Each(Func<EveningsNew, int, double> of, string form) => string.Join(" ", Enumerable.Range(0, halves).Select(h => crews.Average(c => of(c, h)).ToString(form, System.Globalization.CultureInfo.InvariantCulture).PadLeft(4)));
        return $"{name}|places {Each((c, h) => c.Count(NewKind.Place, h), "0.0")}|kinds {Each((c, h) => c.Count(NewKind.Deed, h), "0.0")}|people {Each((c, h) => c.Count(NewKind.Person, h), "0.0")}|sights {Each((c, h) => c.Count(NewKind.Sight, h), "0.0")}|sailed {Each((c, h) => c.Sailed(h), "0")}|again {Each((c, h) => c.Again(h), "0")}";
    }
}
