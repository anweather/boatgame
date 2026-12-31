// What a hand has hold of, as stuff and weight for the one rule of things that touch (223, -ears, Touches): a boat's fittings by their grip, the loose things by their kind.
public static class HeldStuffs
{
    public static (TouchStuff stuff, float kilos) Of(Grip grip) => grip switch
    {
        Grip.Sheet or Grip.Halyard or Grip.Painter or Grip.Anchor => (TouchStuff.Rope, 1f),
        Grip.Horn => (TouchStuff.Shell, 0.6f),
        Grip.HarpoonGun => (TouchStuff.Iron, 12f),
        Grip.Bucket => (TouchStuff.Oak, 1.5f),
        Grip.Peg or Grip.RailPeg => (TouchStuff.Oak, 0.3f),
        Grip.Oar => (TouchStuff.Oak, 3.5f),
        Grip.Hatch or Grip.Spar => (TouchStuff.Oak, 9f),
        _ => (TouchStuff.Oak, 4f),
    };

    public static (TouchStuff stuff, float kilos) Of(LooseKind kind) => kind switch
    {
        LooseKind.Flax or LooseKind.ShelterRoll or LooseKind.RaftMat => (TouchStuff.Thatch, 3f),
        LooseKind.OldSail or LooseKind.WovenSail or LooseKind.MarusSail or LooseKind.GuestsBundle => (TouchStuff.Cloth, 10f),
        LooseKind.HoledFlint or LooseKind.RoofTile => (TouchStuff.Stone, 0.8f),
        LooseKind.GlassTear => (TouchStuff.Clay, 0.3f),
        LooseKind.ScratchedTooth or LooseKind.IceTusk => (TouchStuff.Shell, 0.8f),
        LooseKind.LongFeather => (TouchStuff.Thatch, 0.05f),
        LooseKind.PulleyBlock => (TouchStuff.Oak, 1.2f),
        LooseKind.HorseShoe => (TouchStuff.Iron, 0.4f),
        LooseKind.Parcel => (TouchStuff.Cloth, 5f),
        LooseKind.RackPoles => (TouchStuff.Bamboo, 4f),
        LooseKind.Lamp => (TouchStuff.Iron, 1.1f),
        LooseKind.Mould => (TouchStuff.Oak, 0.4f),
        LooseKind.Resin => (TouchStuff.Stone, 0.4f),
        LooseKind.Fish => (TouchStuff.Flesh, 1.3f),
        LooseKind.Torch => (TouchStuff.Oak, 0.6f),
        LooseKind.LidLamp => (TouchStuff.Clay, 1.1f),
        LooseKind.Coconut => (TouchStuff.Oak, 1.5f),
        LooseKind.Hook or LooseKind.Oar => (TouchStuff.Oak, 3f),
        LooseKind.Log or LooseKind.Mast or LooseKind.Timber => (TouchStuff.Oak, 60f),
        LooseKind.CarvedTern or LooseKind.WarningStick or LooseKind.NameBoard or LooseKind.MarkedBark or LooseKind.KnottedWay => (TouchStuff.Oak, 0.5f),
        LooseKind.Bucket => (TouchStuff.Oak, 1.6f),
        LooseKind.Basket => (TouchStuff.Thatch, 0.8f),
        LooseKind.Egg => (TouchStuff.Shell, 0.1f),
        LooseKind.ShellString => (TouchStuff.Shell, 0.3f),
        LooseKind.RopeFid => (TouchStuff.Shell, 0.5f),
        LooseKind.MarkPole => (TouchStuff.Oak, LeadingMarks.PoleMass),
        LooseKind.MarkStone => (TouchStuff.Stone, LeadingMarks.StoneMass),
        LooseKind.CountCord => (TouchStuff.Rope, 0.2f),
        _ => (TouchStuff.Oak, 1f),
    };
}
