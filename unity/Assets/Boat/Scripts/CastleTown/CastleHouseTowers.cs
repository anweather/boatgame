using System.Collections.Generic;
using UnityEngine;

// The four round towers of the lord's house, what it stands on, and its steps (#1824).
public sealed partial class CastleHouse
{
    const int Sides = 24;
    const float Each = 360f / Sides, TowerIn = TowerOut - TowerThick, Belvedere = 5.6f, ConeHigh = 25.5f, TowerCapped = TowerOut + 0.06f;

    void Tower(int storey, int quarter)
    {
        float y = storey * Storey;
        bool top = storey == Storeys;
        Within(!top);
        m.Use(top ? CastleStuff.Flags : CastleStuff.Boards, top ? new Color32(198, 188, 168, 255) : Oak, top ? CastleSeen.All : CastleSeen.Wide);
        if (top) m.Drum(TowerAt, TowerAt, TowerCapped, TowerCapped, y - Floor, y, Sides, 0f, true, true);
        else if (Open(storey, quarter)) m.Drum(TowerAt, TowerAt, TowerOut - 0.2f, TowerOut - 0.2f, y - Floor, y, Sides, 0f, true, storey > 0);
        else if (Open(storey - 1, quarter)) m.Drum(TowerAt, TowerAt, TowerOut - 0.2f, TowerOut - 0.2f, y - Floor, y, Sides, 0f, false, true);
        Within(false);
        if (top)
        {
            TowerHead(y);
            return;
        }
        for (int k = 0; k < Sides; k++)
        {
            float mid = (k + 0.5f) * Each;
            Vector2 heart = V(TowerAt, TowerAt), a = heart + CastleMason.Round(TowerOut - TowerThick * 0.5f, k * Each), b = heart + CastleMason.Round(TowerOut - TowerThick * 0.5f, (k + 1) * Each);
            float wide = (b - a).magnitude;
            bool within = mid > 172f && mid < 278f, door = k is 13 && Open(storey, quarter), ledge = k is 11 or 18;
            m.insideDark = true;
            m.indoors = within;
            Body(within ? CastleSeen.Close : CastleSeen.Wide);
            CastleHole[] hole = door ? new[] { Door(wide * 0.5f, 1.6f) } : !within && !ledge && k % 2 == 0 ? new[] { new CastleHole(wide * 0.5f, 1.45f, 1.1f, 4.1f, CastleHoleFill.Tall) } : null;
            m.Wall(a, b, y, y + Storey, TowerThick, hole, CastleMason.Side.Under | CastleMason.Side.Top | CastleMason.Side.Ends);
            m.insideDark = m.indoors = false;
            if (within) continue;
            Plain(a, b, y, y + Storey);
            Vector2 p = heart + CastleMason.Round(TowerOut, k * Each), q = heart + CastleMason.Round(TowerOut, (k + 1) * Each);
            Courses(p, q, y, y + Storey);
            if (k % 2 == 1) Pilasters(p, q, y, y + Storey, new[] { 0f }, (q - p).magnitude * 0.5f);
        }
    }

    void Plain(Vector2 a, Vector2 b, float y0, float y1)
    {
        Body(CastleSeen.Sky);
        m.insideSeen = false;
        m.Wall(a, b, y0, y1, 0.1f, null, CastleMason.Side.Under | CastleMason.Side.Top | CastleMason.Side.Ends);
        m.insideSeen = true;
    }

    void TowerHead(float y)
    {
        for (int k = 0; k < Sides; k++)
        {
            float mid = (k + 0.5f) * Each;
            Vector2 heart = V(TowerAt, TowerAt), a = heart + CastleMason.Round(TowerOut - 0.35f, k * Each), b = heart + CastleMason.Round(TowerOut - 0.35f, (k + 1) * Each);
            bool open = mid is > 205f and < 245f;
            if (!open) m.Rail(a, b, y, 1.1f, 0f, 0.4f);
            if (k % 2 != 0) continue;
            m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
            m.Drum(a.x, a.y, 0.42f, 0.36f, y, y + Belvedere - 0.6f, 8, 22.5f, false);
            m.seen = CastleSeen.Sky;
            m.Drum(a.x, a.y, 0.6f, 0.6f, y, y + Belvedere, 4, 45f, false);
            m.seen = CastleSeen.Close;
            m.Drum(a.x, a.y, 0.38f, 0.75f, y + Belvedere - 0.6f, y + Belvedere, 8, 22.5f, false);
        }
        m.Use(CastleStuff.Ashlar, Trim);
        m.Ring(TowerAt, TowerAt, TowerOut - 1f, TowerOut + 0.35f, y + Belvedere, y + Belvedere + 0.9f, Sides);
        m.Ring(TowerAt, TowerAt, TowerOut - 1f, TowerOut + 0.75f, y + Belvedere + 0.9f, y + Belvedere + 1.3f, Sides);
        float eave = y + Belvedere + 1.3f;
        Body(CastleSeen.Sky);
        m.Drum(TowerAt, TowerAt, TowerOut - 0.2f, TowerOut - 0.2f, y, y + 1.1f, Sides, 0f, false);
        m.Use(CastleStuff.Timber, Oak, CastleSeen.All);
        m.Drum(TowerAt, TowerAt, TowerOut - 1f, TowerOut - 1f, y + Belvedere + 0.3f, y + Belvedere + 0.5f, Sides, 0f, false, true);
        m.Use(CastleStuff.Slate, Roof);
        m.Drum(TowerAt, TowerAt, TowerOut + 0.6f, 10.8f, eave, eave + 5.4f, Sides, 0f, false);
        m.Drum(TowerAt, TowerAt, 10.8f, 2f, eave + 5.4f, eave + ConeHigh, Sides, 0f, true);
        for (int k = 0; k < 6; k++) Dormer(k * 60f + 15f, eave + 0.6f, 12.6f, 1.3f, 4f, 2.4f);
        for (int k = 0; k < 6; k++) Dormer(k * 60f + 45f, eave + 9f, 9.3f, 0.75f, 2.2f, 1.4f);
        foreach (float turn in new[] { 0f, 105f, 225f, 330f })
        {
            Vector2 at = V(TowerAt, TowerAt) + CastleMason.Round(9.4f, turn);
            Chimney(at.x, at.y, eave + 4f, eave + ConeHigh * 0.86f);
        }
        m.Use(CastleStuff.Ashlar, Trim);
        m.Drum(TowerAt, TowerAt, 2.1f, 2.1f, eave + ConeHigh - 0.4f, eave + ConeHigh + 0.4f, 12, 0f, true);
        for (int k = 0; k < 6; k++)
        {
            Vector2 at = V(TowerAt, TowerAt) + CastleMason.Round(1.6f, k * 60f);
            m.Drum(at.x, at.y, 0.2f, 0.2f, eave + ConeHigh + 0.4f, eave + ConeHigh + 3.4f, 6, 0f, false);
        }
        m.Drum(TowerAt, TowerAt, 2f, 2.1f, eave + ConeHigh + 3.4f, eave + ConeHigh + 3.9f, 12);
        m.Use(CastleStuff.Slate, Roof);
        m.Drum(TowerAt, TowerAt, 2f, 0f, eave + ConeHigh + 3.9f, eave + ConeHigh + 10.4f, 12);
        Finial(TowerAt, TowerAt, eave + ConeHigh + 10f, 1.9f);
    }

