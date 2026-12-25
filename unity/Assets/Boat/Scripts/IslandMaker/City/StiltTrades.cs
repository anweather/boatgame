using System.Collections.Generic;
using UnityEngine;
using static StiltThings;

// The work in the stilt quarter's rooms, by who lives there (docs/design/cities/stilt/people.md, goods.md): each trade's bench or frame with its thing half made and its tools (Work), what else of the trade stands or hangs about the room (Extras); the benches themselves are in StiltWaterTrades and StiltCraftTrades, the one thing in a home that is only theirs in StiltOwnThings. Pieces in the frame of StiltThings: x along the front, z back to the wall, y up from the floor.
public static class StiltTrades
{
    internal static KitRecipe Bench(string name, float wide, float deep, float high, int seed)
    {
        var r = StiltThings.New(name, wide, deep, seed);
        r.Begin(KitPart.Plank, Black);
        for (int k = 0; k < 2; k++) Slab(r, k == 0 ? Pale : Black, V(wide * 0.5f, high - 0.03f, deep * (0.27f + 0.46f * k)), V(wide, 0.06f, deep * 0.44f));
        foreach (float x in new[] { 0.16f, wide - 0.16f })
            foreach (float z in new[] { 0.1f, deep - 0.1f }) Bar(r, Mangrove, V(x + (x < 0.5f ? -0.06f : 0.06f), 0f, z), V(x, high - 0.05f, z), 0.08f);
        return r;
    }

    internal static void Shavings(KitRecipe r, Vector3 middle, float wide, float deep, int count, int seed, string look = Fresh)
    {
        for (int k = 0; k < count; k++)
        {
            var p = middle + V(wide * (U(seed, k, 7201) - 0.5f), 0.012f, deep * (U(seed, k, 7203) - 0.5f));
            Slab(r, look, p, V(0.05f + 0.09f * U(seed, k, 7205), 0.012f, 0.022f), 180f * U(seed, k, 7207), 0f, 20f * (U(seed, k, 7209) - 0.5f));
        }
    }

    internal static void Axe(KitRecipe r, Vector3 foot, Vector3 head, float size)
    {
        Bar(r, Mangrove, foot, head, 0.035f);
        var way = (head - foot).normalized;
        StiltParts.Slat(r, CityLooks.Slate, head - way * 0.04f, head - way * 0.04f + Vector3.Cross(way, Vector3.forward).normalized * size, 0.1f, 0.03f, Vector3.forward);
    }

    static void Rack(KitRecipe r, float x0, float x1, float up, float z)
    {
        r.Box(Grey, V(x0, up - 0.03f, z - 0.05f), V(x1, up + 0.03f, z));
    }

    internal static void Tools(KitRecipe r, float x0, float x1, float up, float wall, int count, int seed)
    {
        Rack(r, x0, x1, up, wall);
        for (int k = 0; k < count; k++)
        {
            float x = Mathf.Lerp(x0, x1, (k + 0.5f) / count), l = 0.24f + 0.16f * U(seed, k, 7211), z = wall - 0.07f;
            Bar(r, k % 2 == 0 ? Mangrove : Pale, V(x, up + 0.05f, z), V(x, up - l * 0.55f, z), 0.034f);
            Slab(r, CityLooks.Slate, V(x, up - l * 0.8f, z), V(k % 3 == 0 ? 0.09f : 0.035f, l * 0.5f, 0.016f));
        }
    }

