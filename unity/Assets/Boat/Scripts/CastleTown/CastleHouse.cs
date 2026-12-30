using System.Collections.Generic;
using UnityEngine;

// The lord's great house (#1824), after the user's own Chambord (docs/research/castles/keep.py) made greater by more bays and one more storey: a cross of halls round a double winding stair, rooms in the corners, four round towers, arcades between them. Its middle is the frame's own; one quarter is laid four times.
public sealed partial class CastleHouse
{
    public const float Half = 39f, Hall = 6.5f, Storey = 8f, TowerAt = 41f, TowerOut = 14f, TowerThick = 1.3f, Outer = 1.3f, Inner = 0.8f, Octagon = 15f, Chamfer = 21.5f, Gallery = 5.2f, GalleryHalf = 25.4f, Floor = 0.45f;
    public const int Storeys = 4;
    public const float Terrace = Storey * Storeys, Tip = 98.5f, Base = 1.35f;

    static readonly Color32 Stone = new(204, 193, 166, 255), Trim = new(236, 229, 210, 255), Shade = new(204, 194, 172, 255), Roof = new(88, 92, 100, 255), Oak = new(112, 82, 54, 255), Plaster = new(222, 212, 190, 255);
    static readonly float[] RoomBays = { 10.6f, 16.2f, 21.8f };

    readonly CastleMason m;
    readonly CastleMason.Frame middle;

    readonly CastlePlan plan;
    readonly CastleFolk folk;

    public CastleHouse(CastleMason mason, CastlePlan plan)
    {
        m = mason;
        this.plan = plan;
        folk = new CastleFolk(plan, 7000);
        middle = m.Held;
    }

    void Turned(int quarter) => m.Within(0f, 0f, 0f, -90f * quarter);

    public void Lay()
    {
        m.trim = Trim;
        for (int storey = 0; storey <= Storeys; storey++)
        {
            Landing(storey);
            for (int q = 0; q < 4; q++)
            {
                Turned(q);
                FloorOf(storey, q);
                if (storey < Storeys) Walls(storey, q);
                Tower(storey, q);
                m.Set(middle);
            }
        }
        Stair();
        for (int q = 0; q < 4; q++)
        {
            Turned(q);
            Foot(q);
            RoofQuarter(q);
            m.Set(middle);
        }
        Lantern();
    }

    static Vector2 V(float x, float z) => new(x, z);

    void Body(CastleSeen near = CastleSeen.All) => m.Use(CastleStuff.Ashlar, Stone, near);

    void Within(bool inside) => (m.indoors, m.insideDark) = (inside, inside);

    static Vector2 Rim(float degrees)
    {
        float c = Mathf.Abs(Mathf.Cos(degrees * Mathf.Deg2Rad)), s = Mathf.Abs(Mathf.Sin(degrees * Mathf.Deg2Rad));
        return CastleMason.Round(Mathf.Min(Octagon / Mathf.Max(c, s), Chamfer / (c + s)), degrees);
    }

    void Landing(int storey)
    {
        float y = storey * Storey;
        Within(storey < Storeys);
        m.Use(CastleStuff.Flags, new Color32(206, 196, 176, 255), storey == Storeys ? CastleSeen.All : CastleSeen.Wide);
        var cuts = new SortedSet<float>();
        for (int k = 0; k < 40; k++) cuts.Add(k * 9f);
        for (int q = 0; q < 4; q++)
        {
            float corner = Mathf.Atan2(Chamfer - Octagon, Octagon) * Mathf.Rad2Deg;
            cuts.Add(q * 90f + corner);
            cuts.Add(q * 90f + 90f - corner);
        }
        var all = new List<float>(cuts);
        for (int k = 0; k < all.Count; k++)
        {
            float a = all[k], b = k + 1 < all.Count ? all[k + 1] : 360f;
            Decked(new[] { CastleMason.Round(Well, a), Rim(a), Rim(b), CastleMason.Round(Well, b) }, y, storey > 0, true);
        }
        if (storey == 0) m.Drum(0f, 0f, Well, Well, -Floor, 0f, 40);
        Within(false);
    }

