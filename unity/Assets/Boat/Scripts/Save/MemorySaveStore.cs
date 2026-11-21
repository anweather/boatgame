using System.Collections.Generic;

// The saves kept in memory (B173), for tests: a name and its text; a move onto a name already there fails, as a file's does.
public sealed class MemorySaveStore : ISaveStore
{
    public readonly Dictionary<string, string> Texts = new();

    public bool Has(string name) => Texts.ContainsKey(name);

    public string Text(string name) => Texts.TryGetValue(name, out string text) ? text : throw new KeyNotFoundException(name);

    public void Put(string name, string text) => Texts[name] = text;

    public void Copy(string from, string to) => Texts[to] = Text(from);

    public void Move(string from, string to)
    {
        if (Texts.ContainsKey(to)) throw new System.IO.IOException(to + " is there already");
        Texts[to] = Text(from);
        Texts.Remove(from);
    }

    public void Remove(string name) => Texts.Remove(name);
}
