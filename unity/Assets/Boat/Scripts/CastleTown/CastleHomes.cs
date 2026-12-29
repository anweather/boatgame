using System.Collections.Generic;
using UnityEngine;

// The common houses of the castle town from their plots (#1824): a stone ground floor, storeys of timber and plaster leaning out over the lane, a steep roof. Shops open to the street with homes above; a stair and a gallery at the back lead up from the alley; a house over an alley's mouth is walked under.
public sealed partial class CastleHomes
{
    static readonly Color32[] Plasters = { new(226, 214, 186, 255), new(218, 196, 154, 255), new(212, 180, 146, 255), new(230, 222, 204, 255), new(206, 188, 164, 255), new(196, 178, 140, 255), new(214, 170, 140, 255) };
    static readonly Color32[] Tiles = { new(148, 78, 54, 255), new(132, 72, 54, 255), new(158, 92, 62, 255), new(118, 70, 56, 255), new(140, 86, 66, 255) };
    static readonly Color32[] Timbers = { new(78, 58, 42, 255), new(64, 48, 38, 255), new(92, 66, 46, 255) };
    static readonly Color32[] Paints = { new(88, 104, 88, 255), new(120, 58, 46, 255), new(72, 88, 112, 255), new(132, 104, 58, 255), new(96, 72, 50, 255) };
    static readonly Color32 FootStone = new(170, 160, 142, 255), Dark = new(20, 18, 16, 255);

    readonly CastlePlan plan;
    readonly CastleMason m;
    CastlePlan.Plot plot;

    public CastleHomes(CastlePlan plan, CastleMason mason)
    {
        this.plan = plan;
        m = mason;
    }

    public void Lay()
    {
        m.trim = new Color32(214, 204, 184, 255);
        foreach (var p in plan.plots)
        {
            plot = p;
            m.step = (byte)(p.use == CastlePlan.Use.Poor ? 5 : p.at.x > 345f ? 2 : 3);
            m.Stand(p.at, p.floor, p.facing);
            One(p.wide * 0.5f, p.deep * 0.5f);
        }
        m.step = 3;
    }

    float Dice(int which) => Seeded.Unit(plot.seed, which);

    Color32 Pick(Color32[] of, int which) => of[(int)(Dice(which) * of.Length) % of.Length];

    void One(float w, float d)
    {
        switch (plot.use)
        {
            case CastlePlan.Use.Shop or CastlePlan.Use.House or CastlePlan.Use.Bakery or CastlePlan.Use.Cooper or CastlePlan.Use.Inn: House(w, d); break;
            case CastlePlan.Use.Cottage: Cottage(w, d, false); break;
            case CastlePlan.Use.Poor: Cottage(w, d, true); break;
            case CastlePlan.Use.Noble: Noble(w, d); break;
            case CastlePlan.Use.Church: Church(w, d); break;
            case CastlePlan.Use.Guildhall: Guildhall(w, d); break;
            case CastlePlan.Use.Market: MarketHall(w, d); break;
            case CastlePlan.Use.Smithy or CastlePlan.Use.Tannery: Works(w, d); break;
            case CastlePlan.Use.Mill: Mill(w, d); break;
            case CastlePlan.Use.Customs: Customs(w, d); break;
            default: Store(w, d); break;
        }
    }

    float Lowest(float w, float d)
    {
        float low = 0f;
        foreach (var (u, v) in new[] { (-w, -d), (w, -d), (-w, d), (w, d), (0f, -d), (0f, d) }) low = Mathf.Min(low, plan.ground.High(m.OnGround(u, v)) - plot.floor);
        return low - 0.8f;
    }

