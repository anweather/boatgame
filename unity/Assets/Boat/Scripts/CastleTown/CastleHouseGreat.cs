using UnityEngine;

// What each of the lord's sixteen great rooms is for (#1824), so that a walk through them has a reason: on the ground a dining hall, a kitchen, a chapel and an armoury; above them the town in small on a table, a library, a room for music and the council's; then where they sleep, the children's, the weavers' and the bath; under the roof the stargazer, what is kept, a guest and the steward. Who is in them is told as they are laid. In a quarter's own frame, x and z from the stair outward, a room is 7.4 to 22.6 both ways, its doors at 18.7 from the hall, 19 from the other, and 16.8 to the two side rooms.
public sealed partial class CastleHouse
{
    static readonly Color32 Walnut = new(92, 62, 40, 255), Board = new(118, 86, 56, 255), Gold = new(204, 166, 84, 255), Black = new(44, 40, 38, 255), Flame = new(255, 196, 112, 255);

    static readonly Color32[] Bound = { new(112, 62, 44, 255), new(92, 74, 56, 255), new(134, 104, 66, 255), new(74, 78, 66, 255), new(70, 66, 82, 255), new(158, 134, 96, 255) };

    float floor;

    void Great(int storey, int quarter, float y)
    {
        floor = y;
        Dressed(storey, quarter);
        switch (storey * 4 + quarter)
        {
            case 0: Dining(); break;
            case 1: Kitchen(); break;
            case 2: Chapel(); break;
            case 3: Armoury(); break;
            case 4: TownInSmall(); break;
            case 5: Library(); break;
            case 6: Music(); break;
            case 7: Council(); break;
            case 8: Chamber(); break;
            case 9: Children(); break;
            case 10: Weavers(); break;
            case 11: Bath(); break;
            case 12: Stargazer(); break;
            case 13: Lumber(); break;
            case 14: Guest(); break;
            default: Steward(); break;
        }
    }

    void Dressed(int storey, int quarter)
    {
        int n = storey * 4 + quarter;
        for (int k = 0; k < 3; k++)
        {
            Color32 field = Cloths[(n + k) % 4], figure = k % 2 == 0 ? new Color32(206, 180, 118, 255) : new Color32(214, 204, 180, 255);
            var was = k switch { 0 => m.Within(22.66f, floor, 11.6f, 90f), 1 => m.Within(20.4f, floor, 22.66f, 180f), _ => m.Within(7.36f, floor, 15f, -90f) };
            if (k == 0 && HasSlit(storey, quarter)) { m.Set(was); continue; }
            m.solid = false;
            const float half = 1.7f, low = 2.35f, high = 5.7f;
            m.Use(CastleStuff.Cloth, field, CastleSeen.Close);
            m.Box(-half, half, low, high, 0.02f, 0.05f);
            m.Use(CastleStuff.Cloth, figure, CastleSeen.Close);
            foreach (float y in new[] { low + 0.12f, high - 0.24f }) m.Box(-half + 0.1f, half - 0.1f, y, y + 0.1f, 0.05f, 0.056f, CastleMason.Side.Back);
            for (int i = 0; i < 9; i++)
            {
                float u = -1.2f + 1.2f * (i % 3), v = low + 0.85f + 0.85f * (i / 3), r = 0.24f + 0.06f * ((i + n) % 2);
                if ((i + n + k) % 2 == 0) m.Quad(new Vector3(u, v - r, 0.056f), new Vector3(u + r * 0.7f, v, 0.056f), new Vector3(u, v + r, 0.056f), new Vector3(u - r * 0.7f, v, 0.056f));
                else m.Box(u - r * 0.5f, u + r * 0.5f, v - 0.05f, v + 0.05f, 0.05f, 0.056f, CastleMason.Side.Back);
            }
            Wood(Walnut);
            m.Beam(new Vector3(-half - 0.15f, high + 0.03f, 0.06f), new Vector3(half + 0.15f, high + 0.03f, 0.06f), 0.06f, 0.06f);
            m.solid = true;
            m.Set(was);
        }
        Crown(15f, 15.4f);
    }

