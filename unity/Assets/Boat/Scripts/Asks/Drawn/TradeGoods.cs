using UnityEngine;

// Which loose thing a hand carries is which good of the asks' and the stalls' (#1560, #1564), both ways, and the raft's steps as the things they are carried to her as; a kind with no good just lies there. The ribbon a player ties is the kit's cloth nearest their own dye.
public static class TradeGoods
{
    public static string GoodOf(LooseKind kind) => kind switch
    {
        LooseKind.Coconut => AskPlaces.CoconutGood,
        LooseKind.Fish => AskPlaces.FishGood,
        LooseKind.Flax => AskPlaces.FlaxGood,
        LooseKind.Resin => AskPlaces.ResinGood,
        LooseKind.Parcel => Parcels.Good,
        _ => null,
    };

    public static string HandedOf(LooseKind kind) => kind == LooseKind.Torch ? Errands.TorchGood : GoodOf(kind);

    public static string StepOf(LooseKind kind) => kind switch
    {
        LooseKind.RaftMat => RaftEarned.MatGood,
        LooseKind.RackPoles => RaftEarned.RackGood,
        LooseKind.ShelterRoll => RaftEarned.ShelterGood,
        LooseKind.Lamp => RaftEarned.LampGood,
        _ => null,
    };

    public static LooseKind? KindOf(string good) => good switch
    {
        AskPlaces.CoconutGood => LooseKind.Coconut,
        AskPlaces.FishGood => LooseKind.Fish,
        AskPlaces.FlaxGood => LooseKind.Flax,
        AskPlaces.ResinGood => LooseKind.Resin,
        Parcels.Good => LooseKind.Parcel,
        HomeStall.Sail => LooseKind.WovenSail,
        RaftEarned.MatGood => LooseKind.RaftMat,
        RaftEarned.RackGood => LooseKind.RackPoles,
        RaftEarned.ShelterGood => LooseKind.ShelterRoll,
        _ => null,
    };

    static readonly string[] Ribbons = { CityLooks.Madder, CityLooks.Indigo, CityLooks.Saffron, CityLooks.LeafLight, CityLooks.FlaxBlue, CityLooks.Russet, CityLooks.Linen, CityLooks.OldRed };

    public static string RibbonOf(int player)
    {
        var dye = KitPalette.Dye(player);
        string best = Ribbons[0];
        float least = float.PositiveInfinity;
        foreach (string look in Ribbons)
        {
            var c = KitMesh.ColourOf(look);
            float off = (c.r - dye.r) * (c.r - dye.r) + (c.g - dye.g) * (c.g - dye.g) + (c.b - dye.b) * (c.b - dye.b);
            if (off >= least) continue;
            least = off;
            best = look;
        }
        return best;
    }
}