    void Decked(Vector2[] ring, float y, bool under, bool edge, bool over = true)
    {
        var (stuff, tint, seen, indoors) = (m.stuff, m.tint, m.seen, m.indoors);
        if (over || edge) m.Slab(ring, y - Floor, y, over, false, edge);
        if (!under) return;
        m.indoors = true;
        m.Use(CastleStuff.Plaster, new Color32(236, 228, 208, 255), CastleSeen.Wide);
        m.Slab(ring, y - Floor, y, false, true, false);
        m.Use(stuff, tint, seen);
        m.indoors = indoors;
    }

    void FloorOf(int storey, int quarter)
    {
        float y = storey * Storey;
        bool top = storey == Storeys, over = top || Open(storey, quarter), under = Open(storey - 1, quarter);
        Within(!top);
        m.Use(CastleStuff.Flags, new Color32(200, 190, 170, 255), top ? CastleSeen.All : CastleSeen.Wide);
        Decked(new[] { V(Octagon, -Hall - 0.4f), V(Half, -Hall - 0.4f), V(Half, Hall + 0.4f), V(Octagon, Hall + 0.4f) }, y, storey > 0, false);
        m.Use(top ? CastleStuff.Flags : CastleStuff.Boards, top ? new Color32(200, 190, 170, 255) : Oak, top ? CastleSeen.All : CastleSeen.Wide);
        const float w = Hall + 0.4f, far = Half - 0.1f;
        var ring = new List<Vector2> { V(Chamfer - w, w), V(far, w) };
        for (int t = 270; t >= 180; t -= 15)
        {
            Vector2 p = V(TowerAt, TowerAt) + CastleMason.Round(TowerOut - 0.5f, t);
            if (p.x < far && p.y < far) ring.Add(p);
            else ring.Add(p.x >= far ? V(far, p.y) : V(p.x, far));
        }
        ring.Add(V(w, far));
        ring.Add(V(w, Chamfer - w));
        Vector2 heart = V(15f, 15f);
        for (int k = 0; k < ring.Count; k++)
        {
            Vector2 a = ring[k], b = ring[(k + 1) % ring.Count];
            if ((over || under) && (a - b).sqrMagnitude > 0.01f) Decked(new[] { heart, a, b }, y, under, false, over);
        }
        Within(false);
    }

    void Walls(int storey, int quarter)
    {
        float y = storey * Storey, h = y + Storey - Floor;
        Vector2 wellX = V(Octagon, Hall + Inner * 0.5f);
        var use = UseOf(storey, quarter);
        bool open = use != CastleUse.Shut;
        CastleHole Way(float at) => new(at, 1.7f, 0f, 3.1f, open ? CastleHoleFill.Open : CastleHoleFill.Door, true);
        Within(true);
        m.leaf = new Color32(96, 66, 44, 255);
        m.Use(CastleStuff.Plaster, Plaster, CastleSeen.Wide);
        m.Wall(V(Half - Outer, wellX.y), wellX, y, h, Inner, HasSlit(storey, quarter) ? new[] { Way(8f), new CastleHole(Half - Outer - SlitAt, 0.5f, 1.28f, 0.3f, CastleHoleFill.Open), Way(19f) } : new[] { Way(8f), Way(19f) }, CastleMason.Side.Under | CastleMason.Side.Top | CastleMason.Side.Left);
        m.Use(CastleStuff.Plaster, Plaster, CastleSeen.Wide);
        m.Wall(V(Hall + Inner * 0.5f, Octagon), V(Hall + Inner * 0.5f, Half - Outer), y, h, Inner, new[] { Way(4f), Way(15f) }, CastleMason.Side.Under | CastleMason.Side.Top | CastleMason.Side.Right);
        m.Use(CastleStuff.Ashlar, Stone, CastleSeen.Wide);
        m.Wall(V(Octagon, Hall + 0.2f), V(Hall + 0.2f, Octagon), y, h, 1f, open ? new[] { new CastleHole(6f, 2.6f, 0f, 4.6f, CastleHoleFill.Open, true) } : null, CastleMason.Side.Under | CastleMason.Side.Top);
        if (open) Rooms(y, h, use);
        Arches(y, h);
        Within(false);
        Outside(storey, quarter);
        if (storey < Storeys - 1) Arcade(storey);
        Within(true);
        Hanging(storey, quarter, y);
        for (int s = -1; s <= 1; s += 2)
            foreach (float x in new[] { 26.2f, 18.8f }) Lamp(x, y + 3.4f, s * (Hall - 0.1f), s);
        Lived(storey, quarter, y);
        Within(false);
    }

