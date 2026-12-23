using UnityEngine;

// What the village's people make of the sea by how the deck goes under them (#1631), as the machine that decides reads it: how far she lies over, taken slowly, and how hard she rolls about that. Lively, they hold on; heavy, they go below. The numbers are held to the ship's own sailing in the core (ShipWithEverybodyTests).
public sealed class DeckFelt
{
    public const float Slowly = 25f, Over = 16f, LivelyRolls = 4.4f, LivelyLies = 9f, HeavyRolls = 7.8f, HeavyLies = 15f, Eases = 0.88f;

    float lies, square;
    bool any, lively, heavy;

    public float Lies => Mathf.Abs(lies);
    public float Rolls => Mathf.Sqrt(square);

    public void Step(float heel, float dt)
    {
        if (!any) lies = heel;
        any = true;
        lies += (heel - lies) * (1f - Mathf.Exp(-dt / Slowly));
        float off = heel - lies;
        square += (off * off - square) * (1f - Mathf.Exp(-dt / Over));
        lively = Past(lively, LivelyRolls, LivelyLies);
        heavy = Past(heavy, HeavyRolls, HeavyLies);
    }

    bool Past(bool was, float rolls, float leans)
    {
        float k = was ? Eases : 1f;
        return Rolls > rolls * k || Lies > leans * k;
    }

    public bool Lively => lively || heavy;
    public bool Heavy => heavy;
}
