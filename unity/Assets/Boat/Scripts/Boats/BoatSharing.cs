// A boat shared between machines (R28, out of Boat): its network face (ISharedBoat), a jump sent to the others, the peg asked of the host, and what a copy is shown of the host's boat: the mast, the sea anchor's cone, the peg, the sail ordered and the lashing.
using UnityEngine;

public sealed class BoatSharing
{
    readonly Boat boat;

    public BoatSharing(Boat boat) { this.boat = boat; }

    public ISharedBoat Shared => boat.TryGetComponent(out ISharedBoat s) ? s : null;

    public void Jump(Vector3 to, Quaternion turned) => Shared?.Jump(to, turned);

    public void AskPeg() => boat.Helm.AskPeg();

    public void AskBatten() => boat.Gear.AskBatten();

    public void ShowMast(bool broken) => boat.Rig.ShowMast(broken);

    public void ShowCone(Vector3 at, float lineOut, bool taut)
    {
        var step = boat.Step;
        if (step == null) return;
        step.ConeOnLine = lineOut > 0f;
        step.SeaAnchor.Show(at, lineOut, taut);
    }

    public void ShowPeg(Vector2 sent) => boat.Helm.ShowPeg(sent);

    public void ShowBatten(bool on) => boat.Gear.ShowBatten(on);

    public void ShowOrder(int order) => boat.Helm.ShowOrder(order);

    public void ShowLashed(Boat root, int beams) => boat.Lashing.ShowLashed(root, beams);
}
