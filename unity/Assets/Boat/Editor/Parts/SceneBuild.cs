// What the scene's parts hand each other while the scene is built (R02): each thing a part lays that a later part needs, put under a name and taken by it, and the boats that play together over the network in the order they were laid.
using System.Collections.Generic;

public class SceneBuild
{
    readonly Dictionary<string, object> things = new();

    public readonly List<UnityEngine.Component> Networked = new();

    public void Put(string name, object thing) => things[name] = thing;

    public T Get<T>(string name) => things.TryGetValue(name, out var thing) ? (T)thing : throw new KeyNotFoundException($"no scene part has laid \"{name}\" before this one");
}
