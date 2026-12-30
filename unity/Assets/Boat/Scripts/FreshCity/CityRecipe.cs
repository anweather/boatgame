using System;
using System.Collections.Generic;

// A city's recipe (#1794): all that makes one kind of city itself, as plain data the planner reads at every step. Each value has a default and says in plain words what it is and between what it may lie; a recipe's file (Resources/CityRecipes/<kind>.json) says only what differs. How a file is read and what is said of a mistake in it: RecipeRead.
public enum LevelledBy { Earth, Boards, Dikes, Ropes, Footings }

public enum RowsOn { Both, Uphill }

public enum WayBy { Cart, Stair, Spine }

public sealed class LandRecipe
{
    [Held("the island's kind, a biome's id")] public string biome = "downs";
    [Held("the shape of its hills")] public Landform form = Landform.Rolling;
    [Held("how large an island")] public IslandScale scale = IslandScale.Large;
    [Held("the lowest its highest hill may be, m", 0f, 400f)] public float leastPeak = 50f;
    [Held("the highest its highest hill may be, m", 1f, 600f)] public float mostPeak = 600f;
    [Held("its least radius, m", 200f, 900f)] public float leastRadius = 520f;
    [Held("how long water wears it, years", 0f, 200000f)] public int years = 25000;
    [Held("the ground a stream needs behind it, m2", 1000f, 1000000f)] public float leastStream = 14000f;
    [Held("how deep the water stands over the flats before its shore, m; 0 leaves the shore as made", 0f, 4f)] public float flats;
    [Held("how many great whales lay dead on its shores before the people", 0f, 12f)] public int whales;
    [Held("how many great caps stood on it before the people at the most", 0f, 500f)] public int caps;
    [Held("the seeds of islands known to take it in the game, tried in turn and no others; none named: all of the list", 0f, 1000000f)] public int[] stands = Array.Empty<int>();
    [Held("the same with -life-first, whose plan is another; none named: as without", 0f, 1000000f)] public int[] standsAlive = Array.Empty<int>();
    [Held("how far out those flats reach, m", 0f, 600f)] public float flatsTo = 260f;
    [Held("how steep the island goes up from the sea on every side, rise over run; 0 leaves its hills as made", 0f, 3f)] public float face;
    [Held("how high that face goes, m", 10f, 200f)] public float brow = 60f;
    [Held("how broad the ground is at its foot, m", 5f, 120f)] public float foot = 32f;
    [Held("whether its ground is the body that sleeps in the sea")] public bool body;

    public bool DirtStays { get; set; }
}

public sealed class ReadRecipe
{
    [Held("water a ship can lie in, m", 1f, 12f)] public float shipDeep = 4.5f;
    [Held("the farthest a harbour is dredged, m", 0f, 600f)] public float longestDredge = 70f;
    [Held("ground as steep as this still counts as easy, rise over run", 0f, 1f)] public float gentle = 0.1f;
    [Held("the steepest ground people build on, rise over run", 0.05f, 3f)] public float steep = 0.32f;
    [Held("how high over the sea a storm still reaches, m", -3f, 5f)] public float seaFlood = 1.7f;
    [Held("the highest ground behind a harbour that counts for it, m", 5f, 300f)] public float highest = 34f;
}

public sealed class ClimbRecipe
{
    [Held("how much a walk minds a slope: the dearer, the more the ways go round", 0f, 400f)] public float minds = 90f;
    [Held("from what slope it minds it much more, rise over run", 0f, 1f)] public float steepFrom = 0.16f;
    [Held("how much more", 0f, 400f)] public float steepMinds = 30f;
}

public sealed class DistrictRecipe
{
    [Held("which part of a city it is")] public string kind;
    [Held("why it lies there; words in braces are told from the land")] public string why;
    [Held("why, where there is no ford")] public string whyNoFord;
    [Held("how far it spreads before another takes over, m", 5f, 400f)] public float reach = 60f;
    [Held("when it was built: the larger, the later", 0f, 100f)] public float before;
    [Held("how far its houses stand apart, m", 0f, 30f)] public float apart;
    [Held("how much ground it wants, m2", 0f, 60000f)] public float wants = 5000f;
    [Held("how many homes it has; the old core counts for the market, the landing and the great house too", 0f, 400f)] public int homes;
    [Held("its colour on the map, three numbers", 0f, 1f)] public float[] paint = { 0.6f, 0.6f, 0.6f };
}

