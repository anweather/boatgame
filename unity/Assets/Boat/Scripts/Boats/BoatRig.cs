// A boat's rig (R28, out of Boat): the mast and the others copied from it built and drawn, each sail turned and shaped while it is seen (BoatSails), the pennant (BoatPennant) and the sheets (BoatSheets) with them, the cloth fitted, the mast broken and stepped again, and what the mast and the cloth stand in the way of.
using System.Collections.Generic;
using UnityEngine;

public sealed class BoatRig
{
    readonly Boat boat;
    readonly BoatPennant flag;
    readonly BoatSheets sheets;
    internal readonly BoatSails Sails;
    internal readonly MastDrawn Main = new();
    internal readonly List<MastDrawn> Others = new();

    public BoatRig(Boat boat)
    {
        this.boat = boat;
        flag = new BoatPennant(boat);
        Sails = new BoatSails(boat, this);
        sheets = new BoatSheets(boat, this);
    }

    BoatDesign Design => boat.design;
    Transform Here => boat.transform;

    public float furledDrawn;
    public bool onShipYards;
    float sailOwed;
    Renderer sailRenderer;
    Transform mastLook;
    float brokenLee = 1f;

    public SailCloth Cloth { get; private set; }
    public float ClothArea => Design.SailAreaOf(Cloth);
    public bool MastBroken => boat.Step != null && boat.Step.MastBroken;
    public bool NeedsAMast => boat.Step != null && boat.Step.NeedsAMast;
    float shownStrain;
    public float MastStrain => boat.remote ? shownStrain : boat.Step != null ? boat.Step.MastStrain : 0f;

    public void ShowStrain(float strain) => shownStrain = strain;
    public Vector3 MastFoot => Here.TransformPoint(new Vector3(0f, Design.awash ? 0f : -Design.depth * 0.6f, Design.mastForward));

    public Transform RigOf(int mast) => mast == 0 ? Main.rig : mast - 1 < Others.Count ? Others[mast - 1].rig : null;

    public Vector3 PennantPoints => Main.pennant != null ? Main.pennant.localRotation * Vector3.forward : flag.Way;

    public void BreakMast()
    {
        boat.Step.BreakMast();
        brokenLee = Vector3.Dot(boat.Sail.Force, Here.right) >= 0f ? 1f : -1f;
        if (Main.rig != null) Main.rig.localRotation = Quaternion.Euler(0f, 0f, -brokenLee * 70f);
        FollowRigs(GameClock.Step);
        boat.Tell("The mast broke! Step a spare spar in its place.");
    }

    public void StepMast()
    {
        boat.Step.StepMast(ClothArea);
        if (Main.rig != null) Main.rig.localRotation = Quaternion.identity;
        FollowRigs(GameClock.Step);
        boat.Tell("A new mast. Raise the sail on the halyard.");
    }

    internal void ShowMast(bool broken)
    {
        if (broken && !MastBroken) BreakMast();
        else if (!broken && MastBroken) StepMast();
    }

    public void Fit(SailCloth cloth)
    {
        if (cloth == Cloth && boat.Sail is not { Burnt: > 0f } || Design.sailArea <= 0f) return;
        Cloth = cloth;
        var step = boat.Step;
        step.MastStrength = Design.MastStrengthUnder(cloth);
        if (!MastBroken) foreach (var s in step.Sails) if (!s.Split) s.area = ClothArea / step.Sails.Length;
        var look = Here.Find("Look");
        if (look == null) return;
        if (Main.rig != null)
        {
            Main.rig.gameObject.SetActive(false);
            Gone(Main.rig.gameObject);
        }
        Build(look);
    }

    internal static void Gone(Object thing)
    {
        if (Application.isPlaying) Object.Destroy(thing);
        else Object.DestroyImmediate(thing);
    }

    public const float SailsNear = 300f;
    public const int FarSailsEvery = 4;
    public static int SailsShaped, SailsSkipped;

    internal void ShowResting()
    {
        if (Main.sail == null) return;
        flag.Show(Main.pennant);
        FollowPennants();
    }

    public void Posed(float boom, float fill)
    {
        if (Main.boom == null) return;
        var sets = new float[boat.MastCount];
        for (int m = 0; m < sets.Length; m++)
        {
            var sail = boat.SailOf(m);
            sets[m] = sail.set;
            sail.set = 1f;
            sail.Show(boom);
        }
        Sails.Posed = fill;
        Main.boom.localRotation = Quaternion.Euler(0f, -SailShape.Braced(boom, Design.squareSail, Sails.HeldOff(0)), 0f);
        Sails.Shape(0, boat.Sail, Main, 0f);
        FollowRigs(0f);
        Sails.Posed = float.NaN;
        for (int m = 0; m < sets.Length; m++) boat.SailOf(m).set = sets[m];
    }

