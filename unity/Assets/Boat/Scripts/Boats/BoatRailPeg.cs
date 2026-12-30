using System.Collections.Generic;
using UnityEngine;

// The rail round the raft and the peg a hand sets in it, laid on her (#129, behind -find-the-way; RailPegPlan, RailPegHeld): nothing at all without the switch. It draws the rail with its cuts, again when the rack or the shelter comes aboard, keeps the peg where it was set unless somebody carries it, and asks the machine that runs her.
public sealed class BoatRailPeg
{
    readonly Boat boat;
    readonly RailPegHeld held = new();
    Handle peg;
    Transform look, rail, cord;
    SwellCord swing;
    bool portRaised, starboardRaised;

    public BoatRailPeg(Boat boat) { this.boat = boat; }

    public bool Laid => peg != null;

    public int Cut => held.Cut;

    public byte Told => held.Told;

    internal void Lay(Transform look)
    {
        this.look = look;
        peg = boat.Gear.AddHandle(look, Grip.RailPeg, 0, RailPegPlan.Loop);
        peg.carried = true;
        BoatLook.Round(peg.transform, "Rail peg", KitOr(KitLook.Pole), Vector3.zero, RailPegPlan.PegThick, RailPegPlan.PegLong, Quaternion.identity);
        BoatLook.Round(peg.transform, "Rail peg's head", KitOr(KitLook.Rope), new Vector3(0f, RailPegPlan.PegLong * 0.5f - 0.02f, 0f), RailPegPlan.PegThick * 1.9f, 0.04f, Quaternion.identity);
        cord = new GameObject("Swell cord").transform;
        cord.SetParent(look, false);
        cord.localPosition = RailPegPlan.CordHook;
        BoatLook.Round(cord, "Cord", KitOr(KitLook.Rope), Vector3.down * (RailPegPlan.CordLong * 0.5f), 0.01f, RailPegPlan.CordLong, Quaternion.identity);
        BoatLook.Round(cord, "Shell", KitOr(KitLook.Shell), Vector3.down * RailPegPlan.CordLong, 0.075f, 0.06f, Quaternion.identity);
        DrawRail();
    }

    Material KitOr(KitLook kit) => BuildingKit.Of(kit) is { } m ? m : boat.trimMaterial;

    void DrawRail()
    {
        portRaised = RaftMadeShown.Carries(boat, RaftStep.Shelter);
        starboardRaised = RaftMadeShown.Carries(boat, RaftStep.CargoRack);
        if (rail != null) Object.Destroy(rail.gameObject);
        rail = PartsDrawn.Draw(look, "Rail", RailParts.Of(portRaised, starboardRaised), boat.trimMaterial);
        Place();
    }

    public void DrawAgain()
    {
        if (!Laid) return;
        if (portRaised != RaftMadeShown.Carries(boat, RaftStep.Shelter) || starboardRaised != RaftMadeShown.Carries(boat, RaftStep.CargoRack)) DrawRail();
    }

    void Place()
    {
        if (peg.HeldBy == null) peg.transform.localPosition = peg.Rest = RailPegPlan.PegAt(held.Cut, portRaised, starboardRaised);
    }

    internal void Show()
    {
        if (!Laid) return;
        Place();
        swing.Move(cord.position, GameClock.Step);
        cord.rotation = swing.Turn;
    }

    public int UnderTheLook(Transform eye)
    {
        if (!Laid) return RailPegPlan.InTheLoop;
        var her = boat.transform;
        return RailPegPlan.UnderTheLook(her.InverseTransformPoint(eye.position), her.InverseTransformDirection(eye.forward), her.InverseTransformDirection(Vector3.up), portRaised, starboardRaised);
    }

    public Vector3 CutInScene(int cut) => boat.transform.TransformPoint(RailPegPlan.At(cut, portRaised, starboardRaised));

    public void Ask(int cut)
    {
        var shared = boat.Sharing.Shared;
        if (held.Ask(cut, !boat.remote || shared == null, to => shared.AskRailPeg(to))) Changed();
    }

    public void Set(int cut)
    {
        if (held.Set(cut)) Changed();
    }

    void Changed()
    {
        if (!Laid) return;
        Place();
        if (held.Cut != RailPegPlan.InTheLoop) Sounds.Once("Peg: knock", peg.transform.position, 0.5f, 1.25f, 2f, 40f);
        Debug.Log($"RAIL PEG {boat.name}: {(held.Cut == RailPegPlan.InTheLoop ? "taken out" : $"set in cut {held.Cut}, {RailPegPlan.Bearing(new Vector3(0f, 1f, -1.42f), held.Cut, Vector3.up):0} degrees off her bow from the helm")}");
    }

    public static string Saved()
    {
        var pegs = new List<(string, int)>();
        foreach (var b in Every<Boat>.All)
            if (b != null && !b.Stowed && b.Gear.RailPeg.Laid) pegs.Add((b.name, b.Gear.RailPeg.Cut));
        return RailPegPlan.Text(pegs);
    }

    public static void Load(string text)
    {
        foreach (var b in Every<Boat>.All)
            if (b != null && !b.remote && b.Gear.RailPeg.Laid) b.Gear.RailPeg.Set(RailPegPlan.CutOf(text, b.name));
    }
}
