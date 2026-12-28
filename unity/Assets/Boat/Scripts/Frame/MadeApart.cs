using System;
using System.Collections.Generic;

// The things of one place made one by one and apart (#1784): what cannot be made is left out alone and written down with why, so the rest still stands; whoever lays the place in the game says each once (ToSay), and the tests fail on any.
public sealed class MadeApart
{
    static readonly HashSet<string> said = new();

    public readonly List<(string what, Exception why)> left = new();

    public bool Try(string what, Action makes)
    {
        try
        {
            makes();
            return true;
        }
        catch (Exception why) when (why is not OutOfMemoryException)
        {
            left.Add((what, why));
            return false;
        }
    }

    public T Try<T>(string what, Func<T> makes) where T : class
    {
        T made = null;
        return Try(what, () => { made = makes(); }) ? made : null;
    }

    public List<string> ToSay(string place, int world)
    {
        var news = new List<string>();
        foreach (var (what, why) in left)
            lock (said)
                if (said.Add($"{world} {place} {what}")) news.Add($"LEFT OUT in world {world}, {place}: {what} could not be made, the rest stands. {why}");
        return news;
    }

    public static void ForgetSaid()
    {
        lock (said) said.Clear();
    }
}
