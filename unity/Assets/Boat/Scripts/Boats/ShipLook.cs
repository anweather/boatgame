using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The ship drawn from the building kit (B261): her parts (ShipParts, ShipMesh) made into a mesh a kit look, each drawn in that look's material from the scene's kit, in place of the plain hull and deck the boat draws for itself (whose shape, the sea's mask inside her and the sails' cloth stay). The furled sails along each yard show while that mast's sail is down, and the boat's own cloth and yard for that mast only while it is set; the boat's own masts, plain hull and deck stay hidden after she is unstowed (B361: before, unstowing showed them again, the plain deck over her hatch's stair and a yard lying fore and aft through her). It hands the sea her hull's shape (B301: a table of her half-width by length and height, ShipMesh.HullHalves, and where she lies), so the sea is not drawn inside her. Her 24 oars are drawn out through her ports and posed each frame by the stroke her rowing station gives (ShipOars, B349); her hands at her lines (B363) are drawn as the city's people (PeopleShapes, B368), walking, standing and hauling, with an empty place beside each on her lower deck for a figure; with nobody at her oars and nobody rowing a few seconds, moored or under sail, they lie shipped in a rack along her lower deck's sides (T116, B366). Each mast's yards, their lashings and blocks and its furled sail turn about the mast with the sail's brace (C181, "Yards n"), the cloth hung before them. With -ship-made (ShipMade.On) the ship made as a home is drawn in place of the parts list, on the same pivots (ShipMadeShown), dressed by her story (Story): her masts, yards, furled sails, wheel, oars and hands move as before.
[RequireComponent(typeof(Boat))]
public class ShipLook : MonoBehaviour
{
    public const string Named = "Ship's parts";
    public const float FurledBelow = 0.05f;
    public bool byRole;

    readonly List<(int mast, Renderer drawn)> furled = new List<(int, Renderer)>();
    Transform wheel;
    Transform[] yards = new Transform[0];
    Transform[] falls = new Transform[0];
    float[] fellAt = new float[0], fallSide = new float[0];
    PatchesShown patches;

    public const float MastLies = 80f, MastFallPull = 26f;
    Transform[] oars = new Transform[0];
    float lastRowed = float.NegativeInfinity;
    Boat boat;
    Texture2D hullHalves;
    float hullMost;
    public int Triangles { get; private set; }
    public int Pieces { get; private set; }

    public const float LampFrom = 17.6f, LampTo = 6.4f, LampBright = 2.6f, LampReach = 7f, DayBelowBright = 0.9f, DayBelowReach = 7f, DayRises = 1.2f;
    public static readonly Color LampColour = new(1f, 0.72f, 0.42f), DayBelowColour = new(0.86f, 0.9f, 1f);

    public const int StoryRows = 710;

    public ShipStory Story { get; } = ShipStory.Asked(CommandLine.Given);
    ShipMadeShown made;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void PlaceRows() => MenuRows.Place(StoryRows, true, add =>
    {
        var ship = ShipMade.On && OwnRafts.Instance != null && OwnRafts.Instance.ship != null ? OwnRafts.Instance.ship.GetComponent<ShipLook>() : null;
        if (ship == null || ship.boat == null || ship.boat.remote) return;
        foreach (var k in ShipMade.Keepsakes)
            if (!Contains(ship.Story.Gifts, k.gift))
            {
                add("The ship's next keepsake: " + k.what, () => ship.Story.CallAt(k.gift));
                break;
            }
        add(ship.Story.LastNight ? "Not yet the last voyage" : "The night before the last voyage", () => ship.Story.BeforeTheLastVoyage(!ship.Story.LastNight));
        add("The ship new from the yard", () => ship.Story.Take(""));
    });

    public bool CalledAt(string city, string gift)
    {
        if (!Story.CallAt(gift)) return false;
        KeepSoon.Ask("the ship called at a city");
        foreach (var k in ShipMade.Keepsakes)
            if (k.gift == gift) boat.Tell($"{city} gives the ship {k.what}. It hangs {k.where}.");
        Debug.Log($"SHIP called at {city}: {gift} aboard");
        return true;
    }

    static bool Contains(IReadOnlyList<string> gifts, string gift)
    {
        foreach (string g in gifts) if (g == gift) return true;
        return false;
    }

    readonly List<Light> lamps = new List<Light>(), daysBelow = new List<Light>();