    internal void ShowSail()
    {
        if (Main.sail == null) return;
        var sail = boat.Sail;
        float beat = (float)(GameClock.Now % 1000.0);
        float flutter = sail.Luffing && !onShipYards ? Mathf.Sin(beat * 23f) * 2f + Mathf.Sin(beat * 37f) * 1f : 0f;
        Main.boom.localRotation = Quaternion.Euler(0f, -(SailShape.Braced(sail.Boom, Design.squareSail, Sails.HeldOff(0)) + flutter), 0f);
        sailOwed += GameClock.Step;
        bool shape = SailSeen();
        if (shape) Sails.Shape(0, boat.Sail, Main, sailOwed);
        sheets.ShowTuck();
        flag.Show(Main.pennant);
        Sails.ShowTuck(Main);
        FollowRigs(shape ? sailOwed : -1f);
        if (shape) sailOwed = 0f;
        SailsShaped += shape ? 1 : 0;
        SailsSkipped += shape ? 0 : 1;
    }

    bool SailSeen()
    {
        if (sailRenderer == null && Main.sail != null) sailRenderer = Main.sail.GetComponent<Renderer>();
        if (sailRenderer != null && !sailRenderer.isVisible) return false;
        var cam = Camera.main;
        if (cam == null || (cam.transform.position - Here.position).sqrMagnitude < SailsNear * SailsNear) return true;
        return (GameClock.Frame + boat.GetInstanceID()) % FarSailsEvery == 0;
    }

    internal const float SheetHeld = 0.3f;

    void FollowPennants()
    {
        foreach (var o in Others)
            if (o.pennant != null) o.pennant.localRotation = Main.pennant.localRotation;
    }

    void FollowRigs(float shaped)
    {
        for (int i = 0; i < Others.Count; i++)
        {
            var o = Others[i];
            if (o.rig == null) continue;
            o.rig.localRotation = Main.rig.localRotation;
            var own = boat.MastCount > i + 1 ? boat.SailOf(i + 1) : null;
            if (o.boom != null && own != null && o.mesh != null)
            {
                if (shaped >= 0f) ShapeOther(i, o, own, shaped);
            }
            else
            {
                if (o.boom != null) o.boom.localRotation = Main.boom.localRotation;
                if (o.yard != null && Main.yard != null) o.yard.localPosition = Main.yard.localPosition;
            }
            if (o.pennant != null && Main.pennant != null) o.pennant.localRotation = Main.pennant.localRotation;
        }
    }

    void ShapeOther(int i, MastDrawn o, Sail own, float shaped)
    {
        float beat = (float)(GameClock.Now % 1000.0);
        float flutter = own.Luffing && !onShipYards ? Mathf.Sin(beat * 23f + i) * 2f + Mathf.Sin(beat * 37f + i) * 1f : 0f;
        o.boom.localRotation = Quaternion.Euler(0f, -(SailShape.Braced(own.Boom, Design.squareSail, Sails.HeldOff(i + 1)) + flutter), 0f);
        Sails.Shape(i + 1, own, o, shaped);
    }

    public float SailCut(Vector3 from, Vector3 to)
    {
        float cut = 1f;
        if (Main.mesh == null || Main.points == null || Main.sail == null || !Main.sail.gameObject.activeInHierarchy) return cut;
        cut = Mathf.Min(cut, CutBy(Main.sail, from, to));
        foreach (var o in Others)
        {
            if (o.sail != null && o.sail.gameObject.activeInHierarchy) cut = Mathf.Min(cut, CutBy(o.sail, from, to));
        }
        return cut;
    }

    float CutBy(Transform cloth, Vector3 from, Vector3 to) =>
        Mathf.Min(1f, CrewSums.GridCut(cloth.InverseTransformPoint(from), cloth.InverseTransformPoint(to), Main.points, SailShape.Across, SailShape.Up));

    public Vector3 AwayFromMast(Vector3 local, float room)
    {
        if (mastLook == null || !mastLook.gameObject.activeInHierarchy) return local;
        var mast = Here.InverseTransformPoint(mastLook.position);
        if (IntoMast(Here.TransformPoint(new Vector3(local.x, mast.y, local.z)), room) <= 0f) return local;
        var off = new Vector2(local.x - mast.x, local.z - mast.z);
        if (off.sqrMagnitude < 1e-6f) off = Vector2.down;
        off = off.normalized * (room + mastLook.lossyScale.x * 0.5f);
        return new Vector3(mast.x + off.x, local.y, mast.z + off.y);
    }

