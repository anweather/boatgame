using System;
using System.Collections.Generic;
using System.IO;

// The recipe of a castle town (#1824): one lord's castle over the ocean, his road down to the ships, and the town that grew along it. Every value with its default, what it is and its bounds (Held); laid by RecipeFields. Lines are lists of east and north, in metres.
public sealed class CastleRecipe
{
    [Held("the recipe's own short name")] public string kind = "castle";
    [Held("the town's name")] public string name = "";
    [Held("which small differences it gets", 0, 1000000)] public int seed = 1;
    [Held("how its people build on their ground, in one line")] public string line = "";
    [Held("the island before anybody came")] public CastleLandRecipe land = new();
    [Held("the castle and its wall")] public CastleHoldRecipe castle = new();
    [Held("the town and its wall")] public CastleTownRecipe town = new();
    [Held("the part by the water")] public CastleDocksRecipe docks = new();
    [Held("the streets, each with its reason")] public CastleWayRecipe[] ways = Array.Empty<CastleWayRecipe>();
    [Held("the open places")] public CastleSquareRecipe[] squares = Array.Empty<CastleSquareRecipe>();
    [Held("the alleys behind and under the houses", -1000, 1000)] public float[][] alleys = Array.Empty<float[]>();
    [Held("the parts of the town, each with its reason")] public CastlePartRecipe[] parts = Array.Empty<CastlePartRecipe>();

    public const string Folder = "CastleRecipes";

    public static CastleRecipe Of(string text, string file = "the recipe")
    {
        var wrong = new List<string>();
        var recipe = new CastleRecipe();
        try
        {
            if (new RecipeText(text).Whole().of is Dictionary<string, RecipeText.Node> said) RecipeFields.Laid(recipe, said, "", wrong);
            else wrong.Add("line 1: a recipe begins with {");
        }
        catch (FormatException broken)
        {
            wrong.Add(broken.Message);
        }
        if (wrong.Count == 0) Checked(recipe, wrong);
        return wrong.Count == 0 ? recipe : throw new RecipeMistake(file, wrong);
    }

    static void Checked(CastleRecipe r, List<string> wrong)
    {
        void Line(string name, float[] line, int least)
        {
            if (line.Length % 2 != 0 || line.Length < least * 2) wrong.Add($"\"{name}\" wants pairs of east and north, {least} or more of them");
        }
        Line("land.coast", r.land.coast, 8);
        Line("land.climb", r.land.climb, 2);
        Line("land.stream", r.land.stream, 2);
        Line("castle.wall", r.castle.wall, 4);
        Line("town.wall", r.town.wall, 4);
        foreach (var way in r.ways)
        {
            Line(way.name, way.line, 2);
            if (string.IsNullOrWhiteSpace(way.why)) wrong.Add($"\"ways\": {way.name} does not say why it lies there");
        }
        foreach (var alley in r.alleys) Line("alleys", alley, 2);
        foreach (var part in r.parts)
            if (part.paint.Length != 3 || part.at.Length != 2 || string.IsNullOrWhiteSpace(part.why)) wrong.Add($"\"parts\": {part.name} wants its place, its reason and a paint of three numbers");
        foreach (var gate in r.town.gates)
            if (gate.side >= r.town.wall.Length / 2 - 1) wrong.Add($"\"town.gates\": {gate.name} stands on side {gate.side}, and the wall has {r.town.wall.Length / 2 - 1}");
    }

    public static CastleRecipe Kept(string kind)
    {
        foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            for (var up = new DirectoryInfo(start); up != null; up = up.Parent)
            {
                string file = Path.Combine(up.FullName, "unity/Assets/Resources", Folder, kind + ".json");
                if (File.Exists(file)) return Of(File.ReadAllText(file), kind + ".json");
            }
        throw new FileNotFoundException($"no recipe {kind}.json in Resources/{Folder}");
    }
}

