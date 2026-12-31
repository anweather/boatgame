using System;
using System.Threading.Tasks;
using UnityEngine;
using static IslandPlantPalette;
using static StrangePalette;

// The sheets of leaf pictures of the islands other than home (#1709, -cut-leaves), drawn from numbers on a worker: the eight pictures IslandLeaves gives each sheet, in the plants' own colours (IslandPlantPalette), and their smaller copies, each keeping every picture's share of leaf so a far crown is as thick as a near one. A trunk's bark meets itself round the trunk. Nothing is kept here: who asks for a sheet keeps it.
public static partial class IslandSprayPaint
{
    public const int Wide = CutLeaves.Across * CutLeaves.Tile, High = CutLeaves.Down * CutLeaves.Tile, Mips = 8;
    const int T = CutLeaves.Tile;
    const float Up = Mathf.PI * 0.5f;

    public static Color[][] Sheet(LeafSheet sheet)
    {
        var pictures = IslandLeaves.On(sheet);
        var all = new Color[Wide * High];
        Parallel.For(0, pictures.Length, k =>
        {
            var tile = Painted(pictures[k]).tile;
            for (int y = 0; y < T; y++) Array.Copy(tile, y * T, all, (k / CutLeaves.Across * T + y) * Wide + k % CutLeaves.Across * T, T);
        });
        return Smaller(all);
    }

