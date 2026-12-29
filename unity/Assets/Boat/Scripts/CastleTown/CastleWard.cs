using UnityEngine;

// What stands in the castle's court (#1824): the stables round their yard, the archery range with butts at 20, 40 and 60 m behind a rope, a smith, the barracks, the kitchen garden and the kennels, and the two walled gardens of the user's own Chambord on its north and south.
public sealed class CastleWard
{
    static readonly Color32 Stone = new(198, 188, 166, 255), Dressed = new(220, 210, 190, 255), Tile = new(138, 78, 56, 255), Slate = new(80, 86, 100, 255), Oak = new(104, 76, 50, 255), Hedge = new(76, 104, 48, 255), Lawn = new(112, 138, 66, 255), Gravel = new(204, 190, 160, 255);

    public static readonly Vector2 StableYard = new(-226f, 78f), RangeLine = new(-172f, -74f), GardenNorth = new(-372f, 86f), GardenSouth = new(-372f, -86f);
    public static readonly float[] Butts = { 20f, 40f, 60f };

    readonly CastlePlan plan;
    readonly CastleMason m;
    readonly CastleThings things;

    public CastleWard(CastlePlan plan, CastleMason mason)
    {
        this.plan = plan;
        m = mason;
        things = new CastleThings(plan, mason);
    }

    public void Lay()
    {
        Stables();
        Range();
        Hall(new Vector2(-276f, 118f), new Vector2(0f, -1f), 17f, 4.6f, 4.4f, 6);
        Smith(new Vector2(-181f, 46f));
        KitchenGarden();
        Kennels();
        Garden(GardenNorth, new Vector2(0f, 1f));
        Garden(GardenSouth, new Vector2(0f, -1f));
        things.At(-196f, 14f);
        things.Well();
        foreach (float x in new[] { -170f, -200f, -230f, -260f, -290f, -314f })
            for (int s = -1; s <= 1; s += 2)
            {
                things.At(x, s * 6.4f, s > 0 ? 180f : 0f);
                things.Lamp();
            }
        Parapet();
    }

    void Hall(Vector2 at, Vector2 facing, float w, float d, float high, int bays)
    {
        m.Stand(at, plan.ground.High(at) + 0.12f, facing);
        m.Use(CastleStuff.Rubble, Stone);
        m.Box(-w, w, -0.8f, high, -d, d, CastleMason.Side.Under | CastleMason.Side.Top);
        var was = m.Within(0f, 0f, 0f, 90f);
        m.GableEnd(-d, d, high, d * 1.05f, w, true);
        m.GableEnd(-d, d, high, d * 1.05f, -w, false);
        m.Set(was);
        m.Use(CastleStuff.Tile, Tile);
        m.Gable(-w, w, -d, d, high, d * 1.05f, 0.45f, 0.18f, false);
        var face = new CastleFront(m, new Vector2(w, d), new Vector2(-w, d));
        for (int k = 0; k < bays; k++)
        {
            float u = (k + 0.5f) * w * 2f / bays;
            if (k % 3 == 1) face.Door(u, 0f, 1.3f, 2.3f, new Color32(92, 66, 44, 255), true);
            else face.Window(u, 1.1f, 2.5f, 1.1f, new Color32(72, 88, 112, 255), true, true);
        }
    }

    void Stables()
    {
        const float wing = 15f, depth = 3.4f, yard = 10f;
        StableRange(StableYard + new Vector2(0f, yard + depth), new Vector2(0f, -1f), wing + depth * 2f);
        StableRange(StableYard + new Vector2(-wing - depth, -1f), new Vector2(1f, 0f), yard - 1.5f);
        StableRange(StableYard + new Vector2(wing + depth, -1f), new Vector2(-1f, 0f), yard - 1.5f);
        things.At(StableYard.x + 4f, StableYard.y - 1f, 90f);
        things.Trough(2f);
        things.At(StableYard.x - 7f, StableYard.y - 3f, 30f);
        things.Hayrick(1.7f, 3.4f);
        things.At(StableYard.x + 9.6f, StableYard.y - 5.5f, 200f);
        things.Cart(true);
        things.At(StableYard.x - 1f, StableYard.y + 5f, 100f);
        Horse(new Color32(112, 74, 48, 255));
        things.At(StableYard.x + 7f, StableYard.y + 1.6f, 250f);
        Horse(new Color32(70, 56, 48, 255));
        things.Fence(StableYard + new Vector2(-wing + 0.4f, -yard - 1f), StableYard + new Vector2(-3f, -yard - 1f));
        things.Fence(StableYard + new Vector2(3f, -yard - 1f), StableYard + new Vector2(wing - 0.4f, -yard - 1f));
    }

