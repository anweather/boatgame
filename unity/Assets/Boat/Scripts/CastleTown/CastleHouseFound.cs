using UnityEngine;

// Two rooms of the lord's house for whoever looks (#1824); nothing says so anywhere. The library has one bookcase that does not stand quite straight: behind it is a narrow room with two stools, a lamp somebody left burning and a slit from where one sees who goes by in the hall, and is not seen. And on a table stands this very town, its walls, its houses and its castle, all dark but for one window: the one of the room where the table stands.
public sealed partial class CastleHouse
{
    public const int LibraryStorey = 1, LibraryQuarter = 1, SmallStorey = 1;

    static readonly Color32 SmallWalls = new(204, 193, 166, 255);
    public const float SlitAt = 21.5f, BehindBooks = 21.75f, CaseAjar = 10.9f, InSmall = 1f / 235f;
    const float CaseWide = 1.36f, CasesFrom = 20.75f;

    static bool HasSlit(int storey, int quarter) => storey == LibraryStorey && quarter == LibraryQuarter;

    void Library()
    {
        const string room = "the library";
        for (int k = 0; k < 6; k++)
        {
            float z = 7.45f + CaseWide * (k + 0.5f);
            if (Mathf.Abs(z - CaseAjar) > CaseWide * 0.5f) Shelf(CasesFrom, z, -90f, CaseWide, 3.3f, 51 + k);
            else Shelf(CasesFrom - 0.62f, z + 0.86f, -28f, CaseWide, 3.3f, 51 + k);
        }
        float end = 7.45f + CaseWide * 6f;
        Wood(Walnut);
        m.Box(CasesFrom - 0.22f, 22.7f, floor, floor + 3.38f, end, end + 0.08f, CastleMason.Side.Under);
        Behind();
        Shelf(8f, 14.6f, 90f, 3.4f, 3f, 57);
        Board3(13.4f, 14.6f, 2.8f, 1.2f);
        Chair(13.4f, 13.4f, 0f, 1.2f, true);
        Chair(14.8f, 16f, 200f, 1.2f, true);
        Rug(13.6f, 14.8f, 4.4f, 4.2f, Cloths[2]);
        Candle(12.4f, 0.76f, 14.6f);
        for (int k = 0; k < 4; k++) Cloth(13f + 0.35f * k, 13.28f + 0.35f * k, 0.762f, 0.8f + 0.03f * (k % 2), 14.5f - 0.1f * k, 14.85f - 0.1f * k, Cloths[k]);
        Is(room, 13.4f, 13.4f, Sat, 0f, CastleRole.Noble, "chin in hand, on a seat", 9f, 21f);
    }

    void Behind()
    {
        foreach (float z in new[] { 8.2f, 9.3f })
        {
            Wood(new Color32(140, 104, 66, 255));
            m.Drum(BehindBooks + 0.2f, z, 0.17f, 0.17f, floor + 0.4f, floor + 0.45f, 9);
            for (int k = 0; k < 3; k++)
            {
                Vector2 foot = CastleMason.Round(0.13f, k * 120f);
                m.Beam(new Vector3(BehindBooks + 0.2f + foot.x * 1.2f, floor, z + foot.y * 1.2f), new Vector3(BehindBooks + 0.2f + foot.x * 0.8f, floor + 0.4f, z + foot.y * 0.8f), 0.035f, 0.035f);
            }
        }
        Wood(Walnut);
        m.Box(22.25f, 22.68f, floor + 0.72f, floor + 0.76f, 12.6f, 15.2f);
        Candle(22.46f, 0.76f, 13.3f);
        ToyBoat(22.46f, 0.74f, 14.2f, 1.1f, 8f);
        Cloth(21.2f, 22.5f, 0f, 0.09f, 13.5f, 15.3f, Cloths[0]);
        Cloth(21.3f, 21.8f, 0.09f, 0.24f, 14.9f, 15.3f, new Color32(226, 216, 196, 255));
        m.solid = false;
        m.Use(CastleStuff.Plaster, new Color32(72, 60, 50, 255), CastleSeen.Near);
        for (int k = 0; k < 11; k++) m.Box(22.69f, 22.695f, floor + 0.95f + 0.055f * k, floor + 0.965f + 0.055f * k, 10.2f, k % 4 == 3 ? 10.34f : 10.27f);
        m.solid = true;
    }

    Vector3 Small(Vector2 at, float high) => new(12.9f + (at.x - 40f) * InSmall, floor + 0.86f + Mathf.Max(0f, high) * InSmall * 1.25f, 14.8f + at.y * InSmall);

