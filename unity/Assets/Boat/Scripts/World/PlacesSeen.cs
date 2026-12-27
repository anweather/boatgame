using System.Collections.Generic;

// What a place is like, said by whoever stands there to the machine that decides (whoever is there looks, the host writes): where on a quay a singer sits, how the ship lies on the slip, where a shore can be landed on. The host knows where everybody is, whose hand is up and what o'clock it is anywhere, but a city or a shore only stands on a machine whose player is near; so the machine it stands on says that one thing, as a short text under a key with the world's seed in it, when it is new, when it changes and again now and then for a host who has just come back. What was heard is kept, for places stand still.
public sealed class PlacesSeen
{
    public const double AgainEvery = 10.0, ChangedEvery = 1.0;

    readonly SortedDictionary<string, string> heard = new(System.StringComparer.Ordinal);
    readonly Dictionary<string, (string text, double at)> sent = new();

    public int Changes { get; private set; }

    public bool ToTell(string key, string text, double now)
    {
        if (sent.TryGetValue(key, out var last) && now >= last.at && now - last.at < (last.text == text ? AgainEvery : ChangedEvery)) return false;
        sent[key] = (text, now);
        return true;
    }

    public void Hear(string key, string text)
    {
        if (string.IsNullOrEmpty(key) || text == null || heard.TryGetValue(key, out string was) && was == text) return;
        heard[key] = text;
        Changes++;
    }

    public string Of(string key) => heard.TryGetValue(key, out string text) ? text : null;

    public IEnumerable<(string rest, string text)> Under(string beginning)
    {
        foreach (var h in heard)
            if (h.Key.Length >= beginning.Length && h.Key.Substring(0, beginning.Length) == beginning) yield return (h.Key.Substring(beginning.Length), h.Value);
    }
}
