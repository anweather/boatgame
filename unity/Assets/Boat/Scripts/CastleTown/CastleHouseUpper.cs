using UnityEngine;

// The lord's great rooms higher up (#1824), above CastleHouseGreat's: the council's, where he and his lady sleep, the children's, the weavers' and the bath; under the roof the stargazer, what is kept, a guest and the steward.
public sealed partial class CastleHouse
{
    void Council()
    {
        const string room = "the council's room";
        m.Use(CastleStuff.Planks, Board, CastleSeen.Close);
        m.Drum(13.2f, 14.8f, 1.7f, 1.7f, floor + 0.7f, floor + 0.78f, 18);
        m.Drum(13.2f, 14.8f, 0.5f, 0.22f, floor, floor + 0.7f, 8, 0f, false);
        for (int k = 0; k < 7; k++)
        {
            Vector2 at = CastleMason.Round(2.25f, k * 360f / 7f);
            Chair(13.2f + at.x, 14.8f + at.y, Mathf.Atan2(-at.x, -at.y) * Mathf.Rad2Deg, k == 2 ? 1.7f : 1.2f, k == 2);
        }
        Cloth(12.3f, 14f, 0.782f, 0.788f, 14.2f, 15.3f, new Color32(222, 206, 166, 255));
        Candle(13.2f, 0.78f, 15.6f);
        void Sits(int k, CastleRole role, string act)
        {
            Vector2 at = CastleMason.Round(2.22f, k * 360f / 7f);
            Is(room, 13.2f + at.x, 14.8f + at.y, Sat, Mathf.Atan2(-at.x, -at.y) * Mathf.Rad2Deg, role, act + ", on a seat", 9f, 17f);
        }
        Sits(2, CastleRole.Noble, "chin in hand");
        Sits(0, CastleRole.Noble, "talking");
        Sits(4, CastleRole.Old, "nodding");
        Shelf(21.9f, 9.6f, -90f, 2.4f, 2f, 71);
    }

    void Chamber()
    {
        Bed(10.2f, floor, 15.4f, Cloths[0]);
        Rug(12.6f, 15.2f, 2.2f, 3f, Cloths[1]);
        Chest(10.2f, 13.5f, 0f, Walnut);
        Chair(14.4f, 19.8f, 320f, 1.4f, true);
        Board3(21.4f, 10.4f, 1.6f, 0.9f);
        Chair(20.2f, 10.4f, 90f, 1.1f, true);
        Candle(21.4f, 0.76f, 10.1f);
        Pot(21.8f, 0.76f, 10.7f, 0.11f, new Color32(92, 120, 150, 255));
        Is("the lord's chamber", 14.4f, 19.8f, Sat, 320f, CastleRole.Woman, "twisting cord, on a seat", 9f, 20f);
    }

    void Children()
    {
        const string room = "the children's room";
        for (int k = 0; k < 3; k++)
        {
            float z = 12.8f + k * 1.6f;
            Wood(Walnut);
            m.Cube(9.4f, floor, z, 1.7f, 0.34f, 0.86f, CastleMason.Side.Under);
            Cloth(8.6f, 10.2f, 0.34f, 0.46f, z - 0.4f, z + 0.4f, Cloths[k]);
            Cloth(8.62f, 8.95f, 0.46f, 0.55f, z - 0.3f, z + 0.3f, new Color32(228, 220, 200, 255));
        }
        Rug(14f, 14.6f, 3.6f, 3f, Cloths[2]);
        for (int k = 0; k < 11; k++)
        {
            float x = 13.2f + 0.3f * (k % 4), z = 14f + 0.3f * (k / 4);
            Wood(k % 3 == 0 ? new Color32(170, 70, 52, 255) : k % 3 == 1 ? new Color32(72, 100, 140, 255) : Gold);
            m.Cube(x, floor + 0.03f, z, 0.16f, 0.14f + 0.14f * (k % 3), 0.16f, CastleMason.Side.Under);
        }
        ToyBoat(14.9f, 0.05f, 15.4f, 1.4f, 35f);
        var was = m.Within(15.9f, floor, 12.4f, 40f);
        Wood(new Color32(150, 104, 62, 255));
        m.Beam(new Vector3(0f, 0.62f, -0.34f), new Vector3(0f, 0.66f, 0.34f), 0.24f, 0.24f);
        m.Beam(new Vector3(0f, 0.72f, 0.3f), new Vector3(0f, 1.02f, 0.5f), 0.13f, 0.2f);
        for (int s = -1; s <= 1; s += 2)
        {
            foreach (float z in new[] { -0.26f, 0.26f }) m.Beam(new Vector3(s * 0.1f, 0.58f, z), new Vector3(s * 0.18f, 0.1f, z * 1.4f), 0.06f, 0.06f);
            m.Beam(new Vector3(s * 0.18f, 0.06f, -0.6f), new Vector3(s * 0.18f, 0.06f, 0.6f), 0.05f, 0.08f);
        }
        m.Set(was);
        Is(room, 14.6f, 14.9f, 0f, 140f, CastleRole.Child, "playing with a canoe, on the ground", 8f, 19f);
        Is(room, 12.6f, 14.2f, 0f, 90f, CastleRole.Child, "hands on the knees, on the ground", 8f, 19f);
        Is(room, 13.6f, 12.4f, 0f, 20f, CastleRole.Woman, "hands on the hips, standing", 7f, 20f);
    }

