using UnityEngine;

// The shapes of what grows, lies and stands on an ordinary island (#202), from numbers alone (PlantBrush), each at three levels: whole near the eye, low in the middle and far; at size 1 in metres, its foot at the origin, a combed one leaning toward +z. How far each level shows is LevelsOf's.
public static partial class IslandPlantShapes
{
    public enum Level { Whole, Low, Far }

    public struct Levels
    {
        public float whole, low, far;
        public bool shadow;

        public float To(Level l) => l == Level.Whole ? whole : l == Level.Low ? low : far;
    }

    static readonly Levels Tree = new Levels { whole = 24f, low = 210f, far = 1500f, shadow = true };
    static readonly Levels Small = new Levels { whole = 26f, low = 170f, far = 900f, shadow = true };
    static readonly Levels Shrub = new Levels { whole = 22f, low = 120f, far = 520f, shadow = true };
    static readonly Levels Herb = new Levels { whole = 13f, low = 60f, far = 260f };
    static readonly Levels Carpet = new Levels { whole = 9f, low = 40f, far = 170f };
    static readonly Levels Stone = new Levels { whole = 40f, low = 160f, far = 500f, shadow = true };

    public static Levels LevelsOf(IslandPlant k) => k switch
    {
        IslandPlant.Oak => Tree,
        IslandPlant.Hawthorn => Small,
        IslandPlant.Gorse => Shrub,
        IslandPlant.Bough => Shrub,
        IslandPlant.Sarsen => Stone,
        IslandPlant.Tussock => Herb,
        IslandPlant.TreeMallow => Small,
        IslandPlant.Cradle => Herb,
        IslandPlant.Burrow => Herb,
        IslandPlant.WhiteStones => Stone,
        IslandPlant.RedPine => Tree,
        IslandPlant.Birch => Tree,
        IslandPlant.MossLog => Shrub,
        IslandPlant.GreyStones => Stone,
        IslandPlant.Lampbell => Herb,
        IslandPlant.UmbrellaThorn => Tree,
        IslandPlant.JarTree => Tree,
        IslandPlant.DeadThorn => Small,
        IslandPlant.Candelabra => Small,
        IslandPlant.Thornbush => Shrub,
        IslandPlant.Aloe => Herb,
        IslandPlant.Tumbleweed => Herb,
        IslandPlant.Vane => new Levels { whole = 24f, low = 80f, far = 260f, shadow = true },
        IslandPlant.Bracken => Herb,
        IslandPlant.Foxglove => Herb,
        IslandPlant.Anthill => Herb,
        IslandPlant.Marram => Herb,
        IslandPlant.SeaKale => Herb,
        IslandPlant.Flint => Carpet,
        _ => Carpet,
    };

    public static float ReachOf(IslandPlant k) => LevelsOf(k).far >= Tree.far ? 7f : LevelsOf(k).far >= Small.far ? 4f : 2.5f;

    public static int ShapesOf(IslandPlant k) => k switch
    {
        IslandPlant.Oak => 3,
        IslandPlant.Sarsen => 3,
        IslandPlant.MeadowGrass => 3,
        _ => 2,
    };

    public static ForestShapes.Shape Make(IslandPlant k, int shape, Level level) => k switch
    {
        IslandPlant.Oak => Oak(shape, level),
        IslandPlant.Hawthorn => Hawthorn(shape, level),
        IslandPlant.Gorse => Gorse(shape, level),
        IslandPlant.Bracken => Bracken(shape, level),
        IslandPlant.MeadowGrass => MeadowGrass(shape, level),
        IslandPlant.Poppy => Flowers(shape, level, PoppyLook),
        IslandPlant.Daisy => Flowers(shape, level, DaisyLook),
        IslandPlant.Bluebell => Bluebell(shape, level),
        IslandPlant.Foxglove => Foxglove(shape, level),
        IslandPlant.Vane => Vane(shape, level),
        IslandPlant.Anthill => Anthill(shape, level),
        IslandPlant.Bough => Bough(shape, level),
        IslandPlant.Sarsen => Sarsen(shape, level),
        IslandPlant.Marram => Marram(shape, level),
        IslandPlant.Tussock => Tussock(shape, level),
        IslandPlant.TreeMallow => TreeMallow(shape, level),
        IslandPlant.Cradle => Cradle(shape, level),
        IslandPlant.Thrift => Thrift(shape, level),
        IslandPlant.ScurvyGrass => ScurvyGrass(shape, level),
        IslandPlant.Burrow => Burrow(shape, level),
        IslandPlant.WhiteStones => WhiteStones(shape, level),
        IslandPlant.RedPine => RedPine(shape, level),
        IslandPlant.Birch => Birch(shape, level),
        IslandPlant.Heather => Heather(shape, level),
        IslandPlant.Bilberry => Bilberry(shape, level),
        IslandPlant.CottonGrass => CottonGrass(shape, level),
        IslandPlant.MossCushion => MossCushion(shape, level),
        IslandPlant.MossLog => MossLog(shape, level),
        IslandPlant.GreyStones => GreyStones(shape, level),
        IslandPlant.Lampbell => Lampbell(shape, level),
        IslandPlant.UmbrellaThorn => UmbrellaThorn(shape, level),
        IslandPlant.JarTree => JarTree(shape, level),
        IslandPlant.Thornbush => Thornbush(shape, level),
        IslandPlant.Candelabra => Candelabra(shape, level),
        IslandPlant.Aloe => Aloe(shape, level),
        IslandPlant.DryGrass => DryGrass(shape, level),
        IslandPlant.Stoneflower => Stoneflower(shape, level),
        IslandPlant.Tumbleweed => Tumbleweed(shape, level),
        IslandPlant.DeadThorn => DeadThorn(shape, level),
        IslandPlant.RedStones => RedStones(shape, level),
        IslandPlant.SeaKale => SeaKale(shape, level),
        _ => Flint(shape, level),
    };

    static int By(Level l, int whole, int low, int far) => l == Level.Whole ? whole : l == Level.Low ? low : far;

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
}
