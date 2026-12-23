using UnityEngine;

// What grows, lies and stands on an ordinary island with -island-plants on (#202): each kind of plant, deadfall and stone the planting lays (IslandPlanting) and IslandPlantShapes gives its shapes; and one of them where it stands: its foot from the island's middle, its size (1 as its shape is made), its turn, which of its kind's shapes it is and its trunk's radius (0 for none).
public enum IslandPlant
{
    Oak,
    Hawthorn,
    Gorse,
    Bracken,
    MeadowGrass,
    Poppy,
    Daisy,
    Bluebell,
    Foxglove,
    Vane,
    Anthill,
    Bough,
    Sarsen,
    Flint,
    Marram,
    SeaKale,
    UmbrellaThorn,
    JarTree,
    Thornbush,
    Candelabra,
    Aloe,
    DryGrass,
    Stoneflower,
    Tumbleweed,
    DeadThorn,
    RedStones,
    Tussock,
    TreeMallow,
    Cradle,
    Thrift,
    ScurvyGrass,
    Burrow,
    WhiteStones,
    RedPine,
    Birch,
    Heather,
    Bilberry,
    CottonGrass,
    MossCushion,
    MossLog,
    GreyStones,
    Lampbell,
    FanTree,
    Hibiscus,
    Taro,
    SpiderLily,
    Husks,
    Raincup,
    ButtressTree,
    BrowsedTree,
    TreeFern,
    Orchid,
    CloudHarp,
    StiltTree,
    Nipa,
    BreathingRoots,
    TideLily,
    ColumnStumps,
    CinderStones,
    FireLily,
    Cairn,
    StepLog,
    LaidBranch,
}

public struct PlantedPiece
{
    public IslandPlant kind;
    public byte shape;
    public Vector3 at;
    public float size, high, turn, stem;
    public Vector3 up;

    public Vector2 Local => new Vector2(at.x, at.z);
}