    void ToyBoat(float x, float up, float z, float size, float turn)
    {
        var was = m.Within(x, floor + up, z, turn);
        m.solid = false;
        Wood(new Color32(156, 112, 70, 255));
        m.Loft(new[] { new Vector3(0f, 0.05f, -0.2f) * size, new Vector3(0f, 0.04f, -0.08f) * size, new Vector3(0f, 0.04f, 0.08f) * size, new Vector3(0f, 0.06f, 0.22f) * size }, new[] { new Vector2(0.035f, 0.03f) * size, new Vector2(0.065f, 0.04f) * size, new Vector2(0.06f, 0.04f) * size, new Vector2(0.008f, 0.015f) * size }, 7);
        m.Beam(new Vector3(0f, 0.06f, 0.02f) * size, new Vector3(0f, 0.36f, 0.02f) * size, 0.012f, 0.012f);
        m.Use(CastleStuff.Cloth, new Color32(196, 74, 56, 255), CastleSeen.Close);
        m.Three(new Vector3(0.004f, 0.34f, 0.02f) * size, new Vector3(0.004f, 0.1f, 0.02f) * size, new Vector3(0.05f, 0.1f, -0.17f) * size);
        m.solid = true;
        m.Set(was);
    }

    void Weavers()
    {
        const string room = "the weavers' room";
        for (int k = 0; k < 2; k++)
        {
            float x = 11.4f + k * 3.6f;
            Wood(Walnut);
            for (int s = -1; s <= 1; s += 2) m.Cube(x + s * 1f, floor, 15f, 0.12f, 2.1f, 0.14f, CastleMason.Side.Under);
            foreach (float up in new[] { 0.5f, 2f }) m.Box(x - 1.1f, x + 1.1f, floor + up, floor + up + 0.12f, 14.92f, 15.08f);
            Cloth(x - 0.9f, x + 0.9f, 0.62f, 1.24f, 14.99f, 15.01f, Cloths[k + 1]);
            Cloth(x - 0.9f, x + 0.9f, 1.24f, 2f, 14.995f, 15.005f, new Color32(214, 202, 176, 255));
            Is(room, x, 14.35f, 0f, 0f, CastleRole.Woman, "weaving at the loom, standing", 8f, 18f);
        }
        Shelf(21.9f, 10.6f, -90f, 3f, 2f, 81, false, 0.85f);
        Chest(20.6f, 20.8f, 180f, Board, true);
    }

    void Bath()
    {
        Wood(new Color32(140, 104, 66, 255));
        m.Ring(12.4f, 14.8f, 1.02f, 1.12f, floor, floor + 0.86f, 16, 0f, 0f, 360f, CastleMason.Side.Under);
        m.Use(CastleStuff.Water, new Color32(110, 142, 148, 255), CastleSeen.Close);
        m.Drum(12.4f, 14.8f, 1.03f, 1.03f, floor + 0.55f, floor + 0.62f, 16);
        ToyBoat(12.8f, 0.58f, 15.1f, 0.9f, 110f);
        Cloth(9.4f, 9.45f, 0f, 2.1f, 13.2f, 16.4f, new Color32(224, 216, 198, 255));
        Chest(15f, 12.2f, 0f, Walnut);
        Cloth(14.7f, 15.2f, 0.6f, 0.7f, 12.05f, 12.4f, new Color32(228, 220, 200, 255));
        for (int k = 0; k < 3; k++) Pot(14.6f + 0.5f * k, 0f, 17f + 0.1f * k, 0.19f, new Color32(178, 104, 70, 255), 1.5f);
    }

