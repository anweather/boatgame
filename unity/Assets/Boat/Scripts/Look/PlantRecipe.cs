using UnityEngine;

// A plant kind's recipe in the plant kit (F60; docs/design/studies/island-flora/): its form (crown, trunk, branching, leaf size and shape, clump habit), its height range, the zone of the island it grows in and where in that zone, and the variation a plant of it is made in (young, old, flowering, wind-combed) as plain numbers a picture or a mesh reads; its colours are the material library's FloraPalette.
public enum PlantCrown { Feather, Dome, Umbrella, Tiers, Column, Candelabra, Haze, Mound, Tuft, Paddles, Vase, Fronds, Tussock, Mat, Crust, Ribbons }

public enum PlantTrunk { None, Single, Leaning, Forked, Stilted, Buttressed, Canes, FalseStem, Gnarled, Runners }

public enum LeafShape { Feather, Oval, Spoon, Heart, Lobed, Strap, Paddle, Needle, Pinnate, Blade, Hoof, Fleshy, Tiny, Scale }

public enum FloraHabit { Lone, Grove, Hedge, Clump, Row, Mat, Meadow, Perched, Scatter }

public enum FloraZone { Deep, ReefFlat, Beach, Strand, SaltScrub, VillageGardens, Lowland, StreamBank, DrySlope, Hilltop }

public enum PlantVariation { Young, Old, Flowering, WindCombed }

public sealed class PlantRecipe
{
    public FloraKind kind;
    public PlantCrown crown;
    public PlantTrunk trunk;
    public int branches;
    public float spread;
    public float leafLong, leafWide;
    public LeafShape leaf;
    public FloraHabit habit;
    public int stemsFrom = 1, stemsTo = 1;
    public float heightFrom, heightTo;
    public float crownShare;
    public float crownDeep;
    public FloraZone zone;
    public FloraZone[] also = new FloraZone[0];
    public float bandFrom, bandTo = 1f;
    public string where = "";
    public bool onHome = true;
    public float flowerShare, fruitShare, deadShare, newShare, undersideShare = 0.15f;
    public float lean;

    public float Middle => (heightFrom + heightTo) * 0.5f;

    public bool Blooms => FloraPalette.Of(kind).Flowers || FloraPalette.Of(kind).Fruits;

    public bool InBand(FloraZone z, float across) => z == zone ? across >= bandFrom && across <= bandTo : System.Array.IndexOf(also, z) >= 0;
}

public sealed class PlantShape
{
    public PlantRecipe recipe;
    public PlantVariation variation;
    public float height, crownWide, crownDeep, lean, comb, leafScale;
    public float flowerShare, fruitShare, deadShare, newShare, undersideShare;
    public int stems, branches;

    public FloraKind Kind => recipe.kind;
}
