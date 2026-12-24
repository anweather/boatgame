using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What gives and takes light in a place, in the ground's metres, by the bench's own numbers (tools/kit-bench/Meshes/Scene.cs and Program.cs): every lamp, every broad cap over the sky, every room with its doors, fire, lamp and windows, every smoking hearth.
public sealed class Light
{
    const float PaneShare = 0.12f;
    const int Panes = 4;
    static readonly Color Flame = new(1f, 0.6f, 0.25f);

    public readonly List<object> lamps = new(), canopies = new(), rooms = new(), smokes = new(), shines = new();
    public readonly Dictionary<string, object> glows;
    int building;

    static float R(float v) => float.IsFinite(v) ? Mathf.Round(v * 1000f) / 1000f : 0f;

    static float[] A(Vector3 p) => new[] { R(p.x), R(p.y), R(p.z) };

    public Light(MadePlace place, SettlementPlan plan, IEnumerable<(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored)> buildings, IEnumerable<(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored)> more)
    {
        this.place = place;
        foreach (var (r, corner, turn, mirrored) in buildings) Take(r, corner, turn, mirrored);
        foreach (var (r, corner, turn) in plan.pieces) Take(r, corner, Quaternion.Euler(0f, turn, 0f), false);
        foreach (var (r, corner, turn, mirrored) in more) Take(r, corner, turn, mirrored);
        if (place.column is { } k) smokes.Add(A(k.at).Concat(new[] { R(k.reach), R(k.rise), R(k.lean), R(k.pale), R(k.fire) }).ToArray());
        glows = Program.GlowsOf.GroupBy(g => g.look).ToDictionary(g => g.Key, g => (object)new { g.First().share, g.First().lights, g.First().burns });
    }

    void Shine(MadePlace place, KitSolid g, Vector3 at, Quaternion turn)
    {
        if (g.look.StartsWith(Scene.OwnFlame) || g.look == CityLooks.SmokeHole) return;
        float least = Mathf.Min(g.size.x, g.size.z);
        if (g.shape != SolidShape.Box)
        {
            float ball = place.glows.Where(l => g.look.StartsWith(l.look)).Select(l => l.ball).DefaultIfEmpty(Ball).First() * 0.5f;
            if (ball > 0f) shines.Add(A(at).Concat(new[] { R(g.size.x * ball), 0f, 0f, R(g.size.y * ball), 2f }).ToArray());
        }
        else if (Lantern(g))
        {
            var side = turn * Vector3.right * (g.size.x * 0.5f);
            shines.Add(A(at).Concat(new[] { R(side.x), R(side.z), R(g.size.z * 0.5f), R(g.size.y * 0.5f), 1f }).ToArray());
        }
        else if (least < PaneThick)
        {
            var side = turn * (g.size.x > g.size.z ? Vector3.right * (g.size.x * 0.5f) : Vector3.forward * (g.size.z * 0.5f));
            shines.Add(A(at).Concat(new[] { R(side.x), R(side.z), 0f, R(g.size.y * 0.5f), 0f }).ToArray());
        }
    }

    const float Ball = 0.62f, PaneThick = 0.15f;

    static bool Lantern(KitSolid g) => Mathf.Abs(g.size.x - g.size.z) < 0.001f;

    readonly MadePlace place;

    static float[] Coloured(string look)
    {
        var c = look == CityLooks.Glow || look.StartsWith(Scene.OwnFlame) ? Flame : KitMesh.ColourOf(look);
        return new[] { R(c.r), R(c.g), R(c.b) };
    }

    static float Lights(string look) => Program.GlowsOf.Where(g => look.StartsWith(g.look)).OrderByDescending(g => g.look.Length).Select(g => g.lights).DefaultIfEmpty(1.4f).First();

    void Take(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
    {
        Vector3 W(Vector3 p) => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
        foreach (var c in r.canopies) canopies.Add(A(W(c.at)).Append(R(c.reach)).ToArray());
        foreach (var g in r.glows)
        {
            Shine(place, g, W(g.at), turn);
            if (g.look == CityLooks.SmokeHole)
            {
                smokes.Add(A(W(g.at)).Concat(new[] { R(g.size.x * 0.6f), R(7f + 13f * g.size.x), 0.7f, 0.6f, 0.15f }).ToArray());
                continue;
            }
            float size = Mathf.Max(g.size.x, g.size.z);
            bool pane = g.shape == SolidShape.Box && g.look == CityLooks.Glow && !Lantern(g);
            if (size > 0f) lamps.Add(new { at = A(W(g.at)), size = R(size), colour = Coloured(g.look), much = R((pane ? PaneShare : 1f) * Lights(g.look)) });
        }
        if (r.storeys.Count == 0) return;
        var across = turn * Vector3.right;
        foreach (var l in r.storeys)
        {
            if (!float.IsFinite(l.lo.x + l.hi.x + l.lo.y + l.hi.y + l.lo.z + l.hi.z)) continue;
            float wide = l.faces ? KitStorey.Out : 0f, high = l.faces ? KitStorey.OutUp : 0f;
            rooms.Add(new
            {
                building, at = A(W(new Vector3((l.lo.x + l.hi.x) * 0.5f, l.lo.y, (l.lo.z + l.hi.z) * 0.5f))), turn = new[] { across.x, across.z },
                size = new[] { R((l.hi.x - l.lo.x) * 0.5f + wide), R(l.hi.y - l.lo.y + high), R((l.hi.z - l.lo.z) * 0.5f + wide) },
                doors = l.doors.Take(2).Select(d => A(W(d))).ToArray(), fire = l.fire is { } f ? A(W(f)) : null, fireMost = Mathf.Min(99f, l.fireMost), lamp = l.lamp is { } p ? A(W(p)) : null,
                panes = l.windows.Where(w => w.look == null).OrderByDescending(w => w.size).Take(Panes).Select(w => A(W(w.at)).Append(R(w.size)).ToArray()).ToArray(),
                skins = l.windows.Where(w => w.look != null).Select(w => new { at = A(W(w.at)), size = R(w.size), colour = Coloured(w.look) }).ToArray(),
                small = l.small.Select(w => new { at = A(W(w.at)), size = R(w.size), colour = Coloured(w.look) }).ToArray(),
            });
        }
        building++;
    }
}
