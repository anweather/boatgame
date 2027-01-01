// What the peopled places hold in plain memory as the game keeps them once they are laid, with no Unity: the castle town's houses and people (`castle`), a great city of the world (`city`, every one of them, or `city <key>`), the ship the crew lives on (`ship`) and the great storm over home (`storm`). What Unity's side of each keeps by name is kept here by the same names; tools/start-weight/README.md.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static partial class Program
{
    static string Resource(string at) => Path.Combine(Root(), "unity/Assets/Resources", at);

    static (string, byte[])[] Bytes(string folder) => Directory.GetFiles(folder, "*.bytes").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f))).ToArray();

    static List<(string, string)> Recipes(string folder) => Directory.GetFiles(Resource(folder), "*.json").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileName(f), File.ReadAllText(f))).ToList();

    static Dictionary<string, object> TownHeld(CastleHanded.Isle isle)
    {
        var town = new CastleTown(isle.Plan);
        new CastlePaving(isle.Plan, town.mason).Lay();
        Said($"the castle town laid, {town.Faces.Count} faces");
        var pieces = new CastlePieces(town.Faces, isle.Plan);
        town = null;
        Said($"the castle town cut in {pieces.squares.Count} squares, its faces let go");
        var light = CastleLightKept.Read(File.ReadAllBytes(Resource(CastleLightKept.Folder + "/" + CastleLightKept.File + ".bytes")));
        Said("its rooms' light");
        string folk = Resource(CastleKept.Folder), people = Path.Combine(Root(), "unity/Assets/Boat/People");
        var read = new PeopleRead(File.ReadAllText(Path.Combine(folk, "people.txt")), "", Bytes(Path.Combine(people, "Moves")), Bytes(Path.Combine(folk, "Far")), Bytes(Path.Combine(folk, "Near")));
        Said("its people's files read");
        var kept = CastleKept.Read(File.ReadAllBytes(Path.Combine(folk, CastleKept.File + ".bytes")));
        var frames = PersonFrame.Read(File.ReadAllText(Path.Combine(folk, "bodies.txt")));
        var alive = new CastleAlive(1, kept.folk, isle.centre, read.rows, frames, 200f, 3, null, CastleGates.Spans(isle.Plan), Array.Empty<CastleAlive.Shut>());
        Said($"{alive.life.people.Count} people's day");
        var herd = new CastleHerd(kept.beasts, isle.Plan.ground.High, isle.centre, alive.life.seed, 3, alive.secondsAnHour);
        var acts = PersonActs.All.Concat(ActsAtArms.Rows().Select(a => PersonActs.Of(a.name))).ToList();
        var bakes = new Dictionary<string, CrowdBake>();
        foreach (var p in alive.life.people)
            if (!bakes.ContainsKey(p.row.model)) bakes[p.row.model] = new CrowdBake(p.frame, new PersonActing(read.moves), acts);
        Said($"their moves laid for {bakes.Count} builds");
        var packed = CrowdPacked.All(read.far, read.rows, alive.life.people.ConvertAll(p => p.row), true);
        Said("their far figures packed");
        if (stands)
        {
            foreach (var b in bakes.Values) b.Handed();
            Said("the town once it stands");
        }
        return new Dictionary<string, object> { ["the town's squares"] = pieces.squares, ["what stands in its rooms"] = pieces.within, ["what moves"] = pieces.moving, ["the pieces' looks and the rest"] = pieces, ["its rooms' light"] = light, ["its people's files"] = read, ["its people's day"] = alive, ["its people as kept"] = kept, ["its beasts"] = herd, ["its people's moves"] = bakes, ["its people's far figures"] = packed };
    }

    sealed class CityStands
    {
        public CityPlan plan;
        public IslandShape shape;
        public CityPaving paving;
        public CityBlocks blocks;
        public SquaresLaid squares;
        public CityUnderfoot underfoot;
        public StreetWeeds weeds;
        public CityFronts fronts;
        public ShipsLaid ships;
        public CityFurniture furniture;
        public CityCrowd crowd;
        public CityIndoorShapes indoors;
        public CityPacked people;
    }

    static void City(IslandWorld world, int seed, string only, bool walked)
    {
        LandFirst.By = new HulkCitiesFirst(new LandFirstCities(Recipes(CityRecipes.Folder), File.ReadAllText(Resource(CityRecipes.Folder + "/" + LandFirstCities.Chosen + ".txt")), CityRecipes.TownsKept()), Recipes(HulkRecipe.Folder));
        var made = MadeIslands.Use(world);
        var cities = made.PlacedIn(seed).Where(p => made.GrantOf(seed, p) == SiteGrant.City && (only == null || only == p.key.ToString())).OrderBy(p => p.key).ToList();
        Said($"the seas laid out, {cities.Count} great cities");
        foreach (var p in cities)
        {
            var (shape, sites) = made.SettledOf(seed, p);
            Said($"{p.key} {sites.city.name} of {sites.city.theme.id}: its island and its plan");
            var held = Laid(shape, sites.city);
            Said($"  laid, {held.blocks.kits.Count} buildings and things, {held.furniture?.tiles.Count} tiles of furniture");
            var town = TalkTowns.From(seed, p.key, sites.city, Vector2.zero);
            TalkTowns.Land(town, shape);
            held.crowd = new CityCrowd(new Folk(town));
            held.crowd.Day(3, null);
            Said($"  its {held.crowd.folk.people.Count} people's day");
            held.indoors = new CityIndoorShapes(held.blocks.kits.ConvertAll(k => new CityIndoors.Kit(k.recipe, k.corner, k.turn, k.mirrored, k.plot)), held.crowd.folk, held.crowd.town.ground);
            Said($"  its {held.indoors.leaves.Count} door leaves and {held.indoors.rooms.Count} furnished rooms");
            if (CityWardrobe.Of(sites.city.theme.kit) is { } wardrobe && File.Exists(Resource(CityWardrobe.Folder + "/" + wardrobe + ".bytes")))
            {
                held.people = new CityPacked(new CityWardrobe(File.ReadAllBytes(Resource(CityWardrobe.Folder + "/" + wardrobe + ".bytes"))), false);
                Said("  its people's clothes");
            }
            if (stands)
            {
                foreach (var l in held.ships?.bodies ?? new List<ShipsLaid.Levels>())
                {
                    foreach (var m in new[] { l.plain, l.whole, l.rooms }) m.LetGo();
                    l.lit.LetGo();
                    (l.solid, l.solidTriangles) = (null, null);
                }
                held.ships?.LetMakingGo();
                held.furniture.tiles.Clear();
                foreach (var o in held.people?.outfits ?? Array.Empty<CityPacked.Outfit>()) o.bake.Handed();
                Said("  once it stands");
            }
            if (walked) Walked(new List<(string, RaisedIsland)>(), typeof(CityStands).GetFields().ToDictionary(f => p.key + " " + f.Name, f => f.GetValue(held)));
        }
    }

    static CityStands Laid(IslandShape shape, CityPlan plan)
    {
        float line = (plan.reach > float.NegativeInfinity ? plan.reach : 0f) + CityShore.Margin - 0.05f;
        var sums = new CitySums(plan, p => Mathf.Max(shape.Height(p), shape.banks.Masonry(p)), line, 0f, new HashSet<CityPaving.Surface>()) { shape = shape };
        sums.Sum();
        return new CityStands { plan = plan, shape = shape, paving = sums.paving, blocks = sums.blocks, squares = sums.squares, underfoot = sums.underfoot, weeds = sums.weeds, fronts = sums.fronts, ships = sums.ships, furniture = sums.furniture };
    }

    static void Ship(bool walked)
    {
        var dress = new ShipDress { played = true };
        var laid = ShipLaid.Of(dress);
        Said($"the ship laid, {laid.parts.Count} parts, {laid.Triangles(p => !p.far && !p.shut)} triangles whole");
        var sails = Array.ConvertAll(ShipPlan.Masts, m => ShipSailPaint.Picture(dress, m));
        Said("her sails' pictures");
        var dark = ShipMadeDark.Laid(dress);
        Said("her light below");
        if (stands)
        {
            foreach (var p in laid.parts) p.LetGo();
            sails = null;
            Said("the ship once she is drawn");
        }
        if (walked) Walked(new List<(string, RaisedIsland)>(), new Dictionary<string, object> { ["the ship's parts"] = laid, ["her sails' pictures"] = (object)sails ?? "", ["her light below"] = dark });
    }

    static void Storm(IslandWorld world, int seed, bool walked)
    {
        HomeVillageLaid.PlanOf(world.Home(seed));
        PalmGroves.Place(world.Home(seed), seed);
        Said("home and its village planned");
        var storm = StormOverHome.Of(seed, Pace.Settings);
        Said("the great storm over home worked out");
        if (stands)
        {
            storm.eye.LetShapesGo();
            storm.morning.LetShapesGo();
            Said("the storm once it is drawn");
        }
        if (walked) Walked(new List<(string, RaisedIsland)>(), new Dictionary<string, object> { ["the village after"] = storm.morning, ["in the eye"] = storm.eye, ["its ruin"] = storm.ruin, ["the rest"] = storm });
    }
}
