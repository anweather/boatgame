using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The way up to the city above the clouds in the played world (-the-way-up with -town peak-hanging; off, and then nothing here is made, read or sent): the harbour in the rain at the mountain's foot, where one then begins, the lift's two landings and the stair between them, each a kept town of its own (PeakStops, Towns/<key>.town) read on the workers and laid when somebody comes near, put away again when one is far, and given back with the town once everybody is far from the mountain (TownInWorld), all but the ground and where one stands; and the three baskets between them (BasketsInPlay). One walks in each as in a town, whoever falls through its ground is set back on it, and the lamps nearest the eye are those of the place one is in. The rain at the foot, the grey of the cloud and the clear air over it are the game's own weather and fog, held by how high the eye is (WayUpAir). TownInWorld makes it, asks it where one begins and tells it when the town is being laid.
public sealed class WayUpInPlay : MonoBehaviour
{
    public const string Flag = "-the-way-up";
    public const int Rows = 156;
    public const float HurriesMs = 14f, LaidFrom = 520f, StairFrom = 260f, Goes = 1.35f, LitEvery = 0.12f, LooksEvery = 0.25f, AirEvery = 0.2f, Under = 1.2f, DeepUnder = 60f, OverItsGround = 25f, UnderItsGround = 5f;

    public static bool On => TownInWorld.Asked == PeakHanging.Key && CommandLine.Has(Flag);

    sealed class Stop
    {
        public PeakStop of;
        public ReadWhileNear<Read> reads;
        public Transform root;
        public TownLaid laid;
        public IEnumerator<int> laying;
        public System.Action<double> layTill;

        public TownKept Town => reads.Now?.town;
        public Vector3 Middle => root.position + new Vector3(of.seat.size * 0.5f, of.run < 0 ? of.begins?.stand.y ?? 2f : of.eyes[1].y, of.seat.size * 0.5f);
        public float From => of.run < 0 ? LaidFrom : StairFrom;
    }

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    readonly List<Stop> stops = new();
    BasketsInPlay baskets;
    readonly CloudGhostShown ghost = new();
    readonly WayUpHeard heard = new();
    readonly LampsInTheGrey grey = new();
    TownLaid townLaid, shown;
    Stop nearest;
    float nextLit, nextLook, lostUnder;
    Vector3 lastStood, middle;
    float nextAir;

    static Vector3 Corner => TownInWorld.Instance.Corner;

    public bool Elsewhere => nearest != null;

    public sealed class Read
    {
        public TownKept town;
        public TownFolkMade[][] folk;
    }

    public sealed class Opened
    {
        public readonly Dictionary<string, ReadWhileNear<Read>> read = new();
    }

    public static Opened Open(System.Func<string, string> fileOf)
    {
        if (!On) return null;
        var opened = new Opened();
        foreach (string key in PeakStops.Keys)
        {
            string file = fileOf(key);
            if (File.Exists(file)) opened.read[key] = new ReadWhileNear<Read>(() => ReadFrom(file), Lightened, TownInWorld.StartsHere);
            else Debug.LogError($"TOWN no file {file}: node tools/make/town.mjs way-up <folder> writes them all");
        }
        return opened;
    }

    static Read Lightened(Read whole)
    {
        whole.town.WithoutItsShapes();
        whole.folk = System.Array.Empty<TownFolkMade[]>();
        return whole;
    }

    static Read ReadFrom(string file)
    {
        PeakStopGround.HandStairs();
        var town = TownKept.Read(file, () => GameClock.WorkerSeconds);
        var place = PlaceList.Find(town.key);
        return new Read { town = town, folk = town.folk.Select(f => TownFolkMade.Parted(place, f)).ToArray() };
    }

    public static TownStart Begins(TownStart usual, Opened opened)
    {
        if (opened == null || !opened.read.TryGetValue(PeakStops.HarbourKey, out var read)) return usual;
        var s = read.First.town.start;
        var at = PeakStops.Of(PeakStops.HarbourKey).Corner;
        return new TownStart { stand = at + s.stand, yaw = s.yaw, berth = at + s.berth, berthYaw = s.berthYaw, post = at + s.post, eyes = usual.eyes };
    }

    public static WayUpInPlay Begin(Transform town, MadePlace place, Opened opened)
    {
        var up = new GameObject("The way up").AddComponent<WayUpInPlay>();
        up.transform.SetParent(town, false);
        up.lostUnder = place.lostUnder;
        up.Raise(opened);
        return up;
    }

