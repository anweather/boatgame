using UnityEngine;

// What stands in the lord's halls and rooms (#1824): hearths, tables, benches, beds, hangings and lamps, off every way through; what each great room is for is CastleHouseGreat's.
public sealed partial class CastleHouse
{
    static readonly Color32[] Cloths = { new(132, 34, 34, 255), new(36, 58, 104, 255), new(52, 84, 58, 255), new(150, 112, 46, 255) };

    void Furnish(int storey, int quarter, float y)
    {
        Within(true);
        Hanging(storey, quarter, y);
        for (int s = -1; s <= 1; s += 2)
        {
            Lamp(26.2f, y + 3.4f, s * (Hall - 0.1f), s);
            Lamp(18.8f, y + 3.4f, s * (Hall - 0.1f), s);
        }
        Hearth(12f, y, 21.4f);
        Great(storey, quarter, y);
        if ((storey + quarter) % 3 != 0) Bed(35.4f, y, 11f, Cloths[(storey + quarter + 1) % 4]);
        else TableAndBenches(31f, y, 16f);
        TableAndBenches(16f, y, 32f);
        Within(false);
    }

    void Hanging(int storey, int quarter, float y)
    {
        m.solid = false;
        m.Use(CastleStuff.Cloth, Cloths[(storey + quarter) % 4], CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2)
            foreach (float x in new[] { 26.2f, 34.6f }) m.Box(x - 0.8f, x + 0.8f, y + 3.9f, y + 6.6f, s * (Hall - 0.07f) - 0.03f, s * (Hall - 0.07f) + 0.03f);
        m.solid = true;
    }

    void Lamp(float x, float y, float z, int side)
    {
        m.solid = false;
        m.Use(CastleStuff.Iron, new Color32(44, 40, 38, 255), CastleSeen.Near);
        m.Beam(new Vector3(x, y - 0.35f, z), new Vector3(x, y, z - side * 0.42f), 0.05f, 0.05f);
        m.Use(CastleStuff.Lamp, new Color32(255, 196, 112, 255), CastleSeen.Close);
        m.Drum(x, z - side * 0.42f, 0.07f, 0.13f, y, y + 0.32f, 6, 0f, true, true);
        plan.burning.Add(m.At(x, y + 0.2f, z - side * 0.6f));
        m.solid = true;
    }

    void Hearth(float x, float y, float z)
    {
        plan.burning.Add(m.At(x, y + 0.7f, z - 0.35f));
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Close);
        m.Box(x - 1.7f, x - 1.2f, y, y + 1.7f, z, 22.75f);
        m.Box(x + 1.2f, x + 1.7f, y, y + 1.7f, z, 22.75f);
        m.Box(x - 1.9f, x + 1.9f, y + 1.7f, y + 2.1f, z - 0.15f, 22.75f);
        m.Pavilion(x - 1.7f, x + 1.7f, z, 22.75f, y + 2.1f, y + Storey - Floor, 0.7f, 0f);
        m.Use(CastleStuff.Timber, new Color32(70, 48, 36, 255), CastleSeen.Close);
        m.Beam(new Vector3(x - 0.6f, y + 0.12f, 22.2f), new Vector3(x + 0.6f, y + 0.12f, 22f), 0.2f, 0.2f);
        m.Beam(new Vector3(x - 0.5f, y + 0.28f, 22f), new Vector3(x + 0.55f, y + 0.26f, 22.3f), 0.18f, 0.18f);
        for (int k = 0; k < 7; k++)
        {
            float at = -0.5f + k * 0.165f, tall = 0.35f + 0.45f * Seeded.Unit(k, 3);
            m.Use(CastleStuff.Lamp, new Color32(255, (byte)(96 + 60 * (k % 3)), 36, 255), CastleSeen.Close);
            m.Drum(x + at, 22.1f + 0.1f * (k % 2), 0.1f, 0f, y + 0.25f, y + 0.3f + tall, 4, k * 31f, false);
        }
    }

    void TableAndBenches(float x, float y, float z)
    {
        m.Use(CastleStuff.Planks, new Color32(118, 86, 56, 255), CastleSeen.Close);
        m.Cube(x, y + 0.72f, z, 3.4f, 0.08f, 1f);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Cube(x + s * 1.3f, y, z, 0.12f, 0.72f, 0.8f, CastleMason.Side.Under | CastleMason.Side.Top);
            m.Cube(x, y + 0.42f, z + s * 0.95f, 3f, 0.06f, 0.32f);
            m.Cube(x, y, z + s * 0.95f, 2.4f, 0.42f, 0.08f, CastleMason.Side.Under | CastleMason.Side.Top);
        }
    }

    void Bed(float x, float y, float z, Color32 cloth)
    {
        m.Use(CastleStuff.Planks, new Color32(98, 70, 46, 255), CastleSeen.Close);
        m.Cube(x, y, z, 1.9f, 0.45f, 2.3f, CastleMason.Side.Under);
        foreach (var (u, v) in new[] { (-1f, -1f), (1f, -1f), (-1f, 1f), (1f, 1f) }) m.Cube(x + u * 0.92f, y, z + v * 1.12f, 0.11f, 2.4f, 0.11f, CastleMason.Side.Under);
        m.Use(CastleStuff.Cloth, cloth, CastleSeen.Close);
        m.Cube(x, y + 0.45f, z, 1.8f, 0.2f, 2.15f, CastleMason.Side.Under);
        m.solid = false;
        m.Cube(x, y + 2.38f, z, 2.05f, 0.3f, 2.45f);
        m.solid = true;
    }
}
