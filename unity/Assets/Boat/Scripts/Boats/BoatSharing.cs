// A boat shared between machines (R28, out of Boat): its network face (ISharedBoat), a jump sent to the others, the peg asked of the host, and what a copy is shown of the host's boat: the mast, the sea anchor's cone, the peg, the sail ordered, the lashing and what has become of the crew's ship (ShipStory).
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

    public void ShowPeg(bool on) => boat.Helm.ShowPeg(on);

    public void ShowRailPeg(int cut) => boat.Gear.RailPeg.Set(cut);

    public void ShowBatten(bool on) => boat.Gear.ShowBatten(on);

    public void ShowOrder(int order) => boat.Helm.ShowOrder(order);

    ShipLook ship;
    string storySent;

    ShipStory Story => ship != null || boat.TryGetComponent(out ship) ? ship.Story : null;

    public bool StoryToSend(out string text)
    {
        text = Story?.Text;
        if (text == null || text == storySent) return false;
        storySent = text;
        return true;
    }

    public void Deed(StoryDeed deed)
    {
        if (boat.remote && Shared is { IsSpawned: true } hers) hers.AskStory((int)deed);
        else if (Story is { } story && story.Do(deed)) Debug.Log("SHIP her story: " + deed);
    }

    public void ShowStory(string text)
    {
        storySent = null;
        Story?.Take(text);
    }

    public void ShowLashed(Boat root, int beams) => boat.Lashing.ShowLashed(root, beams);
}
