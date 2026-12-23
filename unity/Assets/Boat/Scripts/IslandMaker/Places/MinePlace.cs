using System;
using UnityEngine;

// The old mine (#1557): a cut run into its slope, a timbered front of dry stone and boards across it, and behind the front a short level of timber sets to a stall where the roof has come down; the level is roofed with turf laid at the hill's own height, so no hole is made in the ground (that is #210's). The cut is one cell of the isle's drawn ground wide (Cell, 4 m) and its place is set to that grid, so the drawn ground lies flat under the level and is whole again past the turf. By the mouth a spoil heap and a barrow. The ground handed in is the natural one, measured from the level's floor.
public static class MinePlace
{
    public const float Cell = 4f, Mouth = -5f, End = 6.4f, CutTo = 7.4f, TurfTo = 11.2f, Side = 6.2f, Roof = 2.35f, CoverLeast = 3.2f, CoverThick = 0.75f, LevelHalf = 1.15f, StallHalf = 1.75f, StallFrom = 2.7f, FallFrom = 5.4f;

    public static void Lay(PlaceMason m, Func<Vector2, float> ground)
    {
        m.stones = new[] { (CityLooks.Rubble, 0.5f), (CityLooks.Spattered, 0.3f), (CityLooks.Dulled, 0.2f) };
        if (m.fine)
        {
            m.place.pads.Add(new PlacePad(new Vector2(0f, (CutTo - 20f) * 0.5f), new Vector2(Cell * 0.5f + 0.4f, (CutTo + 20f) * 0.5f), Cell - 0.8f, true));
            m.place.trodden.Add(new Vector2(0f, Mouth - 1.5f));
            m.place.trodden.Add(new Vector2(0f, Mouth - 5f));
        }
        float Cover(float z) => Mathf.Max(CoverLeast, ground(new Vector2(0f, z)) + 0.05f);
        FrontWall(m, ground, Cover);
        Level(m);
        Turf(m, ground, Cover);
        Outside(m, ground);
        m.Threshold(-0.55f, Mouth - 0.5f, 0.55f, Mouth + 0.5f, 0f, 2f);
        m.Room("the level", -0.55f, Mouth + 0.5f, 0.55f, 3.2f, 0f, Roof + 0.1f);
        m.Room("the stall", -1.2f, 3.2f, 1.2f, 4.6f, 0f, Roof + 0.1f);
        if (!m.fine) return;
        var place = m.place;
        place.door = m.In(0f, 0f, Mouth - 0.5f);
        place.insideEye = m.In(0f, 1.6f, Mouth + 0.8f);
        place.insideAt = m.In(0f, 1.1f, End);
        place.beyondEye = m.In(3f, 3.4f, -16f);
        place.beyondAt = m.In(2.6f, 1.2f, -5f);
        var r = m.r;
        r.Block(SolidShape.Box, CityLooks.Stone, m.In(-4f, 0f, Mouth - 0.4f), m.In(4f, Cover(Mouth), Mouth + 0.4f));
        r.Block(SolidShape.Box, CityLooks.OldLog, m.In(-1f, 0f, Mouth - 0.6f), m.In(1f, 2.1f, Mouth - 0.4f));
        r.Block(SolidShape.Box, CityLooks.Turf, m.In(-Side, 1f, Mouth), m.In(Side, CoverLeast, 0f));
        r.Block(SolidShape.Cone, CityLooks.Rubble, m.In(4f, ground(new Vector2(8f, -9f)) - 0.4f, -13f), m.In(12f, ground(new Vector2(8f, -9f)) + 2.2f, -5f));
    }

