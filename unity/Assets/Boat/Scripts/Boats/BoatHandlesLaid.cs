using System.Collections.Generic;
using UnityEngine;

// A boat's handles laid with their looks as she is built (out of BoatGear): the tiller or the wheel, the oars, the sheets and halyards, the bucket, the anchor's post and its stone, the peg, the hatch and the harpoon gun, the painter, the horn, the rail with its peg (-find-the-way) and the spare spar, each at its place on a raft's logs, in a carved hull or on a deck, always in this order (a boat's Handles are told apart by it on every machine).
public sealed class BoatHandlesLaid
{
    readonly Boat boat;
    readonly BoatGear gear;
    readonly Transform look;
    readonly Material trim;
    readonly float half, floor, beamHalf, size;
    readonly bool raft, carved, kept;
    readonly RaftParts.Raft logs;

    BoatDesign Design => boat.design;
    Material Rope => boat.RopeLook;

    public BoatHandlesLaid(Boat boat, Transform look)
    {
        this.boat = boat;
        this.look = look;
        gear = boat.Gear;
        trim = boat.trimMaterial;
        half = Design.length * 0.5f;
        floor = Design.awash ? 0.05f : Design.deckBelow > 0f ? -Design.deckBelow : -Design.depth * 0.6f;
        beamHalf = HullShape.HalfWidth(Design, 0f);
        size = Grips.HandleSize(Design.length);
        raft = Design.awash && !Design.carved;
        carved = Design.carved && !Design.awash;
        kept = raft || carved;
        logs = new RaftParts.Raft(Design.length, Design.beam, Design.depth);
    }

    public void Lay()
    {
        boat.Handles.Clear();
        if (Design.rowers <= 0 && Design.sailArea <= 0f) return;
        Tiller();
        boat.Rowing.Build(look, beamHalf);
        if (Design.sailArea > 0f) boat.Rig.BuildLines(look, half, beamHalf, floor);
        if (!Design.awash) Bucket();
        if (raft) Bailer();
        AnchorPost();
        AnchorStone();
        if (Design.sailArea > 0f) Peg();
        if (Design.wheel) HatchAndHarpoon();
        Painter();
        Horn();
        if (RailPegPlan.Laid(Design)) gear.RailPeg.Lay(look);
        SpareSpar();
    }

    float Floor(float x, float z, float half) => raft ? logs.Top(x, half) : SmallBoatParts.RestIn(Design, x, z, half);

    float Lying(float x, float z, float round) => raft ? logs.RestAt(x, round) : SmallBoatParts.RestIn(Design, x, z, round);

    static Material Kit(KitLook look, Material otherwise) => BuildingKit.Of(look) is { } m ? m : otherwise;

    void Tiller()
    {
        var pivot = new GameObject("Tiller").transform;
        pivot.SetParent(look, false);
        pivot.localPosition = new Vector3(0f, Design.sheer + 0.05f, -half + 0.05f);
        gear.tillerVisual = pivot;
        if (Design.wheel) gear.AddHandle(look, Grip.Tiller, 0, ShipPlan.WheelGrip(0f));
        else
        {
            TillerBar(pivot);
            gear.AddHandle(pivot, Grip.Tiller, 0, new Vector3(0f, 0f, 0.85f * size)).motor = Design.motorPush > 0f;
        }
        var shown = boat.Look;
        shown.NoRudder();
        if (Design.rudderArea > 0f && Design.motorPush <= 0f) shown.BuildRudder(pivot);
        if (Design.motorPush <= 0f) return;
        BoatLook.Part(pivot, "Motor", trim, new Vector3(0f, 0.1f, -0.2f), new Vector3(0.3f, 0.32f, 0.45f));
        BoatLook.Part(pivot, "Leg", trim, new Vector3(0f, -0.45f, -0.25f), new Vector3(0.08f, 0.9f, 0.14f));
    }

    void TillerBar(Transform pivot)
    {
        if (raft)
        {
            pivot.localPosition = RaftParts.SteerPivot(logs);
            PartsDrawn.Draw(pivot, "Tiller", ShipMesh.Build(RaftParts.Tiller(0.9f * size)), trim);
            PartsDrawn.Draw(look, "Steering oar's rest", ShipMesh.Build(RaftParts.SteerRest(logs)), trim);
        }
        else if (carved && Design.rudderArea > 0f && Design.motorPush <= 0f)
        {
            PartsDrawn.Draw(pivot, "Tiller", ShipMesh.Build(RaftParts.Tiller(0.9f * size)), trim);
            PartsDrawn.Draw(look, "Steering oar's pins", ShipMesh.Build(SmallBoatParts.SteerPins(Design, pivot.localPosition)), trim);
        }
        else BoatLook.Part(pivot, "Bar", trim, new Vector3(0f, 0f, 0.45f * size), new Vector3(0.05f, 0.05f, 0.9f * size));
    }

