using System.Collections.Generic;
using UnityEngine;

// The castle town's larger houses (#1824): the minor nobility's, each behind a court with a gate and its crest; the church, whose tower is second only to the castle; the guildhall over its open floor; the market's hall on posts; the customs house.
public sealed partial class CastleHomes
{
    static readonly Color32[] Stones = { new(212, 200, 174, 255), new(202, 188, 166, 255), new(218, 206, 186, 255) };
    static readonly Color32 SlateRoof = new(78, 84, 98, 255), Dressed = new(222, 212, 192, 255);

    void Noble(float w, float d)
    {
        float low = Lowest(w, d), front = d - Mathf.Min(7f, d * 0.72f), high = 7.4f, wing = w * 0.36f;
        var stone = Pick(Stones, 11);
        var paint = Pick(Paints, 18);
        bool right = Dice(12) < 0.5f;
        float wx0 = right ? w - wing * 2f : -w + 0.02f, wx1 = right ? w - 0.02f : -w + wing * 2f;
        bool open = plot == Shown;
        if (open) NobleHall(w, d, front, low, high, stone, right, wing);
        else Block(-w, w, -d, front, low, high, stone);
        Block(wx0, wx1, front - 0.02f, d - 0.9f, low, high - 0.6f, stone);
        var face = new CastleFront(m, new Vector2(w, front), new Vector2(-w, front));
        float open0 = right ? wing * 2f : 0f, open1 = right ? w * 2f : w * 2f - wing * 2f;
        int bays = Mathf.Max(2, Mathf.RoundToInt((open1 - open0) / 2.7f));
        for (int k = 0; k < bays; k++)
        {
            float u = Mathf.Lerp(open0, open1, (k + 0.5f) / bays);
            if (k == bays / 2 && open) OpenDoor(face, u, 1.35f, 2.5f, paint, true);
            else if (k == bays / 2) face.Door(u, 0f, 1.35f, 2.5f, paint, true);
            else face.Window(u, 1f, 2.7f, 1.15f, paint, false, true);
            face.Window(u, 4.5f, 6.4f, 1.15f, paint, false, true);
        }
        var side = new CastleFront(m, new Vector2(wx1, d - 0.9f), new Vector2(wx0, d - 0.9f));
        side.Window(wing, 1f, 2.6f, 1.5f, paint, false, true);
        side.Window(wing, 4.4f, 6.1f, 1.5f, paint, false, true);
        var rear = new CastleFront(m, new Vector2(-w, -d), new Vector2(w, -d));
        for (int k = 0; k < 3; k++) rear.Window((k + 0.5f) * w * 2f / 3f, 4.4f, 6.1f, 1.1f, paint, false, true);
        rear.Door(w, 0f, 1.1f, 2.1f, paint, true);
        foreach (float y in new[] { 3.55f, high - 0.35f })
        {
            m.Moulding(new Vector2(w, front), new Vector2(-w, front), y, 0.3f, 0.2f, CastleSeen.Close);
            m.Moulding(new Vector2(-w, front), new Vector2(-w, -d), y, 0.3f, 0.2f, CastleSeen.Close);
            m.Moulding(new Vector2(w, -d), new Vector2(w, front), y, 0.3f, 0.2f, CastleSeen.Close);
        }
        m.Use(CastleStuff.Slate, SlateRoof);
        float deep = (front + d) * 0.5f, rise = 5.6f;
        m.Pavilion(-w - 0.35f, w + 0.35f, -d - 0.35f, front + 0.35f, high, high + rise, Mathf.Min(w * 0.55f, 4f), deep + 0.2f);
        m.Pavilion(wx0 - 0.3f, wx1 + 0.3f, front - deep, d - 0.6f, high - 0.6f, high + 3.6f, wing + 0.15f, 2.4f);
        Stack(-w * 0.62f, -d + deep, high + 2f, high + rise + 1.7f);
        Stack(w * 0.62f, -d + deep, high + 2f, high + rise + 1.7f);
        var gablet = m.Within(right ? -w * 0.32f : w * 0.32f, high + 0.5f, front - 0.5f, 0f);
        Gablet(0.95f, 1.7f, 2.2f, stone, Timbers[0], SlateRoof);
        m.Set(gablet);
        if (Dice(13) < 0.6f) StairTurret(right ? -w + 0.5f : w - 0.5f, front, low, high + 2.6f, stone);
        Court(w, d, front, low, right ? -w : wx1, right ? wx0 : w, stone);
    }