    public float IntoMast(Vector3 world, float radius)
    {
        if (mastLook == null || !mastLook.gameObject.activeInHierarchy) return float.NegativeInfinity;
        var p = mastLook.InverseTransformPoint(world);
        if (Mathf.Abs(p.y) > 1f) return float.NegativeInfinity;
        var size = mastLook.lossyScale;
        return 0.5f * size.x + radius - new Vector2(p.x * size.x, p.z * size.z).magnitude;
    }

    internal float SailHeight => Sails.Height;

    internal LineRenderer SheetOf(int mast) => sheets.Drawn(mast);

    public LineRenderer SheetDrawn(int mast) => sheets.Drawn(mast);

    public Vector3? SheetMadeFast(int mast) => sheets.MadeFast(mast);

    public Vector3 SheetNearest(Vector3 to) => sheets.Nearest(to);

    public void SheetThroughTheHand() => sheets.Show();

    internal void ShowSheets() => sheets.Show();

    internal void BuildLines(Transform look, float half, float beamHalf, float floor)
    {
        sheets.Build(look, half, beamHalf, floor);
        Sails.BuildTuck(look, boat.RopeLook);
    }

    internal void Build(Transform look)
    {
        if (Design.sailArea <= 0f) return;
        if (Main.mesh != null) Gone(Main.mesh);
        if (Main.trim != null) Gone(Main.trim);
        float mastHeight = Sails.Foot + Sails.Height + 0.4f, foot = -Design.depth * 0.5f;
        Main.rig = new GameObject("Rig").transform;
        Main.rig.SetParent(look, false);
        Main.rig.localPosition = new Vector3(0f, foot, Design.mastForward);
        mastLook = BoatLook.Round(Main.rig, "Mast", boat.trimMaterial, new Vector3(0f, (mastHeight - foot) * 0.5f, 0f), Sails.MastWidth, mastHeight - foot, Quaternion.identity);
        Main.boom = new GameObject("Boom").transform;
        Main.boom.SetParent(Main.rig, false);
        Main.boom.localPosition = new Vector3(0f, -foot, 0f);
        BuildCloth();
        BuildSpars(look);
        Main.fill = 0f;
        Sails.Shape(0, boat.Sail, Main, 0f);
        if (MastBroken) Main.rig.localRotation = Quaternion.Euler(0f, 0f, -brokenLee * 70f);
        BuildPennant(mastHeight - foot);
        BuildOthers(look);
    }

    void BuildCloth()
    {
        var cloth = new GameObject("Sail");
        cloth.transform.SetParent(Main.boom, false);
        Main.sail = cloth.transform;
        Main.points = new Vector3[SailShape.Points];
        Main.mesh = BoatSails.Cloth(Main.points);
        ClothIsNew = true;
        cloth.AddComponent<MeshFilter>().sharedMesh = Main.mesh;
        var drawn = cloth.AddComponent<MeshRenderer>();
        drawn.sharedMaterial = boat.sailMaterial;
        drawn.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided;
        Sails.Look(drawn, 0);
        var bolt = new GameObject(BoltRope);
        bolt.transform.SetParent(cloth.transform, false);
        Main.trim = new Mesh { name = BoltRope, hideFlags = HideFlags.DontSave };
        Main.trim.MarkDynamic();
        bolt.AddComponent<MeshFilter>().sharedMesh = Main.trim;
        bolt.AddComponent<MeshRenderer>().sharedMaterial = BuildingKit.Of(KitLook.Rope) is { } kitRope ? kitRope : boat.RopeLook;
    }

    void BuildSpars(Transform look)
    {
        var trim = boat.trimMaterial;
        float wide = Sails.Width, luff = Sails.Luff;
        if (!Design.squareSail) BoatLook.Round(Main.boom, "Boom spar", trim, new Vector3(0f, Sails.Foot, -luff - wide * 0.5f), 0.05f, wide + 2f * SparPast, Quaternion.Euler(90f, 0f, 0f));
        Main.yard = BoatLook.Round(Main.boom, "Yard", trim, new Vector3(0f, Sails.Foot + Sails.Height, Design.squareSail ? 0f : -(luff + wide + SparPast) * 0.5f), 0.06f, Design.squareSail ? wide * 1.08f : luff + wide + SparPast, Quaternion.Euler(90f, 0f, 0f));
        if (Design.carved == Design.awash || !(BuildingKit.Of(KitLook.Pole) is { } pole)) return;
        mastLook.GetComponent<Renderer>().sharedMaterial = pole;
        Main.yard.GetComponent<Renderer>().sharedMaterial = pole;
        if (!Design.awash) return;
        var partner = look.Find("Mast's partner");
        if (partner != null) Gone(partner.gameObject);
        PartsDrawn.Draw(look, "Mast's partner", ShipMesh.Build(RaftParts.MastPartner(new RaftParts.Raft(Design.length, Design.beam, Design.depth), Design.mastForward, Sails.MastWidth)), trim);
    }

