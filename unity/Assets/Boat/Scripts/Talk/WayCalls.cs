// What somebody with a load says to whoever is in the way (#149, PeopleMakeWay, WaySign.Mind), in their own town's voice (CityVoice.mind, written in the compendium's voice.json): a few words, for they are said walking, and not the same twice running. A town that has none yet says the plainest.
public static class WayCalls
{
    static readonly string[] plain = { "Mind.", "Mind your back." };

    public static string[] Of(CityVoice voice) => voice?.mind ?? plain;

    public static string Say(CityVoice voice, int seed, int who, int time)
    {
        var all = Of(voice);
        int first = (int)(Seeded.Unit(seed, who, 14917) * all.Length);
        return all[(first + time) % all.Length];
    }
}
