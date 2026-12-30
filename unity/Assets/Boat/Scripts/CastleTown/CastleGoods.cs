using System.Collections.Generic;
using UnityEngine;

// What the shops of the castle town sell (#1824), each trade by its own shapes: loaves, cabbages and apples in baskets, hams and sausages on a rail, fish on wet boards, bolts of cloth, pots and jugs, boots, candles, buckets. Laid on a counter or a shelf, and large and gilded on the trade's sign.
public enum CastleTrade : byte { Baker, Greens, Butcher, Fish, Cloth, Pots, Shoes, Candles, Wood }

public sealed class CastleGoods
{
    static readonly Color32[] Dyes = { new(150, 50, 44, 255), new(58, 82, 126, 255), new(86, 112, 66, 255), new(196, 150, 70, 255), new(206, 192, 164, 255), new(98, 62, 92, 255) };
    static readonly Color32 Crust = new(178, 118, 60, 255), Wicker = new(156, 122, 76, 255), Clay = new(168, 98, 66, 255);

    readonly CastleMason m;
    readonly int seed;

    public CastleGoods(CastleMason mason, int seed)
    {
        m = mason;
        this.seed = seed;
    }

    float Dice(int k, int l) => Seeded.Unit(seed, k, l);

    void Round(Vector3 at, float wide, float high, int sides = 6)
    {
        m.Loft(new[] { at + Vector3.up * high * 0.1f, at + Vector3.up * high * 0.5f, at + Vector3.up * high * 0.94f }, new[] { V(wide * 0.75f), V(wide), V(wide * 0.4f) }, sides, false);
        m.Loft(new[] { at + Vector3.up * high * 0.94f, at + Vector3.up * high }, new[] { V(wide * 0.4f), V(0.004f) }, sides, false);
    }

    static Vector2 V(float r) => new(r, r);

    void Tube(Vector3 a, Vector3 b, float r, float middle, int sides = 5) => m.Loft(new[] { a, Vector3.Lerp(a, b, 0.28f), Vector3.Lerp(a, b, 0.72f), b }, new[] { V(r * 0.4f), V(middle), V(middle), V(r * 0.4f) }, sides, false);

    public void Basket(Vector3 at, float r, float high)
    {
        m.Use(CastleStuff.Straw, Wicker, r > 0.19f ? CastleSeen.Close : CastleSeen.Hand);
        m.Drum(at.x, at.z, r * 0.8f, r, at.y, at.y + high, 7, 0f, false);
        m.seen = CastleSeen.Hand;
        m.Drum(at.x, at.z, r * 1.06f, r * 1.06f, at.y + high - 0.03f, at.y + high + 0.02f, 9, 0f, false);
        m.Use(CastleStuff.Straw, new Color32(88, 66, 42, 255), CastleSeen.Hand);
        m.Drum(at.x, at.z, r * 0.95f, r * 0.95f, at.y + high * 0.6f, at.y + high * 0.65f, 9);
    }

    void Bread(Vector3 at, Vector3 along, float d)
    {
        m.Use(CastleStuff.Straw, d < 0.6f ? Crust : new Color32(202, 152, 86, 255), CastleSeen.Hand);
        if (d < 0.5f)
            for (int n = 0; n < 3; n++) Round(at + along * (n - 1) * 0.13f + Vector3.up * (n == 1 ? 0.07f : 0f), 0.1f, 0.12f);
        else
            for (int n = 0; n < 3; n++) Tube(at + along * (n - 1) * 0.11f + new Vector3(0f, 0.05f, 0f) - Across(along) * 0.18f, at + along * (n - 1) * 0.11f + new Vector3(0f, 0.05f, 0f) + Across(along) * 0.18f, 0.05f, 0.06f);
    }

    void Greens(Vector3 at, float d)
    {
        Basket(at, 0.17f, 0.15f);
        m.Use(CastleStuff.Leaf, new[] { new Color32(118, 150, 74, 255), new Color32(176, 54, 40, 255), new Color32(206, 120, 48, 255), new Color32(184, 168, 84, 255), new Color32(112, 66, 96, 255) }[(int)(d * 5f) % 5], CastleSeen.Hand);
        for (int n = 0; n < 6; n++)
        {
            Vector2 r = CastleMason.Round(n == 5 ? 0f : 0.095f, n * 72f + d * 90f);
            Round(at + new Vector3(r.x, n == 5 ? 0.17f : 0.12f, r.y), 0.065f, 0.11f, 5);
        }
    }

