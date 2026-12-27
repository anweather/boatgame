using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// The sea's domains run (B228, D19 amended): the host works out each second, from where the players are, which player masters which domain (Domains) and hands each boat to her master, the host's or a joiner's, or lets her sleep where she lies when no player is within reach; a load takes every boat back first and keeps them until it is done (DomainSteps, #1573). Lines "NET DOMAINS" when the masters change.
public static class NetDomains
{
    static readonly DomainSteps steps = new();
    static Dictionary<ulong, ulong> masters = new();
    static readonly Dictionary<ulong, ulong?> boatMasters = new();
    static readonly List<(ulong id, Vector2 at)> players = new();
    static readonly List<ulong> crew = new();
    static string told = "";

    public static IReadOnlyDictionary<ulong, ulong> Masters => masters;

    public static void Step()
    {
        var net = NetworkManager.Singleton;
        if (net == null || !net.IsServer || !steps.Due(GameClock.Time)) return;
        players.Clear();
        foreach (var o in NetSailor.All)
        {
            if (o == null || !o.IsSpawned) continue;
            var at = o.Where;
            players.Add((o.OwnerClientId, new Vector2(at.x, at.z)));
        }
        if (players.Count == 0) return;
        masters = Domains.Masters(players, NetworkManager.ServerClientId, masters);
        Tell();
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.Stowed || !b.TryGetComponent(out NetBoat shared) || !shared.IsSpawned) continue;
            var root = b.LashedTo != null ? b.LashedTo : BoatRope.RopedTo(b) is { } keeper ? keeper : b;
            crew.Clear();
            foreach (var o in NetSailor.All)
                if (o != null && o.IsSpawned && o.Aboard == root) crew.Add(o.OwnerClientId);
            boatMasters.TryGetValue(shared.NetworkObjectId, out var before);
            var p = root.transform.position;
            var master = Domains.BoatMaster(crew, new Vector2(p.x, p.z), players, masters, NetworkManager.ServerClientId, before);
            boatMasters[shared.NetworkObjectId] = master;
            Hand(shared, master);
        }
    }

    static void Hand(NetBoat shared, ulong? master)
    {
        if (master == null)
        {
            if (shared.OwnerClientId != NetworkManager.ServerClientId) shared.NetworkObject.RemoveOwnership();
            shared.Sleep(true);
            return;
        }
        if (shared.OwnerClientId != master.Value)
        {
            if (master.Value == NetworkManager.ServerClientId) shared.NetworkObject.RemoveOwnership();
            else shared.NetworkObject.ChangeOwnership(master.Value);
        }
        shared.Sleep(false);
    }

    public static void LetGo() => steps.Release(GameClock.Time);

    public static void TakeAllBack()
    {
        steps.Hold();
        var net = NetworkManager.Singleton;
        if (net == null || !net.IsServer) return;
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || !b.TryGetComponent(out NetBoat shared) || !shared.IsSpawned) continue;
            if (shared.OwnerClientId != NetworkManager.ServerClientId) shared.NetworkObject.RemoveOwnership();
            shared.Sleep(false);
        }
        boatMasters.Clear();
        Debug.Log("NET DOMAINS every boat taken back by the host (a load)");
    }

    public static void TakeBack(Transform boat)
    {
        var net = NetworkManager.Singleton;
        if (net == null || !net.IsServer || boat == null || !boat.TryGetComponent(out NetBoat shared) || !shared.IsSpawned) return;
        steps.Release(GameClock.Time);
        if (shared.OwnerClientId != NetworkManager.ServerClientId) shared.NetworkObject.RemoveOwnership();
        shared.Sleep(false);
        boatMasters.Remove(shared.NetworkObjectId);
        Debug.Log($"NET DOMAINS the {shared.Boat.design.name} taken back by the host, who goes to it or sends it on");
    }

    static void Tell()
    {
        var s = new System.Text.StringBuilder();
        var ids = new List<ulong>(masters.Keys);
        ids.Sort();
        foreach (var id in ids) s.Append(s.Length > 0 ? ", " : "").Append("player ").Append(id).Append(" in ").Append(masters[id] == id ? "their own" : "player " + masters[id] + "'s");
        string now = s.ToString();
        if (now == told) return;
        told = now;
        Debug.Log("NET DOMAINS " + now);
    }
}
