using UnityEngine;

// The castle's chapel (#1824): two rows of thin piers carrying ribs under a blue vault with stars, three windows of coloured glass behind the altar, and the colours they throw over a floor of dark and pale tiles as the sun comes round. The throw is laid for the afternoon, from each pane by itself, and is only there by day.
public static class CastleRoomChapel
{
    public const float U = 13.35f, V = 15.9f, H = 7.5f;
    static readonly Vector3 Sun = new Vector3(0.52f, 0.56f, 0.64f).normalized;
    static readonly float[] Middles = { 3.3f, 8.9f, 14.5f };
    static readonly Color32[] Glass = { new(196, 52, 44, 255), new(52, 96, 190, 255), new(226, 172, 62, 255), new(64, 148, 92, 255), new(216, 206, 178, 255), new(134, 70, 150, 255) };

    static Color32 Pane(int window, int i, int j)
    {
        float x = i - 3.5f, y = j - 7.5f, r = Mathf.Sqrt(x * x + y * y * 0.62f);
        if (i is 0 or 7 || j is 0 or 14) return Glass[(i + j) % 2 == 0 ? 1 : 0];
        if (window == 1) return Mathf.Abs(x) < 1f && j < 11 ? j > 8 ? Glass[4] : j % 3 == 0 ? Glass[2] : Glass[0] : r < 3.4f ? Glass[2] : Glass[(i * 3 + j) % 5 == 0 ? 3 : 1];
        bool boat = window == 0;
        if (boat && j is 3 or 4 && Mathf.Abs(x) < 2.6f) return Glass[0];
        if (boat && j is > 4 and < 11 && x < (11 - j) * 0.5f && x > -0.9f) return Glass[4];
        if (!boat && j is > 5 and < 12 && r < 3.1f) return Glass[3];
        if (!boat && j < 6 && Mathf.Abs(x) < 1f) return Glass[2];
        return j < 4 ? Glass[(i + j) % 2 == 0 ? 3 : 1] : Glass[(i * 5 + j * 3) % 7 == 0 ? 5 : 1];
    }

    public static void Lay(CastleFit f)
    {
        f.gaps.Add(new CastleGap(0, 6.4f, 1.7f, 3.1f));
        f.gaps.Add(new CastleGap(3, 9.5f, 1.6f, 3.1f));
        for (int k = 0; k < 3; k++)
        {
            int which = k;
            f.Window(Middles[k] - 1.2f, Middles[k] + 1.2f, Middles[k] - 0.95f, Middles[k] + 0.95f, 1.05f, 5.3f, (i, j) => Pane(which, i, j), 8, false);
            Thrown(f, which);
        }
        f.Lined(H, CastleStuff.Ashlar, CastleFit.PaleStone);
        f.Finish(0f, H, CastleStuff.Ashlar, CastleFit.PaleStone, 0, 2, 3);
        Vault(f);
        Tiles(f);
        f.Doorway(0, 6.4f, 1.7f, 3.1f, CastleFit.Walnut);
        f.Doorway(3, 9.5f, 1.6f, 3.1f, CastleFit.Walnut);
        Altar(f);
        Seats(f);
        f.Is(3.2f, 7f, 90f, CastleRole.Old, "hands in the lap, on a seat", 7f, 22.8f);
        f.Is(5.7f, 10.7f, 90f, CastleRole.Woman, "hands in the lap, on a seat", 8f, 22.6f);
        f.Is(11f, 6.4f, 60f, CastleRole.Woman, "sweeping", 9f, 17f);
    }

