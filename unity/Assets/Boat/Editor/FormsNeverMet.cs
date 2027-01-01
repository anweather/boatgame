// The forms of a shader the game never draws, though Unity compiles them (#1647, unity/docs/shader-compilers.md): each rule says which mix of words is never met, why, and which form is drawn in its place. A form goes only where the one in its place is there: a shader that asks for the fog by a number, or has the soft shadow written in, loses nothing. VariantsMet leaves them out of a build; A rule of one shader names it. InPlay are the rules of a build made for the start files of a play build alone (tools/make/build.mjs --played): there AllNew gives every game the words of AlwaysInPlay and the looks whatever is typed, so the forms without them are never asked for. core/Tests/FormsNeverMetTests.cs reads the scenes, the materials and the code for what the reasons rest on, core/Tests/FormsAskedTests.cs walks what the game asks for.
using System;
using System.Collections.Generic;
using System.Linq;

public static class FormsNeverMet
{
    public const string GameFog = "FOG_EXP2", Rings = "_MAIN_LIGHT_SHADOWS_CASCADE", Soft = "_SHADOWS_SOFT", NoSky = "_ENVIRONMENTREFLECTIONS_OFF", ManyInOneDraw = "INSTANCING_ON";

    public const string Paved = "_ROCK_PAVED", Coast = "SKY_COAST", Mountain = "SKY_MOUNTAIN";

    public const string Cliff = "Boat/Broken Cliff", Land = "Boat/Land", Fades = "STAND_IN_FADES", DoorsRock = "_ROCK_COLUMNS", Streams = "GRAVEL_STREAMS", WornRock = "ROCK_WORN", CitysFace = "LAND_FACED";

    static readonly string[] OtherThanPaved = { "_ROCK_COLUMNS", "_ROCK_LAYERS", "_ROCK_GORGE", "_ROCK_GORGE_LAYERS", "_ROCK_PEAK", "_ROCK_STEM", "_ROCK_POOLS", "_ROCK_FLOWS", "_ROCK_CALM", "_ROCK_FEET", "_ROCK_FEET_LAYERS", "_ROCK_MASSES", "_ROCK_GMASSES", "_ROCK_MASSES_WORN", "_ROCK_GMASSES_WORN", Fades };

    public const string Grit = "_HEAP_GRIT";

    static readonly string[] WithoutHeaps = { "_ROCK_COLUMNS", "_ROCK_FEET", "_ROCK_FEET_LAYERS", "_ROCK_GORGE", "_ROCK_GORGE_LAYERS", "_ROCK_GMASSES", "_ROCK_GMASSES_WORN", "_ROCK_PEAK", "_ROCK_STEM", "_ROCK_POOLS", Paved };

    static readonly string[] OfTheWholeSky = { "SKY_HIGH_CLOUDS", "SKY_CLEAR_EVENING", "SKY_NO_STRIPES" }, WholeSkies = { "SKY_ALL", "SKY_MIXED" };

    static readonly string[] NearTheEye = { "LAND_UNDERFOOT", "LAND_LEFT" };

    static readonly string[] OtherFogs = { "FOG_LINEAR", "FOG_EXP" };

    public sealed class Rule
    {
        public string name, why, shader, where;
        public Func<HashSet<string>, bool> never;
        public string[] off = { }, on = { };

        public bool Of(string asked, Func<string, bool> declares) => (shader == null || shader == asked) && (where == null || declares(where));

        public HashSet<string> InItsPlace(HashSet<string> form) => new(form.Except(off).Concat(on));
    }

