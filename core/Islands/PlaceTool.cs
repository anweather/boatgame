using System;
using System.Linq;
using System.Reflection;

// How a place's own tool is found (Program): a class marked with the word it answers to, its Run given the arguments, so a new place's tool names itself and no list holds it.
[AttributeUsage(AttributeTargets.Class)]
public sealed class PlaceToolAttribute : Attribute
{
    public readonly string word;

    public PlaceToolAttribute(string word) => this.word = word;

    public static Func<string[], int> Find(string word)
    {
        var tool = typeof(PlaceToolAttribute).Assembly.GetTypes().FirstOrDefault(t => t.GetCustomAttribute<PlaceToolAttribute>()?.word == word);
        return tool == null ? null : (Func<string[], int>)tool.GetMethod("Run", BindingFlags.Public | BindingFlags.Static).CreateDelegate(typeof(Func<string[], int>));
    }
}
