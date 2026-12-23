using System;
using UnityEngine;

// The windmill on the hill (#1557): a round stone tower of two floors, the meal floor and the stone floor joined by a stair along its wall, under a boarded cap that turns to face the wind and carries four sails that turn with it (MillSails). The sails pass well over a head, in front of whichever side the wind comes from.
public static class MillPlace
{
    public const float Inner = 4.4f, Foot = 5.4f, Top = 4.9f, Storey = 4.2f, Floor = 0.1f, High = Storey * 2f, Hub = 10.2f, Out = 5.95f, Blade = 6.5f, SailWide = 1.7f, CapHigh = 3.3f;
    public const float StairFrom = 2.6f, StairTo = 3.6f, StairFoot = -1.75f, StairHead = 2f, DoorWide = 1.2f, DoorHigh = PlaceMason.Course * 5f;

    static float Outer(float y) => Mathf.Lerp(Foot, Top, y / High);

    public static void Lay(PlaceMason m, Func<Vector2, float> ground)
    {
        m.stones = new[] { (CityLooks.OldLimewash, 0.6f), (CityLooks.Stone, 0.25f), (CityLooks.Lining, 0.15f) };
        m.Ring(Inner, Outer, 0f, Storey, Door(180f), Window(90f), Window(270f));
        m.Ring(Inner, Outer, Storey, High, Window(0f), Window(60f), Window(120f), Window(180f), Window(270f));
        m.RoundFloor(CityLooks.Stone, Inner + 0.15f, Floor, 0.4f, m.fine ? 0.6f : 2.4f, true);
        m.Doorstep(CityLooks.Stone, -DoorWide * 0.6f, DoorWide * 0.6f, -Inner, Floor, Foot - Inner + 0.5f);
        m.RoundFloor(CityLooks.WornPlank, Inner + 0.15f, Floor + Storey, 0.22f, m.fine ? 0.4f : 2.4f, true, new Vector4(StairFrom, StairFoot - 0.1f, StairTo, StairHead));
        m.Stair(CityLooks.OldPlank, new Vector3((StairFrom + StairTo) * 0.5f, Floor, StairFoot), new Vector3((StairFrom + StairTo) * 0.5f, Floor + Storey, StairHead), StairTo - StairFrom, Floor, 0.21f);
        m.Rail(CityLooks.OldPlank, new Vector3(StairFrom - 0.05f, Floor + Storey, StairFoot - 0.1f), new Vector3(StairFrom - 0.05f, Floor + Storey, StairHead - 1.1f));
        m.Threshold(-0.45f, -Foot, 0.45f, -2.2f, Floor, 1.98f);
        m.Room("the meal floor", -2.2f, -2.3f, 2f, 2.3f, Floor, Storey);
        m.Room("the stone floor", -1.6f, -2.3f, 2f, 2.3f, Floor + Storey, High + 1f);
        Works(m);
        var place = m.place;
        if (m.fine)
        {
            Moving(place);
            place.pads.Add(new PlacePad(Vector2.zero, new Vector2(11f, 11f), 10f));
            place.trodden.Add(new Vector2(0f, -Foot - 1.5f));
            place.door = m.In(0f, 0f, -Foot);
            place.insideEye = m.In(-0.6f, Floor + 1.6f, -3.6f);
            place.insideAt = m.In(1.4f, Floor + 1.5f, 1.5f);
            place.beyondEye = m.In(1.6f, Floor + Storey + 1.6f, -2.4f);
            place.beyondAt = m.In(-2.9f, Floor + Storey + 1.3f, 0.4f);
            var r = m.r;
            r.Block(SolidShape.Round, CityLooks.OldLimewash, m.In(-Foot, -0.5f, -Foot), m.In(Foot, High, Foot));
            r.Block(SolidShape.Pyramid, CityLooks.OldPlank, m.In(-Top, High, -Top), m.In(Top, High + CapHigh, Top));
        }
    }

    static PlaceOpening Door(float degrees) => new PlaceOpening(PlaceMason.RingAt(Inner, degrees), DoorWide, DoorHigh);

    static PlaceOpening Window(float degrees) => new PlaceOpening(PlaceMason.RingAt(Inner, degrees), 0.5f, PlaceMason.Course * 2f, PlaceMason.Course * 3f);

