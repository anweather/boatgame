// The kinds of thing a household owns, in its cottage and out in its yard (C146, the furniture brief's catalog): one name a piece; a new kind goes at the end, and none is renamed or moved.
public enum ThingKind
{
    Table, Bench, Stool, Chair, BoxBed, Cradle, Chest, Shelf, Dresser, Hearth, Pot, Kettle, Loom, SpinningWheel,
    Barrel, Basket, Sack, Crock, Woodpile, PeatStack, Bucket, WashTub, WaterButt,
    Spade, Shovel, Hoe, Rake, Pitchfork, Scythe, Axe, ChoppingBlock, Barrow, Ladder, Anvil, Oar, NetHeap, NetFloat, CrabPot, FishBasket, Broom,
    Ball, Hoop, SpinningTop, Doll, ToyBoat, Swing, Kite, Skittles,
    Washline, HenCoop, Trough,
    SleepingMat, CarvedBowl, Gourd, FishTrap, NetFrame, Paddle, CoconutGrater, Mortar, FishRack,
}

public enum ThingGroup { Furniture, Stores, Tools, Toys, Yard }

public static class ThingKinds
{
    public static readonly ThingKind[] All = (ThingKind[])System.Enum.GetValues(typeof(ThingKind));

    public static ThingGroup GroupOf(ThingKind kind) => kind switch
    {
        <= ThingKind.SpinningWheel => ThingGroup.Furniture,
        <= ThingKind.WaterButt => ThingGroup.Stores,
        <= ThingKind.Broom => ThingGroup.Tools,
        <= ThingKind.Skittles => ThingGroup.Toys,
        <= ThingKind.Trough => ThingGroup.Yard,
        ThingKind.SleepingMat => ThingGroup.Furniture,
        ThingKind.CarvedBowl or ThingKind.Gourd => ThingGroup.Stores,
        ThingKind.FishRack => ThingGroup.Yard,
        _ => ThingGroup.Tools,
    };

    public static string Words(ThingKind kind)
    {
        string name = kind.ToString();
        var words = new System.Text.StringBuilder();
        for (int i = 0; i < name.Length; i++)
        {
            if (i > 0 && name[i] is >= 'A' and <= 'Z') words.Append(' ');
            words.Append(char.ToLowerInvariant(name[i]));
        }
        return words.ToString();
    }
}
