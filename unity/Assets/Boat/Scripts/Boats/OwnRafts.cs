// A raft of one's own (B182; the debug panel's "a raft of my own", for playtests of two players apart): spare rafts, rigged and stowed until asked for. Two of them lie moored at the village dock from the start (B215, OwnRaftPlan.Moorings), resting cheaply on the water (Boat.Settle) until someone boards one, and cast off by a player who has none it becomes theirs. The host (or a lone player) gives each player the one that is theirs (OwnRaftBook), laid beside them on deep enough water or at the nearest such water off the shore they stand on, clear of the dock and of every other boat (OwnRaftPlan, B246: laid on a moored raft, the two fought), and puts them aboard; asked again, it brings the same raft back. Each is a raft as any other: floated by the host, sailed by whoever is aboard, kept in a save with its owner and the dock post it is tied to (B226).
using System.Collections.Generic;
using UnityEngine;

public class OwnRafts : MonoBehaviour
{
    public const string RaftName = "Own raft";

    public Boat[] rafts = new Boat[0];

    public static OwnRafts Instance { get; private set; }

    OwnRaftBook book;
    readonly List<IslandPlan> near = new();

    public OwnRaftBook Book => book ??= new OwnRaftBook(rafts.Length);

    bool moored;

    void OnEnable() => Instance = this;

    void Update()
    {
        using var cost = Cost.Of("OwnRafts.Update");
        if (!moored)
        {
            if (Village.Instance == null || Bollard.All.Count == 0 || Sea.Instance == null) return;
            moored = true;
            foreach (int i in OwnRaftPlan.Moored) if (Book.OwnerOf(i) == null) Moor(i);
        }
        foreach (int i in OwnRaftPlan.Moored)
        {
            var r = i < rafts.Length ? rafts[i] : null;
            if (r == null || r.remote || r.Stowed || r.Resting || r.TiedTo != null || r.Crew.Count == 0 || Book.OwnerOf(i) != null) continue;
            string key = KeyOfCrew(r.Crew[0]);
            if (Book.Of(key) >= 0) continue;
            Book.Set(i, key);
            Debug.Log($"OWN RAFT {i + 1} cast off from the dock by {key}: theirs");
        }
    }

    static string KeyOfCrew(ICrew c) => c is NetSailor n ? KeyOf(n.OwnerClientId, n.SignInId) : MyKey;