    static void Thrown(CastleFit f, int window) => f.Soft(() =>
    {
        const int across = 8, up = 17;
        const float sill = 1.05f, head = 5.3f, wide = 1.9f;
        for (int j = 0; j < up; j++)
            for (int i = 0; i < across; i++)
            {
                Vector3 On(float a, float b)
                {
                    float y = Mathf.Lerp(sill, head, b / up), z = Middles[window] - wide * 0.5f + wide * a / across, x = U + 0.92f;
                    return CastleFit.P(x - Sun.x / Sun.y * y, 0.03f, z - Sun.z / Sun.y * y);
                }
                Vector3 mid = On(i + 0.5f, j + 0.5f);
                if (mid.x > U - 0.05f || mid.z < 0.15f || mid.x < 0.2f) continue;
                f.m.Use(CastleStuff.Flags, (Color32)Color.Lerp(Pane(window, i, j * 15 / up), new Color32(206, 194, 168, 255), 0.42f), CastleSeen.Day);
                f.Toward(Vector3.up, On(i, j), On(i + 1f, j), On(i + 1f, j + 1f), On(i, j + 1f));
            }
    });

    static void Vault(CastleFit f)
    {
        var pale = new Color32(224, 214, 194, 255);
        float[] rows = { 0f, 5.6f, 12.2f, V }, bays = { 0f, 4.4f, 8.9f, U };
        foreach (float z in new[] { 5.6f, 12.2f })
            foreach (float x in new[] { 4.4f, 8.9f })
            {
                f.Use(CastleStuff.Ashlar, pale);
                f.m.Drum(x, z, 0.4f, 0.4f, 0f, 0.3f, 8, 22.5f);
                f.m.Drum(x, z, 0.23f, 0.21f, 0.3f, 4.2f, 10, 0f, false);
                f.m.Drum(x, z, 0.22f, 0.42f, 4.2f, 4.55f, 10);
            }
        f.Soft(() =>
        {
            for (int a = 0; a < 3; a++)
                for (int b = 0; b < 3; b++) Bay(f, bays[a], bays[a + 1], rows[b], rows[b + 1], pale);
        });
    }

