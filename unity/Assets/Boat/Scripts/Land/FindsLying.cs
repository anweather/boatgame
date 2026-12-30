using System;
using System.Collections.Generic;
using UnityEngine;

// The things somebody left, lying where they left them (FoundThings), told of by whoever raises the places (Lay, Take): each drawn while the eye is within ShownTo and nobody has taken it, on every machine by the one shared list of pulls, so a friend sees it gone; one looked at within reach is what an empty hand takes, as a coconut is (LooseThings.Gather). How a found thing looks is handed in (draws), for its looks are the island maker's, and who is told when one is taken (took). It is the loose things' own (LooseThings.finds); with nothing told of nothing is asked.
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

    public Action<Transform, Find> draws;
    public Action<long, Find, Vector3> took;

    readonly List<Lying> lying = new();
    float nextLook;

    public static FindsLying Here => LooseThings.Instance != null ? LooseThings.Instance.finds : null;

    public IReadOnlyList<Lying> All => lying;

    public void Lay(object of, long island, Find find, int slot, Vector3 at, Quaternion turn) => lying.Add(new Lying { of = of, find = find, Island = island, Stand = FoundThings.Stand(find, slot), at = at, turn = turn });

    public void Take(object of)
    {
        foreach (var l in lying)
            if (l.of == of && l.drawn != null) Destroy(l.drawn);
        lying.RemoveAll(l => l.of == of);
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
        l.drawn.transform.SetPositionAndRotation(l.at, l.turn);
        draws?.Invoke(l.drawn.transform, l.find);
        OwnMeshes.Keep(l.drawn.transform);
    }

    public bool Looked(Transform eye, float reach, out Lying found, out Vector3 at)
    {
        found = null;
        at = Vector3.zero;
        float best = Aim;
        foreach (var l in lying)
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
