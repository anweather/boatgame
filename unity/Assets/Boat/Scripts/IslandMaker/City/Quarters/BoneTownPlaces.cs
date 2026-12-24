using UnityEngine;
using static BoneTownParts;

// The bone town's common places: the market, the wells, the greens, the works' yards and the lamps.
public static class BoneTownPlaces
{
    public static void Market(BoneLaying l)
    {
        var c = BoneLandingWays.MarketPlace.at;
        void Great(float x, float z, float turn, float half, float high) => l.Put("the market's ribs", x, z, turn, (r, seed) =>
        {
            foreach (int s in new[] { -1, 1 })
            {
                BoneSkin.Rib(r, new[] { new Vector3(s * half, -0.6f, 0f), new Vector3(s * (half + 0.9f), high * 0.25f, 0f), new Vector3(s * (half + 0.4f), high * 0.52f, 0.1f * s), new Vector3(s * (half * 0.62f), high * 0.82f, 0.2f * s), new Vector3(-s * 0.4f, high, 0.3f * s), new Vector3(-s * 2f, high + 1.6f, 0.3f * s) }, 0.5f, 0.17f, seed + s, null, 0.12f, 8, 16);
                BoneSkin.Drum(r, new Vector3(s * half, -0.25f, 0f), 1.6f, 0.85f, seed + s, BoneSkin.Grey);
            }
            for (int i = 0; i < 3; i++) BoneSkin.Lamp(r, new Vector3((i - 1) * 3.4f, high * (0.93f - 0.1f * Mathf.Abs(i - 1)), 0f), high * 0.93f - 4.1f, seed + i, 1.5f, false, 0.55f);
        });
        float[] xs = { 260.4f, 268.6f, 277f };
        foreach (float x in xs)
        {
            foreach (int s in new[] { -1, 1 }) l.taken.Add((new Vector2(x, c.y + s * 8.7f), 0.9f));
            Great(x, c.y, 90f, 8.7f, 12.6f);
        }
        UnderTheSails(l, c, xs);
    }

