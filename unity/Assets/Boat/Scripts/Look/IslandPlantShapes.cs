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
    static readonly Levels Wood = new Levels { whole = 20f, low = 130f, far = 2600f, shadow = true };
    static readonly Levels Great = new Levels { whole = 45f, low = 260f, far = 2600f, shadow = true };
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
        IslandPlant.FanTree => Tree,
        IslandPlant.Hibiscus => new Levels { whole = 14f, low = 110f, far = 520f, shadow = true },
        IslandPlant.Taro => Herb,
        IslandPlant.Raincup => Herb,
        IslandPlant.ButtressTree => Tree,
        IslandPlant.TreeFern => new Levels { whole = 11f, low = 110f, far = 900f, shadow = true },
        IslandPlant.CloudHarp => Shrub,
        IslandPlant.StiltTree => Tree,
        IslandPlant.Nipa => Small,
        IslandPlant.TideLily => Herb,
        IslandPlant.ColumnStumps => Stone,
        IslandPlant.CinderStones => Stone,
        IslandPlant.Cairn => Stone,
        IslandPlant.StepLog => Herb,
        IslandPlant.LaidBranch => Herb,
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
        IslandPlant.Breadfruit => Wood,
        IslandPlant.TallBreadfruit => Great,
        IslandPlant.Candlenut => Wood,
        IslandPlant.HillTree => Wood,
        IslandPlant.UncutTree => Great,
        IslandPlant.Ironwood => new Levels { whole = 22f, low = 130f, far = 2600f, shadow = true },
        IslandPlant.Pandanus => new Levels { whole = 18f, low = 110f, far = 1400f, shadow = true },
        IslandPlant.Bamboo => new Levels { whole = 20f, low = 130f, far = 2600f, shadow = true },
        IslandPlant.HillBush => new Levels { whole = 12f, low = 70f, far = 420f, shadow = true },
        IslandPlant.SwordGrass => new Levels { whole = 10f, low = 50f, far = 240f },
        IslandPlant.WoodFern => new Levels { whole = 9f, low = 42f, far = 120f },
        IslandPlant.Ginger => new Levels { whole = 11f, low = 50f, far = 150f },
        IslandPlant.SeatStone => Stone,
        IslandPlant.PickingPole => Shrub,
        IslandPlant.RowWater => new Levels { whole = 14f, low = 60f, far = 420f },
        IslandPlant.Bracken => Herb,
        IslandPlant.Foxglove => Herb,
        IslandPlant.Anthill => Herb,
        IslandPlant.Marram => Herb,
        IslandPlant.SeaKale => Herb,
        IslandPlant.Flint => Carpet,
        _ => Carpet,
    };

    public static float ReachOf(IslandPlant k) => k == IslandPlant.UncutTree ? 16f : LevelsOf(k).far >= Tree.far ? 12f : LevelsOf(k).far >= Small.far ? 5f : 3f;

    public static int ShapesOf(IslandPlant k) => k switch
    {
        IslandPlant.Oak => 3,
        IslandPlant.Sarsen => 3,
        IslandPlant.MeadowGrass => 3,
        IslandPlant.Breadfruit => 3,
        IslandPlant.Candlenut => 3,
        IslandPlant.HillTree => 5,
        IslandPlant.Ironwood => 3,
        IslandPlant.HillBush => 3,
        IslandPlant.SwordGrass => 3,
        IslandPlant.WoodFern => 3,
        IslandPlant.VergeFlower => 3,
        IslandPlant.TallBreadfruit => 1,
        IslandPlant.UncutTree => 1,
        IslandPlant.SeatStone => 1,
        IslandPlant.PickingPole => 1,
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
        IslandPlant.FanTree => FanTree(shape, level),
        IslandPlant.Hibiscus => Hibiscus(shape, level),
        IslandPlant.Taro => Taro(shape, level),
        IslandPlant.SpiderLily => SpiderLily(shape, level),
        IslandPlant.Husks => Husks(shape, level),
        IslandPlant.Raincup => Raincup(shape, level),
        IslandPlant.ButtressTree => ButtressTree(shape, level),
        IslandPlant.TreeFern => TreeFern(shape, level),
        IslandPlant.Orchid => Orchid(shape, level),
        IslandPlant.CloudHarp => CloudHarp(shape, level),
        IslandPlant.StiltTree => StiltTree(shape, level),
        IslandPlant.Nipa => Nipa(shape, level),
        IslandPlant.BreathingRoots => BreathingRoots(shape, level),
        IslandPlant.TideLily => TideLily(shape, level),
        IslandPlant.ColumnStumps => ColumnStumps(shape, level),
        IslandPlant.CinderStones => CinderStones(shape, level),
        IslandPlant.FireLily => FireLily(shape, level),
        IslandPlant.Cairn => Cairn(shape, level),
        IslandPlant.StepLog => StepLog(shape, level),
        IslandPlant.LaidBranch => LaidBranch(shape, level),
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
        IslandPlant.Breadfruit => Breadfruit(shape, level),
        IslandPlant.TallBreadfruit => TallBreadfruit(shape, level),
        IslandPlant.Candlenut => Candlenut(shape, level),
        IslandPlant.HillTree => HillTree(shape, level),
        IslandPlant.UncutTree => UncutTree(shape, level),
        IslandPlant.Ironwood => Ironwood(shape, level),
        IslandPlant.Pandanus => Pandanus(shape, level),
        IslandPlant.Bamboo => Bamboo(shape, level),
        IslandPlant.HillBush => HillBush(shape, level),
        IslandPlant.SwordGrass => SwordGrass(shape, level),
        IslandPlant.WoodFern => WoodFern(shape, level),
        IslandPlant.Ginger => Ginger(shape, level),
        IslandPlant.VergeFlower => VergeFlower(shape, level),
        IslandPlant.SeatStone => SeatStone(shape, level),
        IslandPlant.PickingPole => PickingPole(shape, level),
        IslandPlant.FallenFruit => FallenFruit(shape, level),
        IslandPlant.RowWater => RowWater(shape, level),
        _ => Flint(shape, level),
    };

    static int By(Level l, int whole, int low, int far) => l == Level.Whole ? whole : l == Level.Low ? low : far;

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
}
