using UnityEngine;

// The castle's map room (#1824): green cloth and dark panels, a low ceiling of coffers, charts in flat drawers and rolled in racks, small ships of all that ever came, and in the middle, under its own lamps, the whole town on a table (CastleHouseFound). Its middle window looks east over the real one.
public static class CastleRoomMaps
{
    public const float U = 13.35f, V = 10.8f, H = 4.35f;
    public static readonly Vector3 Middle = new(5.9f, 0f, 6.1f);

    public static void Lay(CastleFit f)
    {
        f.gaps.Add(new CastleGap(0, 6.4f, 1.7f, 3.1f));
        f.gaps.Add(new CastleGap(3, 9.5f, 1.6f, 3.1f));
        f.Window(2.05f, 4.55f, 2.35f, 4.25f, 1.05f, 3.95f, f.Clear);
        f.Window(7.65f, 10.15f, 7.95f, 9.85f, 1.05f, 3.95f, f.Clear);
        f.Lined(H, CastleStuff.Plaster, new Color32(176, 160, 132, 255));
        f.Finish(1.35f, H, CastleStuff.Plaster, new Color32(166, 152, 126, 255), 0, 2, 3);
        for (int w = 0; w < 4; w++)
        {
            f.Panels(w, 1.35f, CastleFit.Walnut, 2, 0.6f);
            f.Banded(w, 1.45f, H - 0.24f, new Color32(48, 78, 62, 255), 2.4f);
        }
        f.Coffers(H, 6, 5, CastleFit.Walnut, new Color32(120, 88, 58, 255), CastleFit.Gold);
        f.Doorway(0, 6.4f, 1.7f, 3.1f, CastleFit.Walnut);
        f.Doorway(3, 9.5f, 1.6f, 3.1f, CastleFit.Walnut);
        f.Carpet(5.9f, 6.1f, 7.2f, 5f, CastleFit.Blue, CastleFit.Crimson);
        Under(f);
        Walls(f);
        Corners(f);
        foreach (float x in new[] { 4.4f, 7.4f }) f.Lantern(x, 2.35f, 6.1f, H - 0.1f);
        f.Is(6.1f, 7.85f, 180f, CastleRole.Child, "hands on the hips, standing", 9f, 21.5f);
        f.Is(9.15f, 6.2f, -90f, CastleRole.Noble, "whittling, on a seat", 9f, 22.8f);
        f.Is(12.2f, 3.3f, 90f, CastleRole.Man, "chin in hand, on a seat", 9f, 22.6f);
    }

    static void Under(CastleFit f)
    {
        f.Wood(CastleFit.Walnut);
        f.m.Cube(Middle.x, 0.76f, Middle.z, 4.9f, 0.08f, 2.3f);
        f.m.Cube(Middle.x, 0.6f, Middle.z, 4.6f, 0.16f, 2f);
        foreach (float x in new[] { -2.1f, 0f, 2.1f })
            foreach (float z in new[] { -0.85f, 0.85f })
            {
                f.m.Drum(Middle.x + x, Middle.z + z, 0.06f, 0.11f, 0f, 0.2f, 8, 0f, false);
                f.m.Drum(Middle.x + x, Middle.z + z, 0.11f, 0.05f, 0.2f, 0.6f, 8, 0f, false);
            }
        foreach (float x in new[] { 4.3f, 7.5f }) f.Stool(x, 4.4f, 0.46f, CastleFit.Walnut);
        f.Chair(9.2f, 6.2f, -90f, 1.3f, CastleFit.Green);
        f.Stool(4.6f, 7.9f, 0.46f, CastleFit.Walnut);
    }

    static void Walls(CastleFit f)
    {
        f.Before(2, _ =>
        {
            f.In(6.6f, 0f, 0.06f, 0f, () => f.Woven(0f, 1.6f, 0.12f, CastlePictures.Isle, CastlePictures.Dyed));
            f.In(6.6f, 0f, 0.05f, 0f, () => Drawers(f, 3.4f));
            f.In(2.1f, 0f, 0.03f, 0f, () => Rolls(f));
            f.In(11.2f, 0f, 0.03f, 0f, () => Ships(f, 2.8f, 5));
        });
        f.Before(0, _ =>
        {
            f.In(2.6f, 0f, 0.03f, 0f, () => Ships(f, 3.6f, 1));
            f.In(10.2f, 0f, 0.05f, 0f, () =>
            {
                Drawers(f, 2.4f);
                f.Woven(0f, 1.75f, 0.1f, CastlePictures.Ship, CastlePictures.Dyed, true, CastleStuff.Cloth, 0.12f);
            });
        });
        f.Before(3, _ =>
        {
            f.In(8f, 0f, 0.06f, 0f, () => f.Woven(0f, 1.65f, 0.13f, CastlePictures.Ship, CastlePictures.Dyed));
            f.In(8f, 0f, 0.05f, 0f, () => Drawers(f, 3f));
            f.Sconce(5.4f, 2f);
            f.Sconce(10.6f, 2f);
        });
        f.Before(1, _ =>
        {
            f.Sconce(6.1f, 2.1f);
            f.Sconce(1f, 2.1f);
        });
    }

