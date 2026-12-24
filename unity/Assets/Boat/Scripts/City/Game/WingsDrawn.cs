using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The wings of sailcloth as one sees them (brief 412), from the kit recipes of WingMade: folded on their rack, over whoever carries one, open over whoever flies (oneself, and a friend by what their machine tells), lying on a beach, awash after a splash and riding the sea, or broken in the trees; the bar with the hands on it, the ribbon, and the drops under the bar. A wing further than SeenTo is not drawn at all.
[DefaultExecutionOrder(200)]
public sealed class WingsDrawn : MonoBehaviour
{
    public const float SeenTo = 1400f, SmallTo = 60f, Lean = 24f, HighWhole = 0.42f;

    sealed class Drawn
    {
        public Transform root, cloth, frame;
        public Transform[] ribbon, drops;
        public bool small = true;
    }

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    WingsInPlay of;
    Drawn[] wings;
    readonly HashSet<Object> made = new();

    public static KitMesh[] Shapes() => WingMade.All().Select(r =>
    {
        var shape = new KitMesh();
        shape.Add(r, Vector3.zero, Quaternion.identity);
        return shape;
    }).ToArray();

    public void Begin(WingsInPlay of, KitMesh[] shapes)
    {
        this.of = of;
        wings = Enumerable.Range(0, WingKeeping.Wings).Select(i => Hung(i, shapes)).ToArray();
        var rack = TownLift.Drawn(transform, "The wings' rack", shapes[4], made);
        rack.localPosition = of.Place.rack;
        rack.localRotation = Quaternion.Euler(0f, of.Place.rackYaw, 0f);
    }

    Drawn Hung(int i, KitMesh[] shapes)
    {
        var root = new GameObject("A wing of sailcloth, " + (i + 1)).transform;
        root.SetParent(transform, false);
        var d = new Drawn { root = root, cloth = TownLift.Drawn(root, "Its cloth", shapes[0], made), frame = TownLift.Drawn(root, "Its frame", shapes[1], made) };
        d.ribbon = Many(root, "Its ribbon", shapes[2], WingSeen.Pieces);
        d.drops = Many(d.frame, "A drop", shapes[3], WingSeen.Drops);
        Small(d, false);
        return d;
    }

    Transform[] Many(Transform under, string name, KitMesh shape, int count)
    {
        var first = TownLift.Drawn(under, name, shape, made);
        return Enumerable.Range(0, count).Select(k => k == 0 ? first : Instantiate(first, under)).ToArray();
    }

    static void Small(Drawn d, bool on)
    {
        if (d.small == on) return;
        d.small = on;
        foreach (var p in d.ribbon) p.gameObject.SetActive(on);
        if (!on) foreach (var p in d.drops) p.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        foreach (var o in made) if (o != null) Destroy(o);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("WingsDrawn.LateUpdate");
        if (wings == null || Camera.main is not { } eye) return;
        for (int i = 0; i < wings.Length; i++) Lay(wings[i], i, of.keeping.wings[i], eye.transform.position);
    }

    void Lay(Drawn d, int i, KeptWing w, Vector3 eye)
    {
        bool mine = w.who == Shared.Me && w.lies is (WingLies.Carried or WingLies.Aloft);
        var friend = mine || w.who == WingKeeping.Nobody ? null : Crews.Shared.Find(c => Crews.Alive(c) && c.Who == w.who);
        if (mine && WingHeld.Aloft) Flown(d, WingHeld.Mine);
        else if (friend?.Wing is { } told) Flown(d, friend.Eyes, told);
        else if (mine && LandCrew.Mine is { } s) Carried(d, eye, s.Yaw, of.carry.Wide);
        else if (friend != null) Carried(d, friend.Eyes, friend.LookYaw, of.Place.Opens(friend.Feet - transform.position) || !of.Place.Allowed(friend.Feet - transform.position) ? 1f : WingCarry.Folded);
        else Lies(d, i, w);
        bool seen = (d.root.position - eye).sqrMagnitude < SeenTo * SeenTo;
        if (d.root.gameObject.activeSelf != seen) d.root.gameObject.SetActive(seen);
    }

    static void Set(Drawn d, Vector3 at, Quaternion turn, float wide, float beats)
    {
        d.root.SetPositionAndRotation(at, turn);
        float open = Mathf.InverseLerp(WingCarry.Folded, 1f, wide), high = Mathf.Lerp(0.12f, 1f, open);
        d.cloth.localScale = new Vector3(wide, 1f, 1f);
        d.cloth.localRotation = Quaternion.Euler((beats - 1f) * 9f, 0f, 0f);
        d.frame.localScale = new Vector3(Mathf.Lerp(0.5f, 1f, open), high, 1f);
        d.frame.localPosition = new Vector3(0f, 1.2f * (1f - high), 0f);
    }

