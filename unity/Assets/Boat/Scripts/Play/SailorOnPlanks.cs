using UnityEngine;

// The player on a plank walk (703, PlankWalkStep): the edge that holds whoever only strays, the wind that slows and presses, the chain a closed hand holds for as long as it stays closed, sliding along as one walks, and the eyes sinking with the board underfoot. Everything is PlankEdge's and PlankWind's rule; here a hand and a step are handed to them.
public partial class Sailor
{
    const float ChainWithin = 1.15f, ChainLetsGo = 1.45f, ChainLooks = 0.25f, ChainLeads = 0.22f;

    readonly PlankEdge plankEdge = new();
    readonly bool[] onChain = new bool[2];
    readonly Vector3[] chainAt = new Vector3[2];

    bool HoldsChain => onChain[0] || onChain[1];

    Vector3 OnPlanks(Vector3 step, Vector3 heading, float dt)
    {
        if (PlankWalkStep.Here is not { } planks || !planks.Beneath(at, out var walk, out var local, out _))
        {
            onChain[0] = onChain[1] = false;
            return step;
        }
        HoldTheChain(planks, heading);
        return plankEdge.Step(walk, local, step, heading, planks.GustAt(at), planks.WetAt(at), HoldsChain, dt);
    }

    void HoldTheChain(PlankWalkStep planks, Vector3 heading)
    {
        var shoulders = at + Vector3.up * (standHeight - 0.35f);
        var on = planks.Chain(shoulders - Vector3.up * 0.3f + heading * ChainLeads);
        float away = (on - shoulders).magnitude;
        var eye = view.transform;
        bool looks = Vector3.Dot((on - eye.position).normalized, eye.forward) > ChainLooks;
        for (int i = 0; i < 2; i++)
        {
            if (!held[i] || away > ChainLetsGo || !HandsEmpty) onChain[i] = false;
            else if (closedNow[i] && away < ChainWithin && looks && LooseAt == null && !onChain[1 - i]) onChain[i] = true;
            chainAt[i] = on;
        }
    }

    Vector3? HandOnChain(int i) => onChain[i] ? chainAt[i] : null;

    float PlanksGive => PlankPlaces.On && PlankWalkStep.Here is { } planks && !InAir && !Swimming ? planks.Gives(at) : 0f;
}