    static void Drawers(CastleFit f, float wide)
    {
        f.Wood(CastleFit.Oak);
        f.m.Box(-wide * 0.5f, wide * 0.5f, 0.1f, 0.94f, 0.04f, 0.78f);
        f.m.Box(-wide * 0.5f - 0.05f, wide * 0.5f + 0.05f, 0.94f, 1f, 0f, 0.84f);
        f.Soft(() =>
        {
            for (int k = 0; k < 6; k++)
                foreach (float s in new[] { -1f, 1f })
                {
                    float a = s < 0f ? -wide * 0.5f + 0.05f : 0.03f, y = 0.14f + 0.132f * k;
                    f.Wood(CastleFit.Shade(CastleFit.Oak, 1.18f));
                    f.m.Box(a, a + wide * 0.5f - 0.08f, y, y + 0.108f, 0.78f, 0.8f, CastleMason.Side.Back);
                    f.Use(CastleStuff.Gilt, CastleFit.Gold);
                    foreach (float t in new[] { 0.25f, 0.75f }) f.m.Box(a + (wide * 0.5f - 0.08f) * t - 0.04f, a + (wide * 0.5f - 0.08f) * t + 0.04f, y + 0.045f, y + 0.062f, 0.8f, 0.82f, CastleMason.Side.Back);
                }
        });
        f.In(-wide * 0.22f, 1.002f, 0.42f, 8f, () => CastleRoomBooks.Map(f, 0.8f));
        f.Turned(wide * 0.2f, 1.002f, 0.4f, CastleStuff.Gilt, CastleFit.Gold, 10, (0.1f, 0f), (0.1f, 0.03f), (0.02f, 0.035f), (0.015f, 0.16f));
        f.Candle(wide * 0.38f, 1.002f, 0.3f, 0.22f);
    }

    static void Rolls(CastleFit f)
    {
        f.Shelves(3f, 0.1f, 2.6f, 0.5f, 5, (y, room, r) =>
        {
            for (int k = 0; k < 17; k++)
            {
                if (f.Dice(k, r + 90) < 0.12f) continue;
                float u = -1.38f + k * 0.17f, h = y + 0.075f + 0.14f * (k % 2);
                f.Use(CastleStuff.Cloth, CastleFit.Shade(new Color32(214, 194, 148, 255), 0.75f + 0.35f * f.Dice(k, r + 80)));
                f.m.Loft(new[] { CastleFit.P(u, h, 0.06f), CastleFit.P(u, h, 0.5f + 0.08f * f.Dice(k, r + 70)) }, new[] { Vector2.one * 0.066f, Vector2.one * 0.066f }, 7);
                f.Use(CastleStuff.Iron, new Color32(70, 52, 38, 255));
                f.m.Loft(new[] { CastleFit.P(u, h, 0.3f), CastleFit.P(u, h, 0.505f + 0.08f * f.Dice(k, r + 70)) }, new[] { Vector2.one * 0.024f, Vector2.one * 0.024f }, 5);
            }
        });
    }

    static void Ships(CastleFit f, float wide, int seed)
    {
        f.Wood(CastleFit.Walnut);
        f.m.Box(-wide * 0.5f, wide * 0.5f, 0f, 0.95f, 0f, 0.5f, CastleMason.Side.Under | CastleMason.Side.Back);
        f.m.Box(-wide * 0.5f - 0.04f, wide * 0.5f + 0.04f, 0.95f, 1.02f, 0f, 0.56f, CastleMason.Side.Back);
        f.Soft(() =>
        {
            f.m.Box(-wide * 0.5f, wide * 0.5f, 1.9f, 1.95f, 0f, 0.4f, CastleMason.Side.Back);
            f.m.Box(-wide * 0.5f, wide * 0.5f, 2.72f, 2.77f, 0f, 0.36f, CastleMason.Side.Back);
        });
        int many = Mathf.RoundToInt(wide / 0.72f);
        for (int r = 0; r < 3; r++)
            for (int k = 0; k < many; k++)
            {
                if (r == 2 && k % 2 == 1) continue;
                f.In(-wide * 0.5f + (k + 0.5f) * wide / many, r == 0 ? 1.02f : r == 1 ? 1.95f : 2.77f, 0.24f, 90f, () => Ship(f, 0.62f, k + r * 3 + seed));
            }
    }