    static IslandSprayCanvas Painted(LeafPicture picture)
    {
        IslandSprayCanvas On(Color ground) => new(7700 + (int)picture * 41, ground);
        switch (picture)
        {
            case LeafPicture.PineCloud: { var p = On(PineDeep * 0.4f); PineCloud(p); return p; }
            case LeafPicture.PineBough: { var p = On(PineDeep * 0.4f); PineBough(p); return p; }
            case LeafPicture.Heather: { var p = On(HeatherDeep * 0.4f); Heather(p); return p; }
            case LeafPicture.Birch: { var p = On(BirchDeep * 0.5f); Hanging(p, BirchDeep, BirchLit, BirchTwig, 22f, 8.5f); return p; }
            case LeafPicture.Bilberry: { var p = On(BilberryDeep * 0.4f); Bilberry(p); return p; }
            case LeafPicture.Creeper: { var p = On(BankMossDeep * 0.45f); Creeper(p, BankMossDeep, BankTurf, BankMossLit); return p; }
            case LeafPicture.DryCreeper: { var p = On(ThornLeaf * 0.4f); Creeper(p, ThornLeaf * 0.55f, ThornLeaf, ThornLeafLit); return p; }
            case LeafPicture.Bracken: { var p = On(FernDeep * 0.45f); Frond(p, FernDeep * 0.8f, Color.Lerp(FernDeep, FernLit, 0.7f), FernStem, 13, 0.32f, true); return p; }
            case LeafPicture.TreeFern: { var p = On(FernDeep * 0.45f); Frond(p, FernDeep * 0.8f, Color.Lerp(FernDeep, FernLit, 0.75f), FernStem, 20, 0.31f, false); return p; }
            case LeafPicture.Nipa: { var p = On(NipaDeep * 0.45f); Feather(p, NipaDeep, NipaLit, NipaRib); return p; }
            case LeafPicture.Canopy: { var p = On(GiantDeep * 0.4f); Branch(p, GiantDeep * 0.9f, Color.Lerp(GiantDeep, GiantLit, 0.62f), GiantLit, GiantBark, 60f, 19f, 1f, 0.3f); return p; }
            case LeafPicture.CanopyDeep: { var p = On(GiantDeep * 0.35f); Branch(p, GiantDeep * 0.7f, Color.Lerp(GiantDeep, GiantLit, 0.36f), GiantLit, GiantBarkLow, 40f, 14f, 1.4f, 0.2f); return p; }
            case LeafPicture.Mangle: { var p = On(StiltDeep * 0.4f); Branch(p, StiltDeep, StiltLit, BilberryLit, StiltRoot, 46f, 17f, 1.15f, 0f); return p; }
            case LeafPicture.MangleDeep: { var p = On(StiltDeep * 0.35f); Branch(p, StiltDeep * 0.75f, Color.Lerp(StiltDeep, StiltLit, 0.6f), StiltLit, StiltBark, 38f, 14f, 1.3f, 0f); return p; }
            case LeafPicture.Oak: { var p = On(OakDeep * 0.4f); Branch(p, OakDeep, OakLit, OakLit, OakBark, 34f, 13f, 1.7f, 0.4f); return p; }
            case LeafPicture.OakDeep: { var p = On(OakCore * 0.45f); Branch(p, OakCore, Color.Lerp(OakDeep, OakLit, 0.5f), OakLit, OakBark, 30f, 12f, 1.8f, 0.4f); return p; }
            case LeafPicture.May: { var p = On(ThornDeep * 0.4f); Branch(p, ThornDeep, ThornLit, ThornLit, ThornBark, 22f, 9f, 1.9f, 0.2f); Blooms(p, 130, 11f, 0.4f, May, GorseGold); return p; }
            case LeafPicture.Gorse: { var p = On(GorseDeep * 0.5f); Spines(p, GorseDeep, GorseLit); Blooms(p, 150, 11f, 0.42f, GorseGold, GorseOrange); return p; }
            case LeafPicture.Hibiscus: { var p = On(HibiscusDeep * 0.4f); Branch(p, HibiscusDeep, HibiscusLit, HibiscusLit, HibiscusDeep, 50f, 21f, 1.1f, 0.1f); Blooms(p, 7, 42f, 0.46f, HibiscusRed, HibiscusGold); return p; }
            case LeafPicture.HibiscusGold: { var p = On(HibiscusDeep * 0.4f); Branch(p, HibiscusDeep, HibiscusLit, HibiscusLit, HibiscusDeep, 50f, 21f, 1.1f, 0.1f); Blooms(p, 7, 42f, 0.46f, HibiscusGold, HibiscusRed); return p; }
            case LeafPicture.Thorn: { var p = On(AcaciaDeep * 0.4f); Branch(p, AcaciaDeep, AcaciaLit, AcaciaLit, AcaciaBark, 19f, 5.5f, 2.6f, 0f); return p; }
            case LeafPicture.ThornFlat: { var p = On(AcaciaCore * 0.4f); Parasol(p); return p; }
            case LeafPicture.Scrub: { var p = On(ThornLeaf * 0.4f); Branch(p, ThornLeaf * 0.8f, ThornLeafLit, ThornLeafLit, TwigDark, 20f, 7f, 1.9f, 0f); return p; }
            case LeafPicture.ScrubGrey: { var p = On(MatLeaf * 0.4f); Branch(p, MatLeaf * 0.8f, Color.Lerp(MatLeaf, TwigPale, 0.4f), TwigPale, TwigPale, 24f, 8f, 1.7f, 0f); return p; }
            case LeafPicture.SeaLace: { var p = On(new Color(0.3f, 0.3f, 0.3f)); Lace(p); return p; }
            case LeafPicture.Pompom: { var p = On(OhiaDeep * 0.4f); Branch(p, OhiaDeep * 0.8f, Color.Lerp(OhiaDeep, OhiaLit, 0.55f), OhiaLit, OhiaBark, 34f, 15f, 1.7f, 0f); Pompoms(p); return p; }
            case LeafPicture.OhiaLeaf: { var p = On(OhiaDeep * 0.4f); Branch(p, OhiaDeep * 0.75f, Color.Lerp(OhiaDeep, OhiaLit, 0.5f), OhiaLit, OhiaBark, 34f, 15f, 1.7f, 0.1f); return p; }
            case LeafPicture.ThicketLeaf: { var p = On(ThicketDeep * 0.4f); Branch(p, ThicketDeep * 0.8f, Color.Lerp(ThicketDeep, ThicketLit, 0.5f), ThicketLit, ThicketWood, 27f, 9.5f, 1.8f, 0.15f); return p; }
            case LeafPicture.ThicketCore: { var p = On(ThicketDeep * 0.35f); Branch(p, ThicketDeep * 0.65f, Color.Lerp(ThicketDeep, ThicketLit, 0.2f), Color.Lerp(ThicketDeep, ThicketLit, 0.5f), ThicketWood * 0.8f, 26f, 10f, 1.7f, 0.1f); return p; }
            case LeafPicture.ManeLock: { var p = On(HairDeep * 0.45f); Lock(p); return p; }
            case LeafPicture.Flower: { var p = On(new Color(0.6f, 0.6f, 0.6f)); Open(p); return p; }
            case LeafPicture.Climber: { var p = On(GiantDeep * 0.4f); Climber(p); return p; }
            case LeafPicture.Taro: { var p = On(TaroDeep * 0.45f); HeartLeaf(p); return p; }
            case LeafPicture.SpruceBough: { var p = On(SpruceDeep * 0.4f); SpruceBough(p); return p; }
            case LeafPicture.ForestPine: { var p = On(TallPineDeep * 0.4f); PineBough(p, TallPineDeep, TallPineLit, TallPineLit, TallTwig * 0.7f); return p; }
            case LeafPicture.TallLeaf: { var p = On(TallLeafDeep * 0.4f); Branch(p, TallLeafDeep, TallLeafLit, TallLeafFresh, TallTwig, 34f, 11.5f, 1.7f, 0.1f); return p; }
            case LeafPicture.TallLeafDeep: { var p = On(TallLeafDeep * 0.4f); Branch(p, TallLeafDeep * 0.8f, Color.Lerp(TallLeafDeep, TallLeafLit, 0.55f), TallLeafLit, TallTwig, 36f, 12f, 1.4f, 0.15f); return p; }
            case LeafPicture.Aspen: { var p = On(AspenDeep * 0.4f); Branch(p, AspenDeep, AspenLit, AspenFresh, TallTwig, 23f, 10.5f, 2f, 0f); return p; }
            case LeafPicture.Underwood: { var p = On(UnderwoodDeep * 0.4f); Underwood(p); return p; }
            case LeafPicture.ForestBark: { var p = On(TallBarkLow); ForestBarks(p); return p; }
            case LeafPicture.PineBark: { var p = On(PineBarkLow); PineBark(p); Cotton(p); return p; }
            case LeafPicture.JungleBark: { var p = On(GiantBark); SmoothBark(p, GiantBarkLow, GiantBark, GiantMoss, 0f, 0.62f); Fibres(p, 0.64f, 1f); return p; }
            case LeafPicture.MangleBark: { var p = On(StiltBark); SmoothBark(p, StiltBark, Color.Lerp(StiltBark, StiltRoot, 0.6f), StiltDeep, 0f, 0.62f); SmoothBark(p, StiltRoot * 0.75f, StiltRoot, StiltBark, 0.64f, 1f); return p; }
            case LeafPicture.OakBark: { var p = On(OakBark); RiftBark(p, OakBark * 0.4f, OakBarkTop, Moss, 0f, 0.62f); RiftBark(p, ThornBark * 0.5f, ThornBark * 1.4f, Moss, 0.64f, 1f); return p; }
            default: { var p = On(AcaciaBark); RiftBark(p, AcaciaBark * 0.45f, AcaciaBarkTop, AcaciaBark, 0f, 0.62f); RiftBark(p, TwigDark * 0.6f, TwigPale, TwigPale, 0.64f, 1f); return p; }
        }
    }

