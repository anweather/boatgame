using System.Collections.Generic;
using UnityEngine;

// Behind the doors of the castle town (#1824): a ground floor that is a room and not a block, for the inn, the baker, the smith and one noble house, and the shops' shallow insides one looks into over the counter.
public sealed partial class CastleHomes
{
    const float Thick = 0.42f;

    static readonly Color32 Lime = new(222, 210, 184, 255), Boarded = new(128, 96, 64, 255);

    void Hollow(float x0, float x1, float z0, float z1, float low, float high, CastleStuff stuff, Color32 stone, List<CastleHole> front, List<CastleHole> rear)
    {
        const CastleMason.Side hid = CastleMason.Side.Under | CastleMason.Side.Top;
        float t = Thick * 0.5f;
        m.Use(stuff, stone);
        m.Box(x0, x1, low, 0.001f, z0, z1, hid);
        m.insideDark = true;
        front.Sort((a, b) => a.mid.CompareTo(b.mid));
        rear.Sort((a, b) => a.mid.CompareTo(b.mid));
        void Side(Vector2 a, Vector2 b, List<CastleHole> holes)
        {
            m.Use(stuff, stone);
            m.Wall(a, b, 0f, high, Thick, holes, hid | CastleMason.Side.Ends);
        }
        Side(new Vector2(x1, z1 - t), new Vector2(x0, z1 - t), front);
        Side(new Vector2(x0, z0 + t), new Vector2(x1, z0 + t), rear);
        Side(new Vector2(x1 - t, z0), new Vector2(x1 - t, z1), null);
        Side(new Vector2(x0 + t, z1), new Vector2(x0 + t, z0), null);
        m.insideDark = false;
        m.indoors = true;
        m.solid = false;
        m.Use(CastleStuff.Plaster, Lime, CastleSeen.Close);
        m.Quad(new Vector3(x1 - Thick - 0.01f, 0f, z0 + Thick), new Vector3(x1 - Thick - 0.01f, high, z0 + Thick), new Vector3(x1 - Thick - 0.01f, high, z1 - Thick), new Vector3(x1 - Thick - 0.01f, 0f, z1 - Thick));
        m.Quad(new Vector3(x0 + Thick + 0.01f, 0f, z1 - Thick), new Vector3(x0 + Thick + 0.01f, high, z1 - Thick), new Vector3(x0 + Thick + 0.01f, high, z0 + Thick), new Vector3(x0 + Thick + 0.01f, 0f, z0 + Thick));
        m.solid = true;
        m.Use(CastleStuff.Boards, Boarded, CastleSeen.Wide);
        m.Quad(new Vector3(x0, 0f, z0), new Vector3(x0, 0f, z1), new Vector3(x1, 0f, z1), new Vector3(x1, 0f, z0));
        m.Use(CastleStuff.Planks, new Color32(150, 118, 82, 255), CastleSeen.Close);
        m.Quad(new Vector3(x0, high, z0), new Vector3(x1, high, z0), new Vector3(x1, high, z1), new Vector3(x0, high, z1));
        m.Use(CastleStuff.Timber, Pick(Timbers, 16), CastleSeen.Close);
        for (float x = x0 + 0.9f; x < x1 - 0.5f; x += 1.15f) m.Box(x - 0.09f, x + 0.09f, high - 0.22f, high, z0 + Thick, z1 - Thick, CastleMason.Side.Top | CastleMason.Side.Back | CastleMason.Side.Front);
        m.indoors = false;
    }

    static CastleHole Gap(float mid, float wide, float sill, float high) => new(mid, wide, sill, high, CastleHoleFill.Open, false, true);

    void OpenDoor(CastleFront face, float u, float wide, float high, Color32 leaf, bool stone)
    {
        bool was = m.solid;
        float half = wide * 0.5f;
        m.solid = false;
        m.Use(CastleStuff.Planks, leaf, CastleSeen.Close);
        Vector3 hinge = face.P(u - half + 0.04f, 0.02f, -Thick), tip = face.P(u - half + 0.18f, 0.02f, -Thick - wide * 0.94f);
        m.Beam(new Vector3(hinge.x, high * 0.5f, hinge.z), new Vector3(tip.x, high * 0.5f, tip.z), 0.06f, high - 0.04f);
        m.Use(stone ? CastleStuff.Ashlar : CastleStuff.Timber, stone ? new Color32(214, 204, 184, 255) : new Color32(78, 58, 42, 255), CastleSeen.Close);
        face.Proud(u - half - 0.15f, u - half, 0f, high, 0f, 0.1f);
        face.Proud(u + half, u + half + 0.15f, 0f, high, 0f, 0.1f);
        face.Proud(u - half - 0.2f, u + half + 0.2f, high, high + 0.2f, 0f, 0.13f);
        m.solid = was;
        m.Use(CastleStuff.Ashlar, new Color32(158, 150, 132, 255), CastleSeen.Close);
        face.Threshold(u, half + 0.1f, 0f);
    }

