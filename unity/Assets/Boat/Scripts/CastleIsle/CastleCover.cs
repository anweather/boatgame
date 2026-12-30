using System.Threading.Tasks;
using UnityEngine;

// What covers the castle island's ground (#1823), a corner each metre, four shares: trodden, leaf litter under trees, sand, and moss or tended turf; before people and after. And in `more`: where petals lie, where a stream's bed is, and how far a place in the sea is from the shore, up to forty metres. CastleIsle asks it once everything stands.
public sealed class CastleCover
{
    const int Wide = CastleIsleRaised.Wide;
    public readonly byte[] before = new byte[Wide * Wide * 4], after = new byte[Wide * Wide * 4], more = new byte[Wide * Wide * 4];

    public CastleCover(CastleIsleRaised land, CastleIsleWoods woods)
    {
        var shade = new[] { new float[Wide * Wide], new float[Wide * Wide] };
        var petals = new float[Wide * Wide];
        foreach (var s in woods.all)
        {
            bool low = s.tree >= CastleIsleTree.Azalea;
            if (low) continue;
            float r = CastlePlants.Wide(s.tree) * s.size * 1.15f;
            bool airy = s.tree is CastleIsleTree.Cherry or CastleIsleTree.CherryTall or CastleIsleTree.CherryBud or CastleIsleTree.OldCherry;
            if (s.when != CastleIsleWoods.After) Round(shade[0], s.at, r, airy ? 0.45f : 0.95f);
            if (s.when != CastleIsleWoods.Before) Round(shade[1], s.at, r, airy ? 0.18f : 0.95f);
            if (s.when == CastleIsleWoods.After && s.tree is CastleIsleTree.Cherry or CastleIsleTree.OldCherry) Round(petals, s.at, r * 1.5f, 0.85f);
            if (s.when == CastleIsleWoods.After && s.tree == CastleIsleTree.CherryTall) Round(petals, s.at, r * 1.2f, 0.28f);
        }
        var shore = FromShore(land.high);
        var plan = land.plan;
        var quay = plan.Of("the landing");
        Parallel.For(0, Wide, j =>
        {
            for (int i = 0; i < Wide; i++)
            {
                int c = j * Wide + i;
                var p = CastleIsleRaised.At(i, j);
                float wavy = CastleIsleRock.Noise(p, 7f, 101) * 0.35f, washed = CastleIsleRock.Smooth(quay.radius + 9f, quay.radius + 6f, (p - quay.at).magnitude);
                for (int k = 0; k < 2; k++)
                {
                    float[] g = k == 0 ? land.before : land.high;
                    float h = g[c], steep = i > 0 && j > 0 && i < Wide - 1 && j < Wide - 1 ? new Vector2(g[c + 1] - g[c - 1], g[c + Wide] - g[c - Wide]).magnitude * 0.5f : 0f;
                    var to = k == 0 ? before : after;
                    to[c * 4 + 1] = Share(shade[k][c]);
                    to[c * 4 + 2] = Share(CastleIsleRock.Smooth(2.9f, 1.7f, h + wavy) * Mathf.Max(washed * k, CastleIsleRock.Smooth(0.5f, 0.3f, steep)));
                }
                after[c * 4] = Share(Trodden(land, p, c));
                after[c * 4 + 3] = Share(Tended(plan, p));
                more[c * 4] = Share(petals[c]);
                more[c * 4 + 1] = Share(land.waters.bed[c]);
                if (CastlePond.Off(p) < 0.1f) (after[c * 4 + 1], after[c * 4 + 3], more[c * 4]) = (255, 0, 0);
                more[c * 4 + 2] = Share(shore[c] / 40f);
                more[c * 4 + 3] = 255;
            }
        });
    }

    static float[] FromShore(float[] high)
    {
        var off = new float[Wide * Wide];
        for (int c = 0; c < off.Length; c++) off[c] = high[c] > 0f ? 0f : 99f;
        void Pass(int c, int back)
        {
            if (off[c] <= 0f) return;
            off[c] = Mathf.Min(off[c], Mathf.Min(off[c + back] + 1f, Mathf.Min(off[c + back * Wide] + 1f, Mathf.Min(off[c + back * (Wide + 1)], off[c + back * (Wide - 1)]) + 1.414f)));
        }
        for (int c = Wide + 1; c < off.Length - Wide - 1; c++) if (c % Wide is > 0 and < Wide - 1) Pass(c, -1);
        for (int c = off.Length - Wide - 2; c > Wide; c--) if (c % Wide is > 0 and < Wide - 1) Pass(c, 1);
        return off;
    }

    static byte Share(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);

    static float Trodden(CastleIsleRaised land, Vector2 p, int c)
    {
        Vector2 lo = CastleIslePlan.CourtMin, hi = CastleIslePlan.CourtMax;
        if (p.x > lo.x && p.x < hi.x && p.y > lo.y && p.y < hi.y) return 0.62f + 0.3f * CastleIsleRock.Noise(p, 9f, 103);
        if (CastlePond.Off(p) < 0.9f) return 0f;
        float steep = c > Wide && c < Wide * (Wide - 1) ? new Vector2(land.high[c + 1] - land.high[c - 1], land.high[c + Wide] - land.high[c - Wide]).magnitude * 0.5f : 0f, shore = CastlePond.Off(p);
        float round = shore > 1.2f && shore < 4.4f ? CastleIsleRock.Smooth(1.2f, 1.9f, shore) * CastleIsleRock.Smooth(4.4f, 3.6f, shore) * 0.9f : 0f;
        return Mathf.Max(CastleIsleRock.Smooth(0.5f, -0.5f, land.walked[c]), round, CastleIsleRock.Smooth(0.5f, -0.7f, land.trodden[c]) * CastleIsleRock.Smooth(0.42f, 0.22f, steep) * (shore < 9f ? 0f : 1f));
    }

    static float Tended(CastleIslePlan plan, Vector2 p)
    {
        float much = CastleIsleRock.Smooth(10f, 5f, CastlePond.Off(p));
        foreach (string name in new[] { "the shrine", "the temple", "the tea room" })
        {
            var q = plan.Of(name);
            much = Mathf.Max(much, CastleIsleRock.Smooth(q.radius + 3f, q.radius - 0.5f, (p - q.at).magnitude));
        }
        return much;
    }

    static void Round(float[] to, Vector3 at, float r, float much)
    {
        int i0 = Mathf.Max(0, Mathf.FloorToInt(at.x - r) + Wide / 2), i1 = Mathf.Min(Wide - 1, Mathf.CeilToInt(at.x + r) + Wide / 2), j0 = Mathf.Max(0, Mathf.FloorToInt(at.z - r) + Wide / 2), j1 = Mathf.Min(Wide - 1, Mathf.CeilToInt(at.z + r) + Wide / 2);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                var p = CastleIsleRaised.At(i, j);
                float d = Mathf.Sqrt((p.x - at.x) * (p.x - at.x) + (p.y - at.z) * (p.y - at.z)) / r;
                if (d >= 1f) continue;
                float share = much * CastleIsleRock.Smooth(1f, 0.45f, d);
                int c = j * Wide + i;
                to[c] = to[c] + share * (1f - to[c]);
            }
    }
}
