using UnityEngine;

// The stacks the people of the cliff build where there is no cliff (CountryCliff): the rock a house stands on or in, and the little stacks for the birds.
public sealed partial class CountryCliff
{
    const int Around = 20;

    static Vector3 OnRock(float t, float grow, float y, float mid, float half, float z0, float z1)
    {
        float a = Mathf.PI * (1f - t), c = Mathf.Cos(a), s = Mathf.Sin(a);
        return new Vector3(mid + Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), 0.42f) * (half + grow), y, z0 + Mathf.Pow(Mathf.Max(0f, s), 0.5f) * (z1 - z0 + grow));
    }

    static void Stacked(Grown g, int seed, float mid, float half, float z0, float z1, float front, float back, int courses, float lean, int birds, bool capped = true, float shoulder = float.NaN)
    {
        float High(int i) => Mathf.Lerp(front, back, Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * i / Around)), 0.8f)) * (0.95f + 0.1f * U(seed, i / 2, 11311));
        float Grow(int j) => -lean * j + 0.12f * (U(seed, j, 11313) - 0.5f);
        Vector3 P(int i, int j, bool top)
        {
            float jag = 0.16f * (U(seed + i * 7, j, 11315) - 0.5f), y = j + (top ? 1 : 0) == 0 ? -0.5f : High(i) * (j + (top ? 1f : 0f) + 0.16f * (U(seed, i / 3 + j * 9, 11317) - 0.5f)) / courses;
            return OnRock(i / (float)Around, Grow(j) + jag, y, mid, half, z0, z1);
        }
        string Of(int i, int j)
        {
            float u = U(seed + i / 2, j, 11319);
            return j >= courses - 1 ? u < 0.75f ? White : Streak : u < 0.44f ? White : u < 0.74f ? Streak : u < 0.93f ? Bare : Deep;
        }
        void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, string look)
        {
            foreach (var (u, v, w) in new[] { (a, b, c), (a, c, d), (a, c, b), (a, d, c) }) g.Facet(u, v, w, look);
        }
        Vector3 Out(int i, int j, float by, float down)
        {
            var p = P(i, j, true);
            var way = new Vector3(p.x - mid, 0f, p.z - (z0 + z1) * 0.5f).normalized;
            return p + way * by - Vector3.up * down;
        }
        float Jut(int i, int j) => U(seed + i / 3, j, 11333) < 0.24f ? 0.05f : 0.2f + 0.2f * U(seed + i, j, 11335);
        for (int j = 0; j < courses; j++)
            for (int i = 0; i < Around; i++)
            {
                Vector3 a = P(i, j, false), b = P(i + 1, j, false), c = P(i + 1, j, true), d = P(i, j, true);
                if (j > 0) (a.y, b.y) = (P(i, j - 1, true).y - 0.03f, P(i + 1, j - 1, true).y - 0.03f);
                var m = Vector3.Lerp(Vector3.Lerp(a, b, 0.5f), Vector3.Lerp(d, c, 0.5f), 0.5f) + (Out(i, j, 1f, 0f) - P(i, j, true)) * (0.12f * U(seed + i, j, 11337));
                foreach (var (u, v) in new[] { (a, b), (b, c), (c, d), (d, a) }) g.Facet(u, v, m, Of(i, j));
                if (j == courses - 1) continue;
                float o0 = Jut(i, j), o1 = Jut(i + 1, j);
                Vector3 e = P(i, j + 1, false), f = P(i + 1, j + 1, false);
                (e.y, f.y) = (d.y, c.y);
                g.shown = GrownShown.Whole;
                Quad(Out(i, j, o0, 0.11f), Out(i + 1, j, o1, 0.11f), Out(i + 1, j, o1, 0f), Out(i, j, o0, 0f), i % 4 == 1 ? White : Black);
                Quad(Out(i, j, -0.1f, 0.11f), Out(i + 1, j, -0.1f, 0.11f), Out(i + 1, j, o1, 0.11f), Out(i, j, o0, 0.11f), Deep);
                g.shown = GrownShown.Always;
                Quad(Out(i, j, o0, 0f), Out(i + 1, j, o1, 0f), f + (f - c).normalized * 0.12f, e + (e - d).normalized * 0.12f, White);
            }
        if (!float.IsNaN(shoulder))
            for (int j = 0; j < courses; j++)
                foreach (int i in new[] { 0, Around })
                {
                    Vector3 a = P(i, j, false), b = P(i, j, true);
                    float x = i == 0 ? mid - shoulder : mid + shoulder;
                    Quad(a, new Vector3(x, a.y, z0 + 0.2f), new Vector3(x, b.y, z0 + 0.2f), b, Of(i / 2, j));
                }
        for (int k = 0; k < birds; k++)
        {
            int i = 1 + (int)((Around - 2) * U(seed, k, 11321)), j = 1 + (int)((courses - 1.01f) * U(seed, k, 11323));
            var at = Out(i, j - 1, 0.16f, -0.02f);
            var way = at - new Vector3(mid, at.y, (z0 + z1) * 0.5f);
            RookeryBirds.Standing(g, at, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg + 70f * (U(seed, k, 11325) - 0.5f), 0.85f, seed + k, U(seed, k, 11327) < 0.5f);
        }
        if (!capped) return;
        const int rows = 5;
        Vector3 Top(int i, int k)
        {
            Vector3 a = P(i, courses - 1, true), b = P(Around - i, courses - 1, true);
            float t = k / (float)rows;
            return Vector3.Lerp(a, b, t) + Vector3.up * (0.45f * Mathf.Sin(Mathf.PI * t) * (0.7f + 0.5f * U(seed + i, k, 11329)) - (k is 0 or rows ? 0.02f : 0f));
        }
        for (int i = 0; i < Around / 2; i++)
        {
            for (int k = 0; k < rows; k++)
            {
                string look = U(seed + i, k, 11331) < 0.6f ? Turf : Straw;
                g.Facet(Top(i, k), Top(i, k + 1), Top(i + 1, k + 1), look);
                g.Facet(Top(i, k), Top(i + 1, k + 1), Top(i + 1, k), look);
            }
            foreach (int k in new[] { 0, rows }) RookeryParts.Tuft(g, Top(i, k) + Vector3.up * 0.08f, new Vector3(0f, -0.4f, 0f), 0.16f, Straw);
            if (i % 2 == 1) RookeryParts.Tuft(g, Top(i, 2 + i % 2), new Vector3(0.05f, 0.42f, 0.05f), 0.12f, Straw);
        }
    }

    static void Rock(KitRecipe r, SettlementBuilding h)
    {
        bool tall = h.eaves > 4f;
        var g = new Grown(r) { thrifty = true };
        Stacked(g, Mathf.Abs(h.seed) % 9973, h.wide * 0.5f, h.wide * 0.5f - 0.2f, 1.45f, h.deep - 0.25f, h.eaves + 0.45f, h.eaves + (tall ? 2.4f : 2.1f), tall ? 11 : 7, 0.035f, tall ? 13 : 9, true, h.wide * 0.5f - Aside - 0.35f);
    }

    static void Stack(Grown g, Vector3 foot, float round, float high, int seed, int birds)
    {
        int courses = Mathf.Max(4, Mathf.RoundToInt(high / 0.75f));
        const int sides = 9;
        Vector3 P(int i, int j, bool top)
        {
            float a = Round * (i % sides) / sides, out_ = round * (1f - 0.42f * j / courses) * (0.9f + 0.24f * U(seed + i % sides, j, 11371));
            return foot + new Vector3(Mathf.Cos(a) * out_, j + (top ? 1 : 0) == 0 ? -0.6f : high * (j + (top ? 1 : 0)) / courses, Mathf.Sin(a) * out_);
        }
        for (int j = 0; j < courses; j++)
            for (int i = 0; i < sides; i++)
            {
                float u = U(seed + i, j, 11373);
                string look = j > courses - 3 ? White : u < 0.36f ? White : u < 0.66f ? Streak : u < 0.9f ? Bare : Deep;
                Vector3 a = P(i, j, false), b = P(i + 1, j, false), c = P(i + 1, j, true), d = P(i, j, true), n0 = j == courses - 1 ? foot + Vector3.up * (high + 0.25f) : P(i, j + 1, false), n1 = j == courses - 1 ? n0 : P(i + 1, j + 1, false);
                if (j < courses - 1) (n0.y, n1.y) = (d.y, c.y);
                g.Facet(a, c, b, look);
                g.Facet(a, d, c, look);
                g.Facet(d, n1, c, j == courses - 1 ? Turf : White);
                if (j < courses - 1) g.Facet(d, n0, n1, White);
            }
        for (int k = 0; k < birds; k++)
        {
            int j = 1 + (int)((courses - 1.01f) * U(seed, k, 11375)), i = (int)(sides * U(seed, k, 11377));
            var at = Vector3.Lerp(P(i, j - 1, true), P(i, j, false) + Vector3.up * 0f, 0.4f);
            at.y = P(i, j - 1, true).y + 0.02f;
            RookeryBirds.Standing(g, at, 90f - 360f * i / sides, 0.85f, seed + k, k % 2 == 0);
        }
        RookeryBirds.Standing(g, foot + Vector3.up * (high + 0.24f), 40f * seed, 0.95f, seed);
    }
}
