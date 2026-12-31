using System.Collections.Generic;
using UnityEngine;

// The things on the crew's wall as one shape a look (-our-shelf, OurShelfShown): while nobody has one in the hand they are drawn together and not each by itself, so forty of them cost what their looks do. Which kinds can be (Together: those whose shape is parts or a found thing's recipe; what burns, a lamp and what is a pole or a tub stays its own), and all of them laid where they rest (Of), in the wall's own frame.
public static class ShelfThings
{
    public sealed class Laid
    {
        public readonly Dictionary<string, List<BuiltParts.Part>> parts = new();
        public readonly KitMesh found = KitMesh.Made();
        public int things;

        public int Draws
        {
            get
            {
                int n = 0;
                foreach (var (paint, list) in parts) n += paint == "" ? PartsMesh.Build(list).Count : 1;
                foreach (var s in found.skins) n += s.Triangles > 0 ? 1 : 0;
                return n;
            }
        }
    }

    static List<BuiltParts.Part> PartsOf(LooseKind kind) => kind switch
    {
        > LooseKind.ShoreStone and <= LooseKind.IceTusk => null,
        LooseKind.Hat or LooseKind.BrokenMast or LooseKind.ShoreStone => HomeFinds.Of(kind),
        LooseKind.Coconut => CarriedParts.Coconut(CarriedParts.NutSize),
        LooseKind.Resin => CarriedParts.ResinLump(Haul.ResinSize),
        LooseKind.Parcel => CarriedParts.Parcel(),
        LooseKind.Cloth => CarriedParts.SailRoll(CarriedParts.ClothThick, CarriedParts.ClothLong),
        LooseKind.OldSail or LooseKind.WovenSail => CarriedParts.SailRoll(LooseSizes.SailThick, LooseSizes.SailLong),
        LooseKind.Flax => CarriedParts.FlaxBundle(Flax.BundleThick, Flax.BundleThick * 0.8f, Flax.BundleLength),
        LooseKind.BlueKite => CarriedParts.KiteReel(),
        LooseKind.SaltCake => CarriedParts.SaltCake(),
        LooseKind.Basket => CarriedParts.Basket(Pails.BasketWide, Pails.BasketHigh),
        LooseKind.Egg => CarriedParts.Egg(Pails.EggLong, Pails.EggWide),
        LooseKind.RaftMat => CarriedParts.MatRoll(CarriedParts.MatLong),
        LooseKind.RackPoles => CarriedParts.RackPoles(CarriedParts.BundleLong),
        LooseKind.ShelterRoll => CarriedParts.ShelterRoll(CarriedParts.BundleLong),
        _ => null,
    };

    public static bool Together(LooseKind kind) => FoundThings.Is(kind) || HomeFinds.FarOf(kind) != FarFind.None || PartsOf(kind) != null;

    public static string PaintOf(LooseKind kind, float mark) => kind == LooseKind.ShoreStone ? HomeFinds.LookOf(HomeFinds.StoneBy(mark)) : "";

    public static Laid Of(IReadOnlyList<(ShelfRest rest, float mark)> resting)
    {
        var laid = new Laid();
        foreach (var (rest, mark) in resting)
        {
            if (!Together(rest.kind)) continue;
            laid.things++;
            if (HomeFinds.FarOf(rest.kind) is not FarFind.None and var far)
            {
                laid.found.Add(FarFindPieces.Of(far), rest.at - rest.turn * (Vector3.up * FarFindPieces.Over), rest.turn);
                continue;
            }
            if (FoundThings.Is(rest.kind))
            {
                laid.found.Add(FindPieces.Of(FoundThings.FindOf(rest.kind)), rest.at - rest.turn * (Vector3.up * FindPieces.Over), rest.turn);
                continue;
            }
            string paint = PaintOf(rest.kind, mark);
            if (!laid.parts.TryGetValue(paint, out var into)) laid.parts[paint] = into = new List<BuiltParts.Part>();
            foreach (var p in PartsOf(rest.kind)) into.Add(new BuiltParts.Part(p.kind, p.look, p.shape, rest.at + rest.turn * p.at, p.size, rest.turn * p.turn, p.owner));
        }
        return laid;
    }
}
