using UnityEngine;

// The work of a villager heard with the arm that does it (what one hears): an act whose tool strikes says at which second of its own time it lands (Falls: the moment the hand with the mallet comes down in the move, held to the move by ActsHeardTests), so the knock and the picture are one. Post after post, no two blows alike, and each pair of arms has its own post and its own voice.
public static class ActsHeard
{
    public const float Falls = 0.7f, Every = 1f, MostStep = 0.5f;
    public static readonly Vector3 Head = new(0.18f, 1.05f, 0.55f);

    public static bool Strikes(PersonAct act, float was, float now, out int nth)
    {
        nth = Mathf.FloorToInt((now - Falls) / Every);
        return act != null && act.thing == PersonThing.Mallet && now > was && now - was < MostStep && nth > Mathf.FloorToInt((was - Falls) / Every);
    }

    public static HeardThing Blow(int seed, int person, int nth, Vector3 at, Quaternion turned) => new()
    {
        name = HeardHere.Mallet,
        at = at + turned * Head,
        loud = 0.7f + 0.3f * Seeded.Unit(seed, person, nth, 7231),
        pitch = (0.88f + 0.24f * Seeded.Unit(seed, person, 7232)) * (0.98f + 0.04f * Seeded.Unit(seed, person, nth, 7233)),
    };
}
