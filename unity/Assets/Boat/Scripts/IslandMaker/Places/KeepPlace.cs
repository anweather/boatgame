using System;
using UnityEngine;

// The ruined keep by the south coast (#1557): a yard inside a broken wall with its gate still arched over, and in it the keep: a stair up its front to the hall, open to the sky, its walls broken from two floors down to one; from the hall a stair down to the undercroft, and off that the strongroom, its door gone from its hinges. The hall stands a floor over the yard and the strongroom under it at the yard's own level, so nothing is dug.
public static class KeepPlace
{
    public const float YardX = 15f, YardZ = 14f, YardThick = 1.2f, GateWide = 2.8f, GateHigh = PlaceMason.Course * 7f, GateTop = 4.7f;
    public const float X = 6f, Z0 = -1f, Z1 = 9f, Thick = 1.2f, Storey = 4.2f, Floor = 0.1f, Hall = Floor + Storey, Two = Storey * 2f, DoorX = -1.2f, DoorWide = 1.3f, DoorHigh = PlaceMason.Course * 5f;
    const float InX = X - Thick, InZ0 = Z0 + Thick, InZ1 = Z1 - Thick, StairX0 = -4.7f, StairX1 = -3.7f, StairFoot = 6.2f, StairHead = 1.4f, CrossAt = 0.6f, CrossThick = 0.8f, StrongDoor = 4f;

    public static void Lay(PlaceMason m, Func<Vector2, float> ground)
    {
        m.stones = new[] { (CityLooks.Rubble, 0.5f), (CityLooks.Spattered, 0.32f), (CityLooks.Dulled, 0.13f), (CityLooks.Mossed, 0.05f) };
        Yard(m);
        Keep(m);
        m.Threshold(-1f, -YardZ - 0.6f, 1f, -YardZ + 1f, 0f, 2.8f);
        m.Room("the yard", -10f, -YardZ + 1f, 10f, -3.2f, 0f, 3f, false);
        if (!m.fine) return;
        var place = m.place;
        place.pads.Add(new PlacePad(Vector2.zero, new Vector2(YardX + 6.3f, YardZ + 6.3f), 10f));
        place.trodden.Add(new Vector2(0f, -YardZ - 1.8f));
        place.trodden.Add(new Vector2(4.6f, -3.4f));
        place.door = m.In(0f, 0f, -YardZ - 0.6f);
        place.insideEye = m.In(-2.6f, Floor + 1.6f, 6.6f);
        place.insideAt = m.In(2.5f, Floor + 1.1f, 3.4f);
        place.beyondEye = m.In(4.2f, Hall + 1.6f, 1f);
        place.beyondAt = m.In(-4.6f, Hall + 1.4f, 6f);
        var r = m.r;
        r.Block(SolidShape.Box, CityLooks.Rubble, m.In(-X, -0.6f, Z0), m.In(X, Storey + 1f, Z1));
        r.Block(SolidShape.Box, CityLooks.Rubble, m.In(-X, Storey + 1f, 2f), m.In(-1f, Two, Z1));
        r.Block(SolidShape.Box, CityLooks.Rubble, m.In(-YardX - 0.6f, -0.6f, -YardZ - 0.6f), m.In(-2.4f, 2.4f, -YardZ + 0.6f));
        r.Block(SolidShape.Box, CityLooks.Rubble, m.In(2.4f, -0.6f, -YardZ - 0.6f), m.In(YardX + 0.6f, 1.8f, -YardZ + 0.6f));
        r.Block(SolidShape.Box, CityLooks.Rubble, m.In(-YardX - 0.6f, -0.6f, -YardZ), m.In(-YardX + 0.6f, 2.2f, YardZ));
        r.Block(SolidShape.Box, CityLooks.Rubble, m.In(YardX - 0.6f, -0.6f, -YardZ), m.In(YardX + 0.6f, 1.7f, YardZ));
        r.Block(SolidShape.Box, CityLooks.Rubble, m.In(-YardX, -0.6f, YardZ - 0.6f), m.In(YardX, 2f, YardZ + 0.6f));
        r.Block(SolidShape.Box, CityLooks.Rubble, m.In(-2.4f, GateHigh, -YardZ - 0.6f), m.In(2.4f, GateTop, -YardZ + 0.6f));
    }

    static float Broken(float s, float low, float high, float phase) => Mathf.Lerp(low, high, 0.5f + 0.32f * Mathf.Sin(s * 0.42f + phase) + 0.18f * Mathf.Sin(s * 1.31f + phase * 2f));