    public static readonly Rule[] Rules =
    {
        new() { name = "fog of another kind", why = "every scene a player opens has the one fog; where a scene has none its numbers are nought, and the same form draws no fog", never = f => !f.Contains(GameFog), off = OtherFogs, on = new[] { GameFog } },
        new() { name = "the sun's rings with a hard edge", why = "the sun throws a soft shadow or none, and while it throws one the soft word is on; with none the word for its rings is off", never = f => f.Contains(Rings) && !f.Any(w => w.StartsWith(Soft, StringComparison.Ordinal)), on = new[] { Soft } },
        new() { name = "many in one draw with no sky in them", why = "one look has the sky taken out of it, the water below a ship's deck, and it is never drawn many at once", never = f => f.Contains(NoSky) && f.Contains(ManyInOneDraw), off = new[] { ManyInOneDraw } },
        new() { name = "a paved floor in rock of another kind", why = "one material asks for a paved floor in rock, the city in the cave's, whose rock is of no other kind and never drawn half seen", never = f => f.Contains(Paved) && f.Any(OtherThanPaved.Contains), off = OtherThanPaved },
        new() { name = "a mountain's cloud in front of one the sky passes behind", why = "the sky is laid round the coast of a mountain only while no cloud goes round it (CloudFeature: over.coast asks that it is not round)", never = f => f.Contains(Coast) && f.Contains(Mountain), off = new[] { Coast } },
        new() { name = "a heap's grit in rock that has no such heap", why = "only an island's own broken cliffs have heaps of blocks; the shader reads the word in no other kind of rock", never = f => f.Contains(Grit) && f.Any(WithoutHeaps.Contains), off = new[] { Grit } },
        new() { name = "a new high cloud, evening or march in a sky without its looks", why = "all are drawn only in the sky with every look, or in the mix of them (HighClouds.Drawn, ClearEvening.Drawn, NoStripes.Drawn)", never = f => f.Any(OfTheWholeSky.Contains) && !f.Any(WholeSkies.Contains), off = OfTheWholeSky },
        new() { name = "a broken cliff many in one draw while it fades", why = "only its loose stones are drawn many at once, and they never fade: a chunk that does is a mesh of its own (BrokenCliffsStep.Fades, StandInFades)", shader = Cliff, never = f => f.Contains(ManyInOneDraw) && f.Contains(Fades), off = new[] { ManyInOneDraw } },
        new() { name = "a broken cliff many in one draw in rock with no loose stones", why = "the Evening Door's cliffs alone have loose stones, and theirs is the rock in columns (DoorCliffs.Stones, BrokenCliffsStep.Painted)", shader = Cliff, where = DoorsRock, never = f => f.Contains(ManyInOneDraw) && !f.Contains(DoorsRock), off = new[] { ManyInOneDraw } },
        new() { name = "gravel by a stream where nothing lies near the eye", why = "a stream is put on the ground's near material alone (UnderfootStep.ByCells, StreamsShown.On)", shader = Land, never = f => f.Contains(Streams) && !f.Any(NearTheEye.Contains), off = new[] { Streams } },
        new() { name = "loose rock with worn edges painted as the cliff city's face", why = "loose rock wears the land's own material or its worn copy (RocksStepWorn), and only the ground wears the copy with the city's face (FaceShown.Land)", shader = Land, never = f => f.Contains(WornRock) && f.Contains(CitysFace), off = new[] { CitysFace } },
    };

    static Rule Always(string word, string why) => new() { name = "a play build without " + word, why = why, never = f => !f.Contains(word), on = new[] { word } };

    static Rule Instead(string word, string by) => new() { name = "a play build with " + word, why = "its night always has the many stars (ManyStars.Switched) and is dark with no moon (DarkNights.Switched)", never = f => f.Contains(word), off = new[] { word }, on = new[] { by } };

    public static readonly Rule[] InPlay =
    {
        new() { name = "a play build's sky without its looks", why = "its looks are whole whatever is typed (AllNew.Started, SkyLooks.Drawn)", where = SkyLooks.All, never = f => !f.Contains(SkyLooks.All), off = SkyLooks.Every, on = new[] { SkyLooks.All } },
        Always(NoStripes.Keyword, "its start files all ask for it"),
        Always(ClearEvening.Keyword, "its start files all ask for it"),
        Always(HighClouds.Keyword, "its start files all ask for it"),
        Always(LowHaze.Keyword, "everybody has it, and there no word takes it away"),
        Instead(SkyParts.Kept, SkyParts.KeptStars),
        Instead(SkyParts.KeptRays, SkyParts.KeptRaysStars),
        new() { name = "a play build's march through the sky with every star as wide as a dot", why = "its night is dark with no moon (DarkNights.Switched)", where = SkyParts.StarsHeld, never = f => !f.Any(SkyboxWords.Contains), on = new[] { SkyParts.StarsHeld } },
        new() { name = "a play build's sea without the many stars", why = "SeaLooks.For gives one of the three seas with them", where = SeaLooks.AllStars, never = f => !f.Any(SeasWithStars.Contains), off = SeaLooks.Every, on = new[] { SeaLooks.AllStars } },
    };

    static string[] SkyboxWords => new[] { SkyParts.Kept, SkyParts.KeptRays, SkyParts.KeptStars, SkyParts.KeptRaysStars, SkyParts.StarsHeld };

    static string[] SeasWithStars => new[] { SeaLooks.AllStars, SeaLooks.AllStarsLamp, SeaLooks.AllLow };

    public static Rule[] Against(IReadOnlyList<string[]> forms, string shader = null, bool forPlay = false)
    {
        var there = new HashSet<string>(forms.Select(Key));
        var words = new HashSet<string>(forms.SelectMany(f => f));
        var rules = (forPlay ? Rules.Concat(InPlay) : Rules).Where(r => r.Of(shader, words.Contains)).ToArray();
        return forms.Select(f =>
        {
            var form = new HashSet<string>(f);
            return rules.FirstOrDefault(r => r.never(form) && there.Contains(Key(r.InItsPlace(form))));
        }).ToArray();
    }

    static string Key(IEnumerable<string> words) => string.Join(" ", words.Distinct().OrderBy(w => w, StringComparer.Ordinal));
}