    void Raise(Opened opened)
    {
        foreach (var s in PeakStops.Everywhere)
        {
            if (!opened.read.TryGetValue(s.key, out var read)) continue;
            var root = new GameObject(s.key).transform;
            root.SetParent(transform, false);
            root.localPosition = s.Corner;
            stops.Add(new Stop { of = s, reads = read, root = root });
        }
        baskets = BasketsInPlay.Begin(transform);
        Sounds.Stills(Stillness);
        middle = new Vector3(PeakMountain.Middle.x, 0f, PeakMountain.Middle.y);
        MenuRows.Place(Rows, true, add =>
        {
            if (this == null || Crews.Here is not { } me) return;
            foreach (var s in stops)
                if (s.Town is { } town && (s.of.run < 0 || s.of.run % 2 == 0)) add("The way up: to the " + s.of.key.Replace("peak-", "").Replace('-', ' '), () => StartCoroutine(Stands(me, s, town.start)));
        });
    }

    System.Collections.IEnumerator Stands(IHere me, Stop s, TownStart start)
    {
        float from = GameClock.RealFrameTime;
        while (GameClock.RealFrameTime - from < QuayStart.WaitsFor && s.laid is not { Done: true })
        {
            me.Strand(s.root.position + start.stand, start.yaw);
            yield return null;
        }
        me.Strand(s.root.position + start.stand, start.yaw);
    }

    public void LetGo()
    {
        foreach (var s in stops)
        {
            if (s.laid != null) Destroy(s.laid.gameObject);
            (s.laid, s.laying) = (null, null);
            s.root.gameObject.SetActive(true);
            s.reads.LetGo();
        }
        (townLaid, shown, nearest) = (null, null, null);
        Debug.Log("WAY UP let go: everybody is far from the mountain");
    }

    public void Walked()
    {
        var (here, ground) = (TownWalk.Here, TownWalk.Ground);
        TownWalk.Here = at => At(at) != null || here(at);
        TownWalk.Ground = at => At(at) is { } s ? s.root.position.y + s.Town.land.Height(at.x - s.root.position.x, at.z - s.root.position.z) : ground(at);
    }

    public void Stands(TownLaid town) => (townLaid, shown) = (town, null);

    Stop At(Vector3 at)
    {
        foreach (var s in stops)
        {
            if (s.laid == null || s.Town is not { } town) continue;
            var from = at - s.root.position;
            if (town.land.Within(from.x, from.z) <= 0f) continue;
            float over = from.y - town.land.Height(from.x, from.z);
            if (over > -UnderItsGround && over < OverItsGround) return s;
        }
        return null;
    }

    public bool Bears(Vector3 at) => baskets != null && baskets.Rides || At(at) != null || at.y - Corner.y < lostUnder - DeepUnder;

    void Update()
    {
        using var cost = Cost.Of("WayUpInPlay.Update");
        var eye = Camera.main;
        if (eye == null || TownInWorld.Instance == null) return;
        var at = eye.transform.position;
        if (GameClock.Reached(nextAir)) Air(at);
        if (baskets.Rides && theSky.Here) ghost.Show(WayUpAir.Ghost(at.y, theSky.CloudBase), eye, gameObject.layer);
        nearest = null;
        foreach (var s in stops)
        {
            float off = (s.Middle - at).magnitude;
            s.reads.Step(off < ComesAndGoes.Comes);
            if (s.Town == null) continue;
            if (s.laid == null && off < s.From && s.reads.Whole) Begins(s, at);
            if (s.laying != null) Lay(s);
            if (s.laid == null) continue;
            s.laid.Cooked();
            if (off < s.From && !s.root.gameObject.activeSelf) s.root.gameObject.SetActive(true);
            if (off > s.From * Goes && s.laying == null && s.root.gameObject.activeSelf) s.root.gameObject.SetActive(false);
            if (off < s.From && (nearest == null || off < (nearest.Middle - at).magnitude)) nearest = s;
        }
        Shows(nearest != null ? nearest.laid : townLaid);
        if (nearest == null) return;
        nearest.laid.Round(at);
        heard.Hears(nearest.of, at, Corner);
        if (theSky.Here) grey.Show(nearest.Town.lamps, nearest.root.position, eye, WayUpAir.Soft(WayUpAir.Sees(at.y, theSky.CloudBase, 0f)) * Burns(0f), gameObject.layer);
        if (GameClock.Reached(nextLit)) Light(at);
        if (GameClock.Reached(nextLook)) Footing();
    }

