using System;
using UnityEngine;

// The temple ruins (#1557): a court of slabs before a stair up to a stone floor, a porch and a nave between two rows of columns broken at every height, the middle two of the front whole with their lintel still up, and at the back the walls of the inner room with its altar, all open to the sky. It looks down its slope.
public static class TemplePlace
{
    public const float Top = PlaceMason.Course * 3f, HalfWide = 8f, Front = -6f, Back = 18f, StairRun = 2.8f, CourtTop = 0.05f, CourtFront = -18f, High = 4.8f, Round = 0.95f, LintelHigh = 0.65f, RowAt = 6.7f;
    static readonly float[] West = { 4.8f, 3.1f, 1.2f, 2.3f, 3.9f }, East = { 2.2f, 0.7f, 3.6f, 1.6f, 0.9f };
    static readonly float[] Rows = { -4.7f, -1.2f, 2.3f, 5.8f, 9.3f };

    public static void Lay(PlaceMason m, Func<Vector2, float> ground)
    {
        m.stones = new[] { (CityLooks.OldLimewash, 0.55f), (CityLooks.Lining, 0.33f), (CityLooks.Rubble, 0.12f) };
        m.Slabs(-5.5f, CourtFront, 5.5f, Front - StairRun, CourtTop, 1.5f, 0.12f, CityLooks.EarthFloor);
        m.Apron(-5.5f, CourtFront, 5.5f, Front - StairRun, CourtTop);
        m.Wall(new Vector2(-HalfWide, Front + 0.5f), new Vector2(HalfWide, Front + 0.5f), 1f, 0f, _ => Top - 0.14f, false);
        m.Wall(new Vector2(HalfWide, Back - 0.5f), new Vector2(-HalfWide, Back - 0.5f), 1f, 0f, _ => Top - 0.14f, false);
        m.Wall(new Vector2(HalfWide - 0.5f, Front + 1f), new Vector2(HalfWide - 0.5f, Back - 1f), 1f, 0f, _ => Top - 0.14f, false);
        m.Wall(new Vector2(-HalfWide + 0.5f, Back - 1f), new Vector2(-HalfWide + 0.5f, Front + 1f), 1f, 0f, _ => Top - 0.14f, false);
        m.Slabs(-HalfWide, Front, HalfWide, Back, Top, 1.55f, 0.06f, CityLooks.EarthFloor);
        m.Hold(-HalfWide, -0.5f, Front, HalfWide, Top, Back);
        m.Stair(CityLooks.OldLimewash, new Vector3(0f, 0f, Front - StairRun), new Vector3(0f, Top, Front), 8f, -0.3f, 0.18f);
        for (int k = 0; k < Rows.Length; k++)
        {
            m.Column(new Vector2(-RowAt, Rows[k]), Top, West[k], Round, West[k] >= High);
            m.Column(new Vector2(RowAt, Rows[k]), Top, East[k], Round, East[k] >= High);
        }
        m.Column(new Vector2(-2.3f, Rows[0]), Top, High, Round, true);
        m.Column(new Vector2(2.3f, Rows[0]), Top, High, Round, true);
        m.Begin(KitPart.Beam);
        m.Solid(CityLooks.OldLimewash, -3.1f, Top + High, Rows[0] - 0.5f, 3.1f, Top + High + LintelHigh, Rows[0] + 0.5f);
        if (m.fine) m.Box(CityLooks.Dulled, -3.2f, Top + High + LintelHigh, Rows[0] - 0.6f, 1.4f, Top + High + LintelHigh + 0.18f, Rows[0] + 0.6f);
        InnerRoom(m);
        Fallen(m);
        m.Threshold(-1.3f, Front, 1.3f, -4f, Top, 3f);
        m.Threshold(-0.6f, 9.1f, 0.6f, 10.7f, Top, 2.4f);
        m.Room("the porch", -5.3f, -3.6f, 5.3f, 1f, Top, Top + 3f, false);
        m.Room("the nave", -3.2f, 1f, 3.2f, 9.1f, Top, Top + 3f, false);
        m.Room("the inner room", -4f, 10.7f, 4f, 13.4f, Top, Top + 3f, false);
        if (!m.fine) return;
        var place = m.place;
        place.pads.Add(new PlacePad(new Vector2(0f, 0f), new Vector2(HalfWide + 5.7f, Back + 5.7f), 11f));
        place.trodden.Add(new Vector2(0f, CourtFront - 1.5f));
        place.door = m.In(0f, 0f, Front - StairRun);
        place.insideEye = m.In(0f, Top + 1.6f, -3f);
        place.insideAt = m.In(0f, Top + 1.3f, 14f);
        place.beyondEye = m.In(0.4f, Top + 1.6f, 10f);
        place.beyondAt = m.In(-0.6f, Top + 1f, 16f);
        var r = m.r;
        r.Block(SolidShape.Box, CityLooks.OldLimewash, m.In(-HalfWide, -0.6f, Front - 1.4f), m.In(HalfWide, Top, Back));
        r.Block(SolidShape.Box, CityLooks.OldLimewash, m.In(-2.8f, Top, Rows[0] - 0.4f), m.In(-1.8f, Top + High, Rows[0] + 0.4f));
        r.Block(SolidShape.Box, CityLooks.OldLimewash, m.In(1.8f, Top, Rows[0] - 0.4f), m.In(2.8f, Top + High, Rows[0] + 0.4f));
        r.Block(SolidShape.Box, CityLooks.OldLimewash, m.In(-3.1f, Top + High, Rows[0] - 0.5f), m.In(3.1f, Top + High + LintelHigh, Rows[0] + 0.5f));
        r.Block(SolidShape.Box, CityLooks.OldLimewash, m.In(-RowAt - 0.4f, Top, Rows[0] - 0.4f), m.In(-RowAt + 0.4f, Top + High, Rows[0] + 0.4f));
        r.Block(SolidShape.Box, CityLooks.OldLimewash, m.In(-RowAt - 0.4f, Top, Rows[1] - 0.4f), m.In(-RowAt + 0.4f, Top + West[1], Rows[1] + 0.4f));
        r.Block(SolidShape.Box, CityLooks.OldLimewash, m.In(RowAt - 0.4f, Top, Rows[2] - 0.4f), m.In(RowAt + 0.4f, Top + East[2], Rows[2] + 0.4f));
        r.Block(SolidShape.Box, CityLooks.Dulled, m.In(-5.4f, Top, 10f), m.In(5.4f, Top + 1.9f, 17f));
    }

