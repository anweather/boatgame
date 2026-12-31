// Eyes before an island's greatest walls (-no-columns, 618): `cliff<nth>:<metres>[:<up>[:<turned>]]` stands so far off the shore under the nth greatest wall over the sea and looks at its middle, `crag<nth>:...` so far out from the foot of the nth greatest wall anywhere, on the ground. A wall is told by the height map alone, which no rock's look moves, so an eye is the same one with a switch and without.
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public static class CliffEyes
{
    const float Every = 6f, Apart = 90f, Behind = 26f, Aside = 9f, Ashore = 70f, LeastRise = 9f;

    public static bool Is(string name) => name.Length > 5 && (name.StartsWith("cliff", StringComparison.Ordinal) || name.StartsWith("crag", StringComparison.Ordinal)) && char.IsDigit(name[name[1] == 'l' ? 5 : 4]);

    readonly struct Wall
    {
        public readonly Vector2 at, way;
        public readonly float much, rises;

        public Wall(Vector2 at, Vector2 way, float much, float rises) => (this.at, this.way, this.much, this.rises) = (at, way, much, rises);
    }

    static float High(RaisedIsland island, Vector2 p) => BeachPlants.GroundAt(island.heights, island.n, island.step, island.plan.half, p);

    static float Shore(RaisedIsland island, Vector2 at, Vector2 way)
    {
        for (float off = 0f; off < Ashore; off += 2f)
            if (High(island, at + way * off) < -0.3f) return off;
        return -1f;
    }

    static bool Open(RaisedIsland island, Vector2 from, Vector2 way, float metres, float over)
    {
        for (float off = 4f; off < metres; off += 6f)
            if (High(island, from + way * off) > over) return false;
        return true;
    }

    static List<Wall> Walls(RaisedIsland island, bool wet)
    {
        var all = new List<Wall>();
        float half = island.plan.half - 40f;
        for (float z = -half; z < half; z += Every)
            for (float x = -half; x < half; x += Every)
            {
                var at = new Vector2(x, z);
                float here = High(island, at);
                if (here < -0.5f || wet && here > 14f) continue;
                var way = new Vector2(High(island, at - new Vector2(7f, 0f)) - High(island, at + new Vector2(7f, 0f)), High(island, at - new Vector2(0f, 7f)) - High(island, at + new Vector2(0f, 7f)));
                if (way.magnitude < 7f) continue;
                way = way.normalized;
                var side = new Vector2(-way.y, way.x);
                float much = 0f, rises = High(island, at - way * Behind) - here;
                if (rises < LeastRise) continue;
                for (int k = -4; k <= 4; k++) much += Mathf.Clamp(High(island, at + side * (Aside * k) - way * Behind) - High(island, at + side * (Aside * k) + way * 5f), 0f, 60f);
                if (wet)
                {
                    float shore = Shore(island, at, way);
                    if (shore < 0f || !Open(island, at + way * (shore + 4f), way, 320f, 0.5f)) continue;
                    much /= 1f + shore / 40f;
                }
                else if (!Open(island, at + way * 2f, way, 24f, here + 1.5f)) continue;
                all.Add(new Wall(at, way, much, rises));
            }
        all.Sort((a, b) => b.much.CompareTo(a.much));
        var kept = new List<Wall>();
        foreach (var w in all)
            if (kept.TrueForAll(k => (k.at - w.at).magnitude > Apart)) kept.Add(w);
        return kept;
    }

    static readonly Dictionary<bool, List<Wall>> known = new();

    public static (Vector3, Vector3) Eye(string name, RaisedIsland island)
    {
        bool wet = name[1] == 'l';
        var said = Array.ConvertAll(name.Substring(wet ? 5 : 4).Split(':'), x => float.Parse(x, CultureInfo.InvariantCulture));
        if (!known.TryGetValue(wet, out var walls)) known[wet] = walls = Walls(island, wet);
        if (walls.Count == 0) throw new InvalidOperationException($"no wall {(wet ? "over the sea" : "")} here");
        var wall = walls[Mathf.Min((int)said[0], walls.Count - 1)];
        float up = said.Length > 2 ? said[2] : wet ? 2.4f : 1.7f, turned = (said.Length > 3 ? said[3] : 0f) * Mathf.Deg2Rad;
        var way = new Vector2(wall.way.x * Mathf.Cos(turned) - wall.way.y * Mathf.Sin(turned), wall.way.y * Mathf.Cos(turned) + wall.way.x * Mathf.Sin(turned));
        var eye = wall.at + way * (said[1] + (wet ? Shore(island, wall.at, wall.way) : 0f));
        float foot = High(island, wall.at), look = foot + 0.42f * wall.rises;
        Console.WriteLine($"{name}: wall {(int)said[0]} of {walls.Count}, {wall.rises:0} m high at {wall.at.x:0}:{wall.at.y:0}");
        return (new Vector3(eye.x, Mathf.Max(0f, High(island, eye)) + up, eye.y), new Vector3(wall.at.x, look, wall.at.y));
    }
}
