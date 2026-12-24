// The legends filmed (#1633, #1635): a passing of the great bird's shadow or a night's tracks on the island raised, from a sailor's eyes frame by frame, with the numbers the game hands its shaders (GreatShadowShown, Legends), the marks as GroundMarks lays them, the tread square, and the island's birds where Colony has them with the hush, in the bench's own plain paint. Shots: beach, hill, deck (800 m off), under; found, near, follow, water, lay.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class Film
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public string shot;
    public float from, rate = 8f;
    public int frames = 1, which;

    LegendIsle isle;
    RaisedIsland raised;
    RocPassing passing;
    HoofTrack track;
    Func<Vector2, float> drawn;
    readonly List<Colony> colonies = new();
    readonly TreadSquare tread = new();
    Vector2 stands;
    Vector3 looks;
    int marks;
    readonly List<string> said = new();

    public string[] Asked => Enumerable.Range(1, frames).Select(k => k.ToString("0000", Inv)).ToArray();

    bool Shadow => isle.roc != null;

    double At(int frame) => from + frame / (double)rate + (Shadow ? passing.reaches : shot == "found" ? track.begins + (FoundAt() - 14f) / LegendSettings.Default.trackPace : shot is "near" or "lay" ? track.layFrom + (shot == "lay" ? 40.0 : 0.0) : track.begins + (track.drinksAt + 90f) / LegendSettings.Default.trackPace);

    public static void Found(IEnumerable<int> seeds)
    {
        foreach (int seed in seeds)
        {
            var (placed, w) = LegendGrounds.WorldOf(seed);
            foreach (var p in LegendGrounds.Shadowed(placed, w).Take(3)) Console.WriteLine($"{seed} {p.key} shadow {p.recipe.radius:0} m, peak {p.recipe.peak:0}, {LegendGrounds.FromHome(p):0} km");
            foreach (var p in LegendGrounds.Mossed(placed, w).Take(3)) Console.WriteLine($"{seed} {p.key} tracks {p.recipe.radius:0} m, peak {p.recipe.peak:0}, {LegendGrounds.FromHome(p):0} km");
        }
    }

    int UnderRock()
    {
        var under = new HashSet<int>();
        foreach (var cut in raised.Of<RocksStep.Made>().cut?.ConvertAll(c => c.levels[0]) ?? new List<RocksStep.Level>())
            for (int k = 0; k < cut.tris.Length; k += 3)
            {
                Vector3 a = cut.verts[cut.tris[k]], b = cut.verts[cut.tris[k + 1]], c = cut.verts[cut.tris[k + 2]];
                float x0 = Mathf.Min(a.x, Mathf.Min(b.x, c.x)), x1 = Mathf.Max(a.x, Mathf.Max(b.x, c.x)), z0 = Mathf.Min(a.z, Mathf.Min(b.z, c.z)), z1 = Mathf.Max(a.z, Mathf.Max(b.z, c.z));
                for (int i = 0; i < track.prints.Count; i++)
                {
                    var p = track.prints[i].at;
                    if (p.x < x0 || p.x > x1 || p.y < z0 || p.y > z1) continue;
                    float Side(Vector3 u, Vector3 v) => (v.x - u.x) * (p.y - u.z) - (v.z - u.z) * (p.x - u.x);
                    float s = Side(a, b), t = Side(b, c), r = Side(c, a);
                    if (!(s >= 0f && t >= 0f && r >= 0f || s <= 0f && t <= 0f && r <= 0f)) continue;
                    if ((a.y * Mathf.Abs(t) + b.y * Mathf.Abs(r) + c.y * Mathf.Abs(s)) / Mathf.Max(Mathf.Abs(s) + Mathf.Abs(t) + Mathf.Abs(r), 1e-6f) > Ground(p) + 0.25f) under.Add(i);
                }
            }
        return under.Count;
    }

    float Ground(Vector2 p) => Mathf.Abs(p.x) < raised.plan.half && Mathf.Abs(p.y) < raised.plan.half ? drawn(p) : -30f;

    public void Begin(int seed, PlacedIsland placed, IslandShape shape, IslandSites sites, RaisedIsland island, View view)
    {
        raised = island;
        drawn = LegendIsle.Drawn(island);
        solids = LegendIsle.Solids(island);
        isle = LegendIsle.Of(seed, placed, shape, sites, island, PaceSettings.Default, 0f, LegendSettings.Default);
        if (Shadow)
        {
            passing = Enumerable.Range(0, 200).Select(k => isle.roc.In(k)).Where(p => p != null).OrderByDescending(p => p.sun(p.over).y).ElementAt(which);
            Colony.hourStandsStill = false;
            Colony.Crowds = _ => LegendSettings.Default.birdsCrowd;
            Colony.Of(raised.plan, colonies);
            Stand();
        }
        else
        {
            track = Enumerable.Range(1, 30).Select(k => isle.unicorn.On(k)).FirstOrDefault(t => t != null);
            if (track == null) throw new InvalidOperationException("no track on this island in thirty nights");
            said.Add($"track {track.trail.length:0} m, water {track.drinksAt:0} to {track.leavesWaterAt:0} m, {track.prints.Count} prints ({UnderRock()} of them under a rock), past the draw {track.passesTheDraw}");
        }
        foreach (var p in new[] { passing?.sun(passing.over) }) if (p != null) said.Add($"sun {p}, way {passing.way}, hour {PaceSettings.Default.HourAt(passing.over, 0f, placed.centre):0.0}, reaches {passing.reaches:0} leaves {passing.leaves - passing.reaches:0.0} s later, birds {colonies.Sum(c => c.count)}, ledge {isle.signs?.ledge} lip {isle.signs?.lip} drop {isle.signs?.drop}");
    }

    Vector2 Shore(Vector2 at, Vector2 seaward)
    {
        for (float d = 0f; d < 900f; d += 1f)
            if (Ground(at + seaward * d) < 0.5f) return at + seaward * d;
        return at;
    }

    bool Free(Vector2 p) => Ground(p) > 0.8f && !solids.Any(s => (new Vector2(s.x, s.y) - p).magnitude < s.z + 2f);

    bool Sees(Vector2 eye, float up, Vector2 to)
    {
        for (float u = 0.06f; u < 0.97f; u += 0.05f)
        {
            var q = Vector2.Lerp(eye, to, u);
            float line = Mathf.Lerp(up, Ground(to), u);
            if (line < Ground(q) || solids.Any(s => (new Vector2(s.x, s.y) - q).sqrMagnitude < s.z * s.z && line < Ground(q) + s.z * 2f)) return false;
        }
        return true;
    }

    Vector2 Over(Vector2 way, Vector2 side)
    {
        var shore = Shore(isle.roc.top, -way);
        var over = new List<Vector2>();
        for (float s = 0f; s < (isle.roc.top - shore).magnitude + 60f; s += 20f)
            foreach (float a in new[] { -28f, 0f, 28f }) if (Ground(shore + way * s + side * a) > 0f) over.Add(shore + way * s + side * a);
        var tried = new List<(Vector2 at, float good)>();
        float reach = isle.roc.reach;
        for (float y = -reach; y <= reach; y += 12f)
            for (float x = -reach; x <= reach; x += 12f)
            {
                var p = new Vector2(x, y);
                float up = Ground(p) + 1.65f;
                if (up < isle.roc.topHeight * 0.4f || !Free(p)) continue;
                tried.Add((p, over.Sum(q => (q - p).magnitude is var d && d > 40f && d < 260f && Sees(p, up, q) ? Mathf.Min(0.6f, (up - Ground(q)) / d) : 0f)));
            }
        return tried.OrderByDescending(t => t.good).First().at;
    }

    void Stand()
    {
        var way = passing.way;
        var side = new Vector2(-way.y, way.x);
        if (shot == "beach")
        {
            var line = isle.roc.top + side * Vector2.Dot(passing.overAt - isle.roc.top, side);
            stands = Shore(line, -way) + way * 14f + side * 10f;
            return;
        }
        if (shot == "deck") { stands = passing.CentreAtSea(passing.leaves) + way * 800f + side * 14f; return; }
        if (shot == "streak") { stands = isle.signs.lip + isle.signs.down * 60f; return; }
        if (shot == "birds")
        {
            var roost = colonies.Where(c => !c.kind.hunter && !c.kind.pirate).OrderByDescending(c => c.count).First().roost - raised.Centre;
            var at = new Vector2(roost.x, roost.z);
            stands = Enumerable.Range(0, 24).Select(k => at + new Vector2(Mathf.Cos(k * 0.2618f), Mathf.Sin(k * 0.2618f)) * 30f).Where(Free).OrderByDescending(Ground).First();
            return;
        }
        stands = Over(way, side);
    }

    public (Vector3 eye, Vector3 at) Eye(int frame)
    {
        double t = At(frame);
        if (Shadow)
        {
            float up = shot == "deck" ? 3.1f : 1.65f;
            var eye = new Vector3(stands.x, Mathf.Max(Ground(stands), 0f) + up, stands.y);
            if (shot == "streak") return (eye, new Vector3(isle.signs.lip.x, Ground(isle.signs.lip) - 4f, isle.signs.lip.y));
            var centre = passing.CentreOnGround(t, p => Mathf.Max(0f, Ground(p)));
            float s = Vector2.Dot(centre - stands, passing.way);
            if (shot == "deck") return (eye, new Vector3(isle.roc.top.x, 0f, isle.roc.top.y));
            if (shot == "birds")
            {
                var to0 = colonies.Where(c => !c.kind.hunter && !c.kind.pirate).OrderByDescending(c => c.count).First().roost - raised.Centre;
                return (eye, new Vector3(to0.x, to0.y + 0.6f, to0.z));
            }
            if (shot == "hill")
            {
                var there = Vector2.Lerp(isle.roc.top, Shore(isle.roc.top, -passing.way), 0.7f) + passing.way * Mathf.Clamp(s, -140f, 40f) * 0.35f;
                return (eye, new Vector3(there.x, Mathf.Max(0f, Ground(there)), there.y));
            }
            var side = new Vector2(-passing.way.y, passing.way.x);
            float turned = Mathf.SmoothStep(-1f, 1f, Mathf.InverseLerp(-70f, 90f, s));
            var look = (passing.way * turned + side * (shot == "hill" ? 0.15f : 0.55f) * (1f - 0.7f * Mathf.Abs(turned))).normalized;
            var to = stands + look * 40f;
            float h = shot == "hill" ? eye.y - 16f : Mathf.Lerp(eye.y - 5f, Mathf.Max(Ground(to), 0f) + 2f, Mathf.Clamp01(turned));
            return (eye, new Vector3(to.x, h, to.y));
        }
        float along = shot switch { "found" => FoundAt(), "near" => track.trail.length - 14f, "water" => Mathf.Min(track.drinksAt - 1.5f, track.drinksAt - 16f + 2.2f * frame / rate), "lay" => track.trail.length - 7f, _ => Mathf.Max(0f, track.drinksAt - 70f) + 3.4f * frame / rate };
        var on = track.trail.At(along);
        var ahead = track.trail.At(along + 9f);
        var heading = track.trail.Heading(along, 6f);
        if (shot == "found")
        {
            on += new Vector2(-heading.y, heading.x) * foundHand - heading * 3f;
            ahead = track.trail.At(along + 5f);
        }
        if (shot == "near") return (new Vector3(on.x, Ground(on) + 1.1f, on.y), new Vector3(track.trail.At(along + 1.6f).x, Ground(track.trail.At(along + 1.6f)), track.trail.At(along + 1.6f).y));
        if (shot == "lay") GroundMarks.LayAt(track, out ahead, out _);
        if (shot == "water" && GroundMarks.Drank(track, isle.fresh, out var water)) ahead = water;
        float bob = 0.04f * Mathf.Sin(frame / rate * 11f);
        return (new Vector3(on.x, Ground(on) + 1.65f + bob, on.y), new Vector3(ahead.x, Ground(ahead) + 0.1f, ahead.y));
    }

    float FoundAt()
    {
        float best = track.trail.length * 0.6f, most = -1e9f;
        for (float s = track.trail.length * 0.45f; s < track.trail.length - 25f; s += 5f)
        {
            var on = track.trail.At(s);
            var heading = track.trail.Heading(s, 6f);
            foreach (float hand in new[] { -7f, 7f })
            {
            var eye = on + new Vector2(-heading.y, heading.x) * hand - heading * 3f;
            float up = Ground(eye) + 1.65f, seen = 0f;
            for (float k = -15f; k < 25f; k += 5f)
            {
                var to = track.trail.At(s + k);
                float clear = 1f;
                for (float u = 0.1f; u < 0.95f; u += 0.1f)
                {
                    var q = Vector2.Lerp(eye, to, u);
                    clear = Mathf.Min(clear, Mathf.Lerp(up, Ground(to), u) - Ground(q));
                    foreach (var solid in solids)
                        if ((new Vector2(solid.x, solid.y) - q).magnitude < solid.z + 0.8f) clear = -3f;
                }
                seen += clear > 0.2f ? 1f + 4f * Mathf.Min(0.4f, (up - Ground(to)) / (to - eye).magnitude) : clear > 0f ? 0f : clear;
            }
            if (!Free(eye) || seen <= most) continue;
            most = seen;
            best = s;
            foundHand = hand;
            }
        }
        return best;
    }

    List<Vector3> solids;
    float foundHand = 7f;

    public string Fields(string folder, string id, int frame, Vector3 eye)
    {
        double t = At(frame);
        var globals = new List<string>();
        void Global(string name, params float[] v) => globals.Add($"\"{name}\":[{string.Join(",", v.Select(x => x.ToString("G9", Inv)))}]");
        var (b0, b1, b2, b3) = GrassPlan.Bands((float)(t % 1000.0));
        Global("_GrassBands", b0, b1, b2, b3);
        Global("_GrassSway", GrassPlan.Flutter((float)(t % 1000.0)), GrassPlan.Tall, GrassPlan.FadeFrom, GrassPlan.Reach);
        if (marks == 0) Marks(folder);
        string more = "";
        if (Shadow)
        {
            var sun = passing.sun(t);
            float strength = passing.Strength(t);
            var numbers = passing.Numbers(t, Vector2.zero);
            foreach (var (name, v) in new[] { ("_GreatShadow", numbers.at), ("_GreatShadowWay", numbers.way), ("_GreatShadowWings", numbers.wings), ("_GreatShadowFrame", GreatShadowNumbers.Frame) }) Global(name, v.x, v.y, v.z, v.w);
            Global("_BenchSunWay", sun.x, sun.y, sun.z, 0f);
            var on = passing.CentreOnGround(t, p => Mathf.Max(0f, Ground(p)));
            Global("_GreatRush", on.x, on.y, strength, 0f);
            Global("_GreatRushWay", passing.way.x, passing.way.y, 0f, 0f);
            Global("_GreatRushSize", passing.rushWide, passing.rushAhead, passing.rushBehind, 0f);
            Global("_MarkNight", 1f);
            more = $"\"things\":{Things(folder, id, t, eye)},";
        }
        else
        {
            float night = isle.unicorn.Shown(t);
            Global("_BenchSunLight", 0f, 0f, 0f, 1f);
            Global("_MarkNow", (float)(t - track.begins));
            Global("_MarkFades", LegendSettings.Default.glowSeconds);
            Global("_MarkNight", night);
            Global("_HoofLight", Light * night, 0f, 0f, 0f);
            tread.Middle(new Vector2(eye.x, eye.z));
            tread.Lay(track, isle.unicorn, t);
            Global("_TreadRect", tread.corner.x, tread.corner.y, 1f / TreadSquare.Side, 0f);
            var cells = new float[TreadSquare.Size * TreadSquare.Size * 4];
            for (int k = 0; k < TreadSquare.Size * TreadSquare.Size; k++)
            {
                cells[k * 4] = tread.cells[k * 2] / 255f;
                cells[k * 4 + 1] = tread.cells[k * 2 + 1] / 255f;
            }
            Bytes.Write(Path.Combine(folder, id + ".tread"), cells);
            more = $"\"tread\":{TreadSquare.Size},";
        }
        return $"\"globals\":{{{string.Join(",", globals)}}},{more}";
    }

    public static float Light = float.Parse(Environment.GetEnvironmentVariable("HOOF") ?? "0.8", Inv);

    public int MarksCount => marks;

    public string Said => string.Join("; ", said).Replace('"', ' ');

    void Marks(string folder)
    {
        var quads = Shadow ? isle.signs != null ? GroundMarks.Of(isle.signs, drawn) : new PrintQuads() : GroundMarks.Of(track, drawn, isle.fresh, LegendSettings.Default.trackPace);
        var v = new List<float>();
        for (int k = 0; k < quads.verts.Count; k++)
        {
            Vector3 a = quads.verts[k], n = quads.normals[k], o = quads.corners[k];
            var c = quads.colors[k];
            v.AddRange(new[] { a.x, a.y, a.z, n.x, n.y, n.z, c.r, c.g, c.b, c.a, quads.uvs[k].x, quads.uvs[k].y, quads.times[k].x, quads.times[k].y, o.x, o.y, o.z });
        }
        marks = quads.tris.Count;
        Bytes.Write(Path.Combine(folder, "marks.bin"), v);
        Bytes.Write(Path.Combine(folder, "marks-tris.bin"), quads.tris);
        if (Shadow)
        {
            var cells = new float[RocSquare.Wide * RocSquare.Deep * 4];
            for (int k = 0; k < RocSquare.Cells.Length; k++) cells[k * 4] = RocSquare.Cells[k];
            Bytes.Write(Path.Combine(folder, "_GreatShadowTex.map"), cells);
        }
    }

    int Things(string folder, string id, double t, Vector3 eye)
    {
        var v = new List<float>();
        var tris = new List<int>();
        void Tri(Vector3 a, Vector3 b, Vector3 c, Color colour, bool solid)
        {
            var n = Vector3.Cross(b - a, c - a).normalized;
            foreach (var p in new[] { a, b, c })
            {
                tris.Add(v.Count / 10);
                v.AddRange(new[] { p.x, p.y, p.z, n.x, n.y, n.z, colour.r, colour.g, colour.b, solid ? 1f : 0f });
            }
        }
        float hour = PaceSettings.Default.HourAt(t, 0f, raised.plan.centre);
        var hush = new ColonyHush { silent = passing.silent, flat = passing.flat, rises = passing.rises };
        foreach (var c in colonies)
        {
            var mesh = BirdShape.Build(c.kind);
            var now = c.Now(hour, t, 0f, null, hush);
            for (int i = 0; i < c.count; i++)
            {
                var b = c.At(i, hour, t, 0f, now);
                var next = c.At(i, Mathf.Repeat(hour + 0.2f / Colony.Hour, 24f), t + 0.2, 0f, c.Now(hour, t + 0.2, 0f, null, hush));
                var ahead = next.at - b.at;
                bool sits = b.perched, flat = b.doing == BirdDoing.Flat;
                var turn = !sits && ahead.sqrMagnitude > 1e-4f ? Quaternion.LookRotation(ahead, Vector3.up) : Quaternion.Euler(-12f, i * 137.5f, 0f);
                float size = c.kind.span * 1.7f, beat = (float)(t * (c.kind.pirate ? 3f : 20f) % 6.2831853) + i;
                var at = new Vector3(b.at.x - raised.plan.centre.x, b.at.y + (sits ? c.kind.span * 0.08f : 0f), b.at.z - raised.plan.centre.y);
                if ((at - eye).magnitude > 1500f) continue;
                Vector3 Put(int k)
                {
                    var p = mesh.vertices[k];
                    float reach = Mathf.Abs(p.x), lift = sits ? 0f : Mathf.Sin(beat - mesh.colors[k].r * 0.9f) * 0.62f;
                    p.y += reach * lift;
                    if (sits) p = new Vector3(p.x * Mathf.Lerp(1f, 0.16f, Mathf.Clamp01(mesh.colors[k].r * 3f)), p.y, p.z - reach * 0.5f);
                    if (flat) p = new Vector3(p.x * Hushes.FlatWide, p.y * Hushes.FlatHigh, p.z * Hushes.FlatWide);
                    return at + turn * (p * size);
                }
                foreach (var list in mesh.triangles.Values)
                    for (int k = 0; k < list.Count; k += 3) Tri(Put(list[k]), Put(list[k + 1]), Put(list[k + 2]), c.kind.top, false);
            }
        }
        if (shot == "deck") Deck(Tri, eye);
        Bytes.Write(Path.Combine(folder, id + "-things.bin"), v);
        Bytes.Write(Path.Combine(folder, id + "-things-tris.bin"), tris);
        return tris.Count;
    }

    void Deck(Action<Vector3, Vector3, Vector3, Color, bool> tri, Vector3 eye)
    {
        var ahead = (new Vector3(isle.roc.top.x, eye.y, isle.roc.top.y) - eye).normalized;
        var side = Vector3.Cross(Vector3.up, ahead);
        void Box(Vector3 middle, Vector3 half, Color c)
        {
            Vector3 P(int x, int y, int z) => eye + side * (middle.x + x * half.x) + Vector3.up * (middle.y - eye.y + y * half.y) + ahead * (middle.z + z * half.z);
            void Face(Vector3 a, Vector3 b, Vector3 d, Vector3 e, Vector3 toward)
            {
                if (Vector3.Dot(Vector3.Cross(b - a, d - a), toward) < 0f) (b, e) = (e, b);
                tri(a, b, d, c, true);
                tri(a, d, e, c, true);
            }
            Face(P(-1, 1, -1), P(1, 1, -1), P(1, 1, 1), P(-1, 1, 1), Vector3.up);
            foreach (int s in new[] { -1, 1 })
            {
                Face(P(s, -1, -1), P(s, 1, -1), P(s, 1, 1), P(s, -1, 1), side * s);
                Face(P(-1, -1, s), P(1, -1, s), P(1, 1, s), P(-1, 1, s), ahead * s);
            }
        }
        for (int k = -5; k <= 5; k++) Box(new Vector3(k * 0.44f, 0.55f, 0.6f), new Vector3(0.21f, 0.14f, 4.2f), new Color(0.36f, 0.25f, 0.15f) * (0.85f + 0.08f * (k * 7 % 5)));
        Box(new Vector3(0f, 0.78f, 3.6f), new Vector3(2.4f, 0.09f, 0.12f), new Color(0.3f, 0.2f, 0.12f));
        Box(new Vector3(-1.5f, 1.35f, 3f), new Vector3(0.2f, 0.36f, 0.13f), new Color(0.5f, 0.2f, 0.12f));
        Box(new Vector3(-1.5f, 1.84f, 3f), new Vector3(0.1f, 0.12f, 0.1f), new Color(0.45f, 0.28f, 0.18f));
        Box(new Vector3(-1.5f, 0.85f, 3f), new Vector3(0.15f, 0.2f, 0.1f), new Color(0.2f, 0.2f, 0.24f));
    }
}