    void StableRange(Vector2 at, Vector2 facing, float w)
    {
        const float d = 3.4f, high = 3.5f;
        m.Stand(at, plan.ground.High(at) + 0.06f, facing);
        m.Use(CastleStuff.Rubble, Stone);
        m.Box(-w, w, -0.8f, high, -d, -d + 0.5f, CastleMason.Side.Under);
        for (int s = -1; s <= 1; s += 2) m.Box(s * w - (s > 0 ? 0.5f : 0f), s * w + (s > 0 ? 0f : 0.5f), -0.8f, high, -d + 0.5f, d, CastleMason.Side.Under | CastleMason.Side.Top);
        m.Use(CastleStuff.Straw, CastleThings.Hay, CastleSeen.Close);
        m.Box(-w + 0.5f, w - 0.5f, -0.4f, 0.02f, -d + 0.5f, d - 0.1f, CastleMason.Side.Under);
        int stalls = Mathf.RoundToInt((w * 2f - 1f) / 3f);
        for (int k = 0; k <= stalls; k++)
        {
            float x = Mathf.Lerp(-w + 0.5f, w - 0.5f, k / (float)stalls);
            m.Use(CastleStuff.Timber, Oak, CastleSeen.Wide);
            m.Cube(Mathf.Clamp(x, -w + 0.3f, w - 0.3f), 0f, d - 0.15f, 0.26f, high, 0.26f, CastleMason.Side.Under);
            if (k == stalls) continue;
            float mid = x + (w * 2f - 1f) / stalls * 0.5f;
            m.Use(CastleStuff.Planks, CastleThings.Pale, CastleSeen.Close);
            if (k > 0) m.Box(x - 0.05f, x + 0.05f, 0f, 1.5f, -d + 0.5f, d - 1.4f, CastleMason.Side.Under);
            m.Box(mid - 0.7f, mid + 0.7f, 0.75f, 1.1f, -d + 0.5f, -d + 1f);
            m.Use(CastleStuff.Straw, CastleThings.Hay, CastleSeen.Close);
            m.Box(mid - 0.6f, mid + 0.6f, 1.05f, 1.22f, -d + 0.52f, -d + 0.98f, CastleMason.Side.Under);
            if (k % 3 != 1) continue;
            var was = m.Within(mid, 0.02f, -0.5f, 172f);
            Horse(k % 2 == 0 ? new Color32(126, 88, 58, 255) : new Color32(178, 160, 132, 255));
            m.Set(was);
        }
        m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
        m.Box(-w, w, high - 0.25f, high, d - 0.3f, d);
        m.Use(CastleStuff.Tile, Tile);
        m.Gable(-w, w, -d, d, high, d * 0.95f, 0.5f, 0.18f, false);
        m.Use(CastleStuff.Planks, CastleThings.Pale);
        var turned = m.Within(0f, 0f, 0f, 90f);
        m.GableEnd(-d, d, high, d * 0.95f, w, true);
        m.GableEnd(-d, d, high, d * 0.95f, -w, false);
        m.Set(turned);
    }