    void Crown(float x, float z)
    {
        plan.burning.Add(m.At(x, floor + 3.5f, z));
        m.solid = false;
        m.Use(CastleStuff.Iron, Black, CastleSeen.Close);
        const int many = 10;
        for (int k = 0; k < many; k++)
        {
            Vector2 a = CastleMason.Round(1f, k * 360f / many), b = CastleMason.Round(1f, (k + 1) * 360f / many);
            m.Beam(new Vector3(x + a.x, floor + 3.7f, z + a.y), new Vector3(x + b.x, floor + 3.7f, z + b.y), 0.05f, 0.1f, CastleMason.Side.Ends);
            if (k % 5 == 0) m.Beam(new Vector3(x + a.x, floor + 3.7f, z + a.y), new Vector3(x, floor + 5.2f, z), 0.025f, 0.025f);
        }
        m.Beam(new Vector3(x, floor + 5.2f, z), new Vector3(x, floor + Storey - Floor, z), 0.03f, 0.03f);
        m.solid = true;
        for (int k = 0; k < many; k += 2)
        {
            Vector2 a = CastleMason.Round(1f, k * 360f / many);
            Candle(x + a.x, 3.75f, z + a.y);
        }
    }

    void Is(string room, float x, float z, float up, float turn, CastleRole role, string act, float from = 0f, float to = 0f) => folk.Within(m, room, new Vector3(x, floor + up, z), turn, role, act, from, to);

    const float Sat = 0.46f - CastleFolk.SeatsAt;

    void Wood(Color32 tint) => m.Use(CastleStuff.Planks, tint, CastleSeen.Close);

    void Board3(float x, float z, float wide, float deep, float high = 0.76f)
    {
        Wood(Board);
        m.Cube(x, floor + high - 0.07f, z, wide, 0.07f, deep);
        foreach (var (u, v) in new[] { (-1f, -1f), (1f, -1f), (-1f, 1f), (1f, 1f) }) m.Cube(x + u * (wide * 0.5f - 0.12f), floor, z + v * (deep * 0.5f - 0.12f), 0.1f, high - 0.07f, 0.1f, CastleMason.Side.Under | CastleMason.Side.Top);
    }

    void Chair(float x, float z, float turn, float back = 1.1f, bool cloth = false)
    {
        var was = m.Within(x, floor, z, -turn);
        Wood(Walnut);
        m.Cube(0f, 0.4f, 0f, 0.54f, 0.06f, 0.5f);
        foreach (var (u, v) in new[] { (-1f, -1f), (1f, -1f), (-1f, 1f), (1f, 1f) }) m.Cube(u * 0.23f, 0f, v * 0.21f, 0.06f, 0.4f, 0.06f, CastleMason.Side.Under | CastleMason.Side.Top);
        m.Cube(0f, 0.46f, -0.24f, 0.54f, back - 0.46f, 0.05f, CastleMason.Side.Under);
        if (cloth)
        {
            m.solid = false;
            m.Use(CastleStuff.Cloth, Cloths[0], CastleSeen.Close);
            m.Cube(0f, 0.46f, 0f, 0.48f, 0.03f, 0.44f, CastleMason.Side.Under);
            m.Cube(0f, 0.6f, -0.2f, 0.42f, back - 0.72f, 0.02f);
            m.solid = true;
        }
        m.Set(was);
    }

    void Chest(float x, float z, float turn, Color32 tint, bool open = false)
    {
        var was = m.Within(x, floor, z, -turn);
        Wood(tint);
        m.Cube(0f, 0f, 0f, 1.2f, 0.5f, 0.56f, CastleMason.Side.Under);
        if (open) m.Beam(new Vector3(0f, 0.52f, -0.29f), new Vector3(0f, 1f, -0.44f), 1.2f, 0.06f);
        else m.Cube(0f, 0.5f, 0f, 1.24f, 0.1f, 0.6f);
        m.Use(CastleStuff.Iron, Black, CastleSeen.Near);
        foreach (float u in new[] { -0.45f, 0.45f }) m.Cube(u, 0f, 0f, 0.06f, 0.515f, 0.585f, CastleMason.Side.Under);
        m.Set(was);
    }

    void Rug(float x, float z, float wide, float deep, Color32 tint)
    {
        m.solid = false;
        m.Use(CastleStuff.Cloth, tint, CastleSeen.Close);
        m.Cube(x, floor, z, wide, 0.015f, deep, CastleMason.Side.Under);
        m.Use(CastleStuff.Cloth, new Color32(206, 188, 150, 255), CastleSeen.Close);
        m.Cube(x, floor + 0.012f, z, wide - 0.3f, 0.008f, deep - 0.3f, CastleMason.Side.Under);
        m.Use(CastleStuff.Cloth, tint, CastleSeen.Close);
        m.Cube(x, floor + 0.018f, z, wide - 0.5f, 0.008f, deep - 0.5f, CastleMason.Side.Under);
        m.solid = true;
    }

