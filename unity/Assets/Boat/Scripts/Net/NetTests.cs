// The two-player tests' switches (R03, D22): each test names its own -net-test-* switch where it is written (a static Register run at load, RuntimeInitializeOnLoadMethod, kept in a build) and NetSession starts every one the command line asks for, in the order of their switches; NetSession lists none of them. The test report's pieces are the same: each module adds what the once-a-second report says of its things, at a stated place in the line.
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public static class NetTests
{
    static readonly SortedDictionary<string, SortedDictionary<string, Action<GameObject>>> switches = new(StringComparer.Ordinal);
    static readonly SortedDictionary<int, Action<StringBuilder>> pieces = new();

    public static IEnumerable<string> Switches => switches.Keys;

    public static void Add(string name, string what, Action<GameObject> start)
    {
        if (!switches.TryGetValue(name, out var starts)) switches[name] = starts = new SortedDictionary<string, Action<GameObject>>(StringComparer.Ordinal);
        starts[what] = start;
    }

    public static void Add<T>(string name) where T : Component => Add(name, typeof(T).Name, go => Once<T>(go));

    public static T Once<T>(GameObject go) where T : Component => go.TryGetComponent(out T had) ? had : go.AddComponent<T>();

    public static void StartAsked(GameObject on, string[] args)
    {
        foreach (var s in switches)
            if (Array.IndexOf(args, s.Key) >= 0)
                foreach (var start in s.Value.Values) start(on);
    }

    public static void Reports(int place, Action<StringBuilder> piece) => pieces[place] = piece;

    public static void Report(StringBuilder into)
    {
        foreach (var piece in pieces.Values) piece(into);
    }
}
