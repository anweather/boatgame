using System.Collections.Generic;
using static ThingFieldTools;
using static ThingFishingTools;

// The furniture kit's tools (C146): spade, shovel, hoe, rake, pitchfork, scythe, axe, chopping block, barrow, ladder, anvil, oar, net heap, net float, crab pot, fish basket and broom; a long tool stands on its working end with its grip at the body's height, in four variations.
public static class ThingTools
{
    const ThingWear Sound = ThingWear.Sound, Worn = ThingWear.Worn, Mended = ThingWear.Mended, Joint = ThingWear.Joint, Missing = ThingWear.Missing;

    public static void Into(Dictionary<ThingKind, ThingWay[]> ways)
    {
        ways[ThingKind.Spade] = ThingWay.Of(Spade,
            ("an iron-shod wooden blade on an ash shaft, a T grip", Sound),
            ("its shoe worn thin, earth dried on the blade", Worn),
            ("a split shaft bound in twine, a new peg for its grip", Mended),
            ("a narrow turf blade and a grip of bent withy", Joint));
        ways[ThingKind.Shovel] = ThingWay.Of(Shovel,
            ("a wide dished iron blade on a long shaft", Sound),
            ("its edge worn ragged, earth on it", Worn),
            ("a split blade riveted with a strap", Mended),
            ("a grain shovel carved from one board", Joint));
        ways[ThingKind.Hoe] = ThingWay.Of(Hoe,
            ("a square iron blade on a long shaft", Sound),
            ("its blade worn to a narrow crescent", Worn),
            ("a loose blade wedged with new wood and bound", Mended),
            ("a stone blade lashed to a forked branch", Joint));
        ways[ThingKind.Rake] = ThingWay.Of(Rake,
            ("a wooden head of pegged tines, two braces to the shaft", Sound),
            ("three tines gone and the head worn", Worn | Missing),
            ("new tines whittled in, the head lashed to the shaft", Mended),
            ("a wide hay rake with a bow of bent withy", Joint));
        ways[ThingKind.Pitchfork] = ThingWay.Of(Pitchfork,
            ("two tines, the fork of one ash branch", Sound),
            ("one tine broken short", Worn | Missing),
            ("a broken tine lashed on with rope", Mended),
            ("three iron tines on a socket", Joint));
        ways[ThingKind.Scythe] = ThingWay.Of(Scythe,
            ("a long curved blade on a bent snath with two nibs", Sound),
            ("its blade worn narrow by honing, a nib gone", Worn | Missing),
            ("a split nib replaced, the blade's tang bound", Mended),
            ("a straight snath and a short blade", Joint));
        ways[ThingKind.Axe] = ThingWay.Of(Axe,
            ("an iron head on a hand-shaped haft", Sound),
            ("its edge chipped, its haft worn thin at the grip", Worn),
            ("a wedge of new wood driven in to tighten the head", Mended),
            ("a short hatchet with a broad bit", Joint));
        ways[ThingKind.ChoppingBlock] = ThingWay.Of(ChoppingBlock,
            ("a stout round of log, the axe left in it, chips round it", Sound),
            ("its top hacked into a dish and split down one side", Worn),
            ("its split bound with an iron band", Mended),
            ("a wide low round with a half-split log on it", Joint));
        ways[ThingKind.Barrow] = ThingWay.Of(Barrow,
            ("a plank tray on two shafts, a wheel of boards", Sound),
            ("a side board gone and its wheel worn flat", Worn | Missing),
            ("a cracked shaft splinted and bound with rope", Mended),
            ("a hand barrow: two poles and slats, carried by two", Joint));
        ways[ThingKind.Ladder] = ThingWay.Of(Ladder,
            ("two pole rails with rungs pegged through", Sound),
            ("a rung gone, the rest worn thin in their middles", Worn | Missing),
            ("a broken rung replaced and lashed with rope", Mended),
            ("a notched single pole", Joint));
        ways[ThingKind.Anvil] = ThingWay.Of(Anvil,
            ("an iron anvil on an oak stump", Sound),
            ("its face scarred and its horn worn blunt", Worn),
            ("its stump split and bound with an iron band", Mended),
            ("a hard stone squared on top, on a stump", Joint));
        ways[ThingKind.Oar] = ThingWay.Of(Oar,
            ("a shaped blade and loom, a grip worn smooth", Sound),
            ("its blade split at the tip and the loom worn by the thole", Worn),
            ("a split blade with a new board pegged on", Mended),
            ("a broad steering paddle with a crutch grip", Joint));
        ways[ThingKind.NetHeap] = ThingWay.Of(NetHeap,
            ("a heap of net with its floats and sinker stones", Sound),
            ("torn, with weed caught in it", Worn),
            ("a mended patch of new twine bright among the old", Mended),
            ("hung over a pole frame to dry", Joint));
        ways[ThingKind.NetFloat] = ThingWay.Of(NetFloat,
            ("a cork-wood float with a rope through it", Sound),
            ("chipped and soaked dark", Worn),
            ("split and bound with twine", Mended),
            ("a bundle of dry reeds bound tight", Joint));
        ways[ThingKind.CrabPot] = ThingWay.Of(CrabPot,
            ("a wicker dome on a wooden base, a funnel mouth on top", Sound),
            ("withies broken in its side", Worn | Missing),
            ("a hole patched with twine netting", Mended),
            ("a slatted box pot with a stone in it", Joint));
        ways[ThingKind.FishBasket] = ThingWay.Of(FishBasket,
            ("an oval wicker basket with two hand holes", Sound),
            ("its bottom sagged and a hand hole torn", Worn),
            ("its rim bound with twine", Mended),
            ("a deep creel with a lid", Joint));
        ways[ThingKind.Broom] = ThingWay.Of(Broom,
            ("a bundle of birch twigs bound to a shaft", Sound),
            ("worn to a slant on one side", Worn),
            ("a fresh bundle bound round the worn one", Mended),
            ("a split stick with its end shredded into a brush", Joint));
    }
}
