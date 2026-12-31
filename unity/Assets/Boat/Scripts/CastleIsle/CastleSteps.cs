using System.Collections.Generic;
using UnityEngine;
using static CastleShape;

// The steps cut into the castle island's steep ways (#1823): where a way climbs, a row of stones a hand high lies across it each metre or half metre, worn hollow in the middle by feet, and the earth is held behind each up to the foot of the next (Held, drawn with the trodden ground by CastleTreads). Each is firm as it is drawn. Under says how high feet stand on them.
public sealed class CastleSteps
{
    public const float Over = 0.045f, Least = 0.17f, Twice = 0.24f, Lowest = 0.09f, Highest = 0.14f, Rises = 0.06f, Before = 0.14f, Behind = 0.18f, Shoulder = 0.34f, Worn = 0.03f;
    public const float Square = 90f, FineTo = 40f, SeenTo = 170f;
    const int Across = 3;

    public readonly struct Step
    {
        public readonly CastleIsleWay way;
        public readonly float station, till, top, foot, half;

        public Step(CastleIsleWay way, float station, float till, float top, float foot) => (this.way, this.station, this.till, this.top, this.foot, half) = (way, station, till, top, foot, way.half - 0.06f);

        public Vector3 At(float s, float left, float high)
        {
            int k = Mathf.Clamp((int)s, 0, way.at.Length - 2);
            Vector2 p = Vector2.LerpUnclamped(way.at[k], way.at[k + 1], s - k), l = Vector2.Lerp(way.Left(k), way.Left(k + 1), s - k).normalized;
            return new Vector3(p.x + l.x * left, high, p.y + l.y * left);
        }

        public float High(float share) => Mathf.Lerp(top, foot, Mathf.Clamp01(share));
    }

    readonly CastleIsleRaised land;
    public readonly List<Step> all = new();
    readonly Dictionary<CastleIsleWay, List<Step>> by = new();

    public CastleSteps(CastleIsleRaised land)
    {
        this.land = land;
        foreach (var w in land.plan.ways) Of(w);
    }

    void Of(CastleIsleWay w)
    {
        by[w] = new List<Step>();
        for (int k = 2; k < w.at.Length - 3; k++)
        {
            float grade = (w.high[k + 1] - w.high[k - 1]) / (w.at[k + 1] - w.at[k - 1]).magnitude, steep = Mathf.Abs(grade);
            if (steep < Least || land.waters.Crossed(w.at[k]) || Shared(w, k)) continue;
            int many = steep > Twice ? 2 : 1;
            for (int j = 0; j < many; j++)
            {
                float at = k + (grade > 0f ? j : many - j) / (float)many, till = at + Mathf.Sign(grade) / many, high = Mathf.Clamp(steep / many * 0.7f, Lowest, Highest);
                if ((w.HighAt(till) - w.HighAt(at)) * Mathf.Sign(steep) < Rises) continue;
                by[w].Add(new Step(w, at, till, w.HighAt(at) + Over + high, w.HighAt(till) + Over + 0.008f));
            }
        }
        all.AddRange(by[w]);
    }

    bool Shared(CastleIsleWay w, int k)
    {
        foreach (var o in land.plan.ways)
        {
            if (o != w && o.Off(w.at[k], out _) < o.half + w.half + 0.3f) return true;
        }
        return false;
    }

    public float Under(CastleIsleWay w, float station)
    {
        foreach (var s in by[w])
        {
            float share = (station - s.station) / (s.till - s.station);
            if (share >= 0f && share < 1f) return s.High(share);
        }
        return w.HighAt(station) + 0.03f;
    }

    public void Draw(System.Func<string, CastleShape> of)
    {
        var known = new Dictionary<(int, int), int>();
        foreach (var step in all)
        {
            var at = step.At(step.station, 0f, 0f);
            var key = (Mathf.FloorToInt(at.x / Square), Mathf.FloorToInt(at.z / Square));
            if (!known.TryGetValue(key, out int n)) known[key] = n = known.Count;
            Draw(of($"steps{n}"), step);
            Far(of($"farsteps{n}"), step);
        }
    }

    static void Far(CastleShape s, Step step)
    {
        float up = Mathf.Sign(step.till - step.station);
        var c = CastleColours.Granite * 0.94f;
        s.Frame(Vector3.zero);
        Vector3 P(float side, float along, float down) => step.At(step.station + up * along, side * step.half, step.top - down);
        s.Quad(P(-1f, -Before, 0.01f), P(1f, -Before, 0.01f), P(1f, Behind, 0.01f), P(-1f, Behind, 0.01f), CastleIsleStuff.Rock, c, Vector3.up);
        s.Quad(P(-1f, -Before, 0.35f), P(1f, -Before, 0.35f), P(1f, -Before, 0.01f), P(-1f, -Before, 0.01f), CastleIsleStuff.Rock, c * 0.82f, step.At(step.station - up, 0f, 0f) - step.At(step.station, 0f, 0f));
    }

