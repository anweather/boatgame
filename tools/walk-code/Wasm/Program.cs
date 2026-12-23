using System.Collections.Generic;
using System.Runtime.InteropServices.JavaScript;
using UnityEngine;

// The door from the page into the game's code run by .NET in the browser: numbers in, numbers out.
public static partial class Door
{
    public static void Main() { }

    static readonly List<Vector3> people = new();
    static readonly double[] gone = new double[3];

    [JSExport]
    public static double Round() => SolidFolk.Round;

    [JSExport]
    public static void Stand(double[] at)
    {
        people.Clear();
        for (int i = 0; i + 2 < at.Length; i += 3) people.Add(new Vector3((float)at[i], (float)at[i + 1], (float)at[i + 2]));
        SolidFolk.Stand(people, people);
    }

    [JSExport]
    public static double[] Step(double x, double y, double z, double dx, double dy, double dz)
    {
        var s = SolidFolk.Step(new Vector3((float)x, (float)y, (float)z), new Vector3((float)dx, (float)dy, (float)dz));
        (gone[0], gone[1], gone[2]) = (s.x, s.y, s.z);
        return gone;
    }

    [JSExport]
    public static double Everybody()
    {
        float all = 0f;
        foreach (var p in people) all += SolidFolk.Step(p, new Vector3(0.02f, 0f, 0.01f)).x;
        return all;
    }

    [JSExport]
    public static double[] Same()
    {
        var all = Thousand.All();
        var out_ = new double[all.Count];
        for (int i = 0; i < out_.Length; i++) out_[i] = all[i];
        return out_;
    }
}
