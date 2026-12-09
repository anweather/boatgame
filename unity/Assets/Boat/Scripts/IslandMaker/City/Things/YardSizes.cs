using Draft;
using UnityEngine;

// The yard's things by the body (C148, furniture-brief.md "sized by the body"): one rule of sizes for every piece (a seat 0.45 m, a table 0.75 m, a door 1.8 m), each kind's half length and half width on the ground, how high it stands, whether it is leant on a wall, whether its legs sink into the earth or it sits in a worn ring, and how far round it the ground is trodden.
public static class YardSizes
{
    public const float Seat = 0.45f, TableTop = 0.75f, Door = 1.8f, Hand = 0.75f;

    public static Vector2 Half(ThingKind kind) => kind switch
    {
        ThingKind.Table => new Vector2(0.8f, 0.4f),
        ThingKind.Bench => new Vector2(0.75f, 0.17f),
        ThingKind.Stool => new Vector2(0.17f, 0.17f),
        ThingKind.Chair => new Vector2(0.22f, 0.22f),
        ThingKind.Chest => new Vector2(0.45f, 0.25f),
        ThingKind.Pot => new Vector2(0.2f, 0.2f),
        ThingKind.Kettle => new Vector2(0.12f, 0.12f),
        ThingKind.Barrel => new Vector2(0.3f, 0.3f),
        ThingKind.Basket => new Vector2(0.25f, 0.25f),
        ThingKind.Sack => new Vector2(0.25f, 0.18f),
        ThingKind.Crock => new Vector2(0.15f, 0.15f),
        ThingKind.Woodpile => new Vector2(1f, 0.35f),
        ThingKind.PeatStack => new Vector2(0.7f, 0.5f),
        ThingKind.Bucket => new Vector2(0.15f, 0.15f),
        ThingKind.WashTub => new Vector2(0.35f, 0.35f),
        ThingKind.WaterButt => new Vector2(0.35f, 0.35f),
        ThingKind.Spade or ThingKind.Shovel or ThingKind.Hoe or ThingKind.Pitchfork or ThingKind.Broom or ThingKind.Oar => new Vector2(0.12f, 0.08f),
        ThingKind.Rake => new Vector2(0.2f, 0.08f),
        ThingKind.Scythe => new Vector2(0.3f, 0.1f),
        ThingKind.Axe => new Vector2(0.2f, 0.05f),
        ThingKind.ChoppingBlock => new Vector2(0.25f, 0.25f),
        ThingKind.Barrow => new Vector2(0.7f, 0.33f),
        ThingKind.Ladder => new Vector2(0.25f, 0.1f),
        ThingKind.Anvil => new Vector2(0.3f, 0.2f),
        ThingKind.NetHeap => new Vector2(0.6f, 0.5f),
        ThingKind.NetFloat => new Vector2(0.1f, 0.1f),
        ThingKind.CrabPot => new Vector2(0.3f, 0.25f),
        ThingKind.FishBasket => new Vector2(0.25f, 0.25f),
        ThingKind.Ball => new Vector2(0.1f, 0.1f),
        ThingKind.Hoop => new Vector2(0.3f, 0.3f),
        ThingKind.SpinningTop => new Vector2(0.05f, 0.05f),
        ThingKind.Doll => new Vector2(0.12f, 0.06f),
        ThingKind.ToyBoat => new Vector2(0.2f, 0.07f),
        ThingKind.Kite => new Vector2(0.35f, 0.25f),
        ThingKind.Skittles => new Vector2(0.35f, 0.35f),
        ThingKind.Washline => new Vector2(0.1f, 0.1f),
        ThingKind.HenCoop => new Vector2(0.55f, 0.4f),
        ThingKind.Trough => new Vector2(0.6f, 0.25f),
        _ => new Vector2(0.3f, 0.3f),
    };

    public static float High(ThingKind kind) => kind switch
    {
        ThingKind.Table => TableTop,
        ThingKind.Bench or ThingKind.Stool => Seat,
        ThingKind.Chair => Seat * 2f,
        ThingKind.Woodpile => 1.1f,
        ThingKind.Barrel or ThingKind.WaterButt => 0.9f,
        ThingKind.ChoppingBlock => 0.5f,
        ThingKind.Ladder => 3f,
        ThingKind.Washline => Door,
        ThingKind.Anvil => 0.7f,
        ThingKind.Spade or ThingKind.Shovel or ThingKind.Hoe or ThingKind.Rake or ThingKind.Pitchfork or ThingKind.Broom => 1.3f,
        ThingKind.Oar => 2.6f,
        ThingKind.Scythe => 1.5f,
        _ => 0.5f,
    };

    public static bool Leant(ThingKind kind) => kind is ThingKind.Spade or ThingKind.Shovel or ThingKind.Hoe or ThingKind.Rake or ThingKind.Pitchfork or ThingKind.Scythe or ThingKind.Broom or ThingKind.Oar or ThingKind.Ladder;

    public static bool Toy(ThingKind kind) => kind is ThingKind.Ball or ThingKind.Hoop or ThingKind.SpinningTop or ThingKind.Doll or ThingKind.ToyBoat or ThingKind.Swing or ThingKind.Kite or ThingKind.Skittles;

    public static bool Small(ThingKind kind) => Toy(kind) || kind is ThingKind.NetFloat or ThingKind.Axe;

    public static float Sink(ThingKind kind) => kind switch
    {
        ThingKind.Table or ThingKind.Bench or ThingKind.Stool or ThingKind.Chair => 0.03f,
        ThingKind.Barrel or ThingKind.WaterButt or ThingKind.ChoppingBlock or ThingKind.Anvil => 0.04f,
        ThingKind.Woodpile or ThingKind.HenCoop or ThingKind.Trough => 0.02f,
        ThingKind.Washline => 0.5f,
        _ => 0f,
    };

    public static float Trodden(ThingKind kind) => kind switch
    {
        ThingKind.Bench or ThingKind.Table => 1.2f,
        ThingKind.ChoppingBlock => 1f,
        ThingKind.WaterButt or ThingKind.Barrel => 0.6f,
        ThingKind.Anvil => 1.1f,
        ThingKind.Stool => 0.7f,
        ThingKind.WashTub => 0.8f,
        _ => 0f,
    };

    public static ThingKind? OfQuarter(QuarterThing thing) => thing switch
    {
        QuarterThing.Woodpile => ThingKind.Woodpile,
        QuarterThing.Barrel => ThingKind.Barrel,
        QuarterThing.Basket => ThingKind.Basket,
        QuarterThing.Table => ThingKind.Table,
        QuarterThing.Bench => ThingKind.Bench,
        QuarterThing.Pot => ThingKind.Pot,
        QuarterThing.Oars => ThingKind.Oar,
        _ => null,
    };

    public static float Reach(QuarterThing thing) => thing switch
    {
        QuarterThing.Woodpile => 1f,
        QuarterThing.Table or QuarterThing.Bench => 0.8f,
        QuarterThing.Oars => 1f,
        _ => 0.4f,
    };
}