    static void Bay(CastleFit f, float x0, float x1, float z0, float z1, Color32 pale)
    {
        const int cuts = 6;
        const float spring = 4.5f, rise = 2.8f;
        float High(float s, float t)
        {
            float u = Mathf.Abs(s * 2f - 1f), v = Mathf.Abs(t * 2f - 1f);
            return spring + rise * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Min(u, v) * Mathf.Min(u, v) * 0.9f)) * 1f - (u > 0.999f && v > 0.999f ? rise * 0.3f : 0f);
        }
        Vector3 At(int i, int j) => CastleFit.P(Mathf.Lerp(x0, x1, i / (float)cuts), High(i / (float)cuts, j / (float)cuts), Mathf.Lerp(z0, z1, j / (float)cuts));
        for (int i = 0; i < cuts; i++)
            for (int j = 0; j < cuts; j++)
            {
                f.Use(CastleStuff.Plaster, new Color32(52, 78, 132, 255));
                f.Toward(Vector3.down, At(i, j), At(i + 1, j), At(i + 1, j + 1));
                f.Toward(Vector3.down, At(i, j), At(i + 1, j + 1), At(i, j + 1));
                if (f.Dice(i * 7 + j, (int)(x0 * 3f + z0)) < 0.35f) continue;
                Vector3 c = (At(i, j) + At(i + 1, j + 1)) * 0.5f - Vector3.up * 0.07f;
                f.Use(CastleStuff.Gilt, CastleFit.Gold);
                f.Toward(Vector3.down, c + CastleFit.P(-0.06f, 0f, 0f), c + CastleFit.P(0f, 0f, 0.06f), c + CastleFit.P(0.06f, 0f, 0f), c + CastleFit.P(0f, 0f, -0.06f));
            }
        f.Use(CastleStuff.Ashlar, pale);
        for (int k = 0; k < cuts; k++)
        {
            Vector3 low = Vector3.up * 0.06f;
            f.m.Beam(At(k, k) - low, At(k + 1, k + 1) - low, 0.14f, 0.18f, CastleMason.Side.Ends);
            f.m.Beam(At(k, cuts - k) - low, At(k + 1, cuts - k - 1) - low, 0.14f, 0.18f, CastleMason.Side.Ends);
            if (x0 > 0.1f) f.m.Beam(At(0, k) - low, At(0, k + 1) - low, 0.24f, 0.24f, CastleMason.Side.Ends);
            if (z0 > 0.1f) f.m.Beam(At(k, 0) - low, At(k + 1, 0) - low, 0.24f, 0.24f, CastleMason.Side.Ends);
        }
        f.Use(CastleStuff.Gilt, CastleFit.Gold);
        Vector3 boss = At(cuts / 2, cuts / 2);
        f.m.Drum(boss.x, boss.z, 0.1f, 0.24f, boss.y - 0.22f, boss.y - 0.04f, 8, 0f, false, true);
    }

    static void Tiles(CastleFit f) => f.Soft(() =>
    {
        f.Use(CastleStuff.Flags, new Color32(206, 194, 168, 255));
        f.Toward(Vector3.up, CastleFit.P(0f, 0.01f, 0f), CastleFit.P(U, 0.01f, 0f), CastleFit.P(U, 0.01f, V), CastleFit.P(0f, 0.01f, V));
        const float size = 0.62f;
        for (float x = 0f; x < U - 0.1f; x += size)
            for (float z = 0f; z < V - 0.1f; z += size)
            {
                if ((Mathf.RoundToInt(x / size) + Mathf.RoundToInt(z / size)) % 2 == 0) continue;
                f.Use(CastleStuff.Plaster, CastleFit.Shade(new Color32(92, 76, 66, 255), 0.85f + 0.3f * f.Dice((int)(x * 3f), (int)(z * 3f))));
                f.Toward(Vector3.up, CastleFit.P(x, 0.02f, z), CastleFit.P(Mathf.Min(U, x + size), 0.02f, z), CastleFit.P(Mathf.Min(U, x + size), 0.02f, Mathf.Min(V, z + size)), CastleFit.P(x, 0.02f, Mathf.Min(V, z + size)));
            }
    });

    static void Altar(CastleFit f)
    {
        var m = f.m;
        f.Use(CastleStuff.Ashlar, new Color32(226, 218, 200, 255));
        m.Box(10.3f, U, 0f, 0.16f, 6.3f, 11.5f, CastleMason.Side.Under | CastleMason.Side.Right);
        m.Box(11.1f, U, 0.16f, 0.32f, 6.8f, 11f, CastleMason.Side.Under | CastleMason.Side.Right);
        m.Box(12f, 13f, 0.32f, 1.25f, 7.5f, 10.3f, CastleMason.Side.Under);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Cloth, CastleFit.Linen);
            m.Box(11.93f, 13.05f, 1.25f, 1.275f, 7.4f, 10.4f, CastleMason.Side.Under);
            f.In(11.99f, 0f, 8.9f, -90f, () =>
            {
                f.Folds(-1.4f, 1.4f, 0.34f, 1.26f, CastleFit.Crimson, 0.01f, 0.3f, 0.01f);
                f.Folds(-1.48f, 1.48f, 1.04f, 1.27f, CastleFit.Linen, 0.01f, 0.2f, 0.04f);
                f.Use(CastleStuff.Gilt, CastleFit.Gold);
                for (int k = -2; k <= 2; k++) f.Toward(Vector3.forward, CastleFit.P(k * 0.52f, 0.5f, 0.045f), CastleFit.P(k * 0.52f + 0.12f, 0.7f, 0.045f), CastleFit.P(k * 0.52f, 0.9f, 0.045f), CastleFit.P(k * 0.52f - 0.12f, 0.7f, 0.045f));
            });
        });
        foreach (float z in new[] { 7.7f, 8.15f, 9.65f, 10.1f })
        {
            f.Turned(12.6f, 1.275f, z, CastleStuff.Gilt, CastleFit.Gold, 8, (0.09f, 0f), (0.03f, 0.05f), (0.02f, 0.2f), (0.04f, 0.24f), (0.05f, 0.4f));
            f.Candle(12.6f, 1.67f, z, 0.32f, false);
        }
        f.Turned(12.4f, 1.275f, 8.9f, CastleStuff.Gilt, CastleFit.Gold, 10, (0.09f, 0f), (0.025f, 0.05f), (0.03f, 0.14f), (0.09f, 0.22f), (0.1f, 0.32f));
        foreach (float z in new[] { 6.6f, 11.3f })
        {
            f.Use(CastleStuff.Iron, CastleFit.Black);
            f.Turned(11.6f, 0f, z, CastleStuff.Iron, CastleFit.Black, 8, (0.2f, 0f), (0.04f, 0.1f), (0.03f, 1.3f), (0.2f, 1.36f));
            for (int k = 0; k < 7; k++)
            {
                Vector2 a = CastleMason.Round(k == 6 ? 0f : 0.15f, k * 60f);
                f.Candle(11.6f + a.x, 1.36f, z + a.y, 0.1f + 0.12f * f.Dice(k, (int)z), false);
            }
        }
        f.Soft(() =>
        {
            f.Wood(CastleFit.Walnut);
            m.Beam(CastleFit.P(9.7f, 0f, 6.4f), CastleFit.P(9.7f, 1.15f, 6.4f), 0.09f, 0.09f);
            m.Beam(CastleFit.P(9.45f, 1.1f, 6.4f), CastleFit.P(9.9f, 1.34f, 6.4f), 0.5f, 0.04f);
            f.Use(CastleStuff.Cloth, CastleFit.Linen);
            m.Beam(CastleFit.P(9.47f, 1.16f, 6.4f), CastleFit.P(9.87f, 1.38f, 6.4f), 0.42f, 0.035f);
        });
        f.Use(CastleStuff.Ashlar, CastleFit.PaleStone);
        f.Turned(1.7f, 0f, 13.6f, CastleStuff.Ashlar, new Color32(214, 204, 182, 255), 8, (0.5f, 0f), (0.46f, 0.14f), (0.2f, 0.2f), (0.2f, 0.62f), (0.48f, 0.86f), (0.5f, 1.05f), (0.4f, 1.04f));
        f.Before(3, _ => f.Woven(5.3f, 3.45f, 0.12f, CastlePictures.Tree, CastlePictures.Dyed));
        f.Before(0, _ => f.Woven(2.2f, 2.2f, 0.15f, CastlePictures.Lady, CastlePictures.Dyed));
        f.Before(2, _ =>
        {
            f.Woven(4.2f, 2.2f, 0.15f, CastlePictures.Ship, CastlePictures.Dyed);
            f.Woven(10.4f, 2.2f, 0.15f, CastlePictures.Stag, CastlePictures.Dyed);
        });
    }

    static void Seats(CastleFit f)
    {
        for (int k = 0; k < 4; k++)
            foreach (float z in new[] { 7.1f, 10.7f })
            {
                float x = 1.95f + 1.25f * k;
                f.In(x, 0f, z, 90f, () =>
                {
                    f.Wood(CastleFit.Walnut);
                    f.m.Box(-1.2f, 1.2f, 0.4f, 0.46f, -0.2f, 0.2f);
                    f.m.Box(-1.2f, 1.2f, 0.3f, 0.95f, -0.26f, -0.2f);
                    f.Wood(CastleFit.Shade(CastleFit.Walnut, 1.2f));
                    foreach (float s in new[] { -1.2f, 1.2f })
                    {
                        f.m.Box(s - 0.045f, s + 0.045f, 0f, 1.05f, -0.28f, 0.22f, CastleMason.Side.Under);
                        f.m.Drum(s, -0.03f, 0.09f, 0.02f, 1.05f, 1.22f, 6);
                    }
                });
            }
        f.Carpet(4.2f, 8.9f, 7.4f, 1.15f, CastleFit.Crimson, CastleFit.Blue);
        f.Lantern(6.6f, 3.2f, 8.9f, 7f);
    }
}