    static float Inside(Color[] all, int wide, int size, int column, int row, float by)
    {
        int n = 0;
        for (int y = row * size; y < (row + 1) * size; y++)
            for (int x = column * size; x < (column + 1) * size; x++)
                if (all[y * wide + x].a * by >= 0.5f) n++;
        return n / (float)(size * size);
    }

    static Color[][] Smaller(Color[] whole, int tall = High)
    {
        var all = new Color[Mips][];
        all[0] = whole;
        for (int m = 1; m < Mips; m++)
        {
            int wide = Wide >> m, high = tall >> m, before = wide * 2;
            var from = all[m - 1];
            var into = all[m] = new Color[wide * high];
            Parallel.For(0, high, y =>
            {
                for (int x = 0; x < wide; x++)
                {
                    float r = 0f, g = 0f, b = 0f, a = 0f, sum = 0f;
                    for (int k = 0; k < 4; k++)
                    {
                        var c = from[(y * 2 + k / 2) * before + x * 2 + k % 2];
                        float w = c.a + 0.02f;
                        (r, g, b, a, sum) = (r + c.r * w, g + c.g * w, b + c.b * w, a + c.a * 0.25f, sum + w);
                    }
                    into[y * wide + x] = new Color(r / sum, g / sum, b / sum, a);
                }
            });
        }
        Parallel.For(0, tall / T * CutLeaves.Across, k =>
        {
            int column = k % CutLeaves.Across, row = k / CutLeaves.Across;
            float share = Inside(whole, Wide, T, column, row, 1f);
            for (int m = 1; m < Mips; m++)
            {
                int size = T >> m, wide = Wide >> m;
                float low = 0.25f, high = 4f;
                for (int i = 0; i < 12; i++)
                {
                    float by = (low + high) * 0.5f;
                    if (Inside(all[m], wide, size, column, row, by) < share) low = by;
                    else high = by;
                }
                for (int y = row * size; y < (row + 1) * size; y++)
                    for (int x = column * size; x < (column + 1) * size; x++) all[m][y * wide + x].a = Mathf.Clamp01(all[m][y * wide + x].a * high);
            }
        });
        return all;
    }
}
