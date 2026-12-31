using UnityEngine;
using static CastleShape;

// The gatehouse on the dam's crest (701): a small stone house on a pier standing in the lake, open toward the walk; in it the great wheel two can turn, the toothed beam that lifts the gate, and on its gable the horn the first water blows. The wheel and the beam are shapes of their own, about their own middles, for they move.
public sealed class DamGatehouse
{
    public const float WheelHigh = 1.62f, WheelRound = 1.32f, WheelOff = 3.3f, Lifts = 2.4f;
    public readonly CastleShape house = new(), wheel = new(), beam = new(), horn = new();
    public readonly Vector3 wheelAt, beamAt, stand;
    public readonly float degrees = DamSite.Degrees(DamSite.GateAt);
    static readonly Color Walls = Color.Lerp(CastleColours.Granite, CastleColours.Roof, 0.35f) * 0.92f, Beams = DamWall.Beams, Bronze = new(0.45f, 0.40f, 0.24f);

    public DamGatehouse()
    {
        var c = DamSite.At(DamSite.GateAt, 0f);
        float y = DamSite.CrestHigh, x0 = -3.1f, x1 = 3.1f, z0 = 1.75f, z1 = 6.2f;
        house.Frame(new Vector3(c.x, 0f, c.y), degrees);
        wheelAt = house.World(V(0f, y + WheelHigh, WheelOff));
        beamAt = house.World(V(0f, y, WheelOff + 1.15f));
        stand = house.World(V(0f, y, 0.9f));
        Courses(x0 - 0.35f, x1 + 0.35f, 9f, y - 0.05f, z0 + 0.4f, z1 + 0.35f, 1.15f);
        house.Box(x0 - 0.35f, x1 + 0.35f, y - 0.3f, y, z0 - 0.1f, z1 + 0.35f, CastleIsleStuff.Block, Walls * 0.95f);
        house.Wall(true, z0 + 0.25f, x0, x1, y, y + 3.1f, 0.5f, CastleIsleStuff.Field, Walls, new Hole(0f, 3.3f, 0f, 2.55f));
        house.Wall(true, z1 - 0.25f, x0, x1, y, y + 3.1f, 0.5f, CastleIsleStuff.Field, Walls * 0.96f, new Hole(-1.5f, 1.1f, 1f, 1.1f), new Hole(1.5f, 1.1f, 1f, 1.1f));
        house.Wall(false, x0 + 0.25f, z0, z1, y, y + 3.1f, 0.5f, CastleIsleStuff.Field, Walls * 1.02f, new Hole(3.9f, 0.9f, 1.05f, 1.05f));
        house.Wall(false, x1 - 0.25f, z0, z1, y, y + 3.1f, 0.5f, CastleIsleStuff.Field, Walls * 0.98f, new Hole(3.9f, 0.9f, 1.05f, 1.05f));
        Roof(x0, x1, z0, z1, y + 3.1f);
        house.firm = false;
        foreach (float x in new[] { -0.55f, 0.55f })
        {
            house.Box(x - 0.13f, x + 0.13f, y, y + WheelHigh + 0.35f, WheelOff + 0.28f, WheelOff + 0.56f, CastleIsleStuff.Wood, Beams * 0.9f);
            house.Box(x - 0.16f, x + 0.16f, y, y + 0.22f, WheelOff - 0.1f, WheelOff + 1.5f, CastleIsleStuff.Wood, Beams * 0.8f);
        }
        house.Box(-0.8f, 0.8f, y + 2.86f, y + 3.1f, WheelOff + 0.95f, WheelOff + 1.35f, CastleIsleStuff.Wood, Beams * 0.9f);
        house.Tube(new[] { V(0f, y + WheelHigh, WheelOff - 0.2f), V(0f, y + WheelHigh, WheelOff + 1.25f) }, new[] { 0.13f, 0.13f }, 8, CastleIsleStuff.Wood, Beams, true);
        house.firm = true;
        house.Solid(-0.75f, 0.75f, y, y + 2.6f, WheelOff - 0.12f, WheelOff + 1.4f);
        Wheel();
        Beam();
        horn.Frame(new Vector3(c.x, 0f, c.y), degrees);
        float top = y + 3.1f + 2.0f;
        horn.Tube(new[] { V(0f, top - 0.75f, z0 + 0.3f), V(0f, top - 0.6f, z0 - 0.4f), V(0f, top - 0.42f, z0 - 1.0f), V(0f, top - 0.15f, z0 - 1.45f) }, new[] { 0.05f, 0.09f, 0.15f, 0.27f }, 10, CastleIsleStuff.Bronze, Bronze);
        horn.Tube(new[] { V(0f, top - 0.15f, z0 - 1.44f), V(0f, top - 0.6f, z0 - 0.4f) }, new[] { 0.255f, 0.06f }, 10, CastleIsleStuff.Bronze, Bronze * 0.35f);
    }

    float U(int k) => Seeded.Unit(DamSite.Seed, 57, k);

    void Courses(float x0, float x1, float low, float high, float z0, float z1, float tall)
    {
        int n = Mathf.RoundToInt((high - low) / tall), k = 0;
        for (int r = 0; r < n; r++)
        {
            float a = Mathf.Lerp(low, high, r / (float)n), b = Mathf.Lerp(low, high, (r + 1f) / n) - 0.015f, cut = Mathf.Lerp(x0, x1, 0.3f + 0.4f * U(k++)), more = 0.03f * U(k++), out1 = 0.05f * (n - r) * 0.5f;
            house.firm = false;
            house.Box(x0 - out1, cut - 0.012f, a, b, z0, z1 + more + out1, CastleIsleStuff.Block, Walls * (0.82f + 0.2f * U(k++)), Sides.Lid);
            house.Box(cut + 0.012f, x1 + out1, a, b, z0, z1 + 0.03f - more + out1, CastleIsleStuff.Block, Walls * (0.82f + 0.2f * U(k++)), Sides.Lid);
        }
        house.firm = true;
        house.Solid(x0, x1, low, high, z0, z1);
    }

