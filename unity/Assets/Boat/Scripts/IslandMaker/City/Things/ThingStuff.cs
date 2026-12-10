// What a household thing's part is made of (C146): the near, hand-worked stuffs of a poor household, each drawn in one of the building kit's looks.
public enum ThingStuff { Wood, NewWood, Log, Pole, Withy, Rope, Twine, Cloth, Straw, Clay, Stone, Iron, Peat, Earth, Linen, Tar }

public static class ThingStuffs
{
    public static KitLook Look(ThingStuff stuff) => stuff switch
    {
        ThingStuff.Wood => KitLook.WornPlank,
        ThingStuff.NewWood => KitLook.FreshPlank,
        ThingStuff.Log => KitLook.Log,
        ThingStuff.Pole => KitLook.Pole,
        ThingStuff.Withy => KitLook.Mat,
        ThingStuff.Rope => KitLook.Rope,
        ThingStuff.Twine => KitLook.Rope,
        ThingStuff.Cloth => KitLook.Cloth,
        ThingStuff.Straw => KitLook.Thatch,
        ThingStuff.Clay => KitLook.Earth,
        ThingStuff.Stone => KitLook.Stone,
        ThingStuff.Iron => KitLook.Tarred,
        ThingStuff.Peat => KitLook.Earth,
        ThingStuff.Earth => KitLook.Earth,
        ThingStuff.Linen => KitLook.Cloth,
        _ => KitLook.Tarred,
    };
}
