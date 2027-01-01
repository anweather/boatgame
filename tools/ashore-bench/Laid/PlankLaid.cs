// A plank walk on a made island for bench.mjs (--planks, 703): its boards, stair and bell in the form the game shows an eye (PlankWalkStep), and eyes by it: `w<metres along>:<metres out from the rock>:<up from the boards>>...`, before the first board on its stair, or with `:0` after the three numbers so far over the sea.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class PlankLaid
{
    public static bool Any(RaisedIsland island) => island.Of<PlankWalkStep.Made>().near != null;

    public static bool Is(string name) => name.Length > 1 && name[0] == 'w' && (char.IsDigit(name[1]) || name[1] == '-') && name.Contains('>');

    public static (Vector3, Vector3) Eye(string name, RaisedIsland island)
    {
        var (walk, stair) = (island.Of<PlankWalkStep.Made>().hewn.walk, island.Of<PlankWalkStep.Made>().hewn.stair);
        Vector3 Read(string one)
        {
            var v = one.Split(':').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
            float inner = v[0] < 0f ? stair.Outer(Mathf.Max(v[0], stair.from)) - PlankStair.Wide : walk.Inner(Mathf.Min(v[0], walk.length)), up = v[0] < 0f ? stair.Up(v[0]) : walk.Tread(v[0]);
            return walk.line.Place(v[0], v.Length > 3 ? v[2] : up + v[2], inner + v[1]);
        }
        var both = name.Substring(1).Split('>');
        return (Read(both[0]), Read(both[1]));
    }

    public static int Write(string folder, string id, RaisedIsland island, Vector3 eye)
    {
        var g = island.Of<PlankWalkStep.Made>();
        var v = new List<float>();
        var tris = new List<int>();
        void Add(PlankPieces p)
        {
            int first = v.Count / 18;
            for (int k = 0; k < p.at.Count; k++)
            {
                Vector3 a = p.at[k], n = p.normal[k];
                Color c = p.tint[k];
                Vector4 m = p.more[k], s = p.sinks[k];
                v.AddRange(new[] { a.x, a.y, a.z, n.x, n.y, n.z, c.r, c.g, c.b, c.a, m.x, m.y, m.z, m.w, s.x, s.y, s.z, s.w });
            }
            foreach (int t in p.tris) tris.Add(first + t);
        }
        float away = g.middles.Min(m => (m - eye).magnitude);
        if (away > PlankWalkStep.MiddleWithin) Add(g.far);
        else for (int k = 0; k < g.near.Length; k++) Add((g.middles[k] - eye).magnitude < PlankWalkStep.NearWithin ? g.near[k] : g.middle[k]);
        Bytes.Write(Path.Combine(folder, id + "-planks.bin"), v);
        Bytes.Write(Path.Combine(folder, id + "-planks-tris.bin"), tris);
        return tris.Count;
    }
}
