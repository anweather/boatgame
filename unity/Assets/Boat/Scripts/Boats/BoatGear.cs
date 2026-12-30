// What a boat's crew take hold of (R28, out of Boat; D7): the handles laid with their looks (the tiller or the wheel, the oars, the sheets and halyards, the bucket, the anchor's post, the peg, the painter, the horn, the spare spar), laid by BoatHandlesLaid, and where a hand on each holds it; the hatch battened, the spare spar aboard or gone. Its lines over the side are BoatLines.
using UnityEngine;

public sealed class BoatGear
{
    readonly Boat boat;

    public BoatGear(Boat boat)
    {
        this.boat = boat;
        lines = new BoatLines(boat);
    }

    BoatDesign Design => boat.design;
    Transform Here => boat.transform;

    internal readonly BoatLines lines;
    internal Transform tillerVisual;
    internal Handle spareSpar;

    public Vector3 PainterCleat => lines.PainterCleat;

    public readonly AnchorSign StoneSays = new();

    public bool ConeOnLine => boat.Step != null && boat.Step.ConeOnLine;

    public void TakeInAnchors()
    {
        if (boat.Step != null) boat.Step.TakeInAnchors();
    }

    public void LieToHerStone(float line)
    {
        if (boat.Step == null) return;
        TakeInAnchors();
        boat.SetSails(0f);
        var at = Here.TransformPoint(boat.Anchor.cleat);
        float bed = boat.bedAt(new Vector2(at.x, at.z));
        if (at.y - bed < line) boat.Anchor.Restore(new Vector3(at.x, bed + 0.15f, at.z), line, true);
    }

    public void StreamCone(Vector3 at, float lineOut)
    {
        var step = boat.Step;
        if (step == null || lineOut <= 0f || Design.seaAnchorArea <= 0f) return;
        step.ConeOnLine = true;
        step.SeaAnchor.Restore(at, lineOut);
    }

    Transform hatchCover;
    Vector3 hatchShut, hatchOpen;

    BoatRailPeg railPeg;
    public BoatRailPeg RailPeg => railPeg ??= new BoatRailPeg(boat);

    public bool Battened => boat.Bilge != null && boat.Bilge.Battened;

    internal void AskBatten()
    {
        var shared = boat.Sharing.Shared;
        if (boat.remote && shared != null) shared.AskBatten(!Battened);
        else Batten(!Battened);
    }

    public void Batten(bool on)
    {
        if (boat.Bilge == null || on == boat.Bilge.Battened) return;
        boat.Bilge.Battened = on;
        ShowBatten(on);
        if (hatchCover != null) Sounds.Once("Peg: knock", hatchCover.position, 0.8f, 0.7f, 2f, 40f);
        boat.Tell(on ? "The hatch battened down: green water runs off her deck." : "The hatch open.");
        Debug.Log(on ? $"HATCH {boat.name} battened" : $"HATCH {boat.name} open");
    }

    internal void ShowBatten(bool on)
    {
        if (boat.remote && boat.Bilge != null) boat.Bilge.Battened = on;
        if (hatchCover != null) hatchCover.localPosition = on ? hatchShut : hatchOpen;
    }

    internal void Hatch(Transform cover, Vector3 shut, Vector3 open)
    {
        hatchCover = cover;
        hatchShut = shut;
        hatchOpen = open;
    }

    public bool HasSpare => spareSpar != null && boat.Handles.Contains(spareSpar);

    public void Spare(bool aboard)
    {
        if (spareSpar == null || HasSpare == aboard) return;
        if (aboard)
        {
            boat.Handles.Add(spareSpar);
            spareSpar.transform.localPosition = spareSpar.Rest;
        }
        else boat.Handles.Remove(spareSpar);
        spareSpar.gameObject.SetActive(aboard);
    }

    public float WheelTurn => boat.Rudder != null ? ShipPlan.WheelTurn(boat.Rudder.angle, Rudder.Most) : 0f;

    float HandleSize => Grips.HandleSize(Design.length);

    public Vector3 WheelHeld(Vector3 shoulder) => Here.TransformPoint(ShipPlan.WheelGripBy(Here.InverseTransformPoint(shoulder)));