    void Stargazer()
    {
        const string room = "the stargazer's room";
        Board3(13.2f, 14.6f, 3f, 1.3f);
        Cloth(12f, 13.4f, 0.762f, 0.768f, 14.1f, 15.1f, new Color32(40, 52, 92, 255));
        m.solid = false;
        m.Use(CastleStuff.Gilt, Gold, CastleSeen.Close);
        for (int k = 0; k < 9; k++) m.Cube(12.1f + 1.2f * Seeded.Unit(k, 121), floor + 0.768f, 14.2f + 0.8f * Seeded.Unit(k, 122), 0.03f, 0.004f, 0.03f);
        Vector3 heart = new(16f, floor + 1.35f, 18f);
        m.Drum(heart.x, heart.z, 0.3f, 0.06f, floor, floor + 0.7f, 8, 0f, false);
        for (int ring = 0; ring < 3; ring++)
            for (int k = 0; k < 20; k++)
            {
                Quaternion by = Quaternion.Euler(ring * 62f, ring * 48f, 0f);
                Vector3 On(int i) => heart + by * new Vector3(Mathf.Cos(i * 0.31416f), Mathf.Sin(i * 0.31416f), 0f) * (0.62f - ring * 0.07f);
                m.Beam(On(k), On(k + 1), 0.045f, 0.012f, CastleMason.Side.Ends);
            }
        m.Drum(heart.x, heart.z, 0.1f, 0.1f, heart.y - 0.1f, heart.y + 0.1f, 9, 0f, true, true);
        m.solid = true;
        Chair(13.2f, 13.4f, 0f, 1.2f, true);
        Candle(14.4f, 0.76f, 14.7f);
        Shelf(21.9f, 9.8f, -90f, 3f, 2.4f, 91);
        Is(room, 13.2f, 13.4f, Sat, 0f, CastleRole.Old, "chin in hand, on a seat", 14f, 23.8f);
    }

    void Lumber()
    {
        for (int k = 0; k < 7; k++) Chest(9.6f + 1.6f * (k % 4), 13.6f + 2f * (k / 4), 8f * (k % 3) - 6f, k % 2 == 0 ? Walnut : Board, k == 5);
        Chair(15f, 17.4f, 120f, 1.1f);
        Cloth(20.4f, 22f, 0f, 1.5f, 9f, 10.8f, new Color32(206, 196, 172, 255));
        Harness(21.6f, 13.6f, -90f);
    }

    void Guest()
    {
        Bed(10.2f, floor, 15.4f, Cloths[2]);
        Rug(13f, 15f, 2.6f, 2.6f, Cloths[3]);
        Chest(15.4f, 12.2f, 0f, Board, true);
        Board3(21.4f, 10.4f, 1.4f, 0.9f);
        Chair(20.3f, 10.4f, 90f, 1.1f);
        Candle(21.4f, 0.76f, 10.4f);
    }

    void Steward()
    {
        const string room = "the steward's room";
        Board3(12.8f, 14.4f, 2.6f, 1.1f);
        Chair(12.8f, 13.3f, 0f, 1.3f, true);
        m.solid = false;
        m.Use(CastleStuff.Gilt, Gold, CastleSeen.Close);
        for (int k = 0; k < 12; k++) m.Drum(12.1f + 0.12f * (k % 6), 14.3f + 0.13f * (k / 6), 0.022f, 0.022f, floor + 0.765f, floor + 0.785f + 0.08f * Seeded.Unit(k, 131), 7);
        m.solid = true;
        Cloth(13.1f, 13.6f, 0.762f, 0.8f, 14.1f, 14.5f, new Color32(226, 214, 184, 255));
        Candle(13.8f, 0.76f, 14.6f);
        for (int k = 0; k < 4; k++) Chest(21.6f, 8.6f + k * 1.4f, -90f, Walnut);
        Shelf(8f, 16f, 90f, 2.6f, 2.2f, 95);
        Is(room, 12.8f, 13.3f, Sat, 0f, CastleRole.Noble, "whittling, on a seat", 8f, 18f);
        Is(room, 15.6f, 15.6f, 0f, 240f, CastleRole.Man, "listening, standing", 8f, 17f);
    }
}
