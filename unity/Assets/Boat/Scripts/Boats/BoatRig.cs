// A boat's rig (R28, out of Boat): the mast and each sail's cloth drawn (shaped by SailShape while seen), the other masts' rigs, the sheets and halyards, the pennant in the wind, the cloth fitted, and the mast broken and stepped again.
using System.Collections.Generic;
using UnityEngine;

public sealed class BoatRig
{
    readonly Boat boat;

    public BoatRig(Boat boat) { this.boat = boat; }

    BoatDesign Design => boat.design;
    Transform Here => boat.transform;

    Mesh sailMesh, trimMesh;
    readonly SailTrim.Shape trimShape = new();
    static readonly int SailMetresId = Shader.PropertyToID("_SailMetres");
    public const float CanvasBolt = 0.6f, MatStrip = 0.35f, YardRound = 0.06f;
    Vector3[] sailPoints;
    Transform yardVisual;
    float yardAhead = 1f;
    float sailFill, sailShiver;
    Transform sailVisual, boomVisual, pennant, rig, mastLook;
    Vector3 pennantWay = Vector3.back;
    Vector3 pennantWasAt, pennantGoing;
    bool pennantKnown;
    internal LineRenderer sheetLine;
    LineRenderer otherSheet;
    Handle sheetHandle;

    public float furledDrawn;
    public bool onShipYards;
    readonly SailShape.Hang hang = new();
    float posedFill = float.NaN;
    readonly HashSet<Mesh> stillFurled = new();
    float sailOwed;
    Renderer sailRenderer;
    float brokenLee = 1f;

    public SailCloth Cloth { get; private set; }
    public float ClothArea => Design.SailAreaOf(Cloth);
    public bool MastBroken => boat.Step != null && boat.Step.MastBroken;
    public bool NeedsAMast => boat.Step != null && boat.Step.NeedsAMast;
    float shownStrain;
    public float MastStrain => boat.remote ? shownStrain : boat.Step != null ? boat.Step.MastStrain : 0f;

    public void ShowStrain(float strain) => shownStrain = strain;
    public Vector3 MastFoot => Here.TransformPoint(new Vector3(0f, Design.awash ? 0f : -Design.depth * 0.6f, Design.mastForward));

    public Transform RigOf(int mast) => mast == 0 ? rig : mast - 1 < otherRigs.Count ? otherRigs[mast - 1].rig : null;

    public Vector3 PennantPoints => pennant != null ? pennant.localRotation * Vector3.forward : pennantWay;

    public const float PennantJumps = 25f, PennantSmooth = 0.6f, PennantTurnsFrom = 0.5f, PennantOwnWindPast = 250f, PennantWindEvery = 1f;
    public const float PennantHangs = 80f, PennantLimpBelow = 0.2f, PennantStreamsFrom = 2f;

    Vector3 windHere;
    double windHereAt = double.NegativeInfinity;
    readonly WeatherCells.Systems windSystems = new();

    Vector3 PennantWind()
    {
        var at = Here.position;
        float dt = GameClock.Step;
        if (pennantKnown && dt > 1e-4f)
        {
            var moved = (at - pennantWasAt) / dt;
            moved.y = 0f;
            pennantGoing = moved.magnitude < PennantJumps ? Vector3.Lerp(pennantGoing, moved, 1f - Mathf.Exp(-dt / PennantSmooth)) : Vector3.zero;
        }
        pennantWasAt = at;
        pennantKnown = true;
        var wind = WindAt(at);
        var local = Here.InverseTransformDirection(wind - pennantGoing);
        local.y = 0f;
        return local;
    }

    Vector3 WindAt(Vector3 at)
    {
        var sea = boat.theSea;
        var sky = boat.theSky;
        if (!sea.Here) return Vector3.zero;
        var xz = new Vector2(at.x, at.z);
        if (!sky.Here || !sky.DrivesSea || !Application.isPlaying || (xz - sky.PlaceHere).sqrMagnitude < PennantOwnWindPast * PennantOwnWindPast) return sea.WindAt(at);
        double now = GameClock.World;
        if (now - windHereAt >= PennantWindEvery || now < windHereAt)
        {
            windHereAt = now;
            var inWorld = World.Of(xz);
            var m = WeatherAhead.At(sky.Seed, inWorld, now, Pace.Settings, sky.HourShift, Warmth.Latitude(inWorld.y), windSystems);
            windHere = WeatherHere.Breeze(WeatherHere.Felt(sea.Weather, m.wind, m.local, m.still, sky.Seed, m.weather, Pace.Settings), now, sky.FirstBreezeNow).Wind;
        }
        return windHere * sea.Gust(at);
    }