    void Candle(float x, float up, float z)
    {
        m.solid = false;
        m.Use(CastleStuff.Iron, Black, CastleSeen.Near);
        m.Drum(x, z, 0.07f, 0.02f, floor + up, floor + up + 0.03f, 7);
        m.Use(CastleStuff.Plaster, new Color32(232, 222, 196, 255), CastleSeen.Close);
        m.Drum(x, z, 0.018f, 0.018f, floor + up + 0.03f, floor + up + 0.17f, 6);
        m.Use(CastleStuff.Lamp, Flame, CastleSeen.Close);
        m.Drum(x, z, 0.016f, 0.002f, floor + up + 0.175f, floor + up + 0.23f, 5, 0f, false);
        m.solid = true;
    }

    void Shelf(float x, float z, float turn, float wide, float high, int seed, bool books = true, float share = 0.94f)
    {
        var was = m.Within(x, floor, z, -turn);
        Wood(Walnut);
        m.Cube(0f, 0f, -0.2f, wide, high, 0.04f, CastleMason.Side.Under);
        for (int s = -1; s <= 1; s += 2) m.Cube(s * (wide * 0.5f - 0.03f), 0f, 0f, 0.05f, high, 0.4f, CastleMason.Side.Under);
        m.Cube(0f, high, 0f, wide + 0.1f, 0.08f, 0.48f);
        int rows = Mathf.FloorToInt(high / 0.42f);
        for (int r = 0; r < rows; r++)
        {
            float y = 0.08f + r * (high - 0.1f) / rows;
            Wood(Walnut);
            m.Cube(0f, y - 0.03f, 0f, wide - 0.08f, 0.03f, 0.38f);
            m.solid = false;
            for (float u = -wide * 0.5f + 0.09f; u < wide * 0.5f - 0.1f;)
            {
                int k = (int)(u * 40f) + 90;
                float thick = (books ? 0.05f : 0.14f) + 0.05f * Seeded.Unit(seed, r, k), tall = 0.24f + 0.1f * Seeded.Unit(seed, r, k + 300);
                if (Seeded.Unit(seed, r, k + 600) < share)
                {
                    m.Use(books ? CastleStuff.Hide : CastleStuff.Cloth, books ? Bound[(int)(Seeded.Unit(seed, r, k + 900) * 6f) % 6] : Cloths[(int)(Seeded.Unit(seed, r, k + 900) * 4f) % 4], CastleSeen.Close);
                    m.Box(u, u + thick - 0.008f, y, y + tall, -0.14f, 0.12f, CastleMason.Side.Under | CastleMason.Side.Back);
                }
                u += thick;
            }
            m.solid = true;
        }
        m.Set(was);
    }

    void Pot(float x, float up, float z, float r, Color32 tint, float tall = 1.2f)
    {
        m.solid = false;
        m.Use(CastleStuff.Hide, tint, CastleSeen.Close);
        m.Drum(x, z, r * 0.7f, r, floor + up, floor + up + r * tall * 0.6f, 9, 0f, false);
        m.Drum(x, z, r, r * 0.6f, floor + up + r * tall * 0.6f, floor + up + r * tall * 1.2f, 9);
        m.solid = true;
    }

    void Cloth(float x0, float x1, float y0, float y1, float z0, float z1, Color32 tint)
    {
        m.solid = false;
        m.Use(CastleStuff.Cloth, tint, CastleSeen.Close);
        m.Box(x0, x1, floor + y0, floor + y1, z0, z1);
        m.solid = true;
    }

    void Dining()
    {
        const string room = "the great hall";
        Wood(Walnut);
        m.Box(8.6f, 10.2f, floor, floor + 0.2f, 13.6f, 18f, CastleMason.Side.Under);
        floor += 0.2f;
        Board3(10.6f - 0.9f + 0.55f, 15.8f, 0.9f, 4f);
        floor -= 0.2f;
        foreach (float z in new[] { 14.9f, 15.8f, 16.7f })
        {
            floor += 0.2f;
            Chair(9.35f, z, 90f, z == 15.8f ? 1.9f : 1.4f, true);
            Candle(10.25f, 0.76f, z + 0.42f);
            floor -= 0.2f;
        }
        Long(14.2f, 11.6f, 5.4f);
        Long(14.4f, 16.6f, 5f);
        Cloth(7.42f, 7.47f, 2.2f, 5.4f, 14.4f, 17.2f, Cloths[1]);
        Is(room, 9.38f, 15.8f, 0.2f + Sat, 90f, CastleRole.Noble, "drinking, on a seat", 12f, 22f);
        Is(room, 9.38f, 14.9f, 0.2f + Sat, 90f, CastleRole.Noble, "talking, on a seat", 12f, 21.5f);
        Is(room, 13.2f, 10.85f, Sat, 0f, CastleRole.Man, "eating, on a seat", 11.5f, 21f);
        Is(room, 14.6f, 12.35f, Sat, 180f, CastleRole.Guard, "talking, on a seat", 13f, 20.5f);
        Is(room, 15.6f, 10.85f, Sat, 0f, CastleRole.Man, "nodding, on a seat", 12.5f, 21f);
        Is(room, 12.4f, 18.6f, 0f, 200f, CastleRole.Woman, "a jar on the head, standing", 11f, 20f);
    }