    void Roof(float x0, float x1, float z0, float z1, float y)
    {
        float over = 0.45f, mid = 0f, rise = 2.0f;
        for (int side = -1; side <= 1; side += 2)
        {
            float edge = side < 0 ? x0 - over : x1 + over;
            const int Rows = 6;
            for (int r = 0; r < Rows; r++)
            {
                float t0 = r / (float)Rows, t1 = (r + 1.35f) / Rows, xa = Mathf.Lerp(edge, mid, t0), xb = Mathf.Lerp(edge, mid, Mathf.Min(1f, t1)), ya = y - 0.25f + (rise + 0.25f) * t0 + 0.10f, yb = y - 0.25f + (rise + 0.25f) * Mathf.Min(1f, t1) + 0.03f, z = z0 - over;
                int k = 0;
                while (z < z1 + over)
                {
                    float wide = Mathf.Min(0.55f + 0.6f * U(100 + r * 31 + k + side * 7), z1 + over - z + 0.01f), lift = 0.03f * U(300 + r * 17 + k);
                    var c = new Color(0.40f, 0.39f, 0.37f) * (0.8f + 0.4f * U(500 + r * 13 + k + side));
                    Vector3 a = V(xa, ya + lift, z + 0.01f), b = V(xa, ya + lift, z + wide - 0.01f), d = V(xb, yb + lift, z + wide - 0.01f), e = V(xb, yb + lift, z + 0.01f), down = V(0f, -0.07f, 0f);
                    house.Quad(a, b, d, e, CastleIsleStuff.Block, c, V(side * 0.5f, 1f, 0f));
                    house.Quad(a, b, b + down, a + down, CastleIsleStuff.Block, c * 0.6f, V(side, 0f, 0f));
                    if (r == 0 || true) house.Quad(a + down, b + down, d + down, e + down, CastleIsleStuff.Wood, Beams * 0.5f, V(-side * 0.5f, -1f, 0f));
                    z += wide;
                    k++;
                }
            }
            foreach (float z in new[] { z0 + 0.02f, z1 - 0.02f }) house.Triangle(V(side < 0 ? x0 : x1, y, z), V(0f, y, z), V(0f, y + rise - 0.1f, z), CastleIsleStuff.Boards, Beams * 1.05f, V(0f, 0f, z < 3f ? -1f : 1f));
            foreach (float z in new[] { z0 + 0.12f, z1 - 0.12f }) house.Triangle(V(side < 0 ? x0 : x1, y, z), V(0f, y, z), V(0f, y + rise - 0.1f, z), CastleIsleStuff.Boards, Beams * 0.6f, V(0f, 0f, z < 3f ? 1f : -1f));
        }
        house.firm = false;
        house.Tube(new[] { V(0f, y + rise + 0.02f, z0 - over - 0.2f), V(0f, y + rise + 0.05f, z1 + over + 0.1f) }, new[] { 0.13f, 0.12f }, 7, CastleIsleStuff.Wood, Beams * 0.9f, true);
        house.firm = true;
        house.Solid(x0, x1, y + 0.2f, y + 1.2f, z0, z1);
    }

    void Wheel()
    {
        wheel.firm = false;
        const int Parts = 20;
        for (int ring = 0; ring < 2; ring++)
        {
            float r = ring == 0 ? WheelRound : WheelRound * 0.55f;
            var line = new Vector3[Parts + 1];
            var thick = new float[Parts + 1];
            for (int k = 0; k <= Parts; k++) (line[k], thick[k]) = (V(Mathf.Cos(k * 2f * Mathf.PI / Parts) * r, Mathf.Sin(k * 2f * Mathf.PI / Parts) * r, 0f), ring == 0 ? 0.075f : 0.05f);
            wheel.Tube(line, thick, 7, CastleIsleStuff.Wood, Beams * 1.12f);
        }
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            var way = V(Mathf.Cos(a), Mathf.Sin(a), 0f);
            wheel.Tube(new[] { way * 0.1f, way * (WheelRound + 0.02f), way * (WheelRound + 0.30f) }, new[] { 0.055f, 0.05f, 0.036f }, 6, CastleIsleStuff.Wood, Beams * (k % 3 == 0 ? 1.25f : 1f), true);
        }
        wheel.Tube(new[] { V(0f, 0f, -0.16f), V(0f, 0f, 0.16f) }, new[] { 0.2f, 0.2f }, 10, CastleIsleStuff.Bronze, Bronze, true);
    }

    void Beam()
    {
        beam.firm = false;
        beam.Box(-0.13f, 0.13f, -3.4f, 0.55f, -0.13f, 0.13f, CastleIsleStuff.Wood, Beams * 1.05f);
        for (int k = 0; k < 18; k++) beam.Box(0.13f, 0.21f, -3.3f + k * 0.21f, -3.2f + k * 0.21f, -0.07f, 0.07f, CastleIsleStuff.Bronze, Bronze);
        beam.Box(-0.16f, 0.16f, 0.40f, 0.52f, -0.16f, 0.16f, CastleIsleStuff.Lacquer, new Color(0.62f, 0.20f, 0.13f));
    }
}
