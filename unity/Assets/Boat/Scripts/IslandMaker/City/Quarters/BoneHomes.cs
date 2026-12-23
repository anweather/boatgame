using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Who lives in each of the bone town's homes and what their rooms hold: for every household its people, its work's things by the front window, what hangs on its wall, what stands at its back, its upper room, and its own hides and mats, no two alike; the pieces themselves (a hearth with its fire, rib-cradle beds under furs, a loom, nets, harpoons, tallies of the whales' count, a cradle, a child's bone whale), each made in a frame of its own (x along the wall, z out into the room) and set down inside.
public sealed class BoneHome
{
    public string name, work, wallHung, back, upper, sign, wall = CityLooks.PaleHide, floor = BoneParts.Shingle, mat = BoneSkin.Ochre, awning = BoneSkin.Hide;
    public int grown = 2, children, face = -1;
    public bool lamp, mark;

    public string Told => $"{work}, {wallHung}, {back}, {upper}, {grown} and {children}";
}

public static class BoneHomes
{
    const string Pale = CityLooks.PaleHide, Tan = CityLooks.Hide, Dark = CityLooks.DarkHide, Red = CityLooks.Ochre, OldRed = CityLooks.OldOchre, Rye = BoneParts.Rye;

    static BoneHome H(string name, int grown, int children, string work, string hung, string back, string upper, string wall, string mat, bool lamp = false, bool mark = false, int face = -1, string awning = null, string sign = null) =>
        new() { name = name, grown = grown, children = children, work = work, wallHung = hung, back = back, upper = upper, wall = wall, mat = mat, lamp = lamp, mark = mark, face = face, awning = awning ?? Tan, sign = sign ?? "", floor = grown + children > 3 ? BoneParts.OldRye : (grown + name.Length) % 3 == 0 ? CityLooks.Cob : CityLooks.EarthFloor };

    static readonly BoneHome[] all =
    {
        H("Peva's inn", 2, 1, "casks", "drum", "long table", "guests", Pale, Red, true, true, 1),
        H("the quay-keeper's", 1, 0, "scales", "tallies", "table", "ropes", Tan, Dark, true, false, 0),
        H("Lorrin the pilot's", 2, 1, "chart", "paddles", "table", "bed and window seat", Pale, Red, true, false, 3),
        H("the sail-mender's", 2, 2, "sail", "needles", "table", "beds and toys", Tan, Rye, false, false, 1),
        H("Kesh the rib-setter's", 2, 1, "ribs", "adzes", "chest", "bed and cradle", Dark, Red, false, true, 2),
        H("the two Halis'", 2, 0, "lamps", "lamps", "table", "two beds", Pale, Dark, true, false, 0),
        H("the chandler's", 2, 1, "ropes", "paddles", "casks", "bed and chest", Tan, Red, true, false, 3, Red, "carver"),
        H("Sidra the comb cutter's", 1, 1, "combs", "combs", "bed", "", Pale, Rye, false, false, 0),
        H("Borun's", 2, 3, "harpoons", "furs", "table", "beds and toys", Dark, Red, false, true, 2),
        H("the tally-scratcher's", 1, 0, "tallies", "chart", "chest", "bed and window seat", Pale, OldRed, true, false, 1),
        H("Arrin's", 2, 2, "nets", "fish", "beds", "", Tan, Dark, false, false, 3),
        H("Maru's", 2, 0, "harpoons", "paddles", "chest", "furs and bed", Dark, Rye, false, false, 0),
        H("Ilse the kelp dyer's", 2, 1, "dye pots", "cloths", "casks", "drying cloths", Pale, Red, true, false, 1, Red, "oil seller"),
        H("Tamsa's", 2, 2, "crab pots", "nets", "table", "beds and cradle", Tan, OldRed, false, false, 2),
        H("the hide-scraper's", 2, 1, "hides", "furs", "casks", "furs and bed", Dark, Tan, false, false, 3),
        H("the two Jorans'", 2, 0, "boat", "adzes", "table", "two beds", Tan, Rye, false, false, 0),
        H("Orrec the drum maker's", 2, 1, "drums", "drum", "chest", "bed and toys", Pale, Red, true, true, 1, Tan, "carver"),
        H("Neva the weaver's", 2, 1, "loom", "cloths", "chest", "bed and window seat", Pale, Dark, true, false, 1),
        H("old Ferro's", 1, 0, "chart", "harpoon", "bed", "", Dark, OldRed, false, false, 2),
        H("Goran the net mender's", 2, 1, "nets", "needles", "table", "bed and cradle", Tan, Red, false, false, 3),
        H("Wenna the salter's", 1, 2, "fish", "fish", "beds", "", Pale, Rye, false, false, 0),
        H("Pell's", 2, 1, "crab pots", "paddles", "chest", "bed and toys", Dark, Red, false, false, 1),
        H("the healer's", 2, 0, "herbs", "herbs", "table", "bed and chest", Pale, OldRed, true, true, 2),
        H("Dara the rope twister's", 2, 2, "ropes", "ropes", "casks", "beds and toys", Tan, Dark, false, false, 3),
        H("the scratch-carver's", 1, 0, "teeth", "teeth", "table", "bed and window seat", Pale, Red, true, false, 2),
        H("Osk's", 2, 3, "harpoons", "nets", "beds", "", Dark, Tan, false, false, 0),
        H("the midwife's", 2, 1, "cradle", "herbs", "chest", "bed and cradle", Pale, Red, true, false, 1),
        H("the lantern maker's", 2, 1, "lamps", "gut", "casks", "bed and chest", Tan, OldRed, true, false, 0, Pale, "oil seller"),
        H("the story-keeper's", 2, 0, "masks", "drum", "chest", "furs and bed", Dark, Red, true, true, 3),
        H("Tilde's", 1, 2, "loom", "furs", "beds", "", Tan, Rye, false, false, 1),
        H("Joss the diver's", 2, 0, "ropes", "teeth", "table", "two beds", Dark, OldRed, false, false, 2),
        H("the rye-baker's", 2, 2, "loaves", "herbs", "casks", "beds and toys", Pale, Tan, true, false, 3, Rye, "inn"),
        H("Hanno's", 2, 1, "nets", "harpoon", "chest", "bed and toys", Tan, Red, false, false, 0),
        H("the kelp raker's", 2, 1, "herbs", "paddles", "beds", "", Dark, Rye, false, false, 1),
        H("the bell woman's", 1, 1, "sail", "masks", "table", "bed and window seat", Pale, Dark, true, false, 2),
        H("the two Wrens'", 2, 0, "herbs", "cloths", "beds", "", Pale, Red, true, false, 1),
        H("Hald the eel catcher's", 2, 2, "crab pots", "fish", "casks", "beds and toys", Tan, OldRed, false, false, 3),
        H("Berrin the tooth-puller's", 1, 0, "scales", "teeth", "table", "bed and window seat", Dark, Pale, true, true, 2),
        H("Vir's fish shop", 2, 0, "fish", "adzes", "casks", "bed and chest", Tan, Dark, true, false, 0, Pale, "fishmonger"),
        H("Zehovak's bone shop", 2, 1, "teeth", "adzes", "chest", "bed and cradle", Pale, Red, true, false, 2, Red, "carver"),
        H("Ravath's oil shop", 2, 0, "casks", "lamps", "table", "two beds", Dark, OldRed, true, true, 1, Red, "oil seller"),
        H("Mago's baleen shop", 1, 1, "combs", "cloths", "casks", "bed and window seat", Pale, Red, true, false, 0, Tan, "baleen maker"),
        H("Ulo's hut", 1, 0, "sail", "", "bed", "", Dark, Rye),
        H("the kelp-layers' hut", 2, 1, "herbs", "", "beds", "", Tan, OldRed),
        H("Hami's hut", 2, 1, "dye pots", "", "beds", "", Dark, Tan),
        H("Tov's hut", 1, 0, "casks", "", "bed", "", Tan, Dark),
        H("the widow Ikva's hut", 1, 0, "nets", "", "bed", "", Pale, Red, true),
        H("Rusk's hut", 2, 2, "ribs", "", "beds", "", Dark, Rye),
        H("Oma's hut", 1, 3, "cradle", "", "beds", "", Tan, Red),
        H("Yarel's hut", 1, 0, "crab pots", "", "bed", "", Dark, OldRed),
        H("the lamp-master's", 2, 1, "lamps", "masks", "table", "bed and window seat", Pale, Red, true, true, 1),
        H("the count-keeper's", 2, 0, "tallies", "tallies", "chest", "bed and window seat", Pale, OldRed, true, true, 2),
        H("Teyo the ship's master's", 2, 2, "chart", "furs", "table", "beds and toys", Tan, Red, true, false, 3),
        H("the ambergris widow's", 1, 0, "scales", "teeth", "chest", "furs and bed", Pale, Red, true, true, 1),
        H("the listeners' house", 2, 0, "drums", "tallies", "table", "two beds", Dark, Red, true, true, 2),
        H("Sorek's splitting house", 2, 0, "combs", "gut", "table", "bed and chest", Dark, Rye, false, false, 0),
    };