    public float Burns(float byTheHour) => nearest == null || !theSky.Here || Camera.main is not { } eye ? byTheHour : Mathf.Max(byTheHour, WayUpAir.Lamps(eye.transform.position.y, theSky.CloudBase));

    float Stillness()
    {
        var eye = Camera.main;
        if (eye == null || !theSky.Here) return 0f;
        var at = eye.transform.position;
        var from = at - Corner - middle;
        return (1f - WayUpAir.Wind(at.y, theSky.CloudBase)) * WayUpAir.Holds(new Vector2(from.x, from.z).magnitude);
    }

    void OnDestroy()
    {
        ghost.Forget();
        grey.Forget();
        Sounds.StillsNoMore(Stillness);
        if (theSky.Here && theSky.InScene is { } sky) (sky.overTheClouds, sky.heldFog) = (null, null);
    }

    void Air(Vector3 at)
    {
        nextAir = GameClock.Next(AirEvery);
        if (!theSky.Here || theSky.InScene is not { } sky) return;
        var from = at - Corner - middle;
        float high = at.y, away = new Vector2(from.x, from.z).magnitude, holds = WayUpAir.Holds(away), sees = WayUpAir.Sees(high, theSky.CloudBase, away);
        sky.overTheClouds = holds > 0.5f ? WayUpAir.Light(high, theSky.CloudBase) : null;
        var (fog, deep) = WayUpAir.AsFog(sees);
        sky.heldFog = fog > 0.001f ? new Fog.Amounts { fog = fog, deep = deep } : null;
        if (sky.force is not { } held) return;
        float rain = WayUpAir.Rain(high, theSky.CloudBase, away);
        if (Mathf.Abs(held.rainSheet - rain) < 0.01f) return;
        held.rainSheet = rain;
        sky.force = held;
    }

    void Begins(Stop s, Vector3 eye)
    {
        s.laid = new GameObject("Laid").AddComponent<TownLaid>();
        s.laid.colours = PeakColours.All;
        s.laid.transform.SetParent(s.root, false);
        s.laying = s.laid.Laying(s.Town, s.reads.Now.folk, eye).GetEnumerator();
        shown = null;
    }

    void Lay(Stop s) => InTurn.Lay("WayUpInPlay.Lay", TownInWorld.Instance.Arriving ? HurriesMs : 0.0, s.layTill ??= Till(s));

    System.Action<double> Till(Stop s) => until => LayTill(s, until);

    void LayTill(Stop s, double until)
    {
        while (GameClock.WorkerSeconds < until)
        {
            if (s.laying.MoveNext())
            {
                if (s.laying.Current == 6) return;
                continue;
            }
            s.laying = null;
            Debug.Log($"WAY UP {s.of.key} laid, {s.laid.Solids} solids; {s.Town.took}");
            return;
        }
    }

    void Shows(TownLaid now)
    {
        if (now == null || now == shown || !now.Shows()) return;
        shown = now;
    }

    void Light(Vector3 at)
    {
        nextLit = GameClock.Next(LitEvery);
        float hour = theSky.Here ? theSky.Hour : 12f;
        var burns = TownHours.At(hour);
        nearest.laid.At((int)TownHours.FolkAt(hour));
        nearest.laid.Lit(at, burns.fire, burns.lamp);
    }

    void Footing()
    {
        nextLook = GameClock.Next(LooksEvery);
        var s = Crews.Here;
        if (s == null || s.Aboard || s.Swimming || At(s.transform.position) is not { } stop || !stop.laid.Done || stop.Town is not { } town) return;
        var at = s.transform.position - stop.root.position;
        float ground = town.land.Height(at.x, at.z);
        if (at.y > ground - 0.3f)
        {
            lastStood = at;
            return;
        }
        if (ground < town.land.sea + 0.6f || at.y > ground - Under) return;
        var back = (lastStood - at).sqrMagnitude < 900f ? lastStood : new Vector3(at.x, ground, at.z);
        s.Strand(stop.root.position + back + Vector3.up * 0.1f, s.Yaw);
        Debug.Log($"WAY UP put back on the ground from under it at {at} in {stop.of.key}");
    }
}
