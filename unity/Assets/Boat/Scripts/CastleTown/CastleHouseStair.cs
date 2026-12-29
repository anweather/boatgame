using UnityEngine;

// The double stair at the heart of the lord's house (#1824), by the rule of the user's own (docs/research/castles/spiral.py): two flights half a turn apart, one turn a storey, round an open core. They never meet; on every floor each has a broad landing of its own that the floor meets.
public sealed partial class CastleHouse
{
    public const float Core = 3.4f, Flight = 4.6f, Well = Core + Flight + 0.1f, DoorHalf = 36f, StepTurn = 6f;
    const int Turn = 60, Flat = 6;
    const float Rise = Storey / (Turn - 2 * Flat);

    public static float StepHigh(float past)
    {
        int turns = Mathf.FloorToInt(past / 360f + 0.0001f);
        float within = past - turns * 360f;
        return turns * Storey + Mathf.Clamp(Mathf.FloorToInt((within - DoorHalf) / StepTurn + 0.0001f) + 1, 0, Turn - 2 * Flat) * Rise;
    }

    static float Slope(float past)
    {
        int turns = Mathf.FloorToInt(past / 360f + 0.0001f);
        return turns * Storey + Mathf.Clamp01((past - turns * 360f - DoorHalf) / (360f - 2f * DoorHalf)) * Storey;
    }

    void Stair()
    {
        Within(true);
        for (int flight = 0; flight < 2; flight++)
        {
            float start = flight * 180f;
            for (int k = Flat; k < Storeys * Turn + Flat; k++) Step(start, k);
            for (int k = Flat / 2; k < Storeys * Turn / 2 + Flat / 2; k++) Banister(start, k * 2f * StepTurn);
        }
        for (int k = 1; k < 10; k++)
        {
            if (k == 5) continue;
            Post(Well + 0.12f, k * 36f, 0.34f, 0.3f);
            if (k % 2 == 0) Post(Core - 0.22f, k * 36f, 0.2f, 0.17f);
        }
        for (int storey = 1; storey <= Storeys; storey++)
            for (int k = 0; k < 30; k++)
            {
                float a = k * 12f;
                bool door = (a + 6f) % 180f < DoorHalf || (a + 6f) % 180f > 180f - DoorHalf;
                if (door) continue;
                m.indoors = storey < Storeys;
                m.Rail(CastleMason.Round(Well + 0.12f, a), CastleMason.Round(Well + 0.12f, a + 12f), storey * Storey, 1.1f);
            }
        Within(false);
    }

    void Step(float start, int k)
    {
        float past = k * StepTurn, high = StepHigh(past), low = high - 0.34f, a = start + past, b = a + StepTurn;
        bool rises = high - StepHigh(past - StepTurn) > 0.01f;
        m.indoors = high < Terrace - 1f;
        m.Use(CastleStuff.Ashlar, new Color32(222, 212, 192, 255), CastleSeen.Wide);
        bool solid = high < 1.9f;
        m.Slice(0f, 0f, Core, Core + Flight + 0.12f, a, b, solid ? 0f : low, high, CastleMason.Side.Front | (rises ? CastleMason.Side.None : CastleMason.Side.Back) | (solid ? CastleMason.Side.Under : CastleMason.Side.None));
    }

    void Banister(float start, float past)
    {
        float within = past % 360f, a = start + past, b = a + 12f;
        bool runs = within >= DoorHalf - 0.1f && within < 360f - DoorHalf - 0.1f;
        float y0 = Slope(past) + (runs ? 0.12f : 0f), rise = runs ? Slope(past + 11.999f) - Slope(past) : 0f;
        m.indoors = y0 < Terrace - 1f;
        if (y0 < Terrace + 0.1f) Side(Core + 0.12f);
        if (runs) Side(Core + Flight - 0.05f);

        void Side(float r)
        {
            m.Rail(CastleMason.Round(r, a), CastleMason.Round(r, b), y0, 1.05f, rise, 0.4f);
            m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Close);
            Vector2 p = CastleMason.Round(r, a), q = CastleMason.Round(r, b), n = (p + q).normalized * 0.14f;
            m.Eight(i => Lift(((i & 1) == 0 ? p : q) + ((i & 4) == 0 ? n : -n), (i & 1) == 0 ? y0 + ((i & 2) == 0 ? -0.45f : 0.02f) : y0 + rise + ((i & 2) == 0 ? -0.45f : 0.02f)), CastleMason.Side.Ends | CastleMason.Side.Top);
        }
    }

    void Post(float r, float turn, float low, float high)
    {
        Vector2 at = CastleMason.Round(r, turn);
        for (int storey = 0; storey < Storeys; storey++)
        {
            float y = storey * Storey;
            m.indoors = true;
            m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
            m.Drum(at.x, at.y, low, high, y + 0.4f, y + Storey - 1f, 8, 22.5f, false);
            m.seen = CastleSeen.Close;
            m.Drum(at.x, at.y, low * 1.5f, low * 1.5f, y, y + 0.4f, 8, 22.5f, true);
            m.Drum(at.x, at.y, high, high * 1.9f, y + Storey - 1f, y + Storey - 0.5f, 8, 22.5f, true, true);
            m.Drum(at.x, at.y, high * 1.4f, high * 1.4f, y + Storey - 0.5f, y + Storey, 8, 22.5f, false);
        }
    }
}