    void Horse(Color32 coat)
    {
        bool was = m.solid;
        m.solid = false;
        var mane = new Color32((byte)(coat.r * 0.45f), (byte)(coat.g * 0.45f), (byte)(coat.b * 0.45f), 255);
        m.Use(CastleStuff.Skin, coat, CastleSeen.Close);
        m.Eight(i => new Vector3((i & 1) == 0 ? -0.29f : 0.29f, (i & 2) == 0 ? 0.92f : (i & 4) == 0 ? 1.52f : 1.56f, (i & 4) == 0 ? -0.85f : 0.7f));
        foreach (var (x, z) in new[] { (-0.18f, -0.72f), (0.18f, -0.72f), (-0.18f, 0.56f), (0.18f, 0.56f) })
        {
            m.Drum(x, z, 0.055f, 0.12f, 0.08f, 1f, 6, 0f, false);
            m.Drum(x, z, 0.08f, 0.06f, 0f, 0.1f, 6, 0f, false);
        }
        m.Beam(new Vector3(0f, 1.36f, 0.55f), new Vector3(0f, 2.02f, 1.12f), 0.24f, 0.42f);
        m.Beam(new Vector3(0f, 2.08f, 1.02f), new Vector3(0f, 1.74f, 1.62f), 0.2f, 0.26f);
        m.Use(CastleStuff.Skin, mane, CastleSeen.Close);
        m.Beam(new Vector3(0f, 1.66f, 0.5f), new Vector3(0f, 2.22f, 0.98f), 0.07f, 0.2f);
        m.Beam(new Vector3(0f, 1.46f, -0.86f), new Vector3(0f, 0.7f, -1.06f), 0.12f, 0.14f);
        foreach (float s in new[] { -0.07f, 0.07f }) m.Drum(s, 1.02f, 0.045f, 0.01f, 2.14f, 2.3f, 4, 0f, false);
        m.solid = was;
    }

    void Range()
    {
        for (int k = 0; k < Butts.Length; k++) Butt(new Vector2(RangeLine.x - Butts[k], RangeLine.y + 13f - k * 13f), k);
        float back = RangeLine.x - 66f;
        m.Set(CastleMason.Flat);
        float y = plan.recipe.castle.ground;
        m.Use(CastleStuff.Grass, new Color32(104, 122, 62, 255));
        m.Pavilion(back - 5f, back, RangeLine.y - 21f, RangeLine.y + 21f, y - 0.2f, y + 3f, 2f, 3f);
        for (int s = -1; s <= 1; s += 2) things.Fence(new Vector2(RangeLine.x + 2f, RangeLine.y + s * 21f), new Vector2(back, RangeLine.y + s * 21f), 1.1f);
        m.Set(CastleMason.Flat);
        for (float z = -19f; z <= 19.1f; z += 3.8f)
        {
            bool gap = Mathf.Abs(z) < 0.1f;
            m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
            m.Cube(RangeLine.x - 0.8f, y - 0.2f, RangeLine.y + z, 0.1f, 1.2f, 0.1f, CastleMason.Side.Under);
            if (gap || z > 19f) continue;
            m.solid = false;
            m.Use(CastleStuff.Straw, new Color32(196, 170, 118, 255), CastleSeen.Close);
            for (int i = 0; i < 4; i++)
            {
                float a = i / 4f, b = (i + 1f) / 4f;
                m.Beam(new Vector3(RangeLine.x - 0.8f, y + 0.92f - Mathf.Sin(a * Mathf.PI) * 0.2f, RangeLine.y + z + a * 3.8f), new Vector3(RangeLine.x - 0.8f, y + 0.92f - Mathf.Sin(b * Mathf.PI) * 0.2f, RangeLine.y + z + b * 3.8f), 0.045f, 0.045f, CastleMason.Side.Ends);
            }
            m.solid = true;
        }
        Racks();
    }

