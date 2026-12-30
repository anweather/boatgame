using System.Collections.Generic;
using UnityEngine;

// What stands on, leans at and grows up the long blank walls of the castle town's back alleys (#1824): it goes along both sides of every alley, looks for a stretch of wall with nothing on it (Blank asks the faces already laid, so it needs not know whose wall it is), and puts one thing there: a back door, a barred window, a cellar's hatch, a leaning ladder, a vine, a shelf of pots, tools, a cat along the top. Nothing here stops a step.
public sealed class CastleBacks
{
    public const float Looks = 1.1f, Apart = 2.3f, Reach = 4.2f, Half = 0.7f, Cell = 2f;
    const int Wide = 230, Deep = 140;
    static readonly Vector2 From = new(-138f, -140f);

    static readonly Color32[] Leaves = { new(74, 96, 42, 255), new(92, 112, 48, 255), new(58, 82, 40, 255), new(120, 110, 52, 255) };
    static readonly Color32[] Doors = { new(98, 72, 50, 255), new(84, 92, 74, 255), new(120, 66, 48, 255), new(74, 88, 104, 255) };
    static readonly Color32 Pale = new(150, 122, 86, 255), Dark = new(52, 46, 42, 255), Sawn = new(206, 196, 176, 255);

    readonly CastlePlan plan;
    readonly CastleMason m;
    readonly CastleBeasts beasts;
    readonly List<int>[] near = new List<int>[Wide * Deep];

    public CastleBacks(CastlePlan plan, CastleMason mason, CastleBeasts beasts) => (this.plan, m, this.beasts) = (plan, mason, beasts);

    static int At(float x, float z) => x < From.x || z < From.y || x >= From.x + Wide * Cell || z >= From.y + Deep * Cell ? -1 : (int)((z - From.y) / Cell) * Wide + (int)((x - From.x) / Cell);

    void Sorted()
    {
        for (int k = 0; k < m.faces.Count; k++)
        {
            var f = m.faces[k];
            if (Mathf.Abs(f.normal.y) > 0.3f || f.indoors) continue;
            Vector3 low = Vector3.Min(Vector3.Min(f.a, f.b), Vector3.Min(f.c, f.d)), high = Vector3.Max(Vector3.Max(f.a, f.b), Vector3.Max(f.c, f.d));
            if (At(low.x, low.z) >= 0 && At(high.x, high.z) >= 0) Listed(k, low, high);
        }
    }

    void Listed(int face, Vector3 low, Vector3 high)
    {
        for (float z = Mathf.Floor(low.z / Cell) * Cell + 0.01f; z <= high.z + 0.02f; z += Cell)
            for (float x = Mathf.Floor(low.x / Cell) * Cell + 0.01f; x <= high.x + 0.02f; x += Cell)
                if (At(x, z) is var c && c >= 0) (near[c] ??= new List<int>()).Add(face);
    }

    int Strikes(Vector3 from, Vector2 way, float most, out float least)
    {
        int struck = -1, was = -1;
        least = most;
        var to = new Vector3(way.x, 0f, way.y);
        for (float t = 0f; t <= most + Cell * 0.5f; t += Cell * 0.5f)
        {
            int c = At(from.x + way.x * t, from.z + way.y * t);
            if (c < 0 || c == was || near[was = c] == null) continue;
            foreach (int k in near[c])
                if (Meets(m.faces[k], from, to) is { } off && off < least) (struck, least) = (k, off);
        }
        return struck;
    }

    static float? Meets(in CastleFace f, Vector3 from, Vector3 to)
    {
        float lean = Vector3.Dot(f.normal, to);
        if (Mathf.Abs(lean) < 0.2f) return null;
        float t = Vector3.Dot(f.a - from, f.normal) / lean;
        if (t < 0f) return null;
        Vector3 p = from + to * t;
        return Within(p, f.a, f.b, f.c, f.normal) || !f.triangle && Within(p, f.a, f.c, f.d, f.normal) ? t : null;
    }

    static bool Within(Vector3 p, Vector3 a, Vector3 b, Vector3 c, Vector3 n)
    {
        float x = Vector3.Dot(Vector3.Cross(b - a, p - a), n), y = Vector3.Dot(Vector3.Cross(c - b, p - b), n), z = Vector3.Dot(Vector3.Cross(a - c, p - c), n);
        return x >= 0f && y >= 0f && z >= 0f || x <= 0f && y <= 0f && z <= 0f;
    }

    bool Blank(Vector2 on, float foot, Vector2 out_)
    {
        Vector2 along = CastleLine.Left(out_), stood = on + out_ * 0.6f;
        for (int k = -1; k <= 1; k++)
            foreach (float y in new[] { 0.4f, 1.05f, 1.7f })
            {
                Vector2 p = stood + along * (k * Half);
                if (Strikes(new Vector3(p.x, foot + y, p.y), -out_, 0.75f, out float off) < 0 || Mathf.Abs(off - 0.6f) > 0.05f) return false;
            }
        return true;
    }