    void Start()
    {
        boat = GetComponent<Boat>();
        boat.Rig.furledDrawn = FurledBelow;
        boat.Rig.onShipYards = true;
        boat.Rig.ClothLooks();
        Draw();
        LightsBelow();
        boat.HideWhileStowed();
        MakeHullHalves();
    }

    void MakeHullHalves()
    {
        var d = boat.design;
        var halves = ShipMesh.HullHalves(d, out hullMost);
        hullHalves = new Texture2D(ShipMesh.HullAlong, ShipMesh.HullUp, TextureFormat.RFloat, false, true) { name = "Ship hull halves", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
        hullHalves.SetPixelData(halves, 0);
        hullHalves.Apply(false, true);
        SeaKeptOut.Shape(hullHalves, hullMost);
    }

    void OnDisable() => SeaKeptOut.Off();

    void OnDestroy() => made?.LetGo();

    public void Draw()
    {
        var old = transform.Find(Named);
        if (old != null) Destroy(old.gameObject);
        var root = new GameObject(Named).transform;
        root.SetParent(transform, false);
        var fixedParts = new List<BuiltParts.Part>();
        var sails = new Dictionary<int, List<BuiltParts.Part>>();
        var turning = new List<BuiltParts.Part>();
        var braced = new Dictionary<int, List<BuiltParts.Part>>();
        var standing = new Dictionary<int, List<BuiltParts.Part>>();
        foreach (var p in ShipMade.On ? new List<BuiltParts.Part>() : ShipParts.All)
        {
            if (p.kind is BuiltParts.Kind.Wheel or BuiltParts.Kind.Spoke) turning.Add(p);
            else if (p.kind == BuiltParts.Kind.FurledSail)
            {
                int m = MastOf(p.owner);
                if (!sails.TryGetValue(m, out var l)) sails[m] = l = new List<BuiltParts.Part>();
                l.Add(p);
            }
            else if (OnAYard(p))
            {
                int m = MastOf(p.owner);
                if (!braced.TryGetValue(m, out var l)) braced[m] = l = new List<BuiltParts.Part>();
                l.Add(p);
            }
            else if (!byRole && StandsOn(p) is int sm && sm >= 0)
            {
                if (!standing.TryGetValue(sm, out var l)) standing[sm] = l = new List<BuiltParts.Part>();
                l.Add(p);
            }
            else fixedParts.Add(p);
        }
        Triangles = 0;
        Pieces = 0;
        if (byRole)
            for (int g = 0; g < BoatWorkbenchPlan.GroupNames.Length; g++)
            {
                var role = new GameObject(BoatWorkbenchPlan.GroupNames[g]).transform;
                role.SetParent(root, false);
                foreach (var (key, piece) in ShipMesh.Build(fixedParts.FindAll(p => (int)PartRoles.Of(p) == g))) Make(role, key.look + (key.wet ? " wet" : ""), key.look, key.wet, piece);
            }
        else
            foreach (var (key, piece) in ShipMesh.Build(fixedParts)) Make(root, key.look + (key.wet ? " wet" : ""), key.look, key.wet, piece);
        furled.Clear();
        yards = new Transform[ShipPlan.Masts.Length];
        falls = new Transform[ShipPlan.Masts.Length];
        fellAt = new float[ShipPlan.Masts.Length];
        fallSide = new float[ShipPlan.Masts.Length];
        System.Array.Fill(fellAt, -1f);
        foreach (var mast in ShipPlan.Masts)
        {
            var fall = new GameObject($"Mast {mast.index}").transform;
            fall.SetParent(root, false);
            fall.localPosition = new Vector3(0f, mast.Foot, mast.z);
            falls[mast.index] = fall;
            var stands = new GameObject("Standing").transform;
            stands.SetParent(fall, false);
            stands.localPosition = -fall.localPosition;
            if (standing.TryGetValue(mast.index, out var spar))
                foreach (var (key, piece) in ShipMesh.Build(spar)) Make(stands, "Mast " + key.look, key.look, key.wet, piece);
            var turn = new GameObject($"Yards {mast.index}").transform;
            turn.SetParent(fall, false);
            turn.localPosition = new Vector3(0f, -mast.Foot, 0f);
            var onIt = new GameObject("On the mast").transform;
            onIt.SetParent(turn, false);
            onIt.localPosition = new Vector3(0f, 0f, -mast.z);
            yards[mast.index] = turn;
            if (braced.TryGetValue(mast.index, out var spars))
                foreach (var (key, piece) in ShipMesh.Build(spars)) Make(onIt, "Yard " + key.look, key.look, key.wet, piece);
            if (sails.TryGetValue(mast.index, out var list))
                foreach (var (key, piece) in ShipMesh.Build(list)) furled.Add((mast.index, Make(onIt, $"Furled sail {mast.index}", key.look, key.wet, piece)));
        }
        wheel = new GameObject("Wheel").transform;
        wheel.SetParent(root, false);
        wheel.localPosition = ShipPlan.WheelHub;
        var onAxle = new GameObject("On its axle").transform;
        onAxle.SetParent(wheel, false);
        onAxle.localPosition = -ShipPlan.WheelHub;
        foreach (var (key, piece) in ShipMesh.Build(turning)) Make(onAxle, "Wheel " + key.look, key.look, key.wet, piece);
        if (ShipMade.On) DrawMade(root, onAxle);
        DrawOars(root);
        DrawHands(root);
        HidePlainHull();
    }

    void DrawMade(Transform root, Transform onAxle)
    {
        made ??= new ShipMadeShown(boat, this, Story);
        made.Under(root, onAxle, System.Array.ConvertAll(falls, f => f.Find("Standing")), System.Array.ConvertAll(yards, y => y.Find("On the mast")));
    }

    public void Furled(IEnumerable<(int mast, Renderer drawn)> sails)
    {
        furled.Clear();
        furled.AddRange(sails);
        Triangles = made.Triangles;
        Pieces = made.Draws;
    }

    void DrawOars(Transform root)
    {
        var pieces = ShipMesh.Build(ShipOars.Parts());
        oars = new Transform[ShipOars.Count];
        var places = new GameObject("Places at the oars").transform;
        places.SetParent(root, false);
        for (int i = 0; i < ShipOars.Count; i++)
        {
            var oar = new GameObject("Oar " + i).transform;
            oar.SetParent(root, false);
            oar.localPosition = ShipOars.Ports[i];
            oar.localRotation = ShipOars.Pose(i, 0f, 0f, false);
            foreach (var (key, piece) in pieces) Make(oar, "Oar " + key.look, key.look, key.wet, piece);
            oars[i] = oar;
            var place = new GameObject("Place at oar " + i).transform;
            place.SetParent(places, false);
            place.localPosition = ShipOars.FigureAt(i);
        }
    }

    public sealed class DrawnElsewhere
    {
        public System.Action<ShipLook, int, Transform, ShipLineHands.Hand, float> by;
    }

    public static readonly DrawnElsewhere HandsDrawn = new();

    ShipLineHands hands;
    Transform[] handFigures = new Transform[0];
    MeshFilter[] handShapes = new MeshFilter[0];
    float[] handWalked = new float[0];
    Vector3[] handWas = new Vector3[0];
    bool handsPlaced;
    public ShipLineHands Hands => hands;
    public const float HandTall = 1.72f, StrideMetres = 1.4f;
    static readonly Dictionary<(PeopleShapes.Frame, int), Mesh> handPoses = new();

    void DrawHands(Transform root)
    {
        int masts = Mathf.Max(1, boat.MastCount);
        hands = new ShipLineHands(masts);
        handsPlaced = false;
        handFigures = new Transform[masts];
        handShapes = new MeshFilter[masts];
        handWalked = new float[masts];
        handWas = new Vector3[masts];
        var crew = new GameObject("Hands at the lines").transform;
        crew.SetParent(root, false);
        var looks = HandLooks();
        for (int m = 0; m < masts; m++)
        {
            var figure = new GameObject("Hand at mast " + m).transform;
            figure.SetParent(crew, false);
            figure.localScale = Vector3.one * HandTall;
            handShapes[m] = figure.gameObject.AddComponent<MeshFilter>();
            handShapes[m].sharedMesh = HandPose(PeopleShapes.Frame.Stand, 0);
            var shown = figure.gameObject.AddComponent<MeshRenderer>();
            shown.sharedMaterials = looks;
            shown.enabled = HandsDrawn.by == null;
            figure.gameObject.SetActive(false);
            handFigures[m] = figure;
        }
    }

    public static Material[] HandLooks()
    {
        var cloth = BuildingKit.Of(KitLook.Cloth, KitTheme.Home, false);
        var skin = BuildingKit.Of(KitLook.Mat, KitTheme.Home, false);
        Material Tinted(Material from, Color c)
        {
            if (from == null) return null;
            var m = new Material(from) { name = "Ship's hand " + c };
            m.SetColor("_BaseColor", c);
            return m;
        }
        var looks = new Material[PeopleShapes.Parts];
        looks[PeopleShapes.Skin] = Tinted(skin, Swatches.Of(Substance.Skin).colour);
        looks[PeopleShapes.Cloth] = cloth;
        looks[PeopleShapes.Dark] = Tinted(skin, Swatches.Of(Substance.Hair).colour);
        looks[PeopleShapes.Bone] = Tinted(skin, Swatches.Of(Substance.Bone).colour);
        return looks;
    }

    public static Mesh HandPose(PeopleShapes.Frame frame, int step)
    {
        if (handPoses.TryGetValue((frame, step), out var m) && m != null) return m;
        int steps = frame == PeopleShapes.Frame.Walk ? PeopleShapes.WalkFrames : frame == PeopleShapes.Frame.Work ? PeopleShapes.WorkFrames * 2 : 1;
        m = PeopleShapes.Figure(frame, (float)step / steps, false, "Ship's hand " + frame + " " + step);
        m.hideFlags = HideFlags.DontSave;
        handPoses[(frame, step)] = m;
        return m;
    }

    void PlaceHands()
    {
        for (int m = 0; m < hands.hands.Length; m++)
        {
            Handle halyard = null, sheet = null;
            foreach (var h in boat.Handles)
            {
                if (h == null || h.side != m) continue;
                if (h.grip == Grip.Halyard) halyard = h;
                else if (h.grip == Grip.Sheet) sheet = h;
            }
            if (halyard == null) return;
            var line = transform.InverseTransformPoint(halyard.transform.position);
            var sheetLine = sheet != null ? transform.InverseTransformPoint(sheet.transform.position) : line;
            hands.Place(m, line, sheetLine, line.y - 0.7f, ShipMade.On);
        }
        handsPlaced = true;
    }

    void PoseHands()
    {
        if (hands == null) return;
        if (!handsPlaced) PlaceHands();
        if (!handsPlaced) return;
        float dt = GameClock.Step;
        for (int m = 0; m < handFigures.Length; m++)
        {
            var sail = boat.SailOf(m);
            bool held = false;
            foreach (var h in boat.Handles) held |= h != null && h.side == m && h.HeldBy != null && (h.grip == Grip.Sheet || h.grip == Grip.Halyard);
            hands.Step(m, sail != null ? sail.set : 0f, sail != null ? sail.sheet : 0f, held, dt);
            var hand = hands.hands[m];
            bool shown = !boat.Stowed && hand.Shown;
            if (handFigures[m].gameObject.activeSelf != shown) handFigures[m].gameObject.SetActive(shown);
            if (!shown) continue;
            handFigures[m].localPosition = hand.at;
            handFigures[m].localRotation = Quaternion.LookRotation(hand.facing, Vector3.up);
            handWalked[m] += (hand.at - handWas[m]).magnitude;
            handWas[m] = hand.at;
            if (HandsDrawn.by != null)
            {
                HandsDrawn.by(this, m, handFigures[m], hand, handWalked[m]);
                continue;
            }
            var frame = hand.doing switch
            {
                ShipLineHands.Doing.Walking => PeopleShapes.Frame.Walk,
                ShipLineHands.Doing.Hauling or ShipLineHands.Doing.Trimming => PeopleShapes.Frame.Work,
                _ => PeopleShapes.Frame.Stand,
            };
            int step = frame == PeopleShapes.Frame.Walk ? (int)(Mathf.Repeat(handWalked[m] / StrideMetres, 1f) * PeopleShapes.WalkFrames) % PeopleShapes.WalkFrames
                : frame == PeopleShapes.Frame.Work ? (int)(Mathf.Repeat(hand.haulTime / ShipLineHands.HaulPeriod, 1f) * PeopleShapes.WorkFrames * 2) % (PeopleShapes.WorkFrames * 2) : 0;
            handShapes[m].sharedMesh = HandPose(frame, step);
        }
    }

    void PoseOars()
    {
        var o = boat.Oars;
        if (o == null) return;
        bool rowed = Mathf.Abs(o.port) > 0.01f || Mathf.Abs(o.starboard) > 0.01f;
        if (rowed) lastRowed = GameClock.Time;
        bool shipped = ShipOars.Shipped(AtTheOars(), rowed, GameClock.Time - lastRowed);
        float stroke = boat.Rowing.ShownStroke;
        for (int i = 0; i < oars.Length; i++)
        {
            if (oars[i] == null) continue;
            oars[i].localPosition = shipped ? (ShipMade.On ? ShipMade.OarRacked(i) : ShipOars.ShippedAt(i)) : ShipOars.Ports[i];
            oars[i].localRotation = shipped ? ShipOars.ShippedPose(i) : ShipOars.Pose(i, stroke, ShipOars.Starboard(i) ? o.starboard : o.port, rowed);
        }
    }

    bool AtTheOars()
    {
        foreach (var c in boat.Crew)
            if (c is ICrewMember m && m.AtTheOars) return true;
        return false;
    }

    static bool OnAYard(BuiltParts.Part p)
    {
        if (p.kind == BuiltParts.Kind.Yard) return true;
        if (p.kind is not (BuiltParts.Kind.Lashing or BuiltParts.Kind.Block)) return false;
        foreach (var m in ShipPlan.Masts) if (m.name == p.owner) return true;
        return false;
    }

    public void BraceYards()
    {
        for (int m = 0; m < yards.Length && m < boat.MastCount; m++)
            if (yards[m] != null) yards[m].localRotation = Quaternion.Euler(0f, SailShape.YardTurn(SailShape.Braced(boat.SailOf(m).Boom, true, ShipPlan.Masts[m].bracedShort)), 0f);
    }

    public const string CrowsNest = "crow's nest";

    static int StandsOn(BuiltParts.Part p)
    {
        foreach (var m in ShipPlan.Masts) if (m.name == p.owner || p.owner == $"the {m.name}'s rope ladder") return m.index;
        if (p.owner == null || !p.owner.Contains(CrowsNest)) return -1;
        int near = -1;
        float best = float.MaxValue;
        foreach (var m in ShipPlan.Masts)
        {
            float d = Mathf.Abs(m.z - p.at.z);
            if (d < best) { best = d; near = m.index; }
        }
        return near;
    }

    public bool MastFallen(int m) => m >= 0 && m < fellAt.Length && fellAt[m] >= 0f;

    void Fall()
    {
        if (falls.Length == 0) return;
        patches ??= GetComponent<PatchesShown>();
        var harm = patches != null ? patches.HarmOf() : null;
        if (harm == null) return;
        for (int m = 0; m < falls.Length; m++)
        {
            if (falls[m] == null || !harm.MastDown(m)) continue;
            if (fellAt[m] < 0f)
            {
                fellAt[m] = GameClock.Time;
                fallSide[m] = Vector3.Dot(transform.right, Vector3.up) <= 0f ? 1f : -1f;
                var rig = boat.Rig.RigOf(m);
                if (rig != null) foreach (var r in rig.GetComponentsInChildren<Renderer>(true)) boat.KeepHidden(r);
                boat.Tell("The mast burnt through and fell!");
            }
            float t = GameClock.Time - fellAt[m];
            float lean = Mathf.Min(MastLies, 0.5f * MastFallPull * t * t);
            var mast = ShipPlan.Masts[m];
            falls[m].localPosition = new Vector3(0f, Mathf.Lerp(mast.Foot, mast.Deck, lean / MastLies), mast.z);
            falls[m].localRotation = Quaternion.Euler(0f, 0f, -fallSide[m] * lean);
        }
    }

    static int MastOf(string owner)
    {
        foreach (var m in ShipPlan.Masts) if (m.name == owner) return m.index;
        return 0;
    }

    Renderer Make(Transform root, string name, KitLook look, bool wet, PartsMesh.Piece piece)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root, false);
        var mesh = new Mesh { name = $"Ship {name}", indexFormat = piece.vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        mesh.SetVertices(piece.vertices);
        mesh.SetNormals(piece.normals);
        mesh.SetUVs(0, piece.uvs);
        mesh.SetTriangles(piece.triangles, 0);
        mesh.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = BuildingKit.Of(look, KitTheme.Home, wet);
        Triangles += piece.Triangles;
        Pieces++;
        return r;
    }

