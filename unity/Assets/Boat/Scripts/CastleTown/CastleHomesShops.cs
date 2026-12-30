using System.Collections.Generic;
using UnityEngine;

// The ground floors of the castle town's houses along the streets (#1824): a shop open over its counter with its goods and awning, a passage to the alley, the rooms of the inn and the baker, and the signs hung out.
public sealed partial class CastleHomes
{
    CastleTrade Trade => plot.use == CastlePlan.Use.Bakery ? CastleTrade.Baker : plot.use == CastlePlan.Use.Cooper ? CastleTrade.Wood : (CastleTrade)((int)(Dice(24) * 9f) % 9);

    void GroundFloor(float w, float d, float back, float low, float first, bool shop, Color32 paint)
    {
        bool doorFirst = Dice(21) < 0.5f, sells = shop && plot.passage == null && w > 2.2f;
        void Walls(float x0, float x1)
        {
            m.Use(CastleStuff.Rubble, FootStone);
            m.Box(x0, x1, low, first, -back, d, CastleMason.Side.Under | CastleMason.Side.Top | (sells ? CastleMason.Side.Front : CastleMason.Side.None));
        }
        float left = -w, right = w;
        if (plot.passage is { } way)
        {
            const float half = 1.35f, high = 2.75f;
            Walls(-w, way - half);
            Walls(way + half, w);
            m.indoors = true;
            m.Use(CastleStuff.Planks, new Color32(98, 74, 52, 255), CastleSeen.Wide);
            m.Box(way - half, way + half, high, high + 0.2f, -back, d);
            m.Use(CastleStuff.Timber, Pick(Timbers, 16), CastleSeen.Close);
            for (float z = -back + 0.4f; z < d; z += 1.1f) m.Box(way - half, way + half, high - 0.2f, high, z - 0.1f, z + 0.1f, CastleMason.Side.Top | CastleMason.Side.Ends);
            m.indoors = false;
            m.Use(CastleStuff.Rubble, FootStone);
            m.Box(way - half, way + half, high + 0.02f, first, d - 0.25f, d, CastleMason.Side.Ends | CastleMason.Side.Top);
            m.Box(way - half, way + half, high + 0.02f, first, -back, -back + 0.25f, CastleMason.Side.Ends | CastleMason.Side.Top);
            m.Use(CastleStuff.Timber, Pick(Timbers, 16), CastleSeen.Close);
            foreach (float z in new[] { d + 0.02f, -back - 0.02f })
                for (int s = -1; s <= 1; s += 2) m.Beam(new Vector3(way + s * half, high - 0.75f, z), new Vector3(way + s * (half - 0.7f), high - 0.02f, z), 0.16f, 0.16f);
            if (way < 0f) left = way + half;
            else right = way - half;
        }
        else Walls(-w, w);
        var face = new CastleFront(m, new Vector2(right, d), new Vector2(left, d));
        float wide = right - left;
        if (sells)
        {
            float u0 = doorFirst ? 1.9f : 0.5f, u1 = doorFirst ? wide - 0.5f : wide - 1.9f;
            m.Use(CastleStuff.Rubble, FootStone);
            face.Flat(0f, u0, low, first);
            face.Flat(u1, wide, low, first);
            face.Flat(u0, u1, low, 0.85f);
            face.Flat(u0, u1, 2.45f, first);
        }
        float door = doorFirst ? 0.95f : wide - 0.95f;
        if (wide > 2f) face.Door(door, 0f, 1.05f, 2.15f, paint, true);
        if (shop && wide > 4f) Stall(face, doorFirst ? 1.9f : 0.5f, doorFirst ? wide - 0.5f : wide - 1.9f, first);
        else if (wide > 3.4f) face.Window(doorFirst ? wide - 1.4f : 1.4f, 1f, 2.2f, 1.15f, paint, true, true);
        var rear = new CastleFront(m, new Vector2(-w, -back), new Vector2(w, -back));
        if (plot.passage == null && Open(-w * 0.45f, -back))
        {
            rear.Door(w * 0.55f, 0f, 1f, 2.05f, paint, true);
            rear.Window(w * 1.45f, 1f, 2.1f, 0.9f, paint, true, true);
        }
    }

