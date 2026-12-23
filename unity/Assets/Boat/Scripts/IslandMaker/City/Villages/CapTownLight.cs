using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What gives and takes light in the town in the caps, gathered from its recipes in the town's own metres: every great cap as a lid over the sky, every lamp and patch of glowing moss with its reach and colour, and every room with its doors, its fire, its one great lamp, its windows and its small lights. The numbers are the kit bench's (tools/kit-bench/bench.mjs, shineOf and indoorsOf), so the game's evening is the pictures' evening.
public sealed class CapTownRoom
{
    public Vector3 middle, half;
    public float turn;
    public int number;
    public readonly List<Vector3> doors = new();
    public Vector3? fire, lamp;
}

public sealed class CapTownLight
{
    public const float LeastOpen = 0.22f;
    static readonly (string look, float lit, float always)[] Glows = { (CapGrowth.Lantern, 0.5f, 0f), (CapGrowth.Moss, 0.36f, 0f), (CityLooks.Ember, 0f, 0.035f) };

    public readonly List<Vector4> canopies = new();
    public readonly List<CanopyLamp> lamps = new();
    public readonly List<CapTownRoom> rooms = new();
    public readonly CanopyLampGrid grid;

    public CapTownLight(SettlementPlan plan, Func<float, float, float> height)
    {
        foreach (var b in plan.buildings.Where(b => b.kit != null))
        {
            var corner = CottageDress.Corner(b);
            Take(QuarterPieces.Kinds(b, CottageDress.Below(b, height)), new Vector3(corner.x, b.floor, corner.y), b.Turn, b.mirrored);
        }
        foreach (var (recipe, corner, turn) in plan.pieces) Take(recipe, corner, turn, false);
        canopies.Sort((a, b) => b.w.CompareTo(a.w));
        grid = new CanopyLampGrid(lamps);
    }

    public CapTownLight(IEnumerable<Vector4> canopies, IEnumerable<CanopyLamp> lamps, IEnumerable<CapTownRoom> rooms, CanopyLampGrid grid)
    {
        this.canopies.AddRange(canopies);
        this.lamps.AddRange(lamps);
        this.rooms.AddRange(rooms);
        this.grid = grid;
    }

    public static Vector2 GlowOf(string look)
    {
        foreach (var (l, lit, always) in Glows)
            if (look.StartsWith(l)) return new Vector2(lit, always);
        return Vector2.zero;
    }

    static float Linear(float c) => c <= 0.04045f ? c / 12.92f : Mathf.Pow((c + 0.055f) / 1.055f, 2.4f);

    static Vector3 Linear(Color c) => new(Linear(c.r), Linear(c.g), Linear(c.b));

    static Vector3 Burning(string look, float share, float base_, float times) => (Linear(KitMesh.ColourOf(look)) * share + Vector3.one * base_) * times;

    void Take(KitRecipe r, Vector3 corner, float turned, bool mirrored)
    {
        var turn = Quaternion.Euler(0f, turned, 0f);
        Vector3 W(Vector3 p) => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
        foreach (var c in r.canopies)
        {
            var at = W(c.at);
            canopies.Add(new Vector4(at.x, at.y, at.z, c.reach));
        }
        foreach (var g in r.glows)
        {
            float size = Mathf.Max(g.size.x, g.size.z);
            if (size <= 0f) continue;
            lamps.Add(new CanopyLamp(W(g.at), 4f + 7f * size, Burning(g.look, 0.65f, 0.2f, (0.35f + 1.5f * size) * (g.look == CapGrowth.Moss ? 0.55f : 1.4f))));
        }
        foreach (var s in r.storeys)
        {
            var room = new CapTownRoom { middle = W(new Vector3((s.lo.x + s.hi.x) * 0.5f, s.lo.y, (s.lo.z + s.hi.z) * 0.5f)), half = new Vector3((s.hi.x - s.lo.x) * 0.5f, s.hi.y - s.lo.y, (s.hi.z - s.lo.z) * 0.5f), turn = turned, number = rooms.Count + 1 };
            foreach (var d in s.doors) room.doors.Add(W(d));
            if (s.fire is { } f) room.fire = W(f);
            if (s.lamp is { } l) room.lamp = W(l);
            foreach (var w in s.windows) lamps.Add(new CanopyLamp(W(w.at), 3f + 3f * w.size, Burning(w.look, 0.7f, 0.12f, 24f * w.size), room.number, CanopyLampKind.Window));
            foreach (var w in s.small) lamps.Add(new CanopyLamp(W(w.at), 2f + 5f * w.size, Burning(w.look, 0.42f, 0.2f, 9f * w.size), room.number, CanopyLampKind.Small));
            rooms.Add(room);
        }
    }
}