    void HidePlainHull()
    {
        var look = transform.Find("Look");
        if (look == null) return;
        foreach (var name in new[] { "Hull", "Deck" })
        {
            var t = look.Find(name);
            if (t != null && t.TryGetComponent<Renderer>(out var r)) boat.KeepHidden(r);
        }
        for (int m = 0; m < boat.MastCount; m++)
        {
            var rig = boat.Rig.RigOf(m);
            if (rig == null) continue;
            foreach (var r in rig.GetComponentsInChildren<Renderer>(true)) if (r.name == "Mast") boat.KeepHidden(r);
        }
        foreach (var name in new[] { "Port oar", "Starboard oar" })
        {
            var t = look.Find(name);
            if (t == null) continue;
            foreach (var part in new[] { "Shaft", "Blade" })
            {
                var drawn = t.Find(part);
                if (drawn != null && drawn.TryGetComponent<Renderer>(out var r)) boat.KeepHidden(r);
            }
        }
    }

    List<Renderer>[] setSails;

    void ShowSetSails()
    {
        if (setSails == null || setSails.Length != boat.MastCount)
        {
            setSails = new List<Renderer>[boat.MastCount];
            for (int m = 0; m < setSails.Length; m++)
            {
                setSails[m] = new List<Renderer>();
                var rig = boat.Rig.RigOf(m);
                if (rig == null) continue;
                foreach (var r in rig.GetComponentsInChildren<Renderer>(true))
                    if (r.name == "Yard" || ShipMade.On && r.transform.parent.name == "Pennant") boat.KeepHidden(r);
                    else if (r.name != "Mast" && r.name != "Pennant") setSails[m].Add(r);
            }
        }
        for (int m = 0; m < setSails.Length; m++)
        {
            bool shown = !boat.Stowed && boat.SailOf(m).set >= FurledBelow;
            foreach (var r in setSails[m])
                if (r != null && r.enabled != shown) r.enabled = shown;
        }
    }