    void Stall(CastleFront face, float from, float to, float first)
    {
        bool was = m.solid;
        m.solid = false;
        if (plot.use == CastlePlan.Use.Bakery) { }
        else if (plot.passage == null && to - from > 0.5f)
        {
            m.Use(CastleStuff.Iron, new Color32(46, 38, 32, 255), CastleSeen.Distant);
            face.Flat(from, to, 0.85f, 2.45f, 0.02f);
            Recess(face, from, to, 0.85f, 2.45f, Trade);
            Keeper(face.P(Mathf.Lerp(from, to, 0.3f + 0.4f * Dice(26)), 0f, -0.42f));
        }
        else
        {
            m.Use(CastleStuff.Iron, new Color32(46, 38, 32, 255), CastleSeen.Wide);
            face.Flat(from, to, 0.85f, 2.45f, 0.02f);
        }
        m.Use(CastleStuff.Timber, Pick(Timbers, 16), CastleSeen.Close);
        face.Proud(from - 0.12f, to + 0.12f, 2.45f, 2.68f, 0f, 0.12f);
        face.Proud(from - 0.14f, from, 0.8f, 2.45f, 0f, 0.1f);
        face.Proud(to, to + 0.14f, 0.8f, 2.45f, 0f, 0.1f);
        m.solid = was;
        m.Use(CastleStuff.Planks, new Color32(124, 96, 64, 255), CastleSeen.Close);
        face.Proud(from, to, 0.78f, 0.86f, 0f, 0.55f);
        m.solid = false;
        for (float u = from + 0.15f; u < to; u += to - from - 0.3f) m.Beam(face.P(u, 0.05f, 0.05f), face.P(u, 0.78f, 0.5f), 0.08f, 0.08f);
        Goods(face, from, to);
        Color32 one = Pick(Awnings, 23), two = new(226, 214, 190, 255);
        int stripes = Mathf.Max(3, Mathf.RoundToInt((to - from) / 0.5f));
        for (int k = 0; k < stripes; k++)
        {
            float u = Mathf.Lerp(from - 0.1f, to + 0.1f, k / (float)stripes), v = Mathf.Lerp(from - 0.1f, to + 0.1f, (k + 1f) / stripes);
            m.Use(CastleStuff.Cloth, k % 2 == 0 ? one : two, CastleSeen.Wide);
            m.Quad(face.P(u, first - 0.2f, 0.06f), face.P(v, first - 0.2f, 0.06f), face.P(v, 2.35f, 1.15f), face.P(u, 2.35f, 1.15f));
            m.seen = CastleSeen.Close;
            m.Quad(face.P(u, 2.35f, 1.15f), face.P(v, 2.35f, 1.15f), face.P(v, 2.14f, 1.15f), face.P(u, 2.14f, 1.15f));
        }
        m.solid = was;
    }

    static readonly string[] Keeping = { "talking, standing", "hands on the hips, standing", "listening, standing", "hailing, standing" };

    void Keeper(Vector3 at) => folk.Within(m, CastleFolk.Shop, at, 24f * (Dice(27) - 0.5f), Dice(28) < 0.55f ? CastleRole.Woman : CastleRole.Man, Keeping[(int)(Dice(29) * 3.99f)], 6.9f, 19.4f);

    void Goods(CastleFront face, float from, float to)
    {
        var goods = new CastleGoods(m, plot.seed);
        Vector3 along = (face.P(1f, 0f, 0f) - face.P(0f, 0f, 0f)).normalized;
        int k = 0;
        for (float u = from + 0.3f; u < to - 0.2f; u += 0.46f) goods.One(Trade, face.P(u, 0.87f, 0.3f), along, k++);
        if (Trade is CastleTrade.Baker or CastleTrade.Candles) return;
        m.Use(CastleStuff.Timber, Pick(Timbers, 16), CastleSeen.Near);
        m.Beam(face.P(from, 2.34f, 0.32f), face.P(to, 2.34f, 0.32f), 0.05f, 0.05f);
        for (float u = from + 0.35f; u < to - 0.2f; u += 0.5f)
            if (Seeded.Unit(plot.seed, k++, 9) < 0.7f) goods.Hung(Trade, face.P(u, 2.3f, 0.32f), k);
    }

