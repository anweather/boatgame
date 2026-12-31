using System.Collections.Generic;

// What has just come down on the beach a sea lion lies on (#1782), told once: a thing that flew and is still, whether the world threw it or the rule of hands did (-between-two), which hands it back already lying; and a fish however it came there.
public sealed class SeaLionLandings
{
    public const float Fast = 2f, Still = 0.8f;

    readonly HashSet<int> flying = new();

    public bool Lands(int id, bool thrown, bool lies, float pace, bool fish)
    {
        if (thrown || lies && pace > Fast)
        {
            flying.Add(id);
            return false;
        }
        return lies && pace < Still && (flying.Remove(id) || fish);
    }
}
