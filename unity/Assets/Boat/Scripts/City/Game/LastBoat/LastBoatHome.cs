using System.Collections.Generic;
using UnityEngine;

// Home on the evening of the last boat (-last-boat; LastBoat): where the good way in runs and where the low lamp stands, and what the old pair does among the village's other people. On a day he may be late old Neth goes down to the water in the afternoon and is not at the fire. When his call comes Zer walks down with a lamp, hangs it on a stake in the sand and listens; now and then she takes her lantern up the slope behind it, a little to one side, and his light grows steady while she stands there, so that a crew sees what a second lamp does, and comes down again, for she is old. She stays till he is in, and as he lands they walk home together. All of it is laid as stays from what was said (LastBoatSaid), so every machine, a late friend and a save have the same two people. No good way in, no such evening.
public sealed class LastBoatHome
{
    public const float Leaves = 14f, GivesUp = 7f, Pace = 1.3f, Slowly = 0.95f, StandsDown = 6f, ListensFor = 24f, ShowsFor = 26f, BetweenShows = 50f, Rests = 120f, LampBeside = 0.7f, StandsOff = 1.5f, StakeHigh = 0.95f, LanternHigh = 1.05f, HouseRoom = 0.6f, TheirRoom = 0.6f, Draught = 0.13f, Long = 4.6f;
    public const string Listens = "listening for the last boat", Shows = "showing him a second lamp", GoesDown = "gone down to his canoe";

    public readonly HomeVillageAlive alive;
    public readonly LastBoatWater water;
    public readonly LastBoat rule;
    public readonly Vector2 lampAt, stands;
    public readonly Vector2? showsAt;
    readonly LivePerson neth, zer;
    readonly List<LiveStay> nethsDay, zersDay;
    double zerFor = double.NaN, homeFor = double.NaN;
    float zerThere = float.PositiveInfinity, lampGone = float.PositiveInfinity;

    LastBoatHome(HomeVillageAlive alive, LastBoatWater water, LastBoatSaid said)
    {
        (this.alive, this.water) = (alive, water);
        rule = new LastBoat(water) { said = said };
        var side = new Vector2(water.home.Seaward.y, -water.home.Seaward.x);
        lampAt = water.home.near + side * LampBeside;
        stands = water.home.near - water.home.Seaward * StandsOff - side * LampBeside;
        showsAt = ShowsFrom(side);
        neth = alive.life.people.Find(p => p.index == HomeCast.Neth);
        zer = alive.life.people.Find(p => p.index == HomeCast.Zer);
        nethsDay = new List<LiveStay>(neth.stays);
        zersDay = new List<LiveStay>(zer.stays);
        if (LastBoat.Due(said, alive.day) || said.Out && said.day == alive.day) GoesOut(alive.SecondsAt(Leaves));
        else if (said.Out)
        {
            alive.life.Instead(neth, new List<LiveStay>());
            StaysOut();
        }
    }

    public static LastBoatHome Of(HomeVillageAlive alive, LastBoatSaid said, LastBoatWater water = null)
    {
        water ??= WaterOf(alive.plan);
        return water == null ? null : new LastBoatHome(alive, water, said);
    }

    public static LastBoatWater WaterOf(HomeVillagePlan plan) => WaterOf(plan, IslandPlan.Home(plan.site.seed));

    public static LastBoatWater WaterOf(HomeVillagePlan plan, IslandPlan island)
    {
        if (island.Grown is not { } g) return null;
        var moved = plan.site.middle - HomeVillageLaid.Site(island).middle;
        var houses = plan.huts.ConvertAll(h => (h.at - moved, Mathf.Max(h.wide, h.deep) * 0.6f));
        if (LeadingMarks.AtHome(island, houses) is not { } place) return null;
        return new LastBoatWater(new LeadingLine(place.line.near + moved, place.line.far + moved), g.gap + moved, p => island.Height(p - moved), p => plan.huts.Exists(h => h.Outside(p) < 0f));
    }

    Vector2? ShowsFrom(Vector2 side)
    {
        var eye = water.Place(water.outside, 0f);
        float near = Mathf.Atan2(water.height(lampAt) + StakeHigh - LastBoatWater.Eye, (lampAt - eye).magnitude);
        for (float back = 20f; back <= 38f; back += 3f)
            for (float aside = 7f; aside <= 13f; aside += 3f)
                foreach (float s in new[] { -1f, 1f })
                {
                    var at = water.home.near - water.home.Seaward * back + side * (s * aside);
                    float high = water.height(at) + LanternHigh;
                    if (water.height(at) < 0.8f || alive.plan.huts.Exists(h => h.Outside(at) < HouseRoom) || !water.Sees(eye, at, high)) continue;
                    if ((Mathf.Atan2(high - LastBoatWater.Eye, (at - eye).magnitude) - near) * Mathf.Rad2Deg < LastBoat.AboveBy * 2f) continue;
                    return at;
                }
        return null;
    }