    public (Vector3 a, Vector3 b, float worked) GripLine(Handle h, bool atRest = false)
    {
        var at = h.transform.position;
        var rowing = boat.Rowing;
        switch (h.grip)
        {
            case Grip.Tiller when Design.wheel:
            {
                var spoke = Here.TransformPoint(ShipPlan.WheelGrip(WheelTurn));
                return (spoke, spoke, 0f);
            }
            case Grip.Tiller:
                return (tillerVisual != null ? tillerVisual.TransformPoint(new Vector3(0f, 0f, Grips.AlongTheTiller * HandleSize)) : at, at, 0f);
            case Grip.Oar:
            {
                var oar = h.transform.parent;
                if (BoatRowing.Raft(Design))
                {
                    var (inner, outer) = RaftParts.OarHeld(h.side, RaftParts.RaftLoom);
                    if (atRest) return (oar.parent.TransformPoint(oar.localPosition + inner), oar.parent.TransformPoint(oar.localPosition + outer), 0f);
                    return (oar.TransformPoint(inner), oar.TransformPoint(outer), 0f);
                }
                var inboard = new Vector3(-h.side, 0f, 0f);
                float loom = h.paddle ? BoatRowing.PaddleLoom : BoatRowing.OarLoom;
                if (atRest) return (oar.parent.TransformPoint(oar.localPosition + h.Rest + inboard * loom), oar.parent.TransformPoint(oar.localPosition + h.Rest - inboard * 0.2f), 0f);
                return (oar.TransformPoint(h.Rest + inboard * loom), oar.TransformPoint(h.Rest - inboard * 0.2f), 0f);
            }
            case Grip.Sheet:
            {
                var line = boat.Rig.SheetOf(h.side);
                var clew = line != null ? line.GetPosition(line.positionCount - 1) : at;
                var own = boat.SailOf(h.side);
                return (at, Vector3.Lerp(at, clew, BoatRig.SheetHeld), own != null ? own.sheet * 0.02f - (h.side > 0 ? 0f : rowing.sheetBehind) : 0f);
            }
            case Grip.Halyard:
            {
                var look = h.transform.parent;
                var own = boat.SailOf(h.side);
                return (look.TransformPoint(h.Rest - new Vector3(0f, 0.45f, 0f)), look.TransformPoint(h.Rest + new Vector3(0f, 1.1f, 0f)), own != null ? own.set * boat.Rig.SailHeight - (h.side > 0 ? 0f : rowing.setBehind) : 0f);
            }
            case Grip.Anchor:
            {
                var seaAnchor = boat.SeaAnchor;
                if (ConeOnLine && seaAnchor.Out > 0f)
                {
                    var toCone = seaAnchor.Cone - at;
                    return (at, at + (toCone.sqrMagnitude > 1e-4f ? toCone.normalized : Here.forward) * 0.9f, seaAnchor.Out - rowing.outBehind);
                }
                var anchor = boat.Anchor;
                if (anchor == null || anchor.Out <= 0f) return (at, at, 0f);
                var toStone = anchor.Stone - at;
                return (at, at + (toStone.sqrMagnitude > 1e-4f ? toStone.normalized : Here.forward) * 0.9f, anchor.Out - rowing.outBehind);
            }
            default:
                var held = at + Vector3.up * Grips.CarryOver;
                return (held, held, 0f);
        }
    }

    internal void ShowTiller()
    {
        if (tillerVisual != null) tillerVisual.localRotation = Quaternion.Euler(0f, -boat.Rudder.angle, 0f);
    }

    internal void ShowPainter()
    {
        lines.ShowPainter();
        RailPeg.Show();
    }

    internal void ShowAnchor() => lines.ShowAnchor();

    internal void BuildHandles(Transform look) => new BoatHandlesLaid(boat, look).Lay();

    internal Handle AddHandle(Transform parent, Grip grip, int side, Vector3 at)
    {
        var go = new GameObject(grip == Grip.Oar ? (side < 0 ? "Port oar grip" : "Starboard oar grip") : grip.ToString());
        go.transform.SetParent(parent, false);
        go.transform.localPosition = at;
        var h = go.AddComponent<Handle>();
        h.grip = grip;
        h.side = side;
        h.Rest = at;
        h.Boat = boat;
        boat.Handles.Add(h);
        return h;
    }
}