    CastlePlan.Plot shown;

    CastlePlan.Plot Shown => shown ??= plan.plots.FindAll(p => p.use == CastlePlan.Use.Noble && p.deep > 14f).ConvertAll(p => ((p.at - new Vector2(-70f, 28f)).magnitude, p)) is { Count: > 0 } all ? Nearest(all) : null;

    static CastlePlan.Plot Nearest(List<(float off, CastlePlan.Plot plot)> all)
    {
        var best = all[0];
        foreach (var one in all)
            if (one.off < best.off) best = one;
        return best.plot;
    }

    void NobleHall(float w, float d, float front, float low, float high, Color32 stone, bool right, float wing)
    {
        const float first = 3.6f;
        float open0 = right ? wing * 2f : 0f, open1 = right ? w * 2f : w * 2f - wing * 2f;
        int bays = Mathf.Max(2, Mathf.RoundToInt((open1 - open0) / 2.7f));
        var holes = new List<CastleHole>();
        for (int k = 0; k < bays; k++)
        {
            float u = Mathf.Lerp(open0, open1, (k + 0.5f) / bays);
            holes.Add(k == bays / 2 ? Gap(u, 1.35f, 0f, 2.5f) : Gap(u, 1.15f, 1f, 1.7f));
        }
        Hollow(-w, w, -d, front, low, first, CastleStuff.Ashlar, stone, holes, new List<CastleHole>());
        m.Use(CastleStuff.Ashlar, stone);
        m.Box(-w, w, first, high, -d, front, CastleMason.Side.Under | CastleMason.Side.Top);
        NobleRoom(w, -d, front, first);
    }

    void Block(float x0, float x1, float z0, float z1, float low, float high, Color32 stone)
    {
        m.Use(CastleStuff.Ashlar, stone);
        m.Box(x0, x1, low, high, z0, z1, CastleMason.Side.Under | CastleMason.Side.Top);
        m.Use(CastleStuff.Rubble, FootStone, CastleSeen.Close);
        m.Box(x0 - 0.12f, x1 + 0.12f, low, 0.5f, z0 - 0.12f, z1 + 0.12f, CastleMason.Side.Under);
    }

    void StairTurret(float x, float z, float low, float high, Color32 stone)
    {
        m.Use(CastleStuff.Ashlar, stone);
        m.Drum(x, z, 1.55f, 1.5f, low, high, 10, 0f, false);
        m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
        m.Drum(x, z, 1.5f, 1.8f, high - 0.35f, high, 10, 0f, true);
        m.Use(CastleStuff.Slate, SlateRoof);
        m.Drum(x, z, 1.85f, 0.03f, high, high + 5.2f, 10, 0f, false);
        m.solid = false;
        m.Use(CastleStuff.Glass, new Color32(56, 66, 74, 255), CastleSeen.Close);
        for (int k = 0; k < 4; k++)
        {
            Vector2 a = CastleMason.Round(1.56f, 60f + k * 18f), b = CastleMason.Round(1.56f, 72f + k * 18f);
            float y = 1.6f + k * 1.9f;
            m.Quad(new Vector3(x + a.x, y, z + a.y), new Vector3(x + b.x, y, z + b.y), new Vector3(x + b.x, y + 0.9f, z + b.y), new Vector3(x + a.x, y + 0.9f, z + a.y));
        }
        m.solid = true;
    }

