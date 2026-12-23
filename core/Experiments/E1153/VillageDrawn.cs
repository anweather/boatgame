// A settlement's plan drawn plainly through the village experiments' eye (#1153, #1154): its worked ground, its buildings by their walling, roof and chimney, its bounds, boats, net racks and yard things, each thing numbered so its pixels can be counted; what stands out by day (doors open, washing, nets, floats and pots, smoke) is handed in as a state.
using System;
using System.Collections.Generic;
using UnityEngine;

public enum Shown { Ground, Building, Door, Boat, Washing, Gear, Smoke }

public readonly struct DrawnBoat
{
    public readonly Vector2 at, along;
    public readonly float length, beam;
    public readonly bool keelUp;

    public DrawnBoat(Vector2 at, Vector2 along, float length, float beam, bool keelUp)
    {
        this.at = at;
        this.along = along.normalized;
        this.length = length;
        this.beam = beam;
        this.keelUp = keelUp;
    }

    public float High => Mathf.Clamp(length * 0.13f, 0.5f, 1.1f);
}

public sealed class VillageState
{
    public readonly List<DrawnBoat> boats = new();
    public bool doorsOpen = true, washing = true, gear = true, smokeAll;
}

public static class VillageDrawn
{
    public const int Step = 1000;
    public const float LineHigh = 1.8f, SmokeShare = 0.35f, SmokeHigh = 9f;

    public static readonly Color Rubble = new(0.52f, 0.5f, 0.46f), Lime = new(0.88f, 0.86f, 0.8f), Cob = new(0.76f, 0.66f, 0.5f), Plank = new(0.44f, 0.36f, 0.27f), Tarred = new(0.16f, 0.14f, 0.13f), Log = new(0.4f, 0.3f, 0.2f);
    public static readonly Color Thatch = new(0.58f, 0.49f, 0.31f), Slate = new(0.32f, 0.35f, 0.4f), Turf = new(0.36f, 0.45f, 0.22f), Hole = new(0.07f, 0.06f, 0.05f), Leaf = new(0.36f, 0.27f, 0.18f);

    public static Color Walls(SettlementBuilding h) => h.walling switch
    {
        VillageWalling.Limewash => Lime,
        VillageWalling.Cob => Cob,
        VillageWalling.Log => Log,
        VillageWalling.Plank => CottageDress.PlankLook(h.seed) == CityLooks.Tarred ? Tarred : Plank,
        _ => Rubble,
    };

    public static Color Roof(SettlementBuilding h) => h.roof == CityLooks.Slate ? Slate : h.roof == CityLooks.Turf ? Turf : h.roof == CityLooks.Thatch ? Thatch : Plank;

    public static bool Smokes(SettlementBuilding h, bool all) => h.chimney && (all || Seeded.Unit(h.seed, 1153) < SmokeShare);

    public static bool StandsOpen(SettlementBuilding h) => 0.5f + 0.5f * TestGround.Hash(h.seed, 2, 809) < 0.35f;

    public static Vector2 Door(SettlementBuilding h) => CottageDress.Corner(h) + h.Across * (CottageDress.DoorAt(h) + CottageDress.DoorWide * 0.5f);

    public static void Buildings(VillageEye eye, SettlementPlan v, VillageState state)
    {
        for (int i = 0; i < v.buildings.Count; i++)
        {
            var h = v.buildings[i];
            eye.thing = Step * (int)Shown.Building + i;
            eye.House(h.at, h.front, h.wide, h.deep, h.floor - 1.5f, h.floor + h.eaves, h.floor + h.eaves + h.rise, Walls(h), Roof(h), h.lean);
            if (h.chimney) eye.Box(h.at + h.Across * (h.wide * 0.5f - 0.45f), h.front, 0.65f, 0.65f, h.floor + h.eaves, h.floor + h.eaves + h.rise + 0.8f, Rubble * 0.85f);
            eye.thing = Step * (int)Shown.Door + i;
            foreach (var (side, o) in CottageDress.Openings(h, CottageDress.DoorAt(h)))
            {
                var p = CottageDress.Outside(h, side, o.at + o.wide * 0.5f, 0.05f);
                var w = CottageDress.World(h, new Vector3(p.x, 0f, p.y));
                var facing = side switch { 0 => h.front, 1 => -h.front, 2 => -h.Across, _ => h.Across };
                eye.Upright(new Vector2(w.x, w.z), facing, o.wide, h.floor + o.sill, h.floor + o.sill + o.high, o.IsDoor && !(state.doorsOpen && StandsOpen(h)) ? Leaf : Hole);
            }
            if (!Smokes(h, state.smokeAll)) continue;
            eye.thing = Step * (int)Shown.Smoke + i;
            var pot = h.at + h.Across * (h.wide * 0.5f - 0.45f);
            float top = h.floor + h.eaves + h.rise + 0.9f;
            for (int k = 0; k < 6; k++) eye.Box(pot + new Vector2(0.5f, 0.35f) * (k * 1.2f), h.front, 0.5f + 0.25f * k, 0.5f + 0.25f * k, top + SmokeHigh * k / 6f, top + SmokeHigh * (k + 1) / 6f, new Color(0.72f, 0.73f, 0.75f));
        }
    }