    static void UnderTheSails(BoneLaying l, Vector2 c, float[] xs)
    {
        for (int i = 0; i < 2; i++)
        {
            float x = xs[i];
            foreach (int s in new[] { -1, 1 })
            {
                string look = (i + s) % 2 == 0 ? CityLooks.PaleHide : CityLooks.BoneHide, patch = i == 0 ? CityLooks.Ochre : CityLooks.DarkHide;
                l.Put("the market's sails", x, c.y, 0f, (r, seed) => BoneSkin.Sail(r, new Vector3(0.1f, 9.6f, s * 5.6f), new Vector3(8.2f, 9.3f, s * 5.8f), new Vector3(8.2f, 5.4f, s * 9.2f), new Vector3(0.1f, 5.7f, s * 9.2f), 0.7f, look, CityLooks.BoneHide, seed, patch, false));
            }
        }
        l.taken.Add((c + new Vector2(1f, 0f), 2f));
        MarketFire(l, c);
        for (int k = 0; k < 4; k++)
        {
            float a = 0.785f + 1.571f * k;
            var p = c + new Vector2(1f + 3.1f * Mathf.Cos(a), 3.1f * Mathf.Sin(a));
            l.Loose("jawbone bench", p.x, p.y, 90f - a * Mathf.Rad2Deg + 90f, 0.7f, (r, seed) => BoneGreat.Bench(r, Vector3.zero, 90f, 2.4f, seed), true, false, 5);
        }
        int n = 0;
        foreach (var (x, z, turn) in new[] { (263.4f, 185.6f, 0f), (268.4f, 185.8f, 0f), (273.6f, 185.6f, 0f), (279.4f, 186f, 0f), (268.4f, 200.4f, 180f), (279.2f, 199.8f, 180f), (284f, 189.4f, -90f), (258.6f, 199.6f, 130f) })
        {
            int kind = n++;
            l.Loose("kelp stall", x, z, turn, 1.3f, (r, seed) =>
            {
                BoneParts.Slab(r, BoneSkin.Ivory, new Vector3(0f, 0.84f, 0f), new Vector3(2.1f, 0.08f, 0.8f), Quaternion.Euler(-2f, 0f, 1f), KitPart.Plank);
                foreach (float s in new[] { -0.8f, 0.8f }) for (int k = 0; k < 2; k++) BoneSkin.Drum(r, new Vector3(s, -0.05f + 0.43f * k, 0f), 0.46f, 0.44f, seed + k);
                BoneHomeLaying.Goods(r, new Vector3(-0.2f, 0.89f, 0f), new[] { "fish", "teeth", "loaves", "cloth", "lamps", "combs", "ropes", "drums" }[kind], seed);
                foreach (int s in new[] { -1, 1 })
                {
                    BoneSkin.Rib(r, new[] { new Vector3(s * 1.2f, -0.1f, -0.75f), new Vector3(s * 1.28f, 1.2f, -0.72f), new Vector3(s * 1.15f, 2.3f, -0.6f) }, 0.08f, 0.05f, seed);
                    BoneSkin.Rib(r, new[] { new Vector3(s * 1.2f, -0.1f, 0.95f), new Vector3(s * 1.3f, 1.2f, 0.95f), new Vector3(s * 1.15f, 2.12f, 0.95f) }, 0.08f, 0.05f, seed + 1);
                }
                BoneSkin.Sail(r, new Vector3(-1.35f, 2.42f, -0.8f), new Vector3(1.35f, 2.42f, -0.8f), new Vector3(1.4f, 2.12f, 1.15f), new Vector3(-1.4f, 2.12f, 1.15f), 0.14f, Cloths[(kind * 2 + 5) % 6], CityLooks.DarkHide, seed, null);
                if (kind % 2 == 0) BoneSkin.Lamp(r, new Vector3(0.9f, 2.1f, 0.8f), 0.3f, seed, 1.2f, false, 0.5f);
                BoneParts.Basket(r, new Vector3(-0.85f, 0f, -0.65f), 0.5f, 0.36f, seed, kind == 0 ? BoneParts.SplitFish : null);
            }, false);
        }
        int mats = 0;
        foreach (var (x, z, turn, goods) in new[] { (262.6f, 190.4f, 24f, "cloth"), (265.4f, 197f, 170f, "combs"), (274.8f, 197.4f, 200f, "ropes"), (275.6f, 190.2f, -20f, "drums"), (263f, 194.6f, 96f, "loaves") })
        {
            int kind = mats++;
            l.Loose("a seller's mat", x, z, turn, 1.05f, (r, seed) =>
            {
                BoneParts.Slab(r, kind % 2 == 0 ? BoneParts.Rye : CityLooks.DarkHide, new Vector3(0f, 0.03f, 0f), new Vector3(2f, 0.04f, 1.25f), Quaternion.identity);
                BoneParts.Slab(r, kind % 2 == 0 ? BoneSkin.Ochre : CityLooks.PaleHide, new Vector3(0f, 0.04f, 0f), new Vector3(1.7f, 0.04f, 0.16f), Quaternion.identity);
                BoneHomeLaying.Goods(r, new Vector3(0f, 0.06f, 0.28f), goods, seed);
                BoneHomeLaying.Goods(r, new Vector3(0.05f, 0.06f, -0.3f), goods, seed + 9);
                BoneParts.Basket(r, new Vector3(-1.2f, 0f, -0.5f), 0.46f, 0.4f, seed, null);
                BoneSkin.Drum(r, new Vector3(1.25f, 0f, -0.45f), 0.44f, 0.4f, seed + 3);
            });
        }
        l.Loose("ambergris censer", 256.4f, 196.6f, 80f, 0.7f, BoneThings.Censer);
    }

    static void MarketFire(BoneLaying l, Vector2 c)
    {
        l.Put("the market's fire", c.x + 1f, c.y, 0f, (r, seed) =>
        {
            for (int k = 0; k < 10; k++) BoneSkin.Drum(r, new Vector3(1.05f * Mathf.Cos(0.628f * k), -0.05f, 1.05f * Mathf.Sin(0.628f * k)), 0.55f, 0.46f, seed + k, k % 3 == 0 ? CityLooks.Soot : null);
            BoneHomeThings.Flame(r, new Vector3(0f, 0.1f, 0f), 1f, seed);
            BoneSkin.Drum(r, new Vector3(0f, 0.95f, 0f), 0.95f, 0.6f, seed + 20, CityLooks.Soot);
            foreach (float a in new[] { 0.4f, 2.5f, 4.6f }) BoneSkin.Rib(r, new[] { new Vector3(1.3f * Mathf.Cos(a), 0f, 1.3f * Mathf.Sin(a)), new Vector3(0.8f * Mathf.Cos(a), 1.5f, 0.8f * Mathf.Sin(a)), new Vector3(-0.1f * Mathf.Cos(a), 2.7f, -0.1f * Mathf.Sin(a)) }, 0.09f, 0.05f, seed);
            BoneSkin.Smoke(r, new Vector3(0f, 2.6f, 0f), 0.9f);
        });
    }