    void Long(float x, float z, float wide)
    {
        Board3(x, z, wide, 0.9f);
        Wood(Walnut);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Cube(x, floor + 0.42f, z + s * 0.75f, wide - 0.3f, 0.05f, 0.3f);
            foreach (float u in new[] { -1f, 0f, 1f }) m.Cube(x + u * (wide * 0.5f - 0.4f), floor, z + s * 0.75f, 0.08f, 0.42f, 0.26f, CastleMason.Side.Under | CastleMason.Side.Top);
        }
        for (int k = 0; k < 7; k++)
        {
            float u = x - wide * 0.42f + k * wide * 0.14f, v = z + 0.2f * (k % 2 * 2 - 1);
            m.solid = false;
            m.Use(CastleStuff.Hide, k % 3 == 0 ? Gold : new Color32(150, 112, 70, 255), CastleSeen.Close);
            m.Drum(u, v, 0.13f, 0.15f, floor + 0.765f, floor + 0.785f, 9);
            m.Drum(u + 0.2f, v, 0.035f, 0.045f, floor + 0.765f, floor + 0.88f, 7);
            m.solid = true;
        }
        Candle(x - wide * 0.21f, 0.76f, z);
        Candle(x + wide * 0.21f, 0.76f, z);
    }

    void Kitchen()
    {
        const string room = "the kitchen";
        Board3(13.4f, 14f, 3.6f, 1.2f, 0.9f);
        for (int k = 0; k < 5; k++) Pot(12f + k * 0.65f, 0.9f, 14.2f - 0.3f * (k % 2), 0.12f + 0.03f * (k % 3), k % 2 == 0 ? new Color32(178, 96, 60, 255) : new Color32(150, 122, 82, 255));
        m.solid = false;
        m.Use(CastleStuff.Hide, new Color32(206, 160, 92, 255), CastleSeen.Close);
        for (int k = 0; k < 6; k++) m.Drum(20.4f + 0.42f * (k % 3), 9.3f + 0.4f * (k / 3), 0.17f, 0.08f, floor + 0.94f, floor + 1.08f, 8);
        m.solid = true;
        Board3(20.9f, 9.5f, 1.7f, 1f, 0.94f);
        Shelf(21.9f, 12.4f, -90f, 2.4f, 2.1f, 41, false, 0.75f);
        m.solid = false;
        m.Use(CastleStuff.Iron, Black, CastleSeen.Close);
        m.Beam(new Vector3(9.8f, floor + 2.5f, 19.2f), new Vector3(14.4f, floor + 2.5f, 19.2f), 0.05f, 0.05f);
        for (int k = 0; k < 6; k++)
        {
            float x = 10.2f + k * 0.76f, r = 0.16f + 0.05f * (k % 3);
            m.Use(k % 2 == 0 ? CastleStuff.Gilt : CastleStuff.Iron, k % 2 == 0 ? new Color32(190, 110, 62, 255) : Black, CastleSeen.Close);
            m.Beam(new Vector3(x, floor + 2.5f, 19.2f), new Vector3(x, floor + 2.05f, 19.2f), 0.02f, 0.02f);
            m.Drum(x, 19.2f, r * 0.7f, r, floor + 1.8f, floor + 2.05f, 9, 0f, false, true);
        }
        m.Use(CastleStuff.Iron, Black, CastleSeen.Close);
        m.Drum(12f, 21.7f, 0.24f, 0.32f, floor + 0.62f, floor + 1.02f, 10, 0f, false, true);
        m.Beam(new Vector3(12f, floor + 1.7f, 21.7f), new Vector3(12f, floor + 1.02f, 21.7f), 0.03f, 0.03f);
        m.solid = true;
        for (int k = 0; k < 3; k++)
        {
            Wood(new Color32(140, 104, 66, 255));
            m.Drum(8.7f, 11.9f + k * 0.8f + 1.4f, 0.3f, 0.36f, floor, floor + 0.46f, 9, 0f, false);
            m.Drum(8.7f, 11.9f + k * 0.8f + 1.4f, 0.36f, 0.3f, floor + 0.46f, floor + 0.92f, 9);
        }
        Is(room, 12.1f, 20.9f, 0f, 0f, CastleRole.Woman, "stirring a pot", 5.5f, 21f);
        Is(room, 13f, 13.1f, 0f, 0f, CastleRole.Man, "packing a basket, standing", 6f, 20f);
        Is(room, 14.6f, 14.95f, 0f, 180f, CastleRole.Woman, "packing a basket, standing", 6f, 20f);
        Is(room, 20f, 20.6f, 0f, 220f, CastleRole.Child, "sweeping", 7f, 19f);
    }

    void Chapel()
    {
        const string room = "the chapel";
        m.Use(CastleStuff.Flags, new Color32(214, 206, 186, 255), CastleSeen.Close);
        m.Box(7.45f, 10.4f, floor, floor + 0.16f, 12.4f, 17.4f, CastleMason.Side.Under);
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Close);
        m.Box(8f, 8.9f, floor + 0.16f, floor + 1.1f, 13.8f, 16f, CastleMason.Side.Under);
        Cloth(7.98f, 8.93f, 1.1f, 1.13f, 13.75f, 16.05f, new Color32(228, 220, 200, 255));
        m.solid = false;
        for (int k = 0; k < 5; k++)
        {
            m.Use(CastleStuff.Lamp, k % 2 == 0 ? new Color32(70, 104, 176, 255) : new Color32(188, 70, 52, 255), CastleSeen.Close);
            m.Box(7.44f, 7.46f, floor + 2.2f, floor + 4.6f - 0.35f * Mathf.Abs(k - 2), 13.55f + k * 0.56f, 14.03f + k * 0.56f);
        }
        m.solid = true;
        Candle(8.4f, 1.13f, 14.1f);
        Candle(8.4f, 1.13f, 15.7f);
        for (int k = 0; k < 3; k++)
        {
            float x = 12.2f + k * 1.5f;
            Wood(Walnut);
            m.Box(x - 0.18f, x + 0.18f, floor + 0.4f, floor + 0.46f, 12.6f, 17.2f);
            m.Box(x + 0.2f, x + 0.25f, floor, floor + 0.95f, 12.6f, 17.2f, CastleMason.Side.Under);
            foreach (float z in new[] { 12.9f, 14.9f, 16.9f }) m.Box(x - 0.16f, x + 0.18f, floor, floor + 0.4f, z - 0.04f, z + 0.04f, CastleMason.Side.Under | CastleMason.Side.Top);
        }
        Is(room, 13.7f, 14f, Sat, -90f, CastleRole.Old, "hands in the lap, on a seat", 7f, 20f);
        Is(room, 15.2f, 16.1f, Sat, -90f, CastleRole.Woman, "hands in the lap, on a seat", 8f, 12f);
    }

    void Armoury()
    {
        const string room = "the armoury";
        for (int row = 0; row < 2; row++)
        {
            float z = 12.4f + row * 4.4f;
            Wood(Walnut);
            foreach (float x in new[] { 11.4f, 15.8f }) m.Cube(x, floor, z, 0.12f, 1.6f, 0.4f, CastleMason.Side.Under);
            m.Box(11.4f, 15.8f, floor + 1.4f, floor + 1.5f, z - 0.05f, z + 0.05f);
            m.solid = false;
            for (int k = 0; k < 11; k++)
            {
                float x = 11.8f + k * 0.36f;
                m.Use(CastleStuff.Timber, new Color32(170, 140, 96, 255), CastleSeen.Close);
                m.Beam(new Vector3(x, floor + 0.02f, z + 0.24f), new Vector3(x, floor + 2.3f, z - 0.02f), 0.035f, 0.035f);
                m.Use(CastleStuff.Iron, new Color32(150, 152, 156, 255), CastleSeen.Close);
                m.Drum(x, z - 0.04f, 0.045f, 0.004f, floor + 2.3f, floor + 2.6f, 4, 0f, false);
            }
            m.solid = true;
        }
        for (int k = 0; k < 4; k++) Harness(20.6f, 8.6f + k * 1.75f, -90f);
        m.solid = false;
        for (int k = 0; k < 6; k++)
        {
            var was = m.Within(7.45f, floor + 2.4f + 0.95f * (k % 2), 12.2f + k * 0.9f, 90f);
            m.Use(CastleStuff.Cloth, Cloths[k % 4], CastleSeen.Close);
            m.Quad(new Vector3(-0.36f, 0.45f, -0.03f), new Vector3(0.36f, 0.45f, -0.03f), new Vector3(0.36f, -0.05f, -0.05f), new Vector3(-0.36f, -0.05f, -0.05f));
            m.Three(new Vector3(-0.36f, -0.05f, -0.05f), new Vector3(0.36f, -0.05f, -0.05f), new Vector3(0f, -0.6f, -0.03f));
            m.Set(was);
        }
        m.solid = true;
        Is(room, 13.8f, 14.6f, 0f, 90f, CastleRole.Guard, "talking, standing", 8f, 19f);
        Is(room, 15.1f, 14.6f, 0f, -90f, CastleRole.Smith, "nodding, standing", 8f, 19f);
    }

    void Harness(float x, float z, float turn)
    {
        var steel = new Color32(156, 158, 162, 255);
        var was = m.Within(x, floor, z, -turn);
        Wood(Walnut);
        m.Cube(0f, 0f, 0f, 0.7f, 0.2f, 0.7f, CastleMason.Side.Under);
        m.Use(CastleStuff.Iron, steel, CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Drum(s * 0.12f, 0f, 0.07f, 0.09f, 0.2f, 1.02f, 7, 0f, false);
            m.Drum(s * 0.31f, 0f, 0.05f, 0.075f, 0.98f, 1.56f, 7, 0f, true);
        }
        m.Drum(0f, 0f, 0.25f, 0.18f, 0.94f, 1.16f, 10, 0f, false);
        m.Drum(0f, 0f, 0.18f, 0.24f, 1.16f, 1.56f, 10, 0f, true);
        m.Drum(0f, 0f, 0.12f, 0.13f, 1.6f, 1.78f, 9, 0f, false);
        m.Drum(0f, 0f, 0.13f, 0.02f, 1.78f, 1.92f, 9, 0f, false);
        m.Use(CastleStuff.Iron, Black, CastleSeen.Close);
        m.Box(-0.09f, 0.09f, 1.7f, 1.73f, 0.12f, 0.137f);
        m.Set(was);
    }

    void Music()
    {
        const string room = "the music room";
        Rug(13.4f, 14.6f, 5f, 4f, Cloths[0]);
        Harp(10.9f, 15.4f);
        foreach (var (x, z, turn) in new[] { (13f, 16.4f, 200f), (15f, 15.6f, 235f), (15.2f, 13.4f, 290f), (13.4f, 12.8f, 340f), (10.95f, 16.25f, 180f) }) Chair(x, z, turn, 1f, true);
        Shelf(21.9f, 10.2f, -90f, 2.6f, 1.6f, 61);
        Is(room, 10.95f, 16.25f, Sat, 180f, CastleRole.Woman, "weaving", 15f, 22f);
        Is(room, 13f, 16.4f, Sat, 200f, CastleRole.Noble, "chin in hand, on a seat", 15f, 22f);
        Is(room, 15.2f, 13.4f, Sat, 290f, CastleRole.Noble, "hands in the lap, on a seat", 15f, 21.5f);
    }

    void Harp(float x, float z)
    {
        m.solid = false;
        m.Use(CastleStuff.Gilt, Gold, CastleSeen.Close);
        Vector3 foot = new(x, floor + 0.08f, z + 0.32f), neck = new(x, floor + 1.35f, z + 0.42f), tip = new(x, floor + 1.62f, z - 0.42f);
        m.Beam(foot, tip, 0.07f, 0.09f);
        m.Beam(foot, neck, 0.16f, 0.12f);
        m.Beam(neck, Vector3.Lerp(neck, tip, 0.5f) - Vector3.up * 0.09f, 0.07f, 0.1f);
        m.Beam(Vector3.Lerp(neck, tip, 0.5f) - Vector3.up * 0.09f, tip, 0.07f, 0.1f);
        m.Use(CastleStuff.Cloth, new Color32(226, 216, 190, 255), CastleSeen.Near);
        for (int k = 1; k < 11; k++) m.Beam(Vector3.Lerp(foot, neck, k / 11f), Vector3.Lerp(tip, neck, k / 11f) - Vector3.up * 0.06f, 0.006f, 0.006f);
        m.solid = true;
    }
}