    void LightsBelow()
    {
        if (!ShipMade.On)
            foreach (var hook in ShipParts.Lanterns)
                lamps.Add(PointLight("Lantern's light", ShipParts.LanternGlow(hook), LampColour, LampReach));
        foreach (var at in new[] { new Vector3(0f, ShipPlan.LowerDeck + 1.6f, -2f), new Vector3(0f, ShipPlan.LowerDeck + 1.6f, 4f), new Vector3(0f, ShipPlan.MainDeck + 1.5f, 11f) })
            daysBelow.Add(PointLight("Daylight below", at, DayBelowColour, DayBelowReach));
    }

    Light PointLight(string named, Vector3 at, Color colour, float reach)
    {
        var go = new GameObject(named);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = at;
        var light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = colour;
        light.range = reach;
        light.shadows = LightShadows.None;
        light.enabled = false;
        return light;
    }

    bool Below(Vector3 eye)
    {
        var local = transform.InverseTransformPoint(eye);
        return !boat.Stowed && Mathf.Abs(local.z) < boat.design.length * 0.5f && Mathf.Abs(local.x) < boat.design.beam * 0.5f && local.y < ShipPlan.WheelDeck - ShipPlan.DeckThick && local.y > ShipMesh.HullBottom(boat.design);
    }

