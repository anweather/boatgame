using System.Collections.Generic;
using UnityEngine;

// Behind the doors of the castle town (#1824): a ground floor that is a room and not a block, for the inn, the baker, the smith and one noble house (each fitted by a CastleRoom of its own), and the shops' shallow insides one looks into over the counter.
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

    const float LooksIn = 11f;

    CastleFit Fitted(string name, float x0, float x1, float z0, float z1, float high)
    {
        var f = new CastleFit(m, plan, folk, name, new Vector3(x0, 0f, z0), new Vector3(x1 - x0, high, z1 - z0));
        f.room.Seen(LooksIn, 1f, 3f);
        return f;
    }

    void InnRoom(float w, float back, float d, float high, bool behind)
    {
        var f = Fitted("the inn", -w + Thick, w - Thick, -back + Thick, d - Thick, high);
        CastleRoomInn.Lay(f, behind ? w * 0.45f - Thick : -1f);
        f.Done();
    }

    void BakeRoom(float w, float back, float d, float high, bool behind)
    {
        var f = Fitted("the bakery", -w + Thick, w - Thick, -back + Thick, d - Thick, high);
        CastleRoomBakery.Lay(f, behind ? w * 0.45f - Thick : -1f);
        f.Done();
    }

    void SmithRoom(float w, float d, float back, float high)
    {
        var f = Fitted("the smithy", -w + 0.5f, w, back, d, high);
        CastleRoomSmithy.Lay(f);
        f.Done();
        f = Fitted("the smith's room", -w + Thick, w - Thick, -d + Thick, back - Thick, high);
        CastleRoomSmithy.Home(f);
        f.Done();
    }

    void NobleRoom(float w, float z0, float z1, float high, List<CastleHole> holes)
    {
        var f = Fitted("a noble house", -w + Thick, w - Thick, z0 + Thick, z1 - Thick, high);
        CastleRoomNoble.Lay(f, holes.ConvertAll(h => (2f * w - h.mid - Thick, h.wide, h.sill, h.high)));
        f.Done();
    }
}