    static void FrontWall(PlaceMason m, Func<Vector2, float> ground, Func<float, float> cover)
    {
        const float Wide = 6.6f;
        float crown = cover(Mouth);
        float Top(float s)
        {
            float x = Mathf.Abs(s - Wide), wing = Mathf.Clamp01((x - Cell * 0.5f) / (Side - Cell * 0.5f));
            return Mathf.Lerp(crown + 0.25f, ground(new Vector2(s > Wide ? Side : -Side, Mouth)) + 0.3f, wing);
        }
        m.Wall(new Vector2(-Wide, Mouth), new Vector2(Wide, Mouth), 0.8f, 0f, Top, true, new PlaceOpening(Wide, 2f, PlaceMason.Course * 5f));
        m.Begin(KitPart.Post, CityLooks.OldLog);
        foreach (float x in new[] { -1.02f, 1.02f })
        {
            m.Shape(m.fine ? SolidShape.Round : SolidShape.Box, CityLooks.OldLog, new Vector3(x, 1.05f, Mouth - 0.5f), new Vector3(0.28f, 2.3f, 0.28f), Quaternion.identity);
            m.Hold(x - 0.14f, 0f, Mouth - 0.64f, x + 0.14f, 2.2f, Mouth - 0.36f);
        }
        m.Beam(CityLooks.OldLog, new Vector3(-1.6f, 2.26f, Mouth - 0.5f), new Vector3(1.6f, 2.32f, Mouth - 0.5f), 0.32f);
        if (!m.fine) return;
        m.Beam(CityLooks.OldLog, new Vector3(-1.02f, 1.5f, Mouth - 0.62f), new Vector3(-1.55f, 2.2f, Mouth - 0.62f), 0.14f);
        m.Beam(CityLooks.OldLog, new Vector3(1.02f, 1.5f, Mouth - 0.62f), new Vector3(1.55f, 2.2f, Mouth - 0.62f), 0.14f);
        for (int k = 0; k < 3; k++) m.Box(CityLooks.OldPlank, -1.5f, 2.46f + k * 0.24f, Mouth - 0.52f, 1.5f, 2.67f + k * 0.24f, Mouth - 0.45f);
    }

