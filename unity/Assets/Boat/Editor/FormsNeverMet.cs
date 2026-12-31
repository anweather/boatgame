// The forms of a shader the game never draws, though Unity compiles them (#1647, unity/docs/shader-compilers.md): each rule says which mix of words is never met, why, and which form is drawn in its place. A form goes only where the one in its place is there: a shader that asks for the fog by a number, or has the soft shadow written in, loses nothing. VariantsMet leaves them out of a build; core/Tests/FormsNeverMetTests.cs reads the scenes, the materials and the code for what the reasons rest on.
using System;
using System.Collections.Generic;
using System.Linq;

public static class FormsNeverMet
{
    public const string GameFog = "FOG_EXP2", Rings = "_MAIN_LIGHT_SHADOWS_CASCADE", Soft = "_SHADOWS_SOFT", NoSky = "_ENVIRONMENTREFLECTIONS_OFF", ManyInOneDraw = "INSTANCING_ON";

    public const string Paved = "_ROCK_PAVED";

    static readonly string[] OtherThanPaved = { "_ROCK_COLUMNS", "_ROCK_LAYERS", "_ROCK_GORGE", "_ROCK_GORGE_LAYERS", "_ROCK_PEAK", "_ROCK_STEM", "_ROCK_POOLS", "_ROCK_FLOWS", "_ROCK_CALM", "_ROCK_MASSES", "_ROCK_GORGE_MASSES", "STAND_IN_FADES" };

    public const string Grit = "_HEAP_GRIT";

    static readonly string[] WithoutHeaps = { "_ROCK_COLUMNS", "_ROCK_GORGE", "_ROCK_GORGE_LAYERS", "_ROCK_GORGE_MASSES", "_ROCK_PEAK", "_ROCK_STEM", "_ROCK_POOLS", "_ROCK_CALM", Paved };

    static readonly string[] OfTheWholeSky = { "SKY_HIGH_CLOUDS", "SKY_CLEAR_EVENING", "SKY_NO_STRIPES" }, WholeSkies = { "SKY_ALL", "SKY_MIXED" };

    static readonly string[] OtherFogs = { "FOG_LINEAR", "FOG_EXP" };

    public sealed class Rule
    {
        public string name, why;
        public Func<HashSet<string>, bool> never;
        public string[] off = { }, on = { };

        public HashSet<string> InItsPlace(HashSet<string> form) => new(form.Except(off).Concat(on));
    }

    public static readonly Rule[] Rules =
    {
        new() { name = "fog of another kind", why = "every scene a player opens has the one fog; where a scene has none its numbers are nought, and the same form draws no fog", never = f => !f.Contains(GameFog), off = OtherFogs, on = new[] { GameFog } },
        new() { name = "the sun's rings with a hard edge", why = "the sun throws a soft shadow or none, and while it throws one the soft word is on; with none the word for its rings is off", never = f => f.Contains(Rings) && !f.Any(w => w.StartsWith(Soft, StringComparison.Ordinal)), on = new[] { Soft } },
        new() { name = "many in one draw with no sky in them", why = "one look has the sky taken out of it, the water below a ship's deck, and it is never drawn many at once", never = f => f.Contains(NoSky) && f.Contains(ManyInOneDraw), off = new[] { ManyInOneDraw } },
        new() { name = "a paved floor in rock of another kind", why = "one material asks for a paved floor in rock, the city in the cave's, whose rock is of no other kind and never drawn half seen", never = f => f.Contains(Paved) && f.Any(OtherThanPaved.Contains), off = OtherThanPaved },
        new() { name = "a heap's grit in rock that has no such heap", why = "only an island's own broken cliffs have heaps of blocks; the shader reads the word in no other kind of rock", never = f => f.Contains(Grit) && f.Any(WithoutHeaps.Contains), off = new[] { Grit } },
        new() { name = "a new high cloud, evening or march in a sky without its looks", why = "all are drawn only in the sky with every look, or in the mix of them (HighClouds.Drawn, ClearEvening.Drawn, NoStripes.Drawn)", never = f => f.Any(OfTheWholeSky.Contains) && !f.Any(WholeSkies.Contains), off = OfTheWholeSky },
    };

    public static Rule[] Against(IReadOnlyList<string[]> forms)
    {
        var there = new HashSet<string>(forms.Select(Key));
        return forms.Select(f =>
        {
            var words = new HashSet<string>(f);
            return Rules.FirstOrDefault(r => r.never(words) && there.Contains(Key(r.InItsPlace(words))));
        }).ToArray();
    }

    static string Key(IEnumerable<string> words) => string.Join(" ", words.Distinct().OrderBy(w => w, StringComparer.Ordinal));
}