    static void Draw(CastleShape s, Step step)
    {
        float up = Mathf.Sign(step.till - step.station);
        int seed = (int)(step.station * 2f) + (int)(step.way.at[0].x * 7f) * 512;
        float U(int salt) => Seeded.Unit(CastleIsleRock.Seed, seed, salt);
        s.Frame(Vector3.zero);
        float first = Mathf.Lerp(-0.5f, -0.2f, U(301)), second = Mathf.Lerp(0.15f, 0.5f, U(302));
        var ends = step.half > 1f ? new[] { -1f, first, second, 1f } : new[] { -1f, first + 0.35f, 1f };
        for (int n = 0; n + 1 < ends.Length; n++) Stone(s, step, up, ends[n] * step.half + 0.006f, ends[n + 1] * step.half - 0.006f, 0.012f * (U(303 + n) - 0.5f), 0.045f * (U(306 + n) - 0.5f), CastleColours.Granite * (0.84f + 0.24f * U(309 + n)));
        Vector3 a = step.At(step.station, 0f, 0f), b = step.At(step.till, 0f, 0f), mid = (a + b) * 0.5f;
        float l = new Vector2(b.x - a.x, b.z - a.z).magnitude;
        s.Frame(mid, Mathf.Atan2(b.z - a.z, b.x - a.x) * Mathf.Rad2Deg);
        s.Solid(-l * 0.5f - Before, l * 0.5f - Before, step.top - 0.5f, step.top - Worn * 0.5f, -step.half, step.half, step.foot - step.top);
        s.Frame(Vector3.zero);
    }

    static void Stone(CastleShape s, Step step, float up, float from, float till, float high, float ahead, Color c)
    {
        Vector3 P(int i, float along, float wear, float down)
        {
            float left = Mathf.Lerp(from, till, i / (float)Across), hollow = left / (step.half * 0.5f);
            return step.At(step.station + up * along, left, step.top + high - down - Worn * wear * Mathf.Exp(-hollow * hollow));
        }
        var look = step.At(step.station - up, 0f, 0f) - step.At(step.station, 0f, 0f);
        for (int i = 0; i < Across; i++)
        {
            Vector3 Lip(int k) => P(k, ahead - Before, 1.5f, 0.02f);
            Vector3 Edge(int k) => P(k, ahead - Before + 0.03f, 1.15f, 0f);
            s.Quad(Edge(i), Edge(i + 1), P(i + 1, Behind, 0.7f, 0f), P(i, Behind, 0.7f, 0f), CastleIsleStuff.Rock, c, Vector3.up);
            s.Quad(Lip(i), Lip(i + 1), Edge(i + 1), Edge(i), CastleIsleStuff.Rock, c * 1.04f, look + Vector3.up);
            s.Quad(P(i, ahead - Before, 0f, 0.45f), P(i + 1, ahead - Before, 0f, 0.45f), Lip(i + 1), Lip(i), CastleIsleStuff.Rock, c * 0.82f, look);
        }
        foreach (int i in new[] { 0, Across })
            if (Mathf.Abs(i == 0 ? from : till) > step.half - 0.05f) s.Quad(P(i, ahead - Before, 0f, 0.45f), P(i, Behind, 0f, 0.45f), P(i, Behind, 0.7f, 0f), P(i, ahead - Before + 0.03f, 1.15f, 0f), CastleIsleStuff.Rock, c * 0.9f, step.At(step.station, i == 0 ? -1f : 1f, 0f) - step.At(step.station, 0f, 0f));
    }

    public static IEnumerable<(Vector3 at, float within)[]> Held(Step step)
    {
        float up = Mathf.Sign(step.till - step.station), l = Mathf.Abs(step.till - step.station);
        const int Along = 3;
        for (int k = 0; k <= Along; k++)
        {
            float share = k / (float)Along, s = step.station + up * Mathf.Lerp(Behind - 0.03f, l, share), high = step.High((s - step.station) / (step.till - step.station)) - 0.012f - 0.012f * Mathf.Sin(share * Mathf.PI), low = step.way.HighAt(s) - 0.06f;
            yield return new[] { (step.At(s, -step.half - Shoulder, low), 0.75f), (step.At(s, -step.half + 0.05f, high), 1f), (step.At(s, 0f, high - 0.012f), 1f), (step.At(s, step.half - 0.05f, high), 1f), (step.At(s, step.half + Shoulder, low), 0.75f) };
        }
    }
}