    Vector3 On(Vector2 at) => new(at.x, alive.High(at), at.y);

    LiveStay Walks(Vector2 from, Vector2 to, float leaves, float pace) => HomeVillageAlive.Way(alive.plan, alive.crowd.folk.routes.Walk(from, to, true), leaves, pace);

    LiveStay Straight(Vector2 from, Vector2 to, float leaves, float pace) => HomeVillageAlive.Way(alive.plan, new[] { from, to }, leaves, pace);

    static LiveStay Stay(LivePost post, float from, float to) => new() { from = from, to = to, post = post };

    LivePost Post(Vector2 at, Vector2 ahead, string place, params string[] acts) => new() { at = On(at), heading = ahead.normalized, posture = Posture.Stand, place = place, acts = acts, steady = 0.7f };

    Vector2 Where(LivePerson one, List<LiveStay> day, float t)
    {
        var stay = day.Find(s => s.from <= t && s.to > t);
        return stay != null ? HomeVillageAlive.PlaceAt(stay, t) : alive.DoorOf(one.index);
    }

    List<LiveStay> Until(List<LiveStay> day, float t)
    {
        var stays = day.FindAll(s => s.to <= t);
        if (day.Find(s => s.from < t && s.to > t) is { } cut) stays.Add(HomeVillageAlive.CutAt(alive.plan, cut, t));
        return stays;
    }

    void GoesOut(float t)
    {
        var stays = Until(nethsDay, t);
        var walks = Walks(Where(neth, nethsDay, t), water.landing, t, Slowly);
        walks.going = "walking";
        stays.Add(walks);
        alive.life.Instead(neth, stays);
    }

    public void Step(double world, float t)
    {
        var said = rule.said;
        if (said.evening is LastEvening.Not || said.evening == LastEvening.Over && said.day != alive.day && said.day + 1 != alive.day) return;
        if (zerFor != said.since)
        {
            zerFor = said.since;
            float began = t - (float)(world - said.since);
            if (said.day == alive.day && began >= 0f) ComesDown(began);
            else zerThere = said.day == alive.day ? float.PositiveInfinity : 0f;
        }
        if (said.does != BoatDoes.Ashore || homeFor == said.doing) return;
        homeFor = said.doing;
        float landed = t - (float)(world - said.doing);
        if (landed >= 0f) WalkHome(landed);
        else lampGone = 0f;
    }

    void ComesDown(float t)
    {
        var from = Where(zer, zersDay, t);
        float leaves = t + StandsDown;
        var down = Walks(from, stands, leaves, Pace);
        zerThere = down.to;
        var stays = Until(zersDay, leaves);
        stays.Add(down);
        Listening(stays, down.to, 24f * alive.secondsAnHour, 0);
        alive.life.Instead(zer, stays);
    }

    void StaysOut()
    {
        var stays = new List<LiveStay>();
        float till = alive.SecondsAt(GivesUp);
        Listening(stays, 0f, till, 2);
        var back = Walks(stands, Where(zer, zersDay, till + 60f), till, Slowly);
        stays.Add(back);
        foreach (var s in zersDay)
            if (s.to > back.to + 1f && (s.from >= back.to || !s.Walks)) stays.Add(s.from >= back.to ? s : Stay(s.post, back.to, s.to));
        alive.life.Instead(zer, stays);
    }

    void Listening(List<LiveStay> stays, float from, float till, int shown)
    {
        var sea = water.home.Seaward;
        var listens = Post(stands, sea, Listens, "a hand to the ear", "shading the eyes", "hailing");
        float now = from, next = from + ListensFor;
        for (int k = shown; showsAt is { } up; k++)
        {
            var climbs = Straight(stands, up, next, Slowly);
            var shows = Post(up, sea, Shows, "holding a lamp");
            shows.steady = 1f;
            shows.speaks = false;
            var back = Straight(up, stands, climbs.to + ShowsFor, Slowly);
            if (back.to > till - 10f) break;
            stays.Add(Stay(listens, now, next));
            stays.Add(climbs);
            stays.Add(Stay(shows, climbs.to, climbs.to + ShowsFor));
            stays.Add(back);
            now = back.to;
            next = now + (k < 1 ? BetweenShows : Rests);
        }
        if (till > now) stays.Add(Stay(listens, now, till));
    }

