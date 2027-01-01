using UnityEngine;
using static CastleShape;

// The gatehouse on the dam's crest (701): a small stone house on a pier standing in the lake, open toward the walk; in it the great wheel two can turn, the toothed beam that lifts the gate, and on its gable the horn the first water blows. The wheel and the beam are shapes of their own, about their own middles, for they move.
public sealed class DamGatehouse
{
    public const float RackAt = 0.60f, WheelHigh = 1.62f, WheelRound = 1.32f, WheelOff = 3.3f, Lifts = 2.4f;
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
        beamAt = house.World(V(RackAt, y, WheelOff + 0.72f));
        stand = house.World(V(0f, y, 0.9f));
        Courses(x0 - 0.35f, x1 + 0.35f, 9f, y - 0.05f, z0 + 0.4f, z1 + 0.35f, 1.15f);
        house.Box(x0 - 0.35f, x1 + 0.35f, y - 0.3f, y, z0 - 0.1f, z1 + 0.35f, CastleIsleStuff.Block, Walls * 0.95f);
        house.Wall(true, z0 + 0.25f, x0, x1, y, y + 3.1f, 0.5f, CastleIsleStuff.Field, Walls, new Hole(0f, 3.3f, 0f, 2.55f));
        house.Wall(true, z1 - 0.25f, x0, x1, y, y + 3.1f, 0.5f, CastleIsleStuff.Field, Walls * 0.96f, new Hole(-1.5f, 1.1f, 1f, 1.1f), new Hole(1.5f, 1.1f, 1f, 1.1f));
        house.Wall(false, x0 + 0.25f, z0, z1, y, y + 3.1f, 0.5f, CastleIsleStuff.Field, Walls * 1.02f, new Hole(3.9f, 0.9f, 1.05f, 1.05f));
        house.Wall(false, x1 - 0.25f, z0, z1, y, y + 3.1f, 0.5f, CastleIsleStuff.Field, Walls * 0.98f, new Hole(3.9f, 0.9f, 1.05f, 1.05f));
        Roof(x0, x1, z0, z1, y + 3.1f);
        house.firm = false;
        foreach (float x in new[] { -0.5f, 1.02f })
        {
            house.Box(x - 0.13f, x + 0.13f, y, y + WheelHigh + 0.35f, WheelOff + 0.28f, WheelOff + 0.56f, CastleIsleStuff.Wood, Beams * 0.9f);
            house.Box(x - 0.16f, x + 0.16f, y, y + 0.22f, WheelOff - 0.1f, WheelOff + 1.5f, CastleIsleStuff.Wood, Beams * 0.8f);
        }
        house.Box(-2.7f, 2.7f, y + 2.80f, y + 3.08f, WheelOff + 0.92f, WheelOff + 1.2f, CastleIsleStuff.Wood, Beams * 0.9f);
        foreach (float x in new[] { RackAt - 0.24f, RackAt + 0.24f }) house.Box(x - 0.07f, x + 0.07f, y, y + 2.9f, WheelOff + 0.88f, WheelOff + 1.04f, CastleIsleStuff.Wood, Beams * 0.75f);
        house.Box(RackAt - 0.3f, RackAt + 0.3f, y - 0.02f, y + 0.012f, WheelOff + 0.5f, WheelOff + 0.94f, CastleIsleStuff.Wood, new Color(0.03f, 0.03f, 0.03f));
        for (int k = 0; k < 4; k++) house.Box(RackAt - 0.42f + 0.02f * k, RackAt + 0.42f - 0.02f * k, y, y + 0.10f, WheelOff + (k < 2 ? 0.40f : 0.95f) + 0.05f * (k % 2), WheelOff + (k < 2 ? 0.50f : 1.05f), CastleIsleStuff.Wood, Beams * 0.8f);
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
        const float Over = 0.45f, Rise = 2.0f;
        for (int side = -1; side <= 1; side += 2)
        {
            float edge = side < 0 ? x0 - Over : x1 + Over;
            for (int r = 0; r < Rows; r++) Row(side, r, edge, y - 0.25f, Rise + 0.25f, z0 - Over, z1 + Over);
            Vector3 Eave(float z) => V(side < 0 ? x0 : x1, y, z);
            foreach (var (z, look, shade) in new[] { (z0 + 0.02f, -1f, 1.05f), (z1 - 0.02f, 1f, 1.05f), (z0 + 0.12f, 1f, 0.6f), (z1 - 0.12f, -1f, 0.6f) }) house.Triangle(Eave(z), V(0f, y, z), V(0f, y + Rise - 0.1f, z), CastleIsleStuff.Boards, Beams * shade, V(0f, 0f, look));
        }
        foreach (int side in new[] { -1, 1 }) house.Quad(V(side * (x1 + Over), y - 0.27f, z0 - Over), V(side * (x1 + Over), y - 0.27f, z1 + Over), V(0f, y + Rise - 0.05f, z1 + Over), V(0f, y + Rise - 0.05f, z0 - Over), CastleIsleStuff.Boards, Beams * 0.55f, V(-side * 0.5f, -1f, 0f));
        house.firm = false;
        house.Tube(new[] { V(0f, y + Rise + 0.02f, z0 - Over - 0.2f), V(0f, y + Rise + 0.05f, z1 + Over + 0.1f) }, new[] { 0.13f, 0.12f }, 7, CastleIsleStuff.Wood, Beams * 0.9f, true);
        house.firm = true;
        house.Solid(x0, x1, y + 0.2f, y + 1.2f, z0, z1);
    }

    const int Rows = 6;

    void Row(int side, int r, float edge, float low, float rise, float from, float to)
    {
        float t0 = r / (float)Rows, t1 = Mathf.Min(1f, (r + 1.35f) / Rows), xa = Mathf.Lerp(edge, 0f, t0), xb = Mathf.Lerp(edge, 0f, t1), ya = low + rise * t0 + 0.10f, yb = low + rise * t1 + 0.03f, z = from;
        for (int k = 0; z < to; k++)
        {
            float wide = Mathf.Min(0.55f + 0.6f * U(100 + r * 31 + k + side * 7), to - z + 0.01f), lift = 0.03f * U(300 + r * 17 + k);
            var c = new Color(0.40f, 0.39f, 0.37f) * (0.8f + 0.4f * U(500 + r * 13 + k + side));
            Vector3 a = V(xa, ya + lift, z + 0.01f), b = V(xa, ya + lift, z + wide - 0.01f), d = V(xb, yb + lift, z + wide - 0.01f), e = V(xb, yb + lift, z + 0.01f), down = V(0f, -0.07f, 0f);
            house.Quad(a, b, d, e, CastleIsleStuff.Block, c, V(side * 0.5f, 1f, 0f));
            house.Quad(a, b, b + down, a + down, CastleIsleStuff.Block, c * 0.6f, V(side, 0f, 0f));
            house.Quad(a + down, b + down, d + down, e + down, CastleIsleStuff.Wood, Beams * 0.5f, V(-side * 0.5f, -1f, 0f));
            z += wide;
        }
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
        wheel.Tube(new[] { V(0f, 0f, 0.62f), V(0f, 0f, 0.84f) }, new[] { 0.30f, 0.30f }, 14, CastleIsleStuff.Wood, Beams * 0.85f, true);
        for (int k = 0; k < 14; k++)
        {
            float a = k * Mathf.PI / 7f;
            var way = V(Mathf.Cos(a), Mathf.Sin(a), 0f);
            wheel.Tube(new[] { way * 0.28f + V(0f, 0f, 0.73f), way * 0.42f + V(0f, 0f, 0.73f) }, new[] { 0.045f, 0.034f }, 5, CastleIsleStuff.Bronze, Bronze * 1.1f, true);
        }
        wheel.Tube(new[] { V(0f, 0f, -0.16f), V(0f, 0f, 0.16f) }, new[] { 0.2f, 0.2f }, 10, CastleIsleStuff.Bronze, Bronze, true);
    }

    void Beam()
    {
        beam.firm = false;
        beam.Box(-0.13f, 0.13f, -3.4f, 1.05f, -0.13f, 0.13f, CastleIsleStuff.Wood, Beams * 1.05f);
        for (int k = 0; k < 20; k++) beam.Box(-0.22f, -0.13f, -3.2f + k * 0.205f, -3.1f + k * 0.205f, -0.07f, 0.07f, CastleIsleStuff.Bronze, Bronze);
        beam.Box(-0.15f, 0.15f, 0.86f, 0.98f, -0.15f, 0.15f, CastleIsleStuff.Lacquer, new Color(0.62f, 0.20f, 0.13f));
    }
}
