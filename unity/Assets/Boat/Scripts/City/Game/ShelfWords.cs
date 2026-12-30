using System.Collections.Generic;
using UnityEngine;

// What home's people say of the things on the crew's wall (-our-shelf, ShelfRules): of an evening where one is from, by what is known of it (Asks: who of the crew carried it, whether it came out of the sea, how far it lay and on which day it was found), so that the question fits and only the crew has the answer; the day after the same thing told with one thing wrong in it (Wrong), which the crew hears; and now and then a wonder at a kind of thing that is not there (Lacks), which asks nobody for anything. At most two short sentences, no name and no number of things.
public static class ShelfWords
{
    public const int Stone = 0, OfTheSea = 1, CutByHand = 2, Worn = 3, Light = 4, Tied = 5, Kinds = 6;
    public const float FarFrom = 6000f;

    static readonly Dictionary<LooseKind, string> named = new()
    {
        [LooseKind.Hat] = "hat", [LooseKind.BrokenMast] = "broken mast", [LooseKind.ShoreStone] = "stone", [LooseKind.CarvedTern] = "little bird", [LooseKind.ShellString] = "string of shells", [LooseKind.CountCord] = "cord with the knots",
        [LooseKind.NameBoard] = "board with the marks", [LooseKind.KnottedWay] = "sticks with the shell", [LooseKind.WarningStick] = "stick with the red ring", [LooseKind.RopeFid] = "bone", [LooseKind.MarkedBark] = "scratched bark",
        [LooseKind.Torch] = "torch", [LooseKind.LidLamp] = "lamp", [LooseKind.Lamp] = "lamp", [LooseKind.Fish] = "fish", [LooseKind.Coconut] = "nut", [LooseKind.Resin] = "yellow lump", [LooseKind.Bucket] = "bucket", [LooseKind.Basket] = "basket",
        [LooseKind.Egg] = "egg", [LooseKind.SaltCake] = "cake of salt", [LooseKind.BlueKite] = "reel", [LooseKind.Flax] = "flax", [LooseKind.Oar] = "oar", [LooseKind.Hook] = "long hook", [LooseKind.Mould] = "tub", [LooseKind.Parcel] = "parcel",
        [LooseKind.Cloth] = "cloth", [LooseKind.MarusSail] = "sail", [LooseKind.OldSail] = "old sail", [LooseKind.WovenSail] = "sail", [LooseKind.RaftMat] = "mat", [LooseKind.RackPoles] = "bundle of poles", [LooseKind.ShelterRoll] = "roll of thatch", [LooseKind.MarkPole] = "tall pole", [LooseKind.MarkStone] = "white stone",
        [LooseKind.HoledFlint] = "stone with the hole", [LooseKind.GlassTear] = "black drop", [LooseKind.ScratchedTooth] = "tooth", [LooseKind.LongFeather] = "feather", [LooseKind.PulleyBlock] = "block with the wheel", [LooseKind.HorseShoe] = "bent iron", [LooseKind.RoofTile] = "round tile", [LooseKind.IceTusk] = "tusk",
    };

    static readonly Dictionary<LooseKind, (string asks, string wrong)> far = new()
    {
        [LooseKind.HoledFlint] = ("Who made the hole in it?", "They bored that hole with a fish's tooth. It took them all winter."),
        [LooseKind.GlassTear] = ("What cries such a drop?", "It is a bead of tar. It will melt by the noon."),
        [LooseKind.ScratchedTooth] = ("What does a mouth look like that has those in it?", "It is a dog's tooth. A big dog, they said."),
        [LooseKind.LongFeather] = ("How long is the wing that lost it?", "They grow on a bush over there. One for each hat."),
        [LooseKind.PulleyBlock] = ("What did that wheel turn for?", "It is off a very small cart. For a very small horse."),
        [LooseKind.HorseShoe] = ("Whose foot does that fit?", "It is a ring for the ear. They must have ears like doors."),
        [LooseKind.RoofTile] = ("Who puts leaves on a roof where only gulls see them?", "It is a biscuit. They bake them hard there, for the sea."),
        [LooseKind.IceTusk] = ("What was cold enough to lose that?", "It is a root. I bit it."),
    };

    public static string Noun(LooseKind kind) => named.TryGetValue(kind, out var n) ? n : "thing";