    void House(float w, float d)
    {
        bool big = plot.use == CastlePlan.Use.Inn, front = plot.on == null || plot.on.main || big, shop = plot.use is CastlePlan.Use.Shop or CastlePlan.Use.Bakery or CastlePlan.Use.Cooper;
        int storeys = big ? 2 : front ? Dice(11) < 0.62f ? 2 : Dice(12) < 0.25f ? 3 : 1 : Dice(11) < 0.42f ? 2 : 1;
        float low = Lowest(w, d), first = big || front ? 3.3f : 2.9f, each = 2.65f, lean = 0.34f + 0.2f * Dice(13);
        bool climbs = plot.passage == null && Dice(14) < 0.55f, street = Dice(15) < 0.68f;
        float back = climbs ? d - 1.55f : d;
        var timber = Pick(Timbers, 16);
        var plaster = Pick(Plasters, 17);
        var paint = Pick(Paints, 18);
        GroundFloor(w, d, back, low, first, shop, paint);
        float f = d - 0.02f, b = back, y = first;
        for (int s = 0; s < storeys; s++)
        {
            float was = f;
            f = Mathf.Min(f + (s == 0 ? lean : lean * 0.7f), d + 0.95f);
            Under(w, was, f, y, timber);
            Storey(w, f, b, y, y + each, s, plaster, timber, paint);
            y += each;
        }
        RoofOn(w, f, b, y, street, plaster, timber);
        if (climbs) BackStair(w, back, d, low, first, timber);
        if (shop || big) Sign(w, d + 0.05f, first, paint);
    }

    void GroundFloor(float w, float d, float back, float low, float first, bool shop, Color32 paint)
    {
        void Walls(float x0, float x1)
        {
            m.Use(CastleStuff.Rubble, FootStone);
            m.Box(x0, x1, low, first, -back, d, CastleMason.Side.Under | CastleMason.Side.Top);
        }
        float left = -w, right = w;
        if (plot.passage is { } way)
        {
            const float half = 1.35f, high = 2.75f;
            Walls(-w, way - half);
            Walls(way + half, w);
            m.indoors = true;
            m.Use(CastleStuff.Planks, new Color32(98, 74, 52, 255), CastleSeen.Wide);
            m.Box(way - half, way + half, high, high + 0.2f, -back, d);
            m.Use(CastleStuff.Timber, Pick(Timbers, 16), CastleSeen.Close);
            for (float z = -back + 0.4f; z < d; z += 1.1f) m.Box(way - half, way + half, high - 0.2f, high, z - 0.1f, z + 0.1f, CastleMason.Side.Top | CastleMason.Side.Ends);
            m.indoors = false;
            m.Use(CastleStuff.Rubble, FootStone);
            m.Box(way - half, way + half, high + 0.02f, first, d - 0.25f, d, CastleMason.Side.Ends | CastleMason.Side.Top);
            m.Box(way - half, way + half, high + 0.02f, first, -back, -back + 0.25f, CastleMason.Side.Ends | CastleMason.Side.Top);
            m.Use(CastleStuff.Timber, Pick(Timbers, 16), CastleSeen.Close);
            foreach (float z in new[] { d + 0.02f, -back - 0.02f })
                for (int s = -1; s <= 1; s += 2) m.Beam(new Vector3(way + s * half, high - 0.75f, z), new Vector3(way + s * (half - 0.7f), high - 0.02f, z), 0.16f, 0.16f);
            if (way < 0f) left = way + half;
            else right = way - half;
        }
        else Walls(-w, w);
        var face = new CastleFront(m, new Vector2(right, d), new Vector2(left, d));
        float wide = right - left;
        bool doorFirst = Dice(21) < 0.5f;
        float door = doorFirst ? 0.95f : wide - 0.95f;
        if (wide > 2f) face.Door(door, 0f, 1.05f, 2.15f, paint, true);
        if (shop && wide > 4f) Stall(face, doorFirst ? 1.9f : 0.5f, doorFirst ? wide - 0.5f : wide - 1.9f, first);
        else if (wide > 3.4f) face.Window(doorFirst ? wide - 1.4f : 1.4f, 1f, 2.2f, 1.15f, paint, true, true);
        var rear = new CastleFront(m, new Vector2(-w, -back), new Vector2(w, -back));
        if (plot.passage == null)
        {
            rear.Door(w * 0.55f, 0f, 1f, 2.05f, paint, true);
            rear.Window(w * 1.45f, 1f, 2.1f, 0.9f, paint, true, true);
        }
    }

