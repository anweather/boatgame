using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What gives and takes light in any place of the list, in the place's own metres, by the place's own numbers (MadePlace.glows): every broad cap or roof as a lid over the sky, every lamp and fire with its reach and colour, the sparks of cottages' hearths, and every room with its doors, its fire, its great lamp, its windows and its small lights; and what glows by itself, by look, lit with the lamps or always. The numbers are the kit bench's (tools/kit-bench/bench.mjs, shineOf and smallLights), as the town in the caps has them (CapTownLight).
public sealed class TownRoom
{
    public Vector3 middle, half;
    public float turn, fireMost = float.MaxValue;
    public int number;
    public readonly List<Vector3> doors = new();
    public Vector3? fire, lamp;
}

public sealed class TownLamps
{
    public const float LeastOpen = 0.22f, Lit = 1.4f, HearthReach = 4.5f, HearthBurns = 0.9f;
    static readonly PlaceGlow[] Panes = { new(CityLooks.Glow, 0.6f) };
    static readonly Color Day = new(0.93f, 0.95f, 0.97f);

    public readonly PlaceGlow[] glows;
    public readonly string brightest;
    public readonly List<Vector4> canopies = new();
    public readonly List<CanopyLamp> lamps = new();
    public readonly List<TownRoom> rooms = new();
    public readonly CanopyLampGrid grid;

    public TownLamps(MadePlace place, IEnumerable<Vector3> hearths)
    {
        glows = place.glows.Length > 0 ? place.glows : Panes;
        brightest = Brightest(glows);
        var ground = place.Ground;
        foreach (var b in place.Plan.buildings.Where(b => b.kit != null))
        {
            var (corner, turn) = place.stands(b, 0f);
            var r = SettlementKinds.Make(b, CottageDress.Below(b, ground.Height));
            Take(r, corner, turn, b.mirrored);
            if (!b.household.lived || r.glows.Count > 0 || r.doors.Count == 0) continue;
            var d = r.doors[0].at;
            AtTheDoor(place, corner + turn * new Vector3(b.mirrored ? r.frontage - d.x : d.x, d.y + DoorLampHigh, d.z - DoorLampOff));
        }
        foreach (var b in place.Plan.buildings.Where(b => b.kit == null && b.household.lived))
        {
            var (corner, turn) = place.stands(b, 0f);
            AtTheDoor(place, corner + turn * new Vector3(CottageDress.DoorAt(b) + 0.45f, DoorLampHigh, -DoorLampOff));
        }
        foreach (var (recipe, corner, turn) in place.Plan.pieces) Take(recipe, corner, Quaternion.Euler(0f, turn, 0f), false);
        foreach (var h in hearths) lamps.Add(new CanopyLamp(h, HearthReach, Burning(CityLooks.Ember, 0.65f, 0.2f, HearthBurns)));
        canopies.Sort((a, b) => b.w.CompareTo(a.w));
        grid = new CanopyLampGrid(lamps);
    }

    public TownLamps(PlaceGlow[] glows, IEnumerable<Vector4> canopies, IEnumerable<CanopyLamp> lamps, IEnumerable<TownRoom> rooms)
    {
        this.glows = glows;
        brightest = Brightest(glows);
        this.canopies.AddRange(canopies);
        this.lamps.AddRange(lamps);
        this.rooms.AddRange(rooms);
        grid = new CanopyLampGrid(this.lamps);
    }

    const float DoorLampHigh = 2f, DoorLampOff = 0.4f;

    void AtTheDoor(MadePlace place, Vector3 at)
    {
        if (place.doorLamps > 0f) lamps.Add(new CanopyLamp(at, 4f + 7f * place.doorLamps, Burning(CityLooks.Glow, 0.65f, 0.2f, (0.35f + 1.5f * place.doorLamps) * Lit)));
    }

    static string Brightest(PlaceGlow[] glows) => glows.Where(g => !g.burns).OrderByDescending(g => g.share).Select(g => g.look).FirstOrDefault();

    PlaceGlow? Glow(string look)
    {
        PlaceGlow? best = null;
        foreach (var g in glows)
            if (look != null && look.StartsWith(g.look, StringComparison.Ordinal) && (best == null || g.look.Length > best.Value.look.Length)) best = g;
        return best;
    }

    public Vector2 GlowOf(string look) => Glow(look) is { } g ? g.burns ? new Vector2(0f, g.share) : new Vector2(g.share, 0f) : Vector2.zero;

    internal static float Linear(float c) => c <= 0.04045f ? c / 12.92f : Mathf.Pow((c + 0.055f) / 1.055f, 2.4f);

    static Vector3 Burning(string look, float share, float base_, float times)
    {
        var c = look == null ? Day : KitMesh.ColourOf(look == CityLooks.Glow ? CityLooks.LampFlame : look);
        return (new Vector3(Linear(c.r), Linear(c.g), Linear(c.b)) * share + Vector3.one * base_) * times;
    }

    void Take(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
    {
        Vector3 W(Vector3 p) => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
        foreach (var c in r.canopies)
        {
            var at = W(c.at);
            canopies.Add(new Vector4(at.x, at.y, at.z, c.reach));
        }
        foreach (var g in r.glows)
        {
            float size = Mathf.Max(g.size.x, g.size.z);
            if (size <= 0f || g.look == CityLooks.SmokeHole) continue;
            var glow = Glow(g.look);
            lamps.Add(new CanopyLamp(W(g.at), glow is { reach: > 0f } far ? far.reach : 4f + 7f * size, Burning(g.look, 0.65f, 0.2f, (0.35f + 1.5f * size) * (glow?.lights ?? Lit))));
        }
        TownRoom Room(Vector3 lo, Vector3 hi)
        {
            var across = turn * Vector3.right;
            var room = new TownRoom { middle = W(new Vector3((lo.x + hi.x) * 0.5f, lo.y, (lo.z + hi.z) * 0.5f)), half = new Vector3((hi.x - lo.x) * 0.5f, hi.y - lo.y, (hi.z - lo.z) * 0.5f), turn = Mathf.Atan2(-across.z, across.x) * Mathf.Rad2Deg, number = rooms.Count + 1 };
            rooms.Add(room);
            return room;
        }
        foreach (var s in r.storeys)
        {
            var room = Room(s.lo, s.hi);
            room.fireMost = s.fireMost;
            foreach (var d in s.doors) room.doors.Add(W(d));
            if (s.fire is { } f) room.fire = W(f);
            if (s.lamp is { } l) room.lamp = W(l);
            foreach (var w in s.windows) lamps.Add(new CanopyLamp(W(w.at), 3f + 3f * w.size, Burning(w.look, 0.7f, 0.12f, 24f * w.size), room.number, CanopyLampKind.Window));
            foreach (var w in s.small) lamps.Add(new CanopyLamp(W(w.at), 2f + 5f * w.size, Burning(w.look, 0.42f, 0.2f, 9f * w.size), room.number, CanopyLampKind.Small));
        }
        if (r.storeys.Count > 0) return;
        var doors = KitMesh.DoorsOf(r);
        foreach (var walled in r.rooms.Where(x => x.walled))
        {
            var room = Room(walled.lo, walled.hi);
            foreach (var d in doors.Take(2)) room.doors.Add(W(d));
            if (r.fire is { } f && walled.Holds(f.x, f.z, 0.3f)) room.fire = W(f);
        }
    }
}
