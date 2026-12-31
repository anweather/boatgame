using UnityEngine;
using static CastleShape;

// The overflow's stair as it is built (701): eleven great treads and their walls, and the notch in the crest.
public static class DamOverflow
{
    public static CastleShape Built(DamLand land)
    {
        var s = new CastleShape();
        int turn = 0;
        float U(float a, float b) => Mathf.Lerp(a, b, Seeded.Unit(DamSite.Seed, 71, turn++));
        Color Stone(float wet) => Color.Lerp(new Color(0.52f, 0.50f, 0.45f), new Color(0.26f, 0.28f, 0.22f), wet) * U(0.85f, 1.1f);
        float half = DamSite.SpillHalf;
        s.Frame(new Vector3(DamSpill.From.x, 0f, DamSpill.From.y), DamSpill.Degrees);
        for (int k = 0; k <= DamSpill.Steps; k++)
        {
            float x0 = k == 0 ? -4.6f : k * DamSpill.Tread, x1 = (k + 1) * DamSpill.Tread + 0.02f, y = DamSite.SpillSill - DamSpill.Rise * k;
            for (float z = -half; z < half - 0.1f;)
            {
                float wide = Mathf.Min(U(1.1f, 2.4f), half - z);
                s.firm = false;
                s.Box(x0 + U(-0.12f, 0.1f), x1, y - DamSpill.Rise - 0.4f, y + U(-0.05f, 0.03f), z + 0.012f, z + wide - 0.012f, CastleIsleStuff.Moss, Stone(0.8f), Sides.Lid);
                z += wide;
            }
            s.firm = true;
            s.Solid(x0, x1, y - DamSpill.Rise - 1f, y, -half, half);
            for (int side = -1; side <= 1; side += 2)
                for (float x = x0; x < x1 - 0.2f; x += DamSpill.Tread * 0.5f)
                {
                    float z = side * (half + 0.55f), top = y + 1.75f + U(-0.12f, 0.12f), out1 = U(0f, 0.08f), out2 = 0f, low = Mathf.Min(y - DamSpill.Rise - 0.5f, land.Height(DamSpill.From + DamSpill.Goes * x + new Vector2(-DamSpill.Goes.y, DamSpill.Goes.x) * (z * 1.3f)) - 2.6f);
                    if (k == 0 && x < 0.5f) top = DamSite.CrestHigh - 0.42f;
                    int rows = Mathf.Max(2, Mathf.RoundToInt((top - low) / 1.05f)), course = Mathf.RoundToInt(x / (DamSpill.Tread * 0.5f));
                    for (int r = 0; r < rows; r++)
                    {
                        float shift = (r + course) % 2 == 0 ? 0f : 0.34f, a = Mathf.Lerp(low, top, r / (float)rows), b = Mathf.Lerp(low, top, (r + 1f) / rows);
                        out2 = out1 + U(0f, 0.09f) + 0.035f * (rows - r);
                        s.firm = r == rows - 1;
                        s.Box(x + 0.012f + shift, x + DamSpill.Tread * 0.5f - 0.012f + ((r + course + 1) % 2 == 0 ? 0f : 0.34f), a + 0.01f, b - 0.01f, z - 0.5f - out2, z + 0.5f + out2, CastleIsleStuff.Block, Stone(0.35f) * U(0.85f, 1.1f), Sides.Lid);
                    }
                    s.firm = true;
                    s.Solid(x, x + DamSpill.Tread * 0.5f, low, top - 0.5f, z - 0.55f, z + 0.55f);
                }
        }
        return s;
    }

    public static void Water(System.Action<Vector3, Vector3, Vector3, Vector3> tread, System.Action<Vector3, Vector3, Vector3, Vector3> fall)
    {
        var d = DamSpill.Goes;
        var across = new Vector2(-d.y, d.x) * DamSite.SpillHalf;
        Vector3 P(float along, float y, int side) => new(DamSpill.From.x + d.x * along + across.x * side, y, DamSpill.From.y + d.y * along + across.y * side);
        for (int k = 0; k <= DamSpill.Steps; k++)
        {
            float x0 = k == 0 ? -4.4f : k * DamSpill.Tread + 0.25f, x1 = (k + 1) * DamSpill.Tread, y = DamSite.SpillSill - DamSpill.Rise * k;
            if (k < DamSpill.Steps) tread(P(x0, y, -1), P(x0, y, 1), P(x1, y, 1), P(x1, y, -1));
            if (k < DamSpill.Steps) fall(P(x1 - 0.1f, y, -1), P(x1 - 0.1f, y, 1), P(x1 + 0.75f, y - DamSpill.Rise, 1), P(x1 + 0.75f, y - DamSpill.Rise, -1));
        }
    }
}