public sealed class CastleLandRecipe
{
    [Held("the shore, against the clock from the cliff's south end", -1000, 1000)] public float[] coast = Array.Empty<float>();
    [Held("how high the land lies from west to east: east, height", -1000, 1000)] public float[] climb = Array.Empty<float>();
    [Held("how broad the cliff's face is from its foot to its brow", 4, 60)] public float cliff = 12f;
    [Held("the stream's valley from the heights to the bay", -1000, 1000)] public float[] stream = Array.Empty<float>();
}

public sealed class CastleHoldRecipe
{
    [Held("the middle of the great house", -1000, 1000)] public float[] at = { 0f, 0f };
    [Held("how high its ground lies", 10, 200)] public float ground = 70f;
    [Held("its wall, from the cliff round to the cliff", -1000, 1000)] public float[] wall = Array.Empty<float>();
    [Held("which corner of its wall is the gate", 1, 100)] public int gate = 1;
    [Held("how high the wall walk lies over the ground inside", 6, 16)] public float high = 10f;
    [Held("how thick the wall is", 2, 5)] public float thick = 3f;
    [Held("how broad the ditch is", 6, 20)] public float ditch = 12f;
    [Held("how deep the ditch is cut", 4, 16)] public float deep = 9f;
}

public sealed class CastleTownRecipe
{
    [Held("how many homes it wants", 40, 400)] public int homes = 130;
    [Held("its wall, from the castle's wall round to the castle's wall", -1000, 1000)] public float[] wall = Array.Empty<float>();
    [Held("its gates")] public CastleGateRecipe[] gates = Array.Empty<CastleGateRecipe>();
    [Held("how high the wall walk lies over the ground", 5, 12)] public float high = 8f;
    [Held("how thick the wall is", 1.6f, 4)] public float thick = 2.5f;
    [Held("how broad the moat or ditch is", 5, 20)] public float ditch = 9f;
    [Held("how deep the dry ditch is", 2, 10)] public float deep = 4f;
    [Held("how high the moat's water lies", 1, 100)] public float water = 12f;
}

public sealed class CastleGateRecipe
{
    [Held("the gate's name")] public string name = "";
    [Held("which side of the wall it stands in the middle of", 0, 200)] public int side = 0;
    [Held("whether water lies before it")] public bool wet = false;
    [Held("why it is there")] public string why = "";
}

public sealed class CastleDocksRecipe
{
    [Held("the light wall to the north and along the water", -1000, 1000)] public float[] wall = Array.Empty<float>();
    [Held("the light wall to the south", -1000, 1000)] public float[] south = Array.Empty<float>();
    [Held("the boats' basin: its two corners", -1000, 1000)] public float[] basin = Array.Empty<float>();
    [Held("how far north the water gate stands", -1000, 1000)] public float watergate = 0f;
    [Held("the open quay", -1000, 1000)] public float[] quay = Array.Empty<float>();
}

public sealed class CastleWayRecipe
{
    [Held("the street's name")] public string name = "";
    [Held("half its width", 1, 10)] public float half = 3f;
    [Held("main or side")] public string rank = "side";
    [Held("why it lies there")] public string why = "";
    [Held("where it runs", -1000, 1000)] public float[] line = Array.Empty<float>();
}

public sealed class CastleSquareRecipe
{
    [Held("the square's name")] public string name = "";
    [Held("its outline", -1000, 1000)] public float[] ring = Array.Empty<float>();
    [Held("what it is laid with")] public string paving = "setts";
}

public sealed class CastlePartRecipe
{
    [Held("the part's name")] public string name = "";
    [Held("its middle", -1000, 1000)] public float[] at = Array.Empty<float>();
    [Held("how far it reaches", 10, 400)] public float wide = 60f;
    [Held("its colour on the plan", 0, 1)] public float[] paint = Array.Empty<float>();
    [Held("why it lies there")] public string why = "";
}
