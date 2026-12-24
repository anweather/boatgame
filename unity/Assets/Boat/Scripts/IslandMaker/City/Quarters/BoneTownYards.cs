using System.Linq;
using UnityEngine;
using static BoneTownParts;

// What stands about the bone town's homes: hearths out of doors, yards, gardens and what is set before a house.
public static class BoneTownYards
{
    public static void Yards(BoneLaying l)
    {
        int n = 0;
        foreach (var h in BoneLanding.Houses.Where(h => h.lived && h.kit is BoneLandingKit.RibHouse or BoneLandingKit.KelpHut))
        {
            n++;
            Vector2 At(float a, float b) => h.at + h.Across * a - h.Front * (h.deep * 0.5f + b);
            string trade = h.trade;
            string own = trade switch { "whaler" => "ribs", "rib-setter" => "ribs", "rib carrier" => "heap", "fisher" or "net mender" or "crab catcher" => "nets", "comb cutter" or "baleen splitter" => "baleen", "kelp-cutter" or "kelp-layers" or "kelp raker" => "baskets", _ => n % 3 == 0 ? "pots" : n % 3 == 1 ? "baskets" : "few pots" };
            var p = At(1.1f, 1.7f);
            l.Loose(own, p.x, p.y, 50f * n, own is "ribs" ? 2f : 0.85f, (r, seed) => Small(r, seed, own), true, false, 7);
            var q = At(-1.4f, 2.2f);
            int kind = n % 4;
            l.Loose("a drying line", q.x, q.y, Heading(h.Across) - 90f, 1.4f, (r, seed) =>
            {
                foreach (float x in new[] { -1.4f, 1.4f }) BoneSkin.Rib(r, new[] { new Vector3(x, -0.2f, 0f), new Vector3(x * 1.08f, 1.1f, 0f), new Vector3(x * 0.96f, 2.1f, 0f) }, 0.08f, 0.045f, seed);
                BoneSkin.Rod(r, BoneSkin.Honey, new Vector3(-1.6f, 1.98f, 0f), new Vector3(1.6f, 2.02f, 0f), 0.04f);
                for (int i = 0; i < 7; i++)
                {
                    var at = new Vector3(-1.2f + 0.4f * i, 1.96f, 0f);
                    if (kind == 0) BoneSkin.Fish(r, at, 0.6f, 0f, seed + i);
                    else if (kind == 1 && i % 2 == 0)
                        foreach (bool back in new[] { false, true }) new Grown(r).Sheet(3, 3, (u, v) => at + new Vector3((u / 3f - 0.5f) * 0.7f, -0.36f * v, 0.05f * Mathf.Sin(u * 2f + v + i)), (_, _) => i == 2 ? BoneSkin.Ochre : i == 4 ? CityLooks.Woad : CityLooks.Linen, false, back);
                    else if (kind >= 2) BoneParts.Slab(r, i % 2 == 0 ? BoneParts.Kelp : BoneParts.OldKelp, at + Vector3.down * 0.45f, new Vector3(0.22f, 0.9f + 0.25f * U(seed, i, 9181), 0.03f), Quaternion.Euler(3f, 20f * i, 0f));
                }
            }, true, false, 7);
            for (int k = 0; k < 10; k++)
            {
                var g = At(-2f + 0.55f * (k % 5) * (h.wide / 5f), 3.4f + 0.7f * (k / 5));
                if (l.Free(g, 0.2f)) l.Put(n % 2 == 0 ? "sea kale" : "beach rye", g.x, g.y, 70f * k, (r, seed) => BoneThings.Plant(r, seed, n % 2 == 0), near: true);
            }
            var f = At(h.wide * 0.5f - 0.1f, 4.6f);
            Fence(l, At(-h.wide * 0.5f, 4.9f), f);
        }
    }

    public static readonly (float x, float z)[] YardFires = { (257.4f, 243.8f), (222f, 190.6f), (297.4f, 249.4f) };

