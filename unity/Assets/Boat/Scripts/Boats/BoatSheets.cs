using System.Collections.Generic;
using UnityEngine;

// A boat's sheets and halyards (out of BoatRig): their handles laid on her deck, and each sheet drawn from its cleat to its sail's corner, through the hand that holds it, or on the ship over the blocks on her side, gone while the sail is furled; and the line that tucks a raft's sail up at the middle of its foot.
public sealed class BoatSheets
{
    readonly Boat boat;
    readonly BoatRig rig;

    public BoatSheets(Boat boat, BoatRig rig)
    {
        this.boat = boat;
        this.rig = rig;
    }

    BoatDesign Design => boat.design;
    Transform Here => boat.transform;

    Handle held;
    LineRenderer line, second, tuck;
    readonly List<LineRenderer> others = new();

    public const float RopeBends = 0.01f;

    public LineRenderer Drawn(int mast) => mast <= 0 ? line : mast - 1 < others.Count ? others[mast - 1] : null;

    public void Lead(bool shown)
    {
        if (line != null) line.enabled = shown;
        if (second != null) second.enabled = shown;
    }

    public Vector3? MadeFast(int mast)
    {
        if (mast == 0) return held != null ? held.transform.position : (Vector3?)null;
        var other = Drawn(mast);
        return other != null ? other.transform.position : (Vector3?)null;
    }

    public void Build(Transform look, float half, float beamHalf, float floor)
    {
        bool raft = Design.awash && !Design.carved;
        held = boat.Gear.AddHandle(look, Grip.Sheet, 0, new Vector3(beamHalf * 0.5f, raft ? new RaftParts.Raft(Design.length, Design.beam, Design.depth).Top(beamHalf * 0.5f, 0.06f) + 0.02f : 0.05f, -half + Mathf.Min(1.4f, Design.length * 0.25f)));
        Cleat(held);
        if (raft && BuildingKit.Of(KitLook.WornPlank) is { } plank) held.GetComponentInChildren<Renderer>().sharedMaterial = plank;
        line = Rope(held.gameObject);
        second = null;
        if (Design.squareSail)
        {
            var other = new GameObject("Other sheet");
            other.transform.SetParent(look, false);
            second = Rope(other);
        }
        tuck = null;
        if (rig.Sails.TucksItsFoot)
        {
            var up = new GameObject("Tuck line");
            up.transform.SetParent(look, false);
            tuck = Rope(up);
        }
        Halyard(look, 0, new Vector3(0.12f, floor + 0.7f, Design.mastForward));
        others.Clear();
        for (int m = 1; m < rig.Sails.Masts; m++)
        {
            float at = Design.mastForward + BoatStep.MastOffset(Design, m);
            var sheet = boat.Gear.AddHandle(look, Grip.Sheet, m, new Vector3((m % 2 == 1 ? 1f : -1f) * beamHalf * 0.5f, 0.05f, at - 1.6f));
            Cleat(sheet);
            others.Add(Rope(sheet.gameObject));
            Halyard(look, m, new Vector3(0.12f, floor + 0.7f, at));
        }
    }

    void Cleat(Handle sheet) => BoatLook.Part(sheet.transform, "Cleat", boat.trimMaterial, Vector3.zero, new Vector3(0.12f, 0.05f, 0.05f));

    void Halyard(Transform look, int mast, Vector3 at) =>
        BoatLook.Part(boat.Gear.AddHandle(look, Grip.Halyard, mast, at).transform, "Line", boat.RopeLook, Vector3.zero, new Vector3(0.03f, 0.25f, 0.03f));

    LineRenderer Rope(GameObject on)
    {
        var rope = on.AddComponent<LineRenderer>();
        rope.sharedMaterial = boat.RopeLook;
        rope.widthMultiplier = 0.02f;
        rope.positionCount = 2;
        rope.useWorldSpace = true;
        rope.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return rope;
    }

    public void Show()
    {
        var main = rig.Main;
        if (ShipWalk.Walks(Design) && Design.squareSail)
        {
            OverHerSide();
            return;
        }
        if (line != null && main.boom != null)
        {
            line.SetPosition(0, held.transform.position);
            if (Design.squareSail && main.points != null)
            {
                var port = main.Port;
                var starboard = main.Starboard;
                var cleat = held.transform.position;
                var across = Here.TransformPoint(Vector3.Scale(Here.InverseTransformPoint(cleat), new Vector3(-1f, 1f, 1f)));
                bool swap = (port - cleat).sqrMagnitude > (starboard - cleat).sqrMagnitude;
                Through(line, held, swap ? starboard : port);
                if (second != null)
                {
                    second.SetPosition(0, across);
                    second.SetPosition(1, swap ? port : starboard);
                }
            }
            else Through(line, held, main.boom.TransformPoint(rig.Sails.BoomEnd));
        }
        for (int i = 0; i < rig.Others.Count && i < others.Count; i++) ShowOther(others[i], rig.Others[i]);
    }

    public void ShowTuck()
    {
        var main = rig.Main;
        if (tuck == null || main.points == null) return;
        bool set = !rig.MastBroken && boat.Sail.set > 0.5f;
        if (tuck.enabled != set) tuck.enabled = set;
        tuck.SetPosition(0, main.FootsMiddle);
        tuck.SetPosition(1, main.yard.position);
    }

    void ShowOther(LineRenderer line, MastDrawn o)
    {
        if (line == null || o.boom == null || o.points == null) return;
        var cleat = line.transform.position;
        line.SetPosition(0, cleat);
        if (!Design.squareSail) line.SetPosition(1, o.boom.TransformPoint(rig.Sails.BoomEnd));
        else line.SetPosition(1, o.NearestClew(cleat));
    }

    void OverHerSide()
    {
        var main = rig.Main;
        if (line != null && main.boom != null && main.points != null)
        {
            bool set = boat.Sail.set >= rig.furledDrawn;
            Sheet(line, main.Port, set);
            if (second != null) Sheet(second, main.Starboard, set);
        }
        for (int i = 0; i < rig.Others.Count && i < others.Count; i++)
        {
            var o = rig.Others[i];
            if (others[i] == null || o.boom == null || o.points == null) continue;
            Sheet(others[i], o.NearestClew(others[i].transform.position), boat.SailOf(i + 1).set >= rig.furledDrawn);
        }
    }

    void Sheet(LineRenderer line, Vector3 clew, bool set)
    {
        if (line.enabled != set) line.enabled = set;
        line.SetPosition(0, Here.TransformPoint(ShipPlan.SheetBlock(Design, Here.InverseTransformPoint(clew))));
        line.SetPosition(1, clew);
    }

    static void Through(LineRenderer line, Handle held, Vector3 clew)
    {
        var cleat = line.GetPosition(0);
        if (held != null && held.HeldBy != null && held.Aim is Vector3 hand && (Grips.Nearest(cleat, clew, hand) - hand).magnitude > RopeBends)
        {
            line.positionCount = 3;
            line.SetPosition(1, hand);
            line.SetPosition(2, clew);
            return;
        }
        line.positionCount = 2;
        line.SetPosition(1, clew);
    }

    public Vector3 Nearest(Vector3 to)
    {
        if (line == null) return to;
        var best = line.GetPosition(0);
        for (int k = 1; k < line.positionCount; k++)
        {
            var on = Grips.Nearest(line.GetPosition(k - 1), line.GetPosition(k), to);
            if ((on - to).sqrMagnitude < (best - to).sqrMagnitude) best = on;
        }
        return best;
    }
}