    void Finial(float x, float z, float y, float high)
    {
        m.Use(CastleStuff.Gilt, new Color32(214, 170, 74, 255), CastleSeen.Wide);
        m.Drum(x, z, 0.09f, 0.05f, y, y + high, 5);
        m.Drum(x, z, 0.12f, 0.36f, y + high * 0.42f, y + high * 0.55f, 6, 0f, false);
        m.Drum(x, z, 0.36f, 0.05f, y + high * 0.55f, y + high * 0.72f, 6, 0f, false);
    }

    void Dormer(float turn, float y, float out_, float half, float high, float back)
    {
        Vector2 at = V(TowerAt, TowerAt) + CastleMason.Round(out_, turn);
        var was = m.Within(at.x, y, at.y, turn - 90f);
        Lucarne(half, high, back);
        m.Set(was);
    }

    void Lucarne(float half, float high, float back)
    {
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
        m.Wall(V(half, 0.8f), V(-half, 0.8f), -0.9f, high, 0.5f, new[] { new CastleHole(half, half * 1.15f, 1.3f, high - 1.7f, CastleHoleFill.Window) });
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
        m.Box(-half, -half + 0.3f, -0.9f, high, -back, 0.6f, CastleMason.Side.Under | CastleMason.Side.Back);
        m.Box(half - 0.3f, half, -0.9f, high, -back, 0.6f, CastleMason.Side.Under | CastleMason.Side.Back);
        m.Use(CastleStuff.Slate, Roof, CastleSeen.Wide);
        m.Gable(-half - 0.15f, half + 0.15f, -back - 0.8f, 0.7f, high, half * 2f, 0f, 0.15f, true);
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
        m.GableEnd(-half - 0.3f, half + 0.3f, high, half * 2.4f, 1.05f, true);
        m.GableEnd(-half - 0.3f, half + 0.3f, high, half * 2.4f, 0.75f, false);
        m.seen = CastleSeen.Close;
        m.Drum(0f, 0.9f, 0.16f, 0.02f, high + half * 2.3f, high + half * 2.3f + 1.4f, 4, 45f, false);
        m.Drum(-half - 0.1f, 0.9f, 0.2f, 0.03f, high, high + half * 1.6f, 4, 45f, false);
        m.Drum(half + 0.1f, 0.9f, 0.2f, 0.03f, high, high + half * 1.6f, 4, 45f, false);
    }

    void Foot(int quarter)
    {
        Body();
        m.Box(Octagon, Half + 0.25f, -Base - 3f, -Floor, -29f, 29f, CastleMason.Side.Under | CastleMason.Side.Top | CastleMason.Side.Left | CastleMason.Side.Back | CastleMason.Side.Front);
        m.Drum(TowerAt, TowerAt, TowerOut + 1.1f, TowerOut + 0.15f, -Base - 3f, -0.1f, Sides, 0f, true);
        m.Box(Half, Half + Gallery + 0.3f, -Base - 3f, -Floor, -GalleryHalf - 0.3f, GalleryHalf + 0.3f, CastleMason.Side.Under | CastleMason.Side.Left);
        float face = Half + Gallery;
        for (int side = -1; side <= 1; side++) Steps(face + 0.3f, side * 16.93f, side == 0 ? 4.4f : 2.2f);
    }

    void Steps(float x, float z, float half)
    {
        const int many = 8;
        for (int k = 0; k < many; k++)
        {
            float top = -Base * (k + 1f) / many;
            m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
            m.Box(x + k * 0.38f, x + (k + 1f) * 0.38f, -Base - 0.4f, top + Base / many, z - half, z + half, CastleMason.Side.Under | CastleMason.Side.Left);
        }
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Box(x, x + many * 0.38f + 0.3f, -Base - 0.4f, 0.1f, z + s * (half + 0.3f) - 0.3f, z + s * (half + 0.3f) + 0.3f, CastleMason.Side.Under);
            m.Drum(x + many * 0.38f, z + s * (half + 0.3f), 0.24f, 0.42f, 0.1f, 0.6f, 8, 0f, true);
        }
    }
}
