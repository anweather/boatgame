using System.Collections.Generic;

// A city's voice as data (D50): the same words as its voice.json in the city compendium (docs/design/cities/<id>/voice.json; its "talk" block holds the frames each kind of line is made from, what they call each place, the token they hold out with an ask and the trades by the goals module's jobs). CityVoices.All is written from those files by tools/work/voices.mjs; a village speaks in the voice of the city its region looks to.
public sealed class CityVoice
{
    public string id, plan, name, rhythm;
    public string[] greetings, leaveTakings, yes, no, thanks, oaths, sayings, neverSaid;
    public string token, nod, left, right, sides, leg, legEnd, then, askAgain;
    public Dictionary<string, string> jobs, places, toward, by;
    public string[] whereILive, arrive, here, wayFar, unknown, ask, taken, refused, done, never;
    public Dictionary<string, string[]> weather, heard;

    public bool BySun => sides == "sun";

    public string Place(string kind) => places != null && places.TryGetValue(kind, out var w) ? w : "the " + kind;

    public string Job(Job job) => jobs != null && jobs.TryGetValue(job.ToString(), out var w) ? w : job.ToString().ToLowerInvariant();

    public static CityVoice Of(string themeOrPlan)
    {
        foreach (var v in CityVoices.All)
            if (v.id == themeOrPlan || v.plan == themeOrPlan) return v;
        return null;
    }
}