public sealed class SquareRecipe
{
    [Held("its shape: round, oblong, wedge, flight, basin or yard")] public string shape = SquareForm.Round;
    [Held("how long it is, m; round asks for none", 0f, 90f)] public float length = 30f;
    [Held("how wide it is, m", 0f, 60f)] public float wide = 22f;
    [Held("a wedge's narrow end, m", 0f, 40f)] public float narrow = 8f;
    [Held("how much a wedge may fall along its length, rise over run", 0f, 0.12f)] public float falls = 0.05f;
    [Held("how deep each step of a flight is, m", 3f, 14f)] public float tread = 6f;
    [Held("how broad the decks round a basin's water are, m", 2f, 14f)] public float deck = 6f;
}

public sealed class MarketRecipe
{
    [Held("its shape")] public SquareRecipe square = new();
    [Held("the least from the landing, m", 0f, 400f)] public float least = 92f;
    [Held("the most from the landing, m", 20f, 500f)] public float most = 180f;
    [Held("its half width, m", 6f, 40f)] public float radius = 19f;
    [Held("how much it wants level ground", 0f, 400f)] public float level = 60f;
    [Held("how much it wants to stay dry", -400f, 400f)] public float dry = 200f;
    [Held("how much it wants water rafts can come by", 0f, 400f)] public float water;
    [Held("what stands in its middle, a type of the city's kit, if anything")] public string middle;
    [Held("how wide and deep that is, m", 2f, 20f)] public float middleWide = 10f;
    [Held("whether the kit's market hall stands in it")] public bool hall = true;
}

public sealed class GreatRecipe
{
    [Held("its court's shape")] public SquareRecipe square = new();
    [Held("the great building, a type of the city's kit")] public string type;
    [Held("what its court is called")] public string court = "the great court";
    [Held("its width, m", 4f, 40f)] public float wide = 14f;
    [Held("its depths to try, the deepest first, m", 3f, 80f)] public float[] deeps = { 24f };
    [Held("its court's half width, m", 4f, 40f)] public float radius = 15f;
    [Held("the least from the market, m", 0f, 400f)] public float least = 105f;
    [Held("the most from the market, m", 20f, 500f)] public float most = 230f;
    [Held("whether nobody lives beside it")] public bool alone;
    [Held("how much it wants to be seen", 0f, 20f)] public float seen = 2.2f;
    [Held("how much it wants a ridge", 0f, 10f)] public float ridge = 0.3f;
    [Held("how much it wants height, each metre over the market", 0f, 5f)] public float height = 0.11f;
    [Held("the height past which more is no better, m", 0f, 300f)] public float heightMost = 22f;
    [Held("how much it wants level ground", 0f, 20f)] public float level = 1.3f;
    [Held("how much its front wants to look at the market", 0f, 60f)] public float faces = 2.5f;
    [Held("how much it minds the walk, each metre", 0f, 1f)] public float near = 0.004f;
}

public sealed class WayRecipe
{
    [Held("whether it is only laid where life came before the city")] public bool afterLife;
    [Held("the street's name")] public string name;
    [Held("the place it starts at")] public string from;
    [Held("the place it goes to")] public string to;
    [Held("why it is there")] public string why;
    [Held("why, where it runs into the market on its way")] public string whyByMarket;
    [Held("whether it is one of the few main ways")] public bool main;
    [Held("whether carts go by it, it climbs by stairs, or it runs up a great spine")] public WayBy by = WayBy.Cart;
}