    void Recess(CastleFront face, float from, float to, float low, float high, CastleTrade trade)
    {
        const float deep = 1.5f;
        bool was = m.solid;
        m.solid = false;
        m.indoors = true;
        m.Use(CastleStuff.Plaster, new Color32(178, 158, 128, 255), CastleSeen.Close);
        m.Quad(face.P(from, low, -deep), face.P(to, low, -deep), face.P(to, high, -deep), face.P(from, high, -deep));
        foreach (float u in new[] { from, to }) m.Quad(face.P(u, low, 0f), face.P(u, low, -deep), face.P(u, high, -deep), face.P(u, high, 0f));
        m.Use(CastleStuff.Planks, new Color32(120, 92, 62, 255), CastleSeen.Close);
        m.Quad(face.P(from, high, 0f), face.P(from, high, -deep), face.P(to, high, -deep), face.P(to, high, 0f));
        m.Quad(face.P(from, low, 0f), face.P(to, low, 0f), face.P(to, low, -deep), face.P(from, low, -deep));
        things.Lantern(face.P((from + to) * 0.5f, high - 0.42f, -deep * 0.45f));
        var goods = new CastleGoods(m, plot.seed + 3);
        Vector3 along = (face.P(1f, 0f, 0f) - face.P(0f, 0f, 0f)).normalized;
        for (int shelf = 0; shelf < 2; shelf++)
        {
            float y = low + 0.42f + shelf * 0.52f;
            m.Use(CastleStuff.Planks, new Color32(132, 102, 70, 255), CastleSeen.Close);
            face.Proud(from, to, y - 0.04f, y, -deep, -deep + 0.34f);
            int k = 0;
            for (float u = from + 0.28f; u < to - 0.2f; u += 0.44f)
                if (Seeded.Unit(plot.seed, k++, 40 + shelf) < 0.86f) goods.One(trade, face.P(u, y, -deep + 0.18f), along, k + shelf * 20);
        }
        m.indoors = false;
        m.solid = was;
    }

    void Daylit(CastleFront face, float u, float wide, float sill, float high)
    {
        bool was = m.solid;
        (m.solid, m.indoors) = (false, true);
        const float back = -0.1f, bar = 0.035f;
        float p = u - wide * 0.5f, q = u + wide * 0.5f;
        m.Use(CastleStuff.Lamp, new Color32(112, 134, 142, 255), CastleSeen.Close);
        m.Quad(face.P(p, sill, back), face.P(q, sill, back), face.P(q, sill + high, back), face.P(p, sill + high, back));
        m.Use(CastleStuff.Iron, new Color32(40, 38, 38, 255), CastleSeen.Close);
        for (int k = 0; k <= 4; k++)
        {
            float x = Mathf.Lerp(p, q, k / 4f);
            m.Quad(face.P(x - bar, sill, back - 0.02f), face.P(x + bar, sill, back - 0.02f), face.P(x + bar, sill + high, back - 0.02f), face.P(x - bar, sill + high, back - 0.02f));
        }
        for (int k = 0; k <= 5; k++)
        {
            float y = Mathf.Lerp(sill, sill + high, k / 5f);
            m.Quad(face.P(p, y - bar, back - 0.02f), face.P(q, y - bar, back - 0.02f), face.P(q, y + bar, back - 0.02f), face.P(p, y + bar, back - 0.02f));
        }
        (m.solid, m.indoors) = (was, false);
    }

