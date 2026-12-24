using UnityEngine;

// A boat's lines over her side drawn (out of BoatGear): the anchor's stone on its line, over the fore deck's cathead on the ship made as a home; the sea anchor's cone, stowed or streamed; and the painter to the post she is tied to, each sagging by the slack it has.
public sealed class BoatLines
{
    readonly Boat boat;

    public BoatLines(Boat boat) { this.boat = boat; }

    BoatDesign Design => boat.design;
    Transform Here => boat.transform;

    Transform stone, cone;
    Vector3 stoneRest, coneRest;
    LineRenderer anchorLine, painterLine;

    public Vector3 PainterCleat { get; private set; }
    public bool OnTheForeDeck { get; private set; }

    const float ConeLong = 1.6f, ConeStowed = 0.22f;
    const int AnchorBends = 8, PainterBends = 6;

    public Vector3 PlaceAnchor(float floor)
    {
        var anchor = boat.Anchor;
        anchor.cleat = new Vector3(0f, floor + 0.3f, Design.AnchorPostForward);
        OnTheForeDeck = Design.wheel && ShipMade.On;
        return OnTheForeDeck ? ShipGround.Windlass : anchor.cleat;
    }

    public void BuildAnchor(Transform look, Transform stone, Vector3 rest)
    {
        this.stone = stone;
        stoneRest = rest;
        anchorLine = Line(look, "Anchor line", 0.035f, AnchorBends);
        BuildCone(look);
    }

    public Vector3 PlacePainter(float beamHalf) => PainterCleat = boat.Anchor.cleat + new Vector3(-Mathf.Min(0.4f, beamHalf * 0.5f), -0.15f, -0.05f);

    public void BuildPainter(Transform look) => painterLine = Line(look, "Painter", 0.03f, PainterBends);

    void BuildCone(Transform look)
    {
        if (Design.seaAnchorArea <= 0f) return;
        var anchor = boat.Anchor;
        boat.SeaAnchor.cleat = anchor.cleat;
        var go = new GameObject("Sea anchor");
        go.transform.SetParent(look, false);
        go.AddComponent<MeshFilter>().sharedMesh = SeaAnchorCone.Mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = BuildingKit.Of(KitLook.Cloth) is { } cloth ? cloth : boat.trimMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided;
        coneRest = OnTheForeDeck ? ShipGround.ConeLies : anchor.cleat + new Vector3(0f, -0.2f, -0.45f);
        cone = go.transform;
        cone.localPosition = coneRest;
        cone.localScale = Vector3.one * ConeStowed;
    }

    LineRenderer Line(Transform look, string name, float width, int points)
    {
        var on = new GameObject(name);
        on.transform.SetParent(look, false);
        var line = on.AddComponent<LineRenderer>();
        line.sharedMaterial = boat.RopeLook;
        line.widthMultiplier = width;
        line.positionCount = points;
        line.useWorldSpace = true;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.enabled = false;
        return line;
    }

    public void ShowPainter()
    {
        if (painterLine == null) return;
        var tiedTo = boat.Afloat.TiedTo;
        bool tied = tiedTo != null;
        painterLine.enabled = tied;
        if (!tied) return;
        var from = Here.TransformPoint(OnTheForeDeck ? ShipGround.PainterLeads : PainterCleat);
        var to = tiedTo.Top;
        float slack = Mathf.Max(0f, boat.Afloat.TieLength - (to - Here.TransformPoint(PainterCleat)).magnitude);
        for (int i = 0; i < PainterBends; i++)
        {
            float f = i / (PainterBends - 1f);
            painterLine.SetPosition(i, Vector3.Lerp(from, to, f) + Vector3.down * (Mathf.Sin(f * Mathf.PI) * Mathf.Min(slack * 0.4f, 1.5f)));
        }
    }

    public void ShowAnchor()
    {
        if (boat.Anchor is { } lain) boat.Gear.StoneSays.Step(lain.Stone, lain.OnBed && lain.Out > 0f, GameClock.Step);
        if (stone == null) return;
        if (ShowCone()) return;
        var anchor = boat.Anchor;
        bool down = anchor.Out > 0.01f;
        anchorLine.enabled = down;
        if (!down)
        {
            stone.localPosition = stoneRest;
            return;
        }
        if (OnTheForeDeck)
        {
            LeadTheLine(Here.TransformPoint(ShipGround.StoneDrawn(anchor.cleat, Here.InverseTransformPoint(anchor.Stone), anchor.Out)), anchor.Out);
            return;
        }
        var from = Here.TransformPoint(anchor.cleat);
        stone.position = anchor.Stone;
        float slack = Mathf.Max(0f, anchor.Out - (anchor.Stone - from).magnitude);
        for (int i = 0; i < AnchorBends; i++)
        {
            float f = i / (AnchorBends - 1f);
            anchorLine.SetPosition(i, Vector3.Lerp(from, anchor.Stone, f) + Vector3.down * (Mathf.Sin(f * Mathf.PI) * Mathf.Min(slack * 0.45f, 6f)) + Here.right * boat.Gear.StoneSays.Shiver(f, GameClock.Time));
        }
    }

    void LeadTheLine(Vector3 at, float lineOut)
    {
        stone.position = at;
        var from = Here.TransformPoint(ShipGround.Cathead);
        float slack = Mathf.Max(0f, lineOut - (at - from).magnitude);
        anchorLine.SetPosition(0, Here.TransformPoint(ShipGround.Windlass));
        for (int i = 1; i < AnchorBends; i++)
        {
            float f = (i - 1) / (AnchorBends - 2f);
            anchorLine.SetPosition(i, Vector3.Lerp(from, at, f) + Vector3.down * (Mathf.Sin(f * Mathf.PI) * Mathf.Min(slack * 0.45f, 6f)) + Here.right * boat.Gear.StoneSays.Shiver(f, GameClock.Time));
        }
    }

    bool ShowCone()
    {
        if (cone == null) return false;
        var seaAnchor = boat.SeaAnchor;
        bool streamed = boat.Gear.ConeOnLine && seaAnchor.Out > 0.01f;
        if (!streamed)
        {
            cone.localPosition = coneRest;
            cone.localRotation = Quaternion.identity;
            cone.localScale = Vector3.one * ConeStowed;
            return false;
        }
        stone.localPosition = stoneRest;
        anchorLine.enabled = true;
        var post = Here.TransformPoint(OnTheForeDeck ? ShipGround.Windlass : boat.Anchor.cleat);
        var from = Here.TransformPoint(seaAnchor.stem);
        var to = seaAnchor.Cone - from;
        float far = to.magnitude;
        cone.position = seaAnchor.Cone;
        cone.rotation = Quaternion.LookRotation(far > 1e-3f ? to / far : Here.forward, Vector3.up);
        float mouth = Mathf.Sqrt(Mathf.Max(Design.seaAnchorArea, 0.01f) / Mathf.PI);
        cone.localScale = new Vector3(mouth, mouth, mouth * ConeLong) / Mathf.Max(Here.lossyScale.x, 1e-3f);
        float slack = seaAnchor.Taut ? 0f : Mathf.Max(0f, seaAnchor.Out - far);
        anchorLine.SetPosition(0, post);
        for (int i = 1; i < AnchorBends; i++)
        {
            float f = (i - 1) / (AnchorBends - 2f);
            anchorLine.SetPosition(i, Vector3.Lerp(from, seaAnchor.Cone, f) + Vector3.down * (Mathf.Sin(f * Mathf.PI) * Mathf.Min(slack * 0.45f, 6f)));
        }
        return true;
    }
}