    void Stall(CastleFront face, float from, float to, float first)
    {
        bool was = m.solid;
        m.Use(CastleStuff.Iron, new Color32(46, 38, 32, 255), CastleSeen.Wide);
        m.solid = false;
        face.Flat(from, to, 0.85f, 2.45f, 0.02f);
        m.Use(CastleStuff.Timber, Pick(Timbers, 16), CastleSeen.Close);
        face.Proud(from - 0.12f, to + 0.12f, 2.45f, 2.68f, 0f, 0.12f);
        face.Proud(from - 0.14f, from, 0.8f, 2.45f, 0f, 0.1f);
        face.Proud(to, to + 0.14f, 0.8f, 2.45f, 0f, 0.1f);
        m.solid = was;
        m.Use(CastleStuff.Planks, new Color32(124, 96, 64, 255), CastleSeen.Close);
        face.Proud(from, to, 0.78f, 0.86f, 0f, 0.55f);
        m.solid = false;
        for (float u = from + 0.15f; u < to; u += to - from - 0.3f) m.Beam(face.P(u, 0.05f, 0.05f), face.P(u, 0.78f, 0.5f), 0.08f, 0.08f);
        Goods(face, from, to);
        Color32 one = Pick(Awnings, 23), two = new(226, 214, 190, 255);
        int stripes = Mathf.Max(3, Mathf.RoundToInt((to - from) / 0.5f));
        for (int k = 0; k < stripes; k++)
        {
            float u = Mathf.Lerp(from - 0.1f, to + 0.1f, k / (float)stripes), v = Mathf.Lerp(from - 0.1f, to + 0.1f, (k + 1f) / stripes);
            m.Use(CastleStuff.Cloth, k % 2 == 0 ? one : two, CastleSeen.Wide);
            m.Quad(face.P(u, first - 0.2f, 0.06f), face.P(v, first - 0.2f, 0.06f), face.P(v, 2.35f, 1.15f), face.P(u, 2.35f, 1.15f));
            m.seen = CastleSeen.Close;
            m.Quad(face.P(u, 2.35f, 1.15f), face.P(v, 2.35f, 1.15f), face.P(v, 2.14f, 1.15f), face.P(u, 2.14f, 1.15f));
        }
        m.solid = was;
    }

    static readonly Color32[] Awnings = { new(150, 58, 46, 255), new(64, 86, 118, 255), new(98, 112, 72, 255), new(178, 134, 62, 255) };
    static readonly Color32[] Wares = { new(196, 148, 86, 255), new(160, 64, 48, 255), new(120, 134, 70, 255), new(206, 190, 152, 255), new(120, 96, 78, 255) };

    void Goods(CastleFront face, float from, float to)
    {
        for (float u = from + 0.3f; u < to - 0.2f; u += 0.42f)
        {
            float dice = Seeded.Unit(plot.seed, (int)(u * 10f), 5);
            m.Use(dice < 0.4f ? CastleStuff.Cloth : dice < 0.7f ? CastleStuff.Thatch : CastleStuff.Leaf, Pick(Wares, 60 + (int)(u * 7f)), CastleSeen.Near);
            Vector3 low = face.P(u, 0.87f, 0.28f);
            if (dice < 0.5f) m.Drum(low.x, low.z, 0.15f, 0.18f, 0.87f, 0.99f + dice * 0.2f, 6);
            else m.Beam(face.P(u - 0.14f, 0.95f, 0.28f), face.P(u + 0.14f, 0.95f, 0.28f), 0.3f, 0.16f);
        }
    }

    void Under(float w, float was, float f, float y, Color32 timber)
    {
        if (f - was < 0.02f) return;
        m.Use(CastleStuff.Planks, timber, CastleSeen.Close);
        m.Box(-w, w, y - 0.02f, y, was, f, CastleMason.Side.Top | CastleMason.Side.Back);
        m.Use(CastleStuff.Timber, timber, CastleSeen.Close);
        bool solid = m.solid;
        m.solid = false;
        for (float x = -w + 0.14f; x <= w - 0.1f; x += (2f * w - 0.28f) / Mathf.Max(3f, Mathf.Round(w * 2f / 0.9f)))
        {
            m.Box(x - 0.08f, x + 0.08f, y - 0.2f, y - 0.02f, was - 0.02f, f - 0.03f, CastleMason.Side.Top | CastleMason.Side.Back);
            if (f - was > 0.25f && Mathf.Abs(x) > w - 0.4f) m.Beam(new Vector3(x, y - 0.85f, was), new Vector3(x, y - 0.12f, f - 0.1f), 0.13f, 0.13f);
        }
        m.solid = solid;
    }