    static void Level(PlaceMason m)
    {
        void Lining(float half, float z0, float z1)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                float a = side * half, b = side * (half + 0.08f), c = side * (half + 0.45f);
                m.Hold(Mathf.Min(a, c), -0.3f, z0, Mathf.Max(a, c), Roof + 0.1f, z1);
                int boards = m.fine ? 6 : 1;
                for (int k = 0; k < boards; k++)
                    m.Box(CityLooks.OldPlank, Mathf.Min(a, b), Roof * k / boards, z0, Mathf.Max(a, b), Roof * (k + 1f) / boards - (m.fine ? 0.03f : 0f), z1);
            }
        }
        m.Begin(KitPart.Panel, CityLooks.OldPlank);
        Lining(LevelHalf, Mouth + 0.4f, StallFrom);
        Lining(StallHalf, StallFrom, End);
        foreach (float side in new[] { -1f, 1f })
        {
            float a = side * LevelHalf, b = side * (StallHalf + 0.45f);
            m.Solid(CityLooks.OldPlank, Mathf.Min(a, b), 0f, StallFrom - 0.08f, Mathf.Max(a, b), Roof, StallFrom);
        }
        m.Box(CityLooks.OldPlank, -StallHalf - 0.1f, Roof, Mouth - 0.3f, StallHalf + 0.1f, Roof + 0.08f, End);
        int sets = m.fine ? 6 : 2;
        for (int k = 0; k < sets; k++)
        {
            float z = Mathf.Lerp(Mouth + 0.9f, StallFrom - 0.3f, k / (sets - 1f));
            Set(m, z, LevelHalf - 0.12f, 0f);
        }
        Set(m, 3.9f, StallHalf - 0.12f, 0f);
        Set(m, 5.1f, StallHalf - 0.12f, 0.35f);
        m.Box(CityLooks.EarthFloor, -StallHalf - 0.1f, -0.3f, Mouth - 1.2f, StallHalf + 0.1f, 0.03f, End);
        m.Begin(KitPart.Footing);
        int fallen = m.fine ? 46 : 3;
        for (int k = 0; k < fallen; k++)
        {
            float u = m.Unit(), size = m.fine ? Mathf.Lerp(0.3f, 0.75f, m.Unit()) : 1.3f, z = FallFrom + 0.3f + m.Unit() * 1f;
            float high = Mathf.Clamp01((z - FallFrom) / 0.9f) * Roof;
            string look = k % 3 == 0 ? CityLooks.EarthFloor : k % 3 == 1 ? CityLooks.Rubble : CityLooks.Stone;
            m.Shape(SolidShape.Box, look, new Vector3((u - 0.5f) * 2f * (StallHalf - 0.2f), high * m.Unit() + size * 0.25f, z), new Vector3(size, size * 0.8f, size * 0.9f), Quaternion.Euler(m.Unit() * 40f, m.Unit() * 180f, 0f));
        }
        m.Box(CityLooks.EarthFloor, -StallHalf, 0f, End - 0.15f, StallHalf, Roof, End);
        m.Hold(-StallHalf, -0.3f, FallFrom, StallHalf, Roof + 0.1f, End + 0.3f);
        if (!m.fine) return;
        m.Beam(CityLooks.OldLog, new Vector3(-1.4f, 2.1f, 5.3f), new Vector3(0.9f, 0.5f, 5.35f), 0.2f);
        m.Begin(KitPart.Plank, CityLooks.OldPlank);
        for (int k = 0; k < 9; k++) m.Box(CityLooks.OldPlank, -0.32f, 0f, Mouth - 1.4f + k * 1.05f, 0.32f, 0.06f, Mouth - 0.45f + k * 1.05f);
    }

    static void Set(PlaceMason m, float z, float half, float sag)
    {
        m.Begin(KitPart.Post, CityLooks.OldLog);
        foreach (float side in new[] { -1f, 1f }) m.Shape(m.fine ? SolidShape.Round : SolidShape.Box, CityLooks.OldLog, new Vector3(side * half, 1.05f, z), new Vector3(0.2f, 2.1f, 0.2f), Quaternion.identity);
        m.Beam(CityLooks.OldLog, new Vector3(-half - 0.15f, 2.23f, z), new Vector3(half + 0.15f, 2.23f - sag * 0.3f, z), 0.22f);
    }

    static void Turf(PlaceMason m, Func<Vector2, float> ground, Func<float, float> cover)
    {
        m.Begin(KitPart.FlatRoof, CityLooks.Turf);
        int bays = m.fine ? 7 : 3;
        const float Half = Cell * 0.5f + 0.1f;
        for (int k = 0; k < bays; k++)
        {
            float z0 = Mathf.Lerp(Mouth + 0.2f, TurfTo, (float)k / bays), z1 = Mathf.Lerp(Mouth + 0.2f, TurfTo, (k + 1f) / bays);
            float a = cover(z0), b = cover(z1);
            m.Slab(CityLooks.Turf, new Vector3(-Half, a, z0), new Vector3(Half, a, z0), new Vector3(Half, b, z1), new Vector3(-Half, b, z1), CoverThick);
            foreach (float side in new[] { -1f, 1f })
            {
                float n0 = ground(new Vector2(side * Side, z0)) - 0.12f, n1 = ground(new Vector2(side * Side, z1)) - 0.12f;
                m.Slab(CityLooks.Turf, new Vector3(side * Half, a, z0), new Vector3(side * Side, n0, z0), new Vector3(side * Side, n1, z1), new Vector3(side * Half, b, z1), 0.6f);
            }
        }
    }

    static void Outside(PlaceMason m, Func<Vector2, float> ground)
    {
        float heap = ground(new Vector2(8f, -9f));
        m.Begin(KitPart.Footing, CityLooks.Rubble);
        m.Shape(m.fine ? SolidShape.Cone : SolidShape.Pyramid, CityLooks.Rubble, new Vector3(7.8f, heap + 0.9f, -8.6f), new Vector3(8f, 2.7f, 7.2f), Quaternion.Euler(0f, 14f, 0f));
        m.Shape(m.fine ? SolidShape.Cone : SolidShape.Pyramid, CityLooks.Dulled, new Vector3(8.6f, heap + 0.4f, -11.2f), new Vector3(5.6f, 1.9f, 5f), Quaternion.Euler(0f, 40f, 0f));
        m.Hold(5.8f, heap - 0.8f, -10.4f, 9.8f, heap + 0.9f, -6.8f);
        m.Hold(6.9f, heap, -9.5f, 8.7f, heap + 1.7f, -7.7f);
        if (!m.fine) return;
        for (int k = 0; k < 18; k++)
        {
            float a = m.Unit() * 2f * Mathf.PI, out1 = 3.7f + m.Unit() * 1.3f, s = Mathf.Lerp(0.2f, 0.55f, m.Unit());
            var p = new Vector2(7.8f + Mathf.Cos(a) * out1, -9.1f + Mathf.Sin(a) * out1);
            m.Shape(SolidShape.Box, k % 2 == 0 ? CityLooks.Stone : CityLooks.Rubble, new Vector3(p.x, m.place.Ground(p, ground(p)) + s * 0.2f, p.y), new Vector3(s, s * 0.7f, s * 0.9f), Quaternion.Euler(m.Unit() * 30f, m.Unit() * 180f, 0f));
        }
        Barrow(m, new Vector2(3.4f, -9.4f), m.place.Ground(new Vector2(3.4f, -9.4f), ground(new Vector2(3.4f, -9.4f))));
    }

    static void Barrow(PlaceMason m, Vector2 at, float foot)
    {
        m.Begin(KitPart.Tub, CityLooks.OldPlank);
        var turn = Quaternion.Euler(0f, 62f, 0f);
        void Part(SolidShape shape, string look, Vector3 mid, Vector3 size, Quaternion own) => m.Shape(shape, look, new Vector3(at.x, foot, at.y) + turn * mid, size, turn * own);
        Part(SolidShape.Box, CityLooks.OldPlank, new Vector3(0f, 0.42f, 0f), new Vector3(0.6f, 0.05f, 0.85f), Quaternion.identity);
        Part(SolidShape.Box, CityLooks.OldPlank, new Vector3(-0.34f, 0.58f, 0f), new Vector3(0.05f, 0.36f, 0.95f), Quaternion.Euler(0f, 0f, 14f));
        Part(SolidShape.Box, CityLooks.OldPlank, new Vector3(0.34f, 0.58f, 0f), new Vector3(0.05f, 0.36f, 0.95f), Quaternion.Euler(0f, 0f, -14f));
        Part(SolidShape.Box, CityLooks.OldPlank, new Vector3(0f, 0.58f, 0.46f), new Vector3(0.68f, 0.36f, 0.05f), Quaternion.Euler(14f, 0f, 0f));
        foreach (float side in new[] { -0.27f, 0.27f })
        {
            Part(SolidShape.Box, CityLooks.OldLog, new Vector3(side, 0.4f, -0.15f), new Vector3(0.06f, 0.06f, 2f), Quaternion.Euler(-6f, 0f, 0f));
            Part(SolidShape.Box, CityLooks.OldLog, new Vector3(side, 0.2f, -0.45f), new Vector3(0.06f, 0.42f, 0.06f), Quaternion.identity);
        }
        Part(SolidShape.Smooth, CityLooks.OldLog, new Vector3(0f, 0.22f, 0.8f), new Vector3(0.44f, 0.08f, 0.44f), Quaternion.Euler(0f, 0f, 90f));
        m.Hold(new Vector3(at.x, foot + 0.4f, at.y), new Vector3(0.75f, 0.8f, 1.3f), turn);
    }
}