    public static KitRecipe Work(string use, int seed) => use switch
    {
        "stilt driver" => StiltWaterTrades.StiltPointed(seed),
        "net maker" or "net weaver" or "netter" => StiltWaterTrades.NetFramed(use, seed),
        "mark keeper" or "pilot" => StiltWaterTrades.Reckoning(seed),
        "candle maker" => StiltCraftTrades.CandlesDipped(seed),
        "canoe builder" or "shipwright" => StiltWaterTrades.CanoeHollowed(seed),
        "paddle carver" => StiltWaterTrades.PaddleShaved(seed),
        "canoe mender" => StiltWaterTrades.StemMended(seed),
        "ferry keeper" => StiltWaterTrades.LampsAndFares(seed),
        "pot hauler" => StiltWaterTrades.PotWoven(seed),
        "hive climber" => StiltCraftTrades.HiveOpened(seed),
        "weaver" => StiltCraftTrades.ClothLoomed(seed),
        "pole cutter" or "bark cutter" or "tannery crew" => StiltCraftTrades.BarkStripped(use, seed),
        "smoker" => StiltWaterTrades.CrabsSmoked(seed),
        "lamp keeper" or "watch keeper" => StiltWaterTrades.LampsFilled(seed),
        "ropemaker" => StiltCraftTrades.RopeLaid(seed),
        "dyer" => StiltCraftTrades.DyeVats(seed),
        "basket maker" => StiltCraftTrades.BasketRibbed(seed),
        "shell burner" => StiltCraftTrades.LimeAndShell(seed),
        "harbour keeper" => StiltWaterTrades.HarbourTally(seed),
        "midwife" => StiltCraftTrades.BirthingStool(seed),
        "letter carver" => StiltCraftTrades.BoardLettered(seed),
        "gardener" => StiltCraftTrades.Seedlings(seed),
        "widow" => StiltCraftTrades.ShellsStrung(seed),
        "shell picker" => StiltWaterTrades.ShellSorted(seed),
        _ => StiltWaterTrades.FishSplit(seed),
    };

    public static IEnumerable<KitRecipe> Extras(string use, int seed)
    {
        switch (use)
        {
            case "stilt driver": yield return StiltThings.Leaned(seed, 4, Mangrove, 2.1f, false); yield return StiltThings.Coils(seed, 3); break;
            case "pole cutter": yield return StiltThings.Leaned(seed, 5, Fresh, 2.1f, false); yield return StiltThings.Coils(seed, 2); break;
            case "bark cutter": yield return StiltThings.Leaned(seed, 3, Mangrove, 2f, false); break;
            case "net weaver":
            case "net maker": yield return StiltThings.WallNet(seed, 1.7f); yield return StiltThings.Coils(seed, 3); break;
            case "netter": yield return StiltThings.WallNet(seed, 1.5f); yield return StiltThings.Leaned(seed, 2, Mangrove, 1.7f, true); break;
            case "mark keeper": yield return StiltThings.Leaned(seed, 2, Shell, 2f, false); break;
            case "candle maker": yield return StiltThings.Stores(seed, 1.1f, true); break;
            case "shipwright":
            case "canoe builder": yield return StiltThings.Leaned(seed, 4, Fresh, 1.8f, true); yield return StiltThings.Coils(seed, 2); break;
            case "paddle carver": yield return StiltThings.Leaned(seed, 6, Fresh, 1.75f, true); break;
            case "canoe mender": yield return StiltThings.Leaned(seed, 3, Mangrove, 1.7f, true); break;
            case "ferry keeper": yield return StiltThings.Leaned(seed, 3, Mangrove, 1.8f, true); yield return StiltThings.Coils(seed, 3); break;
            case "pot hauler": yield return StiltThings.Pots(seed, 6); yield return StiltThings.Coils(seed, 4); break;
            case "hive climber": yield return StiltThings.Coils(seed, 5); yield return StiltThings.Stores(seed, 0.9f, true); break;
            case "weaver": yield return StiltThings.Hanging(seed, 1.2f, 1.3f); break;
            case "smoker": yield return StiltThings.Pots(seed, 4); yield return StiltThings.Wood(seed + 5); break;
            case "watch keeper":
            case "lamp keeper": yield return StiltThings.Leaned(seed, 2, Grey, 2.2f, false); break;
            case "ropemaker": yield return StiltThings.Coils(seed, 6); yield return StiltThings.Coils(seed + 3, 4); break;
            case "dyer": yield return StiltThings.Hanging(seed, 1.3f, 1.35f); break;
            case "basket maker": yield return StiltThings.Leaned(seed, 3, GreyNipa, 1.7f, false); break;
            case "shell burner": yield return StiltThings.Leaned(seed, 3, Grey, 1.8f, false); break;
            case "harbour keeper": yield return StiltThings.Coils(seed, 4); yield return StiltThings.Leaned(seed, 2, Black, 2f, false); break;
            case "midwife": yield return StiltThings.Water(seed + 9); break;
            case "widow": yield return StiltThings.Leaned(seed, 1, Black, 1.8f, true); break;
            case "canoe": break;
            default: yield return StiltThings.Leaned(seed, 3, Mangrove, 1.7f, true); yield return StiltThings.Coils(seed, 2); break;
        }
    }

    public static KitRecipe Own(string name, int seed) => StiltOwnThings.Own(name, seed);
}