    void TownInSmall()
    {
        const string room = "the room with the town in small";
        Board3(12.9f, 14.8f, 4.9f, 2.3f, 0.84f);
        m.solid = false;
        m.Use(CastleStuff.Water, new Color32(52, 84, 96, 255), CastleSeen.Hand);
        m.Box(10.5f, 15.3f, floor + 0.84f, floor + 0.856f, 13.7f, 15.9f, CastleMason.Side.Under);
        SmallLand();
        SmallTown();
        SmallCastle();
        m.solid = true;
        foreach (float x in new[] { 11.2f, 14.6f }) Chair(x, 17f, 180f, 1f);
        Is(room, 13.4f, 13.2f, 0f, 0f, CastleRole.Child, "hands on the hips, standing", 9f, 19f);
        Is(room, 14.6f, 17f, Sat, 180f, CastleRole.Noble, "whittling, on a seat", 9f, 20f);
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
                m.Use(CastleStuff.Grass, town ? new Color32(150, 138, 112, 255) : field ? new Color32(178, 156, 92, 255) : new Color32(86, 104, 62, 255), CastleSeen.Hand);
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
            m.Use(CastleStuff.Plaster, new Color32(218, 206, 178, 255), CastleSeen.Hand);
            SmallBox(p.at, p.Side, p.facing, w, d, low, eaves);
            m.Use(CastleStuff.Tile, p.seed % 3 == 0 ? new Color32(140, 76, 54, 255) : new Color32(156, 88, 60, 255), CastleSeen.Hand);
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
                m.Use(CastleStuff.Rubble, new Color32(182, 172, 150, 255), CastleSeen.Hand);
                m.Drum(foot.x, foot.z, 4.4f * InSmall, 4.4f * InSmall, foot.y, Small(wall.points[k], top + 4f).y, 6, 0f, false);
                m.Use(CastleStuff.Slate, Roof, CastleSeen.Hand);
                m.Drum(foot.x, foot.z, 5f * InSmall, 0.0004f, Small(wall.points[k], top + 4f).y, Small(wall.points[k], top + 12f).y, 6, 0f, false);
                if (k + 1 == wall.points.Length) break;
                Vector2 a = wall.points[k], b = wall.points[k + 1], way = (b - a).normalized;
                m.Use(CastleStuff.Rubble, new Color32(182, 172, 150, 255), CastleSeen.Hand);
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
        m.Use(CastleStuff.Ashlar, SmallWalls, CastleSeen.Hand);
        SmallBox(plan.middle, east, north, Half, Half, ground - 4f, ground + Terrace);
        void Round(Vector2 at, float r, float top, float tip)
        {
            Vector3 foot = Small(at, ground - 4f);
            m.Use(CastleStuff.Ashlar, SmallWalls, CastleSeen.Hand);
            m.Drum(foot.x, foot.z, r * InSmall, r * InSmall, foot.y, Small(at, top).y, 10, 0f, false);
            m.Use(CastleStuff.Slate, Roof, CastleSeen.Hand);
            m.Drum(foot.x, foot.z, r * 1.06f * InSmall, 0.0008f, Small(at, top).y, Small(at, tip).y, 10, 0f, false);
        }
        foreach (var (u, v) in new[] { (-1f, -1f), (1f, -1f), (-1f, 1f), (1f, 1f) }) Round(plan.middle + new Vector2(u, v) * TowerAt, TowerOut, ground + Terrace + 4f, ground + Terrace + 27f);
        m.Use(CastleStuff.Slate, Roof, CastleSeen.Hand);
        SmallBox(plan.middle, east, north, 24f, 24f, ground + Terrace, ground + Terrace + 14f);
        for (int k = 0; k < 14; k++) Round(plan.middle + CastleMason.Round(15f + 8f * (k % 2), k * 25.7f), 1.6f, ground + Terrace + 22f + 3f * (k % 3), ground + Terrace + 26f + 3f * (k % 3));
        Round(plan.middle, 5f, ground + Terrace + 34f, ground + Tip);
        m.Use(CastleStuff.Glass, new Color32(30, 34, 44, 255), CastleSeen.Hand);
        for (int storey = 0; storey < Storeys; storey++)
            for (int side = 0; side < 4; side++)
                for (int k = 0; k < 6; k++) SmallPane(side, storey, RoomBays[k % 3] * (k < 3 ? 1f : -1f), false);
        SmallPane(0, SmallStorey, RoomBays[1], true);
    }

    void SmallPane(int side, int storey, float along, bool lit)
    {
        Vector2 out_ = side switch { 0 => new(1f, 0f), 1 => new(0f, -1f), 2 => new(-1f, 0f), _ => new(0f, 1f) }, way = CastleLine.Left(out_), at = plan.middle + out_ * (Half + (lit ? 0.9f : 0.5f)) + way * along;
        if (lit) m.Use(CastleStuff.Lamp, Flame, CastleSeen.Hand);
        float y = plan.recipe.castle.ground + Base + storey * Storey;
        SmallBox(at, way, out_, lit ? 1.5f : 1.1f, 0.3f, y + 1.1f, y + 5.4f);
    }
}
