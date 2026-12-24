using System;
using System.IO;

// Experiment #1723: is a line of cloud over the edge where two wind belts blow together, and a clear lane where they blow apart, a true sign of the wind a crew feels? Run: dotnet run -c Release --project core/Experiments/E1723 -- <folder> [truth, no-breezes or more: one part alone]
public static class Program
{
    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1723", part = args.Length > 1 ? args[1] : "";
        Directory.CreateDirectory(folder);
        if (part == "" || part == "truth") Truth.Say(folder);
        if (part == "" || part == "more") Truth.SayMore(folder);
        Truth.Breezes = false;
        if (part == "" || part == "no-breezes") Truth.Say(folder);
    }
}
