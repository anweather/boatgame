// The words of the village's gift (#1655, VillageGift): that a cloth lies on the board at home, as somebody of each people tells the crew where it lands (CityVoice's cloth, from its voice.json; the near village's here), and what one who sits by the home fire says of it, in six words, a different one each time. Never how long it was, nor how much, nor that it was needed.
public static class ClothWords
{
    const string Near = "Is there a cloth on your board? There is.";

    public static readonly string[] Whys = { "We will all sail in her.", "It was only lying about anyway." };

    public static string Lies(string voice) => voice == TaleWords.NearVillage ? Near : (CityVoice.Of(voice) ?? CityVoice.Of(TaleWords.Home)).cloth;

    public static string Why(int gift) => Whys[(gift - 1 + Whys.Length) % Whys.Length];
}