    static void Ship(CastleFit f, float size, int kind) => f.Soft(() =>
    {
        f.Wood(kind % 3 == 0 ? CastleFit.PaleOak : CastleFit.Oak);
        Vector3 At(float y, float z) => CastleFit.P(0f, y, z) * size;
        f.m.Loft(new[] { At(0.17f, -0.46f), At(0.14f, -0.24f), At(0.13f, 0.06f), At(0.16f, 0.34f), At(0.24f, 0.5f) }, new[] { new Vector2(0.09f, 0.08f) * size, new Vector2(0.14f, 0.11f) * size, new Vector2(0.14f, 0.11f) * size, new Vector2(0.08f, 0.08f) * size, new Vector2(0.01f, 0.02f) * size }, 8);
        f.m.Box(-0.09f * size, 0.09f * size, 0.22f * size, 0.36f * size, -0.46f * size, -0.26f * size);
        foreach (float s in new[] { -0.2f, 0.2f }) f.m.Box(-0.06f * size, 0.06f * size, 0f, 0.05f * size, (s - 0.03f) * size, (s + 0.03f) * size);
        foreach (float z in kind % 2 == 0 ? new[] { 0.02f } : new[] { -0.2f, 0.16f })
        {
            f.Use(CastleStuff.Timber, CastleFit.Walnut);
            f.m.Beam(At(0.2f, z), At(1f, z), 0.022f * size, 0.022f * size);
            f.Use(CastleStuff.Cloth, kind % 4 == 1 ? new Color32(190, 74, 54, 255) : CastleFit.Linen);
            float w = kind % 2 == 0 ? 0.3f : 0.2f;
            f.m.Quad(P2(-w, 0.4f, z + 0.12f), P2(w, 0.4f, z + 0.12f), P2(w * 0.9f, 0.9f, z + 0.03f), P2(-w * 0.9f, 0.9f, z + 0.03f));
            f.m.Quad(P2(-w * 0.9f, 0.9f, z + 0.02f), P2(w * 0.9f, 0.9f, z + 0.02f), P2(w, 0.4f, z + 0.11f), P2(-w, 0.4f, z + 0.11f));
        }
        Vector3 P2(float x, float y, float z) => CastleFit.P(x, y, z) * size;
    });

    static void Corners(CastleFit f)
    {
        f.Globe(11.2f, 6.1f, 0.44f);
        f.In(13.2f, 0f, 3.3f, -90f, () =>
        {
            f.Table(0f, 0f, 1.4f, 0.75f, 0.78f, CastleFit.Walnut);
            f.In(-0.1f, 0.785f, 0f, 180f, () => CastleRoomBooks.Map(f, 0.85f));
            f.Candle(0.55f, 0.785f, 0.1f, 0.22f);
        });
        f.Chair(12.25f, 3.3f, 90f, 1.2f, CastleFit.Blue);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Gilt, CastleFit.Gold);
            Vector3 heart = CastleFit.P(1.5f, 1.35f, 1.7f);
            f.m.Drum(heart.x, heart.z, 0.26f, 0.05f, 0f, 0.72f, 8, 0f, false);
            for (int ring = 0; ring < 3; ring++)
                for (int k = 0; k < 20; k++)
                {
                    Quaternion by = Quaternion.Euler(ring * 62f, ring * 48f, 0f);
                    Vector3 On(int i) => heart + by * new Vector3(Mathf.Cos(i * 0.31416f), Mathf.Sin(i * 0.31416f), 0f) * (0.6f - ring * 0.07f);
                    f.m.Beam(On(k), On(k + 1), 0.045f, 0.012f, CastleMason.Side.Ends);
                }
            f.m.Drum(heart.x, heart.z, 0.09f, 0.09f, heart.y - 0.09f, heart.y + 0.09f, 9, 0f, true, true);
        });
        f.Drapes(1, 3.3f, 2.5f, 3.98f, CastleFit.Crimson, 0.5f, 0.17f);
        f.Drapes(1, 8.9f, 2.5f, 3.98f, CastleFit.Crimson, 0.5f, 0.17f);
    }
}
