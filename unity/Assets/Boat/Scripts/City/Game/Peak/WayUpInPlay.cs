using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The way up to the city above the clouds in the played world (-the-way-up with -town peak-hanging; off, and then nothing here is made, read or sent): the harbour in the rain at the mountain's foot, where one then begins, and the lift's two landings, each a kept town of its own (PeakStops, Towns/<key>.town) read on the workers and laid when somebody comes near, put away again when one is far; and the three baskets between them (BasketsInPlay). One walks in each as in a town, whoever falls through its ground is set back on it, and the lamps nearest the eye are those of the place one is in. TownInWorld makes it, asks it where one begins and tells it when the town is being laid.
public sealed class WayUpInPlay : MonoBehaviour
{
    public const string Flag = "-the-way-up";
    public const int Rows = 156;
    public const float LaysMs = 2.5f, HurriesMs = 14f, LaidFrom = 520f, AwayFrom = 700f, LitEvery = 0.12f, LooksEvery = 0.25f, Under = 1.2f, DeepUnder = 60f;

    public static bool On => TownInWorld.Asked == PeakHanging.Key && CommandLine.Has(Flag);

    sealed class Stop
    {
        public PeakStop of;
        public Task<(TownKept town, TownFolkMade[] folk)> read;
        public Transform root;
        public TownLaid laid;
        public IEnumerator<int> laying;

        public TownKept Town => read is { IsCompletedSuccessfully: true } ? read.Result.town : null;
        public Vector3 Middle => root.position + new Vector3(of.seat.size * 0.5f, of.begins?.stand.y ?? 2f, of.seat.size * 0.5f);
    }

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    readonly List<Stop> stops = new();
    BasketsInPlay baskets;
    TownLaid townLaid, shown;
    Stop nearest;
    float nextLit, nextLook, lostUnder;
    Vector3 lastStood;

    static Vector3 Corner => TownInWorld.Instance.Corner;

    public bool Elsewhere => nearest != null;

    public sealed class Opened
    {
        public readonly Dictionary<string, Task<(TownKept town, TownFolkMade[] folk)>> read = new();
    }

    public static Opened Open(System.Func<string, string> fileOf)
    {
        if (!On) return null;
        var opened = new Opened();
        foreach (var s in PeakStops.All)
        {
            string file = fileOf(s.key);
            if (File.Exists(file)) opened.read[s.key] = LowWork.Run(() => Read(file));
            else Debug.LogError($"TOWN no file {file}: write it with node tools/make/town.mjs file {s.key}");
        }
        return opened;
    }

    static (TownKept, TownFolkMade[]) Read(string file)
    {
        var town = TownKept.Read(file, () => GameClock.WorkerSeconds);
        var place = PlaceList.Find(town.key);
        return (town, town.folk.Select(f => new TownFolkMade(place, f)).ToArray());
    }

    public static TownStart Begins(TownStart usual, Opened opened)
    {
        if (opened == null || !opened.read.TryGetValue(PeakStops.HarbourKey, out var read)) return usual;
        var s = read.Result.town.start;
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
        foreach (var s in PeakStops.All)
        {
            if (!opened.read.TryGetValue(s.key, out var read)) continue;
            var root = new GameObject(s.key).transform;
            root.SetParent(transform, false);
            root.localPosition = s.Corner;
            stops.Add(new Stop { of = s, read = read, root = root });
        }
        baskets = BasketsInPlay.Begin(transform);
        MenuRows.Place(Rows, true, add =>
        {
            if (this == null || LandCrew.Mine is not { } me) return;
            foreach (var s in stops)
                if (s.Town is { } town) add("The way up: to the " + s.of.key.Replace("peak-", "").Replace('-', ' '), () => me.Strand(s.root.position + town.start.stand, town.start.yaw));
        });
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
            if (town.land.Within(from.x, from.z) > 0f) return s;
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
        nearest = null;
        foreach (var s in stops)
        {
            if (s.Town == null) continue;
            float off = (s.Middle - at).magnitude;
            if (s.laid == null && off < LaidFrom) Begins(s, at);
            if (s.laying != null) Lay(s);
            if (s.laid == null) continue;
            s.laid.Cooked();
            if (off < LaidFrom && !s.root.gameObject.activeSelf) s.root.gameObject.SetActive(true);
            if (off > AwayFrom && s.laying == null && s.root.gameObject.activeSelf) s.root.gameObject.SetActive(false);
            if (off < LaidFrom && (nearest == null || off < (nearest.Middle - at).magnitude)) nearest = s;
        }
        Shows(nearest != null ? nearest.laid : townLaid);
        if (nearest == null) return;
        nearest.laid.Round(at);
        if (GameClock.Reached(nextLit)) Light(at);
        if (GameClock.Reached(nextLook)) Footing();
    }

    void Begins(Stop s, Vector3 eye)
    {
        s.laid = new GameObject("Laid").AddComponent<TownLaid>();
        s.laid.transform.SetParent(s.root, false);
        s.laying = s.laid.Laying(s.Town, s.read.Result.folk, eye).GetEnumerator();
        shown = null;
    }

    void Lay(Stop s)
    {
        double until = GameClock.WorkerSeconds + (TownInWorld.Instance.Arriving ? HurriesMs : LaysMs) * 0.001;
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
        var s = LandCrew.Mine;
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
