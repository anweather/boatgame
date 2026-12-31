// The eyes that stand before a loose rock of any island (667): stone<kind><nth greatest>:<metres from its side>:<bearing>[:<up>[:<how high to look, of its height>]], such as stoneBoulder3:1:40. BENCH_STONES=1 lists every rock by that name.
using System;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class StoneEyes
{
    public static bool Is(string name) => name.StartsWith("stone", StringComparison.Ordinal);

    public static (Vector3 eye, Vector3 at) Eye(string name, RaisedIsland island)
    {
        var w = name.Substring(5).Split(':');
        float N(int i, float given) => w.Length > i ? float.Parse(w[i], CultureInfo.InvariantCulture) : given;
        string kind = w[0].TrimEnd("0123456789".ToCharArray());
        var rock = Ranked(island, Enum.Parse<IslandRocks.Kind>(kind))[int.Parse(w[0].Substring(kind.Length), CultureInfo.InvariantCulture)];
        float off = N(1, 3f) + rock.size.x * 0.45f, a = N(2, 0f) * Mathf.Deg2Rad;
        float H(Vector2 p) => IslandRocks.GroundAt(island.heights, island.n, island.step, island.plan.half, p);
        var middle = new Vector2(rock.at.x, rock.at.z);
        var stood = middle + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * off;
        return (new Vector3(stood.x, Mathf.Max(H(stood), 0f) + N(3, Eyes.Up), stood.y), new Vector3(middle.x, H(middle) + rock.size.y * N(4, 0.4f), middle.y));
    }

    static IslandRocks.Rock[] Ranked(RaisedIsland island, IslandRocks.Kind kind) => island.Of<RocksStep.Made>().rocks.rocks.Where(r => r.kind == kind).OrderByDescending(r => r.size.x * r.size.y).ToArray();

    public static void Listed(RaisedIsland island)
    {
        if (Environment.GetEnvironmentVariable("BENCH_STONES") != "1") return;
        var rocks = island.Of<RocksStep.Made>().rocks;
        foreach (var kind in Enum.GetValues<IslandRocks.Kind>())
        {
            var all = Ranked(island, kind);
            for (int k = 0; k < all.Length; k++)
            {
                var r = all[k];
                float ground = IslandRocks.GroundAt(island.heights, island.n, island.step, island.plan.half, new Vector2(r.at.x, r.at.z));
                Console.WriteLine(FormattableString.Invariant($"stone{kind}{k} at {r.at.x:0.0},{r.at.z:0.0} ground {ground:0.0} wide {r.size.x:0.0} high {r.size.y:0.0} lichen {rocks.lichen[rocks.rocks.IndexOf(r)]:0.00} triangles {r.count / 3} shape {r.shape}"));
            }
        }
    }
}
