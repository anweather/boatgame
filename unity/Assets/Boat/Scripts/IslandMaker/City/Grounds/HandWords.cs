// What a hand can strike or take in a town, by the name each is marked with where it is drawn (KitRecipe.Handled): the good's own name in Goods, or what sounds. A bowl or a cup small enough for one hand is a cup; a coil, a basket or a fish is one a person carries under an arm.
public static class HandWords
{
    public const string Bread = "bread", Fruit = "fruit", Coconut = "coconut", Cup = "cup", Lamp = "lamp", Float = "net float", Caught = "fish", Egg = "seabird egg", Cheese = "cheese", Basket = "basket", Rope = "rope";
    public const string Gong = "gong", Bell = "bell", ShellBell = "shell bell", Drum = "drum", Horn = "horn", Rattle = "shell rattle", ShellString = "string of shells";
    public const float CupMost = 0.11f, CarriedMost = 0.62f, CoilMost = 0.36f;

    public static readonly string[] Goods = { Bread, Fruit, Coconut, Cup, Lamp, Float, Caught, Egg, Cheese, Basket, Rope };
    public static readonly string[] Sounds = { Gong, Bell, ShellBell, Drum, Horn, Rattle, ShellString };
}
