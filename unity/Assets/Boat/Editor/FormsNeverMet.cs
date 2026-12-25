// The forms of a shader the game never draws, though Unity compiles them (#1647, unity/docs/shader-compilers.md): each rule says which mix of words is never met, why, and which form is drawn in its place. A form goes only where the one in its place is there: a shader that asks for the fog by a number, or has the soft shadow written in, loses nothing. VariantsMet leaves them out of a build; core/Tests/FormsNeverMetTests.cs reads the scenes, the materials and the code for what the reasons rest on.
using System;
using System.Collections.Generic;
using System.Linq;

public static class FormsNeverMet
{
    public const string GameFog = "FOG_EXP2", Rings = "_MAIN_LIGHT_SHADOWS_CASCADE", Soft = "_SHADOWS_SOFT", NoSky = "_ENVIRONMENTREFLECTIONS_OFF", ManyInOneDraw = "INSTANCING_ON";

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