    static CastleHole Door(float at, float wide) => new(at, wide, 0f, 3.1f, CastleHoleFill.Open, true);

    void Rooms(float y, float h, CastleUse use)
    {
        bool hall = use == CastleUse.Hall;
        const CastleMason.Side hid = CastleMason.Side.Under | CastleMason.Side.Top;
        m.Use(CastleStuff.Plaster, Plaster, CastleSeen.Close);
        if (hall) m.Wall(V(CastleRoomHall.From - 0.2f, Hall + Inner), V(CastleRoomHall.From - 0.2f, 22.7f), y, h, 0.4f, new[] { Door(11.7f, 1.7f) }, hid);
        if (!hall) m.Wall(V(23f, Hall + Inner), V(23f, 23f), y, h, 0.6f, use == CastleUse.Books ? new[] { new CastleHole(CastleRoomBooks.Ajar, 1f, 0f, 2.1f, CastleHoleFill.Open), Door(9.5f, 1.6f) } : new[] { Door(9.5f, 1.6f) }, hid);
        m.Use(CastleStuff.Plaster, Plaster, CastleSeen.Close);
        m.Wall(V(hall ? Half - Outer : 23f, 23f), V(Hall + Inner, 23f), y, h, 0.6f, new[] { Door(hall ? Half - Outer - 16.8f : 6.2f, 1.6f) }, hid);
        m.Use(CastleStuff.Plaster, Plaster, CastleSeen.Close);
        m.Wall(V(31.4f, 31.4f), V(23f, 23f), y, h, 0.6f, null, hid);
        m.Use(CastleStuff.Timber, new Color32(92, 68, 46, 255), CastleSeen.Close);
        for (float x = 9.5f; !hall && x < 23f; x += 2.6f)
        {
            m.Box(x - 0.16f, x + 0.16f, h - 0.36f, h, Hall + Inner, 23f, CastleMason.Side.Top | CastleMason.Side.Back | CastleMason.Side.Front);
        }
        for (float z = 25f; z < 38f; z += 2.6f)
        {
            float to = z < 27.5f ? 25f : TowerAt - Mathf.Sqrt(Mathf.Max(0f, TowerOut * TowerOut - (TowerAt - z) * (TowerAt - z)));
            m.Box(Hall + Inner, to, h - 0.36f, h, z - 0.16f, z + 0.16f, CastleMason.Side.Top | CastleMason.Side.Ends);
        }
    }

    void Arches(float y, float h)
    {
        foreach (float x in new[] { Octagon + 0.3f, 22.5f, 30f })
        {
            m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Close);
            for (int k = 0; k < 10; k++)
            {
                Vector2 a = OnArch(k), b = OnArch(k + 1);
                m.Eight(i => new Vector3(x + ((i & 1) == 0 ? -0.4f : 0.4f), (i & 2) == 0 ? ((i & 4) == 0 ? a.y : b.y) : h, (i & 4) == 0 ? a.x : b.x), CastleMason.Side.Top | CastleMason.Side.Back | CastleMason.Side.Front);
            }
            for (int s = -1; s <= 1; s += 2)
            {
                m.Box(x - 0.4f, x + 0.4f, y, y + 4.4f, s > 0 ? Hall - 0.5f : -Hall, s > 0 ? Hall : -Hall + 0.5f, CastleMason.Side.Under | CastleMason.Side.Top);
                m.Cube(x, y + 4.1f, s * (Hall - 0.3f), 1f, 0.32f, 0.7f);
            }
        }