    public static void Bounds(VillageEye eye, SettlementPlan v, Func<float, float, float> height)
    {
        eye.thing = 0;
        foreach (var (line, kind) in v.bounds)
            for (int i = 1; i < line.Length; i++)
            {
                var d = line[i] - line[i - 1];
                var mid = (line[i] + line[i - 1]) * 0.5f;
                float g = height(mid.x, mid.y);
                var c = kind switch { VillageBound.DryStone => Rubble, VillageBound.HedgeBank => new Color(0.27f, 0.38f, 0.17f), _ => Plank };
                if (d.sqrMagnitude > 0.01f) eye.Box(mid, new Vector2(-d.y, d.x).normalized, d.magnitude, 0.4f, g - 0.6f, g + 1.1f, c);
            }
    }

    public static void Things(VillageEye eye, SettlementPlan v, List<YardThing> yard, VillageState state, Func<float, float, float> height)
    {
        for (int i = 0; i < state.boats.Count; i++)
        {
            var b = state.boats[i];
            eye.thing = Step * (int)Shown.Boat + i;
            eye.Boat(b.at, b.along, b.length, b.beam, height(b.at.x, b.at.y), b.High, b.keelUp, Tarred, Plank);
        }
        for (int i = 0; i < v.racks.Count; i++)
        {
            var (a, b) = v.racks[i];
            eye.thing = Step * (int)Shown.Gear + i;
            var along = (b - a).normalized;
            float g = height((a.x + b.x) * 0.5f, (a.y + b.y) * 0.5f);
            var across = new Vector2(-along.y, along.x);
            eye.Box((a + b) * 0.5f, across, (b - a).magnitude, 0.08f, g + 1.95f, g + 2.05f, Plank);
            if (state.gear) eye.Upright((a + b) * 0.5f, across, (b - a).magnitude * 0.9f, g + 0.7f, g + 1.95f, new Color(0.45f, 0.36f, 0.26f));
        }
        for (int i = 0; i < v.things.Count; i++)
        {
            var (kind, at, turn) = v.things[i];
            bool gear = kind is QuarterThing.Pot or QuarterThing.NetHeap or QuarterThing.Basket or QuarterThing.Crate or QuarterThing.Coil or QuarterThing.Oars;
            if (gear && !state.gear) continue;
            eye.thing = gear ? Step * (int)Shown.Gear + 100 + i : 0;
            float g = height(at.x, at.y);
            eye.Box(at, HomeVillageSite.Compass(turn), 0.8f, 0.6f, g, g + 0.6f, gear ? new Color(0.5f, 0.4f, 0.26f) : Plank);
        }
        for (int i = 0; i < yard.Count; i++)
        {
            var t = yard[i];
            float g = height(t.at.x, t.at.y);
            if (t.kind == ThingKind.Washline)
            {
                var d = t.to - t.at;
                var across = new Vector2(-d.y, d.x).normalized;
                eye.thing = 0;
                foreach (var p in new[] { t.at, t.to }) eye.Box(p, across, 0.09f, 0.09f, height(p.x, p.y), height(p.x, p.y) + LineHigh, Plank);
                if (!state.washing) continue;
                eye.thing = Step * (int)Shown.Washing + i;
                float line = (g + height(t.to.x, t.to.y)) * 0.5f + LineHigh - 0.15f;
                foreach (float s in new[] { 0.2f, 0.42f, 0.7f }) eye.Upright(t.at + d * s, across, 0.75f, line - 0.95f, line, new Color(0.86f, 0.83f, 0.74f));
                continue;
            }
            bool gear = t.kind is ThingKind.NetHeap or ThingKind.NetFloat or ThingKind.CrabPot or ThingKind.FishBasket or ThingKind.Oar;
            if (gear && !state.gear) continue;
            eye.thing = gear ? Step * (int)Shown.Gear + 500 + i : 0;
            var half = YardSizes.Half(t.kind);
            eye.Box(t.at, HomeVillageSite.Compass(t.turn), half.x * 2f, half.y * 2f, g, g + (t.use == YardUse.Leant ? 1.4f : 0.55f), gear ? new Color(0.5f, 0.4f, 0.26f) : Plank);
        }
        eye.thing = 0;
    }
}
