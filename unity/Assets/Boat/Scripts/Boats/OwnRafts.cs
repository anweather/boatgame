// A raft of one's own (B182; the debug panel's "a raft of my own", for playtests of two players apart): spare rafts, rigged and stowed until asked for. The host (or a lone player) gives each player the one that is theirs (OwnRaftBook), laid beside them on deep enough water or at the nearest such water off the shore they stand on (OwnRaftPlan), and puts them aboard; asked again, it brings the same raft back. Each is a raft as any other: floated by the host, sailed by whoever is aboard, kept in a save with its owner.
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

    void OnEnable() => Instance = this;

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
        int i = Book.Take(owner);
        if (i < 0)
        {
            Debug.Log($"OWN RAFT none left for {owner}");
            return null;
        }
        var sea = Sea.Instance;
        float level = sea != null ? sea.level : 0f;
        var from = new Vector2(feet.x, feet.z);
        if (!OwnRaftPlan.Where(from, facing, GroundAt, level, out var at))
        {
            if (had < 0) Book.Set(i, null);
            Debug.Log($"OWN RAFT no water near ({feet.x:0}, {feet.z:0}) for {owner}");
            return null;
        }
        var way = OwnRaftPlan.Facing(from, at);
        var raft = rafts[i];
        Lay(raft, new Vector3(at.x, level, at.y), Quaternion.LookRotation(new Vector3(way.x, 0f, way.y), Vector3.up));
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "OWN RAFT {0} to {1} at ({2:0.0}, {3:0.0}), {4:0.0} m from them", i + 1, owner, at.x, at.y, (at - from).magnitude));
        return raft;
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
            list.Add(new SaveGame.OwnRaft { owner = Book.OwnerOf(i), raft = i, at = r.transform.position, turn = r.transform.rotation });
        }
        return list;
    }

    public void Load(List<SaveGame.OwnRaft> saved)
    {
        Book.Clear();
        foreach (var r in rafts) if (r != null && !r.remote) r.Stow(true);
        if (saved == null) return;
        foreach (var o in saved)
        {
            if (o.raft < 0 || o.raft >= rafts.Length || rafts[o.raft] == null) continue;
            Book.Set(o.raft, o.owner);
            Lay(rafts[o.raft], o.at, o.turn);
        }
    }
}