    public bool Moor(int i)
    {
        var raft = i >= 0 && i < rafts.Length ? rafts[i] : null;
        var village = Village.Instance;
        int k = System.Array.IndexOf(OwnRaftPlan.Moored, i);
        if (raft == null || raft.remote || village == null || k < 0) return false;
        var plan = IslandPlan.Home(village.seed);
        var sea = Sea.Instance;
        float level = sea != null ? sea.level : 0f;
        var spot = OwnRaftPlan.Moorings(plan.dockFrom, plan.villageWay, plan.dockLength, village.dockWidth, raft.design.length, raft.design.beam, plan.Height, level)[k];
        Lay(raft, new Vector3(spot.at.x, level, spot.at.y), Quaternion.LookRotation(new Vector3(spot.facing.x, 0f, spot.facing.y), Vector3.up));
        Bollard post = null;
        float best = float.MaxValue;
        foreach (var b in Bollard.All)
        {
            float d = (new Vector2(b.transform.position.x, b.transform.position.z) - spot.post).sqrMagnitude;
            if (d < best) { best = d; post = b; }
        }
        if (post != null) raft.ShowTie(post, (post.Top - raft.transform.TransformPoint(raft.PainterCleat)).magnitude + 0.3f);
        raft.Settle();
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "OWN RAFT {0} moored at the dock at ({1:0.0}, {2:0.0}), tied to post {3}", i + 1, spot.at.x, spot.at.y, post != null ? post.Index : -1));
        return true;
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    public static string KeyOf(ulong client, string signIn) => string.IsNullOrEmpty(signIn) ? "client " + client : signIn;

    public static string MyKey
    {
        get
        {
            foreach (var o in NetSailor.All)
                if (o != null && o.IsSpawned && o.IsOwner) return KeyOf(o.OwnerClientId, o.SignInId);
            return KeyOf(0, null);
        }
    }

    public static NetSailor MyNetSailor
    {
        get
        {
            foreach (var o in NetSailor.All)
                if (o != null && o.IsSpawned && o.IsOwner) return o;
            return null;
        }
    }

    public int IndexOf(Boat raft) => System.Array.IndexOf(rafts, raft);

    public Boat Laid(int i) => i >= 0 && i < rafts.Length && rafts[i] != null && !rafts[i].Stowed ? rafts[i] : null;

    public static int Aboard(Boat b) => b != null && b.ownRaft && Instance != null ? Instance.IndexOf(b) : -1;

    public void Ask()
    {
        var s = Sailor.Mine;
        if (s == null) return;
        var feet = s.transform.position;
        var ahead = s.transform.forward;
        var facing = new Vector2(ahead.x, ahead.z);
        var mine = MyNetSailor;
        if (mine != null && !mine.IsServer)
        {
            mine.AskOwnRaft(feet, facing);
            return;
        }
        var raft = Give(MyKey, feet, facing);
        if (raft != null) s.Board(raft);
    }

    public Boat Give(string owner, Vector3 feet, Vector2 facing)
    {
        int had = Book.Of(owner);
        int i = Book.Take(owner, k => rafts[k] != null && rafts[k].Stowed);
        if (i < 0)
        {
            Debug.Log($"OWN RAFT none left for {owner}");
            return null;
        }
        var sea = Sea.Instance;
        float level = sea != null ? sea.level : 0f;
        var from = new Vector2(feet.x, feet.z);
        var raft = rafts[i];
        if (!OwnRaftPlan.Where(from, facing, GroundAt, level, p => Clear(raft, p), out var at))
        {
            if (had < 0) Book.Set(i, null);
            Debug.Log($"OWN RAFT no water near ({feet.x:0}, {feet.z:0}) for {owner}");
            return null;
        }
        var way = OwnRaftPlan.Facing(from, at);
        Lay(raft, new Vector3(at.x, level, at.y), Quaternion.LookRotation(new Vector3(way.x, 0f, way.y), Vector3.up));
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "OWN RAFT {0} to {1} at ({2:0.0}, {3:0.0}), {4:0.0} m from them", i + 1, owner, at.x, at.y, (at - from).magnitude));
        return raft;
    }

    readonly List<(Vector2 at, float halfLength)> others = new();

    bool Clear(Boat raft, Vector2 at)
    {
        var village = Village.Instance;
        if (village != null)
        {
            var plan = IslandPlan.Home(village.seed);
            if (!OwnRaftPlan.ClearOfDock(at, plan.dockFrom, plan.villageWay, plan.dockLength, raft.design.length * 0.5f)) return false;
        }
        others.Clear();
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
        {
            if (b == raft || b.Stowed || b.LashedTo != null) continue;
            var p = b.transform.position;
            others.Add((new Vector2(p.x, p.z), b.design.length * 0.5f));
        }
        return OwnRaftPlan.ClearOfBoats(at, raft.design.length * 0.5f, others);
    }

    float GroundAt(Vector2 at)
    {
        int seed = Islands.Instance != null ? Islands.Instance.seed : 1;
        IslandPlan.Near(seed, at, 50f, near);
        float ground = -100f;
        foreach (var p in near) ground = Mathf.Max(ground, p.Height(at));
        return ground;
    }

    public void Lay(Boat raft, Vector3 at, Quaternion turned)
    {
        raft.Stow(false);
        raft.Stir();
        if (raft.Anchor != null) raft.Anchor.Stow();
        raft.ShowTie(null, 0f);
        var sea = Sea.Instance;
        if (sea != null)
        {
            at = raft.Floating(sea, at);
            turned = raft.Level(sea, at, turned);
        }
        raft.Body.position = at;
        raft.Body.rotation = turned;
        raft.transform.SetPositionAndRotation(at, turned);
        if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turned);
        raft.Body.linearVelocity = Vector3.zero;
        raft.Body.angularVelocity = Vector3.zero;
        if (raft.Sail != null) raft.Sail.set = 0f;
        raft.LayOnSeaAgain();
    }

    public List<SaveGame.OwnRaft> Saved()
    {
        var list = new List<SaveGame.OwnRaft>();
        for (int i = 0; i < rafts.Length; i++)
        {
            var r = rafts[i];
            if (r == null || r.Stowed || Book.OwnerOf(i) == null) continue;
            list.Add(new SaveGame.OwnRaft { owner = Book.OwnerOf(i), raft = i, at = r.transform.position, turn = r.transform.rotation, tiedTo = r.TiedTo != null ? r.TiedTo.Index : -1, tieLength = r.TieLength });
        }
        return list;
    }

    public void Load(List<SaveGame.OwnRaft> saved)
    {
        Book.Clear();
        foreach (var r in rafts) if (r != null && !r.remote) r.Stow(true);
        if (saved != null)
            foreach (var o in saved)
            {
                if (o.raft < 0 || o.raft >= rafts.Length || rafts[o.raft] == null) continue;
                Book.Set(o.raft, o.owner);
                Lay(rafts[o.raft], o.at, o.turn);
                rafts[o.raft].ShowTie(Bollard.At(o.tiedTo), o.tieLength);
            }
        foreach (int i in OwnRaftPlan.Moored) if (Book.OwnerOf(i) == null && moored) Moor(i);
    }
}