    static void InnerRoom(PlaceMason m)
    {
        float Side(float s) => Top + 1.1f + 1.5f * Mathf.Clamp01(s / 7f) + 0.35f * Mathf.Sin(s * 2.1f);
        m.Wall(new Vector2(-5.4f, 9.9f), new Vector2(5.4f, 9.9f), 0.8f, Top, s => Top + (s < 5.4f ? 2.6f : 1.5f) + 0.5f * Mathf.Sin(s * 1.7f), true, new PlaceOpening(5.4f, 1.8f, 9f));
        m.Wall(new Vector2(5f, 10.3f), new Vector2(5f, 16.6f), 0.8f, Top, Side, true);
        m.Wall(new Vector2(-5f, 10.3f), new Vector2(-5f, 16.6f), 0.8f, Top, s => Side(s) + 0.6f, true);
        m.Wall(new Vector2(-5.4f, 17f), new Vector2(5.4f, 17f), 0.8f, Top, s => Top + 3.3f - 0.13f * s + 0.4f * Mathf.Sin(s * 1.3f), true);
        m.Begin(KitPart.Footing);
        m.Solid(CityLooks.Dulled, -1.5f, Top, 14.4f, 1.5f, Top + 0.25f, 16f);
        m.Solid(CityLooks.OldLimewash, -1f, Top + 0.25f, 14.8f, 1f, Top + 1.05f, 15.7f);
        if (m.fine) m.Box(CityLooks.Limewash, -1.15f, Top + 1.05f, 14.7f, 1.15f, Top + 1.2f, 15.8f);
    }

    static void Fallen(PlaceMason m)
    {
        m.Fallen(new Vector2(5f, 4.2f), Top, 72f, 0.85f, 2.4f);
        m.Fallen(new Vector2(-4.7f, 3.9f), Top, 20f, 0.85f, 1.6f);
        m.Fallen(new Vector2(4f, -13f), CourtTop, 118f, 0.85f, 2.8f);
        m.Fallen(new Vector2(-9.8f, 1.5f), 0f, 82f, 0.85f, 2.2f);
        if (!m.fine) return;
        m.Fallen(new Vector2(9.7f, 7f), 0f, 65f, 0.85f, 1.7f);
        m.Fallen(new Vector2(-4.2f, -15.6f), CourtTop, 40f, 0.85f, 0.9f);
        m.Heap(new Vector2(7.2f, -10.5f), 0f, 1.4f, 0.8f, 12);
        m.Heap(new Vector2(-9.6f, 13f), 0f, 1.5f, 0.9f, 12);
    }
}
