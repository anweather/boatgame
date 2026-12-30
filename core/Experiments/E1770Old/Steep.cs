// How much of an island's inland is steep enough for the broken cliffs to take (#1770), today beside worn: `steep <biome> <from> <to>`, hectares by island.
using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Steep
{
    public static void Said(string biome, int from, int to)
    {
        for (int w = from; w <= to; w++)
            Parallel.ForEach(IslandLayout.All(w, IslandWorld.Current.HandMade(w)).Where(p => p.recipe.biome.id == biome && OldLandKind.YearsOf(p.recipe) > 0).ToList(), p =>
            {
                var today = IslandMaker.Fitted(p.recipe, out _);
                var r = p.recipe.Copied();
                r.Granted = SiteGrant.None;
                r.Aged();
                var worn = IslandMaker.Fitted(r, out _);
                var (a, atA) = Of(today);
                var (b, atB) = Of(worn);
                Console.WriteLine($"{w}:{p.key} {biome} radius {p.recipe.radius:0} peak {p.recipe.peak:0}: steep inland {a:0.00} ha today, {b:0.00} ha worn, worn e.g. {atB}");
            });
    }

    static (float, Vector2) Of(IslandShape shape)
    {
        const float Step = 2f, Inland = 45f;
        float reach = shape.recipe.LandReach;
        int many = 0;
        var at = Vector2.zero;
        for (float y = -reach; y < reach; y += Step)
            for (float x = -reach; x < reach; x += Step)
            {
                var p = new Vector2(x, y);
                float h = shape.Height(p);
                if (h < 6f || shape.Inland(p, out _) < Inland) continue;
                float dx = shape.Height(p + Vector2.right * Step) - h, dy = shape.Height(p + Vector2.up * Step) - h;
                if (dx * dx + dy * dy < BrokenCliffs.Joins * BrokenCliffs.Joins * Step * Step) continue;
                many++;
                at = p;
            }
        return (many * Step * Step / 10000f, at);
    }
}
