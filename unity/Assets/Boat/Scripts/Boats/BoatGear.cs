// What a boat's crew take hold of (R28, out of Boat; D7): the handles laid with their looks (the tiller or the wheel, the oars, the sheets and halyards, the bucket, the anchor's post, the peg, the painter, the horn, the spare spar), where a hand on each holds it, and the anchor's stone, the sea anchor's cone and the painter drawn on their lines.
using System.Collections.Generic;
using UnityEngine;

public sealed class BoatGear
{
    readonly Boat boat;

    public BoatGear(Boat boat) { this.boat = boat; }

    BoatDesign Design => boat.design;
    Transform Here => boat.transform;

    internal Transform tillerVisual;
    Transform anchorStone, cone;
    Vector3 anchorRest, coneRest;
    LineRenderer anchorLine, painterLine;
    Handle painter, spareSpar;
    Vector3 painterCleat, painterRest;

    public Vector3 PainterCleat => painterCleat;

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

    internal Transform hatchCover;
    Vector3 hatchShut, hatchOpen;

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

    static Material Kit(KitLook look, Material otherwise) => BuildingKit.Of(look) is { } m ? m : otherwise;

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
                var line = h.side > 0 ? boat.Rig.SheetOf(h.side) : boat.Rig.sheetLine;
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
        if (painterLine == null) return;
        var tiedTo = boat.Afloat.TiedTo;
        bool tied = tiedTo != null;
        painterLine.enabled = tied;
        if (!tied) return;
        var from = Here.TransformPoint(onTheForeDeck ? ShipGround.PainterLeads : painterCleat);
        var to = tiedTo.Top;
        float slack = Mathf.Max(0f, boat.Afloat.TieLength - (to - Here.TransformPoint(painterCleat)).magnitude);
        for (int i = 0; i < 6; i++)
        {
            float f = i / 5f;
            painterLine.SetPosition(i, Vector3.Lerp(from, to, f) + Vector3.down * (Mathf.Sin(f * Mathf.PI) * Mathf.Min(slack * 0.4f, 1.5f)));
        }
    }

    internal void ShowAnchor()
    {
        if (boat.Anchor is { } lain) StoneSays.Step(lain.Stone, lain.OnBed && lain.Out > 0f, GameClock.Step);
        if (anchorStone == null) return;
        if (ShowCone()) return;
        var anchor = boat.Anchor;
        bool down = anchor.Out > 0.01f;
        anchorLine.enabled = down;
        if (!down)
        {
            anchorStone.localPosition = anchorRest;
            return;
        }
        if (onTheForeDeck)
        {
            LeadTheLine(Here.TransformPoint(ShipGround.StoneDrawn(anchor.cleat, Here.InverseTransformPoint(anchor.Stone), anchor.Out)), anchor.Out);
            return;
        }
        var from = Here.TransformPoint(anchor.cleat);
        anchorStone.position = anchor.Stone;
        float slack = Mathf.Max(0f, anchor.Out - (anchor.Stone - from).magnitude);
        for (int i = 0; i < 8; i++)
        {
            float f = i / 7f;
            anchorLine.SetPosition(i, Vector3.Lerp(from, anchor.Stone, f) + Vector3.down * (Mathf.Sin(f * Mathf.PI) * Mathf.Min(slack * 0.45f, 6f)) + Here.right * StoneSays.Shiver(f, GameClock.Time));
        }
    }

    void LeadTheLine(Vector3 stone, float lineOut)
    {
        anchorStone.position = stone;
        var from = Here.TransformPoint(ShipGround.Cathead);
        float slack = Mathf.Max(0f, lineOut - (stone - from).magnitude);
        anchorLine.SetPosition(0, Here.TransformPoint(ShipGround.Windlass));
        for (int i = 1; i < 8; i++)
        {
            float f = (i - 1) / 6f;
            anchorLine.SetPosition(i, Vector3.Lerp(from, stone, f) + Vector3.down * (Mathf.Sin(f * Mathf.PI) * Mathf.Min(slack * 0.45f, 6f)) + Here.right * StoneSays.Shiver(f, GameClock.Time));
        }
    }

    bool onTheForeDeck;

    bool ShowCone()
    {
        if (cone == null) return false;
        var seaAnchor = boat.SeaAnchor;
        bool streamed = ConeOnLine && seaAnchor.Out > 0.01f;
        if (!streamed)
        {
            cone.localPosition = coneRest;
            cone.localRotation = Quaternion.identity;
            cone.localScale = Vector3.one * ConeStowed;
            return false;
        }
        anchorStone.localPosition = anchorRest;
        anchorLine.enabled = true;
        var post = Here.TransformPoint(onTheForeDeck ? ShipGround.Windlass : boat.Anchor.cleat);
        var from = Here.TransformPoint(seaAnchor.stem);
        var to = seaAnchor.Cone - from;
        float far = to.magnitude;
        cone.position = seaAnchor.Cone;
        cone.rotation = Quaternion.LookRotation(far > 1e-3f ? to / far : Here.forward, Vector3.up);
        float mouth = Mathf.Sqrt(Mathf.Max(Design.seaAnchorArea, 0.01f) / Mathf.PI);
        cone.localScale = new Vector3(mouth, mouth, mouth * ConeLong) / Mathf.Max(Here.lossyScale.x, 1e-3f);
        float slack = seaAnchor.Taut ? 0f : Mathf.Max(0f, seaAnchor.Out - far);
        anchorLine.SetPosition(0, post);
        for (int i = 1; i < 8; i++)
        {
            float f = (i - 1) / 6f;
            anchorLine.SetPosition(i, Vector3.Lerp(from, seaAnchor.Cone, f) + Vector3.down * (Mathf.Sin(f * Mathf.PI) * Mathf.Min(slack * 0.45f, 6f)));
        }
        return true;
    }

    const float ConeLong = 1.6f, ConeStowed = 0.22f;

    static Mesh coneMesh;

    static Mesh ConeMesh()
    {
        if (coneMesh != null) return coneMesh;
        const int Sides = 16;
        var v = new Vector3[Sides * 2 * 2];
        var t = new int[Sides * 6];
        for (int i = 0; i < Sides; i++)
        {
            float a = i * Mathf.PI * 2f / Sides, b = (i + 1) * Mathf.PI * 2f / Sides;
            var ra = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            var rb = new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f);
            var tip = new Vector3(0f, 0f, 1f);
            int k = i * 4;
            v[k] = ra; v[k + 1] = rb; v[k + 2] = tip; v[k + 3] = tip;
            t[i * 6] = k; t[i * 6 + 1] = k + 2; t[i * 6 + 2] = k + 1;
            t[i * 6 + 3] = k; t[i * 6 + 4] = k + 1; t[i * 6 + 5] = k + 3;
        }
        coneMesh = new Mesh { name = "Sea anchor cone", vertices = v, triangles = t };
        coneMesh.RecalculateNormals();
        coneMesh.RecalculateBounds();
        return coneMesh;
    }

    void BuildCone(Transform look)
    {
        if (Design.seaAnchorArea <= 0f) return;
        var anchor = boat.Anchor;
        boat.SeaAnchor.cleat = anchor.cleat;
        var go = new GameObject("Sea anchor");
        go.transform.SetParent(look, false);
        go.AddComponent<MeshFilter>().sharedMesh = ConeMesh();
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = BuildingKit.Of(KitLook.Cloth) is { } cloth ? cloth : boat.trimMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided;
        coneRest = onTheForeDeck ? ShipGround.ConeLies : anchor.cleat + new Vector3(0f, -0.2f, -0.45f);
        cone = go.transform;
        cone.localPosition = coneRest;
        cone.localScale = Vector3.one * ConeStowed;
    }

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

    static LineRenderer Line(GameObject on, Material rope, float width, int points)
    {
        var line = on.AddComponent<LineRenderer>();
        line.sharedMaterial = rope;
        line.widthMultiplier = width;
        line.positionCount = points;
        line.useWorldSpace = true;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.enabled = false;
        return line;
    }

    internal void BuildHandles(Transform look)
    {
        boat.Handles.Clear();
        if (Design.rowers <= 0 && Design.sailArea <= 0f) return;
        var trim = boat.trimMaterial;
        var rope = boat.RopeLook;
        float half = Design.length * 0.5f, floor = Design.awash ? 0.05f : Design.deckBelow > 0f ? -Design.deckBelow : -Design.depth * 0.6f;
        float beamHalf = HullShape.HalfWidth(Design, 0f);
        float size = HandleSize;

        var pivot = new GameObject("Tiller").transform;
        pivot.SetParent(look, false);
        pivot.localPosition = new Vector3(0f, Design.sheer + 0.05f, -half + 0.05f);
        tillerVisual = pivot;
        bool raft = Design.awash && !Design.carved, carved = Design.carved && !Design.awash, kept = raft || carved;
        var hull = new RaftParts.Raft(Design.length, Design.beam, Design.depth);
        float Floor(float x, float z, float half) => raft ? hull.Top(x, half) : SmallBoatParts.RestIn(Design, x, z, half);
        float Lying(float x, float z, float round) => raft ? hull.RestAt(x, round) : SmallBoatParts.RestIn(Design, x, z, round);
        if (Design.wheel) AddHandle(look, Grip.Tiller, 0, ShipPlan.WheelGrip(0f));
        else
        {
            if (raft)
            {
                pivot.localPosition = RaftParts.SteerPivot(hull);
                PartsDrawn.Draw(pivot, "Tiller", ShipMesh.Build(RaftParts.Tiller(0.9f * size)), trim);
                PartsDrawn.Draw(look, "Steering oar's rest", ShipMesh.Build(RaftParts.SteerRest(hull)), trim);
            }
            else if (carved && Design.rudderArea > 0f && Design.motorPush <= 0f)
            {
                PartsDrawn.Draw(pivot, "Tiller", ShipMesh.Build(RaftParts.Tiller(0.9f * size)), trim);
                PartsDrawn.Draw(look, "Steering oar's pins", ShipMesh.Build(SmallBoatParts.SteerPins(Design, pivot.localPosition)), trim);
            }
            else BoatLook.Part(pivot, "Bar", trim, new Vector3(0f, 0f, 0.45f * size), new Vector3(0.05f, 0.05f, 0.9f * size));
            AddHandle(pivot, Grip.Tiller, 0, new Vector3(0f, 0f, 0.85f * size)).motor = Design.motorPush > 0f;
        }
        var shown = boat.Look;
        shown.NoRudder();
        if (Design.rudderArea > 0f && Design.motorPush <= 0f) shown.BuildRudder(pivot);
        if (Design.motorPush > 0f)
        {
            BoatLook.Part(pivot, "Motor", trim, new Vector3(0f, 0.1f, -0.2f), new Vector3(0.3f, 0.32f, 0.45f));
            BoatLook.Part(pivot, "Leg", trim, new Vector3(0f, -0.45f, -0.25f), new Vector3(0.08f, 0.9f, 0.14f));
        }

        boat.Rowing.Build(look, beamHalf);

        if (Design.sailArea > 0f) boat.Rig.BuildLines(look, half, beamHalf, floor);

        if (!Design.awash)
        {
            var bucket = AddHandle(look, Grip.Bucket, 0, new Vector3(-beamHalf * 0.3f, carved ? Floor(-beamHalf * 0.3f, -0.6f, 0.1f) + 0.11f : floor + 0.1f, -0.6f));
            bucket.carried = true;
            if (carved) PartsDrawn.Draw(bucket.transform, "Bailing jar", ShipMesh.Build(SmallBoatParts.Jar(0.22f, 0.24f)), trim);
            else BoatLook.Round(bucket.transform, "Pail", trim, Vector3.zero, 0.2f, 0.22f, Quaternion.identity);
        }

        var anchor = boat.Anchor;
        anchor.cleat = new Vector3(0f, floor + 0.3f, Design.AnchorPostForward);
        onTheForeDeck = Design.wheel && ShipMade.On;
        var post = AddHandle(look, Grip.Anchor, 0, onTheForeDeck ? ShipGround.Windlass : anchor.cleat);
        if (onTheForeDeck) BoatLook.Round(post.transform, "Coil", rope, new Vector3(0f, -0.12f, 0f), 0.3f, 0.22f, Quaternion.Euler(0f, 0f, 90f));
        else if (kept)
        {
            float foot = Floor(anchor.cleat.x, anchor.cleat.z, 0.045f) - (raft ? 0.08f : 0.01f), head = 0.08f;
            BoatLook.Round(post.transform, "Post", trim, new Vector3(0f, (foot - anchor.cleat.y + head) * 0.5f, 0f), 0.09f, head - (foot - anchor.cleat.y), Quaternion.identity).GetComponent<Renderer>().sharedMaterial = BuildingKit.Of(KitLook.Pole) is { } pole ? pole : trim;
            BoatLook.Round(post.transform, "Coil", rope, new Vector3(0f, Floor(anchor.cleat.x, anchor.cleat.z, 0.15f) - anchor.cleat.y + 0.035f, 0f), 0.3f, 0.07f, Quaternion.identity);
        }
        else
        {
            BoatLook.Round(post.transform, "Post", Design.levels ? Kit(KitLook.Tarred, trim) : trim, new Vector3(0f, -0.12f, 0f), 0.09f, 0.4f, Quaternion.identity);
            BoatLook.Round(post.transform, "Coil", rope, new Vector3(0f, -0.26f, 0f), 0.3f, 0.07f, Quaternion.identity);
        }
        anchorRest = anchor.cleat + new Vector3(Mathf.Min(0.35f, beamHalf * 0.4f), -0.14f, -0.15f);
        if (kept) anchorRest.y = Floor(anchorRest.x, anchorRest.z, 0.2f) + 0.14f;
        if (onTheForeDeck) anchorRest = ShipGround.StoneHangs;
        var stone = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        stone.name = "Anchor stone";
        BoatRig.Gone(stone.GetComponent<Collider>());
        stone.transform.SetParent(look, false);
        stone.transform.localPosition = anchorRest;
        stone.transform.localScale = new Vector3(0.42f, 0.3f, 0.34f);
        stone.GetComponent<MeshFilter>().sharedMesh = FittingMeshes.Of(BoatFittings.Kind.Stone);
        stone.GetComponent<MeshRenderer>().sharedMaterial = BuildingKit.Of(KitLook.Stone, KitTheme.Home, kept || Design.levels) is { } kitStone ? kitStone : trim;
        anchorStone = stone.transform;
        if (kept || Design.levels)
        {
            var lashing = new List<BuiltParts.Part>
            {
                new(BuiltParts.Kind.Collar, KitLook.Rope, BuiltParts.Shape.Torus, Vector3.zero, new Vector3(1.04f, 1.04f, 0.08f), Quaternion.identity, "the anchor stone"),
                new(BuiltParts.Kind.Collar, KitLook.Rope, BuiltParts.Shape.Torus, Vector3.zero, new Vector3(1.04f, 1.04f, 0.08f), Quaternion.Euler(0f, 90f, 0f), "the anchor stone"),
            };
            PartsDrawn.Draw(stone.transform, "Lashing", ShipMesh.Build(lashing), rope);
        }
        var anchorRope = new GameObject("Anchor line");
        anchorRope.transform.SetParent(look, false);
        anchorLine = Line(anchorRope, rope, 0.035f, 8);
        BuildCone(look);

        if (Design.sailArea > 0f)
        {
            var peg = AddHandle(look, Grip.Peg, 0, Design.wheel ? ShipPlan.Peg : new Vector3(-Mathf.Min(0.55f, beamHalf * 0.6f), Design.sheer + 0.12f, -half + 0.5f * size));
            BoatLook.Round(peg.transform, "Peg", kept ? Kit(KitLook.Log, trim) : trim, new Vector3(0f, -0.06f, 0f), 0.05f, 0.24f, Quaternion.identity);
            var helm = boat.Helm;
            helm.pegLashing = BoatLook.Round(peg.transform, "Peg lashing", rope, new Vector3(0.28f, 0.02f, 0f), 0.025f, 0.56f, Quaternion.Euler(0f, 0f, 90f));
            helm.pegLashing.gameObject.SetActive(helm.Pegged);
        }

        if (Design.wheel)
        {
            float middle = (ShipPlan.HatchAft + ShipPlan.HatchFore) * 0.5f, across = ShipPlan.HatchHalf * 2f + 0.1f;
            hatchShut = new Vector3(0f, ShipPlan.MainDeck + 0.05f, middle);
            hatchOpen = new Vector3(ShipPlan.HatchHalf + 0.15f + across * 0.5f, ShipPlan.MainDeck + 0.05f, middle);
            hatchCover = BoatLook.Part(look, "Hatch cover", Kit(KitLook.Tarred, trim), hatchShut, new Vector3(across, 0.08f, ShipPlan.HatchFore - ShipPlan.HatchAft + 0.1f));
            AddHandle(look, Grip.Hatch, 0, new Vector3(ShipPlan.HatchHalf + 0.15f + across * 0.5f, ShipPlan.MainDeck + 0.5f, middle));
            ShowBatten(Battened);
            boat.Harpoon.Build(look, Kit(KitLook.Tarred, trim), rope);
        }

        painterCleat = anchor.cleat + new Vector3(-Mathf.Min(0.4f, beamHalf * 0.5f), -0.15f, -0.05f);
        painterRest = painterCleat + new Vector3(0f, -0.05f, -0.12f);
        if (kept) painterRest.y = Floor(painterRest.x, painterRest.z, 0.13f) + 0.024f;
        if (onTheForeDeck) painterRest = ShipGround.PainterCoiled;
        painter = AddHandle(look, Grip.Painter, 0, painterRest);
        painter.carried = true;
        BoatLook.Round(painter.transform, "Painter coil", rope, Vector3.zero, 0.26f, 0.06f, Quaternion.identity);
        var painterRope = new GameObject("Painter");
        painterRope.transform.SetParent(look, false);
        painterLine = Line(painterRope, rope, 0.03f, 6);

        var horn = AddHandle(look, Grip.Horn, 0, new Vector3(-beamHalf * 0.35f, kept ? Lying(-beamHalf * 0.35f, 0.5f, 0.07f) + 0.07f : floor + 0.1f, 0.5f));
        horn.carried = true;
        var shell = kept ? Kit(KitLook.Tarred, trim) : trim;
        BoatLook.Round(horn.transform, "Horn", shell, new Vector3(0f, 0f, 0.1f), 0.14f, 0.3f, Quaternion.Euler(90f, 0f, 0f));
        BoatLook.Round(horn.transform, "Mouthpiece", shell, new Vector3(0f, 0f, -0.1f), 0.05f, 0.14f, Quaternion.Euler(90f, 0f, 0f));

        var spar = AddHandle(look, Grip.Spar, 0, new Vector3(beamHalf * 0.35f, kept ? Lying(beamHalf * 0.35f, -0.2f, 0.045f) + 0.045f : floor + 0.06f, -0.2f));
        spar.carried = true;
        BoatLook.Round(spar.transform, "Spar", kept ? Kit(KitLook.Log, trim) : trim, Vector3.zero, 0.09f, Mathf.Min(3f, Design.length * 0.6f), Quaternion.Euler(90f, 0f, 0f));
        spareSpar = spar;
    }
}