    static void Yard(PlaceMason m)
    {
        float Gate(float s)
        {
            float off = Mathf.Abs(s - YardX - 0.6f);
            return off < 2.4f ? GateTop : Mathf.Max(Broken(s, 1f, 3.4f, 0.8f), GateTop - (off - 2.4f) * 1.6f);
        }
        m.Wall(new Vector2(-YardX - 0.6f, -YardZ), new Vector2(YardX + 0.6f, -YardZ), YardThick, 0f, Gate, true, new PlaceOpening(YardX + 0.6f, GateWide, GateHigh));
        m.Wall(new Vector2(-YardX, -YardZ + 0.6f), new Vector2(-YardX, YardZ - 0.6f), YardThick, 0f, s => Broken(s, 1.2f, 3.2f, 2.1f), true);
        m.Wall(new Vector2(YardX, -YardZ + 0.6f), new Vector2(YardX, YardZ - 0.6f), YardThick, 0f, s => Broken(s, 0.8f, 2.9f, 4.4f), true);
        m.Wall(new Vector2(-YardX - 0.6f, YardZ), new Vector2(YardX + 0.6f, YardZ), YardThick, 0f, s => Broken(s, 1f, 3f, 5.6f), true);
        if (!m.fine) return;
        m.Begin(KitPart.Beam, CityLooks.OldLog);
        m.Box(CityLooks.OldLog, -GateWide * 0.5f, GateHigh - 0.02f, -YardZ - 0.5f, GateWide * 0.5f, GateHigh + 0.24f, -YardZ + 0.5f);
        m.Heap(new Vector2(11.6f, 9.8f), 0f, 1.8f, 1.1f, 22);
        m.Heap(new Vector2(-12.2f, -9.4f), 0f, 1.5f, 0.8f, 14);
        m.Heap(new Vector2(8.4f, 2.2f), 0f, 1.4f, 1f, 16);
        m.Heap(new Vector2(-9.6f, 11.2f), 0f, 1.3f, 0.7f, 10);
    }

    static float HallWall(float x, float z)
    {
        float west = Mathf.Clamp01((-x + 2.4f) / 5f), back = Mathf.Clamp01((z - 1f) / 9f) * 0.55f;
        return Mathf.Lerp(Storey + 1.3f, Two + 0.2f, Mathf.Clamp01(west + back)) + 0.3f * Mathf.Sin(x * 1.9f + z * 1.3f);
    }