    void Table(float x, float z, float half, bool cups = true)
    {
        m.Use(CastleStuff.Planks, new Color32(124, 90, 58, 255), CastleSeen.Close);
        m.Cube(x, 0.7f, z, half * 2f, 0.07f, 0.85f);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Cube(x + s * (half - 0.25f), 0f, z, 0.1f, 0.7f, 0.6f, CastleMason.Side.Under | CastleMason.Side.Top);
            m.Cube(x, 0.4f, z + s * 0.72f, half * 1.9f, 0.05f, 0.28f);
            for (int e = -1; e <= 1; e += 2) m.Cube(x + e * (half - 0.3f), 0f, z + s * 0.72f, 0.08f, 0.4f, 0.24f, CastleMason.Side.Under | CastleMason.Side.Top);
        }
        if (!cups) return;
        m.solid = false;
        for (int k = 0; k < 4; k++)
        {
            m.Use(CastleStuff.Hide, k % 2 == 0 ? new Color32(150, 112, 70, 255) : new Color32(168, 98, 66, 255), CastleSeen.Near);
            m.Drum(x - half + 0.4f + k * (half * 2f - 0.8f) / 3f, z + 0.18f * (k % 2 * 2 - 1), 0.045f, 0.05f, 0.77f, 0.89f, 7);
        }
        m.solid = true;
    }

    void Fire(float x, float z, float high, bool oven)
    {
        m.Use(CastleStuff.Rubble, new Color32(150, 128, 106, 255), CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2) m.Box(x + s * 1.05f - 0.22f, x + s * 1.05f + 0.22f, 0f, 1.35f, z, z + 0.9f, CastleMason.Side.Under);
        m.Box(x - 1.4f, x + 1.4f, 1.35f, 1.62f, z, z + 1f);
        m.Pavilion(x - 1.3f, x + 1.3f, z, z + 0.95f, 1.62f, high, 0.45f, 0.3f);
        m.Box(x - 0.83f, x + 0.83f, 0f, oven ? 0.75f : 0.16f, z, z + 0.86f, CastleMason.Side.Under);
        m.solid = false;
        m.Use(CastleStuff.Iron, new Color32(24, 20, 18, 255), CastleSeen.Close);
        m.Quad(new Vector3(x - 0.83f, 0.1f, z + 0.12f), new Vector3(x - 0.83f, 1.35f, z + 0.12f), new Vector3(x + 0.83f, 1.35f, z + 0.12f), new Vector3(x + 0.83f, 0.1f, z + 0.12f));
        float y = oven ? 0.78f : 0.2f;
        Burning(x, y, z + 0.44f);
        m.solid = true;
    }

    void Burning(float x, float y, float z)
    {
        m.Use(CastleStuff.Timber, new Color32(52, 38, 30, 255), CastleSeen.Close);
        for (int k = 0; k < 4; k++) m.Beam(new Vector3(x - 0.5f + 0.1f * k, y + 0.06f + 0.05f * (k % 2), z - 0.16f + 0.1f * k), new Vector3(x + 0.42f + 0.05f * k, y + 0.12f - 0.05f * (k % 2), z + 0.14f - 0.09f * k), 0.11f, 0.11f);
        m.Use(CastleStuff.Lamp, new Color32(214, 34, 6, 255), CastleSeen.Close);
        for (int k = 0; k < 9; k++) m.Cube(x - 0.44f + 0.11f * k, y + 0.015f, z - 0.12f + 0.24f * Seeded.Unit(k, 4), 0.09f, 0.05f, 0.08f, CastleMason.Side.Under);
        for (int k = 0; k < 11; k++)
        {
            float u = Seeded.Unit(k, 5) * 2f - 1f, tall = (0.2f + 0.34f * Seeded.Unit(k, 6)) * (1.2f - 0.6f * Mathf.Abs(u)), lean = 0.14f * (Seeded.Unit(k, 7) - 0.5f), wide = 0.05f + 0.035f * Seeded.Unit(k, 8);
            bool heart = k % 3 == 0;
            m.Use(CastleStuff.Lamp, heart ? new Color32(238, 74, 10, 255) : new Color32(222, 44, 6, 255), CastleSeen.Close);
            Vector3 foot = new(x + u * 0.42f, y + 0.08f, z - 0.1f + 0.2f * Seeded.Unit(k, 9));
            m.Loft(new[] { foot, foot + new Vector3(lean, tall * 0.35f, 0f), foot + new Vector3(-lean * 0.4f, tall * 0.7f, 0.02f), foot + new Vector3(lean * 1.4f, tall * (heart ? 0.8f : 1f), 0f) },
                new[] { new Vector2(wide * 0.7f, wide * 0.5f), new Vector2(wide, wide * 0.7f), new Vector2(wide * 0.55f, wide * 0.4f), new Vector2(0.004f, 0.004f) }, 6, false);
        }
    }

    void Lantern(float x, float y, float z)
    {
        m.solid = false;
        m.Use(CastleStuff.Iron, new Color32(44, 40, 38, 255), CastleSeen.Near);
        m.Beam(new Vector3(x, y + 0.9f, z), new Vector3(x, y + 0.25f, z), 0.02f, 0.02f);
        m.Use(CastleStuff.Lamp, new Color32(255, 200, 118, 255), CastleSeen.Close);
        m.Drum(x, z, 0.07f, 0.1f, y, y + 0.24f, 7, 0f, true, true);
        plan.burning.Add(m.At(x, y - 0.1f, z));
        m.solid = true;
    }

    void Racked(float x, float z, float turn, int many)
    {
        var was = m.Within(x, 0f, z, turn);
        for (int k = 0; k < many; k++)
            for (int row = 0; row < 2; row++)
            {
                float u = (k + 0.5f - many * 0.5f) * 0.82f, y = 0.42f + row * 0.76f;
                m.Use(CastleStuff.Planks, new Color32(140, 104, 66, 255), CastleSeen.Close);
                m.Loft(new[] { new Vector3(u, y, 0.05f), new Vector3(u, y, 0.45f), new Vector3(u, y, 0.85f) }, new[] { new Vector2(0.28f, 0.28f), new Vector2(0.36f, 0.36f), new Vector2(0.28f, 0.28f) }, 10);
                m.Use(CastleStuff.Timber, new Color32(92, 70, 48, 255), CastleSeen.Near);
                m.Box(u - 0.4f, u + 0.4f, y - 0.42f, y - 0.3f, 0.1f, 0.8f);
            }
        m.Set(was);
    }

    void InnRoom(float w, float back, float d, float high)
    {
        m.indoors = true;
        Table(-w * 0.45f, d - 2.2f, 1.3f);
        Table(w * 0.42f, d - 2.6f, 1.2f);
        Table(-w * 0.5f, -back + 3.4f, 1.2f);
        Fire(w * 0.05f, -back + Thick, high, false);
        Racked(w - 2.6f, -back + Thick, 0f, 3);
        m.Use(CastleStuff.Planks, new Color32(112, 80, 52, 255), CastleSeen.Close);
        m.Box(w - 4.2f, w - 0.9f, 0f, 1.05f, -back + 2.5f, -back + 3f, CastleMason.Side.Under);
        m.Box(w - 4.3f, w - 0.8f, 1.05f, 1.12f, -back + 2.4f, -back + 3.1f);
        var pots = new CastleGoods(m, plot.seed);
        for (int k = 0; k < 4; k++) pots.One(CastleTrade.Pots, new Vector3(w - 4f + k * 0.8f, 1.12f, -back + 2.75f), Vector3.right, k);
        Lantern(-w * 0.45f, high - 1f, d - 2.2f);
        Lantern(w * 0.42f, high - 1f, d - 2.6f);
        Lantern(w - 2.6f, high - 1f, -back + 3.4f);
        m.indoors = false;
        InnFolk(w, back, d);
    }

    const float Seat = 0.45f - CastleFolk.SeatsAt, Chair = 0.46f - CastleFolk.SeatsAt;

    void InnFolk(float w, float back, float d)
    {
        const string room = "the inn";
        folk.Within(m, room, new Vector3(w - 2.4f, 0f, -back + 1.95f), 0f, CastleRole.Smith, "hands on the hips, standing", 6f, 23.4f);
        folk.Within(m, room, new Vector3(w * 0.05f + 1.1f, 0f, -back + 2.7f), 200f, CastleRole.Woman, "stirring a pot", 6f, 22.5f);
        void Sits(float x, float z, int side, float along, CastleRole role, string act, float from, float to) => folk.Within(m, room, new Vector3(x + along, Seat, z + side * 0.72f), side > 0 ? 180f : 0f, role, act + ", on a seat", from, to);
        float a = -w * 0.45f, b = w * 0.42f, c = -w * 0.5f, za = d - 2.2f, zb = d - 2.6f, zc = -back + 3.4f;
        Sits(a, za, 1, -0.6f, CastleRole.Man, "talking", 11f, 22.6f);
        Sits(a, za, -1, -0.4f, CastleRole.Man, "drinking", 11.2f, 22.4f);
        Sits(a, za, 1, 0.5f, CastleRole.Old, "chin in hand", 10f, 21.8f);
        Sits(a, za, -1, 0.55f, CastleRole.Man, "nodding", 16.5f, 23f);
        Sits(b, zb, -1, 0.1f, CastleRole.Man, "eating", 12f, 21f);
        Sits(b, zb, 1, -0.4f, CastleRole.Woman, "talking", 16.8f, 22f);
        Sits(b, zb, 1, 0.45f, CastleRole.Man, "clapping", 17.2f, 23.2f);
        Sits(c, zc, 1, 0.2f, CastleRole.Man, "drinking", 17.5f, 23.3f);
        Sits(c, zc, -1, -0.5f, CastleRole.Man, "hands on the knees", 17f, 22.9f);
        folk.Within(m, room, new Vector3(w * 0.05f - 0.9f, 0f, -back + 2.35f), 180f, CastleRole.Old, "warming the hands, standing", 9f, 21f);
    }

    void BakeRoom(float w, float back, float d, float high)
    {
        m.indoors = true;
        Fire(-w * 0.2f, -back + Thick, high, true);
        Table(-w * 0.3f, -back + 3.6f, 1.1f, false);
        var goods = new CastleGoods(m, plot.seed + 1);
        for (int k = 0; k < 4; k++) goods.One(CastleTrade.Baker, new Vector3(-w * 0.3f - 0.8f + k * 0.5f, 0.77f, -back + 3.6f), Vector3.right, k);
        m.Use(CastleStuff.Cloth, new Color32(204, 190, 158, 255), CastleSeen.Close);
        foreach (var (x, z) in new[] { (w - 0.9f, -back + 0.95f), (w - 1.5f, -back + 0.9f), (w - 0.95f, -back + 1.6f) }) m.Loft(new[] { new Vector3(x, 0.02f, z), new Vector3(x, 0.3f, z), new Vector3(x, 0.62f, z), new Vector3(x, 0.78f, z) }, new[] { new Vector2(0.26f, 0.22f), new Vector2(0.3f, 0.26f), new Vector2(0.24f, 0.2f), new Vector2(0.08f, 0.07f) }, 8);
        Lantern(0f, high - 1f, d - 1.8f);
        m.indoors = false;
        folk.Within(m, "the bakery", new Vector3(-w * 0.3f, 0f, -back + 3.02f), 0f, CastleRole.Smith, "packing a basket, standing", 3.6f, 18f);
        folk.Within(m, "the bakery", new Vector3(w * 0.42f, 0f, -back + 2.6f), -120f, CastleRole.Child, "listening, standing", 5f, 11f);
    }

    void NobleRoom(float w, float z0, float z1, float high)
    {
        m.indoors = true;
        float mid = (z0 + z1) * 0.5f;
        Fire(-w * 0.45f, z0 + Thick, high, false);
        Table(w * 0.35f, mid, 1.5f);
        m.solid = false;
        m.Use(CastleStuff.Cloth, new Color32(126, 40, 38, 255), CastleSeen.Close);
        m.Box(-w * 0.45f - 1.3f, -w * 0.45f + 1.3f, 0f, 0.015f, z0 + 1.9f, z0 + 3.4f);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Use(CastleStuff.Cloth, s < 0 ? new Color32(44, 66, 104, 255) : new Color32(120, 92, 40, 255), CastleSeen.Close);
            m.Box(s * w * 0.62f - 0.7f + 0.3f, s * w * 0.62f + 0.7f + 0.3f, 1f, 2.9f, z0 + Thick + 0.02f, z0 + Thick + 0.05f);
        }
        m.solid = true;
        m.Use(CastleStuff.Planks, new Color32(92, 62, 40, 255), CastleSeen.Close);
        m.Box(w - Thick - 0.6f, w - Thick, 0f, 1f, mid - 0.9f, mid + 0.9f, CastleMason.Side.Under);
        m.Cube(-w * 0.45f + 1.9f, 0f, z0 + 2.3f, 0.6f, 0.46f, 0.6f);
        m.Cube(-w * 0.45f + 2.17f, 0.46f, z0 + 2.3f, 0.08f, 0.8f, 0.6f);
        new CastleGoods(m, plot.seed).One(CastleTrade.Pots, new Vector3(w - Thick - 0.3f, 1f, mid), Vector3.right, 2);
        Lantern(w * 0.35f, high - 1f, mid);
        Table(-w * 0.12f, z1 - 2.6f, 1.3f);
        m.solid = false;
        for (int k = 0; k < 4; k++)
        {
            float side = k < 2 ? -1f : 1f, x = side * (w - Thick - 0.04f), z = Mathf.Lerp(z0 + 2.4f, z1 - 2.4f, k % 2);
            m.Use(CastleStuff.Cloth, k % 2 == 0 ? new Color32(108, 34, 34, 255) : new Color32(40, 58, 88, 255), CastleSeen.Close);
            m.Box(x - 0.02f, x + 0.02f, 0.9f, 2.9f, z - 0.85f, z + 0.85f);
            m.Use(CastleStuff.Gilt, new Color32(204, 166, 84, 255), CastleSeen.Close);
            m.Box(x - 0.03f, x + 0.03f, 1.02f, 1.1f, z - 0.85f, z + 0.85f);
            m.Box(x - 0.03f, x + 0.03f, 2.68f, 2.76f, z - 0.85f, z + 0.85f);
            m.Box(x - 0.03f, x + 0.03f, 1.62f, 2.18f, z - 0.08f, z + 0.08f);
            m.Box(x - 0.03f, x + 0.03f, 1.84f, 1.98f, z - 0.26f, z + 0.26f);
        }
        m.solid = true;
        m.Use(CastleStuff.Planks, new Color32(84, 58, 38, 255), CastleSeen.Close);
        m.Box(w * 0.2f, w * 0.2f + 1.5f, 0f, 0.62f, z0 + Thick, z0 + Thick + 0.6f, CastleMason.Side.Under);
        m.Use(CastleStuff.Iron, new Color32(44, 40, 38, 255), CastleSeen.Near);
        foreach (float x in new[] { 0.3f, 1.2f }) m.Box(w * 0.2f + x - 0.04f, w * 0.2f + x + 0.04f, 0f, 0.635f, z0 + Thick, z0 + Thick + 0.615f, CastleMason.Side.Under);
        Lantern(-w * 0.12f, high - 1f, z1 - 2.6f);
        m.indoors = false;
        folk.Within(m, "a noble house", new Vector3(-w * 0.45f + 1.9f, Chair, z0 + 2.3f), -90f, CastleRole.Noble, "hands in the lap, on a seat", 9f, 22f);
        folk.Within(m, "a noble house", new Vector3(w * 0.35f - 0.5f, Seat, mid + 0.72f), 180f, CastleRole.Noble, "chin in hand, on a seat", 10f, 21f);
        folk.Within(m, "a noble house", new Vector3(w * 0.1f, 0f, z1 - 4.2f), 60f, CastleRole.Woman, "sweeping", 7f, 19f);
    }

    void SmithRoom(float x0, float x1, float z0, float z1, float high)
    {
        m.indoors = true;
        m.Use(CastleStuff.Planks, new Color32(104, 76, 50, 255), CastleSeen.Close);
        m.Box(x0 + Thick + 0.05f, x0 + Thick + 2f, 0f, 0.42f, z0 + Thick, z0 + Thick + 1f, CastleMason.Side.Under);
        m.Use(CastleStuff.Cloth, new Color32(126, 104, 76, 255), CastleSeen.Close);
        m.Box(x0 + Thick + 0.1f, x0 + Thick + 1.95f, 0.42f, 0.54f, z0 + Thick + 0.04f, z0 + Thick + 0.96f, CastleMason.Side.Under);
        Table((x0 + x1) * 0.5f + 1f, (z0 + z1) * 0.5f - 0.2f, 0.7f);
        Lantern((x0 + x1) * 0.5f, high - 1f, (z0 + z1) * 0.5f);
        m.indoors = false;
        folk.Within(m, "the smithy", new Vector3(-0.9f, 0f, z1 + 2.62f), 180f, CastleRole.Smith, "hammering", 6.5f, 18.5f);
        folk.Within(m, "the smithy", new Vector3(-1.2f, 0f, z1 + 1.1f), -75f, CastleRole.Groom, "hands on the hips, standing", 7f, 18f);
    }
}