    static readonly Dictionary<string, BoneHome> byName = all.ToDictionary(h => h.name);

    public static IEnumerable<BoneHome> All => all;

    public static BoneHome Of(string name) => byName.TryGetValue(name, out var h) ? h : throw new ArgumentException($"nobody has furnished {name}");

    static float U(int seed, int k, int salt) => BoneSkin.U(seed, k, salt);

    public static void Set(KitRecipe r, Vector3 at, float turn, Action<KitRecipe> make, bool within = true)
    {
        var p = BoneParts.Piece("piece", r.seed);
        p.Begin(KitPart.Panel, BoneSkin.Ivory);
        make(p);
        var by = Quaternion.Euler(0f, turn, 0f);
        int first = r.parts.Count;
        r.parts.AddRange(p.parts);
        r.partLooks.AddRange(p.partLooks);
        foreach (var s in p.near) (within ? r.within : r.near).Add(s.Moved(by, at, s.part + first));
        foreach (var g in p.glows) r.glows.Add(g.Moved(by, at, -1));
        foreach (var c in p.canopies) r.canopies.Add(new KitCanopy(at + by * c.at, c.reach));
        foreach (var (rises, strong, black) in p.smokes) r.smokes.Add((at + by * rises, strong, black));
        foreach (var skin in p.grown)
        {
            if (within && skin.shown == GrownShown.Plain) continue;
            var g = new Grown(r) { within = within, shown = within ? GrownShown.Whole : skin.shown }.Of(skin.look);
            int from = g.vertices.Count;
            foreach (var v in skin.vertices) g.vertices.Add(at + by * v);
            foreach (var n in skin.normals) g.normals.Add(by * n);
            foreach (int i in skin.triangles) g.triangles.Add(from + i);
        }
    }