    public void One(CastleTrade trade, Vector3 at, Vector3 along, int k)
    {
        bool was = m.solid;
        m.solid = false;
        float d = Dice(k, 1);
        if (trade != CastleTrade.Candles)
        {
            m.Use(CastleStuff.Hide, Afar(trade, k), CastleSeen.Close);
            m.Box(at.x - 0.13f, at.x + 0.13f, at.y, at.y + 0.075f, at.z - 0.1f, at.z + 0.1f, CastleMason.Side.Under | CastleMason.Side.Back);
        }
        switch (trade)
        {
            case CastleTrade.Baker:
                Bread(at, along, d);
                break;
            case CastleTrade.Greens:
                Greens(at, d);
                break;
            case CastleTrade.Fish:
                m.Use(CastleStuff.Hide, d < 0.6f ? new Color32(136, 150, 158, 255) : new Color32(176, 122, 100, 255), CastleSeen.Hand);
                for (int n = 0; n < 4; n++) Fish(at + along * (n - 1.5f) * 0.1f - Across(along) * 0.17f + Vector3.up * 0.035f, at + along * ((n - 1.5f) * 0.1f + 0.04f) + Across(along) * 0.17f + Vector3.up * 0.035f, 1f);
                break;
            case CastleTrade.Cloth:
                for (int n = 0; n < 3; n++)
                {
                    m.Use(CastleStuff.Cloth, Dyes[(k + n * 2 + (int)(d * 6f)) % 6], CastleSeen.Hand);
                    Vector3 c = at + along * (n - 1) * 0.12f + Vector3.up * 0.07f;
                    m.Loft(new[] { c - Across(along) * 0.24f, c + Across(along) * 0.24f }, new[] { V(0.062f), V(0.062f) }, 7);
                }
                break;
            case CastleTrade.Pots:
                m.Use(CastleStuff.Hide, d < 0.5f ? Clay : d < 0.8f ? new Color32(96, 116, 88, 255) : new Color32(190, 170, 134, 255), CastleSeen.Hand);
                Pot(at, 0.75f + 0.5f * d);
                if (d < 0.6f) Pot(at + along * 0.2f, 0.5f + 0.3f * d);
                break;
            case CastleTrade.Shoes:
                m.Use(CastleStuff.Hide, d < 0.6f ? new Color32(94, 58, 38, 255) : new Color32(56, 44, 38, 255), CastleSeen.Hand);
                for (int s = -1; s <= 1; s += 2) Boot(at + along * s * 0.06f, Across(along), 1f, d > 0.45f);
                break;
            case CastleTrade.Candles:
                m.Use(CastleStuff.Cloth, new Color32(226, 210, 170, 255), CastleSeen.Hand);
                for (int n = 0; n < 7; n++) m.Drum(at.x + along.x * (n - 3) * 0.05f, at.z + along.z * (n - 3) * 0.05f + (n % 2) * 0.05f, 0.016f, 0.012f, at.y, at.y + 0.14f + 0.1f * Dice(k, n), 5);
                break;
            case CastleTrade.Butcher:
                m.Use(CastleStuff.Hide, new Color32(168, 78, 66, 255), CastleSeen.Hand);
                Tube(at + Vector3.up * 0.07f - Across(along) * 0.15f, at + Vector3.up * 0.06f + Across(along) * 0.12f, 0.05f, 0.09f);
                break;
            default:
                m.Use(CastleStuff.Planks, new Color32(158, 122, 78, 255), CastleSeen.Hand);
                if (d < 0.5f) m.Drum(at.x, at.z, 0.11f, 0.14f, at.y, at.y + 0.22f, 9, 0f, false);
                else m.Loft(new[] { at + Vector3.up * 0.02f, at + Vector3.up * 0.05f, at + Vector3.up * 0.1f }, new[] { V(0.06f), V(0.14f), V(0.17f) }, 9, false);
                break;
        }
        m.solid = was;
    }

    Color32 Afar(CastleTrade trade, int k) => trade switch
    {
        CastleTrade.Baker => Crust,
        CastleTrade.Greens => k % 3 == 0 ? new Color32(166, 60, 44, 255) : new Color32(124, 142, 74, 255),
        CastleTrade.Fish => new Color32(138, 146, 150, 255),
        CastleTrade.Cloth => Dyes[k % 6],
        CastleTrade.Pots => Clay,
        CastleTrade.Butcher => new Color32(160, 82, 68, 255),
        _ => new Color32(132, 96, 62, 255),
    };

    static Vector3 Across(Vector3 along) => new(-along.z, 0f, along.x);

    void Fish(Vector3 a, Vector3 b, float size)
    {
        Vector3 way = (b - a).normalized, side = Vector3.Cross(Vector3.up, way);
        m.Loft(new[] { a, Vector3.Lerp(a, b, 0.25f), Vector3.Lerp(a, b, 0.55f), Vector3.Lerp(a, b, 0.86f) }, new[] { new Vector2(0.012f, 0.015f) * size, new Vector2(0.035f, 0.028f) * size, new Vector2(0.03f, 0.024f) * size, new Vector2(0.008f, 0.008f) * size }, 6);
        m.Three(Vector3.Lerp(a, b, 0.84f), b + side * 0.04f * size, b - side * 0.04f * size);
    }

    void Pot(Vector3 at, float size)
    {
        float r = 0.11f * size, h = 0.26f * size;
        m.Loft(new[] { at, at + Vector3.up * h * 0.35f, at + Vector3.up * h * 0.7f, at + Vector3.up * h * 0.86f, at + Vector3.up * h }, new[] { V(r * 0.55f), V(r), V(r * 0.75f), V(r * 0.42f), V(r * 0.6f) }, 7, false);
    }

