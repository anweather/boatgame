using UnityEngine;
using static SquareForms;

// The bone city's squares' own things (#1790): a whale's skull laid mouth up as the fountain, water off its brow into the ring of vertebrae; a spout down a rib; a booth of baleen under a bowed rib; and, where no tree grows, shade of kelp hung from a crown of ribs.
public static class BoneSquares
{
    const string Rib = BoneCityParts.Rib, Vertebra = BoneCityParts.Vertebra, Baleen = BoneCityParts.Baleen, Kelp = BoneCityParts.Kelp;

    public static readonly SquareStuff Stuff = new()
    {
        city = "bone", stall = "kelp stall", bench = "jawbone bench", lamp = "oil lamp", post = Rib, board = Vertebra, stone = Vertebra, pale = Rib, clay = CityLooks.ThrownClay, weave = BoneCityParts.Rye, rim = Baleen,
        dyes = new[] { CityLooks.Ochre, CityLooks.OldOchre, CityLooks.Linen, Kelp }, trades = new[] { "fish", "jars", "bundles", "cloth" }, kiosks = new[] { "jars", "fish", "rope" },
        fountain = Fountain, wallFountain = Spout, tree = (p, s) => Shade(p, s, 1.3f, 0.7f), treeBench = (p, s) => Shade(p, s, 2.1f, 1.18f), kiosk = Kiosk,
    };

    static void RibBow(KitRecipe r, Vector3 foot, Vector3 crown, Vector3 end, float thick) => new Grown(r).Tube(new[] { foot, Vector3.Lerp(foot, crown, 0.55f) + (foot - end) * 0.12f, crown, Vector3.Lerp(end, crown, 0.55f) + (end - foot) * 0.12f, end }, t => thick * (1f - 0.55f * Mathf.Abs(t * 2f - 1f)), 7, (_, _) => Rib);

    static void Fountain(SquarePiece p, int seed)
    {
        var r = p.recipe;
        var m = Middle(r);
        Boulders(r, m, 2.15f, 0.86f, 15, seed, k => k % 4 == 0 ? CityLooks.BoneMoss : k % 3 == 0 ? CityLooks.BoneGrey : Vertebra);
        Turned(r, m, 16, (_, _) => CityLooks.BoneGrey, (0.02f, 2f), (0.12f, 1.95f), (0.12f, 0.1f));
        new Grown(r).Sheet(12, 9, (i, j) =>
        {
            float a = Mathf.PI * 2f * i / 12f, t = j / 9f, z = Mathf.Lerp(-1.75f, 1.35f, t), wide = 0.16f + 0.78f * Mathf.Pow(t, 0.8f) * (t > 0.86f ? Mathf.Sqrt(Mathf.Max(0f, (1f - t) / 0.14f)) : 1f), high = wide * (0.62f + 0.35f * t);
            return m + new Vector3(Mathf.Cos(a) * wide, 0.62f + 0.5f * t + Mathf.Sin(a) * high * 0.75f, z);
        }, (i, j) => (i == 3 || i == 9) && j is 5 or 6 ? CityLooks.BoneHoney : Rib, true);
        foreach (int s in new[] { -1, 1 })
        {
            r.Add(SolidShape.Dome, CityLooks.Opening, m + new Vector3(0.7f * s, 1.02f, 0.62f), new Vector3(0.34f, 0.3f, 0.4f), Quaternion.Euler(0f, 0f, -90f * s));
            RibBow(r, m + new Vector3(1.9f * s, 0.2f, 1.5f), m + new Vector3(1.4f * s, 2.3f, 1.3f), m + new Vector3(0.1f * s, 2.75f, 1.15f), 0.11f);
        }
        p.Pool(m + Vector3.up * 0.42f, 3.8f, 3.8f, true);
        p.Fall(m + new Vector3(0f, 0.82f, -1.72f), m + new Vector3(0f, 0.42f, -1.95f + 0.2f), 0.24f);
        foreach (int s in new[] { -1, 1 }) p.Fall(m + new Vector3(0.95f * s, 1.05f, 0.35f), m + new Vector3(1.35f * s, 0.42f, 0.3f), 0.2f);
        SquareStuff.Basin(p, 2.5f, 0.6f);
    }

