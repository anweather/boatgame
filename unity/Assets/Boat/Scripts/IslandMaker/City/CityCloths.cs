using System.Collections.Generic;
using UnityEngine;

// What the people of a great city wear that has not dressed its own (#1790): undyed wool in three tones for most, and for about a third a dye of the place, muted, from what grows or is dug there (KitCity.dyes, each kit's own): moss and lilac spore in the caps, rust and sulphur on the cone, tannin and indigo in the mangroves, the salt pans' pink.
public static class CityCloths
{
    const string Wool = "chalk.wool";
    const int Everyday = 3;

    static readonly Color[] Undyed = { new(0.8f, 0.74f, 0.62f), new(0.62f, 0.57f, 0.49f), new(0.42f, 0.36f, 0.3f) };

    public static KitPeople Of(Color[] dyes, KitPeople plain)
    {
        var cloths = new List<KitCloth>();
        foreach (var c in Undyed) cloths.Add(new KitCloth(Wool, 1f, c));
        foreach (var c in dyes) cloths.Add(new KitCloth(Wool, 1f, c));
        return new KitPeople(plain.skin, cloths, plain.dark, plain.pale, Everyday);
    }
}