    void Court(float w, float d, float front, float low, float x0, float x1, Color32 stone)
    {
        float mid = (x0 + x1) * 0.5f, z = d - 0.35f;
        const float gate = 1.15f, high = 2.5f;
        void Run(float a, float b, float za, float zb)
        {
            m.Use(CastleStuff.Rubble, stone);
            m.Box(a, b, low, high, za, zb, CastleMason.Side.Under);
            m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Close);
            m.Box(a - 0.08f, b + 0.08f, high, high + 0.16f, za - 0.08f, zb + 0.08f, CastleMason.Side.Under);
        }
        Run(x0, mid - gate - 0.35f, z - 0.2f, z + 0.2f);
        Run(mid + gate + 0.35f, x1, z - 0.2f, z + 0.2f);
        Run(x0 < 0f ? x0 : x1 - 0.4f, x0 < 0f ? x0 + 0.4f : x1, front, z);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
            m.Cube(mid + s * (gate + 0.3f), low, z, 0.75f, 3.1f - low, 0.75f, CastleMason.Side.Under);
            m.seen = CastleSeen.Close;
            m.Cube(mid + s * (gate + 0.3f), 3.1f, z, 0.95f, 0.2f, 0.95f);
        }
        m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
        m.Box(mid - gate - 0.68f, mid + gate + 0.68f, 3.3f, 3.75f, z - 0.35f, z + 0.35f);
        m.GableEnd(mid - gate - 0.5f, mid + gate + 0.5f, 3.75f, 1.1f, z + 0.2f, true);
        m.GableEnd(mid - gate - 0.5f, mid + gate + 0.5f, 3.75f, 1.1f, z - 0.2f, false);
        m.solid = false;
        m.Use(CastleStuff.Cloth, Pick(Awnings, 14), CastleSeen.Close);
        m.Quad(new Vector3(mid + 0.38f, 3.62f, z + 0.42f), new Vector3(mid - 0.38f, 3.62f, z + 0.42f), new Vector3(mid - 0.38f, 4.42f, z + 0.42f), new Vector3(mid + 0.38f, 4.42f, z + 0.42f));
        m.Use(CastleStuff.Gilt, new Color32(224, 190, 104, 255), CastleSeen.Near);
        m.Quad(new Vector3(mid + 0.16f, 3.8f, z + 0.44f), new Vector3(mid - 0.16f, 3.8f, z + 0.44f), new Vector3(mid - 0.16f, 4.2f, z + 0.44f), new Vector3(mid + 0.16f, 4.2f, z + 0.44f));
        m.solid = true;
        m.Use(CastleStuff.Leaf, new Color32(92, 116, 58, 255), CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2)
        {
            float from = s < 0 ? x0 + 0.7f : mid + 1.3f, to = s < 0 ? mid - 1.3f : x1 - 0.7f;
            if (to - from < 0.8f) continue;
            m.Box(from, to, -0.3f, 0.55f, front + 1.5f, front + 1.95f, CastleMason.Side.Under);
            m.Box(from, to, -0.3f, 0.55f, z - 1.4f, z - 0.95f, CastleMason.Side.Under);
            m.Drum((from + to) * 0.5f, (front + z) * 0.5f, 0.55f, 0.1f, 0f, 2.6f, 7);
        }
    }

    void Church(float w, float d)
    {
        float low = Lowest(w, d), high = 10.5f, rise = 9f, tower = 4.6f, back = -d, front = d - tower * 2f;
        var stone = new Color32(206, 196, 174, 255);
        m.insideDark = true;
        var bays = new List<CastleHole>();
        float length = front - back;
        for (int k = 0; k < 5; k++) bays.Add(new CastleHole((k + 0.5f) * length / 5f, 2f, 2.6f, 6.2f, CastleHoleFill.Tall, true));
        const CastleMason.Side hid = CastleMason.Side.Under;
        m.Use(CastleStuff.Ashlar, stone);
        m.Wall(new Vector2(w - 0.5f, back), new Vector2(w - 0.5f, front), 0f, high, 1f, bays, hid);
        m.Use(CastleStuff.Ashlar, stone);
        m.Wall(new Vector2(-w + 0.5f, front), new Vector2(-w + 0.5f, back), 0f, high, 1f, bays, hid);
        m.Use(CastleStuff.Ashlar, stone);
        m.Wall(new Vector2(-w, back + 0.5f), new Vector2(w, back + 0.5f), 0f, high, 1f, new[] { new CastleHole(w, 4.2f, 2.4f, 7.4f, CastleHoleFill.Tall, true) }, hid);
        m.Use(CastleStuff.Ashlar, stone);
        m.Wall(new Vector2(w, front - 0.5f), new Vector2(-w, front - 0.5f), 0f, high, 1f, new[] { new CastleHole(w, 3f, 0f, 5.4f, CastleHoleFill.Open, true, true) }, hid);
        m.insideDark = false;
        m.Use(CastleStuff.Rubble, FootStone);
        m.Box(-w - 0.15f, w + 0.15f, low, 0f, back - 0.15f, front, CastleMason.Side.Under | CastleMason.Side.Top);
        m.Use(CastleStuff.Ashlar, stone);
        m.GableEnd(-w, w, high, rise, back + 0.1f, false);
        m.GableEnd(-w, w, high, rise, front, true);
        m.Use(CastleStuff.Slate, SlateRoof);
        m.Gable(-w, w, back, front, high, rise, 0.4f, 0.25f, true);
        for (int k = 0; k <= 5; k++)
            for (int s = -1; s <= 1; s += 2)
            {
                float z = back + 0.5f + (length - 1f) * k / 5f;
                m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
                m.Cube(s * (w + 0.65f), low, z, 1.4f, 5.4f - low, 1f, CastleMason.Side.Under);
                m.Cube(s * (w + 0.35f), 5.4f, z, 0.8f, 3.6f, 0.9f, CastleMason.Side.Under);
                m.Drum(s * (w + 0.4f), z, 0.42f, 0.04f, 9f, 11.6f, 4, 45f, false);
            }
        ChurchInside(w, back, front, high);
        Steeple(tower, front + tower, low, stone);
    }

    void ChurchInside(float w, float back, float front, float high)
    {
        m.indoors = true;
        m.Use(CastleStuff.Flags, new Color32(186, 176, 156, 255), CastleSeen.Close);
        m.Box(-w + 1f, w - 1f, -0.1f, 0f, back + 1f, front + 1f, CastleMason.Side.Under | CastleMason.Side.Sides);
        for (int k = 1; k < 5; k++)
            for (int s = -1; s <= 1; s += 2)
            {
                float z = Mathf.Lerp(back + 1f, front - 1f, k / 5f);
                m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Close);
                m.Drum(s * 4f, z, 0.5f, 0.45f, 0f, high - 1.4f, 8, 22.5f, false);
                m.Drum(s * 4f, z, 0.45f, 0.85f, high - 1.4f, high - 0.8f, 8, 22.5f, false);
            }
        m.Use(CastleStuff.Timber, Timbers[1], CastleSeen.Close);
        for (float z = back + 2f; z < front; z += 2.8f)
        {
            m.Box(-w + 1f, w - 1f, high - 0.5f, high - 0.1f, z - 0.17f, z + 0.17f);
            m.Beam(new Vector3(-w + 1f, high, z), new Vector3(0f, high + 8.4f, z), 0.26f, 0.26f);
            m.Beam(new Vector3(w - 1f, high, z), new Vector3(0f, high + 8.4f, z), 0.26f, 0.26f);
        }
        m.Use(CastleStuff.Planks, new Color32(110, 80, 54, 255), CastleSeen.Close);
        for (float z = back + 9f; z < front - 3f; z += 1.5f)
            for (int s = -1; s <= 1; s += 2)
            {
                m.Box(s < 0 ? -3.4f : 1.1f, s < 0 ? -1.1f : 3.4f, 0f, 0.46f, z, z + 0.36f);
                m.Box(s < 0 ? -3.4f : 1.1f, s < 0 ? -1.1f : 3.4f, 0.46f, 0.95f, z, z + 0.07f);
            }
        m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Close);
        m.Box(-1.5f, 1.5f, 0f, 1.05f, back + 3f, back + 4.1f);
        m.Use(CastleStuff.Lamp, new Color32(255, 206, 128, 255), CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2) m.Drum(s * 1.1f, back + 3.5f, 0.07f, 0.05f, 1.05f, 1.4f, 5);
        m.indoors = false;
    }

    void Steeple(float half, float z, float low, Color32 stone)
    {
        const float high = 25f;
        m.Use(CastleStuff.Ashlar, stone);
        var way = new[] { new CastleHole(half, 3f, 0f, 5.2f, CastleHoleFill.Open, true) };
        m.Wall(new Vector2(half, z + half - 0.5f), new Vector2(-half, z + half - 0.5f), 0f, 8f, 1f, way);
        m.Use(CastleStuff.Ashlar, stone);
        for (int s = -1; s <= 1; s += 2) m.Box(s < 0 ? -half : half - 1f, s < 0 ? -half + 1f : half, 0f, 8f, z - half, z + half - 1f, CastleMason.Side.Under);
        m.Box(-half, half, 8f, high, z - half, z + half, CastleMason.Side.None);
        m.Use(CastleStuff.Rubble, FootStone);
        m.Box(-half - 0.2f, half + 0.2f, low, 0f, z - half, z + half + 0.2f, CastleMason.Side.Under);
        foreach (float y in new[] { 7.6f, 15.4f, high - 0.6f })
        {
            m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
            m.Box(-half - 0.25f, half + 0.25f, y, y + 0.5f, z - half - 0.25f, z + half + 0.25f);
        }
        for (int q = 0; q < 4; q++)
        {
            var was = m.Within(0f, 0f, z, q * 90f);
            var face = new CastleFront(m, new Vector2(half, half), new Vector2(-half, half));
            m.solid = false;
            m.Use(CastleStuff.Iron, new Color32(26, 26, 28, 255), CastleSeen.Wide);
            foreach (float u in new[] { half - 1.3f, half + 1.3f }) face.Flat(u - 0.75f, u + 0.75f, 17.6f, 22.8f, 0.03f);
            m.Use(CastleStuff.Planks, new Color32(120, 110, 96, 255), CastleSeen.Close);
            foreach (float u in new[] { half - 1.3f, half + 1.3f })
                for (float y = 17.8f; y < 22.6f; y += 0.6f) face.Flat(u - 0.75f, u + 0.75f, y, y + 0.22f, 0.07f);
            m.Use(CastleStuff.Glass, new Color32(60, 72, 86, 255), CastleSeen.Wide);
            face.Flat(half - 0.9f, half + 0.9f, 10f, 13.8f, 0.03f);
            m.solid = true;
            m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
            m.Cube(half, low, half, 1.3f, 19f - low, 1.3f, CastleMason.Side.Under);
            m.Drum(half, half, 0.6f, 0.05f, high + 0.1f, high + 4f, 4, 45f, false);
            m.Set(was);
        }
        m.Use(CastleStuff.Slate, SlateRoof);
        m.facets = true;
        m.Drum(0f, z, half * 1.12f, half * 0.8f, high, high + 2.6f, 8, 22.5f, false);
        m.Drum(0f, z, half * 0.8f, 0.05f, high + 2.6f, high + 19f, 8, 22.5f, false);
        m.facets = false;
        m.Use(CastleStuff.Gilt, new Color32(220, 178, 88, 255), CastleSeen.Wide);
        m.Drum(0f, z, 0.09f, 0.06f, high + 18.6f, high + 21.4f, 5);
        m.Box(-0.7f, 0.7f, high + 20.1f, high + 20.3f, z - 0.07f, z + 0.07f);
    }

    void Guildhall(float w, float d)
    {
        float low = Lowest(w, d), first = 4.2f, high = 9f, rise = 6.4f;
        var timber = Timbers[1];
        m.Use(CastleStuff.Rubble, FootStone);
        m.Box(-w, w, low, 0f, -d, d, CastleMason.Side.Under | CastleMason.Side.Top);
        m.Use(CastleStuff.Flags, Dressed, CastleSeen.Wide);
        m.Box(-w, w, -0.05f, 0f, -d, d, CastleMason.Side.Under);
        var arches = new List<CastleHole>();
        for (int k = 0; k < 5; k++) arches.Add(new CastleHole((k + 0.5f) * w * 2f / 5f, 2.7f, 0f, 3.7f, CastleHoleFill.Open, true));
        m.insideDark = true;
        m.Use(CastleStuff.Ashlar, Stones[2]);
        m.Wall(new Vector2(w, d - 0.35f), new Vector2(-w, d - 0.35f), 0f, first, 0.7f, arches);
        m.Use(CastleStuff.Ashlar, Stones[2]);
        m.Wall(new Vector2(-w, -d + 4.2f), new Vector2(w, -d + 4.2f), 0f, first, 0.5f, null);
        m.insideDark = false;
        m.Use(CastleStuff.Ashlar, Stones[2]);
        m.Box(-w, w, 0f, first, -d, -d + 4f, CastleMason.Side.Under | CastleMason.Side.Top | CastleMason.Side.Front);
        for (int s = -1; s <= 1; s += 2)
        {
            m.Use(CastleStuff.Ashlar, Stones[2]);
            Vector2 a = new(s * (w - 0.35f), -d + 4f), b = new(s * (w - 0.35f), d - 0.7f);
            m.Wall(s > 0 ? a : b, s > 0 ? b : a, 0f, first, 0.7f, new[] { new CastleHole((d * 2f - 4.7f) * 0.5f, 2.7f, 0f, 3.7f, CastleHoleFill.Open, true) });
        }
        m.indoors = true;
        m.Use(CastleStuff.Planks, timber, CastleSeen.Close);
        m.Box(-w, w, first - 0.05f, first, -d + 4f, d, CastleMason.Side.Top);
        m.indoors = false;
        Under(w + 0.02f, d, d + 0.6f, first, timber);
        m.Use(CastleStuff.Plaster, Plasters[3]);
        m.Box(-w, w, first, high, -d, d + 0.6f, CastleMason.Side.Under | CastleMason.Side.Top);
        var face = new CastleFront(m, new Vector2(w, d + 0.6f), new Vector2(-w, d + 0.6f));
        var at = new List<float>();
        for (int k = 0; k < 6; k++) at.Add((k + 0.5f) * w * 2f / 6f);
        face.Frame(first, high, timber, 1, 3, at, 1.5f, first + 1.1f, first + 3.6f);
        foreach (float u in at) face.Window(u, first + 1.1f, first + 3.6f, 1.5f, timber, false, false);
        foreach (var side in new[] { new CastleFront(m, new Vector2(-w, d + 0.6f), new Vector2(-w, -d)), new CastleFront(m, new Vector2(w, -d), new Vector2(w, d + 0.6f)) }) side.Frame(first, high, timber, 3, 4, null, 0f, 0f, 0f);
        m.Use(CastleStuff.Slate, SlateRoof);
        m.Pavilion(-w - 0.5f, w + 0.5f, -d - 0.5f, d + 1.1f, high, high + rise, 4.5f, d + 0.7f);
        foreach (float x in new[] { -5.2f, 0f, 5.2f })
        {
            var was = m.Within(x, high + 0.6f, d - 0.5f, 0f);
            Gablet(1.15f, 2f, 3f, Plasters[3], timber, SlateRoof);
            m.Set(was);
        }
        Bellcote(0f, -0.2f, high + rise - 0.8f, timber);
    }

    void Bellcote(float x, float z, float y, Color32 timber)
    {
        m.Use(CastleStuff.Planks, timber, CastleSeen.Wide);
        m.Cube(x, y, z, 2f, 1.6f, 2f, CastleMason.Side.Under);
        for (int k = 0; k < 4; k++) m.Cube(x + (k % 2 == 0 ? -0.85f : 0.85f), y + 1.6f, z + (k < 2 ? -0.85f : 0.85f), 0.2f, 1.7f, 0.2f, CastleMason.Side.Under);
        m.Use(CastleStuff.Gilt, new Color32(168, 132, 72, 255), CastleSeen.Close);
        m.Drum(x, z, 0.5f, 0.22f, y + 2.1f, y + 2.9f, 8, 0f, true);
        m.Use(CastleStuff.Slate, SlateRoof, CastleSeen.Wide);
        m.Drum(x, z, 1.75f, 0.04f, y + 3.3f, y + 7.4f, 4, 45f, false);
    }

    void MarketHall(float w, float d)
    {
        var timber = Timbers[2];
        float low = Lowest(w, d);
        m.Use(CastleStuff.Flags, Dressed, CastleSeen.Wide);
        m.Box(-w, w, low, -0.02f, -d, d, CastleMason.Side.Under);
        for (int i = 0; i < 6; i++)
            for (int s = -1; s <= 1; s += 2)
            {
                float x = -w + 0.5f + i * (w * 2f - 1f) / 5f, z = s * (d - 0.5f);
                m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
                m.Cube(x, -0.02f, z, 0.6f, 0.5f, 0.6f, CastleMason.Side.Under);
                m.Use(CastleStuff.Timber, timber, CastleSeen.Wide);
                m.Cube(x, 0.48f, z, 0.3f, 3f, 0.3f, CastleMason.Side.Under);
                m.seen = CastleSeen.Close;
                foreach (int t in new[] { -1, 1 })
                    if (Mathf.Abs(x + t * 1.1f) < w) m.Beam(new Vector3(x, 2.4f, z), new Vector3(x + t * 1.1f, 3.4f, z), 0.16f, 0.16f);
                m.Beam(new Vector3(x, 2.4f, z), new Vector3(x, 3.45f, z - s * 1.2f), 0.16f, 0.16f);
                if (s > 0) m.Box(x - 0.14f, x + 0.14f, 3.45f, 3.75f, -d, d);
            }
        m.Use(CastleStuff.Timber, timber, CastleSeen.Close);
        for (int s = -1; s <= 1; s += 2) m.Box(-w, w, 3.45f, 3.75f, s * (d - 0.5f) - 0.15f, s * (d - 0.5f) + 0.15f);
        m.Use(CastleStuff.Tile, Tiles[1]);
        m.Gable(-w, w, -d, d, 3.75f, d * 1.15f, 0.8f, 0.2f, false, 2.6f);
        Bellcote(0f, 0f, 3.75f + d * 1.15f - 0.6f, timber);
    }

    void Customs(float w, float d)
    {
        float low = Lowest(w, d), high = 7.6f;
        Block(-w, w, -d, d, low, high, Stones[1]);
        var paint = Paints[2];
        var faces = new[] { new CastleFront(m, new Vector2(w, d), new Vector2(-w, d)), new CastleFront(m, new Vector2(w, -d), new Vector2(w, d)), new CastleFront(m, new Vector2(-w, -d), new Vector2(w, -d)), new CastleFront(m, new Vector2(-w, d), new Vector2(-w, -d)) };
        for (int f = 0; f < 4; f++)
        {
            int bays = f % 2 == 0 ? 5 : 3;
            for (int k = 0; k < bays; k++)
            {
                float u = (k + 0.5f) * faces[f].length / bays;
                if (k == bays / 2 && f != 3) faces[f].Door(u, 0f, 1.5f, 2.6f, paint, true);
                else faces[f].Window(u, 1f, 2.7f, 1.1f, paint, true, true);
                faces[f].Window(u, 4.6f, 6.4f, 1.1f, paint, false, true);
            }
        }
        m.Use(CastleStuff.Ashlar, Dressed, CastleSeen.Wide);
        m.Box(-w - 0.25f, w + 0.25f, high - 0.4f, high, -d - 0.25f, d + 0.25f);
        m.Use(CastleStuff.Slate, SlateRoof);
        m.Pavilion(-w - 0.4f, w + 0.4f, -d - 0.4f, d + 0.4f, high, high + 5f, 4f, 4f);
        m.Use(CastleStuff.Planks, Timbers[0], CastleSeen.Wide);
        m.Cube(0f, high + 4.8f, 0f, 0.14f, 6.4f, 0.14f);
        m.solid = false;
        m.Use(CastleStuff.Cloth, new Color32(150, 44, 38, 255), CastleSeen.Wide);
        m.Quad(new Vector3(0.05f, high + 9.4f, 0f), new Vector3(2.6f, high + 9.1f, 0.5f), new Vector3(2.6f, high + 10.7f, 0.5f), new Vector3(0.05f, high + 11f, 0f));
        m.solid = true;
    }
}