    static void Works(PlaceMason m)
    {
        float floor = Floor + Storey;
        m.Begin(KitPart.Tub, CityLooks.Stone);
        m.Shape(m.fine ? SolidShape.Smooth : SolidShape.Box, CityLooks.Stone, new Vector3(-2.95f, floor + 0.35f, 0f), new Vector3(1.7f, 0.3f, 1.7f), Quaternion.identity);
        m.Shape(m.fine ? SolidShape.Smooth : SolidShape.Box, CityLooks.Dulled, new Vector3(-2.95f, floor + 0.68f, 0f), new Vector3(1.6f, 0.28f, 1.6f), Quaternion.identity);
        m.Hold(-3.75f, floor, -0.8f, -2.15f, floor + 0.85f, 0.8f);
        m.Beam(CityLooks.OldLog, new Vector3(-2.95f, floor + 0.8f, 0f), new Vector3(-2.95f, Hub - 0.4f, 0f), 0.26f);
        if (!m.fine) return;
        m.Solid(CityLooks.OldPlank, -3.8f, floor, -0.85f, -2.1f, floor + 0.2f, 0.85f);
        m.Shape(SolidShape.Smooth, CityLooks.OldPlank, new Vector3(-2.95f, Hub - 1.2f, 0f), new Vector3(1.9f, 0.2f, 1.9f), Quaternion.identity);
        m.Beam(CityLooks.OldLog, new Vector3(-Inner - 0.1f, floor + 2.7f, 0f), new Vector3(Inner + 0.1f, floor + 2.7f, 0f), 0.3f, false);
        m.Solid(CityLooks.OldPlank, -3.4f, Floor, 0.9f, -2.6f, Floor + 0.9f, 2.2f);
        m.Box(CityLooks.WornPlank, -3.1f, Floor + 0.9f, 1.3f, -2.9f, Floor + Storey - 0.2f, 1.5f);
    }

    static void Moving(SitePlace place)
    {
        PlaceMoving cap = null;
        for (int k = 0; k < 2; k++)
        {
            var whole = new KitRecipe("site", k == 0 ? "mill cap" : "mill sails", BuildingRole.Great, false, 1f, 1f, 7);
            var plain = new KitRecipe("site", k == 0 ? "mill cap" : "mill sails", BuildingRole.Great, false, 1f, 1f, 7);
            foreach (bool fine in new[] { true, false })
            {
                var m = new PlaceMason(place, fine ? whole : plain, fine, 7, false);
                if (k == 0) Cap(m);
                else Sails(m);
            }
            var made = k == 0
                ? new PlaceMoving("cap", whole, plain, place.Middle + new Vector3(0f, High, 0f), Vector3.up, null)
                : new PlaceMoving("sails", whole, plain, new Vector3(0f, Hub - High, -Out), Vector3.back, cap);
            if (k == 0) cap = made;
            place.moving.Add(made);
        }
    }

    static void Cap(PlaceMason m)
    {
        m.Begin(KitPart.Tower, CityLooks.OldPlank);
        m.Shape(m.fine ? SolidShape.Smooth : SolidShape.Box, CityLooks.OldLog, new Vector3(0f, 0.12f, 0f), new Vector3(Top * 2f + 0.3f, 0.3f, Top * 2f + 0.3f) * (m.fine ? 1f : 0.86f), Quaternion.identity);
        m.Shape(m.fine ? SolidShape.Dome : SolidShape.Pyramid, CityLooks.OldPlank, new Vector3(0f, 0.2f + (CapHigh - 0.2f) * 0.5f, 0f), new Vector3(Top * 2f, CapHigh - 0.2f, Top * 2f) * (m.fine ? 1f : 0.9f), Quaternion.identity);
        m.Beam(CityLooks.OldLog, new Vector3(0f, Hub - High, 1f), new Vector3(0f, Hub - High, -Out + 0.1f), 0.5f);
        m.Box(CityLooks.OldPlank, -0.9f, 0.3f, -Top + 0.1f, 0.9f, CapHigh - 0.5f, -2.5f);
        if (!m.fine) return;
        m.Shape(SolidShape.Prism, CityLooks.OldPlank, new Vector3(0f, CapHigh - 0.3f, -3.6f), new Vector3(2.2f, 0.6f, 2.7f), Quaternion.identity);
        m.Beam(CityLooks.OldLog, new Vector3(0f, 0.9f, Top - 0.6f), new Vector3(0f, -1.2f, Top + 1.6f), 0.2f);
    }

    static void Sails(PlaceMason m)
    {
        m.Begin(KitPart.Screen, CityLooks.SailLook);
        m.Shape(SolidShape.Box, CityLooks.OldLog, Vector3.zero, new Vector3(0.7f, 0.7f, 0.5f), Quaternion.identity);
        for (int k = 0; k < 4; k++)
        {
            var by = Quaternion.AngleAxis(k * 90f, Vector3.back);
            void Part(string look, float x0, float y0, float x1, float y1, float z, float thick) =>
                m.Shape(SolidShape.Box, look, by * new Vector3((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, z), new Vector3(x1 - x0, y1 - y0, thick), by);
            Part(CityLooks.OldLog, -0.13f, 0f, 0.13f, Blade, 0f, 0.22f);
            Part(CityLooks.SailLook, 0.13f, 1.5f, SailWide - 0.2f, Blade - 0.1f, 0.04f, 0.04f);
            if (!m.fine) continue;
            Part(CityLooks.OldPlank, -0.45f, 1.4f, -0.13f, Blade, 0.02f, 0.05f);
            Part(CityLooks.OldPlank, SailWide - 0.2f, 1.4f, SailWide - 0.12f, Blade, 0f, 0.08f);
            for (int bar = 0; bar < 8; bar++)
            {
                float y = 1.45f + (Blade - 1.5f) * bar / 7f;
                Part(CityLooks.OldPlank, -0.45f, y - 0.03f, SailWide - 0.12f, y + 0.03f, -0.03f, 0.06f);
            }
        }
    }
}