    void Storey(float w, float f, float b, float y0, float y1, int storey, Color32 plaster, Color32 timber, Color32 paint)
    {
        m.Use(CastleStuff.Plaster, plaster);
        m.Box(-w, w, y0, y1, -b, f, CastleMason.Side.Under | CastleMason.Side.Top);
        int pattern = (int)(Dice(31 + storey) * 4f), panes = Mathf.Max(1, Mathf.RoundToInt(w * 2f / 2.7f));
        var at = new List<float>();
        for (int k = 0; k < panes; k++) at.Add((k + 0.5f) * w * 2f / panes);
        float wide = 0.95f + 0.25f * Dice(35);
        var face = new CastleFront(m, new Vector2(w, f), new Vector2(-w, f));
        face.Frame(y0, y1, timber, pattern, plot.seed + storey, at, wide, y0 + 0.92f, y0 + 2.12f);
        foreach (float u in at) face.Window(u, y0 + 0.92f, y0 + 2.12f, wide, paint, w * 2f / panes > wide * 2.1f && Dice(36) < 0.7f, false, Seeded.Unit(plot.seed, (int)(u * 9f), storey) < 0.3f);
        var rear = new CastleFront(m, new Vector2(-w, -b), new Vector2(w, -b));
        var one = new List<float> { w * 1.4f };
        rear.Frame(y0, y1, timber, 2, plot.seed + storey + 9, one, 0.95f, y0 + 0.95f, y0 + 2.05f);
        rear.Window(w * 1.4f, y0 + 0.95f, y0 + 2.05f, 0.95f, paint, true, false);
        foreach (var side in new[] { new CastleFront(m, new Vector2(-w, f), new Vector2(-w, -b)), new CastleFront(m, new Vector2(w, -b), new Vector2(w, f)) }) 
        {
            var pane = new List<float> { side.length * 0.5f };
            side.Frame(y0, y1, timber, 0, plot.seed + storey + 5, pane, 0.85f, y0 + 1f, y0 + 2f);
            side.Window(side.length * 0.5f, y0 + 1f, y0 + 2f, 0.85f, paint, false, false);
        }
    }

    void RoofOn(float w, float f, float b, float y, bool street, Color32 plaster, Color32 timber)
    {
        float half = street ? w : (f + b) * 0.5f, rise = half * (1.12f + 0.3f * Dice(41));
        var tile = Pick(Tiles, 42);
        if (street)
        {
            m.Use(CastleStuff.Plaster, plaster);
            m.GableEnd(-w, w, y, rise, f, true);
            m.GableEnd(-w, w, y, rise, -b, false);
            var gable = new CastleFront(m, new Vector2(w, f), new Vector2(-w, f));
            bool solid = m.solid;
            m.solid = false;
            m.Use(CastleStuff.Timber, timber, CastleSeen.Close);
            float t = 0.42f;
            gable.Stick(w * t, y + rise * t, w * (2f - t), y + rise * t, 0.09f);
            gable.Stick(w, y, w, y + rise * 0.95f, 0.08f);
            gable.Stick(w * 0.5f, y, w * 0.5f, y + rise * 0.48f, 0.08f);
            gable.Stick(w * 1.5f, y, w * 1.5f, y + rise * 0.48f, 0.08f);
            gable.Stick(w * 0.06f, y + 0.02f, w, y + rise * 0.97f, 0.1f, 0.05f);
            gable.Stick(w, y + rise * 0.97f, w * 1.94f, y + 0.02f, 0.1f, 0.05f);
            m.solid = solid;
            gable.Window(w * 0.72f, y + 0.5f, y + 1.35f, 0.62f, tile, false, false);
            gable.Window(w * 1.28f, y + 0.5f, y + 1.35f, 0.62f, tile, false, false);
        }
        else
        {
            m.Use(CastleStuff.Plaster, plaster);
            var was = m.Within(0f, 0f, (f - b) * 0.5f, 90f);
            m.GableEnd(-half, half, y, rise, w, true);
            m.GableEnd(-half, half, y, rise, -w, false);
            m.Set(was);
        }
        m.Use(CastleStuff.Tile, tile);
        m.Gable(-w, w, -b, f, y + 0.1f, rise, 0.38f, 0.16f, street);
        m.Use(CastleStuff.Tile, new Color32((byte)(tile.r * 0.85f), (byte)(tile.g * 0.85f), (byte)(tile.b * 0.85f), 255), CastleSeen.Close);
        float top = y + rise + 0.14f, mid = (f - b) * 0.5f;
        if (street) m.Box(-0.13f, 0.13f, top - 0.14f, top + 0.05f, -b - 0.38f, f + 0.38f);
        else m.Box(-w - 0.38f, w + 0.38f, top - 0.14f, top + 0.05f, mid - 0.13f, mid + 0.13f);
        if (!street)
        {
            var was = m.Within(w * (Dice(43) - 0.5f) * 0.6f, y + rise * 0.18f, mid + half * 0.70f, 0f);
            Gablet(0.85f, 1.5f, half * 0.6f, plaster, timber, tile);
            m.Set(was);
        }
        float x = w * (Dice(44) < 0.5f ? -0.52f : 0.52f), z = -b + (f + b) * (0.25f + 0.4f * Dice(45));
        Stack(x, z, y + 0.2f, y + rise + 1.1f);
    }