    public void Lay()
    {
        Sorted();
        int n = 0;
        foreach (var w in plan.ways)
        {
            if (!w.alley) continue;
            Along(w.line, -1f, ref n);
            Along(w.line, 1f, ref n);
        }
    }

    void Along(CastleLine line, float side, ref int n)
    {
        for (float t = 2.5f; t < line.Length - 2f; t += Looks)
            if (Dress(line.At(t), CastleLine.Left(line.WayAbout(t, 2f)) * side, ++n)) t += Apart - Looks;
    }

    bool Dress(Vector2 from, Vector2 way, int n)
    {
        float eye = plan.ground.High(from) + 1.2f;
        int k = Strikes(new Vector3(from.x, eye, from.y), way, Reach, out float off);
        if (k < 0 || m.faces[k].stuff is not (CastleStuff.Rubble or CastleStuff.Ashlar or CastleStuff.Plaster or CastleStuff.Boards)) return false;
        Vector2 out_ = new Vector2(m.faces[k].normal.x, m.faces[k].normal.z).normalized, on = from + way * off;
        if (Vector2.Dot(out_, way) > 0f) out_ = -out_;
        float foot = plan.ground.High(on + out_ * 0.3f);
        if (Vector2.Dot(out_, way) > -0.75f || !Blank(on, foot, out_)) return false;
        Vector2 high = on + out_ * 0.6f, along = CastleLine.Left(out_) * 0.6f;
        bool tall = Strikes(new Vector3(high.x, foot + 2.7f, high.y), -out_, 0.75f, out _) >= 0, level = Mathf.Abs(plan.ground.High(on + along) - plan.ground.High(on - along)) < 0.28f;
        m.Stand(on, foot, out_);
        bool was = m.solid;
        m.solid = false;
        Put(Seeded.Unit(n, 18301), tall, level, n, on, out_);
        m.solid = was;
        m.Set(CastleMason.Flat);
        return true;
    }

    void Put(float dice, bool tall, bool level, int n, Vector2 on, Vector2 out_)
    {
        var face = new CastleFront(m, new Vector2(1f, 0f), new Vector2(-1f, 0f));
        if (tall && level && dice < 0.2f) face.Door(1f, 0.12f, 0.9f, 1.85f, Doors[n % 4], n % 2 == 0);
        else if (tall && dice < 0.38f) Barred(face, n);
        else if (dice < 0.48f) Hatch(face);
        else if (dice < 0.6f) Ladder(tall ? 3.3f : 2.35f, n);
        else if (dice < 0.8f) Vine(tall ? 3f + 1.2f * Seeded.Unit(n, 18302) : 1.95f, n);
        else if (dice < 0.88f) Shelf(n);
        else if (dice < 0.94f || tall) Tools(n);
        else beasts.Cat(on - out_ * 0.18f, Mathf.Atan2(out_.x, out_.y) * Mathf.Rad2Deg + 90f, n, n % 3 != 0, Top(on, out_));
    }

    float Top(Vector2 on, Vector2 out_)
    {
        float foot = plan.ground.High(on + out_ * 0.3f), y = 1.7f;
        Vector2 stood = on + out_ * 0.6f;
        for (; y < 3f; y += 0.02f)
            if (Strikes(new Vector3(stood.x, foot + y, stood.y), -out_, 0.75f, out _) < 0) break;
        return foot + y;
    }

    void Barred(CastleFront face, int n)
    {
        const float low = 1.45f, high = 2.1f;
        face.Window(1f, low, high, 0.6f, Doors[(n / 4) % 4], n % 3 == 0, true);
        m.Use(CastleStuff.Iron, Dark, CastleSeen.Hand);
        for (float u = 0.8f; u < 1.25f; u += 0.13f) face.Stick(u, low, u, high, 0.013f, 0.1f);
    }

    void Hatch(CastleFront face)
    {
        m.Use(CastleStuff.Ashlar, Sawn, CastleSeen.Close);
        face.Proud(0.42f, 1.58f, 0.86f, 1.04f, 0f, 0.1f);
        face.Proud(0.42f, 1.58f, 0.02f, 0.16f, 0f, 0.16f);
        m.Use(CastleStuff.Planks, Doors[0], CastleSeen.Close);
        face.Flat(0.52f, 1.48f, 0.16f, 0.86f, 0.04f);
        m.Use(CastleStuff.Iron, Dark, CastleSeen.Hand);
        foreach (float y in new[] { 0.3f, 0.68f }) face.Flat(0.54f, 1.46f, y, y + 0.05f, 0.05f);
        face.Proud(0.96f, 1.04f, 0.44f, 0.56f, 0.04f, 0.1f);
    }