    public const float RibbonHigh = 1.3f, RibbonLong = 0.8f;
    Transform ribbon;

    void ShowRibbon(Vector3 wind)
    {
        if (ribbon == null) return;
        var told = boat.theSky.Here ? boat.theSky.FirstBreezeNow.Told : SquallSigns.Told.None;
        double now = GameClock.World;
        float pulled = SquallSigns.RibbonPulled(now, told, wind.magnitude), back = SquallSigns.RibbonBack(now, told), beat = (float)(GameClock.Now % 1000.0);
        var way = Quaternion.Euler(0f, 180f * back + (4f + 14f * pulled) * Mathf.Sin(beat * (3f + 15f * pulled)), 0f) * pennantWay;
        float droop = PennantHangs * Mathf.Deg2Rad * (1f - pulled);
        ribbon.localRotation = Quaternion.LookRotation(way * Mathf.Cos(droop) + Vector3.down * Mathf.Sin(droop), Vector3.up);
    }

    void ShowPennant()
    {
        var w = PennantWind();
        ShowRibbon(w);
        if (w.magnitude > PennantTurnsFrom) pennantWay = w.normalized;
        float droop = PennantHangs * Mathf.Deg2Rad * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(PennantLimpBelow, PennantStreamsFrom, w.magnitude)));
        pennant.localRotation = Quaternion.LookRotation(pennantWay * Mathf.Cos(droop) + Vector3.down * Mathf.Sin(droop), Vector3.up);
    }

    public void BreakMast()
    {
        boat.Step.BreakMast();
        brokenLee = Vector3.Dot(boat.Sail.Force, Here.right) >= 0f ? 1f : -1f;
        if (rig != null) rig.localRotation = Quaternion.Euler(0f, 0f, -brokenLee * 70f);
        FollowRigs(GameClock.Step);
        boat.Tell("The mast broke! Step a spare spar in its place.");
    }

    public void StepMast()
    {
        boat.Step.StepMast(ClothArea);
        if (rig != null) rig.localRotation = Quaternion.identity;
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
        if (cloth == Cloth || Design.sailArea <= 0f) return;
        Cloth = cloth;
        var step = boat.Step;
        step.MastStrength = Design.MastStrengthUnder(cloth);
        if (!MastBroken) foreach (var s in step.Sails) if (!s.Split) s.area = ClothArea / step.Sails.Length;
        var look = Here.Find("Look");
        if (look == null) return;
        if (rig != null)
        {
            rig.gameObject.SetActive(false);
            Gone(rig.gameObject);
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
        if (sailVisual == null) return;
        ShowPennant();
        FollowPennants();
    }

    public void Posed(float boom, float fill)
    {
        if (boomVisual == null) return;
        var sets = new float[boat.MastCount];
        for (int m = 0; m < sets.Length; m++)
        {
            var sail = boat.SailOf(m);
            sets[m] = sail.set;
            sail.set = 1f;
            sail.Show(boom);
        }
        posedFill = fill;
        boomVisual.localRotation = Quaternion.Euler(0f, -SailShape.Braced(boom, Design.squareSail, HeldOff(0)), 0f);
        ShapeSail(0f);
        FollowRigs(0f);
        posedFill = float.NaN;
        for (int m = 0; m < sets.Length; m++) boat.SailOf(m).set = sets[m];
    }

    internal void ShowSail()
    {
        if (sailVisual == null) return;
        var sail = boat.Sail;
        float beat = (float)(GameClock.Now % 1000.0);
        float flutter = sail.Luffing && !onShipYards ? Mathf.Sin(beat * 23f) * 2f + Mathf.Sin(beat * 37f) * 1f : 0f;
        boomVisual.localRotation = Quaternion.Euler(0f, -(SailShape.Braced(sail.Boom, Design.squareSail, HeldOff(0)) + flutter), 0f);
        sailOwed += GameClock.Step;
        bool shape = SailSeen();
        if (shape) ShapeSail(sailOwed);
        ShowTuck();
        ShowPennant();
        FollowRigs(shape ? sailOwed : -1f);
        if (shape) sailOwed = 0f;
        SailsShaped += shape ? 1 : 0;
        SailsSkipped += shape ? 0 : 1;
    }

    bool SailSeen()
    {
        if (sailRenderer == null && sailVisual != null) sailRenderer = sailVisual.GetComponent<Renderer>();
        if (sailRenderer != null && !sailRenderer.isVisible) return false;
        var cam = Camera.main;
        if (cam == null || (cam.transform.position - Here.position).sqrMagnitude < SailsNear * SailsNear) return true;
        return (GameClock.Frame + boat.GetInstanceID()) % FarSailsEvery == 0;
    }

    public const float RopeBends = 0.01f;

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

    public Vector3 SheetNearest(Vector3 to)
    {
        if (sheetLine == null) return to;
        var best = sheetLine.GetPosition(0);
        for (int k = 1; k < sheetLine.positionCount; k++)
        {
            var on = Grips.Nearest(sheetLine.GetPosition(k - 1), sheetLine.GetPosition(k), to);
            if ((on - to).sqrMagnitude < (best - to).sqrMagnitude) best = on;
        }
        return best;
    }

    public void SheetThroughTheHand() => ShowSheets();

    internal void ShowSheets()
    {
        if (ShipWalk.Walks(Design) && Design.squareSail)
        {
            ShipSheets();
            return;
        }
        if (sheetLine != null && boomVisual != null)
        {
            sheetLine.SetPosition(0, sheetHandle.transform.position);
            if (Design.squareSail && sailPoints != null)
            {
                var port = boomVisual.TransformPoint(sailPoints[0]);
                var starboard = boomVisual.TransformPoint(sailPoints[SailShape.Across]);
                var cleat = sheetHandle.transform.position;
                var other = Here.TransformPoint(Vector3.Scale(Here.InverseTransformPoint(cleat), new Vector3(-1f, 1f, 1f)));
                bool swap = (port - cleat).sqrMagnitude > (starboard - cleat).sqrMagnitude;
                Through(sheetLine, sheetHandle, swap ? starboard : port);
                if (otherSheet != null)
                {
                    otherSheet.SetPosition(0, other);
                    otherSheet.SetPosition(1, swap ? port : starboard);
                }
            }
            else Through(sheetLine, sheetHandle, boomVisual.TransformPoint(new Vector3(0f, SailFoot, -Luff - SailWidth)));
        }
        foreach (var o in otherRigs)
        {
            if (o.sheet == null || o.boom == null || o.points == null) continue;
            var cleat = o.sheet.transform.position;
            o.sheet.SetPosition(0, cleat);
            if (!Design.squareSail)
            {
                o.sheet.SetPosition(1, o.boom.TransformPoint(new Vector3(0f, SailFoot, -Luff - SailWidth)));
                continue;
            }
            var port = o.boom.TransformPoint(o.points[0]);
            var starboard = o.boom.TransformPoint(o.points[SailShape.Across]);
            o.sheet.SetPosition(1, (port - cleat).sqrMagnitude < (starboard - cleat).sqrMagnitude ? port : starboard);
        }
    }

    void ShipSheets()
    {
        if (sheetLine != null && boomVisual != null && sailPoints != null)
        {
            bool set = boat.Sail.set >= furledDrawn;
            Sheet(sheetLine, boomVisual.TransformPoint(sailPoints[0]), set);
            if (otherSheet != null) Sheet(otherSheet, boomVisual.TransformPoint(sailPoints[SailShape.Across]), set);
        }
        for (int i = 0; i < otherRigs.Count; i++)
        {
            var o = otherRigs[i];
            if (o.sheet == null || o.boom == null || o.points == null) continue;
            var cleat = o.sheet.transform.position;
            var port = o.boom.TransformPoint(o.points[0]);
            var starboard = o.boom.TransformPoint(o.points[SailShape.Across]);
            Sheet(o.sheet, (port - cleat).sqrMagnitude < (starboard - cleat).sqrMagnitude ? port : starboard, boat.SailOf(i + 1).set >= furledDrawn);
        }
    }

    void Sheet(LineRenderer line, Vector3 clew, bool set)
    {
        if (line.enabled != set) line.enabled = set;
        line.SetPosition(0, Here.TransformPoint(ShipPlan.SheetBlock(Design, Here.InverseTransformPoint(clew))));
        line.SetPosition(1, clew);
    }

    internal LineRenderer SheetOf(int mast) => mast >= 1 && mast - 1 < otherRigs.Count ? otherRigs[mast - 1].sheet : null;

    public LineRenderer SheetDrawn(int mast) => mast == 0 ? sheetLine : SheetOf(mast);

    public Vector3? SheetMadeFast(int mast)
    {
        if (mast == 0) return sheetHandle != null ? sheetHandle.transform.position : (Vector3?)null;
        var other = SheetOf(mast);
        return other != null ? other.transform.position : (Vector3?)null;
    }

    internal const float SheetHeld = 0.3f;

    void ShapeSail(float dt) => ShapeSail(0, boat.Sail, sailMesh, trimMesh, sailPoints, boomVisual, yardVisual, ref sailFill, ref sailShiver, ref yardAhead, dt);

    void ShapeSail(int mast, Sail sail, Mesh mesh, Mesh trim, Vector3[] points, Transform boom, Transform yard, ref float fill, ref float shiver, ref float yardSide, float dt)
    {
        if (mesh == null || sail == null) return;
        float set = Mathf.Max(sail.set, 0.02f), tall = SailHeight * set;
        float across = Vector3.Dot(sail.Force, boom.right);
        float want = SailShape.Wanted(across, ClothArea / Masts, set, MastBroken || sail.Split || sail.set < 0.01f);
        fill = SailShape.Eased(fill, want, dt, 0.22f);
        shiver = SailShape.Eased(shiver, sail.Luffing ? 1f : 0f, dt, 0.3f);
        if (!float.IsNaN(posedFill))
        {
            fill = posedFill;
            shiver = 0f;
        }
        float full = Mathf.Abs(fill), side = fill >= 0f ? 1f : -1f;
        if (sail.set < Mathf.Min(furledDrawn, 0.01f) && full < 0.001f && shiver < 0.001f)
        {
            if (!stillFurled.Add(mesh)) return;
        }
        else stillFurled.Remove(mesh);
        float time = (float)(GameClock.Now % 1000.0);
        float wind = Mathf.Clamp01(sail.ApparentWind.magnitude / 12f);
        bool square = Design.squareSail;
        float toBow = Vector3.Dot(boom.right, Here.forward);
        if (Mathf.Abs(toBow) > 0.2f) yardSide = toBow > 0f ? 1f : -1f;
        float ahead = yardSide;
        bool aback = square && side * ahead < 0f;
        var hung = Hung(mast, set, tall, ahead, out float yardRound, out var yardAt);
        SailShape.Shape(points, square, fill, shiver, wind, time, hung, aback, square ? CanvasBolt : MatStrip);
        mesh.vertices = points;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        if (trim != null)
        {
            SailTrim.Build(trimShape, points, SailShape.Across, SailShape.Up, hung.Widest, square, square, yardAt, yardRound);
            trim.Clear();
            trim.SetVertices(trimShape.verts);
            trim.SetNormals(trimShape.normals);
            trim.SetUVs(0, trimShape.uvs);
            trim.SetTriangles(trimShape.tris, 0);
            trim.RecalculateBounds();
        }
        if (yard != null) yard.localPosition = yardAt;
    }

    static readonly bool Tucks = CommandLine.Has(SailShape.TuckedFlag);
    LineRenderer tuckLine;

    bool TucksItsFoot => Tucks && Design.squareSail && Design.awash && !Design.carved;

    void ShowTuck()
    {
        if (tuckLine == null) return;
        bool set = !MastBroken && boat.Sail.set > 0.5f;
        if (tuckLine.enabled != set) tuckLine.enabled = set;
        tuckLine.SetPosition(0, boomVisual.TransformPoint(sailPoints[SailShape.Across / 2]));
        tuckLine.SetPosition(1, yardVisual.position);
    }

    SailShape.Hang Hung(int mast, float set, float tall, float ahead, out float yardRound, out Vector3 yardAt)
    {
        bool square = Design.squareSail;
        float r = MastWidth * 0.5f;
        if (onShipYards && square && mast < ShipPlan.Masts.Length)
        {
            var m = ShipPlan.Masts[mast];
            yardRound = m.diameter * 0.45f;
            SailShape.ShipHang(hang, m, set, yardRound);
            r = m.diameter * 0.5f;
        }
        else
        {
            yardRound = YardRound;
            hang.Even(SailWidth, tall, SailFoot, square ? r + YardRound + SailShape.ClothGap : 0f, square ? 0f : Luff, square ? SailShape.ClothGap * 0.5f + YardRound * 0.5f : float.PositiveInfinity);
        }
        hang.tuck = TucksItsFoot ? SailShape.TuckedUp * set : 0f;
        if (square)
        {
            for (int j = 0; j <= SailShape.Up; j++) hang.clear[j] *= ahead;
            hang.clear[SailShape.Up] = ahead * (r + yardRound);
        }
        yardAt = new Vector3(square ? ahead * (r + yardRound * 0.5f) : 0f, hang.y[SailShape.Up], square ? 0f : -Luff - SailWidth * 0.5f);
        return hang;
    }

    float HeldOff(int mast) => onShipYards && mast < ShipPlan.Masts.Length ? ShipPlan.Masts[mast].bracedShort : SailShape.SquareHeldOff;

    float Luff => Design.squareSail ? 0f : MastWidth * 0.5f + SailShape.ClothGap;

    float MastWidth => 0.08f * Mathf.Max(1f, Design.beam * 0.4f);
    int Masts => Mathf.Max(1, Design.masts);
    internal float SailHeight => Mathf.Sqrt(Design.sailArea / Masts) * (Design.squareSail ? 1f : 1.25f);
    float SailWidth => ClothArea / Masts / Mathf.Max(SailHeight, 0.01f);
    float SailFoot => Mathf.Max(0.4f, Design.sailHeight - SailHeight * 0.5f);

    sealed class OtherRig
    {
        public Transform rig, boom, yard, pennant;
        public Mesh mesh, trim;
        public Vector3[] points;
        public float fill, shiver, ahead = 1f;
        public LineRenderer sheet;
    }

    readonly List<OtherRig> otherRigs = new();
    readonly List<LineRenderer> otherSheets = new();

    void OtherRigs(Transform look)
    {
        foreach (var o in otherRigs)
        {
            if (o.rig != null) Gone(o.rig.gameObject);
            if (o.mesh != null) Gone(o.mesh);
            if (o.trim != null) Gone(o.trim);
        }
        otherRigs.Clear();
        if (rig == null) return;
        for (int m = 1; m < Masts; m++)
        {
            var copy = Object.Instantiate(rig.gameObject, look).transform;
            copy.name = "Rig " + (m + 1);
            copy.localPosition = rig.localPosition + new Vector3(0f, 0f, BoatStep.MastOffset(Design, m));
            var o = new OtherRig { rig = copy, boom = copy.Find("Boom"), yard = copy.Find("Boom/Yard"), pennant = copy.Find("Pennant"), sheet = m - 1 < otherSheets.Count ? otherSheets[m - 1] : null };
            var cloth = copy.Find("Boom/Sail");
            if (cloth != null && sailMesh != null)
            {
                o.mesh = Object.Instantiate(sailMesh);
                o.mesh.name = "Sail cloth " + (m + 1);
                o.mesh.hideFlags = HideFlags.DontSave;
                o.mesh.MarkDynamic();
                o.points = (Vector3[])sailPoints.Clone();
                cloth.GetComponent<MeshFilter>().sharedMesh = o.mesh;
                ClothLook(cloth.GetComponent<MeshRenderer>(), m);
                var rope = cloth.Find(BoltRope);
                if (rope != null && trimMesh != null)
                {
                    o.trim = Object.Instantiate(trimMesh);
                    o.trim.name = "Bolt rope " + (m + 1);
                    o.trim.hideFlags = HideFlags.DontSave;
                    o.trim.MarkDynamic();
                    rope.GetComponent<MeshFilter>().sharedMesh = o.trim;
                }
            }
            otherRigs.Add(o);
        }
    }

    void FollowPennants()
    {
        foreach (var o in otherRigs)
            if (o.pennant != null) o.pennant.localRotation = pennant.localRotation;
    }

    void FollowRigs(float shaped)
    {
        for (int i = 0; i < otherRigs.Count; i++)
        {
            var o = otherRigs[i];
            if (o.rig == null) continue;
            o.rig.localRotation = rig.localRotation;
            var own = boat.MastCount > i + 1 ? boat.SailOf(i + 1) : null;
            if (o.boom != null && own != null && o.mesh != null)
            {
                if (shaped >= 0f) ShapeOther(i, o, own, shaped);
            }
            else
            {
                if (o.boom != null) o.boom.localRotation = boomVisual.localRotation;
                if (o.yard != null && yardVisual != null) o.yard.localPosition = yardVisual.localPosition;
            }
            if (o.pennant != null && pennant != null) o.pennant.localRotation = pennant.localRotation;
        }
    }

    void ShapeOther(int i, OtherRig o, Sail own, float shaped)
    {
        float beat = (float)(GameClock.Now % 1000.0);
        float flutter = own.Luffing && !onShipYards ? Mathf.Sin(beat * 23f + i) * 2f + Mathf.Sin(beat * 37f + i) * 1f : 0f;
        o.boom.localRotation = Quaternion.Euler(0f, -(SailShape.Braced(own.Boom, Design.squareSail, HeldOff(i + 1)) + flutter), 0f);
        ShapeSail(i + 1, own, o.mesh, o.trim, o.points, o.boom, o.yard, ref o.fill, ref o.shiver, ref o.ahead, shaped);
    }

    public float SailCut(Vector3 from, Vector3 to)
    {
        float cut = 1f;
        if (sailMesh == null || sailPoints == null || sailVisual == null || !sailVisual.gameObject.activeInHierarchy) return cut;
        cut = Mathf.Min(cut, CutBy(sailVisual, from, to));
        foreach (var o in otherRigs)
        {
            var cloth = o.boom != null ? o.boom.Find("Sail") : null;
            if (cloth != null && cloth.gameObject.activeInHierarchy) cut = Mathf.Min(cut, CutBy(cloth, from, to));
        }
        return cut;
    }

    float CutBy(Transform cloth, Vector3 from, Vector3 to) =>
        Mathf.Min(1f, CrewSums.GridCut(cloth.InverseTransformPoint(from), cloth.InverseTransformPoint(to), sailPoints, SailShape.Across, SailShape.Up));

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

    internal void Build(Transform look)
    {
        if (Design.sailArea <= 0f) return;
        if (sailMesh != null) Gone(sailMesh);
        if (trimMesh != null) Gone(trimMesh);
        var trim = boat.trimMaterial;
        float mastHeight = SailFoot + SailHeight + 0.4f;
        float foot = -Design.depth * 0.5f;
        rig = new GameObject("Rig").transform;
        rig.SetParent(look, false);
        rig.localPosition = new Vector3(0f, foot, Design.mastForward);
        mastLook = BoatLook.Round(rig, "Mast", trim, new Vector3(0f, (mastHeight - foot) * 0.5f, 0f), MastWidth, mastHeight - foot, Quaternion.identity);
        var pivot = new GameObject("Boom").transform;
        pivot.SetParent(rig, false);
        pivot.localPosition = new Vector3(0f, -foot, 0f);
        boomVisual = pivot;
        var cloth = new GameObject("Sail");
        cloth.transform.SetParent(pivot, false);
        sailVisual = cloth.transform;
        sailMesh = new Mesh { name = "Sail cloth", hideFlags = HideFlags.DontSave };
        sailMesh.MarkDynamic();
        const int across = SailShape.Across, up = SailShape.Up;
        sailPoints = new Vector3[SailShape.Points];
        var uv = new Vector2[sailPoints.Length];
        var tris = new int[across * up * 6];
        for (int j = 0, t = 0; j <= up; j++)
            for (int i = 0; i <= across; i++)
            {
                uv[j * (across + 1) + i] = new Vector2(i / (float)across, j / (float)up);
                if (i == across || j == up) continue;
                int a = j * (across + 1) + i, b = a + 1, c = a + across + 1, d = c + 1;
                tris[t++] = a; tris[t++] = c; tris[t++] = b;
                tris[t++] = b; tris[t++] = c; tris[t++] = d;
            }
        sailMesh.vertices = sailPoints;
        sailMesh.uv = uv;
        sailMesh.triangles = tris;
        cloth.AddComponent<MeshFilter>().sharedMesh = sailMesh;
        var clothRenderer = cloth.AddComponent<MeshRenderer>();
        clothRenderer.sharedMaterial = boat.sailMaterial;
        clothRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided;
        ClothLook(clothRenderer, 0);
        var bolt = new GameObject(BoltRope);
        bolt.transform.SetParent(cloth.transform, false);
        trimMesh = new Mesh { name = BoltRope, hideFlags = HideFlags.DontSave };
        trimMesh.MarkDynamic();
        bolt.AddComponent<MeshFilter>().sharedMesh = trimMesh;
        bolt.AddComponent<MeshRenderer>().sharedMaterial = BuildingKit.Of(KitLook.Rope) is { } kitRope ? kitRope : boat.RopeLook;
        if (!Design.squareSail) BoatLook.Round(pivot, "Boom spar", trim, new Vector3(0f, SailFoot, -Luff - SailWidth * 0.5f), 0.05f, SailWidth + 2f * SparPast, Quaternion.Euler(90f, 0f, 0f));
        yardVisual = BoatLook.Round(pivot, "Yard", trim, new Vector3(0f, SailFoot + SailHeight, Design.squareSail ? 0f : -(Luff + SailWidth + SparPast) * 0.5f), 0.06f, Design.squareSail ? SailWidth * 1.08f : Luff + SailWidth + SparPast, Quaternion.Euler(90f, 0f, 0f));
        if (Design.carved && !Design.awash && BuildingKit.Of(KitLook.Pole) is { } spar)
        {
            mastLook.GetComponent<Renderer>().sharedMaterial = spar;
            yardVisual.GetComponent<Renderer>().sharedMaterial = spar;
        }
        if (Design.awash && !Design.carved && BuildingKit.Of(KitLook.Pole) is { } pole)
        {
            mastLook.GetComponent<Renderer>().sharedMaterial = pole;
            yardVisual.GetComponent<Renderer>().sharedMaterial = pole;
            var partner = look.Find("Mast's partner");
            if (partner != null) Gone(partner.gameObject);
            PartsDrawn.Draw(look, "Mast's partner", ShipMesh.Build(RaftParts.MastPartner(new RaftParts.Raft(Design.length, Design.beam, Design.depth), Design.mastForward, MastWidth)), trim);
        }
        sailFill = 0f;
        ShapeSail(0f);
        if (MastBroken) rig.localRotation = Quaternion.Euler(0f, 0f, -brokenLee * 70f);
        var p = new GameObject("Pennant").transform;
        p.SetParent(rig, false);
        p.localPosition = new Vector3(0f, mastHeight - foot, 0f);
        pennant = p;
        ribbon = null;
        if (Sky.SquallWarns && Design.awash && !Design.carved)
        {
            ribbon = new GameObject("Ribbon").transform;
            ribbon.SetParent(rig, false);
            ribbon.localPosition = new Vector3(0.05f, RibbonHigh - foot, 0f);
            BoatLook.Part(ribbon, "Cloth", boat.sailMaterial, new Vector3(0f, 0f, RibbonLong * 0.5f), new Vector3(0.012f, 0.12f, RibbonLong));
        }
        float flag = Mathf.Clamp(Design.sailHeight * 0.18f, 0.2f, 0.8f);
        BoatLook.Part(p, "Cloth", boat.sailMaterial, new Vector3(0f, 0f, flag * 0.5f), new Vector3(0.015f, flag * 0.2f, flag));
        OtherRigs(look);
    }

    public const string BoltRope = "Bolt rope";
    public const float SparPast = 0.04f;

    public void ClothLooks()
    {
        if (sailVisual != null) ClothLook(sailVisual.GetComponent<Renderer>(), 0);
        for (int i = 0; i < otherRigs.Count; i++)
        {
            var cloth = otherRigs[i].boom != null ? otherRigs[i].boom.Find("Sail") : null;
            if (cloth != null) ClothLook(cloth.GetComponent<Renderer>(), i + 1);
        }
    }

    internal Renderer ClothOf(int mast)
    {
        var cloth = mast == 0 ? sailVisual : mast - 1 < otherRigs.Count && otherRigs[mast - 1].boom != null ? otherRigs[mast - 1].boom.Find("Sail") : null;
        return cloth != null ? cloth.GetComponent<Renderer>() : null;
    }

    internal Quaternion PennantTurn => pennant != null ? pennant.localRotation : Quaternion.identity;

    void ClothLook(Renderer cloth, int mast)
    {
        if (cloth == null) return;
        var block = new MaterialPropertyBlock();
        cloth.GetPropertyBlock(block);
        float wide = SailWidth, tall = SailHeight;
        if (onShipYards && Design.squareSail && mast < ShipPlan.Masts.Length)
        {
            var m = ShipPlan.Masts[mast];
            wide = m.yards[0].length * 0.96f;
            tall = m.yards[1].high - SailShape.ShipFoot(m);
        }
        block.SetVector(SailMetresId, new Vector4(wide, tall, Design.squareSail ? 0f : 1f, Design.squareSail ? CanvasBolt : MatStrip));
        cloth.SetPropertyBlock(block);
    }

    internal void BuildLines(Transform look, float half, float beamHalf, float floor)
    {
        var gear = boat.Gear;
        var trim = boat.trimMaterial;
        var rope = boat.RopeLook;
        sheetHandle = gear.AddHandle(look, Grip.Sheet, 0, new Vector3(beamHalf * 0.5f, Design.awash && !Design.carved ? new RaftParts.Raft(Design.length, Design.beam, Design.depth).Top(beamHalf * 0.5f, 0.06f) + 0.02f : 0.05f, -half + Mathf.Min(1.4f, Design.length * 0.25f)));
        BoatLook.Part(sheetHandle.transform, "Cleat", trim, Vector3.zero, new Vector3(0.12f, 0.05f, 0.05f));
        if (Design.awash && !Design.carved && BuildingKit.Of(KitLook.WornPlank) is { } plank) sheetHandle.GetComponentInChildren<Renderer>().sharedMaterial = plank;
        sheetLine = sheetHandle.gameObject.AddComponent<LineRenderer>();
        sheetLine.sharedMaterial = rope;
        sheetLine.widthMultiplier = 0.02f;
        sheetLine.positionCount = 2;
        sheetLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        otherSheet = null;
        if (Design.squareSail)
        {
            var second = new GameObject("Other sheet");
            second.transform.SetParent(look, false);
            otherSheet = second.AddComponent<LineRenderer>();
            otherSheet.sharedMaterial = rope;
            otherSheet.widthMultiplier = 0.02f;
            otherSheet.positionCount = 2;
            otherSheet.useWorldSpace = true;
            otherSheet.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        tuckLine = null;
        if (TucksItsFoot)
        {
            var tuck = new GameObject("Tuck line");
            tuck.transform.SetParent(look, false);
            tuckLine = tuck.AddComponent<LineRenderer>();
            tuckLine.sharedMaterial = rope;
            tuckLine.widthMultiplier = 0.02f;
            tuckLine.positionCount = 2;
            tuckLine.useWorldSpace = true;
            tuckLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        var halyard = gear.AddHandle(look, Grip.Halyard, 0, new Vector3(0.12f, floor + 0.7f, Design.mastForward));
        BoatLook.Part(halyard.transform, "Line", rope, Vector3.zero, new Vector3(0.03f, 0.25f, 0.03f));
        otherSheets.Clear();
        for (int m = 1; m < Masts; m++)
        {
            float at = Design.mastForward + BoatStep.MastOffset(Design, m);
            var sheet = gear.AddHandle(look, Grip.Sheet, m, new Vector3((m % 2 == 1 ? 1f : -1f) * beamHalf * 0.5f, 0.05f, at - 1.6f));
            BoatLook.Part(sheet.transform, "Cleat", trim, Vector3.zero, new Vector3(0.12f, 0.05f, 0.05f));
            var line = sheet.gameObject.AddComponent<LineRenderer>();
            line.sharedMaterial = rope;
            line.widthMultiplier = 0.02f;
            line.positionCount = 2;
            line.useWorldSpace = true;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            otherSheets.Add(line);
            var raise = gear.AddHandle(look, Grip.Halyard, m, new Vector3(0.12f, floor + 0.7f, at));
            BoatLook.Part(raise.transform, "Line", rope, Vector3.zero, new Vector3(0.03f, 0.25f, 0.03f));
        }
    }
}
