using System;
using UnityEngine;

// The stargazer's tower (#1557): a round tower of three floors, a stair along the wall from each to the next, first on one side then on the other, up to an open roof with a parapet; on the roof's north side a slate sighting stone with a tall slot through it: from the pale foot stone before it the pole star stands in the slot, sitting or standing (poleUp, the pole's height over the sky's edge there), so the tower's front is always turned south.
public static class StargazerPlace
{
    public const float Inner = 4.4f, Foot = 5.3f, Top = 5f, Storey = 4.2f, Floor = 0.1f, Parapet = 1.05f, PoleUp = 20f;
    public const int Storeys = 3;
    public const float RoofAt = Floor + Storey * Storeys, StoneAt = 3.3f, FootAt = 0.6f, SlotWide = 0.26f, EyeLow = 1f, EyeHigh = 1.7f, SlotSpare = 0.12f, JambWide = 0.5f, StoneThick = 0.35f;

    static float Outer(float y) => Mathf.Lerp(Foot, Top, y / (Storey * Storeys));

    public static void Lay(PlaceMason m, Func<Vector2, float> ground)
    {
        m.stones = new[] { (CityLooks.Rubble, 0.6f), (CityLooks.Spattered, 0.3f), (CityLooks.Lining, 0.1f) };
        m.Ring(Inner, Outer, 0f, Storey, Door(180f), Window(270f));
        m.Ring(Inner, Outer, Storey, Storey * 2f, Window(0f), Window(120f), Window(180f));
        m.Ring(Inner, Outer, Storey * 2f, Storey * 3f, Window(0f), Window(90f), Window(135f), Window(180f), Window(225f), Window(270f));
        m.Ring(Top - 0.45f, _ => Top, Storey * 3f, RoofAt + Parapet);
        m.RoundFloor(CityLooks.Stone, Inner + 0.15f, Floor, 0.4f, m.fine ? 0.6f : 2.4f, true);
        m.Doorstep(CityLooks.Stone, -0.7f, 0.7f, -Inner, Floor, Foot - Inner + 0.5f);
        for (int k = 0; k < Storeys; k++)
        {
            float side = k % 2 == 0 ? 1f : -1f, from = Floor + Storey * k, to = from + Storey, x0 = side > 0f ? MillPlace.StairFrom : -MillPlace.StairTo, x1 = x0 + 1f, foot = side * MillPlace.StairFoot, head = side * MillPlace.StairHead;
            bool roof = k == Storeys - 1;
            m.RoundFloor(roof ? CityLooks.Stone : CityLooks.WornPlank, Inner + 0.15f, to, 0.24f, m.fine ? 0.45f : 2.4f, !roof, new Vector4(x0, Mathf.Min(foot - side * 0.1f, head), x1, Mathf.Max(foot - side * 0.1f, head)));
            m.Stair(k == 0 ? CityLooks.Stone : CityLooks.OldPlank, new Vector3((x0 + x1) * 0.5f, from, foot), new Vector3((x0 + x1) * 0.5f, to, head), 1f, from, 0.21f);
            float rail = side > 0f ? x0 - 0.05f : x1 + 0.05f;
            m.Rail(CityLooks.OldPlank, new Vector3(rail, to, foot - side * 0.1f), new Vector3(rail, to, head - side * 1.1f));
        }
        m.Threshold(-0.45f, -Foot, 0.45f, -2.2f, Floor, 1.98f);
        m.Room("the store", -2.2f, -2.3f, 2f, 2.3f, Floor, Storey);
        m.Room("the sleeping floor", -2f, -2.3f, 2f, 2.3f, Floor + Storey, Storey * 2f);
        m.Room("the chart floor", -2f, -2.3f, 2f, 2.3f, Floor + Storey * 2f, Storey * 3f);
        m.Room("the roof", -2.4f, -2.4f, 2f, 2.4f, RoofAt, RoofAt + 3f, false);
        Sighting(m);
        Fittings(m);
        if (!m.fine) return;
        var place = m.place;
        place.pads.Add(new PlacePad(Vector2.zero, new Vector2(11f, 11f), 10f));
        place.trodden.Add(new Vector2(0f, -Foot - 1.5f));
        place.door = m.In(0f, 0f, -Foot);
        place.insideEye = m.In(-0.6f, Floor + 1.6f, -3.6f);
        place.insideAt = m.In(1.4f, Floor + 1.5f, 1.5f);
        place.beyondEye = m.In(0f, RoofAt + 1.6f, FootAt);
        place.beyondAt = m.In(0f, RoofAt + 1.6f + Rises(place.poleUp), StoneAt);
        place.sightFrom = m.In(0f, RoofAt, FootAt);
        m.r.Block(SolidShape.Round, CityLooks.Stone, m.In(-Foot, -0.5f, -Foot), m.In(Foot, RoofAt + Parapet, Foot));
        m.r.Block(SolidShape.Box, CityLooks.Slate, m.In(-0.7f, RoofAt, StoneAt - 0.2f), m.In(0.7f, RoofAt + StoneHigh(place.poleUp), StoneAt + 0.2f));
    }

