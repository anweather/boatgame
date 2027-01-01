// The plants' half of Where: each stand's places gathered in the squares its own drawer keeps (PalmStand, ForestStand, PlantStand, FloraStand, IslandPlantStand), the squares in view or near enough to shade it, each place or square at the level its distance shows, and the lists handed over as that drawer hands them, with the shadows it asks for.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class Where
{
    sealed class Square
    {
        public Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        public readonly List<Matrix4x4> places = new();
        public bool seen;
        public float away;
    }

    readonly Dictionary<Stand, List<Square>> squares = new();

    static float SquareOf(StandBy by) => by switch { StandBy.Palms or StandBy.Forest => TreeLevels.Square, StandBy.Own => IslandPlantStand.Square, _ => PlantStand.Square };

    List<Square> Squares(Stand stand)
    {
        if (squares.TryGetValue(stand, out var known)) return known;
        float side = SquareOf(stand.by), tall = stand.levels[0].shape.verts.Max(v => v.magnitude);
        var by = new Dictionary<(int, int), Square>();
        foreach (var m in stand.places)
        {
            var key = (Mathf.FloorToInt(m.m03 / side), Mathf.FloorToInt(m.m23 / side));
            if (!by.TryGetValue(key, out var s)) by[key] = s = new Square();
            float reach = tall * Mathf.Max(new Vector3(m.m00, m.m10, m.m20).magnitude, new Vector3(m.m01, m.m11, m.m21).magnitude);
            var at = new Vector3(m.m03, m.m13, m.m23);
            s.lo = Vector3.Min(s.lo, at - new Vector3(reach, 1f, reach));
            s.hi = Vector3.Max(s.hi, at + Vector3.one * reach);
            s.places.Add(m);
        }
        return squares[stand] = by.Values.ToList();
    }

    static string Named(Stand stand) => stand.by switch
    {
        StandBy.Palms => "palms",
        StandBy.Forest => "forest " + stand.name.Substring(7),
        StandBy.Own => "planted " + stand.name.Split(' ')[0],
        _ => stand.name.Split(' ')[0],
    };

    static readonly bool InCells = System.Environment.GetEnvironmentVariable("BENCH_PLANTS_IN_CELLS") == "1";

    readonly Dictionary<Stand, int[]> oneSided = new();

    void Shade(List<Batch> into, Stand stand, List<Matrix4x4> places)
    {
        var shape = stand.levels[0].shape;
        if (!oneSided.TryGetValue(stand, out var tris))
        {
            int trunk = stand.trunk;
            var all = shape.tris.ToArray();
            oneSided[stand] = tris = PalmStand.OneSided(all[..trunk], all[trunk..]);
        }
        float high = shape.verts.Max(v => v.y);
        foreach (var cell in places.GroupBy(m => (Mathf.FloorToInt(m.m03 / PalmStand.ShadeSquare), Mathf.FloorToInt(m.m23 / PalmStand.ShadeSquare))))
        {
            Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
            foreach (var m in cell)
            {
                var at = new Vector3(m.m03, m.m13, m.m23);
                float tall = high * new Vector3(m.m00, m.m10, m.m20).magnitude;
                lo = Vector3.Min(lo, at + new Vector3(-0.8f * tall, 0f, -0.8f * tall));
                hi = Vector3.Max(hi, at + new Vector3(0.8f * tall, 1.2f * tall, 0.8f * tall));
            }
            into.Add(new Batch { part = "palms' shade", corners = shape.verts, tris = tris, places = cell.ToList(), lo = lo, hi = hi, casts = true, shadowOnly = true });
        }
    }

    void Plants(List<Batch> into, Stand stand, Vector3 eye, Counted view)
    {
        if (stand.by == StandBy.Other) return;
        float shadeNear = stand.by switch { StandBy.Palms or StandBy.Forest => PalmStand.ShadeNear, StandBy.Own => PalmStand.ShadowReach, _ => -1f };
        var levels = stand.levels;
        var shaded = new List<Matrix4x4>();
        var loud = levels.Select(_ => new List<Matrix4x4>()).ToArray();
        var quiet = levels.Select(_ => new List<Matrix4x4>()).ToArray();
        float nearest = Squares(stand).Select(s => (Vector3.Max(s.lo, Vector3.Min(s.hi, eye)) - eye).magnitude).DefaultIfEmpty(float.MaxValue).Min();
        foreach (var s in Squares(stand))
        {
            float away = (Vector3.Max(s.lo, Vector3.Min(s.hi, eye)) - eye).magnitude;
            bool framed = view.InView(s.lo, s.hi) && !Hid(s.lo, s.hi);
            if (away > shadeNear && !framed) continue;
            foreach (var m in s.places)
            {
                float off = stand.by == StandBy.Palms ? (m.MultiplyPoint3x4(new Vector3(0f, levels[0].shape.verts.Max(v => v.y) * 0.4f, 0f)) - eye).magnitude : away;
                int l = levels.FindIndex(x => off < x.to);
                if (l < 0) continue;
                bool casts = stand.shadow && stand.by switch { StandBy.Palms or StandBy.Forest => off < PalmStand.ShadowReach && (stand.by == StandBy.Palms || l == 0), StandBy.Own => Before && l == 0 || l < 2 && off < PalmStand.ShadowReach, _ => Before || nearest < PalmStand.ShadowReach };
                if (stand.by == StandBy.Palms && !Before)
                {
                    if (casts) shaded.Add(m);
                    if (framed) quiet[l].Add(m);
                }
                else (casts ? loud : quiet)[l].Add(m);
            }
        }
        if (shaded.Count > 0) Shade(into, stand, shaded);
        if (InCells)
            for (int l = 0; l < levels.Count; l++)
            {
                var shape = levels[l].shape;
                float reach = shape.verts.Count == 0 ? 0f : shape.verts.Max(v => v.magnitude);
                foreach (var cell in loud[l].GroupBy(m => (Mathf.FloorToInt(m.m03 / PalmStand.ShadeSquare), Mathf.FloorToInt(m.m23 / PalmStand.ShadeSquare))))
                {
                    Vector3 from = Vector3.one * float.MaxValue, to = Vector3.one * float.MinValue;
                    foreach (var m in cell)
                    {
                        var at = new Vector3(m.m03, m.m13, m.m23);
                        float r = reach * new Vector3(m.m01, m.m11, m.m21).magnitude;
                        (from, to) = (Vector3.Min(from, at - Vector3.one * r), Vector3.Max(to, at + Vector3.one * r));
                    }
                    into.Add(new Batch { part = Named(stand) + "'s shade", corners = shape.verts, tris = shape.tris, places = cell.ToList(), lo = from, hi = to, casts = true, shadowOnly = true });
                }
                quiet[l].AddRange(loud[l]);
                loud[l].Clear();
            }
        var lo = stand.places.Count > 0 ? Squares(stand).Aggregate(Vector3.one * float.MaxValue, (a, s) => Vector3.Min(a, s.lo)) : Vector3.zero;
        var hi = Squares(stand).Aggregate(Vector3.one * float.MinValue, (a, s) => Vector3.Max(a, s.hi));
        int parts = stand.by == StandBy.Palms ? 2 : 1;
        for (int l = 0; l < levels.Count; l++)
            foreach (var (list, casts) in new[] { (loud[l], true), (quiet[l], false) })
                if (list.Count > 0) into.Add(new Batch { part = Named(stand), corners = levels[l].shape.verts, tris = levels[l].shape.tris, places = list, lo = lo, hi = hi, casts = casts, clips = true, draws = parts });
    }
}