    public static readonly Vector2[] Water = { new(219.6f, 169.4f), new(283f, 194.6f), new(171f, 236f), new(223.6f, 268.6f), new(230.6f, 211f), new(301.6f, 239.4f), new(312f, 186.6f), new(150f, 258f) };

    public static void Wells(BoneLaying l)
    {
        void Well(float x, float z, float size, bool great) => l.Loose("a well", x, z, 20f, great ? 1.7f : 1.15f, (r, seed) =>
        {
            float reach = 0.72f * size;
            for (int i = 0; i < 9; i++)
                for (int k = 0; k < 2; k++)
                {
                    float a = 2f * Mathf.PI * (i + 0.5f * k) / 9f;
                    BoneSkin.Drum(r, new Vector3(Mathf.Cos(a) * reach, -0.1f + 0.4f * k, Mathf.Sin(a) * reach), 0.56f * size, 0.43f, seed + i * 3 + k, k == 0 && i % 2 == 0 ? BoneSkin.Moss : null);
                }
            r.near.Add(new KitSolid(SolidShape.Smooth, CityLooks.Slate, r.parts.Count - 1, new Vector3(0f, 0.42f, 0f), new Vector3(reach * 1.8f, 0.04f, reach * 1.8f), Quaternion.identity, 20));
            for (int i = 0; i < 3; i++)
            {
                float a = 2.1f * i + 0.4f;
                BoneSkin.Rib(r, new[] { new Vector3(Mathf.Cos(a) * reach * 1.7f, -0.2f, Mathf.Sin(a) * reach * 1.7f), new Vector3(Mathf.Cos(a) * reach * 1.6f, 1.6f, Mathf.Sin(a) * reach * 1.6f), new Vector3(-Mathf.Cos(a) * 0.2f, 3.1f * size, -Mathf.Sin(a) * 0.2f) }, 0.12f, 0.05f, seed + i);
            }
            BoneParts.Cord(r, new Vector3(0f, 2.7f * size, 0f), new Vector3(0f, 1.2f, 0f), 0.03f);
            BoneParts.Basket(r, new Vector3(0f, 0.9f, 0f), 0.36f, 0.3f, seed);
            BoneParts.Slab(r, BoneSkin.Grey, new Vector3(reach + 0.75f * size, 0.18f, 0f), new Vector3(0.6f, 0.42f, 1.3f), Quaternion.identity, KitPart.Tub);
            BoneParts.Slab(r, CityLooks.Slate, new Vector3(reach + 0.75f * size, 0.38f, 0f), new Vector3(0.42f, 0.05f, 1.1f), Quaternion.identity, KitPart.Tub);
            if (great) BoneSkin.Lamp(r, new Vector3(0.2f, 3f * size, 0f), 0.6f, seed, 1.5f, false, 0.55f);
        }, false);
        for (int i = 0; i < Water.Length; i++) Well(Water[i].x, Water[i].y, i == 0 ? 1.25f : i % 2 == 1 ? 1f : 0.9f, i == 0);
        foreach (var (x, z, turn) in new[] { (225.4f, 167.4f, 40f), (215.4f, 171.4f, 100f), (223.4f, 175.9f, 5f) }) l.Loose("jawbone bench", x, z, turn, 0.75f, (r, seed) => BoneGreat.Bench(r, Vector3.zero, 0f, 2.2f, seed));
    }

