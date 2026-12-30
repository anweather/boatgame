using UnityEngine;

// Which rock stands at a place on the way (SeaOnTheWay): its form, its sea's stone and its own seed, a sum of the world's seed and the thing's number, so a crew that comes the same way again knows it; the tall forms are rare and stand only where one rock leads its group. And what home's people call the tall ones (Named), said where they tell of the way (KnownHere.Board) and nowhere else: a name goes with the form, so whoever has heard it knows the rock when it comes up.
public readonly struct SeaRockOf
{
    const int Salt = 5780;

    public readonly SeaRockForm form;
    public readonly SeaStone stone;
    public readonly int own;

    public SeaRockOf(SeaRockForm form, SeaStone stone, int own)
    {
        this.form = form;
        this.stone = stone;
        this.own = own;
    }

    public bool Tall => SeaRockForms.Tall(form);

    static readonly (SeaRockForm form, float share)[] low = { (SeaRockForm.BrokenTooth, 4f), (SeaRockForm.Shelf, 2.5f), (SeaRockForm.BushSlab, 3f), (SeaRockForm.Anvil, 2f), (SeaRockForm.Stair, 3f), (SeaRockForm.SplitLoaf, 3f), (SeaRockForm.Saddle, 2.5f), (SeaRockForm.Pile, 2f) };
    static readonly SeaRockForm[] tall = { SeaRockForm.LeaningStack, SeaRockForm.Needles, SeaRockForm.Fin };
    public const float TallShare = 0.22f;

    static int Pick(int seed, int number)
    {
        float all = 0f, at = Seeded.Unit(seed, number, Salt);
        foreach (var f in low) all += f.share;
        at *= all;
        for (int k = 0; k < low.Length; k++)
        {
            at -= low[k].share;
            if (at < 0f) return k;
        }
        return low.Length - 1;
    }

    public static SeaRockOf At(int seed, int number, Vector2 at, LaidThing what, bool leads)
    {
        var stone = SeaStones.At(seed, at);
        int own = seed * 7 + number * 31;
        if (what == LaidThing.Seals) return new SeaRockOf(SeaRockForm.SealRock, stone, own);
        if (what == LaidThing.Arch) return new SeaRockOf(SeaRockForm.Arch, stone, own);
        if (leads && Seeded.Unit(seed, number, Salt + 1) < TallShare) return new SeaRockOf(tall[(int)(Seeded.Unit(seed, number, Salt + 2) * tall.Length) % tall.Length], stone, own);
        int pick = Pick(seed, number);
        if (pick == Pick(seed, number - 1)) pick = (pick + 1 + (int)(Seeded.Unit(seed, number, Salt + 3) * (low.Length - 1))) % low.Length;
        return new SeaRockOf(low[pick].form, stone, own);
    }

    public static SeaRockOf Of(int seed, SeaOnTheWay.Laid l) => At(seed, l.number, l.at, l.what, l.birds);

    static readonly string[] stacks = { "the Old Woman", "the Listener", "the Late Guest", "the Tall Drunk" }, needles = { "the Two Sisters", "the Quarrel", "the Pair of Oars" }, fins = { "the Stone Sail", "the Axe", "the Shark's Back" }, arches = { "the Door with No House", "the Yoke", "the Eye", "the Low Bridge" };

    public static string Named(int seed, SeaRockForm form, int number)
    {
        var names = form switch { SeaRockForm.LeaningStack => stacks, SeaRockForm.Needles => needles, SeaRockForm.Fin => fins, SeaRockForm.Arch => arches, _ => null };
        return names?[(int)(Seeded.Unit(seed, number, Salt + 4) * names.Length) % names.Length];
    }

    public static string Passed(string name, bool left, bool through) => through ? $"You will come to {name}. A raft goes through." : $"Keep {name} on your {(left ? "left" : "right")} hand.";
}