    public static bool NightAt(float hour) => hour > LampFrom || hour < LampTo;

    void LightBelow()
    {
        var cam = Camera.main;
        bool near = cam != null && Below(cam.transform.position);
        float hour = boat.theSky.Here ? boat.theSky.Hour : 12f;
        bool night = NightAt(hour);
        float day = Mathf.Clamp01((hour - LampTo) / DayRises) * Mathf.Clamp01((LampFrom - hour) / DayRises);
        float t = (float)(GameClock.Now % 1000.0);
        for (int i = 0; i < lamps.Count; i++)
        {
            lamps[i].enabled = near && night;
            lamps[i].intensity = LampBright * (0.9f + 0.06f * Mathf.Sin(t * 7.1f + i * 1.3f) + 0.04f * Mathf.Sin(t * 17.3f + i));
        }
        foreach (var l in daysBelow)
        {
            l.enabled = near && day > 0.01f;
            l.intensity = DayBelowBright * day;
        }
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("ShipLook.LateUpdate");
        if (boat == null) return;
        LightBelow();
        var d = boat.design;
        if (boat.Stowed) SeaKeptOut.Off();
        else SeaKeptOut.Lies(transform.worldToLocalMatrix, d.length, ShipMesh.HullBottom(d), ShipMesh.HullTop(d));
        foreach (var (m, drawn) in furled)
            if (drawn != null && m < boat.MastCount) drawn.enabled = !boat.Stowed && boat.SailOf(m).set < FurledBelow && !boat.YardBare(m);
        ShowSetSails();
        BraceYards();
        Fall();
        made?.Step(NightAt(boat.theSky.Here ? boat.theSky.Hour : 12f));
        if (wheel != null) wheel.localRotation = Quaternion.Euler(0f, 0f, boat.Gear.WheelTurn);
        PoseOars();
        PoseHands();
    }
}
