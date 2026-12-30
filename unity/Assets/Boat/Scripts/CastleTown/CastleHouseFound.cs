using UnityEngine;

// Two rooms of the lord's house for whoever looks (#1824); nothing says so anywhere. The library has one bookcase that does not stand quite straight: behind it is a narrow room with two stools, a lamp somebody left burning and a slit from where one sees who goes by in the hall, and is not seen. And on a table stands this very town, its walls, its houses and its castle, all dark but for one window: the one of the room where the table stands.
public sealed partial class CastleHouse
{
    public const int LibraryStorey = 1, LibraryQuarter = 1, SmallStorey = 1;

    static readonly Color32 SmallWalls = new(204, 193, 166, 255), Flame = new(255, 196, 112, 255);
    public const float SlitAt = 21.5f, BehindFrom = 13.6f, BehindTo = 8.2f, InSmall = 1f / 235f;

    static bool HasSlit(int storey, int quarter) => storey == LibraryStorey && quarter == LibraryQuarter;

    void Behind(CastleFit f)
    {
        f.Wood(CastleFit.Oak);
        m.Box(BehindFrom - 0.1f, BehindFrom, 0f, Storey - Floor, 0f, BehindTo + 0.1f, CastleMason.Side.Under | CastleMason.Side.Top);
        m.Box(BehindFrom, 15.4f, 0f, Storey - Floor, BehindTo, BehindTo + 0.1f, CastleMason.Side.Under | CastleMason.Side.Top);
        foreach (float z in new[] { 0.9f, 2f }) f.Stool(BehindFrom + 0.55f, z, 0.45f, CastleFit.PaleOak);
        f.Wood(CastleFit.Walnut);
        m.Box(14.95f, 15.38f, 0.72f, 0.76f, 5.4f, 7.9f);
        f.Candle(15.16f, 0.76f, 5.9f);
        f.Coals(15.1f, 1.05f, 5.9f, 1f);
        ToyBoat(15.16f, 0.76f, 6.9f, 1.1f, 8f);
        f.Soft(() =>
        {
            f.Use(CastleStuff.Cloth, CastleFit.Crimson);
            m.Box(13.8f, 15.2f, 0f, 0.09f, 6.2f, 8f, CastleMason.Side.Under);
            f.Use(CastleStuff.Cloth, CastleFit.Linen);
            m.Box(13.9f, 14.5f, 0.09f, 0.24f, 7.6f, 8f, CastleMason.Side.Under);
            f.Use(CastleStuff.Plaster, new Color32(72, 60, 50, 255));
            for (int k = 0; k < 11; k++) m.Box(15.385f, 15.395f, 0.95f + 0.055f * k, 0.965f + 0.055f * k, 4.85f, k % 4 == 3 ? 4.99f : 4.92f, CastleMason.Side.Right);
        });
    }

    void ToyBoat(float x, float y, float z, float size, float turn)
    {
        var was = m.Within(x, y, z, turn);
        m.solid = false;
        m.Use(CastleStuff.Planks, new Color32(156, 112, 70, 255), CastleSeen.Room);
        m.Loft(new[] { new Vector3(0f, 0.05f, -0.2f) * size, new Vector3(0f, 0.04f, -0.08f) * size, new Vector3(0f, 0.04f, 0.08f) * size, new Vector3(0f, 0.06f, 0.22f) * size }, new[] { new Vector2(0.035f, 0.03f) * size, new Vector2(0.065f, 0.04f) * size, new Vector2(0.06f, 0.04f) * size, new Vector2(0.008f, 0.015f) * size }, 7);
        m.Beam(new Vector3(0f, 0.06f, 0.02f) * size, new Vector3(0f, 0.36f, 0.02f) * size, 0.012f, 0.012f);
        m.Use(CastleStuff.Cloth, new Color32(196, 74, 56, 255), CastleSeen.Room);
        m.Three(new Vector3(0.004f, 0.34f, 0.02f) * size, new Vector3(0.004f, 0.1f, 0.02f) * size, new Vector3(0.05f, 0.1f, -0.17f) * size);
        m.solid = true;
        m.Set(was);
    }

