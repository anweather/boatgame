using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// A second kept town upon the isle of the one asked for (-town peak-hanging: the crown over the hanging side, TownSpots.Upon), from its own file beside it (Towns/<place>.town): read on the workers with the first, laid once the first is whole and given back with it, its own people, lamps, doors, chair and edge; its lamps are the ones that light things while the eye is among its houses, the first town's else, for the shaders hold the lamps of one town at a time. With no file the first town stands alone and the log says so. -town-stand <place> begins there.
public sealed class TownUpon : MonoBehaviour
{
    public const string StandFlag = "-town-stand";
    public const float From = 60f, Till = 340f;

    sealed class Opened
    {
        public TownKept town;
        public TownFolkMade[][] folk;
        public MadePlace place;
        public Vector3 off;
        public TownChair.Shapes chair;
        public string file;

        public Opened Light()
        {
            town.WithoutItsShapes();
            folk = System.Array.Empty<TownFolkMade[]>();
            return this;
        }
    }

    static readonly List<Task<Opened>> opening = new();
    static readonly List<TownUpon> all = new();

    Opened of;
    TownLaid laid;
    IEnumerator<int> laying;
    TownHandsInWorld hands;
    Task<Opened> again;
    System.Func<Task<Opened>> reads;
    OverTheEdge edge;
    bool shines;

    public static bool Laid => all.All(u => u.laid != null && u.laid.Done);

    public static float Dark
    {
        get
        {
            float dark = 0f;
            foreach (var u in all) dark = Mathf.Max(dark, u.edge.Dark);
            return dark;
        }
    }

    public static bool Falls
    {
        get
        {
            foreach (var u in all) if (u.edge.Falls) return true;
            return false;
        }
    }

    public static IEnumerable<Vector3> Eyes => all.SelectMany(u => u.of.town.start.eyes.Select(e => u.transform.position + e));

    public static void HandIn(string on, string folder, bool ahead)
    {
        opening.Clear();
        foreach (var (under, key, off) in TownSpots.Upon.Where(u => u.on == on))
        {
            string file = Path.Combine(folder, key + TownInWorld.Kind);
            if (File.Exists(file)) opening.Add(LowWork.Run(() => ahead ? Open(file, key, off) : Open(file, key, off).Light()));
            else Debug.LogWarning($"TOWN no file {file}: {under} stands without {key}; write it with the core's town-keep {key}");
        }
        if (ahead) foreach (var o in opening) TownLaid.CookAhead(o.Result.town);
    }

    static Opened Open(string file, string key, Vector3 off)
    {
        var town = TownKept.Read(file, () => GameClock.WorkerSeconds, TownHandsInWorld.On);
        var place = PlaceList.All.First(p => p.key == key).InPlay;
        return new Opened { town = town, folk = town.folk.Select(f => TownFolkMade.Parted(place, f)).ToArray(), place = place, off = off, file = file, chair = TownChair.Shapes.Of(place) };
    }

    public static (Vector3 stand, float yaw)? Stand(Vector3 corner)
    {
        if (TownInWorld.After(StandFlag) is not { } key) return null;
        foreach (var o in opening)
            if (o.Result.town.key == key) return (corner + o.Result.off + o.Result.town.start.stand, o.Result.town.start.yaw);
        return null;
    }

    public static void Begin(Transform town)
    {
        all.Clear();
        foreach (var o in opening)
        {
            var go = new GameObject("Upon it: " + o.Result.town.key);
            go.transform.SetParent(town, false);
            go.transform.localPosition = o.Result.off;
            var u = go.AddComponent<TownUpon>();
            u.of = o.Result;
            u.edge = new OverTheEdge(o.Result.place.lostUnder);
            if (!TownInWorld.StartsHere) u.ReadsAgain();
            all.Add(u);
            if (o.Result.chair == null) continue;
            var chair = new GameObject("The chair's way").AddComponent<TownChair>();
            chair.transform.SetParent(go.transform, false);
            chair.Begin(o.Result.chair);
        }
    }

    void OnDestroy() => all.Remove(this);

    public static void LetGo()
    {
        foreach (var u in all) u.GivesBack();
    }

    void GivesBack()
    {
        shines = false;
        if (laid == null) return;
        Destroy(laid.gameObject);
        if (hands != null) Destroy(hands);
        (laid, laying, hands) = (null, null, null);
        of.Light();
        ReadsAgain();
    }

    void ReadsAgain()
    {
        var (file, key, off) = (of.file, of.town.key, of.off);
        reads = () => LowWork.Run(() => Open(file, key, off));
    }

    public static bool Holds(Vector3 at)
    {
        foreach (var u in all) if (u.Within(at)) return true;
        return false;
    }

    bool Within(Vector3 at)
    {
        var p = at - transform.position;
        return p.y > -From && p.y < Till && of.town.land.Within(p.x, p.z) > 0f;
    }

    bool Among(Vector3 at) => Within(at) && at.y > transform.position.y - 12f;

    public static TownLaid Shining(TownLaid first, Vector3 eye)
    {
        var now = all.Find(u => u.laid != null && u.laid.Done && u.Among(eye));
        if (now != all.Find(u => u.shines)) (now != null ? now.laid : first).Shows();
        foreach (var u in all) u.shines = u == now;
        return now != null ? now.laid : first;
    }

    public static void At(int hour)
    {
        foreach (var u in all) if (u.laid != null) u.laid.At(hour);
    }

    public static void Edge(ILandCrew s)
    {
        foreach (var u in all)
        {
            if (!u.edge.Falls && (s.Aboard || u.laid == null || !u.laid.Done || !u.Within(s.transform.position))) continue;
            if (!u.edge.Step(u.of.place.Lost(s.transform.position - u.transform.position), GameClock.FrameTookSeconds)) continue;
            s.Strand(u.transform.position + u.of.town.start.stand, u.of.town.start.yaw);
            Debug.Log("TOWN set back at the head of the way up, from under the " + u.of.town.key);
        }
    }

    public static bool Lay(Vector3 eye, double until)
    {
        foreach (var u in all)
            if (u.laid == null || u.laying != null) return u.LaySome(eye, until);
        return true;
    }

    bool LaySome(Vector3 eye, double until)
    {
        if (reads != null)
        {
            again ??= reads();
            if (!again.IsCompleted) return false;
            (of, again, reads) = (again.Result, null, null);
        }
        if (laid == null)
        {
            Debug.Log($"TOWN read {of.town.key}: {of.town.took}");
            laid = new GameObject("Laid").AddComponent<TownLaid>();
            laid.transform.SetParent(transform, false);
            laying = laid.Laying(of.town, of.folk, eye, shines: false).GetEnumerator();
        }
        while (GameClock.WorkerSeconds < until)
        {
            if (laying.MoveNext())
            {
                if (laying.Current == 6) break;
                continue;
            }
            laying = null;
            if (TownHandsInWorld.On) (hands = gameObject.AddComponent<TownHandsInWorld>()).Begin(of.town, laid);
            Debug.Log($"TOWN laid {of.town.key}, {laid.Solids} solids");
            return false;
        }
        laid.Cooked();
        return false;
    }
}