        Vector2 OnArch(int k) => V(-Mathf.Cos(Mathf.PI * k / 10f) * (Hall - 0.5f), y + 4.4f + Mathf.Sin(Mathf.PI * k / 10f) * 2.6f);
    }

    void Outside(int storey, int quarter)
    {
        float y = storey * Storey, top = y + Storey;
        const float edge = 28.4f;
        Vector2 from = V(Half - Outer * 0.5f, -edge), to = V(Half - Outer * 0.5f, edge);
        bool arcade = storey < Storeys - 1;
        var holes = new List<CastleHole>();
        for (int k = RoomBays.Length - 1; k >= 0; k--) holes.Add(new CastleHole(edge - RoomBays[k], 2f, 1.1f, 4.3f, CastleHoleFill.Tall));
        holes.Add(new CastleHole(edge - 4.1f, 1.7f, 1.1f, 4.3f, CastleHoleFill.Tall));
        holes.Add(new CastleHole(edge, 2.8f, 0f, 5f, storey < Storeys ? CastleHoleFill.Open : CastleHoleFill.Tall, true));
        holes.Add(new CastleHole(edge + 4.1f, 1.7f, 1.1f, 4.3f, CastleHoleFill.Tall));
        foreach (float b in RoomBays) holes.Add(new CastleHole(edge + b, 2f, 1.1f, 4.3f, CastleHoleFill.Tall));
        Plain(from, to, y, top);
        m.insideDark = true;
        Body(CastleSeen.Wide);
        m.Wall(from, to, y, top, Outer, holes, CastleMason.Side.Under | CastleMason.Side.Top | CastleMason.Side.Ends);
        m.insideDark = false;
        Vector2 a = V(Half, -edge), c = V(Half, edge);
        Pilasters(a, c, y, top, new[] { 1.9f, 7.4f, 13.4f, 19f, 24.6f, 27.4f }, edge);
        if (!arcade) Courses(a, c, y, top);
        else m.Moulding(a, c, top - 0.75f, 0.35f, 0.28f, CastleSeen.Close);
    }

    void Pilasters(Vector2 a, Vector2 b, float y, float top, float[] at, float middle_)
    {
        Vector2 way = (b - a).normalized, outward = new(way.y, -way.x);
        foreach (float each in at)
            foreach (float u in new[] { middle_ - each, middle_ + each })
            {
                Vector2 p = a + way * u;
                m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
                void Stub(float low, float high, float half, float proud, CastleSeen when)
                {
                    m.seen = when;
                    m.Eight(i => Lift(p + way * ((i & 1) == 0 ? -half : half) + outward * ((i & 4) == 0 ? proud : -0.02f), (i & 2) == 0 ? low : high), CastleMason.Side.Under | CastleMason.Side.Front);
                }
                Stub(y, top - 0.8f, 0.62f, 0.42f, CastleSeen.Wide);
                Stub(y, y + 0.7f, 0.8f, 0.56f, CastleSeen.Close);
                Stub(top - 1.35f, top - 0.8f, 0.84f, 0.6f, CastleSeen.Wide);
            }
    }

    static Vector3 Lift(Vector2 p, float y) => new(p.x, y, p.y);

    void Courses(Vector2 a, Vector2 b, float y, float top)
    {
        m.Moulding(a, b, top - 0.95f, 0.55f, 0.55f);
        m.Moulding(a, b, top - 0.4f, 0.5f, 0.9f);
        m.Moulding(a, b, y + 0.85f, 0.18f, 0.16f, CastleSeen.Close);
        if (top < Terrace - 0.1f) return;
        float length = (b - a).magnitude;
        Vector2 way = (b - a) / length, outward = new(way.y, -way.x);
        m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Close);
        for (float u = 0.5f; u < length; u += 0.9f)
        {
            Vector2 p = a + way * u + outward * 0.2f;
            m.Eight(i => Lift(p + way * ((i & 1) == 0 ? -0.17f : 0.17f) + outward * ((i & 4) == 0 ? 0.28f : -0.2f), top - ((i & 2) == 0 ? 0.62f : 0.28f)), CastleMason.Side.Front | CastleMason.Side.Top);
        }
    }

    void Arcade(int storey)
    {
        float y = storey * Storey, top = y + Storey, face = Half + Gallery;
        m.Use(CastleStuff.Flags, new Color32(196, 186, 166, 255), CastleSeen.All);
        m.Box(Half, face, y - Floor, y, -GalleryHalf, GalleryHalf, CastleMason.Side.Left | (storey == 0 ? CastleMason.Side.Under : CastleMason.Side.None));
        if (storey == Storeys - 2)
        {
            m.Use(CastleStuff.Flags, new Color32(196, 186, 166, 255), CastleSeen.All);
            m.Box(Half, face, top - Floor, top, -GalleryHalf, GalleryHalf, CastleMason.Side.Left);
            m.Rail(V(face - 0.2f, -GalleryHalf), V(face - 0.2f, GalleryHalf), top);
        }
        var holes = new List<CastleHole>();
        const int bays = 9;
        const float each = GalleryHalf * 2f / bays;
        for (int k = 0; k < bays; k++) holes.Add(new CastleHole((k + 0.5f) * each, each - 1.25f, 0f, 5.9f, CastleHoleFill.Open, true, true));
        Plain(V(face - 0.45f, -GalleryHalf), V(face - 0.45f, GalleryHalf), y, top);
        Body(CastleSeen.Wide);
        m.Wall(V(face - 0.45f, -GalleryHalf), V(face - 0.45f, GalleryHalf), y, top - Floor, 0.9f, holes);
        Vector2 a = V(face, -GalleryHalf), b = V(face, GalleryHalf);
        for (int k = 0; k <= bays; k++)
        {
            float z = Mathf.Clamp(-GalleryHalf + k * each, -GalleryHalf + 0.4f, GalleryHalf - 0.4f);
            m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Wide);
            m.Drum(face, z, 0.34f, 0.29f, y + 0.5f, top - 1.55f, 8, 22.5f, false);
            m.seen = CastleSeen.Close;
            m.Cube(face, y, z, 0.95f, 0.5f, 0.95f, CastleMason.Side.Under);
            m.Drum(face, z, 0.3f, 0.52f, top - 1.55f, top - 1.15f, 8, 22.5f, false);
            m.Cube(face, top - 1.15f, z, 1.05f, 0.3f, 1.05f);
        }
        m.Moulding(a, b, top - 0.95f, 0.5f, 0.45f);
        m.Moulding(a, b, top - 0.42f, 0.42f, 0.8f);
        for (int k = 0; k < bays; k++)
        {
            float z = -GalleryHalf + (k + 0.5f) * each;
            m.Use(CastleStuff.Ashlar, Trim, CastleSeen.Near);
            m.Cube(face + 0.06f, y + 5.75f, z, 0.24f, 0.75f, 0.42f);
            if (storey > 0) m.Rail(V(face - 0.45f, z - each * 0.5f + 0.62f), V(face - 0.45f, z + each * 0.5f - 0.62f), y, 1.05f, 0f, 0.42f);
        }
        m.Use(CastleStuff.Ashlar, Stone, CastleSeen.Wide);
        for (int s = -1; s <= 1; s += 2) m.Box(Half, face - 0.9f, y, top - Floor, s * GalleryHalf - 0.3f, s * GalleryHalf + 0.3f, CastleMason.Side.Ends | CastleMason.Side.Under);
    }
}