    Vector3 Small(Vector2 at, float high) => new(CastleRoomMaps.Middle.x + (at.x - 40f) * InSmall, 0.86f + Mathf.Max(0f, high) * InSmall * 1.25f, CastleRoomMaps.Middle.z + at.y * InSmall);

    void TownInSmall(CastleFit f)
    {
        Vector3 c = CastleRoomMaps.Middle;
        m.solid = false;
        m.Use(CastleStuff.Water, new Color32(52, 84, 96, 255), CastleSeen.Room);
        m.Box(c.x - 2.42f, c.x + 2.42f, 0.84f, 0.856f, c.z - 1.12f, c.z + 1.12f, CastleMason.Side.Under);
        SmallLand();
        SmallTown();
        SmallCastle();
        m.solid = true;
    }

    void SmallLand()
    {
        const float step = 26f;
        for (float x = -448f; x < 505f; x += step)
            for (float z = -234f; z < 233f; z += step)
            {
                Vector2 a = new(x, z), b = new(x + step, z), c = new(x + step, z + step), d = new(x, z + step);
                float ha = plan.ground.High(a), hb = plan.ground.High(b), hc = plan.ground.High(c), hd = plan.ground.High(d);
                if (Mathf.Max(Mathf.Max(ha, hb), Mathf.Max(hc, hd)) < 0.5f) continue;
                bool town = plan.InTown((a + c) * 0.5f), field = !town && z < -110f && x > -160f;
                bool cliff = Mathf.Max(Mathf.Max(ha, hb), Mathf.Max(hc, hd)) - Mathf.Min(Mathf.Min(ha, hb), Mathf.Min(hc, hd)) > 22f;
                m.Use(cliff ? CastleStuff.Rock : CastleStuff.Grass, cliff ? new Color32(176, 164, 140, 255) : town ? new Color32(150, 138, 112, 255) : field ? new Color32(178, 156, 92, 255) : new Color32(86, 104, 62, 255), CastleSeen.Room);
                m.Quad(Small(a, ha), Small(d, hd), Small(c, hc), Small(b, hb));
            }
    }

    void SmallBox(Vector2 at, Vector2 side, Vector2 ahead, float half, float deep, float low, float high)
    {
        m.Eight(i => Small(at + side * ((i & 1) == 0 ? -half : half) + ahead * ((i & 4) == 0 ? -deep : deep), (i & 2) == 0 ? low : high), CastleMason.Side.Under);
    }

