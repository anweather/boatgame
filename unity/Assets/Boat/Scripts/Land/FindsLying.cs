using System;
using System.Collections.Generic;
using UnityEngine;

// The things somebody left, lying where they left them (FoundThings), told of by whoever raises the places (Lay, Take): each drawn while the eye is within ShownTo and nobody has taken it, on every machine by the one shared list of pulls, so a friend sees it gone; one looked at within reach is what an empty hand takes, as a coconut is (LooseThings.Gather). How a found thing looks is handed in (Draws), for its looks are the island maker's. With nothing told of there is no object and nothing asked.
public sealed class FindsLying : MonoBehaviour
{
    public const float ShownTo = 60f, LooksEvery = 0.4f, Aim = 0.35f;

    public sealed class Lying : IGathered
    {
        public Find find;
        public object of;
        public Vector3 at;
        public Quaternion turn;
        public GameObject drawn;

        public long Island { get; set; }
        public int Stand { get; set; }
        public int Index => Stand - Haul.ResinFirst;
        public int Left => Flax.Left(Island, Stand);
    }

    public static Action<Transform, Find> Draws;

    static FindsLying here;

    readonly List<Lying> lying = new();
    float nextLook;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget() => Draws = null;

    public static IReadOnlyList<Lying> All => here != null ? here.lying : Array.Empty<Lying>();

    public static void Lay(object of, long island, Find find, int slot, Vector3 at, Quaternion turn)
    {
        if (here == null) here = new GameObject("Finds lying").AddComponent<FindsLying>();
        here.lying.Add(new Lying { of = of, find = find, Island = island, Stand = FoundThings.Stand(find, slot), at = at, turn = turn });
    }

    public static void Take(object of)
    {
        if (here == null) return;
        foreach (var l in here.lying)
            if (l.of == of && l.drawn != null) Destroy(l.drawn);
        here.lying.RemoveAll(l => l.of == of);
    }

    void OnDestroy()
    {
        if (here == this) here = null;
    }

    void Update()
    {
        using var cost = Cost.Of("FindsLying.Update");
        if (lying.Count == 0 || !GameClock.Reached(nextLook) || Camera.main == null) return;
        nextLook = GameClock.Next(LooksEvery);
        var eye = Camera.main.transform.position;
        foreach (var l in lying)
        {
            bool shown = (l.at - eye).sqrMagnitude < ShownTo * ShownTo && l.Left > 0;
            if (shown && l.drawn == null) Draw(l);
            if (l.drawn != null && l.drawn.activeSelf != shown) l.drawn.SetActive(shown);
        }
    }

    void Draw(Lying l)
    {
        l.drawn = new GameObject("Left here: " + l.find);
        l.drawn.transform.SetParent(transform, false);
        l.drawn.transform.SetPositionAndRotation(l.at, l.turn);
        Draws?.Invoke(l.drawn.transform, l.find);
    }

    public static bool Looked(Transform eye, float reach, out Lying found, out Vector3 at)
    {
        found = null;
        at = Vector3.zero;
        if (here == null) return false;
        float best = Aim;
        foreach (var l in here.lying)
        {
            if (l.drawn == null || !l.drawn.activeSelf || l.Left <= 0) continue;
            var half = l.turn * Vector3.forward * 0.2f;
            if (!LooseThings.Toward(eye, l.at - half, l.at + half, reach, out var point, out float off) || off >= best) continue;
            best = off;
            found = l;
            at = point;
        }
        return found != null;
    }
}