    static void Spout(SquarePiece p, int seed)
    {
        var r = p.recipe;
        float w = r.frontage;
        foreach (float x in new[] { 0.35f, w - 0.35f }) r.Add(SolidShape.Round, Vertebra, new Vector3(x, 0.16f, 0.45f), new Vector3(0.5f, 0.42f, 0.5f), Quaternion.identity);
        new Grown(r).Sheet(8, 6, (i, j) =>
        {
            float a = Mathf.PI * (i / 8f), x = Mathf.Lerp(0.02f, w - 0.02f, j / 6f), end = j is 0 or 6 ? 0.6f : 1f;
            return new Vector3(x, 0.62f - Mathf.Sin(a) * 0.3f * end, 0.42f + Mathf.Cos(a) * 0.34f * end);
        }, (_, j) => j % 3 == 0 ? CityLooks.BoneHoney : Rib);
        new Grown(r).Sheet(8, 6, (i, j) =>
        {
            float a = Mathf.PI * (i / 8f), x = Mathf.Lerp(0.02f, w - 0.02f, j / 6f), end = j is 0 or 6 ? 0.6f : 1f;
            return new Vector3(x, 0.6f - Mathf.Sin(a) * 0.24f * end, 0.42f + Mathf.Cos(a) * 0.29f * end);
        }, (_, _) => CityLooks.BoneGrey, false, true);
        new Grown(r).Tube(new[] { new Vector3(w * 0.5f, -0.2f, 1.3f), new Vector3(w * 0.5f, 1.1f, 1.38f), new Vector3(w * 0.5f, 1.72f, 1.05f), new Vector3(w * 0.5f, 1.5f, 0.55f) }, t => Mathf.Lerp(0.15f, 0.06f, t), 7, (_, _) => Rib);
        p.Pool(new Vector3(w * 0.5f, 0.52f, 0.42f), w - 0.45f, 0.46f).Fall(new Vector3(w * 0.5f, 1.46f, 0.53f), new Vector3(w * 0.5f, 0.52f, 0.42f), 0.08f);
        p.Solid(0f, 0f, 0.05f, w, 0.65f, 0.8f).Solid(w * 0.5f - 0.2f, 0f, 1.1f, w * 0.5f + 0.2f, 1.8f, 1.45f);
    }

    static void Shade(SquarePiece p, int seed, float reach, float seat)
    {
        var r = p.recipe;
        var m = Middle(r);
        int many = seat > 1f ? 7 : 5;
        Boulders(r, m, seat, 0.62f, many + 2, seed, k => k % 3 == 0 ? CityLooks.BoneHoney : Vertebra);
        r.Add(SolidShape.Round, Vertebra, m + Vector3.up * 0.2f, new Vector3(0.7f, 0.5f, 0.7f), Quaternion.identity);
        float tall = 3.1f + 0.4f * U(seed, 1);
        for (int k = 0; k < many; k++)
        {
            float a = Mathf.PI * 2f * k / many;
            Vector3 way = new(Mathf.Cos(a), 0f, Mathf.Sin(a)), next = new(Mathf.Cos(a + Mathf.PI * 2f / many), 0f, Mathf.Sin(a + Mathf.PI * 2f / many)), tip = m + way * reach + Vector3.up * (tall - 0.75f), tip2 = m + next * reach + Vector3.up * (tall - 0.75f), top = m + Vector3.up * tall;
            new Grown(r).Tube(new[] { m + way * 0.12f + Vector3.up * 0.3f, m + way * 0.2f + Vector3.up * tall * 0.65f, m + way * reach * 0.5f + Vector3.up * (tall - 0.05f), tip }, t => Mathf.Lerp(0.1f, 0.035f, t), 6, (_, _) => Rib);
            new Grown(r).Leaf(3, 3, (i, j) => Vector3.Lerp(top, Vector3.Lerp(tip, tip2, i / 3f), j / 3f) + Vector3.up * (0.12f - 0.35f * Mathf.Sin(Mathf.PI * i / 3f) * j / 3f - (j == 3 ? 0.25f * U(seed, 30 + k * 4 + i) : 0f)), k % 2 == 0 ? Kelp : CityLooks.WovenWeed);
        }
        SquareStuff.Shade(p, seat + 0.3f, 0.45f);
    }

    static void Kiosk(SquarePiece p, string trade, int seed)
    {
        var r = p.recipe;
        float w = r.frontage, d = r.depth;
        Stuff.Booth(p, trade, seed, 2.1f, (lo, hi, along) =>
        {
            int n = Mathf.Max(4, Mathf.RoundToInt((along ? hi.x - lo.x : hi.z - lo.z) / 0.17f));
            for (int k = 0; k < n; k++)
            {
                float a = (k + 0.5f) / n, up = hi.y - 0.12f * U(seed, 400 + k);
                var at = along ? new Vector3(Mathf.Lerp(lo.x, hi.x, a), 0f, (lo.z + hi.z) * 0.5f) : new Vector3((lo.x + hi.x) * 0.5f, 0f, Mathf.Lerp(lo.z, hi.z, a));
                r.Box(k % 5 == 2 ? CityLooks.BoneGrey : Baleen, at + (along ? new Vector3(-0.08f, lo.y, -0.03f) : new Vector3(-0.03f, lo.y, -0.08f)), at + (along ? new Vector3(0.08f, up, 0.03f) : new Vector3(0.03f, up, 0.08f)));
            }
        });
        foreach (float z in new[] { 0.1f, d * 0.55f, d + 0.05f }) RibBow(r, new Vector3(-0.1f, -0.1f, z), new Vector3(w * 0.5f, 3.1f, z), new Vector3(w + 0.1f, -0.1f, z), 0.12f);
        new Grown(r).Leaf(8, 5, (i, j) =>
        {
            float a = Mathf.PI * Mathf.Lerp(0.14f, 0.86f, i / 8f);
            return new Vector3(w * 0.5f - Mathf.Cos(a) * (w * 0.56f), 2.02f + 1.05f * Mathf.Sin(a) - (j is 0 or 5 ? 0.12f * U(seed, 60 + i) : 0f), Mathf.Lerp(-0.55f, d + 0.3f, j / 5f));
        }, Kelp, CityLooks.WovenWeed);
    }
}