    public static int KindOf(ShelfRow r) => r.kind switch
    {
        LooseKind.ShoreStone or LooseKind.MarkStone or LooseKind.HoledFlint or LooseKind.GlassTear => Stone,
        LooseKind.CarvedTern or LooseKind.RopeFid or LooseKind.WarningStick or LooseKind.NameBoard or LooseKind.MarkedBark or LooseKind.ScratchedTooth or LooseKind.PulleyBlock or LooseKind.RoofTile => CutByHand,
        LooseKind.Hat => Worn,
        LooseKind.Torch or LooseKind.LidLamp or LooseKind.Lamp => Light,
        LooseKind.ShellString or LooseKind.CountCord or LooseKind.KnottedWay => Tied,
        _ when r.from.land == TakenUpAt.Sea => OfTheSea,
        _ => -1,
    };

    static int Pick(ShelfRow r, int salt, int many) => (int)(Seeded.Unit(r.from.number, (int)r.kind, salt) * many * 0.999f);

    static Vector2 Off(ShelfRow r) => World.Offset(World.HomeCentre, r.from.at);

    public static string Asks(ShelfRow r, bool carriedByThem)
    {
        string thing = Noun(r.kind);
        string opens = carriedByThem ? $"You carried that {thing} up. " : $"Your friend carried that {thing} up. ";
        if (r.kind == LooseKind.BrokenMast) return carriedByThem ? "You hung up a broken mast. What broke it?" : "Your friend hung up a broken mast. What broke it?";
        if (far.TryGetValue(r.kind, out var own)) return opens + own.asks;
        if (r.from.land == TakenUpAt.Sea) return opens + Pick(r, 1, 2) switch { 0 => "Who loses such a thing at sea?", _ => "What was the sea doing with it?" };
        if (r.kind == LooseKind.ShoreStone) return opens + Pick(r, 2, 2) switch { 0 => "None here looks like it, so where does it lie?", _ => "What does a whole beach of them look like?" };
        if (Off(r).magnitude > FarFrom) return opens + Pick(r, 3, 2) switch { 0 => "It is a long way from its people, so where was that?", _ => "Nobody near here makes them so, so who does?" };
        return opens + Pick(r, 4, 2) switch { 0 => "Where is that one from?", _ => "Where did it lie?" };
    }

    static string Way(Vector2 off) => Mathf.Abs(off.x) >= Mathf.Abs(off.y) ? off.x > 0f ? "where the sun comes up" : "where the sun goes down" : off.y > 0f ? "where the sun never goes" : "under the noon sun";

    public static string Told(ShelfRow r) => r.from.land == TakenUpAt.Sea ? "out of the sea" : Way(Off(r));

    public static string Wrong(ShelfRow r)
    {
        string thing = Noun(r.kind);
        if (r.kind == LooseKind.BrokenMast) return Pick(r, 5, 2) switch { 0 => "A whale broke that mast. They told me so.", _ => "They cut that mast through themselves, for firewood. They told me." };
        if (far.TryGetValue(r.kind, out var own)) return own.wrong;
        if (r.from.land == TakenUpAt.Sea)
            return (r.kind == LooseKind.Fish ? 2 : Pick(r, 6, 3)) switch { 0 => $"There was a man under that {thing}. He would not come aboard.", 1 => $"They had that {thing} out of a fish. A big one.", _ => $"That {thing} fell on them, out of the sky." };
        string wrong = Way(-Off(r));
        return Pick(r, 7, 3) switch
        {
            0 => $"That {thing} is from {wrong}. They told me themselves.",
            1 => $"Nine days they sailed for that {thing}. Or ten.",
            _ => $"Somebody ran after them the whole beach for that {thing}. They told me.",
        };
    }

    static readonly string[] lacks =
    {
        "All those shores. I wonder what the stones look like.",
        "The sea lets go of things, my mother said. I never saw one.",
        "Do they cut birds out of wood, over there? Or only here?",
        "I wonder what they wear on their heads, over the water.",
        "What do they see by at night, out there? The same as we?",
        "They must have knots over there that we have not.",
    };

    public static string Lacks(int kind) => kind >= 0 && kind < lacks.Length ? lacks[kind] : null;
}