    public static void Greens(BoneLaying l)
    {
        void Play(Vector2 green, params (string name, float x, float z, float turn, float reach)[] things)
        {
            foreach (var (name, x, z, turn, reach) in things)
            {
                var p = green + new Vector2(x, z);
                if (!l.Free(p, reach * 0.8f)) continue;
                var r = BonePlay.Make(name);
                r.nearOnly = true;
                l.taken.Add((p, reach));
                var by = Quaternion.Euler(0f, turn, 0f) * new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f);
                l.pieces.Add((r, new Vector3(p.x - by.x, l.High(p), p.y - by.z), turn));
            }
        }
        Play(BoneLandingWays.NewaGreen.at, ("sand ring", 3.4f, 4f, 0f, 1.7f), ("rib swing", -4.4f, 4.2f, 35f, 1.3f), ("vertebra stepping stones", 3.6f, -3.8f, -20f, 1.5f), ("jaw-bone climbing arch", -3.4f, -4f, 70f, 1.5f));
        Play(BoneLandingWays.Green.at, ("vertebra stepping stones", 2.4f, 2.8f, -20f, 1.4f), ("rib swing", -3f, 2.2f, 35f, 1.2f), ("jaw-bone climbing arch", -2.4f, -2.8f, 70f, 1.4f));
        var g = BoneLandingWays.NewaGreen.at;
        l.taken.Add((g + new Vector2(0.4f, 5.4f), 1.3f));
        l.Put("the slide", g.x - 0.4f, g.y + 4.6f, 20f, (r, seed) =>
        {
            foreach (int s in new[] { -1, 1 }) BoneSkin.Rib(r, new[] { new Vector3(s * 0.3f, 0.05f, -1.6f), new Vector3(s * 0.33f, 0.5f, -0.6f), new Vector3(s * 0.33f, 1.35f, 0.5f), new Vector3(s * 0.3f, 1.75f, 1.1f) }, 0.1f, 0.08f, seed + s, BoneSkin.Ivory);
            foreach (bool back in new[] { false, true }) new Grown(r).Sheet(1, 5, (i, j) => new Vector3((i - 0.5f) * 0.56f, 0.02f + 1.6f * Mathf.Pow(j / 5f, 1.4f), Mathf.Lerp(-1.6f, 1.0f, j / 5f)), (_, _) => BoneSkin.Honey, false, back);
            BoneSkin.Stair(r, new Vector3(0f, 0f, 2.6f), new Vector3(0f, 1.6f, 1.15f), 0.6f, false);
        }, near: true);
        foreach (var (x, z, turn) in new[] { (g.x + 6.4f, g.y + 1.2f, 0f), (g.x - 6.6f, g.y - 1.6f, 0f), (BoneLandingWays.Green.at.x + 5f, BoneLandingWays.Green.at.y, 0f) }) l.Loose("jawbone bench", x, z, turn, 0.75f, (r, seed) => BoneGreat.Bench(r, Vector3.zero, 90f, 2.4f, seed));
    }

    public static void Works(BoneLaying l)
    {
        foreach (var (what, x, z, turn, reach) in new (string, float, float, float, float)[]
        {
            ("ribs", 187.4f, 266.6f, 0f, 1.5f), ("ribs", 148f, 263.5f, 80f, 1.6f), ("ribs", 158.5f, 263f, 95f, 1.6f), ("ribs", 171.6f, 263.6f, 10f, 1.5f), ("heap", 162f, 259.4f, 0f, 1.1f), ("heap", 201.4f, 262f, 0f, 1.1f), ("heap", 128f, 272f, 0f, 1.1f),
            ("baleen", 134f, 262f, 170f, 1.3f), ("baleen", 131f, 267f, 120f, 1.3f), ("baleen", 146.4f, 267f, 160f, 1.3f), ("pots", 201f, 266.4f, 0f, 0.9f), ("pots", 160.4f, 275.6f, 0f, 0.9f), ("pots", 143f, 276.6f, 0f, 0.9f), ("pots", 194f, 268f, 0f, 0.8f),
            ("baskets", 175.6f, 274.8f, 60f, 0.8f), ("nets", 166f, 281f, 0f, 0.9f), ("nets", 178f, 278.6f, 0f, 0.9f), ("midden", 141f, 249f, 30f, 1.3f), ("midden", 176f, 247f, 70f, 1.3f), ("nets", 317f, 274f, 0f, 0.9f), ("baskets", 311f, 267f, 0f, 0.9f), ("bales", 288f, 201f, 40f, 0.9f),
        }) l.Loose(what, x, z, turn, what == "ribs" ? 2.6f : reach, (r, seed) => Small(r, seed, what));
        foreach (var (x, z, turn, length, fish) in new[] { (136f, 286f, 60f, 10.8f, false), (131f, 292f, 58f, 8.1f, false), (163f, 276.4f, 0f, 8.1f, true), (290f, 263.5f, 96f, 10.8f, false), (293f, 276f, 88f, 8.1f, false), (331f, 262f, 20f, 8.1f, false), (310f, 262.4f, 100f, 5.4f, true), (146f, 246f, 170f, 8.1f, false), (143f, 235f, 180f, 8.1f, true), (276f, 256f, 92f, 10.8f, true), (276f, 251f, 92f, 8.1f, false) })
        {
            var way = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
            bool clear = true;
            for (float s = 0f; s <= length; s += 0.9f) clear &= l.Free(new Vector2(x + way.x * s, z + way.z * s), 1.1f);
            if (!clear) continue;
            for (float s = 0f; s <= length; s += 1.2f) l.taken.Add((new Vector2(x + way.x * s, z + way.z * s), 1.1f));
            l.Put(fish ? "fish rack" : "kelp rack", x, z, turn, (r, seed) => BoneThings.Rack(r, seed, length, 2.7f, fish));
        }
        l.Loose("harpoon rack", 145.6f, 273.6f, 0f, 1f, BoneThings.HarpoonRack);
        l.Loose("harpoon rack", 243.4f, 272.4f, 80f, 1f, BoneThings.HarpoonRack);
        l.Loose("ambergris censer", 215.5f, 118.5f, 30f, 0.9f, BoneThings.Censer);
    }

    public static void Lamps(BoneLaying l)
    {
        void Post(Vector2 q, float turn, float high) => l.Put("rib hoop lamp", q.x, q.y, turn, (r, seed) =>
        {
            BoneSkin.Drum(r, new Vector3(0f, -0.15f, 0f), 0.46f, 0.42f, seed);
            BoneSkin.Rib(r, new[] { new Vector3(0f, 0.1f, 0f), new Vector3(-0.1f, high * 0.5f, 0f), new Vector3(0f, high * 0.86f, 0f), new Vector3(0.3f, high, 0f), new Vector3(0.62f, high - 0.08f, 0f) }, 0.095f, 0.035f, seed, null, 0f, 6, 8);
            BoneSkin.Lamp(r, new Vector3(0.55f, high - 0.04f, 0f), 0.42f, seed, 1.4f, false, 0.55f);
        });
        void Line(string name, float from, float every, float high)
        {
            var way = BoneLandingWays.Of(name);
            int side = 1;
            for (float s = from; s < way.Length - 1f; s += every, side = -side)
            {
                var p = way.At(s, out var along, out _);
                foreach (int k in new[] { 1, -1 })
                {
                    var across = Right(along) * (side * k);
                    bool set = false;
                    foreach (float more in new[] { 0f, 1f, -1f, 2f, -2f, 3f, -3f })
                    {
                        var q = way.At(Mathf.Clamp(s + more, 0.5f, way.Length - 0.5f), out _, out _) + across * (way.half + 0.32f);
                        if (!l.Free(q, 0.22f)) continue;
                        l.taken.Add((q, 0.3f));
                        Post(q, Heading(across) + 90f, high);
                        set = true;
                        break;
                    }
                    if (set) break;
                }
            }
        }
        Line(BoneLandingWays.Road, 8f, 21f, 2.9f);
        Line(BoneLandingWays.Strand, 6f, 18f, 2.9f);
        Line(BoneLandingWays.Brow, 3f, 7f, 2.8f);
        Line("the brow walk", 6f, 18f, 2.7f);
        Line(BoneLandingWays.Pos, 34f, 16f, 2.7f);
        Line(BoneLandingWays.Newa, 10f, 17f, 2.6f);
        Line(BoneLandingWays.Comb, 4f, 17f, 2.7f);
        Line(BoneLandingWays.Spine, 5f, 11f, 3.1f);
        Line("the green path", 14f, 16f, 2.6f);
        foreach (var (x, z) in new[] { (206f, 280.6f), (238f, 280.8f), (254f, 280.6f), (219f, 280.8f), (205f, 121.5f), (220.6f, 121f), (213f, 101f), (203f, 226f), (320f, 243f) })
            if (l.Free(new Vector2(x, z), 0.25f)) Post(new Vector2(x, z), 30f * x, 3f);
    }
}