    void SmallTown()
    {
        foreach (var p in plan.plots)
        {
            float w = p.wide * 0.5f, d = p.deep * 0.5f, low = p.floor - 2f, eaves = p.floor + (p.use == CastlePlan.Use.Church ? 11f : 7f), ridge = eaves + d * 1.1f;
            m.Use(CastleStuff.Plaster, new Color32(218, 206, 178, 255), CastleSeen.Room);
            SmallBox(p.at, p.Side, p.facing, w, d, low, eaves);
            m.Use(CastleStuff.Tile, p.seed % 3 == 0 ? new Color32(140, 76, 54, 255) : new Color32(156, 88, 60, 255), CastleSeen.Room);
            Vector3 l = Small(p.Spot(-w, 0f), ridge), r = Small(p.Spot(w, 0f), ridge);
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 a = Small(p.Spot(-w, s * d), eaves), b = Small(p.Spot(w, s * d), eaves);
                if (s > 0) m.Quad(a, b, r, l);
                else m.Quad(l, r, b, a);
                m.Three(s > 0 ? a : l, s > 0 ? l : a, Small(p.Spot(-w, 0f), eaves));
                m.Three(s > 0 ? r : b, s > 0 ? b : r, Small(p.Spot(w, 0f), eaves));
            }
        }
        foreach (bool castle in new[] { true, false })
        {
            var wall = castle ? plan.holdWall : plan.townWall;
            for (int k = 0; k < wall.points.Length; k++)
            {
                float top = CastleWalls.WalkHigh(plan, castle, k), low = plan.ground.High(wall.points[k]) - 6f;
                Vector3 foot = Small(wall.points[k], low);
                m.Use(CastleStuff.Rubble, new Color32(182, 172, 150, 255), CastleSeen.Room);
                m.Drum(foot.x, foot.z, 4.4f * InSmall, 4.4f * InSmall, foot.y, Small(wall.points[k], top + 4f).y, 6, 0f, false);
                m.Use(CastleStuff.Slate, Roof, CastleSeen.Room);
                m.Drum(foot.x, foot.z, 5f * InSmall, 0.0004f, Small(wall.points[k], top + 4f).y, Small(wall.points[k], top + 12f).y, 6, 0f, false);
                if (k + 1 == wall.points.Length) break;
                Vector2 a = wall.points[k], b = wall.points[k + 1], way = (b - a).normalized;
                m.Use(CastleStuff.Rubble, new Color32(182, 172, 150, 255), CastleSeen.Room);
                float next = CastleWalls.WalkHigh(plan, castle, k + 1), under = plan.ground.High(b) - 6f;
                Vector2 n = CastleLine.Left(way) * 1.6f;
                m.Eight(i => Small(((i & 1) == 0 ? a : b) + ((i & 4) == 0 ? -n : n), (i & 2) == 0 ? ((i & 1) == 0 ? low : under) : (i & 1) == 0 ? top : next), CastleMason.Side.Under | CastleMason.Side.Ends);
            }
        }
    }

    void SmallCastle()
    {
        float ground = plan.recipe.castle.ground;
        Vector2 east = new(1f, 0f), north = new(0f, 1f);
        m.Use(CastleStuff.Ashlar, SmallWalls, CastleSeen.Room);
        SmallBox(plan.middle, east, north, Half, Half, ground - 4f, ground + Terrace);
        void Round(Vector2 at, float r, float top, float tip)
        {
            Vector3 foot = Small(at, ground - 4f);
            m.Use(CastleStuff.Ashlar, SmallWalls, CastleSeen.Room);
            m.Drum(foot.x, foot.z, r * InSmall, r * InSmall, foot.y, Small(at, top).y, 10, 0f, false);
            m.Use(CastleStuff.Slate, Roof, CastleSeen.Room);
            m.Drum(foot.x, foot.z, r * 1.06f * InSmall, 0.0008f, Small(at, top).y, Small(at, tip).y, 10, 0f, false);
        }
        foreach (var (u, v) in new[] { (-1f, -1f), (1f, -1f), (-1f, 1f), (1f, 1f) }) Round(plan.middle + new Vector2(u, v) * TowerAt, TowerOut, ground + Terrace + 4f, ground + Terrace + 27f);
        m.Use(CastleStuff.Slate, Roof, CastleSeen.Room);
        SmallBox(plan.middle, east, north, 24f, 24f, ground + Terrace, ground + Terrace + 14f);
        for (int k = 0; k < 14; k++) Round(plan.middle + CastleMason.Round(15f + 8f * (k % 2), k * 25.7f), 1.6f, ground + Terrace + 22f + 3f * (k % 3), ground + Terrace + 26f + 3f * (k % 3));
        Round(plan.middle, 5f, ground + Terrace + 34f, ground + Tip);
        m.Use(CastleStuff.Glass, new Color32(30, 34, 44, 255), CastleSeen.Room);
        for (int storey = 0; storey < Storeys; storey++)
            for (int side = 0; side < 4; side++)
                for (int k = 0; k < 6; k++) SmallPane(side, storey, RoomBays[k % 3] * (k < 3 ? 1f : -1f), false);
        SmallPane(0, SmallStorey, RoomBays[1], true);
    }

    void SmallPane(int side, int storey, float along, bool lit)
    {
        Vector2 out_ = side switch { 0 => new(1f, 0f), 1 => new(0f, -1f), 2 => new(-1f, 0f), _ => new(0f, 1f) }, way = CastleLine.Left(out_), at = plan.middle + out_ * (Half + (lit ? 0.9f : 0.5f)) + way * along;
        if (lit) m.Use(CastleStuff.Lamp, Flame, CastleSeen.Room);
        float y = plan.recipe.castle.ground + Base + storey * Storey;
        SmallBox(at, way, out_, lit ? 1.5f : 1.1f, 0.3f, y + 1.1f, y + 5.4f);
    }
}
