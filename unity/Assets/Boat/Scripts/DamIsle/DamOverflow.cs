using UnityEngine;
using static CastleShape;

// The overflow's stair as it is built (701): eleven great treads and their walls, and the notch in the crest.
public sealed class DamOverflow
{
    public readonly CastleShape shape = new();
    readonly DamLand land;
    int turn;

    float U(float a, float b) => Mathf.Lerp(a, b, Seeded.Unit(DamSite.Seed, 71, turn++));

    Color Hewn(float wet) => Color.Lerp(new Color(0.52f, 0.50f, 0.45f), new Color(0.26f, 0.28f, 0.22f), wet) * U(0.85f, 1.1f);

    public DamOverflow(DamLand land)
    {
        this.land = land;
        shape.Frame(new Vector3(DamSpill.From.x, 0f, DamSpill.From.y), DamSpill.Degrees);
        for (int k = 0; k <= DamSpill.Steps; k++)
        {
            float x0 = k == 0 ? -4.6f : k * DamSpill.Tread, x1 = (k + 1) * DamSpill.Tread + 0.02f, y = DamSite.SpillSill - DamSpill.Rise * k;
            Tread(x0, x1, y);
            for (int side = -1; side <= 1; side += 2)
                for (float x = x0; x < x1 - 0.2f; x += DamSpill.Tread * 0.5f) Pier(x, side * (DamSite.SpillHalf + 0.55f), y, k == 0 && x < 0.5f);
        }
    }

    void Tread(float x0, float x1, float y)
    {
        float half = DamSite.SpillHalf;
        shape.firm = false;
        for (float z = -half; z < half - 0.1f;)
        {
            float wide = Mathf.Min(U(1.1f, 2.4f), half - z);
            shape.Box(x0 + U(-0.12f, 0.1f), x1, y - DamSpill.Rise - 0.4f, y + U(-0.05f, 0.03f), z + 0.012f, z + wide - 0.012f, CastleIsleStuff.Moss, Hewn(0.8f), Sides.Lid);
            z += wide;
        }
        shape.firm = true;
        shape.Solid(x0, x1, y - DamSpill.Rise - 1f, y, -half, half);
    }

    void Pier(float x, float z, float y, bool underCrest)
    {
        const float Half = 0.5f;
        float wide = DamSpill.Tread * 0.5f, top = underCrest ? DamSite.CrestHigh - 0.42f : y + 1.45f + U(-0.03f, 0.03f), out1 = U(0f, 0.03f);
        float low = Mathf.Min(y - DamSpill.Rise - 0.5f, land.Height(DamSpill.From + DamSpill.Goes * x + new Vector2(-DamSpill.Goes.y, DamSpill.Goes.x) * (z * 1.3f)) - 2.6f);
        int rows = Mathf.Max(2, Mathf.RoundToInt((top - low) / 1.05f)), course = Mathf.RoundToInt(x / wide);
        for (int r = 0; r < rows; r++)
        {
            bool even = (r + course) % 2 == 0;
            float a = Mathf.Lerp(low, top, r / (float)rows), b = Mathf.Lerp(low, top, (r + 1f) / rows), stands = Half + out1 + U(0f, 0.03f) + 0.03f * (rows - r);
            shape.firm = r == rows - 1;
            shape.Box(x + 0.012f + (even ? 0f : 0.17f), x + wide - 0.012f + (even ? 0.17f : 0f), a + 0.01f, b - 0.01f, z - stands, z + stands, CastleIsleStuff.Block, Hewn(0.35f) * U(0.85f, 1.1f), Sides.Lid);
        }
        shape.firm = false;
        shape.Box(x - 0.03f, x + wide - 0.02f, top, top + 0.16f, z - Half - 0.14f, z + Half + 0.14f, CastleIsleStuff.Block, Hewn(0.15f), Sides.Lid);
        shape.firm = true;
        shape.Solid(x, x + wide, low, top - 0.5f, z - 0.55f, z + 0.55f);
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