    static void Mound(KitRecipe p, string look, Vector3 at, Vector3 size, int seed, float square = 0.5f) => new Grown(p).Sheet(12, 4, (i, j) =>
    {
        float a = 2f * Mathf.PI * i / 12f, c = Mathf.Cos(a), s = Mathf.Sin(a), u = Mathf.PI * 0.5f * j / 4f, k = Mathf.Cos(u) * (1f + 0.07f * KitNoise.Hash(seed, i, 8941));
        return at + new Vector3(Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), square) * size.x * 0.5f * k, Mathf.Pow(Mathf.Sin(u), 0.6f) * size.y * (1f + 0.12f * KitNoise.Hash(seed, i * 7 + j, 8943)), Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), square) * size.z * 0.5f * k);
    }, (_, _) => look, true);

    public static void Hearth(KitRecipe p, int seed, bool open)
    {
        BoneParts.Slab(p, BoneSkin.Grey, new Vector3(0f, 0.09f, 0.1f), new Vector3(1f, 0.18f, 0.95f), Quaternion.identity);
        for (int i = 0; i < (open ? 9 : 5); i++)
        {
            float a = (open ? 0.698f * i : 0.3f + 0.6f * i) + 0.1f;
            BoneSkin.Drum(p, new Vector3(Mathf.Cos(a) * 0.46f, 0.02f, 0.1f + Mathf.Sin(a) * 0.46f), 0.27f, 0.3f, seed + i, i % 3 == 0 ? CityLooks.Soot : null);
        }
        if (!open)
        {
            foreach (float s in new[] { -0.4f, 0.4f }) BoneSkin.Drum(p, new Vector3(s, 0.18f, -0.2f), 0.34f, 0.62f, seed + 20 + (int)(s * 5f), BoneSkin.Grey);
            BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.86f, -0.08f), new Vector3(1.12f, 0.1f, 0.62f), Quaternion.identity);
        }
        Flame(p, new Vector3(0f, 0.2f, 0.14f), 0.42f, seed);
        BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(-0.5f, 0.75f, 0.2f), new Vector3(0.5f, 0.78f, 0.2f), 0.035f);
        BoneSkin.Drum(p, new Vector3(0.1f, 0.5f, 0.2f), 0.36f, 0.24f, seed + 31, CityLooks.Soot);
    }

    public static void Flame(KitRecipe p, Vector3 at, float wide, int seed)
    {
        for (int i = 0; i < 5; i++) BoneSkin.Tongue(new Grown(p), at + new Vector3(wide * 0.26f * Mathf.Cos(i * 1.7f), 0f, wide * 0.26f * Mathf.Sin(i * 1.7f)) * (i == 0 ? 0f : 1f), wide * (i == 0 ? 0.62f : 0.42f), wide * (i == 0 ? 1.35f : 0.6f + 0.5f * U(seed, i, 8945)), seed + i, i is 0 or 3 ? CityLooks.OilFlame : CityLooks.Ember);
        for (int i = 0; i < 3; i++) BoneSkin.Rod(p, CityLooks.Soot, at + new Vector3(Mathf.Cos(i * 2.1f) * wide * 0.6f, 0.03f, Mathf.Sin(i * 2.1f) * wide * 0.6f), at + new Vector3(-Mathf.Cos(i * 2.1f) * wide * 0.2f, wide * 0.2f, -Mathf.Sin(i * 2.1f) * wide * 0.2f), 0.09f * wide);
        p.Glow(SolidShape.Cone, CityLooks.HomeFlameHigh, at + new Vector3(0f, wide * 0.9f, 0.1f), Vector3.one * (wide * 2f), Quaternion.identity);
    }

    static void Bed(KitRecipe p, int seed, string fur, string cloth, float long_ = 1.95f, float wide = 0.95f)
    {
        foreach (float z in new[] { 0.18f, long_ - 0.18f })
        {
            BoneSkin.Rib(p, new[] { new Vector3(-wide * 0.55f, 0.5f, z), new Vector3(-wide * 0.4f, 0.2f, z), new Vector3(0f, 0.1f, z), new Vector3(wide * 0.4f, 0.2f, z), new Vector3(wide * 0.55f, 0.5f, z) }, 0.06f, 0.05f, seed, BoneSkin.Honey, 0f, 5, 7, false, false);
            BoneSkin.Drum(p, new Vector3(0f, 0f, z), 0.3f, 0.13f, seed + 2);
        }
        BoneParts.Slab(p, Rye, new Vector3(0f, 0.27f, long_ * 0.5f), new Vector3(wide * 0.86f, 0.12f, long_), Quaternion.identity);
        Mound(p, fur, new Vector3(0f, 0.3f, long_ * 0.56f), new Vector3(wide * 0.98f, 0.2f, long_ * 0.8f), seed, 0.35f);
        Mound(p, cloth, new Vector3(0f, 0.36f, long_ * 0.72f), new Vector3(wide * 1.02f, 0.18f, long_ * 0.42f), seed + 1, 0.3f);
        Mound(p, CityLooks.Linen, new Vector3(0f, 0.33f, 0.2f), new Vector3(wide * 0.62f, 0.16f, 0.32f), seed + 2, 0.5f);
    }

    static void Table(KitRecipe p, int seed, int seats)
    {
        BoneSkin.Rib(p, new[] { new Vector3(-0.5f, 0f, -0.2f), new Vector3(-0.2f, 0.42f, 0f), new Vector3(0.45f, 0.68f, 0.2f) }, 0.055f, 0.045f, seed, BoneSkin.Honey, 0f, 5, 4, false, false);
        BoneSkin.Rib(p, new[] { new Vector3(0.5f, 0f, -0.2f), new Vector3(0.2f, 0.42f, 0f), new Vector3(-0.45f, 0.68f, 0.2f) }, 0.055f, 0.045f, seed, BoneSkin.Ivory, 0f, 5, 4, false, false);
        new Grown(p).Sheet(9, 2, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / 9f, w = (j == 2 ? 0f : 1f) * (0.62f + 0.16f * Mathf.Cos(a) + 0.05f * KitNoise.Hash(seed, i, 8947));
            return new Vector3(Mathf.Cos(a) * w * 1.05f, j == 0 ? 0.68f : 0.74f, Mathf.Sin(a) * w * 0.72f);
        }, (_, _) => BoneSkin.Ivory, true);
        BoneParts.Slab(p, BoneSkin.Honey, new Vector3(-0.2f, 0.755f, 0.05f), new Vector3(0.3f, 0.03f, 0.22f), Quaternion.Euler(0f, 20f, 0f));
        BoneSkin.Drum(p, new Vector3(0.28f, 0.74f, -0.05f), 0.2f, 0.14f, seed + 3, CityLooks.Soot);
        BoneSkin.Drum(p, new Vector3(0.02f, 0.74f, 0.26f), 0.14f, 0.1f, seed + 4);
        for (int i = 0; i < seats; i++)
        {
            float a = i * 2.3f + 0.5f;
            Stool(p, new Vector3(Mathf.Cos(a) * 1.02f, 0f, Mathf.Sin(a) * 0.86f), seed + i);
        }
    }

    static void Stool(KitRecipe p, Vector3 at, int seed, string fur = null)
    {
        BoneSkin.Drum(p, at, 0.42f, 0.4f, seed);
        if (fur != null) Mound(p, fur, at + Vector3.up * 0.39f, new Vector3(0.46f, 0.08f, 0.46f), seed, 0.8f);
    }

    static void Chest(KitRecipe p, int seed, string cloth)
    {
        BoneParts.Slab(p, BoneParts.Baleen, new Vector3(0f, 0.3f, 0.32f), new Vector3(1f, 0.46f, 0.55f), Quaternion.identity);
        BoneParts.Slab(p, BoneParts.OldBaleen, new Vector3(0f, 0.56f, 0.32f), new Vector3(1.06f, 0.06f, 0.6f), Quaternion.identity);
        foreach (float x in new[] { -0.42f, 0.42f }) BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(x, 0.04f, 0.62f), new Vector3(x, 0.6f, 0.62f), 0.035f);
        Mound(p, cloth, new Vector3(-0.15f, 0.59f, 0.32f), new Vector3(0.56f, 0.15f, 0.42f), seed, 0.4f);
        BoneSkin.Drum(p, new Vector3(0.34f, 0.59f, 0.3f), 0.2f, 0.2f, seed + 1);
    }

    static void Hanging(KitRecipe p, Vector3 a, Vector3 b, int n, Action<Vector3, int> each)
    {
        BoneSkin.Rod(p, BoneSkin.Honey, a, b, 0.03f);
        for (int i = 0; i < n; i++) each(Vector3.Lerp(a, b, (i + 0.5f) / n), i);
    }

    static void Netted(KitRecipe p, Vector3 a, Vector3 b, float drop, int seed)
    {
        int n = 7;
        var d = (b - a) / n;
        for (int i = 0; i <= n; i++)
            foreach (int s in new[] { -1, 1 })
            {
                int to = i + s * 3;
                Vector3 p0 = a + d * i, p1 = a + d * Mathf.Clamp(to, 0, n) + Vector3.down * drop * Mathf.Min(1f, Mathf.Abs(Mathf.Clamp(to, 0, n) - i) / 3f);
                if ((p1 - p0).magnitude > 0.1f) BoneParts.Cord(p, p0, p1, 0.02f);
            }
        for (int k = 1; k < 4; k++) BoneParts.Cord(p, a + Vector3.down * (drop * k / 4f), b + Vector3.down * (drop * k / 4f + 0.05f * U(seed, k, 8949)), 0.018f);
        for (int i = 0; i < 5; i++) BoneSkin.Drum(p, Vector3.Lerp(a, b, (i + 0.5f) / 5f) + Vector3.down * drop, 0.13f, 0.09f, seed + i);
    }

    public static void Work(KitRecipe p, string what, int seed)
    {
        switch (what)
        {
            case "nets":
                Mound(p, CityLooks.Net, new Vector3(0f, 0f, 0.4f), new Vector3(1.1f, 0.42f, 0.7f), seed, 0.8f);
                for (int i = 0; i < 10; i++) BoneParts.Cord(p, new Vector3(0.5f * Mathf.Cos(i * 1.9f), 0.12f, 0.4f + 0.3f * Mathf.Sin(i * 1.9f)), new Vector3(0.4f * Mathf.Cos(i * 1.9f + 2.2f), 0.36f, 0.4f + 0.24f * Mathf.Sin(i * 1.9f + 2.2f)), 0.025f);
                Stool(p, new Vector3(0.75f, 0f, 0.5f), seed);
                break;
            case "harpoons":
                for (int i = 0; i < 5; i++)
                {
                    BoneSkin.Rod(p, CityLooks.OldLog, new Vector3(-0.5f + 0.22f * i, 0f, 0.42f), new Vector3(-0.46f + 0.22f * i, 1.72f + 0.06f * (i % 2), 0.12f), 0.024f);
                    p.near.Add(new KitSolid(SolidShape.Pyramid, BoneSkin.Ivory, p.parts.Count - 1, new Vector3(-0.46f + 0.22f * i, 1.84f + 0.06f * (i % 2), 0.1f), new Vector3(0.09f, 0.26f, 0.03f), Quaternion.identity, 6));
                }
                BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(-0.62f, 1.2f, 0.18f), new Vector3(0.6f, 1.22f, 0.18f), 0.04f);
                break;
            case "loom":
                foreach (float x in new[] { -0.62f, 0.62f }) BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(x, 0f, 0.42f), new Vector3(x * 0.94f, 1.75f, 0.14f), 0.05f);
                BoneSkin.Rod(p, BoneSkin.Honey, new Vector3(-0.7f, 1.66f, 0.15f), new Vector3(0.7f, 1.66f, 0.15f), 0.05f);
                for (int i = 0; i < 15; i++) BoneParts.Slab(p, CityLooks.Linen, new Vector3(-0.49f + 0.07f * i, 1.05f, 0.26f), new Vector3(0.012f, 1.2f, 0.01f), Quaternion.Euler(-9f, 0f, 0f));
                string[] bands = { Red, Pale, CityLooks.Woad, Pale, Red, Dark };
                for (int i = 0; i < 6; i++) BoneParts.Slab(p, bands[i], new Vector3(0f, 1.57f - 0.12f * i, 0.17f + 0.019f * i), new Vector3(1.05f, 0.125f, 0.02f), Quaternion.Euler(-9f, 0f, 0f));
                for (int i = 0; i < 8; i++) BoneSkin.Drum(p, new Vector3(-0.46f + 0.13f * i, 0.34f, 0.38f), 0.1f, 0.09f, seed + i);
                Stool(p, new Vector3(0f, 0f, 0.92f), seed, Tan);
                break;
            case "ribs":
                for (int i = 0; i < 5; i++) BoneSkin.Rib(p, new[] { new Vector3(-0.6f + 0.2f * i, 0f, 0.5f), new Vector3(-0.56f + 0.2f * i, 0.9f, 0.18f), new Vector3(-0.5f + 0.2f * i, 1.7f, 0.2f) }, 0.07f, 0.035f, seed + i, null, 0f, 6, 5, false, false);
                BoneSkin.Rod(p, BoneSkin.Grey, new Vector3(0.45f, 0.1f, 0.25f), new Vector3(0.85f, 0.14f, 1.1f), 0.09f);
                break;
            case "lamps":
                BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.72f, 0.28f), new Vector3(1.3f, 0.06f, 0.5f), Quaternion.identity);
                foreach (float x in new[] { -0.5f, 0.5f }) BoneSkin.Drum(p, new Vector3(x, 0f, 0.28f), 0.36f, 0.7f, seed);
                for (int i = 0; i < 4; i++) BoneSkin.Lamp(p, new Vector3(-0.48f + 0.32f * i, 0.89f, 0.26f + 0.06f * (i % 2)), 0f, seed + i, 0.8f, false, i == 1 ? 0.5f : 0.12f);
                break;
            case "combs":
                BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.72f, 0.34f), new Vector3(1.3f, 0.07f, 0.55f), Quaternion.identity);
                foreach (float x in new[] { -0.5f, 0.5f }) BoneSkin.Drum(p, new Vector3(x, 0f, 0.34f), 0.36f, 0.7f, seed);
                for (int i = 0; i < 6; i++) BoneParts.Slab(p, i % 2 == 0 ? BoneParts.Baleen : BoneSkin.Ivory, new Vector3(-0.5f + 0.2f * i, 0.78f, 0.34f), new Vector3(0.13f, 0.03f, 0.3f), Quaternion.Euler(0f, 30f * KitNoise.Hash(seed, i, 8951), 0f));
                for (int i = 0; i < 6; i++) BoneParts.Slab(p, BoneParts.Baleen, new Vector3(-0.62f + 0.05f * i, 0.85f, 0.05f), new Vector3(0.025f, 1.7f + 0.1f * (i % 3), 0.2f), Quaternion.Euler(0f, 0f, -4f - 2f * i));
                Stool(p, new Vector3(0.15f, 0f, 0.92f), seed);
                break;
            case "tallies":
                for (int i = 0; i < 5; i++)
                {
                    BoneParts.Slab(p, BoneSkin.Ivory, new Vector3(-0.56f + 0.28f * i, 0.85f, 0.12f + 0.02f * i), new Vector3(0.22f, 1.7f - 0.12f * (i % 2), 0.05f), Quaternion.Euler(-5f, 0f, 2f * KitNoise.Hash(seed, i, 8953)));
                    for (int k = 0; k < 12; k++) BoneParts.Slab(p, k % 5 == 4 ? Red : CityLooks.Soot, new Vector3(-0.56f + 0.28f * i, 0.35f + 0.09f * k, 0.12f + 0.03f - 0.0f + 0.02f * i + 0.008f - (0.85f - 0.35f - 0.09f * k) * -0.087f), new Vector3(k % 5 == 4 ? 0.17f : 0.1f, 0.014f, 0.012f), Quaternion.identity);
                }
                Stool(p, new Vector3(0.1f, 0f, 0.8f), seed, Red);
                break;
            case "chart":
                BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.7f, 0.42f), new Vector3(1.35f, 0.06f, 0.72f), Quaternion.Euler(8f, 0f, 0f));
                foreach (float x in new[] { -0.5f, 0.5f }) BoneSkin.Drum(p, new Vector3(x, 0f, 0.42f), 0.38f, 0.66f, seed);
                BoneParts.Slab(p, Pale, new Vector3(0f, 0.745f, 0.42f), new Vector3(1.15f, 0.015f, 0.6f), Quaternion.Euler(8f, 3f, 0f));
                for (int i = 0; i < 6; i++) BoneParts.Slab(p, i == 2 ? Red : Dark, new Vector3(-0.42f + 0.17f * i, 0.765f - 0.02f * KitNoise.Hash(seed, i, 8955), 0.42f + 0.16f * KitNoise.Hash(seed, i, 8957)), new Vector3(0.12f, 0.012f, 0.05f), Quaternion.Euler(8f, 50f * i, 0f));
                Stool(p, new Vector3(0f, 0f, 1.0f), seed, Tan);
                break;
            case "sail":
                Mound(p, Pale, new Vector3(0f, 0f, 0.45f), new Vector3(1.35f, 0.5f, 0.85f), seed, 0.6f);
                Mound(p, Red, new Vector3(-0.3f, 0.3f, 0.5f), new Vector3(0.6f, 0.26f, 0.5f), seed + 1, 0.6f);
                Stool(p, new Vector3(0.7f, 0f, 0.8f), seed);
                break;
            case "ropes":
                for (int i = 0; i < 5; i++) Coil(p, new Vector3(-0.4f + 0.42f * (i % 3), 0.02f + 0.16f * (i / 3), 0.35f + 0.1f * (i % 2)), 0.25f, seed + i);
                for (int i = 0; i < 4; i++) BoneParts.Cord(p, new Vector3(-0.45f + 0.2f * i, 1.7f, 0.12f), new Vector3(-0.4f + 0.2f * i, 0.75f, 0.14f), 0.05f);
                BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(-0.6f, 1.7f, 0.12f), new Vector3(0.55f, 1.7f, 0.12f), 0.035f);
                break;
            case "casks":
                for (int i = 0; i < 5; i++) BoneSkin.Drum(p, new Vector3(-0.45f + 0.46f * (i % 3), i < 3 ? 0f : 0.52f, 0.32f + 0.05f * i), 0.46f, 0.52f, seed + i, i == 3 ? BoneSkin.Honey : null, false, 1.08f);
                break;
            case "dye pots":
                string[] dyes = { Red, CityLooks.Woad, OldRed, CityLooks.LeafDeep };
                for (int i = 0; i < 4; i++)
                {
                    var at = new Vector3(-0.5f + 0.36f * i, 0f, 0.3f + 0.2f * (i % 2));
                    BoneSkin.Drum(p, at, 0.38f, 0.42f + 0.1f * (i % 2), seed + i, null, false, 1.05f);
                    p.near.Add(new KitSolid(SolidShape.Smooth, dyes[i], p.parts.Count - 1, at + Vector3.up * (0.43f + 0.1f * (i % 2)), new Vector3(0.28f, 0.02f, 0.28f), Quaternion.identity, 20));
                }
                break;
            case "crab pots":
                for (int i = 0; i < 3; i++) Creel(p, new Vector3(-0.35f + 0.62f * (i % 2) + 0.2f * (i / 2), 0.42f * (i / 2), 0.4f), seed + i);
                break;
            case "hides":
                foreach (float x in new[] { -0.6f, 0.6f }) BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(x, 0f, 0.35f), new Vector3(x, 1.7f, 0.15f), 0.045f);
                foreach (float y in new[] { 0.35f, 1.6f }) BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(-0.68f, y, 0.34f - 0.12f * y), new Vector3(0.68f, y, 0.34f - 0.12f * y), 0.035f);
                new Grown(p).Sheet(8, 4, (i, j) => new Vector3((i / 4f - 1f) * (0.44f + 0.05f * Mathf.Cos(j * 3f)), 0.48f + 0.26f * j, 0.29f - 0.032f * j), (_, _) => Tan, false, true);
                Mound(p, Dark, new Vector3(0.3f, 0f, 0.8f), new Vector3(0.6f, 0.2f, 0.45f), seed);
                break;
            case "boat":
                BoneSkin.Rib(p, new[] { new Vector3(-0.8f, 0.72f, 0.4f), new Vector3(-0.4f, 0.4f, 0.4f), new Vector3(0.4f, 0.4f, 0.4f), new Vector3(0.8f, 0.76f, 0.4f) }, 0.05f, 0.04f, seed, BoneSkin.Honey, 0f, 5, 8, false, false);
                for (int i = 0; i < 6; i++) BoneSkin.Rib(p, new[] { new Vector3(-0.5f + 0.2f * i, 0.78f, 0.16f), new Vector3(-0.5f + 0.2f * i, 0.42f, 0.4f), new Vector3(-0.5f + 0.2f * i, 0.78f, 0.64f) }, 0.03f, 0.03f, seed + i, null, 0f, 4, 5, false, false);
                foreach (float x in new[] { -0.45f, 0.45f }) BoneSkin.Drum(p, new Vector3(x, 0f, 0.4f), 0.34f, 0.36f, seed);
                break;
            case "drums":
                for (int i = 0; i < 3; i++) DrumOf(p, new Vector3(-0.45f + 0.48f * i, 0f, 0.36f + 0.12f * (i % 2)), 0.44f + 0.06f * (i % 2), 0.4f + 0.12f * i, seed + i);
                break;
            case "herbs":
                Hanging(p, new Vector3(-0.65f, 1.75f, 0.2f), new Vector3(0.65f, 1.78f, 0.2f), 7, (at, i) => Bunch(p, at, seed + i));
                BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.7f, 0.3f), new Vector3(1.2f, 0.06f, 0.48f), Quaternion.identity);
                foreach (float x in new[] { -0.45f, 0.45f }) BoneSkin.Drum(p, new Vector3(x, 0f, 0.3f), 0.34f, 0.68f, seed);
                for (int i = 0; i < 5; i++) BoneSkin.Drum(p, new Vector3(-0.45f + 0.22f * i, 0.73f, 0.3f), 0.15f, 0.12f + 0.08f * U(seed, i, 8959), seed + i, i % 2 == 0 ? BoneSkin.Honey : CityLooks.Soot);
                break;
            case "teeth":
                BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.72f, 0.36f), new Vector3(1.25f, 0.07f, 0.6f), Quaternion.identity);
                foreach (float x in new[] { -0.45f, 0.45f }) BoneSkin.Drum(p, new Vector3(x, 0f, 0.36f), 0.36f, 0.7f, seed);
                for (int i = 0; i < 5; i++) BoneSkin.Rib(p, new[] { new Vector3(-0.45f + 0.2f * i, 0.77f, 0.24f), new Vector3(-0.44f + 0.2f * i, 0.88f, 0.34f), new Vector3(-0.4f + 0.2f * i, 1.06f, 0.33f) }, 0.05f, 0.01f, seed + i, i == 2 ? Red : BoneSkin.Ivory, 0f, 5, 4, false, false);
                BoneSkin.Lamp(p, new Vector3(0.5f, 0.88f, 0.4f), 0f, seed, 0.8f, false, 0.3f);
                Stool(p, new Vector3(-0.1f, 0f, 0.95f), seed, Dark);
                break;
            case "cradle":
                foreach (float x in new[] { -0.3f, 0.3f }) BoneSkin.Rib(p, new[] { new Vector3(x, 0.55f, 0.16f), new Vector3(x, 0.08f, 0.24f), new Vector3(x, 0.02f, 0.42f), new Vector3(x, 0.08f, 0.6f), new Vector3(x, 0.55f, 0.68f) }, 0.045f, 0.04f, seed, BoneSkin.Honey, 0f, 5, 8, false, false);
                Mound(p, BoneParts.Rye, new Vector3(0f, 0.12f, 0.42f), new Vector3(0.8f, 0.22f, 0.44f), seed, 0.5f);
                Mound(p, Red, new Vector3(0.12f, 0.26f, 0.42f), new Vector3(0.5f, 0.16f, 0.4f), seed + 1, 0.5f);
                Hanging(p, new Vector3(-0.4f, 1.45f, 0.42f), new Vector3(0.4f, 1.45f, 0.42f), 4, (at, i) => { BoneParts.Cord(p, at, at - Vector3.up * (0.2f + 0.08f * (i % 2)), 0.01f); Whale(p, at - Vector3.up * (0.26f + 0.08f * (i % 2)), 0.16f, 40f * i); });
                foreach (float x in new[] { -0.4f, 0.4f }) BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(x, 0f, 0.12f), new Vector3(x, 1.46f, 0.42f), 0.03f);
                Stool(p, new Vector3(0.85f, 0f, 0.6f), seed, Tan);
                break;
            case "masks":
                for (int i = 0; i < 4; i++) Mask(p, new Vector3(-0.5f + 0.34f * i, 1.3f + 0.22f * (i % 2), 0.12f), seed + i);
                DrumOf(p, new Vector3(0f, 0f, 0.45f), 0.6f, 0.5f, seed);
                break;
            case "loaves":
                BoneParts.Slab(p, BoneSkin.Grey, new Vector3(-0.25f, 0.4f, 0.4f), new Vector3(0.9f, 0.8f, 0.75f), Quaternion.identity);
                Mound(p, BoneSkin.Grey, new Vector3(-0.25f, 0.78f, 0.4f), new Vector3(0.95f, 0.5f, 0.8f), seed, 0.8f);
                Flame(p, new Vector3(-0.25f, 0.5f, 0.74f), 0.22f, seed);
                for (int i = 0; i < 6; i++) Mound(p, CityLooks.OchreBoard, new Vector3(0.48f + 0.2f * (i % 2), 0.62f + 0.12f * (i / 4), 0.2f + 0.2f * (i % 4)), new Vector3(0.2f, 0.12f, 0.17f), seed + i, 0.8f);
                BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0.55f, 0.58f, 0.45f), new Vector3(0.55f, 0.06f, 0.95f), Quaternion.identity);
                BoneSkin.Drum(p, new Vector3(0.55f, 0f, 0.45f), 0.4f, 0.56f, seed);
                break;
            case "scales":
                BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.72f, 0.34f), new Vector3(1.2f, 0.07f, 0.56f), Quaternion.identity);
                foreach (float x in new[] { -0.45f, 0.45f }) BoneSkin.Drum(p, new Vector3(x, 0f, 0.34f), 0.36f, 0.7f, seed);
                BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(0f, 0.75f, 0.34f), new Vector3(0f, 1.35f, 0.34f), 0.03f);
                BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(-0.36f, 1.36f, 0.34f), new Vector3(0.36f, 1.28f, 0.34f), 0.022f);
                foreach (float s in new[] { -1f, 1f })
                {
                    BoneParts.Cord(p, new Vector3(s * 0.35f, 1.32f - 0.04f * s, 0.34f), new Vector3(s * 0.35f, 0.98f - 0.04f * s, 0.34f), 0.012f);
                    BoneSkin.Drum(p, new Vector3(s * 0.35f, 0.94f - 0.04f * s, 0.34f), 0.24f, 0.05f, seed);
                }
                break;
            case "fish":
                foreach (float z in new[] { 0.2f, 0.55f }) Hanging(p, new Vector3(-0.62f, 1.7f, z), new Vector3(0.62f, 1.72f, z), 5, (at, i) => BoneSkin.Fish(p, at, 0.5f + 0.12f * U(seed, i, 8961), 0f, seed + i));
                BoneSkin.Drum(p, new Vector3(-0.3f, 0f, 0.4f), 0.52f, 0.56f, seed, null, false, 1.06f);
                BoneSkin.Drum(p, new Vector3(0.32f, 0f, 0.35f), 0.44f, 0.4f, seed + 1, null, false, 1.06f);
                break;
            default: throw new ArgumentException($"the bone homes know no {what}");
        }
    }

    static void Coil(KitRecipe p, Vector3 at, float reach, int seed) => new Grown(p).Sheet(10, 4, (i, j) =>
    {
        float a = 2f * Mathf.PI * i / 10f, b = 2f * Mathf.PI * j / 4f, k = reach * (0.72f + 0.28f * Mathf.Cos(b));
        return at + new Vector3(Mathf.Cos(a) * k, 0.08f + 0.08f * Mathf.Sin(b), Mathf.Sin(a) * k);
    }, (_, _) => CityLooks.Rope, true);

    static void Creel(KitRecipe p, Vector3 at, int seed)
    {
        for (int i = 0; i < 4; i++)
        {
            float x = -0.24f + 0.16f * i;
            BoneSkin.Rib(p, new[] { at + new Vector3(x, 0f, -0.2f), at + new Vector3(x, 0.36f, -0.12f), at + new Vector3(x, 0.36f, 0.12f), at + new Vector3(x, 0f, 0.2f) }, 0.016f, 0.016f, seed, CityLooks.OldLog, 0f, 4, 5, false, false);
        }
        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.PI * i / 5f;
            BoneParts.Cord(p, at + new Vector3(-0.26f, 0.36f * Mathf.Sin(a), -0.2f * Mathf.Cos(a)), at + new Vector3(0.26f, 0.36f * Mathf.Sin(a), -0.2f * Mathf.Cos(a)), 0.016f);
        }
    }

    static void DrumOf(KitRecipe p, Vector3 at, float wide, float high, int seed)
    {
        BoneSkin.Drum(p, at, wide, high, seed, BoneSkin.Honey, false, 0.92f);
        p.near.Add(new KitSolid(SolidShape.Smooth, Pale, p.parts.Count - 1, at + Vector3.up * (high + 0.01f), new Vector3(wide, 0.05f, wide), Quaternion.identity, 20));
        p.near.Add(new KitSolid(SolidShape.Smooth, Red, p.parts.Count - 1, at + Vector3.up * (high - 0.07f), new Vector3(wide * 1.03f, 0.05f, wide * 1.03f), Quaternion.identity, 20));
    }

    static void Bunch(KitRecipe p, Vector3 at, int seed)
    {
        for (int i = 0; i < 4; i++) p.near.Add(new KitSolid(SolidShape.Pyramid, U(seed, i, 8963) < 0.5f ? BoneParts.Rye : CityLooks.LeafDeep, p.parts.Count - 1, at + new Vector3(0.03f * Mathf.Cos(i * 1.6f), -0.2f, 0.03f * Mathf.Sin(i * 1.6f)), new Vector3(0.1f, 0.36f, 0.06f), Quaternion.Euler(10f * Mathf.Cos(i), 90f * i, 10f * Mathf.Sin(i)), 6));
    }

    static void Whale(KitRecipe p, Vector3 at, float size, float turn)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        BoneSkin.Rib(p, new[] { at + by * new Vector3(-0.5f * size, 0f, 0f), at + by * new Vector3(0f, 0.02f, 0f), at + by * new Vector3(0.5f * size, 0.02f, 0f), at + by * new Vector3(size, 0.12f * size, 0f) }, size * 0.26f, size * 0.05f, 1, BoneSkin.Ivory, 0f, 6, 6, false, false);
        BoneParts.Slab(p, BoneSkin.Ivory, at + by * new Vector3(size * 1.02f, 0.13f * size, 0f), new Vector3(size * 0.2f, size * 0.05f, size * 0.55f), by);
    }

    static void Mask(KitRecipe p, Vector3 at, int seed)
    {
        new Grown(p).Sheet(8, 3, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / 8f, w = Mathf.Cos(Mathf.PI * 0.5f * j / 3f);
            return at + new Vector3(Mathf.Cos(a) * 0.13f * w, Mathf.Sin(a) * 0.19f * w, 0.07f * Mathf.Sin(Mathf.PI * 0.5f * j / 3f));
        }, (_, _) => seed % 2 == 0 ? BoneSkin.Ivory : BoneSkin.Honey, true, true);
        foreach (float s in new[] { -1f, 1f }) BoneParts.Slab(p, CityLooks.Soot, at + new Vector3(s * 0.05f, 0.04f, 0.065f), new Vector3(0.045f, 0.03f, 0.03f), Quaternion.Euler(0f, 0f, s * 12f));
        BoneParts.Slab(p, Red, at + new Vector3(0f, -0.08f, 0.06f), new Vector3(0.09f, 0.025f, 0.03f), Quaternion.identity);
    }

    static void Hung(KitRecipe p, string what, int seed)
    {
        switch (what)
        {
            case "": return;
            case "nets": Netted(p, new Vector3(-0.7f, 1.85f, 0.1f), new Vector3(0.7f, 1.85f, 0.1f), 1.1f, seed); break;
            case "drum": DrumWall(p, new Vector3(0f, 1.45f, 0.1f), seed); break;
            case "tallies":
                for (int i = 0; i < 4; i++)
                {
                    BoneParts.Slab(p, BoneSkin.Ivory, new Vector3(-0.42f + 0.28f * i, 1.4f, 0.1f), new Vector3(0.2f, 0.8f, 0.04f), Quaternion.identity);
                    for (int k = 0; k < 7; k++) BoneParts.Slab(p, k == 3 ? Red : CityLooks.Soot, new Vector3(-0.42f + 0.28f * i, 1.1f + 0.1f * k, 0.125f), new Vector3(0.12f, 0.014f, 0.012f), Quaternion.identity);
                }
                break;
            case "paddles":
                for (int i = 0; i < 3; i++)
                {
                    BoneSkin.Rod(p, CityLooks.OldLog, new Vector3(-0.4f + 0.4f * i, 0.55f, 0.1f), new Vector3(-0.3f + 0.4f * i, 1.85f, 0.1f), 0.022f);
                    BoneParts.Slab(p, i == 1 ? Red : CityLooks.OldPlank, new Vector3(-0.42f + 0.4f * i, 0.62f, 0.1f), new Vector3(0.17f, 0.5f, 0.025f), Quaternion.Euler(0f, 0f, -4f));
                }
                break;
            case "needles" or "adzes" or "combs" or "teeth" or "gut" or "lamps":
                Hanging(p, new Vector3(-0.6f, 1.7f, 0.12f), new Vector3(0.6f, 1.72f, 0.12f), 6, (at, i) =>
                {
                    float drop = 0.12f + 0.08f * (i % 2);
                    BoneParts.Cord(p, at, at - Vector3.up * drop, 0.012f);
                    var b = at - Vector3.up * drop;
                    if (what == "gut") new Grown(p).Sheet(6, 2, (u, v) => b + new Vector3(Mathf.Cos(1.047f * u) * (v == 1 ? 0.12f : 0.03f), -0.18f * v, Mathf.Sin(1.047f * u) * (v == 1 ? 0.1f : 0.03f)), (_, _) => CityLooks.GutPane, true);
                    else if (what == "lamps") BoneSkin.Lamp(p, b, 0.05f, seed + i, 0.7f, false, i % 3 == 1 ? 0.4f : 0.1f);
                    else if (what == "combs") BoneParts.Slab(p, i % 2 == 0 ? BoneSkin.Ivory : BoneParts.Baleen, b - Vector3.up * 0.12f, new Vector3(0.12f, 0.24f, 0.02f), Quaternion.identity);
                    else BoneSkin.Rib(p, new[] { b, b + new Vector3(0.03f, -0.16f, 0f), b + new Vector3(what == "adzes" ? 0.12f : 0.02f, -0.36f, 0f) }, 0.03f, 0.012f, seed + i, i % 2 == 0 ? BoneSkin.Ivory : BoneSkin.Honey, 0f, 4, 4, false, false);
                    if (what == "adzes") BoneParts.Slab(p, CityLooks.Slate, b + new Vector3(0.13f, -0.38f, 0f), new Vector3(0.16f, 0.07f, 0.05f), Quaternion.Euler(0f, 0f, 20f));
                });
                break;
            case "furs" or "cloths" or "ropes":
                Hanging(p, new Vector3(-0.65f, 1.85f, 0.12f), new Vector3(0.65f, 1.85f, 0.12f), 4, (at, i) =>
                {
                    if (what == "ropes") { BoneParts.Cord(p, at, at - Vector3.up * (0.8f + 0.1f * i), 0.06f); return; }
                    string look = what == "furs" ? i % 2 == 0 ? CityLooks.Fur : Dark : i % 3 == 0 ? Red : i % 3 == 1 ? CityLooks.Woad : Pale;
                    float drop = 0.75f + 0.3f * U(seed, i, 8965);
                    foreach (bool back in new[] { false, true }) new Grown(p).Sheet(4, 3, (u, v) => at + new Vector3((u / 4f - 0.5f) * 0.3f, -drop * v / 3f, 0.03f * Mathf.Sin(u * 2.4f + i) * v), (_, _) => look, false, back);
                });
                break;
            case "harpoon":
                BoneSkin.Rod(p, CityLooks.OldLog, new Vector3(-0.8f, 1.5f, 0.12f), new Vector3(0.6f, 1.62f, 0.12f), 0.024f);
                p.near.Add(new KitSolid(SolidShape.Pyramid, BoneSkin.Ivory, p.parts.Count - 1, new Vector3(0.74f, 1.63f, 0.12f), new Vector3(0.1f, 0.3f, 0.03f), Quaternion.Euler(0f, 0f, -85f), 6));
                break;
            case "fish": Hanging(p, new Vector3(-0.65f, 1.85f, 0.14f), new Vector3(0.65f, 1.85f, 0.14f), 6, (at, i) => BoneSkin.Fish(p, at, 0.5f, 0f, seed + i)); break;
            case "herbs": Hanging(p, new Vector3(-0.65f, 1.85f, 0.14f), new Vector3(0.65f, 1.85f, 0.14f), 7, (at, i) => Bunch(p, at, seed + i)); break;
            case "chart":
                foreach (bool back in new[] { false, true }) new Grown(p).Sheet(6, 3, (u, v) => new Vector3((u / 6f - 0.5f) * 1.2f, 1.85f - 0.28f * v, 0.1f + 0.015f * Mathf.Sin(u * 2f)), (_, _) => Pale, false, back);
                for (int i = 0; i < 8; i++) BoneParts.Slab(p, i % 4 == 0 ? Red : Dark, new Vector3(-0.45f + 0.13f * i, 1.4f + 0.25f * KitNoise.Hash(seed, i, 8967), 0.13f), new Vector3(0.1f, 0.04f, 0.012f), Quaternion.Euler(0f, 0f, 40f * i));
                break;
            case "masks": for (int i = 0; i < 3; i++) Mask(p, new Vector3(-0.45f + 0.45f * i, 1.45f + 0.15f * (i % 2), 0.12f), seed + i); break;
            default: throw new ArgumentException($"the bone homes hang no {what}");
        }
    }

    static void DrumWall(KitRecipe p, Vector3 at, int seed)
    {
        foreach (var (look, size, z) in new[] { (BoneSkin.Honey, 0.9f, 0f), (Pale, 0.8f, 0.05f), (Red, 0.24f, 0.08f) })
            p.near.Add(new KitSolid(SolidShape.Smooth, look, p.parts.Count - 1, at + Vector3.forward * z, new Vector3(size, 0.08f, size), Quaternion.Euler(90f, 0f, 0f), 20));
    }

    static string FurOf(int seed) => U(seed, 5, 8969) < 0.4f ? CityLooks.Fur : U(seed, 6, 8969) < 0.5f ? Dark : Tan;

    static void LongTable(KitRecipe p, int seed, float length)
    {
        BoneParts.Slab(p, BoneSkin.Ivory, new Vector3(0f, 0.72f, length * 0.5f), new Vector3(0.78f, 0.08f, length), Quaternion.identity);
        BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0.05f, 0.765f, length * 0.4f), new Vector3(0.5f, 0.03f, length * 0.5f), Quaternion.Euler(0f, 3f, 0f));
        foreach (float z in new[] { 0.35f, length - 0.35f }) BoneSkin.Drum(p, new Vector3(0f, 0f, z), 0.5f, 0.7f, seed);
        foreach (float s in new[] { -0.72f, 0.72f })
        {
            BoneSkin.Rib(p, new[] { new Vector3(s, 0.42f, 0.1f), new Vector3(s, 0.4f, length * 0.5f), new Vector3(s, 0.42f, length - 0.1f) }, 0.12f, 0.11f, seed, BoneSkin.Honey, 0f, 6, 4, false, false);
            foreach (float z in new[] { 0.35f, length - 0.35f }) BoneSkin.Drum(p, new Vector3(s, 0f, z), 0.32f, 0.34f, seed + 1);
        }
        for (int i = 0; i < 7; i++) BoneSkin.Drum(p, new Vector3(0.22f * KitNoise.Hash(seed, i, 8971), 0.77f, 0.3f + i * (length - 0.6f) / 6f), 0.13f + 0.05f * (i % 3), 0.12f, seed + i, i % 3 == 0 ? CityLooks.Soot : null);
        BoneSkin.Lamp(p, new Vector3(0f, 0.9f, length * 0.5f), 0f, seed, 0.9f, false, 0.45f);
    }

    static void Common(KitRecipe r, BoneFrame f, int seed)
    {
        float y = BoneParts.Floor, wall = f.Inner(1.3f) - 0.03f;
        Set(r, new Vector3(f.mid + f.hand * wall, y, f.tall ? f.StairTo + 0.55f : 2.5f), -f.hand * 90f, p =>
        {
            foreach (float up in f.tall ? new[] { 1.05f, 1.5f } : new[] { 1.05f })
            {
                BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, up, 0.13f), new Vector3(1.05f, 0.045f, 0.26f), Quaternion.identity);
                for (int i = 0; i < 5; i++)
                {
                    int k = seed + i + (int)(up * 10f);
                    if (U(k, 1, 8981) < 0.2f) Mound(p, i % 2 == 0 ? Red : CityLooks.Woad, new Vector3(-0.4f + 0.2f * i, up + 0.02f, 0.13f), new Vector3(0.18f, 0.09f, 0.18f), k, 0.6f);
                    else BoneSkin.Drum(p, new Vector3(-0.4f + 0.2f * i, up + 0.02f, 0.13f), 0.12f + 0.05f * U(k, 2, 8981), 0.12f + 0.13f * U(k, 3, 8981), k, U(k, 4, 8981) < 0.3f ? CityLooks.Soot : null, false, 1.02f);
                }
            }
        });
        if (f.tall)
            Set(r, new Vector3(f.StairX, y, f.StairTo - 0.55f), f.hand * 12f, p =>
            {
                BoneSkin.Drum(p, new Vector3(-0.1f, 0f, 0.1f), 0.5f, 0.6f, seed + 61, null, false, 1.06f);
                BoneParts.Basket(p, new Vector3(0.1f, 0f, -0.45f), 0.44f, 0.34f, seed, seed % 2 == 0 ? BoneParts.SplitFish : null);
            });
        Set(r, new Vector3(f.mid + f.hand * (f.shell.half * 0.05f), y, f.room0 - 0.02f), 0f, p =>
        {
            for (int i = 0; i < 2; i++)
            {
                BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(0.16f * i, 1.82f, 0f), new Vector3(0.16f * i, 1.88f, 0.12f), 0.025f);
                int own = i;
                foreach (bool back in new[] { false, true }) new Grown(p).Sheet(4, 4, (u, v) => new Vector3(0.16f * own + (u / 4f - 0.5f) * (0.18f + 0.07f * v), 1.84f - 0.27f * v, 0.09f + 0.07f * Mathf.Sin(Mathf.PI * u / 4f)), (_, v) => v == 3 ? CityLooks.Fur : own == 0 ? Tan : Dark, false, back);
            }
        });
        var fire = BoneHouses.FireAt(f);
        Set(r, fire + (f.tall ? new Vector3(f.hand * 0.55f, y, 1.05f) : new Vector3(f.hand * 0.95f, y, -0.35f)), 0f, p => Stool(p, Vector3.zero, seed + 17, FurOf(seed + 17)));
        float high = f.tall ? BoneFrame.Level - 0.3f : f.shell.high - 0.75f, z = f.tall ? fire.z + 0.95f : f.room1 - 0.9f;
        Set(r, new Vector3(f.mid - f.hand * (f.tall ? 0.8f : 0f), high, z), 0f, p => Hanging(p, new Vector3(-0.6f, 0f, 0f), new Vector3(0.6f, 0.02f, 0f), 6, (at, i) =>
        {
            if ((seed + i / 3) % 3 == 0) Bunch(p, at, seed + i);
            else if ((seed + i / 3) % 3 == 1) BoneSkin.Fish(p, at, 0.38f, 0f, seed + i);
            else BoneSkin.Drum(p, at - Vector3.up * 0.24f, 0.15f, 0.12f, seed + i, i % 2 == 0 ? CityLooks.Soot : null);
        }));
    }

    static void Back(KitRecipe r, BoneFrame f, int seed)
    {
        float z = f.room1;
        switch (f.home.back)
        {
            case "table": Set(r, new Vector3(f.mid - f.hand * 0.35f, BoneParts.Floor, z - 1.25f), 0f, p => Table(p, seed, 1 + f.home.grown)); break;
            case "chest": Set(r, new Vector3(f.mid + f.hand * 0.1f, BoneParts.Floor, z), 180f, p => { Chest(p, seed, f.home.mat); Stool(p, new Vector3(0.95f, 0f, 0.5f), seed, FurOf(seed)); }); break;
            case "casks": Set(r, new Vector3(f.mid, BoneParts.Floor, z), 180f, p => Work(p, "casks", seed + 5)); break;
            case "long table": Set(r, new Vector3(f.mid + f.hand * 0.2f, BoneParts.Floor, z - 4.4f), 0f, p => LongTable(p, seed, 3.6f)); break;
            case "bed": Set(r, new Vector3(f.mid - f.hand * (f.Inner(0.5f) - 0.62f), BoneParts.Floor, z - 2.05f), 0f, p => Bed(p, seed, FurOf(seed), f.home.mat)); break;
            case "beds":
                foreach (int s in new[] { -1, 1 }) Set(r, new Vector3(f.mid + s * (f.Inner(0.5f) - 0.58f), BoneParts.Floor, z - 2.0f), 0f, p => Bed(p, seed + s, FurOf(seed + s), s < 0 ? f.home.mat : Pale, 1.85f, 0.9f));
                break;
            default: throw new ArgumentException($"the bone homes have no {f.home.back} at the back");
        }
    }

    static void Above(KitRecipe r, BoneFrame f, int seed)
    {
        const float level = BoneFrame.Level;
        float face = f.shell.Face(level + 0.6f) + 0.3f, half = f.Inner(level + 0.45f), side = -f.hand;
        void At(float x, float z, float turn, Action<KitRecipe> make) => Set(r, new Vector3(f.mid + x, level, z), turn, make);
        void Toys(float x, float z) => At(x, z, 0f, p =>
        {
            Whale(p, new Vector3(0f, 0.09f, 0f), 0.34f, 30f);
            Whale(p, new Vector3(0.3f, 0.06f, 0.35f), 0.2f, 110f);
            for (int i = 0; i < 5; i++) BoneSkin.Drum(p, new Vector3(-0.3f + 0.05f * i, 0.1f * i * 0.6f, 0.35f), 0.13f - 0.015f * i, 0.07f, seed + i);
        });
        void Seat(float x) => At(x, face + 0.05f, 0f, p =>
        {
            BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.36f, 0.24f), new Vector3(1.25f, 0.08f, 0.46f), Quaternion.identity);
            foreach (float s in new[] { -0.45f, 0.45f }) BoneSkin.Drum(p, new Vector3(s, 0f, 0.24f), 0.34f, 0.34f, seed);
            Mound(p, FurOf(seed), new Vector3(0f, 0.38f, 0.24f), new Vector3(1.2f, 0.12f, 0.46f), seed, 0.4f);
        });
        void Lie(float x, float z, float turn, float long_, int k) => At(x, z, turn, p => Bed(p, seed + k, FurOf(seed + k), k % 2 == 0 ? f.home.mat : Pale, long_, 0.92f));
        float back = f.room1 - 0.15f, edge = half - 0.52f;
        var kept = f.home.upper;
        BoneSkin.Lamp(r, new Vector3(f.mid + side * 0.25f, f.shell.high - 0.45f, Mathf.Min(f.StairTo + 0.4f, back - 0.6f)), 0.75f, seed, 0.9f, true, 0.6f);
        if (kept == "guests")
        {
            for (int i = 0; i < 4; i++) Lie(side * edge, f.stairFrom + 0.4f + 2.15f * i, 0f, 1.85f, i);
            for (int i = 0; i < 2; i++) Lie(-side * edge, f.StairTo + 0.9f + 2.15f * i, 0f, 1.85f, i + 7);
            Seat(0f);
            return;
        }
        if (kept == "ropes") { At(side * 0.5f, back, 180f, p => Work(p, "ropes", seed)); Lie(side * edge, face + 0.3f, 0f, 1.9f, 0); return; }
        if (kept == "drying cloths") { for (int i = 0; i < 2; i++) At(0f, f.StairTo + 0.35f + 0.8f * i, 0f, p => Hung(p, "cloths", seed + i)); Lie(side * edge, face + 0.55f, 0f, 1.9f, 0); return; }
        foreach (string what in kept.Split(new[] { " and " }, StringSplitOptions.None))
            switch (what)
            {
                case "bed": Lie(side * edge, kept.Contains("window seat") ? f.stairFrom + 0.55f : face + 0.4f, 0f, 1.95f, 0); break;
                case "beds": Lie(side * edge, face + 0.4f, 0f, 1.9f, 0); Lie(side * edge, face + 2.5f, 0f, 1.55f, 1); break;
                case "two beds": Lie(side * edge, face + 0.4f, 0f, 1.9f, 0); Lie(side * edge, face + 2.6f, 0f, 1.9f, 1); break;
                case "window seat": Seat(0f); break;
                case "chest": At(-side * 0.15f, back, 180f, p => Chest(p, seed, Red)); break;
                case "cradle": At(-side * 0.1f, back, 180f, p => Work(p, "cradle", seed)); break;
                case "furs": At(0f, back, 180f, p => Hung(p, "furs", seed)); break;
                case "toys": Toys(-side * 0.15f, back - 0.75f); break;
                default: throw new ArgumentException($"the bone homes have no {what} upstairs");
            }
    }

    static void Dado(KitRecipe r, BoneFrame f, float floor, float from, float to, int seed)
    {
        string mat = U(seed, 1, 8991) < 0.5f ? BoneParts.Rye : BoneParts.OldBaleen, band = U(seed, 2, 8991) < 0.55f ? OldRed : CityLooks.Woad;
        float[] rises = { 0.04f, 0.42f, 0.84f, 0.9f, 1f, 1.06f };
        int along = Mathf.Max(2, Mathf.RoundToInt((to - from) / 0.5f));
        foreach (int side in new[] { -1, 1 })
            Set(r, Vector3.zero, 0f, p => new Grown(p).Sheet(along, rises.Length - 1, (i, j) =>
            {
                float y = floor + rises[j];
                return new Vector3(f.mid + side * (f.Inner(y) - 0.035f - 0.012f * (i % 2)), y, Mathf.Lerp(from, to, i / (float)along));
            }, (i, j) => j == 3 ? (i % 2 == 0 ? band : Pale) : j is 2 or 4 ? Dark : i % 2 == 0 ? mat : BoneParts.Rye, false, side > 0));
    }

    public static void Lay(KitRecipe r, BoneFrame f)
    {
        int seed = f.seed;
        Dado(r, f, BoneParts.Floor, f.room0 + 0.12f, f.room1 - 0.1f, seed);
        if (f.tall) Dado(r, f, BoneFrame.Level, f.room0 + 0.5f, f.room1 - 0.1f, seed + 1);
        var fire = BoneHouses.FireAt(f);
        Set(r, fire, f.tall ? f.hand * 90f : 180f, p => Hearth(p, seed, !f.tall));
        float x = f.mid + f.hand * (f.shell.half * 0.5f), y = BoneParts.Floor;
        Set(r, new Vector3(x, y, f.room0 - 0.02f), 0f, p => Work(p, f.home.work, seed));
        float wallX = f.mid - f.hand * (f.Inner(1.4f) - 0.02f);
        Set(r, new Vector3(wallX, y, f.tall ? 2.35f : 1.95f), f.hand * 90f, p => Hung(p, f.home.wallHung, seed));
        Back(r, f, seed);
        BoneSkin.Lamp(r, new Vector3(f.mid - f.hand * 0.25f, f.tall ? BoneFrame.Level - 0.12f : f.shell.high - 0.3f, Mathf.Lerp(f.room0, f.room1, f.tall ? 0.78f : 0.34f)), f.tall ? 0.36f : Mathf.Max(0.3f, f.shell.high - 2.35f), seed, 0.9f, true, 0.7f);
        Common(r, f, seed);
        if (f.tall) Above(r, f, seed);
        if (f.long_)
        {
            Set(r, new Vector3(f.mid + f.hand * (f.Inner(1f) - 0.1f), y, 7.6f), -f.hand * 90f, p => Work(p, "casks", seed + 3));
            Set(r, new Vector3(f.mid + f.hand * (f.Inner(1f) - 1.2f), y, 9.6f), 0f, p => { BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.95f, 0f), new Vector3(0.6f, 0.08f, 2.3f), Quaternion.identity); for (int i = 0; i < 3; i++) for (int k = 0; k < 2; k++) BoneSkin.Drum(p, new Vector3(0f, 0.46f * k, -0.85f + 0.85f * i), 0.44f, 0.47f, seed + i); for (int i = 0; i < 6; i++) BoneSkin.Drum(p, new Vector3(0.1f * (i % 2), 0.99f, -0.9f + 0.36f * i), 0.13f, 0.16f, seed + i, i % 2 == 0 ? CityLooks.Soot : null); });
            Set(r, new Vector3(f.mid - f.hand * 1.35f, y, 8.6f), 20f, p => Table(p, seed + 4, 3));
            BoneSkin.Lamp(r, new Vector3(f.mid, BoneFrame.Level - 0.12f, 6.4f), 0.34f, seed + 1, 1f, true, 0.8f);
        }
    }

    public static void LayRound(KitRecipe r, Vector3 at, float reach, BoneFrame f)
    {
        int seed = f.seed;
        Set(r, at + new Vector3(0f, 0f, -0.1f), 180f, p => Hearth(p, seed, true));
        int beds = f.home.back == "bed" ? 1 : 2;
        for (int k = 0; k < beds; k++)
        {
            float s = beds == 1 ? -f.hand : k == 0 ? -1f : 1f;
            Set(r, at + new Vector3(s * (reach - 0.52f), 0f, -0.55f), s * 8f, p => Bed(p, seed + k, FurOf(seed + k), k == 0 ? f.home.mat : Pale, 1.75f, 0.82f));
        }
        Set(r, at + new Vector3(0f, 0f, reach - 0.12f), 180f, p => Work(p, f.home.work, seed));
        if (beds == 1) Set(r, at + new Vector3(f.hand * (reach - 0.75f), 0f, 0.3f), 0f, p => Stool(p, Vector3.zero, seed, FurOf(seed)));
        BoneSkin.Lamp(r, at + new Vector3(0.35f * f.hand, 2.35f, 0.7f), 0.3f, seed, 0.8f, true, 0.5f);
    }

    public static void Goods(KitRecipe r, Vector3 at, string work, int seed)
    {
        for (int i = 0; i < 6; i++)
        {
            var p = at + new Vector3(-0.68f + 0.27f * i, 0f, 0.07f * KitNoise.Hash(seed, i, 8973));
            switch (work)
            {
                case "fish": BoneParts.Slab(r, BoneParts.SplitFish, p + Vector3.up * 0.03f, new Vector3(0.17f, 0.05f, 0.5f), Quaternion.Euler(0f, 14f * KitNoise.Hash(seed, i, 8975), 0f)); break;
                case "teeth": BoneSkin.Rib(r, new[] { p + Vector3.back * 0.1f, p + Vector3.up * 0.14f, p + new Vector3(0.04f, 0.3f, 0f) }, 0.055f, 0.012f, seed + i, i % 3 == 1 ? Red : BoneSkin.Ivory, 0f, 5, 4, false, false); break;
                case "combs": BoneParts.Slab(r, i % 2 == 0 ? BoneParts.Baleen : BoneSkin.Ivory, p + Vector3.up * 0.16f, new Vector3(0.16f, 0.3f, 0.03f), Quaternion.Euler(14f, 0f, 0f)); break;
                case "loaves": Mound(r, CityLooks.OchreBoard, p, new Vector3(0.25f, 0.15f, 0.32f), seed + i, 0.8f); break;
                case "lamps" or "casks": BoneSkin.Lamp(r, p + Vector3.up * 0.13f, 0f, seed + i, 0.85f, false, i == 2 ? 0.45f : 0.05f); break;
                case "drums": DrumOf(r, p, 0.24f, 0.18f, seed + i); break;
                case "ropes": Coil(r, p, 0.12f, seed + i); break;
                default: BoneParts.Slab(r, i % 3 == 0 ? Red : i % 3 == 1 ? CityLooks.Woad : Pale, p + Vector3.up * 0.06f, new Vector3(0.24f, 0.1f + 0.04f * (i % 2), 0.4f), Quaternion.Euler(0f, 6f * KitNoise.Hash(seed, i, 8977), 0f)); break;
            }
        }
    }
}
