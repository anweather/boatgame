using UnityEngine;

// The trading cogs at the castle town's jetties (#1824): a round hull of lapped strakes with its stem and stern posts, a deck with a hatch, a castle at each end, a mast with its yard, shrouds and furled sail. Laid with the ship's middle at the water's height and her bow ahead.
public sealed class CastleShips
{
    const int Stations = 14, Strakes = 8;
    const float Half = 10.6f, Broad = 3.35f, Deck = 2.15f, Lap = 0.055f;

    readonly CastleMason m;

    public CastleShips(CastleMason mason) => m = mason;

    static float Wide(float t) => Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(t), 2.7f)), 0.72f);

    static float Sheer(float t) => 2.75f + 1.35f * t * t + (t > 0f ? 0.35f * t * t : 0f);

    static float Keel(float t) => Mathf.Lerp(-1.35f, 1.1f, Mathf.Pow(Mathf.Abs(t), 5f));

    static Vector3 On(float t, float up, float out_)
    {
        float round = Mathf.Pow(Mathf.Sin(Mathf.Clamp01(0.12f + up * 0.95f) * Mathf.PI * 0.5f), 0.62f), flare = Mathf.Lerp(0.35f, 1f, round);
        return new Vector3(Broad * Wide(t) * flare + 0.09f + out_, Mathf.Lerp(Keel(t), Sheer(t), up), t * Half * Mathf.Lerp(0.9f, 1f, up));
    }

    static Vector3 Other(Vector3 p) => new(-p.x, p.y, p.z);

    public void Cog(Vector2 at, float turn, Color32 hull, Color32 sail)
    {
        m.Stand(at, 0f, new Vector2(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad)));
        m.solid = false;
        Hull(hull);
        Decked(hull);
        Castle(-9.9f, -5.4f, 4.15f, 1.7f, hull, sail);
        Castle(6.7f, 10f, 4.75f, 1.25f, hull, sail);
        Rigged(sail);
        m.solid = true;
    }

    void Hull(Color32 hull)
    {
        for (int s = 0; s < Strakes; s++)
        {
            float low = s / (float)Strakes, high = (s + 1f) / Strakes, tone = 0.8f + 0.09f * (s % 3) + (s == Strakes - 1 ? 0.12f : 0f);
            m.Use(CastleStuff.Planks, new Color32((byte)Mathf.Min(255f, hull.r * tone), (byte)Mathf.Min(255f, hull.g * tone), (byte)Mathf.Min(255f, hull.b * tone), 255), CastleSeen.Wide);
            for (int k = 0; k < Stations; k++)
            {
                float t = Mathf.Lerp(-1f, 1f, k / (float)Stations), n = Mathf.Lerp(-1f, 1f, (k + 1f) / Stations);
                Vector3 a = On(t, low, Lap), b = On(n, low, Lap), c = On(n, high, 0f), d = On(t, high, 0f);
                m.Quad(a, d, c, b);
                m.Quad(Other(a), Other(b), Other(c), Other(d));
                if (s == 0) continue;
                Vector3 e = On(t, low, 0f), f = On(n, low, 0f);
                m.Quad(a, b, f, e);
                m.Quad(Other(a), Other(e), Other(f), Other(b));
            }
        }
        m.Use(CastleStuff.Timber, CastleThings.Oak, CastleSeen.Wide);
        m.Beam(new Vector3(0f, -1f, Half * 0.9f), new Vector3(0f, 5.4f, Half + 0.75f), 0.3f, 0.42f);
        m.Beam(new Vector3(0f, -1f, -Half * 0.9f), new Vector3(0f, 4.6f, -Half - 0.25f), 0.3f, 0.42f);
        m.Beam(new Vector3(0f, -1f, -Half * 0.9f - 0.55f), new Vector3(0f, 2.7f, -Half - 0.6f), 0.14f, 0.85f);
        for (int k = 0; k < Stations; k++)
        {
            Vector3 a = On(Mathf.Lerp(-1f, 1f, k / (float)Stations), 1f, 0.02f), b = On(Mathf.Lerp(-1f, 1f, (k + 1f) / Stations), 1f, 0.02f);
            m.Beam(a, b, 0.2f, 0.16f, CastleMason.Side.Ends);
            m.Beam(Other(a), Other(b), 0.2f, 0.16f, CastleMason.Side.Ends);
        }
        for (float z = -5f; z < 6f; z += 2.4f)
            for (int side = -1; side <= 1; side += 2) m.Cube(side * (On(z / Half, 0.72f, 0.1f).x), 1.55f, z, 0.24f, 0.24f, 0.24f);
    }

    void Decked(Color32 hull)
    {
        for (int k = 0; k < Stations; k++)
        {
            float t = Mathf.Lerp(-0.96f, 0.96f, k / (float)Stations), n = Mathf.Lerp(-0.96f, 0.96f, (k + 1f) / Stations);
            m.Use(CastleStuff.Boards, CastleThings.Pale, CastleSeen.Wide);
            float a = On(t, 0.8f, -0.12f).x, b = On(n, 0.8f, -0.12f).x;
            m.Quad(new Vector3(-a, Deck, t * Half), new Vector3(-b, Deck, n * Half), new Vector3(b, Deck, n * Half), new Vector3(a, Deck, t * Half));
            m.Use(CastleStuff.Planks, hull, CastleSeen.Close);
            Vector3 p = On(t, 1f, -0.1f), q = On(n, 1f, -0.1f);
            m.Quad(new Vector3(a, Deck, t * Half), new Vector3(b, Deck, n * Half), q, p);
            m.Quad(new Vector3(-b, Deck, n * Half), new Vector3(-a, Deck, t * Half), Other(p), Other(q));
        }
        m.Use(CastleStuff.Planks, CastleThings.Oak, CastleSeen.Close);
        m.Box(-1.1f, 1.1f, Deck, Deck + 0.32f, -3.6f, -1.2f, CastleMason.Side.Under);
        m.Box(-0.95f, 0.95f, Deck, Deck + 0.3f, 2.2f, 3.6f, CastleMason.Side.Under);
        m.Use(CastleStuff.Timber, CastleThings.Oak, CastleSeen.Close);
        m.Drum(-1.4f, 4.9f, 0.3f, 0.3f, Deck, Deck + 0.9f, 8);
        m.Use(CastleStuff.Cloth, new Color32(196, 180, 146, 255), CastleSeen.Close);
        foreach (var (x, z) in new[] { (1.6f, -0.4f), (1.9f, 0.4f), (1.5f, 1f) }) m.Loft(new[] { new Vector3(x, Deck + 0.02f, z), new Vector3(x, Deck + 0.4f, z), new Vector3(x + 0.05f, Deck + 0.8f, z) }, new[] { new Vector2(0.32f, 0.3f), new Vector2(0.36f, 0.33f), new Vector2(0.12f, 0.1f) }, 7);
    }

    void Castle(float from, float to, float floor, float half, Color32 hull, Color32 paint)
    {
        m.Use(CastleStuff.Planks, CastleThings.Pale, CastleSeen.Wide);
        m.Box(-half, half, floor - 0.12f, floor, from, to);
        m.Use(CastleStuff.Timber, CastleThings.Oak, CastleSeen.Close);
        foreach (float z in new[] { from + 0.2f, to - 0.2f })
            for (int s = -1; s <= 1; s += 2) m.Beam(new Vector3(s * (half - 0.15f), Deck, z), new Vector3(s * (half - 0.05f), floor + 1f, z), 0.18f, 0.18f);
        const float rail = 1f;
        int along = Mathf.Max(3, Mathf.RoundToInt((to - from) / 0.75f)), across = Mathf.Max(3, Mathf.RoundToInt(half * 2f / 0.75f));
        void Boarded(Vector3 a, Vector3 b, int many)
        {
            for (int k = 0; k < many; k++)
            {
                Vector3 p = Vector3.Lerp(a, b, k / (float)many), q = Vector3.Lerp(a, b, (k + 1f) / many);
                bool tooth = k % 2 == 0;
                m.Use(CastleStuff.Planks, tooth ? paint : hull, CastleSeen.Wide);
                m.Beam((p + q) * 0.5f, (p + q) * 0.5f + Vector3.up * (tooth ? rail : rail * 0.62f), Mathf.Abs(b.x - a.x) > 0.1f ? Mathf.Abs(q.x - p.x) : 0.08f, Mathf.Abs(b.x - a.x) > 0.1f ? 0.08f : Mathf.Abs(q.z - p.z));
            }
        }
        for (int s = -1; s <= 1; s += 2) Boarded(new Vector3(s * half, floor, from), new Vector3(s * half, floor, to), along);
        Boarded(new Vector3(-half, floor, from), new Vector3(half, floor, from), across);
        Boarded(new Vector3(-half, floor, to), new Vector3(half, floor, to), across);
    }

    void Rigged(Color32 sail)
    {
        m.Use(CastleStuff.Timber, CastleThings.Oak, CastleSeen.Wide);
        m.Drum(0f, 0.4f, 0.27f, 0.14f, 1f, 18f, 8);
        m.Drum(0f, 0.4f, 0.4f, 0.62f, 15.9f, 16.7f, 8);
        m.Beam(new Vector3(-5.6f, 14.1f, 0.75f), new Vector3(5.6f, 14.1f, 0.75f), 0.2f, 0.2f);
        m.Use(CastleStuff.Cloth, sail, CastleSeen.Wide);
        const int folds = 14;
        for (int k = 0; k < folds; k++)
        {
            float x = Mathf.Lerp(-5.3f, 5.3f, (k + 0.5f) / folds), fat = 0.24f + 0.13f * Mathf.Sin(k * 2.3f) * Mathf.Sin(k * 2.3f) + 0.16f * (1f - Mathf.Abs(x) / 5.3f);
            m.Loft(new[] { new Vector3(x - 0.39f, 13.92f, 0.86f), new Vector3(x, 13.86f - fat * 0.5f, 0.9f), new Vector3(x + 0.39f, 13.92f, 0.86f) }, new[] { new Vector2(0.17f, 0.17f), new Vector2(fat, fat), new Vector2(0.17f, 0.17f) }, 7, false);
        }
        m.Use(CastleStuff.Straw, new Color32(112, 94, 70, 255), CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2)
        {
            foreach (float z in new[] { -1.9f, -1.1f, -0.3f }) m.Beam(new Vector3(0f, 15.8f, 0.35f), new Vector3(s * 3.15f, 2.9f, z), 0.05f, 0.05f, CastleMason.Side.Ends);
            for (int k = 1; k < 9; k++)
            {
                float t = k / 14f;
                m.Beam(Vector3.Lerp(new Vector3(s * 3.15f, 2.9f, -1.9f), new Vector3(0f, 15.8f, 0.35f), t), Vector3.Lerp(new Vector3(s * 3.15f, 2.9f, -0.3f), new Vector3(0f, 15.8f, 0.35f), t), 0.03f, 0.03f, CastleMason.Side.Ends);
            }
        }
        m.Beam(new Vector3(0f, 16f, 0.5f), new Vector3(0f, 5f, 11f), 0.05f, 0.05f, CastleMason.Side.Ends);
        m.Beam(new Vector3(0f, 16f, 0.3f), new Vector3(0f, 5.2f, -9.6f), 0.05f, 0.05f, CastleMason.Side.Ends);
        m.Use(CastleStuff.Cloth, new Color32(150, 44, 38, 255), CastleSeen.Wide);
        m.Three(new Vector3(0f, 18f, 0.4f), new Vector3(0.35f, 17.5f, -2.2f), new Vector3(0f, 17.1f, 0.4f));
        m.Three(new Vector3(0f, 17.1f, 0.4f), new Vector3(0.35f, 17.5f, -2.2f), new Vector3(0f, 18f, 0.4f));
    }
}
