using System;
using System.Collections.Generic;
using UnityEngine;

// A village's canoes on its beach moved in play (BoatsLeftAshore), Unity's thin side: told of each great wave that runs up near them (SeaFloods), it lays each canoe's drawn shape and its solid where the rule says, on the water, on the sand or behind whoever pulls it home. A canoe that somebody of the village paddles (PassengerCanoe) is laid where she is by then. With no wave about and every canoe in its place it does nothing.
public sealed class BoatsAshoreShown : MonoBehaviour
{
    public const float Reach = 25f, SolidWithin = 1.2f;

    sealed class Beach : IBeach
    {
        public Func<Vector2, float> ground;
        public Func<Vector2, bool> free;

        static (float offshore, Vector2 shoreward) Shore(Vector2 p) => Islands.Instance != null && Islands.Instance.BedAt(p) is { present: true } bed ? bed.ShoreAt(p) : (1000f, Vector2.zero);

        public float Ground(Vector2 p) => ground(p);

        public float Offshore(Vector2 p) => Shore(p).offshore;

        public Vector2 Shoreward(Vector2 p) => Shore(p).shoreward;

        public bool Free(Vector2 p) => free(p);
    }

    BoatsLeftAshore rule;
    Beach beach;
    Func<string, Transform> drawnOf;
    Func<(LiveVillage alive, float t)> village;
    Func<bool> stormy;
    Func<BoatLeftAshore, IReadOnlyList<int>> own;
    Transform solidsIn;
    readonly Dictionary<BoatLeftAshore, (Transform solid, Vector3 at, Quaternion turn)> solids = new();
    bool astray;

    public static BoatsAshoreShown Begin(Transform root, HomeVillagePlan plan, Vector2 shift, IEnumerable<HomeShore> canoes, Func<string, Transform> drawnOf, Transform solidsIn, Func<(LiveVillage alive, float t)> village, Func<BoatLeftAshore, IReadOnlyList<int>> own, Func<bool> stormy)
    {
        var shown = root.gameObject.AddComponent<BoatsAshoreShown>();
        shown.beach = new Beach { ground = p => plan.Ground(p - shift), free = p => Clear(plan, p - shift, p) };
        shown.rule = new BoatsLeftAshore(shown.beach);
        foreach (var s in canoes) shown.rule.boats.Add(new BoatLeftAshore(s.name, s.hut, s.at + shift, s.turn, s.lng));
        (shown.drawnOf, shown.solidsIn, shown.village, shown.own, shown.stormy) = (drawnOf, solidsIn, village, own, stormy);
        return shown;
    }

    static bool Clear(HomeVillagePlan plan, Vector2 p, Vector2 world)
    {
        foreach (var h in plan.huts)
            if (h.Outside(p) < BoatLeftAshore.Room) return false;
        var at = new Vector3(world.x, plan.Ground(p), world.y);
        return (SolidTrunks.Out(at) - at).sqrMagnitude < 1e-4f;
    }

    bool Reaches(SeaFlood f)
    {
        foreach (var b in rule.boats)
            if ((b.home - f.at).magnitude < f.radius + Reach) return true;
        return false;
    }

    void Update()
    {
        using var cost = Cost.Of("BoatsAshoreShown.Update");
        for (int k = 0; k < SeaFloods.Running.Count; k++)
            if (SeaFloods.Running[k] is var f && !f.Over(GameClock.World) && Reaches(f)) rule.Comes(f);
        if ((rule.Quiet || stormy()) && rule.boats.Exists(b => PassengersKept.Now.rides.ContainsKey(b.name)))
        {
            astray = true;
            Lay();
            return;
        }
        if (rule.Quiet)
        {
            if (astray) Lay();
            astray = false;
            return;
        }
        if (stormy())
        {
            foreach (var b in rule.boats) b.Home();
            return;
        }
        int lifted = rule.Lifted;
        rule.Water(GameClock.World);
        if (rule.Lifted != lifted) Debug.Log($"ASHORE {rule.Lifted - lifted} canoe(s) lifted by the wave");
        var (alive, t) = village();
        rule.Hands(alive, t, GameClock.World, own);
        astray = true;
        Lay();
    }

    void Lay()
    {
        var root = transform;
        foreach (var b in rule.boats)
        {
            var (from, was) = b.AtHome(beach);
            var (to, turn) = PassengersKept.Now.rides.TryGetValue(b.name, out var ride) ? ride : b.Now(beach);
            var by = turn * Quaternion.Inverse(was);
            Vector3 Moved(Vector3 p) => to + by * (p - from);
            if (drawnOf(b.name) is { } drawn) drawn.SetPositionAndRotation(Moved(root.position), by * root.rotation);
            if (!solids.TryGetValue(b, out var solid)) solids[b] = solid = Solid(from);
            if (solid.solid != null) solid.solid.SetPositionAndRotation(Moved(solid.at), by * solid.turn);
        }
    }

    (Transform, Vector3, Quaternion) Solid(Vector3 at)
    {
        if (solidsIn != null)
            foreach (var c in solidsIn.GetComponentsInChildren<BoxCollider>(true))
                if (c.name.IndexOf("canoe", StringComparison.OrdinalIgnoreCase) >= 0 && new Vector2(c.transform.position.x - at.x, c.transform.position.z - at.z).magnitude < SolidWithin) return (c.transform, c.transform.position, c.transform.rotation);
        return default;
    }
}
