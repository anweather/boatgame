using System.Collections.Generic;
using static ThingBedsAndChests;
using static ThingHearthside;
using static ThingSeats;

// The furniture kit's furniture (C146): table, bench, stool, chair, box bed, cradle, chest, shelf, dresser, hearth, pot, kettle, loom and spinning wheel, each split, sawn, lashed or bent by hand to the body's sizes, in four variations.
public static class ThingFurniture
{
    const ThingWear Sound = ThingWear.Sound, Worn = ThingWear.Worn, Mended = ThingWear.Mended, Joint = ThingWear.Joint, Missing = ThingWear.Missing;

    public static void Into(Dictionary<ThingKind, ThingWay[]> ways)
    {
        ways[ThingKind.Table] = ThingWay.Of(Table,
            ("two split planks on four staked legs, a stretcher pegged between", Sound),
            ("its top scrubbed thin and split along the grain, a leg worn short so it rocks", Worn),
            ("a new leg pegged in, a cleat across the split underneath", Mended),
            ("boards laid on a pair of trestles, lifted off when not wanted", Joint));
        ways[ThingKind.Bench] = ThingWay.Of(Bench,
            ("a slab on four staked legs through its ends", Sound),
            ("dished by sitting and split along its grain", Worn),
            ("a split leg bound in rope, one leg new wood", Mended),
            ("a plank laid on two log stumps", Joint));
        ways[ThingKind.Stool] = ThingWay.Of(Stool,
            ("a round of split log on three staked legs", Sound),
            ("its seat worn hollow and cracked, one leg worn short", Worn),
            ("a new leg wedged in, the cracked seat bound with twine", Mended),
            ("a sawn log end stood on end", Joint));
        ways[ThingKind.Chair] = ThingWay.Of(Chair,
            ("a stick chair: a slab seat, four staked legs, two back sticks and a rail", Sound),
            ("its back rail gone and one stick snapped short", Worn | Missing),
            ("the back rail lashed on with rope, a cracked leg bound", Mended),
            ("four posts and rails, a seat of woven rope", Joint));
        ways[ThingKind.BoxBed] = ThingWay.Of(BoxBed,
            ("a plank cupboard bed, a straw tick and a blanket, a curtain across half its front", Sound),
            ("its edge board worn hollow where it is climbed into, the tick flattened", Worn),
            ("a new plank let into its end, the curtain patched", Mended),
            ("two sliding boards on a runner instead of a curtain", Joint));
        ways[ThingKind.Cradle] = ThingWay.Of(Cradle,
            ("a plank box on two rockers, a hood at its head", Sound),
            ("its rockers worn flat and a side board cracked", Worn),
            ("a new side board, the hood a cloth tied over hoops", Mended),
            ("a wicker basket on rockers", Joint));
        ways[ThingKind.Chest] = ThingWay.Of(Chest,
            ("a plank box on two runners, its lid on iron straps, a hasp", Sound),
            ("its lid warped and standing open a finger, its runners worn thin", Worn),
            ("a broken hinge replaced by rope loops, a split board cleated", Mended),
            ("a hollowed log with a slab lid", Joint));
        ways[ThingKind.Shelf] = ThingWay.Of(Shelf,
            ("two boards on pegs driven into the wall", Sound),
            ("the lower board sagging off a loose peg", Worn),
            ("a split board slung in rope from the beam", Mended),
            ("boards between two standing planks", Joint));
        ways[ThingKind.Dresser] = ThingWay.Of(Dresser,
            ("a plank cupboard to table height, a rack of two shelves above", Sound),
            ("one cupboard door gone, the rack's rail worn by the plates", Worn | Missing),
            ("a new door of fresh boards, a cracked side cleated", Mended),
            ("a board on two upturned crates, a rack pegged to the wall above", Joint));
        ways[ThingKind.Hearth] = ThingWay.Of(Hearth,
            ("a hearthstone in a kerb of field stones, a fireback, the fire laid", Sound),
            ("the hearthstone cracked across, a kerb stone shifted and the fireback sooted", Worn),
            ("the cracked fireback daubed with clay, a new kerb stone", Mended),
            ("a raised hearth with a crane and a hood of wattle and clay", Joint));
        ways[ThingKind.Pot] = ThingWay.Of(Pot,
            ("an iron pot on three short feet, a bail handle", Sound),
            ("its rim chipped and the bail handle lost", Worn | Missing),
            ("a hole stopped with a riveted plate, the bail tied on with rope", Mended),
            ("a clay pot with two lug handles", Joint));
        ways[ThingKind.Kettle] = ThingWay.Of(Kettle,
            ("an iron kettle with a spout, a lid and a hooped handle", Sound),
            ("dented, its lid's knob gone", Worn | Missing),
            ("a handle of bent withy for the burnt-off iron one", Mended),
            ("a clay jug with a lip, set in the embers", Joint));
        ways[ThingKind.Loom] = ThingWay.Of(ThingHearthside.Loom,
            ("a warp-weighted loom leaning on the wall, its weights of fired clay", Sound),
            ("its weights chipped and odd, cloth woven and rolled on the beam", Worn),
            ("a split upright bound in rope, a stone hung for a lost weight", Mended),
            ("a low frame loom on four legs, woven sitting", Joint));
        ways[ThingKind.SpinningWheel] = ThingWay.Of(SpinningWheel,
            ("a wheel of a bent rim and spokes on a sloping bench of staked legs, a distaff of flax", Sound),
            ("two spokes gone, the treadle worn thin", Worn | Missing),
            ("a cracked rim bound with twine, a new spoke", Mended),
            ("a great wheel turned by hand, spun standing", Joint));
    }
}
