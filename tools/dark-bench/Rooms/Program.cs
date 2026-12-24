// t
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public static class Program
{
    public static void Main()
    {
        foreach (var city in KitBuildings.All.OfType<KitCity>())
            foreach (var t in city.types)
            {
                KitRecipe r = null;
                try { r = KitBuildings.Make(city.id, t.name, 9f, 9f, 3, 0); } catch (Exception e) { Console.WriteLine(city.id + " " + t.name + " " + e.GetType().Name); continue; }
                if (r == null || r.thresholds.Count() == 0) continue;
                var w = r.rooms.Where(q => q.walled).ToList();
                if (w.Count == 0) { Console.WriteLine($"{city.id} {t.name}: no walled"); continue; }
                Console.WriteLine($"{city.id} {t.name}: rooms {string.Join(" | ", w.Select(q => $"{q.lo} {q.hi} roof {q.roof}"))} doors {string.Join(" | ", r.thresholds.Select(q => $"{q.lo} {q.hi} face {q.Face}"))} windows {string.Join(" | ", r.windows.Select(q => $"{q.at} {q.size}"))} block {(r.block.Count > 0 ? r.block.Max(b => b.at.y + b.size.y / 2) : -1)}");
            }
    }
}
