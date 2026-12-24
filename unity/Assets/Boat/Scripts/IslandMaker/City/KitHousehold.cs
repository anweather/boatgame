using UnityEngine;

// Who lives or works in a room (KitRoomPlan): how many, how old, how well off, at what craft.
public sealed class KitHousehold
{
    public int people = 1, children, old, seed;
    public string craft;
    public bool craftAtDoor;
    public Standing standing = Standing.Middle;
    public bool poor;

    public const int SeedFrom = 6310;

    public static int SeedOf(int recipeSeed, int flat) => Mathf.FloorToInt(Seeded.Unit(recipeSeed, SeedFrom, flat) * 1e6f);

    public int Grown => Mathf.Max(0, people - children);

    public int WellOff => poor || standing == Standing.Low ? 0 : standing == Standing.High ? 2 : 1;

    public override string ToString() => $"{people} ({Grown} grown{(old > 0 ? $", {old} of them old" : "")}{(children > 0 ? $", {children} child{(children > 1 ? "ren" : "")}" : "")}), {(WellOff == 0 ? "poor" : WellOff == 2 ? "well off" : "middling")}{(craft != null ? $", {craft}{(craftAtDoor ? " at the door" : "")}" : "")}";
}