    void Gablet(float half, float high, float back, Color32 plaster, Color32 timber, Color32 tile)
    {
        m.Use(CastleStuff.Plaster, plaster, CastleSeen.Wide);
        m.Box(-half, half, -0.8f, high, -back, 0f, CastleMason.Side.Under | CastleMason.Side.Top | CastleMason.Side.Back);
        m.GableEnd(-half, half, high, half * 1.2f, 0f, true);
        var face = new CastleFront(m, new Vector2(half, 0f), new Vector2(-half, 0f));
        face.Window(half, 0.25f, 1.25f, 0.8f, timber, false, false);
        m.Use(CastleStuff.Tile, tile, CastleSeen.Wide);
        m.Gable(-half, half, -back - 0.6f, 0f, high, half * 1.2f, 0.2f, 0.12f, true);
    }

    void Stack(float x, float z, float y0, float y1)
    {
        m.Use(CastleStuff.Rubble, new Color32(158, 138, 118, 255), CastleSeen.Wide);
        m.Cube(x, y0, z, 0.8f, y1 - y0, 0.62f, CastleMason.Side.Under);
        m.seen = CastleSeen.Close;
        m.Cube(x, y1 - 0.12f, z, 0.98f, 0.18f, 0.8f);
        m.Use(CastleStuff.Tile, new Color32(150, 88, 62, 255), CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2) m.Drum(x + s * 0.19f, z, 0.13f, 0.1f, y1 + 0.06f, y1 + 0.42f, 6);
    }

    void BackStair(float w, float back, float d, float low, float first, Color32 timber)
    {
        const float run = 0.24f, rise = 0.2f;
        float z0 = -d + 0.1f, z1 = -back, start = -w + 0.25f, ground = low + 0.8f;
        m.Use(CastleStuff.Planks, new Color32(124, 96, 66, 255), CastleSeen.Close);
        int steps = Mathf.CeilToInt((first - ground) / rise);
        float topAt = Mathf.Min(start + steps * run, w - 1f), step = (topAt - start) / steps;
        for (int k = 0; k < steps; k++)
        {
            float y = ground + (first - ground) * (k + 1f) / steps, x = start + k * step;
            m.Box(x, x + step + 0.02f, k < 3 ? low : y - 0.07f, y, z0, z1);
        }
        m.Box(topAt, w, first - 0.12f, first, z0, z1);
        m.Use(CastleStuff.Timber, timber, CastleSeen.Close);
        foreach (float x in new[] { topAt + 0.08f, w - 0.08f })
        {
            m.Cube(x, low, z0 + 0.08f, 0.14f, first - low + 2.2f, 0.14f, CastleMason.Side.Under);
            m.Beam(new Vector3(x, first + 2.2f, z0 + 0.08f), new Vector3(x, first + 2.5f, z1), 0.1f, 0.1f);
        }
        m.Beam(new Vector3(start, ground + 1.05f, z0 + 0.06f), new Vector3(topAt, first + 1f, z0 + 0.06f), 0.07f, 0.09f);
        m.Beam(new Vector3(topAt, first + 1f, z0 + 0.06f), new Vector3(w, first + 1f, z0 + 0.06f), 0.07f, 0.09f);
        for (float x = topAt + 0.3f; x < w; x += 0.3f) m.Cube(x, first, z0 + 0.06f, 0.05f, 1f, 0.05f);
        m.Use(CastleStuff.Tile, Pick(Tiles, 42), CastleSeen.Wide);
        m.Eight(i => new Vector3((i & 1) == 0 ? topAt - 0.3f : w + 0.1f, ((i & 4) == 0 ? first + 2.2f : first + 2.62f) + ((i & 2) == 0 ? 0f : 0.09f), (i & 4) == 0 ? z0 - 0.25f : z1));
        new CastleFront(m, new Vector2(-w, -back), new Vector2(w, -back)).Door(topAt + w + 0.75f, first, 0.9f, 1.95f, Pick(Paints, 19), false);
    }