    static Quaternion Turn(Vector3 up, Vector3 ahead) => Quaternion.LookRotation(ahead, up);

    void Flown(Drawn d, WingFlight f)
    {
        var (_, up, ahead) = f.Frame;
        Set(d, f.At, Turn(up, ahead), 1f, WingSeen.Beats(f.wing.Flutters, GameClock.Time));
        var bar = WingSeen.Bar(f.Bar, f.Lean);
        d.frame.localPosition = bar - new Vector3(0f, WingMade.BarHigh, WingMade.BarAhead);
        Small(d, true);
        Streams(d, f.wing.RibbonTo, f.wing.fast);
        for (int i = 0; i < d.drops.Length; i++)
        {
            var (along, size, there) = WingSeen.Drop(i, f.Wet, f.runs.x, f.DropsRun);
            if (d.drops[i].gameObject.activeSelf != there) d.drops[i].gameObject.SetActive(there);
            if (!there) continue;
            d.drops[i].localPosition = new Vector3(along, WingMade.BarHigh - 0.019f - size * 0.7f, WingMade.BarAhead);
            d.drops[i].localScale = new Vector3(size, size * 1.35f, size);
        }
    }

    void Flown(Drawn d, Vector3 head, Vector4 told)
    {
        var (_, up, ahead) = WingFlight.FrameOf(told.z, told.x, told.y);
        Set(d, head, Turn(up, ahead), 1f, WingSeen.Beats(0.1f, GameClock.Time));
        d.frame.localPosition = WingSeen.Bar(told.w, 0f) - new Vector3(0f, WingMade.BarHigh, WingMade.BarAhead);
        Small(d, Camera.main != null && (Camera.main.transform.position - head).sqrMagnitude < SmallTo * SmallTo);
        if (!d.small) return;
        Streams(d, -told.x * 0.3f, 11f);
        foreach (var p in d.drops) if (p.gameObject.activeSelf) p.gameObject.SetActive(false);
    }

    void Streams(Drawn d, float ribbon, float fast)
    {
        var at = WingSeen.Tie;
        for (int k = 0; k < d.ribbon.Length; k++)
        {
            var way = WingSeen.Streams(k, ribbon, fast, GameClock.Time);
            d.ribbon[k].localPosition = at;
            d.ribbon[k].localRotation = Quaternion.LookRotation(way, Vector3.up);
            at += way;
        }
    }

    void Carried(Drawn d, Vector3 head, float yaw, float wide)
    {
        float open = Mathf.InverseLerp(WingCarry.Folded, 1f, wide);
        var turn = Quaternion.Euler(Mathf.Lerp(0f, -7f, open), yaw, 0f);
        Set(d, head + turn * new Vector3(Mathf.Lerp(0.3f, 0f, open), Mathf.Lerp(-1.25f, 0f, open), Mathf.Lerp(0.6f, 0f, open)), turn, wide, WingSeen.Beats(0.15f * open, GameClock.Time));
        Small(d, open > 0.95f);
        if (!d.small) return;
        Streams(d, 0f, 6f);
        foreach (var p in d.drops) if (p.gameObject.activeSelf) p.gameObject.SetActive(false);
    }

    void Lies(Drawn d, int i, KeptWing w)
    {
        Small(d, false);
        if (w.lies == WingLies.OnTheRack)
        {
            Set(d, transform.position + of.Place.Peg(i) - Vector3.up * 1.18f, Quaternion.Euler(0f, of.Place.rackYaw, 0f), WingCarry.Folded, 1f);
            return;
        }
        if (w.lies == WingLies.Afloat)
        {
            var (at, up) = Rides(w);
            Set(d, at - up * WingSeen.FloatsUnder, Turn(up, Vector3.ProjectOnPlane(Quaternion.Euler(0f, w.yaw, 0f) * Vector3.forward, up)), 1f, 1f);
        }
        else if (w.lies == WingLies.Broken) Set(d, w.at + Vector3.up * ClothWing.Head, Quaternion.Euler(Lean, w.yaw, Lean * 1.4f), 0.6f, 1f);
        else Set(d, w.at + Vector3.up * HighWhole, Quaternion.Euler(0f, w.yaw, 0f), 1f, 1f);
    }

    (Vector3 at, Vector3 up) Rides(KeptWing w)
    {
        const float arm = 1.6f;
        float On(float x, float z) => theSea.HeightAt(new Vector3(w.at.x + x, 0f, w.at.z + z));
        float a = On(arm, 0f), b = On(-arm, 0f), c = On(0f, arm), e = On(0f, -arm);
        return (new Vector3(w.at.x, (a + b + c + e) * 0.25f, w.at.z), new Vector3(b - a, 2f * arm, e - c).normalized);
    }
}