    void Ladder(float high, int n)
    {
        m.Use(CastleStuff.Timber, Pale, CastleSeen.Close);
        float lean = (n % 2 * 2 - 1) * 0.12f, off = high * 0.22f;
        Vector3 On(float s, float u) => new(s * (0.21f - 0.03f * u) + lean * u, high * u, Mathf.Lerp(off, 0.05f, u));
        for (int s = -1; s <= 1; s += 2) m.Beam(On(s, 0f), On(s, 1f), 0.055f, 0.045f);
        m.seen = CastleSeen.Hand;
        int rungs = Mathf.RoundToInt(high / 0.29f);
        for (int k = 1; k < rungs; k++) m.Beam(On(-1f, k / (float)rungs), On(1f, k / (float)rungs), 0.035f, 0.035f);
    }

    void Vine(float high, int n)
    {
        m.Use(CastleStuff.Timber, new Color32(92, 74, 54, 255), CastleSeen.Close);
        float bend = Seeded.Unit(n, 18303) - 0.5f;
        Vector3 On(float u) => new(bend * u * 0.9f + 0.1f * Mathf.Sin(u * 7f), high * 0.8f * u, 0.04f);
        for (int k = 0; k < 6; k++) m.Beam(On(k / 6f), On((k + 1f) / 6f), 0.055f - 0.006f * k, 0.05f - 0.005f * k);
        for (int k = 0; k < 170; k++)
        {
            float y = Mathf.Sqrt(Seeded.Unit(n, k, 18304)), half = 0.25f + 0.85f * y * (1.12f - y) * 2f, x = (Seeded.Unit(n, k, 18305) * 2f - 1f) * half;
            Vector3 at = new(On(y).x + x, high * (0.16f + 0.84f * y) - 0.24f * x * x, 0.06f + 0.10f * Seeded.Unit(n, k, 18306));
            float a = 6.28f * Seeded.Unit(n, k, 18307), size = 0.055f + 0.065f * Seeded.Unit(n, k, 18308);
            Vector3 s = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0.25f) * size, t = new Vector3(-Mathf.Sin(a), Mathf.Cos(a), -0.2f) * size;
            m.Use(CastleStuff.Leaf, Leaves[(int)(3.99f * Seeded.Unit(n, k, 18309))], k % 4 == 0 ? CastleSeen.Close : CastleSeen.Hand);
            m.Quad(at - s, at - t, at + s, at + t);
        }
    }

    void Shelf(int n)
    {
        m.Use(CastleStuff.Planks, Pale, CastleSeen.Close);
        m.Box(-0.62f, 0.62f, 1.3f, 1.335f, 0.01f, 0.24f);
        foreach (float x in new[] { -0.45f, 0.45f }) m.Beam(new Vector3(x, 1.08f, 0.02f), new Vector3(x, 1.3f, 0.2f), 0.04f, 0.04f);
        for (int k = 0; k < 4; k++)
        {
            float x = -0.45f + 0.3f * k, r = 0.07f + 0.03f * Seeded.Unit(n, k, 18310);
            m.Use(CastleStuff.Tile, new Color32(172, 98, 66, 255), CastleSeen.Near);
            m.Drum(x, 0.13f, r * 0.8f, r, 1.335f, 1.335f + r * 1.9f, 7);
            m.Use(CastleStuff.Leaf, Leaves[k], CastleSeen.Hand);
            for (int s = 0; s < 4; s++) m.Beam(new Vector3(x, 1.335f + r * 1.8f, 0.13f), new Vector3(x, 1.52f + r, 0.13f) + 0.11f * new Vector3(Mathf.Cos(s * 1.57f + k), 0.3f, Mathf.Sin(s * 1.57f + k) * 0.8f), 0.07f, 0.02f);
        }
    }

    void Tools(int n)
    {
        m.Use(CastleStuff.Timber, Pale, CastleSeen.Close);
        for (int k = 0; k < 3; k++)
        {
            float x = -0.4f + 0.36f * k, high = 1.35f + 0.3f * Seeded.Unit(n, k, 18311), lean = 0.12f * (Seeded.Unit(n, k, 18312) - 0.5f);
            m.Beam(new Vector3(x, 0f, 0.3f), new Vector3(x + lean, high, 0.05f), 0.035f, 0.035f);
            if (k == 0) m.Beam(new Vector3(x + lean - 0.2f, high, 0.06f), new Vector3(x + lean + 0.2f, high, 0.06f), 0.04f, 0.05f);
            else if (k == 1)
            {
                m.Use(CastleStuff.Iron, Dark, CastleSeen.Close);
                m.Beam(new Vector3(x + lean, high - 0.04f, 0.05f), new Vector3(x + lean + 0.24f, high - 0.1f, 0.12f), 0.05f, 0.015f);
                m.Use(CastleStuff.Straw, new Color32(186, 156, 92, 255), CastleSeen.Close);
            }
            else m.Loft(new[] { new Vector3(x, 0f, 0.3f), new Vector3(x, 0.2f, 0.27f), new Vector3(x, 0.42f, 0.23f) }, new[] { new Vector2(0.13f, 0.06f), new Vector2(0.09f, 0.05f), new Vector2(0.025f, 0.025f) }, 7);
        }
    }
}