    void Sign(float w, float z, float first, Color32 paint)
    {
        bool was = m.solid;
        m.solid = false;
        float x = w * (Dice(51) < 0.5f ? -0.8f : 0.8f);
        m.Use(CastleStuff.Iron, new Color32(44, 40, 38, 255), CastleSeen.Close);
        m.Beam(new Vector3(x, first + 0.1f, z), new Vector3(x, first + 0.1f, z + 1.5f), 0.05f, 0.05f);
        m.Beam(new Vector3(x, first - 0.5f, z + 0.03f), new Vector3(x, first + 0.1f, z + 0.8f), 0.04f, 0.04f);
        m.Use(CastleStuff.Planks, paint, CastleSeen.Close);
        m.Box(x - 0.03f, x + 0.03f, first - 0.72f, first + 0.02f, z + 0.75f, z + 1.45f);
        m.Use(CastleStuff.Gilt, new Color32(220, 186, 104, 255), CastleSeen.Near);
        m.Box(x - 0.045f, x + 0.045f, first - 0.5f, first - 0.2f, z + 0.95f, z + 1.25f);
        m.solid = was;
    }

    void Cottage(float w, float d, bool poor)
    {
        float low = Lowest(w, d), high = poor ? 2.1f : 2.5f, rise = w * 1.2f;
        bool thatch = poor || Dice(12) < 0.25f, upper = !poor && Dice(13) < 0.45f;
        var timber = Pick(Timbers, 16);
        var plaster = Pick(Plasters, 17);
        var paint = Pick(Paints, 18);
        m.Use(poor ? CastleStuff.Rubble : CastleStuff.Plaster, poor ? FootStone : plaster);
        m.Box(-w, w, low, high, -d, d, CastleMason.Side.Under | CastleMason.Side.Top);
        m.Use(CastleStuff.Rubble, FootStone, CastleSeen.Close);
        m.Box(-w - 0.05f, w + 0.05f, low, 0.55f, -d - 0.05f, d + 0.05f, CastleMason.Side.Under);
        var face = new CastleFront(m, new Vector2(w, d), new Vector2(-w, d));
        var rear = new CastleFront(m, new Vector2(-w, -d), new Vector2(w, -d));
        foreach (var side in new[] { new CastleFront(m, new Vector2(-w, d), new Vector2(-w, -d)), new CastleFront(m, new Vector2(w, -d), new Vector2(w, d)) })
        {
            if (!poor) side.Frame(0.55f, high, timber, 0, plot.seed + 3, null, 0f, 0f, 0f);
            side.Window(side.length * 0.5f, 0.95f, 1.8f, 0.75f, paint, !poor, false);
        }
        if (!poor) face.Frame(0.55f, high, timber, 0, plot.seed, null, 0f, 0f, 0f);
        face.Door(w * 0.7f, 0f, 0.95f, 1.95f, paint, false);
        face.Window(w * 1.45f, 0.95f, 1.8f, 0.8f, paint, true, false, Dice(20) < 0.4f);
        rear.Door(w * 1.3f, 0f, 0.95f, 1.95f, paint, false);
        rear.Window(w * 0.6f, 0.95f, 1.8f, 0.7f, paint, true, false);
        float f = d, y = high;
        if (upper)
        {
            f = d + 0.35f;
            Under(w, d, f, y, timber);
            Storey(w, f, d, y, y + 2.4f, 0, plaster, timber, paint);
            y += 2.4f;
        }
        m.Use(poor ? CastleStuff.Planks : CastleStuff.Plaster, poor ? new Color32(120, 98, 72, 255) : plaster);
        m.GableEnd(-w, w, y, rise, f, true);
        m.GableEnd(-w, w, y, rise, -d, false);
        m.Use(thatch ? CastleStuff.Thatch : CastleStuff.Tile, thatch ? new Color32(168, 142, 96, 255) : Pick(Tiles, 42));
        m.Gable(-w, w, -d, f, y + 0.1f, rise, thatch ? 0.5f : 0.35f, thatch ? 0.36f : 0.15f, true);
        Stack(w * 0.45f, -d * 0.4f, y + 0.2f, y + rise + 0.6f);
    }
}
