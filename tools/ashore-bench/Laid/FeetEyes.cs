// Eyes before the ground at an island's cliffs' feet (-cliff-feet, 597): `foot<nth>:<metres>:<up>[:<turned>]` stands so far out from the toe of the nth greatest heap of fallen rock on dry land and looks at the rock's foot, `surf<nth>:...` the same where the sea reaches it; the heaps differ with the switch and so does their order: to set two pictures beside each other take the eye the bench prints and give both `at<x:y:z>><x:y:z>`; `fall<nth>:<metres>:<up>[:<turned>]` before the island's nth highest fall of a river. With BENCH_FEET_COUNT=1 GorgeLaid says how many triangles the heaps, their stones and the rest of the rock take.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class FeetEyes
{
    const float Every = 4f, Apart = 60f, Deep = 0.55f;

    public static bool Is(string name) => name.Length > 4 && (name.StartsWith("fall", StringComparison.Ordinal) || name.StartsWith("foot", StringComparison.Ordinal) || name.StartsWith("surf", StringComparison.Ordinal)) && char.IsDigit(name[4]);

    static BrokenCliffs Of(RaisedIsland island) => island.Of<BrokenCliffsStep.Made>().rock is IslandCliffs of ? of.cliffs : throw new InvalidOperationException("no broken cliffs here: --cliffs");

    static List<(Vector2 at, Vector2 way)> Places(BrokenCliffs of, bool wet)
    {
        var all = new List<(float much, Vector2 at, Vector2 way)>();
        float half = (of.n - 1) * of.step * 0.5f;
        for (float z = -half; z < half; z += Every)
            for (float x = -half; x < half; x += Every)
            {
                float here = of.HeapShare(x, z), ground = of.Drawn(x, z);
                if (here < Deep || !of.InHole(x, z)) continue;
                var way = new Vector2(of.Drawn(x - 6f, z) - of.Drawn(x + 6f, z), of.Drawn(x, z - 6f) - of.Drawn(x, z + 6f));
                if (way.magnitude < 0.5f) continue;
                way = way.normalized;
                float off = of.Drawn(x + way.x * 14f, z + way.y * 14f), rises = of.Drawn(x - way.x * 16f, z - way.y * 16f) - ground;
                if (wet != off < 0.3f || off > ground + 1f || rises < 9f) continue;
                float much = 0f;
                for (int k = -4; k <= 4; k++) much += of.HeapShare(x - way.y * 4f * k, z + way.x * 4f * k);
                all.Add((much + 0.05f * Mathf.Min(rises, 30f), new Vector2(x, z), way));
            }
        all.Sort((a, b) => b.much.CompareTo(a.much));
        var kept = new List<(Vector2, Vector2)>();
        foreach (var (_, at, way) in all)
            if (kept.TrueForAll(k => (k.Item1 - at).magnitude > Apart)) kept.Add((at, way));
        return kept;
    }

    static readonly Dictionary<string, (Vector3, Vector3)> known = new();

    public static (Vector3, Vector3) Eye(string name, RaisedIsland island) => known.TryGetValue(name, out var eye) ? eye : known[name] = Found(name, island);

    static (Vector3, Vector3) Found(string name, RaisedIsland island)
    {
        var said = Array.ConvertAll(name.Substring(4).Split(':'), x => float.Parse(x, CultureInfo.InvariantCulture));
        if (name[1] == 'a') return Fall(name, said, island);
        var of = Of(island);
        var places = Places(of, name[0] == 's');
        var (at, way) = places[(int)said[0]];
        float turn = (said.Length > 3 ? said[3] : 0f) * Mathf.Deg2Rad, toe = 0f;
        while (toe < 24f && of.HeapShare(at.x + way.x * toe, at.y + way.y * toe) > 0.02f) toe += 1f;
        var from = at + way * toe;
        var leans = new Vector2(way.x * Mathf.Cos(turn) - way.y * Mathf.Sin(turn), way.y * Mathf.Cos(turn) + way.x * Mathf.Sin(turn));
        var eye = from + leans * said[1];
        float stands = Mathf.Max(0f, of.InHole(eye.x, eye.y) ? of.TopAt(eye.x, eye.y) : of.Drawn(eye.x, eye.y));
        Console.WriteLine($"{name}: place {(int)said[0]} of {places.Count}, heap at {at.x:0}:{at.y:0}, toe {toe:0} m out, eye {eye.x:0.0}:{stands + said[2]:0.0}:{eye.y:0.0}");
        return (new Vector3(eye.x, stands + said[2], eye.y), new Vector3(at.x, of.Drawn(at.x, at.y) + 1f + 0.06f * said[1], at.y));
    }

    static (Vector3, Vector3) Fall(string name, float[] said, RaisedIsland island)
    {
        var land = RiverGround.In(island.plan.made)?.land ?? throw new InvalidOperationException("no river here: --river");
        var falls = new List<RiverFall>(land.EveryFall);
        falls.Sort((a, b) => b.High.CompareTo(a.High));
        if (said[0] == 0f && said[1] == 0f) foreach (var f in falls) Console.WriteLine($"fall {f.High:0.0} m high, {2f * f.half:0.0} wide at {f.at.x:0}:{f.at.y:0}");
        var fall = falls[(int)said[0]];
        float turn = (said.Length > 3 ? said[3] : 0f) * Mathf.Deg2Rad;
        var way = new Vector2(fall.way.x * Mathf.Cos(turn) - fall.way.y * Mathf.Sin(turn), fall.way.y * Mathf.Cos(turn) + fall.way.x * Mathf.Sin(turn));
        var eye = fall.at + fall.way + way * said[1];
        float stands = Mathf.Max(land.At(eye).ground, fall.foot);
        Console.WriteLine($"{name}: fall {fall.High:0.0} m high, {2f * fall.half:0.0} wide of {falls.Count}");
        return (new Vector3(eye.x, stands + said[2], eye.y), new Vector3(fall.at.x + fall.way.x, fall.foot + 0.5f * fall.High, fall.at.y + fall.way.y));
    }

    public static string Counted(IBrokenRock rock, IEnumerable<CliffKey> shown)
    {
        if (rock is not IslandCliffs of) return "";
        long heap = 0, stones = 0, whole = 0;
        int blocks = 0;
        foreach (var key in shown)
        {
            var piece = of.Piece(key, out _);
            var skin = key.level == CliffKey.Finest ? CliffPiece.Skin(of.cliffs, key, out _) : default;
            whole += piece.rock.tris.Length / 3;
            for (int t = 0; t < piece.rock.tris.Length; t += 3)
                if (piece.rock.corners[piece.rock.tris[t]].look.b == CliffPiece.Fallen) heap++;
            foreach (var s in CliffPiece.StonesDrawn(of.cliffs, key, skin.at, skin.tris))
            {
                stones += ((of.cliffs.feet && key.level == CliffKey.Finest ? CliffBlocks.Of(s.shape, s.size)?.tris : null) ?? CliffSolid.Shape(s.shape).tris).Length / 3;
                blocks++;
            }
        }
        return $"feet: heap {heap}, stones {stones} in {blocks} blocks, together {heap + stones}, of {whole} triangles of rock";
    }
}
