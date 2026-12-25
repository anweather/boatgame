using System.Collections.Generic;
using UnityEngine;

// What lies half way to a shore, in the sailing world (SomebodyKnows' book; HalfWayShapes, SealsAt, SeaBirds): made when the eye comes within ShownFrom and let go past it. The rock is solid and its seals go down as a boat comes; the mast stands on its ship, whose hatch a swimmer can reach; the cask and the canoe ride the water; gulls wheel over their shoal and fish turn under it. An empty hand that looks at one within reach and closes does what a hand would (SomebodyKnows.Hand): nothing is written about any of it. The canoe in tow follows its boat's stern on a line, worked out by each machine from that boat.
public sealed class HalfWayShown : MonoBehaviour
{
    public const float ShownFrom = 2400f, LetGoPast = 2800f, FishTo = 60f, HandWithin = 14f, OverTheSide = 1.6f, Line = 6f, SplashesTo = 250f;
    const int Fishes = 60;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    sealed class Shown
    {
        public ThingMet of;
        public Transform root, whole, opened;
        public readonly Transform[] down = new Transform[SealsAt.Count], up = new Transform[SealsAt.Count];
        public LineRenderer line;
        public Vector3 at;
        public Quaternion turn;
        public bool laid;
        public double heardTo = double.PositiveInfinity;
        public readonly double[] fell = new double[SeaBirds.WorkersNow];
    }

    readonly Dictionary<int, Shown> shown = new();
    readonly List<int> gone = new();
    readonly Matrix4x4[] matrices = new Matrix4x4[SeaBirds.TrulyWorkers];
    readonly Vector4[] beats = new Vector4[SeaBirds.TrulyWorkers];
    MaterialPropertyBlock block;
    Material gulls, fishes;
    Mesh gull, fish;
    readonly List<HeardThing> heard = new();
    bool pointed, wasClosed;

    static readonly int WingsId = Shader.PropertyToID("_BirdWings"), TopId = Shader.PropertyToID("_Top"), UnderId = Shader.PropertyToID("_Under"), SwimId = Shader.PropertyToID("_FishSwim"), BackId = Shader.PropertyToID("_Back"), BellyId = Shader.PropertyToID("_Belly");

    static string What(Shown s) => HalfWay.Things[s.of.thing];

    void LateUpdate()
    {
        using var cost = Cost.Of("HalfWayShown.LateUpdate");
        var knows = SomebodyKnows.Instance;
        var cam = Camera.main;
        if (knows == null || knows.Isles == null || cam == null) return;
        var me = Crews.Here;
        if (pointed && me != null) me.LooseAt = null;
        pointed = false;
        var eye = cam.transform.position;
        var here = World.Of(new Vector2(eye.x, eye.z));
        gone.Clear();
        foreach (var k in shown.Keys) gone.Add(k);
        foreach (var m in knows.book.Things)
        {
            string what = HalfWay.Things[m.thing];
            if (what == HalfWay.Whale) continue;
            float away = World.Distance(here, m.at);
            bool known = shown.TryGetValue(m.thing, out var s);
            if (known && (s.of.from != m.from || s.of.to != m.to) || away > (known ? LetGoPast : ShownFrom)) continue;
            if (!known) shown[m.thing] = s = Made(m, knows.Isles.seed);
            s.of = m;
            gone.Remove(m.thing);
            Show(s, knows, eye, away);
            if (me != null) Hand(s, knows, me, cam.transform);
        }
        foreach (int k in gone)
        {
            Destroy(shown[k].root.gameObject);
            shown.Remove(k);
        }
        if (me != null) wasClosed = me.HandClosed;
    }

    Shown Made(ThingMet m, int seed)
    {
        var s = new Shown { of = m, root = new GameObject("Half way: " + HalfWay.Things[m.thing]).transform };
        s.root.SetParent(transform, false);
        int own = seed + m.thing;
        Transform Draw(string name, KitRecipe r, bool solid) => KitDrawn.Draw(s.root, name, KitMesh.Of(r), solid);
        switch (What(s))
        {
            case HalfWay.Seals:
                s.whole = Draw("The rock", HalfWayShapes.Rock(own), true);
                for (int k = 0; k < SealsAt.Count; k++)
                {
                    s.down[k] = Draw("A seal lying", HalfWayShapes.Seal(own + k, 0.1f), false);
                    s.up[k] = Draw("A seal looking", HalfWayShapes.Seal(own + k, 1f), false);
                }
                break;
            case HalfWay.Mast:
                s.whole = Draw("The ship", HalfWayShapes.Wreck(own), true);
                break;
            case HalfWay.Cask:
                s.whole = Draw("The cask", HalfWayShapes.Cask(own, false), false);
                s.opened = Draw("The cask, opened", HalfWayShapes.Cask(own, true), false);
                break;
            case HalfWay.Canoe:
                s.whole = Draw("The canoe", HalfWayShapes.Canoe(own), false);
                break;
        }
        return s;
    }

