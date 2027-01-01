// The one or two islands of a world that get a plank walk (703): its islands nearest home over 40 m high are raised to their broken rock as players have it, and along each great wall over deep water a walk with its stair is laid as the game lays it (PlankHewn), then tried (PlankTried): walked from the landing to the bell and back, stepped off everywhere, swum back. Prints the row for PlankPlaces. Usage: islands plank-places <world>[:<key>] ... -broken-cliffs -cliffs-in-layers -no-columns -old-land [-most 2] [-seconds 900] [-every], or with -held to try every place written down under the words given after it, as a start file gives them
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

public static class PlankPlacesTool
{
    static readonly float[] Highs = { 26f, 22f, 31f, 36f };
    const float Reach = 9f;

    public static int Run(string[] args)
    {
        BrokenCliffsStep.On = true;
        BrokenCliffsStep.Folder = Path.Combine("unity/Assets/StreamingAssets", WallSets.FolderName);
        CliffsAnswered.Fill();
        if (args.Contains("-held")) return Held();
        int most = Array.IndexOf(args, "-most") is var m && m > 0 ? int.Parse(args[m + 1]) : 2;
        double longest = Array.IndexOf(args, "-seconds") is var l && l > 0 ? double.Parse(args[l + 1], System.Globalization.CultureInfo.InvariantCulture) : 900.0;
        bool every = args.Contains("-every");
        foreach (string which in args.Skip(1).TakeWhile(a => a[0] != '-'))
        {
            int world = int.Parse(which.Split(':')[0]), found = 0;
            string key = which.Contains(':') ? which.Split(':')[1] : null;
            var source = MadeIslands.Use(new IslandWorld());
            var clock = Stopwatch.StartNew();
            foreach (var placed in IslandLayout.All(world, source.InWorld.HandMade(world)).Where(p => key != null ? p.key.ToString() == key : p.recipe.peak > 40f && p.recipe.biome.id != "ice").OrderBy(p => (p.centre - World.HomeCentre).magnitude))
            {
                var plans = new List<IslandPlan>();
                source.In(world, placed.i, placed.j, plans);
                var plan = plans.Find(p => (p.centre - placed.centre).magnitude < 1f);
                if (plan == null) continue;
                var island = PlankRaised.Of(plan, world);
                string km = FormattableString.Invariant($"{world}:{placed.key}\t{placed.recipe.biome.id}\t{(placed.centre - World.HomeCentre).magnitude / 1000f:0.0} km");
                if (island.Of<BrokenCliffsStep.Made>().rock is not IslandCliffs { cliffs: { } rock }) continue;
                string why = "no wall long enough";
                var whys = new Dictionary<string, int>();
                bool holds = false;
                foreach (var place in Tried(rock, world, placed.key, plan.centre))
                {
                    string said = PlankTried.Of(place, rock, out var tried);
                    if (said == null)
                    {
                        var searched = IslandWorld.Use(new IslandWorld { PlankWalks = true, PlankTried = place });
                        said = PlankRaised.Wrong(PlankRaised.Of(place), out tried);
                        IslandWorld.Use(searched);
                        if (said != null) said = "as raised: " + said;
                    }
                    if (said != null)
                    {
                        why = said;
                        string kind = new(said.Where(c => !char.IsDigit(c)).ToArray());
                        whys[kind] = whys.GetValueOrDefault(kind) + 1;
                        continue;
                    }
                    holds = true;
                    Console.WriteLine($"{km}\tHOLDS ONE\t{tried}\n{Row(place)}");
                    if (!every) break;
                }
                if (!holds) Console.WriteLine($"{km}\t{why}\t{string.Join("; ", whys.Select(w => $"{w.Value} {w.Key}"))}");
                if (holds && ++found >= most || clock.Elapsed.TotalSeconds > longest) break;
            }
        }
        return 0;
    }

    static int Held()
    {
        int wrong = 0;
        foreach (var place in PlankPlaces.All)
        {
            IslandWorld.Use(new IslandWorld { Assets = "unity/Assets/StreamingAssets" });
            IslandWorld.Current.PlankWalks = true;
            string why = PlankRaised.Wrong(PlankRaised.Of(place), out string said);
            if (why != null) wrong++;
            Console.WriteLine($"{place.world}:{place.key}\t{(why == null ? "holds" : "WRONG: " + why)}\t{said}");
        }
        Console.WriteLine(wrong == 0 ? "all hold" : $"{wrong} do not hold");
        return wrong == 0 ? 0 : 1;
    }

    static IEnumerable<PlankPlace> Tried(BrokenCliffs rock, int world, int key, Vector2 centre)
    {
        foreach (float high in Highs)
        {
            float before = PlankStair.Long(high) + 4f;
            foreach (var site in PlankSites.Of(q => rock.Drawn(q.x, q.y), rock.half - 30f, high, Reach))
                foreach (float length in new[] { 78f, 62f })
                    foreach (var stretch in PlankSites.Stretches(site, length + before - PlankSites.Runs, 3).Take(24))
                        foreach (bool turned in new[] { false, true })
                        {
                            var line = turned ? Enumerable.Reverse(stretch).ToList() : stretch;
                            var middle = line[line.Count / 2];
                            Vector2 on = line[line.Count / 2 + 3] - line[line.Count / 2 - 3], left = new Vector2(-on.y, on.x).normalized * 9f;
                            float A(Vector2 q) => rock.Drawn(q.x, q.y);
                            yield return Rounded(new PlankPlace { world = world, key = key, centre = centre, high = high, length = length, before = before, seaLeft = A(middle + left) < A(middle - left), line = line });
                        }
        }
    }

    static PlankPlace Rounded(PlankPlace p)
    {
        p.before = Mathf.Round(p.before * 100f) / 100f;
        p.line = p.line.ConvertAll(q => new Vector2(Mathf.Round(q.x * 10f), Mathf.Round(q.y * 10f)) * 0.1f);
        return p;
    }

    static string Row(PlankPlace p) => FormattableString.Invariant($"        Of({p.world}, {p.key}, {p.centre.x:0.0}f, {p.centre.y:0.0}f, {p.length:0}f, {p.high:0}f, {p.before:0.00}f, {(p.seaLeft ? "true" : "false")}, \"{string.Join(' ', p.line.Select(q => FormattableString.Invariant($"{q.x * 10f:0},{q.y * 10f:0}")))}\"),");
}