    void WalkHome(float landed)
    {
        float leaves = landed + LastBoat.StepsOut;
        Homeward(neth, nethsDay, water.landing, leaves, Vector2.zero);
        var stay = zer.stays.Find(s => s.from <= landed && s.to > landed);
        bool down = stay != null && (HomeVillageAlive.PlaceAt(stay, landed) - stands).magnitude < 45f;
        lampGone = leaves + 1f;
        if (down) Homeward(zer, zersDay, HomeVillageAlive.PlaceAt(stay, leaves < stay.to ? leaves : stay.to - 0.01f), leaves, water.home.Seaward * -TheirRoom);
    }

    void Homeward(LivePerson one, List<LiveStay> day, Vector2 from, float leaves, Vector2 off)
    {
        var stays = Until(one.stays, one == neth ? 0f : leaves);
        if (one == neth) stays.Add(Stay(Post(water.landing, -water.home.Seaward, "stepping out of his canoe", "getting the breath back", "hands on the hips"), leaves - LastBoat.StepsOut, leaves));
        var next = day.Find(s => !s.Walks && s.to > leaves + 90f);
        var walk = Walks(from + off, next != null ? HomeVillageAlive.Foot(next.post) : alive.DoorOf(one.index), leaves, Slowly);
        stays.Add(walk);
        if (next != null && next.to > walk.to)
        {
            stays.Add(Stay(next.post, walk.to, next.to));
            stays.AddRange(day.FindAll(s => s.from >= next.to));
        }
        alive.life.Instead(one, stays);
    }

    public bool LampStands(float t) => rule.said.evening is LastEvening.Out or LastEvening.In or LastEvening.Over && t >= zerThere && t < lampGone && (rule.said.evening != LastEvening.Over || lampGone < float.PositiveInfinity);

    public Vector3 LampAt => On(lampAt) + Vector3.up * StakeHigh;

    public Vector3? Lantern(float t) => zer.StayAt(t) is { Walks: false } s && s.post.place == Shows ? s.post.at + Vector3.up * LanternHigh : null;

    public void Lamps(float t, List<BoatLamp> into)
    {
        if (LampStands(t)) into.Add(new BoatLamp { at = lampAt, high = LampAt.y });
        if (Lantern(t) is { } l) into.Add(new BoatLamp { at = new Vector2(l.x, l.z), high = l.y, shows = true });
    }

    public KitRecipe Canoe()
    {
        var r = KitRecipe.Made("plain", "the last boat", Long, 1f);
        HomeParts.Canoe(r, Vector3.zero, 0f, Long, alive.plan.site.seed, null);
        r.Add(SolidShape.Round, CityLooks.DarkWood, new Vector3(0f, LastBoatSigns.High * 0.5f, 0.5f), new Vector3(0.03f, LastBoatSigns.High - 0.1f, 0.03f), Quaternion.identity);
        return r;
    }

    public Vector3 Afloat(double world, float sea, float level, out float facing)
    {
        var at = rule.said.At(world);
        facing = rule.said.Facing(world) * Mathf.Rad2Deg;
        return new Vector3(at.x, Mathf.Max(sea, level + water.height(at) + Draught) - Draught, at.y);
    }

    public Vector3 HisLamp(double world, Vector3 canoe, float facing) => canoe + Quaternion.Euler(0f, facing, 0f) * new Vector3(LastBoatSigns.Swing(rule.said, world), LastBoatSigns.Lifted(rule.said, world), 0.5f);

    public LiveNow Seated(double world, Vector3 canoe, float facing)
    {
        bool paddles = LastBoatSigns.StrokeEvery(rule.said, world) > 0f;
        var post = new LivePost { at = canoe + Vector3.up * 0.1f, posture = paddles ? Posture.Squat : Posture.Floor, place = "his canoe", acts = new[] { paddles ? "digging" : "holding it out" }, speaks = false };
        var act = VillageLife.ActFor(post.acts[0], post.posture);
        return new LiveNow { seen = act != null, at = post.at, turn = facing, act = act, actTime = (float)(world % 600.0), share = 1f, stay = new LiveStay { from = 0f, to = float.PositiveInfinity, post = post } };
    }

    public bool Near(Vector2 at) => (at - water.home.near).magnitude < LastBoat.NoticesWithin || (at - alive.middle).magnitude < LastBoat.NoticesWithin * 0.5f;

    public double Dawn(double world, float t) => world + (24f * alive.secondsAnHour - t) + alive.SecondsAt(LastBoat.Daybreak);
}