    public static void Hearths(BoneLaying l)
    {
        foreach (var (x, z) in YardFires)
            l.Loose("a yard's fire", x, z, 0f, 0.8f, (r, seed) =>
            {
                for (int k = 0; k < 7; k++) BoneSkin.Drum(r, new Vector3(0.5f * Mathf.Cos(0.898f * k), -0.05f, 0.5f * Mathf.Sin(0.898f * k)), 0.32f, 0.28f, seed + k, k % 3 == 0 ? CityLooks.Soot : null);
                BoneHomeThings.Flame(r, new Vector3(0f, 0.05f, 0f), 0.5f, seed);
                BoneSkin.Drum(r, new Vector3(0f, 0.52f, 0f), 0.44f, 0.3f, seed + 20, CityLooks.Soot);
                foreach (float a in new[] { 0.4f, 2.5f, 4.6f }) BoneSkin.Rib(r, new[] { new Vector3(0.75f * Mathf.Cos(a), 0f, 0.75f * Mathf.Sin(a)), new Vector3(0.45f * Mathf.Cos(a), 0.8f, 0.45f * Mathf.Sin(a)), new Vector3(-0.06f * Mathf.Cos(a), 1.5f, -0.06f * Mathf.Sin(a)) }, 0.05f, 0.035f, seed);
                BoneSkin.Smoke(r, new Vector3(0f, 1.3f, 0f), 0.45f);
            });
    }

    public static void Gardens(BoneLaying l)
    {
        int n = 0;
        foreach (var g in BoneLanding.Gardens)
        {
            n++;
            bool kale = n % 3 == 0;
            var by = Quaternion.Euler(0f, g.turn, 0f);
            for (float b = -g.deep * 0.5f + 0.7f; b < g.deep * 0.5f - 0.3f; b += 1.1f)
            {
                float row = b;
                l.Put("a garden row", g.x, g.z, g.turn, (r, seed) =>
                {
                    BoneParts.Slab(r, BoneSkin.Turf, new Vector3(0f, 0.03f, row), new Vector3(g.wide - 1f, 0.24f, 0.5f), Quaternion.identity);
                    for (float a = -g.wide * 0.5f + 0.7f; a < g.wide * 0.5f - 0.5f; a += kale ? 0.7f : 0.45f)
                    {
                        float high = kale ? 0.4f : 0.7f + 0.3f * U(seed, (int)(a * 9f), 9191);
                        r.near.Add(new KitSolid(SolidShape.Pyramid, kale ? CityLooks.LeafDeep : BoneParts.Rye, r.parts.Count - 1, new Vector3(a, high * 0.5f + 0.1f, row), new Vector3(kale ? 0.5f : 0.14f, high, kale ? 0.4f : 0.12f), Quaternion.Euler(8f * KitNoise.Hash(seed, (int)(a * 7f), 9193), 60f * a, 0f), 6));
                    }
                });
            }
        }
    }

    public static void Fronts(BoneLaying l)
    {
        foreach (var h in BoneLanding.Houses.Where(h => h.kit is BoneLandingKit.RibHouse or BoneLandingKit.KelpHut))
        {
            int seed = h.Seed;
            foreach (float s in new[] { -1f, 1f })
            {
                float u = U(seed, (int)s + 2, 9201);
                if (h.form == "shop" && s * BoneHouses.Hand(seed) > 0f || h.form == "inn") continue;
                var p = h.at + h.Front * (h.deep * 0.5f - 0.1f) + h.Across * (s * (h.wide * 0.5f - 0.35f));
                if (Vector2.Distance(p, h.Door) < 1.05f || u > 0.72f) continue;
                string what = u < 0.3f ? "rye" : u < 0.5f ? "drum" : "few pots";
                if (BoneLandingWays.All.Any(w => w.Off(p, out _, out _) < w.half * 0.8f + 0.28f)) continue;
                l.Put("by the door", p.x, p.y, 200f * u, (r, k) =>
                {
                    if (what == "few pots") BoneParts.Pot(r, Vector3.zero, 0.4f, 0.5f, k, true);
                    else Small(r, k, what);
                }, near: true);
            }
        }
        var inn = BoneLanding.Houses.First(h => h.form == "inn");
        foreach (var (a, b) in new[] { (-2.6f, 2.4f), (2.7f, 2.6f) })
        {
            var p = inn.Door + inn.Across * a + inn.Front * b;
            l.Loose("the inn's bench", p.x, p.y, Heading(inn.Across), 0.8f, (r, seed) => BoneGreat.Bench(r, Vector3.zero, 90f, 2.2f, seed));
        }
    }
}
