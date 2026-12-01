using System.Collections.Generic;
using UnityEngine;

// What a lightning charm's bolt may take, in play (X24, LightningStrike.Resolve): every boat's whole masts, each at its head (MastLightning.Head in her frame), and every sailor standing out of the water at the top of the head, each with its height over the sea beneath it now, which is the strike's tick, as the keeper resolves it then. A body's id is its player's (IShared.Who; alone, Me), a mast's its boat's (Boat.GetInstanceID) and its index.
public sealed class LightningTargets
{
    public const float HeadOverEyes = 0.15f;
    public const int Me = 0;

    public readonly List<TallThing> Tall = new();
    readonly Dictionary<int, Boat> boats = new();

    public static float SeaUnder(Vector3 at) => Sea.Instance != null ? Sea.Instance.HeightAt(at) : 0f;

    public static Vector3 HeadOf(Boat b, int mast) => b.transform.TransformPoint(MastLightning.Head(b.design, mast));

    public static LightningTargets Now()
    {
        var t = new LightningTargets();
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || !b.isActiveAndEnabled || b.Stowed || b.MastBroken || b.design.sailArea <= 0f) continue;
            int id = b.GetInstanceID();
            t.boats[id] = b;
            for (int m = 0; m < b.MastCount; m++)
            {
                var sail = b.SailOf(m);
                if (sail != null && sail.Split) continue;
                var head = HeadOf(b, m);
                t.Tall.Add(new TallThing(BoltOn.Mast, id, m, head.x, head.y - SeaUnder(head), head.z));
            }
        }
        bool any = false;
        foreach (var o in Crews.Shared)
        {
            if (!Crews.Alive(o) || !o.IsSpawned || o.InWater) continue;
            any = true;
            var head = o.Eyes + Vector3.up * HeadOverEyes;
            t.Tall.Add(new TallThing(BoltOn.Body, o.Who, 0, head.x, head.y - SeaUnder(head), head.z));
        }
        var here = Crews.Here;
        if (!any && here != null && !here.Swimming && Camera.main != null)
        {
            var head = Camera.main.transform.position + Vector3.up * HeadOverEyes;
            t.Tall.Add(new TallThing(BoltOn.Body, Me, 0, head.x, head.y - SeaUnder(head), head.z));
        }
        return t;
    }

    public Boat BoatOf(int id) => boats.TryGetValue(id, out var b) ? b : null;

    public static int MyId()
    {
        foreach (var o in Crews.Shared)
            if (Crews.Alive(o) && o.IsOwner) return o.Who;
        return Me;
    }

    public static Boat SharedBoat(ulong id)
    {
        foreach (var b in Every<Boat>.All)
            if (b != null && b.Shared != null && b.Shared.Id == id) return b;
        return null;
    }
}
