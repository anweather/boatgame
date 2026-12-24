using UnityEngine;

// The players as the townspeople see them come (#149, PeopleMakeWay): this machine's own and the others on their feet, each a place and how they are going, eased over a tenth of a second so that a late message from another machine is no leap.
public sealed class WayPlayersNear
{
    public const int Most = 4;
    public const float Eases = 0.1f, Leaps = 7f;

    public readonly WayPlayer[] players = new WayPlayer[Most];
    readonly int[] who = new int[Most];
    readonly Vector3[] was = new Vector3[Most];
    readonly Vector2[] going = new Vector2[Most];

    public int Count { get; private set; }

    public WayPlayersNear()
    {
        for (int k = 0; k < Most; k++) who[k] = int.MinValue;
    }

    public void Look(Vector3 corner, float dt)
    {
        Count = 0;
        var mine = Crews.Here;
        if (mine != null && !mine.Aboard && !mine.Swimming && !mine.Diving) Put(-1, mine.transform.position - corner, dt);
        foreach (var o in Crews.Shared)
        {
            if (Count >= Most) break;
            if (!Crews.Alive(o) || !o.IsSpawned || o.IsOwner || o.InWater || o.Deck != null) continue;
            Put(o.Who, o.Feet - corner, dt);
        }
    }

    void Put(int id, Vector3 at, float dt)
    {
        int k = Count++;
        if (who[k] != id || dt <= 0f)
        {
            who[k] = id;
            going[k] = Vector2.zero;
        }
        else
        {
            var moved = new Vector2(at.x - was[k].x, at.z - was[k].z) / dt;
            going[k] = moved.magnitude > Leaps ? Vector2.zero : Vector2.Lerp(going[k], moved, 1f - Mathf.Exp(-dt / Eases));
        }
        was[k] = at;
        players[k] = new WayPlayer { at = at, going = going[k] };
    }
}