public sealed class GroundRecipe
{
    [Held("what people level with: earth and walls, boards on posts, dikes raised on the flats, or nothing at all: everything lashed to ropes over the ground as it lies, or each house on footings of its own")] public LevelledBy by = LevelledBy.Earth;
    [Held("whether what stands behind a cut is the living rock, which needs no wall and no ledges")] public bool rock;
    [Held("on which side of a terrace's street its houses stand")] public RowsOn rows = RowsOn.Both;
    [Held("the highest wall or cut they build, m", 0.5f, 16f)] public float wallHigh = 2.6f;
    [Held("the highest in the old core, where ground is dear, m", 0.5f, 16f)] public float coreWallHigh = 4f;
    [Held("the most earth moved for a house where rows stand wall to wall, m", 0.3f, 16f)] public float corePad = 2.5f;
    [Held("the most earth moved for a house in the old core, m", 0.3f, 16f)] public float densePad = 3.6f;
    [Held("the most earth moved for a green, m", 0.3f, 16f)] public float greenPad = 1.9f;
    [Held("how deep a strip is levelled beside a street, m", 5f, 30f)] public float houseDeep = 13.5f;
    [Held("the least depth worth levelling, m", 3f, 30f)] public float leastDeep = 7.9f;
    [Held("the share of a street that must take houses for it to be worth making", 0f, 1f)] public float worth = 0.42f;
    [Held("the steepest a cart is asked to go, rise over run", 0.02f, 0.5f)] public float cartGrade = 0.1f;
    [Held("the steepest a lesser street is made", 0.02f, 0.6f)] public float sideGrade = 0.13f;
    [Held("the steepest a street of stairs is made", 0.1f, 0.9f)] public float stairGrade = 0.55f;
    [Held("the steepest a terrace's street is made", 0f, 0.3f)] public float terraceGrade = 0.045f;
    [Held("how high the boards lie over the sea, m; asked only of boards", 0.5f, 6f)] public float boardsHigh = 0.7f;
}

public sealed class AboveRecipe
{
    [Held("how high over a stem's foot its deck lies at the least, m; 0 for no second level", 0f, 20f)] public float least;
    [Held("how high at the most, m", 5f, 25f)] public float most = 13f;
    [Held("how broad a deck is, m", 1.4f, 6f)] public float wide = 2.7f;
    [Held("the longest bridge between two decks, m", 10f, 60f)] public float longest = 34f;
    [Held("the farthest from any deck to a stair down, m of walk", 20f, 200f)] public float stairWithin = 75f;
    [Held("how many rooms hang under the caps", 0f, 200f)] public int rooms = 40;
    [Held("the most round one stem", 1f, 10f)] public int roomsAStem = 5;
}

public sealed class TerraceRecipe
{
    [Held("how far apart streets lie where a row stands each side, m", 8f, 80f)] public float twoRows = 32f;
    [Held("how far apart where the slope lets shallower ones stand, m", 8f, 80f)] public float oneRow = 28f;
    [Held("how far apart in the old core, where they crowd, m", 8f, 80f)] public float coreRow = 21f;
    [Held("how high one gallery lies over the next in a face, m; 0 lays them by how far apart they lie", 0f, 40f)] public float storey;
    [Held("the slope over which that is so", 0f, 1f)] public float twoUnder = 0.115f;
    [Held("the steepest ground a terrace is cut in", 0.05f, 3f)] public float steepest = 0.25f;
    [Held("the steepest ground the old core still cuts one in", 0.05f, 3f)] public float coreSteepest = 0.4f;
    [Held("the shortest terrace worth making, m", 10f, 200f)] public float least = 34f;
    [Held("the longest before it ends, m", 40f, 600f)] public float longest = 230f;
    [Held("how near another it may come, a share of how far apart they lie", 0.3f, 1f)] public float joins = 0.62f;
    [Held("how much they climb where a ship sees them: metres of walk a metre of height is worth", 0f, 60f)] public float climbs;
    [Held("what such a street is called")] public string word = "Row";
    [Held("why they are there")] public string why = "along the hill, for a row of houses";
}

