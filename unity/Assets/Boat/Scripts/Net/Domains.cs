using System.Collections.Generic;
using UnityEngine;

// The sea's domains and their wave masters (D19, amended 2026-12-16; B228): players within ShareWithin of each other share a domain, and a shared domain parts only past PartBeyond; its master is the host if the host is in it, else the lowest player number. A boat is run by the master of her crew's domain, or, crewless, of the nearest player's within reach; a crewless boat in no domain has no master and sleeps where she lies.
public static class Domains
{
    public const float ShareWithin = 2000f, PartBeyond = 2500f;

    public static Dictionary<ulong, ulong> Masters(IReadOnlyList<(ulong id, Vector2 at)> players, ulong host, IReadOnlyDictionary<ulong, ulong> before = null)
    {
        int n = players.Count;
        var root = new int[n];
        for (int i = 0; i < n; i++) root[i] = i;
        int Find(int i) { while (root[i] != i) i = root[i] = root[root[i]]; return i; }
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
            {
                float apart = (players[i].at - players[j].at).magnitude;
                bool together = before != null && before.TryGetValue(players[i].id, out var a) && before.TryGetValue(players[j].id, out var b) && a == b;
                if (apart <= ShareWithin || together && apart <= PartBeyond) root[Find(i)] = Find(j);
            }
        var master = new Dictionary<int, ulong>();
        for (int i = 0; i < n; i++)
        {
            int r = Find(i);
            ulong id = players[i].id;
            if (!master.TryGetValue(r, out var m)) master[r] = id;
            else if (id == host || m != host && id < m) master[r] = id;
        }
        var masters = new Dictionary<ulong, ulong>();
        for (int i = 0; i < n; i++) masters[players[i].id] = master[Find(i)];
        return masters;
    }

    public static ulong? BoatMaster(IReadOnlyList<ulong> crew, Vector2 at, IReadOnlyList<(ulong id, Vector2 at)> players, IReadOnlyDictionary<ulong, ulong> masters, ulong host, ulong? before = null)
    {
        ulong? best = null;
        foreach (var c in crew)
            if (masters.TryGetValue(c, out var m) && (best == null || m == host || best != host && m < best)) best = m;
        if (best != null) return best;
        float nearest = float.MaxValue;
        foreach (var p in players)
        {
            if (!masters.TryGetValue(p.id, out var m)) continue;
            float d = (p.at - at).magnitude;
            float reach = before == m ? PartBeyond : ShareWithin;
            if (d <= reach && d < nearest)
            {
                nearest = d;
                best = m;
            }
        }
        return best;
    }
}
