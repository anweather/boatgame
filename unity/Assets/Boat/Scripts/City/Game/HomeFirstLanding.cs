using System.Collections.Generic;
using UnityEngine;

// Who stands at the dock as the first raft comes in (-first-hour): on the first day of a world Rar and Niloth, who fish and dry nets there every morning, are back at their own morning posts from an hour before the first landing (FirstDayWaits: about half past five) until the fire is lit, and walk to it then. Without it they and most of the village are indoors at that very hour (docs/work/reviews/first-hour). Laid with the day, as who stays out late is (HomeEvenings); whoever has no place by the fire that evening is left as they were.
public static class HomeFirstLanding
{
    public const int Day = 0;
    public const float Leaves = 15.6f, StandsUntil = 18.35f;

    static readonly int[] who = { HomeCast.Rar, HomeCast.Niloth };

    public static void Lay(HomeVillagePlan plan, Folk folk, List<LivePerson> people, int day, float hour)
    {
        if (day != Day) return;
        foreach (int one in who) Stands(plan, folk.routes, people[one], folk.people[one].home.door, hour);
    }

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static void Stands(HomeVillagePlan plan, TownRoutes routes, LivePerson one, Vector2 door, float hour)
    {
        float leaves = WalkedTime.Clock(Leaves) * hour, until = WalkedTime.Clock(StandsUntil) * hour;
        if (HomePosts.Of(one.index, HomeWhen.Morning) is not { } morning) return;
        var post = HomeVillageAlive.PostAt(plan, morning);
        var fire = one.stays.Find(s => !s.Walks && s.post.place == "fire" && s.to > until);
        if (fire == null) return;
        var was = one.stays.Find(s => s.from <= leaves && s.to > leaves);
        var from = was != null ? HomeVillageAlive.PlaceAt(was, leaves) : door;
        var there = HomeVillageAlive.Way(plan, routes.Walk(from, Flat(post.Approach), true), leaves, HomeVillageAlive.Ambles);
        var on = HomeVillageAlive.Way(plan, routes.Walk(Flat(post.Approach), HomeVillageAlive.Foot(fire.post), true), until, HomeVillageAlive.Ambles);
        if (there.to > until - HomeVillageAlive.Worth || on.to > fire.to - HomeVillageAlive.Worth) return;
        var stays = one.stays.FindAll(s => s.to <= leaves);
        if (was != null && was.from < leaves) stays.Add(HomeVillageAlive.CutAt(plan, was, leaves));
        stays.Add(there);
        stays.Add(new LiveStay { from = there.to, to = until, post = post });
        stays.Add(on);
        fire.from = on.to;
        stays.Add(fire);
        stays.AddRange(one.stays.FindAll(s => s.from >= fire.to));
        one.stays.Clear();
        one.stays.AddRange(stays);
    }
}