    void Bucket()
    {
        var bucket = gear.AddHandle(look, Grip.Bucket, 0, new Vector3(-beamHalf * 0.3f, carved ? Floor(-beamHalf * 0.3f, -0.6f, 0.1f) + 0.11f : floor + 0.1f, -0.6f));
        bucket.carried = true;
        if (carved) PartsDrawn.Draw(bucket.transform, "Bailing jar", ShipMesh.Build(SmallBoatParts.Jar(0.22f, 0.24f)), trim);
        else BoatLook.Round(bucket.transform, "Pail", trim, Vector3.zero, 0.2f, 0.22f, Quaternion.identity);
    }

    void Bailer()
    {
        const float x = 0.75f, z = 1.35f;
        var bailer = gear.AddHandle(look, Grip.Bucket, 0, new Vector3(x, Floor(x, z, 0.1f) + 0.11f, z));
        bailer.carried = true;
        PartsDrawn.Draw(bailer.transform, "Bailing jar", ShipMesh.Build(SmallBoatParts.Jar(0.22f, 0.24f)), trim);
    }

    void AnchorPost()
    {
        var post = gear.AddHandle(look, Grip.Anchor, 0, gear.lines.PlaceAnchor(floor)).transform;
        var cleat = boat.Anchor.cleat;
        if (gear.lines.OnTheForeDeck) BoatLook.Round(post, "Coil", Rope, new Vector3(0f, -0.12f, 0f), 0.3f, 0.22f, Quaternion.Euler(0f, 0f, 90f));
        else if (kept)
        {
            float foot = Floor(cleat.x, cleat.z, 0.045f) - (raft ? 0.08f : 0.01f), head = 0.08f;
            BoatLook.Round(post, "Post", trim, new Vector3(0f, (foot - cleat.y + head) * 0.5f, 0f), 0.09f, head - (foot - cleat.y), Quaternion.identity).GetComponent<Renderer>().sharedMaterial = Kit(KitLook.Pole, trim);
            BoatLook.Round(post, "Coil", Rope, new Vector3(0f, Floor(cleat.x, cleat.z, 0.15f) - cleat.y + 0.035f, 0f), 0.3f, 0.07f, Quaternion.identity);
        }
        else
        {
            BoatLook.Round(post, "Post", Design.levels ? Kit(KitLook.Tarred, trim) : trim, new Vector3(0f, -0.12f, 0f), 0.09f, 0.4f, Quaternion.identity);
            BoatLook.Round(post, "Coil", Rope, new Vector3(0f, -0.26f, 0f), 0.3f, 0.07f, Quaternion.identity);
        }
    }

    Vector3 StoneRest()
    {
        if (gear.lines.OnTheForeDeck) return ShipGround.StoneHangs;
        var rest = boat.Anchor.cleat + new Vector3(Mathf.Min(0.35f, beamHalf * 0.4f), -0.14f, -0.15f);
        if (kept) rest.y = Floor(rest.x, rest.z, 0.2f) + 0.14f;
        return rest;
    }

    void AnchorStone()
    {
        var rest = StoneRest();
        var stone = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        stone.name = "Anchor stone";
        BoatRig.Gone(stone.GetComponent<Collider>());
        stone.transform.SetParent(look, false);
        stone.transform.localPosition = rest;
        stone.transform.localScale = new Vector3(0.42f, 0.3f, 0.34f);
        stone.GetComponent<MeshFilter>().sharedMesh = FittingMeshes.Of(BoatFittings.Kind.Stone);
        stone.GetComponent<MeshRenderer>().sharedMaterial = BuildingKit.Of(KitLook.Stone, KitTheme.Home, kept || Design.levels) is { } kitStone ? kitStone : trim;
        if (kept || Design.levels) PartsDrawn.Draw(stone.transform, "Lashing", ShipMesh.Build(new List<BuiltParts.Part> { StoneTurn(Quaternion.identity), StoneTurn(Quaternion.Euler(0f, 90f, 0f)) }), Rope);
        gear.lines.BuildAnchor(look, stone.transform, rest);
    }