    void RoomFloor(float w, float d, float back, float low, float first, Color32 paint)
    {
        bool inn = plot.use == CastlePlan.Use.Inn;
        float wide = w * 2f, door = inn ? w : 0.95f;
        var front = new List<CastleHole> { Gap(door, 1.1f, 0f, 2.15f) };
        var panes = new List<float>();
        if (inn)
            foreach (float u in new[] { w - 5f, w - 2.7f, w + 2.7f, w + 5f }) panes.Add(u);
        else front.Add(Gap((1.9f + wide - 0.5f) * 0.5f, wide - 2.4f, 0.85f, 1.6f));
        foreach (float u in panes) front.Add(Gap(u, 1.15f, 1f, 1.2f));
        bool out_ = Open(w * 0.55f - w, -back);
        var rear = new List<CastleHole>();
        if (out_) rear.Add(Gap(w * 0.45f, 1f, 0f, 2.05f));
        Hollow(-w, w, -back, d, low, first, CastleStuff.Rubble, FootStone, front, rear);
        var face = new CastleFront(m, new Vector2(w, d), new Vector2(-w, d));
        OpenDoor(face, door, 1.1f, 2.15f, paint, true);
        foreach (float u in panes)
        {
            face.Window(u, 1f, 2.2f, 1.15f, paint, true, true);
            Daylit(face, u, 1.15f, 1f, 1.2f);
        }
        if (out_) OpenDoor(new CastleFront(m, new Vector2(-w, -back), new Vector2(w, -back)), w * 0.45f, 1f, 2.05f, paint, true);
        if (inn) InnRoom(w, back, d, first);
        else
        {
            Stall(face, 1.9f, wide - 0.5f, first);
            BakeRoom(w, back, d, first);
        }
    }

    void Sign(float w, float z, float first, Color32 paint)
    {
        bool was = m.solid;
        m.solid = false;
        float x = w * (Dice(51) < 0.5f ? -0.8f : 0.8f);
        m.Use(CastleStuff.Iron, new Color32(44, 40, 38, 255), CastleSeen.Close);
        m.Beam(new Vector3(x, first + 0.1f, z), new Vector3(x, first + 0.1f, z + 1.5f), 0.05f, 0.05f);
        m.Beam(new Vector3(x, first - 0.5f, z + 0.03f), new Vector3(x, first + 0.1f, z + 0.8f), 0.04f, 0.04f);
        if (plot.use != CastlePlan.Use.Inn && Dice(52) < 0.6f)
        {
            m.Use(CastleStuff.Iron, new Color32(44, 40, 38, 255), CastleSeen.Near);
            m.Beam(new Vector3(x, first + 0.1f, z + 1.1f), new Vector3(x, first - 0.2f, z + 1.1f), 0.02f, 0.02f);
            new CastleGoods(m, plot.seed).Sign(Trade, new Vector3(x, first - 0.32f, z + 1.1f));
            m.solid = was;
            return;
        }
        m.Use(CastleStuff.Planks, paint, CastleSeen.Close);
        m.Box(x - 0.03f, x + 0.03f, first - 0.55f, first + 0.02f, z + 0.8f, z + 1.4f);
        m.Use(CastleStuff.Gilt, new Color32(220, 186, 104, 255), CastleSeen.Near);
        m.Drum(x, z + 1.1f, 0.02f, 0.02f, first - 0.44f, first - 0.1f, 5);
        m.Box(x - 0.045f, x + 0.045f, first - 0.36f, first - 0.18f, z + 0.98f, z + 1.22f);
        m.solid = was;
    }
}
