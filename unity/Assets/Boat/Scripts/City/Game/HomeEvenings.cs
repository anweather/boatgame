using System.Collections.Generic;
using UnityEngine;

// Who stays out late at the home village on a fair evening: three by the fire and two at the dock's head, not the same every day, who walk home before midnight. Laid once everybody's day is known and before the weather is; nobody stays up where somebody else walks close past them.
public static class HomeEvenings
{
    public const float LateFrom = 19f, ToTheDock = 19.2f, FireTo = 22.2f, DockTo = 22f, HomeBy = 23.5f, LateSpread = 1.1f, PastASeat = 0.55f;

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static readonly int[] keepsTheFire = { HomeCast.Riramu, HomeCast.Neth, HomeCast.Zenogok, HomeCast.Loth, HomeCast.Sano, HomeCast.Kas };

    static readonly int[] atTheDock = { HomeCast.Rar, HomeCast.Niloth };

    static HomePost AtTheDock(HomeVillagePlan plan, int who)
    {
        var head = plan.site.Local(plan.site.DockHead);
        bool right = who == HomeCast.Rar;
        return new HomePost
        {
            who = who, when = HomeWhen.Fire, place = "dock late", circle = "dock late", u = head.x + (right ? 0.6f : -0.6f), v = head.y + 0.75f, turn = right ? 335f : 25f, posture = Posture.Floor, seat = PersonActing.SeatHigh,
            acts = right ? new[] { "leaning back", "pointing up", "hands on the knees" } : new[] { "hands in the lap", "leaning back", "hands on the knees" },
        };
    }

    public const int ByTheFire = 3;

    static IEnumerable<int> MayStayUp(int seed, int day)
    {
        foreach (int who in atTheDock) yield return who;
        yield return HomeCast.Famer;
        int first = (int)(Seeded.Unit(seed, day, HomeNights.Salt) * keepsTheFire.Length) % keepsTheFire.Length;
        for (int k = 0; k < keepsTheFire.Length; k++) yield return keepsTheFire[(first + k * 5) % keepsTheFire.Length];
    }

    public static void Late(HomeVillagePlan plan, Folk folk, List<LivePerson> people, int day, DaySky sky, float hour)
    {
        if (HomeNights.Wet(sky)) return;
        int kept = 0;
        foreach (int who in MayStayUp(plan.site.seed, day))
        {
            if (kept == ByTheFire) return;
            var one = people[who];
            var before = one.stays.ConvertAll(s => (s, s.to));
            Late(plan, folk.routes, one, folk.people[one.index].home.door, day, hour);
            if (one.stays.TrueForAll(s => before.Exists(b => b.s == s) || !InTheWay(s, one, people)) && !before.Exists(b => b.to != b.s.to && InTheWay(b.s, one, people, b.to)))
            {
                if (System.Array.IndexOf(atTheDock, who) < 0) kept++;
                continue;
            }
            one.stays.Clear();
            foreach (var (s, to) in before)
            {
                s.to = to;
                one.stays.Add(s);
            }
        }
    }

    static bool InTheWay(LiveStay sits, LivePerson one, List<LivePerson> people, float after = 0f)
    {
        if (sits.Walks) return false;
        var seat = Flat(sits.post.at);
        foreach (var o in people)
            if (o != one && o.stays.Exists(s => s.Walks && s.to >= Mathf.Max(sits.from, after) && s.from <= sits.to && Passes(s, seat))) return true;
        return false;
    }

    static bool Passes(LiveStay walk, Vector2 seat)
    {
        for (int i = 1; i < walk.path.Length; i++)
            if (HomeWay.Segment(seat, Flat(walk.path[i - 1]), Flat(walk.path[i])) < PastASeat) return true;
        return false;
    }

    static void Late(HomeVillagePlan plan, TownRoutes routes, LivePerson one, Vector2 door, int day, float hour)
    {
        bool fire = System.Array.IndexOf(atTheDock, one.index) < 0;
        var dock = fire ? null : AtTheDock(plan, one.index);
        int at = one.stays.FindLastIndex(s => !s.Walks && s.post.place == "fire" && s.to > WalkedTime.Clock(LateFrom) * hour);
        if (at < 0) return;
        var stays = one.stays;
        var sits = stays[at];
        stays.RemoveRange(at + 1, stays.Count - at - 1);
        var from = fire ? HomeVillageAlive.Foot(sits.post) : HomeVillageAlive.Foot(HomeVillageAlive.PostAt(plan, dock));
        var home = HomeNights.Outside(plan, routes, from, door);
        float walks = HomeVillageAlive.Way(plan, home, 0f, HomeVillageAlive.Ambles).to;
        float until = Mathf.Min(WalkedTime.Clock(HomeBy) * hour - walks, WalkedTime.Clock((fire ? FireTo : DockTo) + LateSpread * Seeded.Unit(plan.site.seed, (fire ? one.index : 0) * 64 + 1, day, HomeNights.Salt)) * hour);
        if (fire) sits.to = until;
        else
        {
            var post = HomeVillageAlive.PostAt(plan, dock);
            sits.to = Mathf.Clamp(WalkedTime.Clock(ToTheDock) * hour, sits.from + HomeVillageAlive.Worth, sits.to);
            var out_ = HomeVillageAlive.Way(plan, HomeNights.Outside(plan, routes, Flat(sits.post.Approach), Flat(post.Approach)), sits.to, HomeVillageAlive.Ambles);
            if (out_.to > until - HomeVillageAlive.Worth) return;
            stays.Add(out_);
            stays.Add(new LiveStay { from = out_.to, to = until, post = post });
        }
        stays.Add(HomeVillageAlive.Way(plan, home, until, HomeVillageAlive.Ambles));
    }
}