    static BuiltParts.Part StoneTurn(Quaternion turn) =>
        new(BuiltParts.Kind.Collar, KitLook.Rope, BuiltParts.Shape.Torus, Vector3.zero, new Vector3(1.04f, 1.04f, 0.08f), turn, "the anchor stone");

    void Peg()
    {
        var peg = gear.AddHandle(look, Grip.Peg, 0, Design.wheel ? ShipPlan.Peg : new Vector3(-Mathf.Min(0.55f, beamHalf * 0.6f), Design.sheer + 0.12f, -half + 0.5f * size));
        BoatLook.Round(peg.transform, "Peg", kept ? Kit(KitLook.Log, trim) : trim, new Vector3(0f, -0.06f, 0f), 0.05f, 0.24f, Quaternion.identity);
        var helm = boat.Helm;
        helm.pegLashing = BoatLook.Round(peg.transform, "Peg lashing", Rope, new Vector3(0.28f, 0.02f, 0f), 0.025f, 0.56f, Quaternion.Euler(0f, 0f, 90f));
        helm.pegLashing.gameObject.SetActive(helm.Pegged);
    }

    void HatchAndHarpoon()
    {
        float middle = (ShipPlan.HatchAft + ShipPlan.HatchFore) * 0.5f, across = ShipPlan.HatchHalf * 2f + 0.1f;
        var shut = new Vector3(0f, ShipPlan.MainDeck + 0.05f, middle);
        var open = new Vector3(ShipPlan.HatchHalf + 0.15f + across * 0.5f, ShipPlan.MainDeck + 0.05f, middle);
        gear.Hatch(BoatLook.Part(look, "Hatch cover", Kit(KitLook.Tarred, trim), shut, new Vector3(across, 0.08f, ShipPlan.HatchFore - ShipPlan.HatchAft + 0.1f)), shut, open);
        gear.AddHandle(look, Grip.Hatch, 0, new Vector3(ShipPlan.HatchHalf + 0.15f + across * 0.5f, ShipPlan.MainDeck + 0.5f, middle));
        gear.ShowBatten(gear.Battened);
        boat.Harpoon.Build(look, Kit(KitLook.Tarred, trim), Rope);
    }

    void Painter()
    {
        var rest = gear.lines.PlacePainter(beamHalf) + new Vector3(0f, -0.05f, -0.12f);
        if (kept) rest.y = Floor(rest.x, rest.z, 0.13f) + 0.024f;
        if (gear.lines.OnTheForeDeck) rest = ShipGround.PainterCoiled;
        var painter = gear.AddHandle(look, Grip.Painter, 0, rest);
        painter.carried = true;
        BoatLook.Round(painter.transform, "Painter coil", Rope, Vector3.zero, 0.26f, 0.06f, Quaternion.identity);
        gear.lines.BuildPainter(look);
    }

    void Horn()
    {
        var horn = gear.AddHandle(look, Grip.Horn, 0, new Vector3(-beamHalf * 0.35f, kept ? Lying(-beamHalf * 0.35f, 0.5f, 0.07f) + 0.07f : floor + 0.1f, 0.5f));
        horn.carried = true;
        var shell = kept ? Kit(KitLook.Tarred, trim) : trim;
        BoatLook.Round(horn.transform, "Horn", shell, new Vector3(0f, 0f, 0.1f), 0.14f, 0.3f, Quaternion.Euler(90f, 0f, 0f));
        BoatLook.Round(horn.transform, "Mouthpiece", shell, new Vector3(0f, 0f, -0.1f), 0.05f, 0.14f, Quaternion.Euler(90f, 0f, 0f));
    }

    void SpareSpar()
    {
        var spar = gear.AddHandle(look, Grip.Spar, 0, new Vector3(beamHalf * 0.35f, kept ? Lying(beamHalf * 0.35f, -0.2f, 0.045f) + 0.045f : floor + 0.06f, -0.2f));
        spar.carried = true;
        BoatLook.Round(spar.transform, "Spar", kept ? Kit(KitLook.Log, trim) : trim, Vector3.zero, 0.09f, Mathf.Min(3f, Design.length * 0.6f), Quaternion.Euler(90f, 0f, 0f));
        gear.spareSpar = spar;
    }
}
