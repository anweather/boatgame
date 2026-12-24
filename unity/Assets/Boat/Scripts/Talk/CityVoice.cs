using System.Collections.Generic;

// A city's voice as data (D50): the same words as its voice.json in the city compendium (docs/design/cities/<id>/voice.json; its "murmur" block the numbers of the wordless murmur its people speak in, K32; its "talk" block holds the frames each kind of line is made from, what they call each place, the token they hold out with an ask and the trades by the goals module's jobs; its "days" block, K31, what they care about, each job's trades with where each works, and the reasons they give for what they do). CityVoices.All is written from those files by tools/work/voices.mjs; a village speaks in the voice of the city its region looks to, but one with a voice of its own (CityVoices.Villages: the starting village, "home", #1556); a city written before its code (the peak, the hollow) has its voice in CityVoices.Proposed, which no world asks for.
public sealed class CityVoice
{
    public string id, plan, name, rhythm;
    public CityMurmur murmur;
    public string[] says;
    public string[] greetings, leaveTakings, yes, no, thanks, oaths, sayings, neverSaid, mind;
    public string token, nod, left, right, sides, leg, legEnd, then, askAgain, shore, shoreWaits, shoreEcho, cloth;
    public Dictionary<string, string> jobs, places, toward, by;
    public string[] whereILive, arrive, here, wayFar, unknown, ask, taken, refused, done, never;
    public Dictionary<string, string[]> weather, heard;
    public string[] cares;
    public Dictionary<string, string[]> trades, reasons, work;

    public bool BySun => sides == "sun";

    public string Place(string kind) => places != null && places.TryGetValue(kind, out var w) ? w : "the " + kind;

    public string Job(Job job) => jobs != null && jobs.TryGetValue(job.ToString(), out var w) ? w : job.ToString().ToLowerInvariant();

    public static CityVoice Of(string themeOrPlan)
    {
        foreach (var v in CityVoices.All)
            if (v.id == themeOrPlan || v.plan == themeOrPlan) return v;
        foreach (var v in CityVoices.Villages)
            if (v.id == themeOrPlan) return v;
        foreach (var v in CityVoices.Proposed)
            if (v.id == themeOrPlan) return v;
        return null;
    }
}
