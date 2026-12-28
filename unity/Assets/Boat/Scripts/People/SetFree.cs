using System;
using UnityEngine;

// The one rule that ends every trap on every island and deck: whoever is held fast (HeldFast) is set back as after a fall in the city above the clouds (OverTheEdge): the grey closes for a breath and one stands on the last firm place one walked on (FirmPlaces), with what the hands held still in them; whoever comes free under the grey stays where they are. With no such place nothing happens. Whoever keeps a body asks it once a frame (Play/SailorHeldFast; the clumsy visitors, core/Islands/Visitors).
public sealed class SetFree
{
    readonly HeldFast held = new();
    readonly FirmPlaces firm = new();
    readonly OverTheEdge edge = new(0f);
    Vector3 back, heldAt;

    public bool Falls => edge.Falls;
    public float Dark => edge.Dark;

    public void Elsewhere(Vector3 at)
    {
        held.Begins(at);
        firm.Forget();
    }

    public bool Step(in HeldTries t, Func<Vector3, bool> stands, float dt, out Vector3 to)
    {
        to = t.at;
        if (edge.Falls)
        {
            bool sets = edge.Step(false, dt) && !t.apart && !HeldFast.Away(t, heldAt);
            if (sets) to = back;
            held.Begins(to);
            firm.Begins();
            return sets;
        }
        firm.Step(t);
        if (!held.Step(t, dt) || !firm.Takes(t.at, stands, out back)) return false;
        heldAt = t.at;
        edge.Step(true, dt);
        return false;
    }
}