    static readonly Vector3[] asked = new Vector3[Fishes], flows = new Vector3[Fishes];
    static readonly float[] heights = new float[Fishes];

    void Lie(Transform thing, Vector3 at, float turn, float reach)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        Vector3 f = q * Vector3.forward * reach, r = q * Vector3.right * reach;
        (asked[0], asked[1], asked[2], asked[3], asked[4]) = (at, at + f, at - f, at + r, at - r);
        theSea.SampleMany(asked, 5, heights, flows);
        at.y = heights[0];
        var along = new Vector3(f.x * 2f, heights[1] - heights[2], f.z * 2f);
        var across = new Vector3(r.x * 2f, heights[3] - heights[4], r.z * 2f);
        thing.SetPositionAndRotation(at, Quaternion.LookRotation(along, Vector3.Cross(along, across)));
    }

    void Show(Shown s, SomebodyKnows knows, Vector3 eye, float away)
    {
        var flat = World.InScene(World.Near(s.of.at, World.Of(new Vector2(eye.x, eye.z))));
        var at = new Vector3(flat.x, theSea.Here ? theSea.Level : 0f, flat.y);
        double now = GameClock.World;
        switch (What(s))
        {
            case HalfWay.Seals:
                s.root.SetPositionAndRotation(at, Quaternion.Euler(0f, s.of.turn, 0f));
                Seals(s, knows.Isles.seed + s.of.thing, now);
                break;
            case HalfWay.Mast:
                s.root.SetPositionAndRotation(at, Quaternion.Euler(0f, s.of.turn, 0f));
                break;
            case HalfWay.Cask:
                if (theSea.Here) Lie(s.root, at, s.of.turn + 6f * Mathf.Sin((float)(now * 0.13 % 6.2831853)), 0.5f);
                else s.root.SetPositionAndRotation(at, Quaternion.Euler(0f, s.of.turn, 0f));
                at = s.root.position;
                s.whole.gameObject.SetActive(s.of.stage < ThingMet.Used);
                s.opened.gameObject.SetActive(s.of.stage >= ThingMet.Used);
                break;
            case HalfWay.Canoe:
                Canoe(s, knows, at);
                break;
            case HalfWay.Gulls:
                Birds_(s, knows.Isles.seed + s.of.thing, at, now, away);
                break;
        }
        if (What(s) != HalfWay.Gulls) Company(s, knows.Isles.seed + s.of.thing, at, now, away);
        s.at = at;
        Hear(s, knows.Isles.seed + s.of.thing, eye, now);
    }

    void Hear(Shown s, int seed, Vector3 eye, double now)
    {
        double from = s.heardTo;
        s.heardTo = now;
        if (now - from > 0.5) return;
        float waves = theSea.InScene != null ? theSea.InScene.Waves.SignificantHeight : 0f;
        var at = s.root.position;
        switch (What(s))
        {
            case HalfWay.Canoe: AfloatHeard.Canoe(seed, at, !string.IsNullOrEmpty(s.of.boat), waves, from, now, heard); break;
            case HalfWay.Cask: AfloatHeard.Cask(seed, at, FromASide(at), waves, from, now, heard); break;
            case HalfWay.Mast: AfloatHeard.Mast(seed, at + Vector3.up * 3f, waves, from, now, heard); break;
            case HalfWay.Seals: AfloatHeard.Seals(seed, SealsAt.Count, _ => at + Vector3.up, NearestBoat(at), from, now, heard); break;
        }
        HeardHere.Play(heard, Vector3.zero, eye);
    }

    static float NearestBoat(Vector3 at)
    {
        float least = float.PositiveInfinity;
        foreach (var b in Every<Boat>.All)
            if (b != null && !b.Stowed) least = Mathf.Min(least, Flat(b.transform.position - at).magnitude);
        return least;
    }

    static float FromASide(Vector3 at)
    {
        float least = float.PositiveInfinity;
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Stowed) continue;
            var there = b.transform.InverseTransformPoint(at);
            BoatDesign design = b.design;
            least = Mathf.Min(least, new Vector2(Mathf.Max(0f, Mathf.Abs(there.x) - design.beam * 0.5f), Mathf.Max(0f, Mathf.Abs(there.z) - design.length * 0.5f)).magnitude);
        }
        return least;
    }

    void Seals(Shown s, int seed, double now)
    {
        float nearest = SealsAt.LooksFrom * 2f;
        foreach (var b in Every<Boat>.All)
            if (b != null && !b.Stowed) nearest = Mathf.Min(nearest, Flat(b.transform.position - s.root.position).magnitude);
        for (int k = 0; k < SealsAt.Count; k++)
        {
            s.down[k].gameObject.SetActive(false);
            s.up[k].gameObject.SetActive(false);
        }
        foreach (var (place, turn, lifts, kind) in SealsAt.OnTheRock(seed, nearest, now))
        {
            var one = lifts > 0.45f ? s.up[kind - seed] : s.down[kind - seed];
            one.gameObject.SetActive(true);
            one.SetLocalPositionAndRotation(place, turn);
        }
    }

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    public static Boat Named(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;
        foreach (var b in Every<Boat>.All)
            if (b != null && !b.Stowed && b.name == name) return b;
        return null;
    }

    public static Vector3 SternOf(Boat boat)
    {
        BoatDesign design = boat.design;
        return boat.transform.TransformPoint(new Vector3(0f, boat.Floor + 0.2f, -design.length * 0.5f));
    }

    void Canoe(Shown s, SomebodyKnows knows, Vector3 lies)
    {
        var boat = Named(s.of.boat);
        if (!s.laid || boat == null)
        {
            s.at = lies;
            s.turn = Quaternion.Euler(0f, s.of.turn, 0f);
            s.laid = true;
        }
        var stern = boat != null ? SternOf(boat) : Vector3.zero;
        var at = s.root.position;
        if (boat == null) at = lies;
        else
        {
            var bow = at + s.turn * Vector3.forward * (HalfWayShapes.CanoeLong * 0.5f);
            var back = Flat(bow - stern);
            if (back.magnitude > Line)
            {
                var pulled = back.normalized * Line - back;
                at += new Vector3(pulled.x, 0f, pulled.y);
                float want = Mathf.Atan2(-back.x, -back.y) * Mathf.Rad2Deg;
                s.turn = Quaternion.Euler(0f, Mathf.LerpAngle(s.turn.eulerAngles.y, want, 1f - Mathf.Exp(-1.6f * GameClock.Step)), 0f);
            }
            if (Flat(at - stern).magnitude > 40f) at = stern - Vector3.ProjectOnPlane(boat.transform.forward, Vector3.up).normalized * (Line + HalfWayShapes.CanoeLong * 0.5f);
        }
        at.y = 0f;
        if (theSea.Here) Lie(s.root, at, s.turn.eulerAngles.y, 1.4f);
        else s.root.SetPositionAndRotation(at, s.turn);
        at = s.root.position;
        if (boat != null) knows.Towed(s.of, at);
        Rope(s, boat, stern);
    }

    void Rope(Shown s, Boat boat, Vector3 stern)
    {
        if (boat != null && s.line == null)
        {
            s.line = new GameObject("The canoe's painter").AddComponent<LineRenderer>();
            s.line.transform.SetParent(s.root, false);
            s.line.sharedMaterial = boat.RopeLook;
            s.line.widthMultiplier = 0.03f;
            s.line.positionCount = 8;
            s.line.useWorldSpace = true;
            s.line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        if (s.line == null) return;
        s.line.enabled = boat != null;
        if (boat == null) return;
        var bow = s.root.TransformPoint(HalfWayShapes.Painter);
        for (int i = 0; i < 8; i++) s.line.SetPosition(i, TowLine.Point(stern, bow, i, 8));
    }

    void Company(Shown s, int seed, Vector3 at, double now, float away)
    {
        if (away > SeaBirds.KeepsTo || !Gull()) return;
        float over = What(s) == HalfWay.Mast ? 4f : 0f;
        for (int b = 0; b < SeaBirds.CompanyNow; b++) Winged(b, SeaBirds.Keeps(seed, b, now, over), at, now, away);
        block.SetVectorArray(WingsId, beats);
        Graphics.DrawMeshInstanced(gull, 0, gulls, matrices, SeaBirds.CompanyNow, block, UnityEngine.Rendering.ShadowCastingMode.Off, false);
    }

    void Winged(int b, SeaBirds.One one, Vector3 at, double now, float away)
    {
        matrices[b] = Matrix4x4.TRS(at + one.at, Quaternion.LookRotation(one.going), Vector3.one * (TrueSize.Gull * Birds.Instance.Scale * SeaBirds.Larger(away)));
        beats[b] = new Vector4((float)(now * 2.4 % 1.0) * Mathf.PI * 2f + b * 1.7f, one.beats, 0f, 0f);
    }

    bool Gull()
    {
        block ??= new MaterialPropertyBlock();
        if (Birds.Instance == null || Birds.Instance.material == null) return false;
        if (gulls != null) return true;
        gull = BirdShape.Build(BirdKind.Booby);
        gulls = new Material(Birds.Instance.material) { hideFlags = HideFlags.DontSave, enableInstancing = true };
        gulls.SetColor(TopId, new Color(0.62f, 0.66f, 0.7f));
        gulls.SetColor(UnderId, new Color(0.97f, 0.98f, 1f));
        return true;
    }

    void Birds_(Shown s, int seed, Vector3 at, double now, float away)
    {
        if (Gull())
        {
            for (int b = 0; b < SeaBirds.WorkersNow; b++)
            {
                var one = SeaBirds.Working(seed, b, now);
                Winged(b, one, at, now, away);
                if (away > SplashesTo || !SeaBirds.Falling(seed, b, now, out float t) || t < SeaBirds.FallsFor * 0.45f || now - s.fell[b] < SeaBirds.FallsFor) continue;
                s.fell[b] = now;
                Wake.Splash(at + new Vector3(one.at.x, 0f, one.at.z), 0.5f, 0.08f);
            }
            block.SetVectorArray(WingsId, beats);
            Graphics.DrawMeshInstanced(gull, 0, gulls, matrices, SeaBirds.WorkersNow, block, UnityEngine.Rendering.ShadowCastingMode.Off, false);
        }
        if (away > FishTo || Fish.Instance == null || Fish.Instance.material == null) return;
        if (fishes == null)
        {
            fish = FishShape.Build(FishKind.Jack);
            fishes = new Material(Fish.Instance.material) { hideFlags = HideFlags.DontSave, enableInstancing = true };
            fishes.SetColor(BackId, FishKind.Jack.back);
            fishes.SetColor(BellyId, FishKind.Jack.belly);
        }
        for (int f = 0; f < Fishes; f++) asked[f] = at + SeaBirds.Fish(seed, f, now).Item1;
        if (theSea.Here) theSea.SampleMany(asked, Fishes, heights, flows);
        else System.Array.Clear(heights, 0, Fishes);
        for (int f = 0; f < Fishes; f++)
        {
            var (place, going, _) = SeaBirds.Fish(seed, f, now);
            var p = asked[f];
            p.y = heights[f] + place.y;
            matrices[f] = Matrix4x4.TRS(p, Quaternion.LookRotation(going), Vector3.one * (FishKind.Jack.length * Fish.Instance.larger));
            beats[f] = new Vector4((float)(now * 2.1 % 1.0) * Mathf.PI * 2f + f * 2.3f, 0.8f, 0f, 0f);
        }
        block.SetVectorArray(SwimId, beats);
        Graphics.DrawMeshInstanced(fish, 0, fishes, matrices, Fishes, block, UnityEngine.Rendering.ShadowCastingMode.Off, false);
    }

    void Hand(Shown s, SomebodyKnows knows, IHere me, Transform look)
    {
        string what = What(s);
        if (what == HalfWay.Seals || !me.HandsEmpty || me.LooseAt != null) return;
        bool canoe = what == HalfWay.Canoe;
        if (canoe ? s.of.stage >= ThingMet.Done : s.of.stage >= ThingMet.Used) return;
        Vector3 at;
        if (what == HalfWay.Mast) at = s.root.TransformPoint(HalfWayShapes.HatchAt);
        else if (canoe) at = s.root.TransformPoint(HalfWayShapes.Painter);
        else if (what == HalfWay.Cask) at = s.root.position;
        else
        {
            if (!SurfaceAt(look, out at) || Flat(at - s.at).magnitude > SeaBirds.WorkingRound * 0.7f) return;
        }
        var to = at - look.position;
        if (to.magnitude > me.ArmsReach + OverTheSide || Vector3.Angle(look.forward, to) > HandWithin) return;
        me.LooseAt = at;
        pointed = true;
        if (!me.HandClosed || wasClosed) return;
        string boat = "";
        if (canoe)
        {
            var from = Nearest(look.position);
            if (from == null && s.of.boat.Length == 0) return;
            boat = from != null ? from.name : s.of.boat;
        }
        knows.Hand(s.of.thing, boat, canoe ? s.root.position : at);
    }

    bool SurfaceAt(Transform look, out Vector3 at)
    {
        at = default;
        float level = theSea.Here ? theSea.HeightAt(look.position) : 0f, down = look.position.y - level;
        if (look.forward.y > -0.05f || down <= 0f) return false;
        at = look.position + look.forward * (down / -look.forward.y);
        return true;
    }

    static Boat Nearest(Vector3 eye)
    {
        Boat best = null;
        float least = 6f;
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Stowed) continue;
            float away = Flat(b.transform.position - eye).magnitude - b.design.length * 0.4f;
            if (away < least) (least, best) = (away, b.Root);
        }
        return best;
    }

    void OnDestroy()
    {
        foreach (var thing in new Object[] { gulls, fishes, gull, fish })
            if (thing != null) Destroy(thing);
    }
}