public sealed class StreetsRecipe
{
    [Held("a main way's half width, m", 0.8f, 10f)] public float mainHalf = 3.4f;
    [Held("a lesser way's half width, m", 0.8f, 8f)] public float sideHalf = 2.2f;
    [Held("a terrace street's half width, m", 0.8f, 8f)] public float rowHalf = 1.7f;
    [Held("a lane's half width, m", 0.5f, 5f)] public float laneHalf = 1.2f;
    [Held("how often a lane climbs from a street, m", 10f, 200f)] public float crossEvery = 46f;
    [Held("how far apart two such lanes are, m", 5f, 200f)] public float crossApart = 30f;
    [Held("the longest such lane, m", 10f, 200f)] public float crossMost = 62f;
    [Held("the shortest such lane, m", 2f, 60f)] public float crossLeast = 13f;
    [Held("the steepest a lane is laid", 0.1f, 0.9f)] public float steepest = 0.62f;
    [Held("from what slope a lane is steps", 0.05f, 0.6f)] public float stairsFrom = 0.2f;
    [Held("the farthest from any door to water, m", 20f, 400f)] public float waterWithin = 75f;
    [Held("what stands at a corner that no well was given, in turn")] public string[] corners = { "tree", "bench", "shrine" };
    [Held("what stands where the ground at a corner is too uneven for those")] public string unevenCorner = "bench";
}

public sealed class TradeRecipe
{
    [Held("the building, a type of the city's kit")] public string type;
    [Held("the district whose work it is")] public string near;
    [Held("its width, m; 0 takes the kit's", 0f, 60f)] public float wide;
    [Held("its depth, m; 0 takes the kit's", 0f, 60f)] public float deep;
    [Held("whether it stands with its feet in the water")] public bool wades;

    public BuildingRole Role { get; set; }
}

public sealed class HighRecipe
{
    [Held("what stands on the high ground, a type of the city's kit")] public string type;
    [Held("the district it is counted with")] public string near;
    [Held("the least from the market, m", 0f, 400f)] public float past = 110f;
    [Held("its width and depth, m", 2f, 30f)] public float wide = 12f;
}

public enum TownBy { Ford, Spring, Quarry, Shore, Pass, Channel, FirmGround }

public sealed class TownRecipe
{
    [Held("why it stands where it does")] public TownBy by = TownBy.Ford;
    [Held("the least from its city's market, m", 200f, 900f)] public float least = 300f;
    [Held("the most from its city's market, m", 250f, 1200f)] public float most = 620f;
    [Held("the least from the city's nearest house, m", 40f, 400f)] public float apart = 90f;
    [Held("how much level ground it wants round it, m", 30f, 160f)] public float room = 70f;
    [Held("what stands where it came to be, a thing of its kit")] public string thing;
    [Held("what growing thing its way out goes to, where life came before the city")] public Grows seeks = Grows.Nothing;
}

public sealed class HomeRecipe
{
    [Held("the house, a type of the city's kit")] public string type;
    [Held("its plot's width, m", 2f, 30f)] public float wide = 7f;
    [Held("its plot's depth, m", 2f, 30f)] public float deep = 12f;
    [Held("whether the poor live in it")] public bool poor;
}

public sealed class HomesRecipe
{
    [Held("the houses, the best first: the first that fits is built")] public HomeRecipe[] kinds = Array.Empty<HomeRecipe>();
    [Held("the lowest over the sea a home stands, m; 0 for anywhere dry", 0f, 60f)] public float above;
    [Held("the districts where only the poor's houses stand")] public string[] poorIn = Array.Empty<string>();
    [Held("whether the poor's kind of house stands in those districts alone")] public bool poorApart;
    [Held("the districts that get a green for the children")] public string[] greens = Array.Empty<string>();
    [Held("after how many houses a gap is left", 2f, 60f)] public int gapEvery = 5;
}