    void BuildPennant(float high)
    {
        Main.pennant = new GameObject("Pennant").transform;
        Main.pennant.SetParent(Main.rig, false);
        Main.pennant.localPosition = new Vector3(0f, high, 0f);
        this.flag.HangRibbon(Main.rig, Design.depth * 0.5f);
        float flag = Mathf.Clamp(Design.sailHeight * 0.18f, 0.2f, 0.8f);
        BoatLook.Part(Main.pennant, "Cloth", boat.sailMaterial, new Vector3(0f, 0f, flag * 0.5f), new Vector3(0.015f, flag * 0.2f, flag));
    }

    void BuildOthers(Transform look)
    {
        foreach (var o in Others)
        {
            if (o.rig != null) Gone(o.rig.gameObject);
            if (o.mesh != null) Gone(o.mesh);
            if (o.trim != null) Gone(o.trim);
        }
        Others.Clear();
        for (int m = 1; m < Sails.Masts; m++) Others.Add(Copied(m, look));
    }

    MastDrawn Copied(int m, Transform look)
    {
        var copy = Object.Instantiate(Main.rig.gameObject, look).transform;
        copy.name = "Rig " + (m + 1);
        copy.localPosition = Main.rig.localPosition + new Vector3(0f, 0f, BoatStep.MastOffset(Design, m));
        var o = new MastDrawn { rig = copy, boom = copy.Find("Boom"), yard = copy.Find("Boom/Yard"), sail = copy.Find("Boom/Sail"), pennant = copy.Find("Pennant") };
        if (o.sail == null) return o;
        o.mesh = Own(Main.mesh, "Sail cloth " + (m + 1), o.sail);
        o.points = (Vector3[])Main.points.Clone();
        Sails.Look(o.sail.GetComponent<MeshRenderer>(), m);
        var rope = o.sail.Find(BoltRope);
        if (rope != null) o.trim = Own(Main.trim, "Bolt rope " + (m + 1), rope);
        return o;
    }

    static Mesh Own(Mesh from, string name, Transform on)
    {
        var mesh = Object.Instantiate(from);
        mesh.name = name;
        mesh.hideFlags = HideFlags.DontSave;
        mesh.MarkDynamic();
        on.GetComponent<MeshFilter>().sharedMesh = mesh;
        return mesh;
    }

    public bool ClothIsNew { get; private set; }

    public const float BurntEdge = 0.05f;

    public void CutCloth(System.Func<float, float, bool> gone, bool all)
    {
        ClothIsNew = false;
        if (Main.mesh == null || Main.sail == null) return;
        const int across = SailShape.Across, up = SailShape.Up;
        var tris = new List<int>(across * up * 6);
        for (int j = 0; j < up; j++)
            for (int i = 0; i < across; i++)
            {
                float ragged = BurntEdge * (Seeded.Unit(1592, i, j) - 0.5f);
                if (gone((i + 0.5f) / across + ragged, (j + 0.5f) / up + ragged)) continue;
                int a = j * (across + 1) + i, b = a + 1, c = a + across + 1, d = c + 1;
                tris.AddRange(new[] { a, c, b, b, c, d });
            }
        Main.mesh.triangles = tris.ToArray();
        Main.sail.gameObject.SetActive(!all);
        sheets.Lead(!all);
    }

    public const string BoltRope = "Bolt rope";
    public const float SparPast = 0.04f;

    public void ClothLooks()
    {
        if (Main.sail != null) Sails.Look(Main.sail.GetComponent<Renderer>(), 0);
        for (int i = 0; i < Others.Count; i++)
            if (Others[i].sail != null) Sails.Look(Others[i].sail.GetComponent<Renderer>(), i + 1);
    }

    internal Renderer ClothOf(int mast)
    {
        var cloth = mast == 0 ? Main.sail : mast - 1 < Others.Count ? Others[mast - 1].sail : null;
        return cloth != null ? cloth.GetComponent<Renderer>() : null;
    }

    internal Quaternion PennantTurn => Main.pennant != null ? Main.pennant.localRotation : Quaternion.identity;
}
