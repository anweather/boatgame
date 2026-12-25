using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static BoneHomeThings;

// Who lives in each of the bone town's homes and what their rooms hold: for every household its people, its work's things by the front window, what hangs on its wall, what stands at its back, its upper room, and its own hides and mats, no two alike; the pieces themselves (a hearth with its fire, rib-cradle beds under furs, a loom, nets, harpoons, tallies of the whales' count, a cradle, a child's bone whale), each made in a frame of its own (x along the wall, z out into the room) and set down inside.
public static class BoneHomes
{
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

    public static BoneHome Of(string name) => byName.TryGetValue(name, out var h) ? h : CountryBone.HomeOf(name) ?? CountryHulks.HomeOf(name) ?? throw new ArgumentException($"nobody has furnished {name}");

    public static void Set(KitRecipe r, Vector3 at, float turn, Action<KitRecipe> make, bool within = true) => BoneHomeThings.Set(r, at, turn, make, within);

    public static void Flame(KitRecipe p, Vector3 at, float wide, int seed) => BoneHomeThings.Flame(p, at, wide, seed);

    public static void Work(KitRecipe p, string what, int seed) => BoneHomeWork.Work(p, what, seed);

    public static void Goods(KitRecipe r, Vector3 at, string work, int seed) => BoneHomeLaying.Goods(r, at, work, seed);
}

public sealed class BoneHome
{
    public string name, work, wallHung, back, upper, sign, wall = CityLooks.PaleHide, floor = BoneParts.Shingle, mat = BoneSkin.Ochre, awning = BoneSkin.Hide;
    public int grown = 2, children, face = -1;
    public bool lamp, mark;

    public string Told => $"{work}, {wallHung}, {back}, {upper}, {grown} and {children}";
}
