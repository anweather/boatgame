using System.Collections.Generic;
using UnityEngine;

// The player's own hand on a rope or a canoe's side before a storm (-village-weather; HomeStormGrips): look at it and close an empty hand, as at the dock's bell; it stays in the hand while the hand is closed and one keeps up, a rope is drawn on to it, and whoever pulls or pushes there says so when a hand has held a while.
public sealed class HomeStormHands : MonoBehaviour
{
    static readonly string[] thanks = { "Good. Now pull when I pull.", "One more hand is one trip less.", "You learn quickly. Mind the stern.", "That is how a crew looks." };

    HomeVillagePlan plan;
    LineRenderer rope;
    readonly List<HomeStormGrips.Grip> grips = new();
    int held = -1;
    float since;
    bool pointed, wasClosed, thanked;
    readonly HashSet<int> helped = new();

    public int Helped => helped.Count;

    public static HomeStormHands Begin(Transform root, HomeVillagePlan plan)
    {
        var hands = root.gameObject.AddComponent<HomeStormHands>();
        hands.plan = plan;
        return hands;
    }

    void OnDestroy() => Dropped();

    void Dropped()
    {
        held = -1;
        if (rope != null) rope.enabled = false;
    }

    void Update()
    {
        using var cost = Cost.Of("HomeStormHands.Update");
        var me = Crews.Here;
        if (pointed && me != null) me.LooseAt = null;
        pointed = false;
        var (alive, t) = VillagePeople.Home;
        var cam = Camera.main;
        if (me == null || cam == null || alive?.Due is not { } due || !due.At(t).Any)
        {
            Dropped();
            wasClosed = me != null && me.HandClosed;
            return;
        }
        bool afoot = !me.Aboard && !me.Hanging && !me.Diving && !me.Swimming, closed = me.HandClosed;
        HomeStormGrips.Of(plan, due.At(t), grips);
        if (held >= 0)
        {
            int k = grips.Count - 1;
            while (k >= 0 && grips[k].Key != held) k--;
            if (k < 0 || !closed || !afoot || (grips[k].at - me.transform.position).magnitude > HomeStormGrips.Slips + 1f) Dropped();
            else Holds(me, cam.transform, grips[k], t);
        }
        else if (afoot && me.HandsEmpty && HomeStormGrips.Taken(grips, cam.transform.position, cam.transform.forward, me.ArmsReach) is { } found)
        {
            me.LooseAt = found.at;
            pointed = true;
            if (closed && !wasClosed)
            {
                held = found.Key;
                since = t;
                thanked = false;
            }
        }
        wasClosed = closed;
    }

    void Holds(IHere me, Transform eye, HomeStormGrips.Grip grip, float t)
    {
        me.LooseAt = grip.at;
        pointed = true;
        if (grip.rope) Drawn(grip.at, eye.position + eye.forward * 0.45f + Vector3.down * 0.35f);
        if (thanked || t - since < HomeStormGrips.Held) return;
        thanked = true;
        helped.Add(grip.boat);
        VillagePeople.Says?.Invoke(grip.who, thanks[(grip.boat + helped.Count) % thanks.Length]);
    }

    void Drawn(Vector3 from, Vector3 to)
    {
        if (rope == null)
        {
            rope = new GameObject("The rope in the hand").AddComponent<LineRenderer>();
            rope.transform.SetParent(transform, false);
            rope.sharedMaterial = KitDrawn.Material(CityLooks.Rope);
            rope.startWidth = rope.endWidth = 0.035f;
            rope.positionCount = 2;
        }
        rope.enabled = true;
        rope.SetPosition(0, from);
        rope.SetPosition(1, to);
    }
}
