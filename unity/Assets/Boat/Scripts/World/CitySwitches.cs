using System;
using System.Collections.Generic;

// One switch a city for the three great cities that stand by themselves (the one above the clouds, the one in the cave, the one under the sea): each is read as the words of all that is its own, and the game begins at that city's own first look. A thing to do there that has a beginning of its own when its switch is typed alone waits in the city instead (InTheCity after its name). One city a game, the first one typed; -not and a name leaves a part of it out; without a switch nothing here changes a word. How to walk them: docs/work/walk-the-three-cities.md.
public static class CitySwitches
{
    public const string AboveTheClouds = "-city-above-the-clouds", InTheCave = "-city-in-the-cave", UnderTheSea = "-city-under-the-sea", InTheCity = "in-the-city", Hollow = "-hollow", HollowWays = "-hollow-ways";

    public static readonly (string flag, string[] words)[] All =
    {
        (AboveTheClouds, new[] { "-town", "peak-hanging", "-town-start", "-hold-the-rope", InTheCity }),
        (InTheCave, new[] { Hollow, HollowWays, InTheCity, "-the-chair", InTheCity, "-sleeping-hill" }),
        (UnderTheSea, new[] { "-the-deep", "-the-deep-start", "-the-third-note", InTheCity }),
    };

    public static string[] Given(string[] typed)
    {
        int at = Array.FindIndex(typed, w => Array.Exists(All, c => c.flag == w));
        if (at < 0) return typed;
        var words = Array.Find(All, c => c.flag == typed[at]).words;
        var left = AllNew.LeftOut(typed);
        var given = new List<string>();
        for (int i = 0; i < typed.Length; i++)
        {
            if (i == at) Add(given, words, typed, left);
            else if (!Array.Exists(All, c => c.flag == typed[i])) given.Add(typed[i]);
        }
        return given.ToArray();
    }

    static void Add(List<string> given, string[] words, string[] typed, List<string> left)
    {
        bool adds = false;
        foreach (string w in words)
        {
            if (w[0] == '-') adds = Array.IndexOf(typed, w) < 0 && !left.Contains(w);
            if (adds) given.Add(w);
        }
    }
}
