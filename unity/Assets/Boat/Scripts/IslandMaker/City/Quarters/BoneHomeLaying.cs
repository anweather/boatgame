using System;
using UnityEngine;
using static BoneHomeThings;
using static BoneHomeWork;

// Where the things of a home of the bone town stand: in its common room, at its back, in its loft and along its walls, round the hearth of a hut, and its goods before the door.
public static class BoneHomeLaying
{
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
        Set(r, new Vector3(f.mid + f.hand * (f.shell.half * (f.long_ ? 0.24f : 0.05f)), y, f.room0 - 0.02f), 0f, p =>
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
                case "loaves": SmallThings.Loaf(new Grown(r) { shown = GrownShown.Whole, within = r.Within }, p, new Vector3(0.25f, 0.13f, 0.32f), CityLooks.OchreBoard, 40f * i); break;
                case "lamps" or "casks": BoneSkin.Lamp(r, p + Vector3.up * 0.13f, 0f, seed + i, 0.85f, false, i == 2 ? 0.45f : 0.05f); break;
                case "drums": DrumOf(r, p, 0.24f, 0.18f, seed + i); break;
                case "ropes": Coil(r, p, 0.12f, seed + i); break;
                default: BoneParts.Slab(r, i % 3 == 0 ? Red : i % 3 == 1 ? CityLooks.Woad : Pale, p + Vector3.up * 0.06f, new Vector3(0.24f, 0.1f + 0.04f * (i % 2), 0.4f), Quaternion.Euler(0f, 6f * KitNoise.Hash(seed, i, 8977), 0f)); break;
            }
        }
    }
}
