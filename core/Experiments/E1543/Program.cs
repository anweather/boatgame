// Experiment #1543 (T162): lists seed 1's made islands with high ground.
using System;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static void Main(string[] args)
    {
        var placed = IslandLayout.All(1, IslandWorld.Current.HandMade(1));
        var ws = WorldSites.Make(1, placed);
        Console.WriteLine($"{placed.Count} islands");
        foreach (var p in placed.Where(p => p.recipe.peak >= 40f && !p.recipe.Grown).OrderBy(p => p.recipe.form).ThenBy(p => -p.recipe.peak))
            Console.WriteLine($"{p.key} {World.Distance(p.centre, World.HomeCentre) / 1000f:0} km {ws.GrantOf(p)} at {p.centre} | {p.recipe.Line()}");
    }
}
