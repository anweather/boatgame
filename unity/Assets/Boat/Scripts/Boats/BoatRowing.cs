// A boat's oars as hands work them (R28, out of Boat): an oar a side and the rowing place between them laid, the oars drawn sweeping with the stroke, and the hands' work shown falling behind a hurried world (CrewSums.Behind) for the stroke, the sheet, the halyard, the anchor's line and the bucket.
using UnityEngine;

public sealed class BoatRowing
{
    readonly Boat boat;

    public BoatRowing(Boat boat) { this.boat = boat; }

    readonly Transform[] oarVisual = new Transform[2];

    internal const float OarLoom = 0.45f, PaddleLoom = 0.15f;
    public const float PlaceHigh = 0.1f, SeatAft = 0.45f;

    public Handle Place => boat.Handles.Find(h => h.grip == Grip.Rowing);

    public Handle OarOn(int side) => boat.Handles.Find(h => h.grip == Grip.Oar && h.side == side);

    public void Away(int side, bool away)
    {
        var oar = oarVisual[side < 0 ? 0 : 1];
        if (oar != null && oar.gameObject.activeSelf == away) oar.gameObject.SetActive(!away);
    }

    public bool AnyAway => oarVisual[0] != null && !oarVisual[0].gameObject.activeSelf || oarVisual[1] != null && !oarVisual[1].gameObject.activeSelf;

    float strokeBehind, bailBehind, strokeWas, sheetWas, setWas, outWas, clockWas;
    internal float sheetBehind, setBehind, outBehind;
    bool paced;

    public float ShownStroke => boat.Oars != null ? Mathf.Repeat(boat.Oars.Stroke - strokeBehind, 1f) : 0f;

    public float ShownBailClock => GameClock.Time - bailBehind;

    public float BailDip(bool bailing) => bailing && boat.Bilge != null ? Mathf.Abs(Mathf.Sin(ShownBailClock * Mathf.PI / boat.Bilge.scoopPeriod)) * Grips.BailDip : 0f;

    public bool CrewSeated
    {
        get
        {
            if (boat.Crew.Count == 0) return false;
            foreach (var c in boat.Crew)
                if (!(c is ICrewMember m && m.Seated)) return false;
            return true;
        }
    }

    internal void KeepPace()
    {
        var oars = boat.Oars;
        var sail = boat.Sail;
        var anchor = boat.Anchor;
        var bilge = boat.Bilge;
        float stroke = oars != null ? oars.Strokes : 0f, sheet = sail != null ? sail.sheet * 0.02f : 0f, set = sail != null ? sail.set * boat.Rig.SailHeight : 0f, line = anchor != null ? (boat.Gear.ConeOnLine ? boat.SeaAnchor.Out : anchor.Out) : 0f;
        if (paced)
        {
            float times = GameClock.Multiplier > 1f && CrewSeated ? GameClock.Multiplier : 1f, real = GameClock.FrameTookSeconds;
            strokeBehind = CrewSums.Behind(strokeBehind, stroke >= strokeWas ? stroke - strokeWas : stroke, 1f, times, real);
            sheetBehind = CrewSums.Behind(sheetBehind, sheet - sheetWas, Grips.Stroke, times, real);
            setBehind = CrewSums.Behind(setBehind, set - setWas, Grips.Stroke, times, real);
            outBehind = CrewSums.Behind(outBehind, line - outWas, Grips.Stroke, times, real);
            bailBehind = CrewSums.Behind(bailBehind, GameClock.Time - clockWas, bilge != null ? bilge.scoopPeriod : 0f, times, real);
        }
        paced = true;
        strokeWas = stroke;
        sheetWas = sheet;
        setWas = set;
        outWas = line;
        clockWas = GameClock.Time;
    }

    internal void ShowOars()
    {
        for (int i = 0; i < 2; i++)
        {
            if (oarVisual[i] == null) continue;
            var oars = boat.Oars;
            float effort = i == 0 ? oars.port : oars.starboard;
            float sweep = Mathf.Abs(effort) > 0.01f ? Mathf.Sin(ShownStroke * 2f * Mathf.PI) * 30f * Mathf.Sign(effort) : 0f;
            oarVisual[i].localRotation = Quaternion.Euler(0f, (i == 0 ? 1f : -1f) * sweep, 0f);
        }
    }

    public const float OarAbove = 0.012f;

    internal void Build(Transform look, float beamHalf)
    {
        var design = boat.design;
        var trim = boat.trimMaterial;
        var gear = boat.Gear;
        for (int i = 0; i < 2; i++)
        {
            int side = i == 0 ? -1 : 1;
            var oar = new GameObject(side < 0 ? "Port oar" : "Starboard oar").transform;
            oar.SetParent(look, false);
            oar.localPosition = new Vector3(side * beamHalf, 0.05f + (Carved(design) && side > 0 ? OarAbove : 0f), 0f);
            oarVisual[i] = oar;
            float length = Mathf.Clamp(design.beam * 1.4f, 2f, 4.2f);
            if (Raft(design) || Carved(design))
            {
                PartsDrawn.Draw(oar, "Oar", ShipMesh.Build(RaftParts.Oar(side, length * 0.8f, Raft(design) ? RaftParts.RaftLoom : RaftParts.OarInboard)), trim);
                PartsDrawn.Draw(look, side < 0 ? "Port oar's rest" : "Starboard oar's rest", ShipMesh.Build(Carved(design) ? SmallBoatParts.OarPins(design, oar.localPosition) : RaftParts.OarRest(new RaftParts.Raft(design.length, design.beam, design.depth), side, beamHalf)), trim);
            }
            else
            {
                BoatLook.Round(oar, "Shaft", trim, new Vector3(side * length * 0.3f, -0.25f, 0f), 0.05f, length, Quaternion.Euler(0f, 0f, side * -18f + 90f));
                BoatLook.Part(oar, "Blade", trim, new Vector3(side * length * 0.78f, -0.42f - length * 0.12f, 0f), new Vector3(0.5f, 0.04f, 0.16f));
            }
            gear.AddHandle(oar, Grip.Oar, side, new Vector3(-side * 0.35f, 0.12f, 0f)).paddle = design.carved;
        }
        var place = new Vector3(0f, 0.05f, oarVisual[0].localPosition.z);
        gear.AddHandle(look, Grip.Rowing, 0, place + Vector3.up * PlaceHigh).paddle = design.carved;
        if (Raft(design)) PartsDrawn.Draw(look, "Rowing seat", ShipMesh.Build(RaftParts.Seat(new Vector3(0f, 0f, place.z - SeatAft))), trim);
        else if (design.awash) BoatLook.Part(look, "Rowing seat", trim, place + new Vector3(0f, -0.02f, -SeatAft), new Vector3(0.45f, 0.05f, 0.25f));
    }

    internal static bool Raft(BoatDesign d) => d.awash && !d.carved;

    static bool Carved(BoatDesign d) => d.carved && !d.awash;
}
