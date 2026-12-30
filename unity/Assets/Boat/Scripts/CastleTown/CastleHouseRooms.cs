using UnityEngine;

// What stands in the lord's four halls (#1824): hangings between the doors and a lamp by each, off every way through. The rooms are CastleRoom*'s, each by itself; which of them one may enter is CastleHouseOpen's.
public sealed partial class CastleHouse
{
    static readonly Color32[] Cloths = { new(132, 34, 34, 255), new(36, 58, 104, 255), new(52, 84, 58, 255), new(150, 112, 46, 255) };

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
}