    static float Rises(float poleUp) => (StoneAt - FootAt) * Mathf.Tan(poleUp * Mathf.Deg2Rad);

    public static float SlotFrom(float poleUp) => EyeLow + Rises(poleUp) - SlotSpare;

    public static float SlotTo(float poleUp) => EyeHigh + Rises(poleUp) + SlotSpare;

    public static float StoneHigh(float poleUp) => SlotTo(poleUp) + 0.55f;

    static void Sighting(PlaceMason m)
    {
        float lo = RoofAt + SlotFrom(m.place.poleUp), hi = RoofAt + SlotTo(m.place.poleUp), top = RoofAt + StoneHigh(m.place.poleUp);
        float wide = SlotWide * 0.5f + JambWide, z0 = StoneAt - StoneThick * 0.5f, z1 = StoneAt + StoneThick * 0.5f;
        m.Begin(KitPart.Post, CityLooks.Slate);
        m.Box(CityLooks.Slate, -wide, RoofAt - 0.1f, z0, wide, lo, z1);
        m.Box(CityLooks.Slate, -wide, lo, z0, -SlotWide * 0.5f, hi, z1);
        m.Box(CityLooks.Slate, SlotWide * 0.5f, lo, z0, wide, hi, z1);
        m.Box(CityLooks.Slate, -wide, hi, z0, wide, top - 0.2f, z1);
        m.Box(CityLooks.Slate, -wide * 0.7f, top - 0.2f, z0 + 0.04f, wide * 0.7f, top, z1 - 0.04f);
        m.Hold(-wide, RoofAt - 0.1f, z0, wide, top, z1);
        m.Begin(KitPart.Floor, CityLooks.Limewash);
        m.Box(CityLooks.Limewash, -0.35f, RoofAt, FootAt - 0.35f, 0.35f, RoofAt + 0.015f, FootAt + 0.35f);
    }

    static void Fittings(PlaceMason m)
    {
        if (!m.fine) return;
        m.Begin(KitPart.Plank, CityLooks.OldPlank);
        m.Solid(CityLooks.OldPlank, -3.6f, Floor, -1.2f, -2.7f, Floor + 0.45f, 1.2f);
        float bed = Floor + Storey;
        m.Solid(CityLooks.OldPlank, -1.1f, bed, 2.95f, 1.1f, bed + 0.4f, 3.85f);
        m.Box(CityLooks.Mat, -1f, bed + 0.4f, 3.05f, 1f, bed + 0.48f, 3.75f);
        float chart = bed + Storey;
        m.Solid(CityLooks.OldPlank, -1.1f, chart, -3.85f, 1.1f, chart + 0.78f, -2.95f);
        m.Box(CityLooks.Linen, -0.7f, chart + 0.78f, -3.7f, 0.6f, chart + 0.79f, -3.1f);
        for (int k = 0; k < 12; k++)
        {
            float a = k * 30f * Mathf.Deg2Rad;
            m.Shape(SolidShape.Box, CityLooks.WornPlank, new Vector3(0.75f, chart + 1.13f + Mathf.Sin(a) * 0.33f, -3.4f + Mathf.Cos(a) * 0.33f), new Vector3(0.04f, 0.05f, 0.18f), Quaternion.Euler(-(k * 30f) + 90f, 0f, 0f));
        }
    }

    static PlaceOpening Door(float degrees) => new PlaceOpening(PlaceMason.RingAt(Inner, degrees), MillPlace.DoorWide, MillPlace.DoorHigh);

    static PlaceOpening Window(float degrees) => new PlaceOpening(PlaceMason.RingAt(Inner, degrees), 0.45f, PlaceMason.Course * 2f, PlaceMason.Course * 3f);
}
