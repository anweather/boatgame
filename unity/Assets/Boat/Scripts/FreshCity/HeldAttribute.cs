using System;

// What a value of a city's recipe is, in plain words, and between what it may lie (#1794): RecipeRead tells a mistake by it, and a test holds that every value has one.
[AttributeUsage(AttributeTargets.Field)]
public sealed class HeldAttribute : Attribute
{
    public readonly string what;
    public readonly float least, most;

    public HeldAttribute(string what, float least = float.MinValue, float most = float.MaxValue)
    {
        this.what = what;
        this.least = least;
        this.most = most;
    }
}