    static void Keep(PlaceMason m)
    {
        m.Wall(new Vector2(-X, Z0 + Thick * 0.5f), new Vector2(X, Z0 + Thick * 0.5f), Thick, 0f, _ => Storey, false);
        m.Wall(new Vector2(-X, Z1 - Thick * 0.5f), new Vector2(X, Z1 - Thick * 0.5f), Thick, 0f, _ => Storey, false, Slit(8.8f), Slit(2.4f));
        m.Wall(new Vector2(-X + Thick * 0.5f, InZ0), new Vector2(-X + Thick * 0.5f, InZ1), Thick, 0f, _ => Storey, false);
        m.Wall(new Vector2(X - Thick * 0.5f, InZ0), new Vector2(X - Thick * 0.5f, InZ1), Thick, 0f, _ => Storey, false, Slit(3.8f));
        const float Up = 0.9f;
        m.Wall(new Vector2(-X, Z0 + Up * 0.5f), new Vector2(X, Z0 + Up * 0.5f), Up, Storey, s => Mathf.Abs(s - X - DoorX) < 1.7f ? Two + 0.1f : HallWall(s - X, Z0), true, new PlaceOpening(X + DoorX, DoorWide, DoorHigh));
        m.Wall(new Vector2(-X, Z1 - Up * 0.5f), new Vector2(X, Z1 - Up * 0.5f), Up, Storey, s => HallWall(s - X, Z1), true, new PlaceOpening(4.2f, 0.9f, 1.26f, 1.26f));
        m.Wall(new Vector2(-X + Up * 0.5f, Z0 + Up), new Vector2(-X + Up * 0.5f, Z1 - Up), Up, Storey, s => HallWall(-X, Z0 + s), true, new PlaceOpening(4.1f, 0.5f, 1.26f, 1.26f));
        m.Wall(new Vector2(X - Up * 0.5f, Z0 + Up), new Vector2(X - Up * 0.5f, Z1 - Up), Up, Storey, s => HallWall(X, Z0 + s), true);
        m.Wall(new Vector2(CrossAt, InZ0), new Vector2(CrossAt, InZ1), CrossThick, 0f, _ => Storey, false, new PlaceOpening(StrongDoor - InZ0, 1.3f, DoorHigh));
        m.Begin(KitPart.Floor, CityLooks.EarthFloor);
        bool was = m.r.Within;
        m.r.Within = m.fine;
        m.Box(CityLooks.EarthFloor, -InX, -0.2f, InZ0, InX, Floor, InZ1);
        m.r.Within = was;
        m.Hold(-InX, -0.4f, InZ0, InX, Floor, InZ1);
        HallFloor(m);
        m.Stair(CityLooks.Dulled, new Vector3((StairX0 + StairX1) * 0.5f, Floor, StairFoot), new Vector3((StairX0 + StairX1) * 0.5f, Hall, StairHead), StairX1 - StairX0, Floor, 0.2f);
        m.Rail(CityLooks.OldPlank, new Vector3(StairX1 + 0.05f, Hall, StairFoot + 0.1f), new Vector3(StairX1 + 0.05f, Hall, StairHead + 1.1f));
        float landing = DoorX + 1.1f, z = Z0 - 0.75f;
        m.Begin(KitPart.Stair, CityLooks.Dulled);
        m.Solid(CityLooks.Dulled, DoorX - 1.1f, -0.5f, Z0 - 1.5f, landing, Hall, Z0);
        m.Stair(CityLooks.Dulled, new Vector3(landing + 5.2f, 0f, z), new Vector3(landing, Hall, z), 1.5f, -0.3f, 0.2f);
        m.Hold(DoorX - DoorWide * 0.5f, Storey - 0.2f, Z0, DoorX + DoorWide * 0.5f, Hall, InZ0);
        m.Begin(KitPart.Floor, CityLooks.Dulled);
        m.Box(CityLooks.Dulled, DoorX - DoorWide * 0.5f, Storey, Z0, DoorX + DoorWide * 0.5f, Hall, InZ0);
        m.Threshold(DoorX - 0.4f, Z0 - 0.4f, DoorX + 0.4f, InZ0 + 0.4f, Hall, 1.95f);
        m.Threshold(-0.2f, StrongDoor - 0.35f, 1.4f, StrongDoor + 0.35f, Floor, 1.95f);
        m.Room("the hall", -3.2f, 0.6f, 4.4f, 7.4f, Hall, Hall + 3f, false);
        m.Room("the undercroft", -3.2f, 0.6f, -0.2f, 7.4f, Floor, Storey);
        m.Room("the strongroom", 1.4f, 0.6f, 4.4f, 6f, Floor, Storey);
        if (!m.fine) return;
        m.Begin(KitPart.Beam, CityLooks.OldLog);
        foreach (float at in new[] { 1.6f, 3.4f, 5.2f, 6.9f }) m.Beam(CityLooks.OldLog, new Vector3(-X + 0.5f, Two - 0.5f, at), new Vector3(-X + 1.3f + at * 0.14f, Two - 0.56f, at), 0.24f, false);
        m.Begin(KitPart.Panel, CityLooks.Soot);
        m.Box(CityLooks.Soot, 0.18f, Floor + 0.45f, StrongDoor + 0.6f, 0.24f, Floor + 0.55f, StrongDoor + 0.86f);
        m.Box(CityLooks.Soot, 0.18f, Floor + 1.45f, StrongDoor + 0.6f, 0.24f, Floor + 1.55f, StrongDoor + 0.86f);
        m.Solid(CityLooks.OldPlank, 1.6f, Floor, 6.6f, 4.4f, Floor + 0.6f, 7.4f);
    }

    static void HallFloor(PlaceMason m)
    {
        const float Deep = 0.34f;
        m.Hold(StairX0 - 0.1f, Hall - Deep, StairFoot + 0.1f, StairX1, Hall, InZ1 + 0.3f);
        m.Hold(StairX0 - 0.1f, Hall - Deep, InZ0 - 0.3f, StairX1, Hall, StairHead);
        m.Hold(StairX1, Hall - Deep, InZ0 - 0.3f, InX + 0.3f, Hall, InZ1 + 0.3f);
        m.Begin(KitPart.Floor, CityLooks.Dulled);
        m.Box(CityLooks.Dulled, StairX0 - 0.1f, Hall - Deep, StairFoot + 0.1f, StairX1, Hall - 0.01f, InZ1);
        m.Box(CityLooks.Dulled, StairX0 - 0.1f, Hall - Deep, InZ0, StairX1, Hall - 0.01f, StairHead);
        m.Slabs(StairX1, InZ0, InX, InZ1, Hall, 1.1f, 0f, CityLooks.Dulled);
        if (!m.fine) return;
        m.Begin(KitPart.Beam, CityLooks.OldLog);
        for (int k = 0; k < 5; k++)
        {
            float z = InZ0 + 0.7f + k * 1.55f;
            m.Box(CityLooks.OldLog, StairX1, Hall - Deep - 0.22f, z - 0.11f, InX, Hall - Deep, z + 0.11f);
        }
    }

    static PlaceOpening Slit(float at) => new PlaceOpening(at, 0.35f, PlaceMason.Course * 2f, PlaceMason.Course * 4f);
}