    void Boot(Vector3 at, Vector3 ahead, float size, bool tall)
    {
        m.Loft(new[] { at + Vector3.up * 0.045f * size - ahead * 0.06f * size, at + Vector3.up * 0.045f * size + ahead * 0.05f * size, at + Vector3.up * 0.03f * size + ahead * 0.15f * size }, new[] { new Vector2(0.036f, 0.045f) * size, new Vector2(0.044f, 0.042f) * size, new Vector2(0.03f, 0.024f) * size }, 7);
        m.Loft(new[] { at + Vector3.up * 0.05f * size - ahead * 0.03f * size, at + Vector3.up * (tall ? 0.28f : 0.13f) * size - ahead * 0.035f * size }, new[] { V(0.04f * size), V(0.05f * size) }, 7, false);
    }

    public void Hung(CastleTrade trade, Vector3 at, int k)
    {
        bool was = m.solid;
        m.solid = false;
        float d = Dice(k, 5);
        if (trade == CastleTrade.Butcher)
        {
            m.Use(CastleStuff.Hide, d < 0.5f ? new Color32(150, 74, 58, 255) : new Color32(186, 128, 96, 255), CastleSeen.Hand);
            if (d < 0.65f) m.Loft(new[] { at, at + Vector3.down * 0.14f, at + Vector3.down * 0.34f, at + Vector3.down * 0.46f }, new[] { V(0.02f), V(0.05f), V(0.1f), V(0.05f) }, 7);
            else
                for (int n = 0; n < 4; n++) Tube(at + Vector3.down * (n * 0.12f), at + Vector3.down * (n * 0.12f + 0.115f), 0.02f, 0.03f, 6);
        }
        else if (trade == CastleTrade.Fish)
        {
            m.Use(CastleStuff.Hide, new Color32(176, 144, 96, 255), CastleSeen.Hand);
            Fish(at + Vector3.down * 0.34f, at, 1.2f);
        }
        else if (trade == CastleTrade.Cloth)
        {
            m.Use(CastleStuff.Cloth, Dyes[(k * 5 + 1) % 6], CastleSeen.Hand);
            m.wear = CastleWalls.Blown(m.At(at), 2.4f);
            m.Quad(at + new Vector3(-0.2f, 0f, 0f), at + new Vector3(0.2f, 0f, 0f), at + new Vector3(0.2f, -0.62f, 0f), at + new Vector3(-0.2f, -0.62f, 0f));
            m.wear = null;
        }
        else if (trade == CastleTrade.Shoes)
        {
            m.Use(CastleStuff.Hide, new Color32(92, 58, 38, 255), CastleSeen.Hand);
            Boot(at + Vector3.down * 0.3f, new Vector3(0f, 0f, 1f), 1f, true);
        }
        else if (trade is CastleTrade.Pots or CastleTrade.Wood)
        {
            m.Use(CastleStuff.Hide, trade == CastleTrade.Pots ? Clay : new Color32(150, 114, 72, 255), CastleSeen.Hand);
            Pot(at + Vector3.down * 0.28f, 0.9f);
        }
        else if (trade == CastleTrade.Greens)
        {
            m.Use(CastleStuff.Leaf, new Color32(200, 170, 110, 255), CastleSeen.Hand);
            for (int n = 0; n < 5; n++) Round(at + new Vector3(0.03f * (n % 2 * 2 - 1), -0.12f - n * 0.075f, 0f), 0.045f, 0.08f, 6);
        }
        else One(trade, at + Vector3.down * 0.2f, Vector3.right, k);
        m.solid = was;
    }

    public void Sign(CastleTrade trade, Vector3 at)
    {
        bool was = m.solid;
        m.solid = false;
        var gilt = new Color32(206, 164, 84, 255);
        m.Use(CastleStuff.Hide, gilt, CastleSeen.Hand);
        Vector3 ahead = new(0f, 0f, 1f);
        if (trade == CastleTrade.Shoes) Boot(at + new Vector3(0f, -0.22f, -0.1f), ahead, 1.7f, true);
        else if (trade == CastleTrade.Fish) Fish(at - ahead * 0.38f, at + ahead * 0.38f, 3f);
        else if (trade == CastleTrade.Pots) Pot(at + Vector3.down * 0.22f, 1.7f);
        else if (trade == CastleTrade.Baker) Tube(at - ahead * 0.32f, at + ahead * 0.32f, 0.08f, 0.13f, 9);
        else if (trade == CastleTrade.Cloth)
        {
            for (int s = -1; s <= 1; s += 2) m.Beam(at + new Vector3(0f, -0.3f * s, -0.24f), at + new Vector3(0f, 0.3f * s, 0.2f), 0.035f, 0.05f);
        }
        else if (trade == CastleTrade.Butcher) m.Loft(new[] { at - ahead * 0.32f, at - ahead * 0.1f, at + ahead * 0.2f, at + ahead * 0.34f }, new[] { V(0.03f), V(0.08f), V(0.17f), V(0.1f) }, 9);
        else Round(at + Vector3.down * 0.18f, 0.2f, 0.36f, 9);
        m.solid = was;
    }
}