    void Butt(Vector2 at, int k)
    {
        m.Stand(at, plan.ground.High(at), new Vector2(1f, 0f));
        m.Use(CastleStuff.Straw, CastleThings.Hay, CastleSeen.Wide);
        m.Eight(i => new Vector3((i & 1) == 0 ? -1.15f : 1.15f, (i & 2) == 0 ? 0.35f : 2.2f, ((i & 4) == 0 ? -0.35f : 0.2f) - ((i & 2) == 0 ? 0f : 0.3f)));
        m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2) m.Beam(new Vector3(s * 1f, -0.1f, -1f), new Vector3(s * 0.9f, 2.3f, -0.45f), 0.12f, 0.12f);
        for (int s = -1; s <= 1; s += 2) m.Beam(new Vector3(s * 1f, -0.1f, 0.25f), new Vector3(s * 0.9f, 2.3f, -0.4f), 0.12f, 0.12f);
        m.solid = false;
        Color32[] rings = { new(226, 220, 204, 255), new(60, 84, 124, 255), new(166, 50, 42, 255), new(222, 178, 78, 255) };
        for (int r = 0; r < 4; r++)
        {
            m.Use(CastleStuff.Cloth, rings[r], CastleSeen.Wide);
            float size = 0.78f - r * 0.19f, y = 1.28f;
            for (int i = 0; i < 14; i++)
            {
                Vector2 a = CastleMason.Round(size, i * 360f / 14f), b = CastleMason.Round(size, (i + 1) * 360f / 14f);
                Vector3 P(Vector2 p) => new(p.x, y + p.y, 0.215f + r * 0.012f - (y + p.y - 0.35f) * 0.162f);
                m.Three(P(Vector2.zero), P(a), P(b));
            }
        }
        m.Use(CastleStuff.Timber, new Color32(176, 148, 104, 255), CastleSeen.Close);
        for (int i = 0; i < 5; i++)
        {
            float x = (Seeded.Unit(k, i, 1) - 0.5f) * 1.1f, y = 0.8f + Seeded.Unit(k, i, 2) * 1f;
            bool spear = i == 0;
            m.Beam(new Vector3(x, y, -0.05f), new Vector3(x + (Seeded.Unit(k, i, 3) - 0.5f) * 0.2f, y + (spear ? 0.45f : 0.12f), spear ? 1.7f : 0.72f), spear ? 0.04f : 0.02f, spear ? 0.04f : 0.02f);
        }
        m.solid = true;
    }

    void Racks()
    {
        foreach (float z in new[] { -11f, 11f })
        {
            m.Stand(RangeLine + new Vector2(3.4f, z), plan.recipe.castle.ground, new Vector2(-1f, 0f));
            m.Use(CastleStuff.Timber, Oak, CastleSeen.Close);
            for (int s = -1; s <= 1; s += 2) m.Cube(s * 1.3f, 0f, 0f, 0.12f, 1.5f, 0.12f);
            m.Box(-1.4f, 1.4f, 1.28f, 1.38f, -0.06f, 0.06f);
            m.Box(-1.4f, 1.4f, 0.2f, 0.3f, -0.12f, 0.12f);
            m.solid = false;
            for (int k = 0; k < 7; k++)
            {
                float x = -1.05f + k * 0.35f;
                m.Use(CastleStuff.Timber, new Color32(170, 140, 96, 255), CastleSeen.Close);
                m.Beam(new Vector3(x, 0.25f, 0.2f), new Vector3(x + 0.03f, 2.1f, -0.1f), 0.04f, 0.04f);
                m.Use(CastleStuff.Iron, new Color32(120, 122, 126, 255), CastleSeen.Close);
                m.Beam(new Vector3(x + 0.03f, 2.08f, -0.1f), new Vector3(x + 0.035f, 2.34f, -0.14f), 0.07f, 0.02f);
            }
            m.solid = true;
        }
    }

    void Smith(Vector2 at)
    {
        m.Stand(at, plan.ground.High(at) + 0.08f, new Vector2(-1f, 0f));
        const float w = 5.4f, d = 3.6f, high = 3.5f;
        m.Use(CastleStuff.Rubble, Stone);
        m.Box(-w, w, -0.8f, high, -d, -d + 0.6f, CastleMason.Side.Under);
        m.Box(-w, -w + 0.5f, -0.8f, high, -d + 0.6f, d, CastleMason.Side.Under);
        m.Box(w - 3.6f, w, -0.8f, high, -d + 0.6f, d, CastleMason.Side.Under | CastleMason.Side.Top);
        m.Use(CastleStuff.Timber, Oak, CastleSeen.Wide);
        m.Box(-w, w, high - 0.28f, high, d - 0.3f, d);
        m.Cube(-1.6f, 0f, d - 0.15f, 0.28f, high, 0.28f);
        m.Use(CastleStuff.Rubble, new Color32(150, 130, 110, 255), CastleSeen.Wide);
        m.Box(-4.6f, -2.6f, 0f, 1f, -d + 0.6f, -d + 2f);
        m.Pavilion(-4.6f, -2.6f, -d + 0.6f, -d + 2f, 2.2f, high + 0.3f, 0.6f, 0.4f);
        m.Box(-4f, -3.1f, high, high + 5.2f, -d + 0.7f, -d + 1.5f);
        m.Use(CastleStuff.Lamp, new Color32(255, 118, 40, 255), CastleSeen.Wide);
        m.Drum(-3.6f, -d + 1.3f, 0.5f, 0.2f, 1f, 1.3f, 7);
        m.Use(CastleStuff.Iron, new Color32(64, 62, 62, 255), CastleSeen.Close);
        m.Cube(-1.4f, 0f, -0.2f, 0.42f, 0.62f, 0.42f);
        m.Cube(-1.4f, 0.62f, -0.2f, 0.9f, 0.2f, 0.26f);
        m.Use(CastleStuff.Tile, Tile);
        m.Gable(-w, w, -d, d, high, d, 0.5f, 0.18f, false);
        new CastleFront(m, new Vector2(w, d), new Vector2(w - 3.6f, d)).Door(1.8f, 0f, 1.2f, 2.2f, new Color32(92, 66, 44, 255), true);
    }

    void KitchenGarden()
    {
        var mid = new Vector2(-282f, -112f);
        const float w = 15f, d = 9f;
        foreach (var (a, b) in new[] { (new Vector2(-w, -d), new Vector2(w, -d)), (new Vector2(-w, -d), new Vector2(-w, d)), (new Vector2(w, -d), new Vector2(w, d)), (new Vector2(-w, d), new Vector2(-1.6f, d)), (new Vector2(1.6f, d), new Vector2(w, d)) }) things.Wall(mid + a, mid + b, 1.7f);
        Color32[] greens = { new(98, 128, 58, 255), new(124, 142, 70, 255), new(82, 112, 74, 255), new(140, 120, 66, 255) };
        for (int k = 0; k < 12; k++) KitchenBed(mid, k / 2, k % 2, greens[(k / 2 * 3 + k % 2) % 4]);
    }

    void KitchenBed(Vector2 mid, int i, int j, Color32 green)
    {
        float x = mid.x - 12f + i * 4.8f + (i > 2 ? 0.4f : -0.4f), z = mid.y - 4.4f + j * 7.4f, y = plan.ground.High(new Vector2(x, z));
        m.Set(CastleMason.Flat);
        m.Use(CastleStuff.Planks, CastleThings.Pale, CastleSeen.Close);
        m.Box(x - 1.7f, x + 1.7f, y - 0.2f, y + 0.24f, z - 2.3f, z + 2.3f, CastleMason.Side.Under);
        m.solid = false;
        m.Use(CastleStuff.Leaf, green, CastleSeen.Close);
        for (int r = 0; r < 4; r++)
            for (float u = -2f; u < 2.1f; u += 0.55f) m.Drum(x - 1.2f + r * 0.8f, z + u, 0.24f, 0.08f, y + 0.22f, y + 0.5f + 0.25f * Seeded.Unit(i * 9 + j, r, (int)(u * 10f)), 5);
        m.solid = true;
    }

    void Kennels()
    {
        for (int k = 0; k < 4; k++)
        {
            things.At(-228f + k * 3.4f, -120f, 0f);
            m.Use(CastleStuff.Planks, new Color32(140, 108, 74, 255), CastleSeen.Close);
            m.Box(-0.8f, 0.8f, 0f, 1f, -0.9f, 0.7f, CastleMason.Side.Under | CastleMason.Side.Top);
            m.GableEnd(-0.8f, 0.8f, 1f, 0.7f, 0.7f, true);
            m.GableEnd(-0.8f, 0.8f, 1f, 0.7f, -0.9f, false);
            m.Use(CastleStuff.Tile, Tile, CastleSeen.Close);
            m.Gable(-0.8f, 0.8f, -0.9f, 0.7f, 1f, 0.7f, 0.15f, 0.08f, true);
            m.Use(CastleStuff.Iron, new Color32(26, 22, 18, 255), CastleSeen.Close);
            m.Quad(new Vector3(0.35f, 0.05f, 0.72f), new Vector3(-0.35f, 0.05f, 0.72f), new Vector3(-0.35f, 0.8f, 0.72f), new Vector3(0.35f, 0.8f, 0.72f));
        }
        things.Fence(new Vector2(-230.5f, -122.5f), new Vector2(-230.5f, -112f));
        things.Fence(new Vector2(-215f, -122.5f), new Vector2(-215f, -112f));
        things.Fence(new Vector2(-230.5f, -112f), new Vector2(-224.5f, -112f));
        things.Fence(new Vector2(-221.5f, -112f), new Vector2(-215f, -112f));
    }

    void Garden(Vector2 at, Vector2 out_)
    {
        m.Stand(at, plan.recipe.castle.ground + 0.02f, out_);
        const float w = 26f, near = -36f, far = 33f;
        void Green(float x0, float x1, float z0, float z1, float high, float y = 0f)
        {
            m.Use(CastleStuff.Leaf, Hedge, CastleSeen.Wide);
            m.Pavilion(x0, x1, z0, z1, y - 0.1f, y + high, 0.08f, 0.08f);
        }
        void Grass(float x0, float x1, float z0, float z1)
        {
            m.Use(CastleStuff.Grass, Lawn, CastleSeen.Wide);
            m.Box(x0, x1, -0.1f, 0.06f, z0, z1, CastleMason.Side.Under);
        }
        void Cypress(float x, float z, float high)
        {
            m.Use(CastleStuff.Leaf, new Color32(58, 84, 46, 255), CastleSeen.Wide);
            m.Drum(x, z, 0.55f, 0.8f, 0f, high * 0.3f, 8, 0f, false);
            m.Drum(x, z, 0.8f, 0.05f, high * 0.3f, high, 8, 0f, false);
        }
        m.Use(CastleStuff.Gravel, Gravel, CastleSeen.Wide);
        m.Box(-w, w, -0.3f, 0.02f, near + 4f, far, CastleMason.Side.Under);
        for (int s = -1; s <= 1; s += 2)
        {
            Green(s > 0 ? w - 1.2f : -w, s > 0 ? w : -w + 1.2f, near + 10f, far - 1.3f, 2.4f);
            Green(s > 0 ? 3f : -w, s > 0 ? w : -3f, far - 1.2f, far, 2.4f);
            for (int k = 0; k < 2; k++)
            {
                float z0 = near + 15f + k * 27.5f, z1 = z0 + 19f, x0 = s > 0 ? 5f : -20f, x1 = s > 0 ? 20f : -5f;
                Grass(x0, x1, z0, z1);
                Green(x0, x1, z0, z0 + 0.7f, 0.75f);
                Green(x0, x1, z1 - 0.7f, z1, 0.75f);
                Green(s > 0 ? x0 : x1 - 0.7f, s > 0 ? x0 + 0.7f : x1, z0, z1, 0.75f);
                foreach (var (x, z) in new[] { (x0 + 1.6f, z0 + 1.8f), (x1 - 1.6f, z0 + 1.8f), (x0 + 1.6f, z1 - 1.8f), (x1 - 1.6f, z1 - 1.8f) }) Cypress(x, z, 5.4f + Seeded.Unit(k, (int)x, 5) * 1.6f);
            }
            Deck(s);
            m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
            m.Cube(s * 2.4f, 0f, far - 0.6f, 1.1f, 3.4f, 1.1f, CastleMason.Side.Under);
            m.Drum(s * 2.4f, far - 0.6f, 0.3f, 0.6f, 3.4f, 4f, 8);
            m.Drum(s * 2.4f, far - 0.6f, 0.6f, 0.1f, 4f, 4.7f, 8);
        }
        Fountain(near + 38f);
    }

    void Deck(int s)
    {
        const float x0 = 9f, x1 = 17.5f, z0 = -34f, z1 = -15f, top = 4.9f;
        float a = s > 0 ? x0 : -x1, b = s > 0 ? x1 : -x0;
        m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
        m.Box(a, b, top - 0.5f, top, z0, z1);
        foreach (float x in new[] { a + 0.6f, b - 0.6f })
            foreach (float z in new[] { z0 + 1f, (z0 + z1) * 0.5f, z1 - 1f }) m.Drum(x, z, 0.4f, 0.34f, 0f, top - 0.5f, 10, 0f, false);
        m.Use(CastleStuff.Leaf, Hedge, CastleSeen.Wide);
        m.Box(a - 0.15f, b + 0.15f, top - 0.05f, top + 0.35f, z0 - 0.15f, z1 + 0.15f, CastleMason.Side.Under);
        m.solid = false;
        m.Use(CastleStuff.Leaf, new Color32(92, 122, 56, 255), CastleSeen.Close);
        for (int k = 0; k < 26; k++)
        {
            float u = Mathf.Lerp(a, b, (k + 0.5f) / 26f), fall = 0.5f + 1.5f * Seeded.Unit(k, s + 3, 1);
            m.Three(new Vector3(u + 0.26f, top + 0.1f, z1 + 0.2f), new Vector3(u - 0.26f, top + 0.1f, z1 + 0.2f), new Vector3(u, top - fall, z1 + 0.17f));
            float v = Mathf.Lerp(z0, z1, (k + 0.5f) / 26f), x = s > 0 ? a - 0.2f : b + 0.2f;
            m.Three(new Vector3(x, top + 0.1f, v + 0.4f), new Vector3(x, top + 0.1f, v - 0.4f), new Vector3(x, top - fall * 0.8f, v));
        }
        m.solid = true;
    }

    void Fountain(float z)
    {
        m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
        m.Ring(0f, z, 3.4f, 4f, -0.2f, 0.95f, 16);
        m.Use(CastleStuff.Water, new Color32(70, 104, 112, 255), CastleSeen.Wide);
        m.Drum(0f, z, 3.45f, 3.45f, 0f, 0.62f, 16);
        m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
        m.Drum(0f, z, 0.95f, 0.45f, 0.5f, 2.4f, 10, 0f, false);
        m.Drum(0f, z, 0.45f, 2f, 2.4f, 2.9f, 12, 0f, true);
        m.Drum(0f, z, 0.35f, 0.22f, 2.9f, 4.4f, 10, 0f, false);
        m.Drum(0f, z, 0.22f, 0.55f, 4.4f, 4.9f, 10, 0f, false);
        m.Drum(0f, z, 0.55f, 0.06f, 4.9f, 5.6f, 10, 0f, false);
    }

    void Parapet()
    {
        m.Set(CastleMason.Flat);
        m.trim = Dressed;
        Vector2? last = null;
        for (float z = -128f; z <= 128.1f; z += 4f)
        {
            float x = -455f;
            while (x < -400f && plan.ground.High(new Vector2(x, z)) < plan.recipe.castle.ground - 0.5f) x += 0.5f;
            var p = new Vector2(x + 1.6f, z);
            if (last is { } q)
            {
                float y = plan.recipe.castle.ground;
                m.Use(CastleStuff.Rubble, Stone, CastleSeen.Wide);
                m.Wall(q, p, y - 1.5f, y + 1.05f, 0.5f);
                m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Close);
                m.Wall(q, p, y + 1.05f, y + 1.2f, 0.7f);
            }
            last = p;
        }
    }
}