public sealed class ThingsRecipe
{
    [Held("what stands before the poor's doors")] public string[] poor = { "woodpile", "washing line", "water butt", "net rack", "handcart" };
    [Held("what stands before the others' doors")] public string[] doors = { "water butt", "bench", "woodpile", "handcart" };
    [Held("what lies along the shore")] public string[] shore = { "net rack", "boat drawn up", "fish rack", "boat drawn up", "net rack", "handcart" };
    [Held("what lies in the channels, where a city has them")] public string afloat;
    [Held("what lies empty among it")] public string empty;
    [Held("what stands on a dike nobody lives on: first the two for its stand, then what lies along it")] public string[] pans = { };
    [Held("what is stood along a drop, piece by piece")] public string edge;
    [Held("what stands at the end of a terrace over the drop")] public string end;
    [Held("how many stalls stand in the market, in rounds facing in", 0f, 40f)] public int stalls;
    [Held("what a stall is")] public string stall = "stall";
    [Held("what stands between the stalls and shades them")] public string shade;
    [Held("what is set down in heaps beside them")] public string heap;
    [Held("what a shrine is")] public string shrine = "sarsen";
    [Held("the garden's half width, m; 0 for none", 0f, 200f)] public float garden = 42f;
    [Held("the fields' half width, m; 0 for none", 0f, 300f)] public float field = 95f;
}

public sealed class EveningRecipe
{
    [Held("a lamp every so many metres on a main way", 4f, 100f)] public float lampMain = 15f;
    [Held("a lamp every so many metres on a side street", 4f, 100f)] public float lampSide = 24f;
    [Held("the hour its evening pictures are taken", 15f, 23f)] public float hour = 18.2f;
}

public sealed class CityRecipe
{
    [Held("the recipe's own short name")] public string kind;
    [Held("the city theme whose kit, people and paving it uses")] public string theme;
    [Held("the city's name")] public string name = "Wether";
    [Held("the seed it is made with when none is asked for", 1f, 1000000f)] public int seed = 18;
    [Held("its land")] public LandRecipe land = new();
    [Held("how its people read the land")] public ReadRecipe read = new();
    [Held("how they mind a climb")] public ClimbRecipe climb = new();
    [Held("the shape of its landing")] public SquareRecipe landing = new();
    [Held("its market")] public MarketRecipe market = new();
    [Held("its great building")] public GreatRecipe great = new();
    [Held("its districts, each with its reason")] public DistrictRecipe[] districts = Array.Empty<DistrictRecipe>();
    [Held("its main ways, the first trodden first")] public WayRecipe[] ways = Array.Empty<WayRecipe>();
    [Held("how they level the ground")] public GroundRecipe ground = new();
    [Held("its second level: decks round the stems, bridges, stairs and rooms over the streets")] public AboveRecipe above = new();
    [Held("its terraces")] public TerraceRecipe terraces = new();
    [Held("its streets")] public StreetsRecipe streets = new();
    [Held("its trades, the first placed first")] public TradeRecipe[] trades = Array.Empty<TradeRecipe>();
    [Held("what stands on its high ground, if anything")] public HighRecipe high;
    [Held("what makes it a town of a city and not a city; not said in a city's own recipe")] public TownRecipe town;
    [Held("its homes")] public HomesRecipe houses = new();
    [Held("what lies and stands about")] public ThingsRecipe things = new();
    [Held("its evening")] public EveningRecipe evening = new();
    [Held("the names its rows and lanes take in turn")] public string[] rowNames = Array.Empty<string>();

    public DistrictRecipe District(string of) => Array.Find(districts, d => d.kind == of);

    public int HomesIn(string of) => District(of)?.homes ?? 0;

    public int Homes
    {
        get
        {
            int sum = 0;
            foreach (var d in districts) sum += d.homes;
            return sum;
        }
    }

    public string RowName(int k, string word) => rowNames[k % rowNames.Length] + (k >= rowNames.Length ? " Upper" : "") + " " + word;

    public IEnumerable<string> TypesNamed()
    {
        yield return great.type;
        if (market.middle != null) yield return market.middle;
        foreach (var t in trades) yield return t.type;
        if (high != null) yield return high.type;
        foreach (var h in houses.kinds) yield return h.type;
    }
}
