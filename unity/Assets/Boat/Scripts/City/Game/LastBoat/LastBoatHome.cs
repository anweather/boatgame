using System.Collections.Generic;
using UnityEngine;

// Home on the evening of the last boat (-last-boat; LastBoat): where the good way in runs and where the low lamp stands, and what the old pair does among the village's other people. On a day he may be late old Neth goes down to the water in the afternoon and is not at the fire. When his call comes Zer walks down with a lamp, hangs it on a stake in the sand and listens; now and then she takes her lantern up the slope behind it, a little to one side, and his light grows steady while she stands there, so that a crew sees what a second lamp does, and comes down again, for she is old. She stays till he is in, and as he lands they walk home together. All of it is laid as stays from what was said (LastBoatSaid), so every machine, a late friend and a save have the same two people. What she does by the water goes by the world's own seconds and not by the village's hours, for the night may wait for the crew (NightWaits) and she would climb at a third of a walk. On an evening whose turn is not his he is at the fire as ever and slips off only just before he could be late in another's place, and where the evening turns out to be somebody else's, or nobody's, he does not go, or comes in by himself (NotTonight). No good way in, no such evening.
public sealed class LastBoatHome
{
    public const float Leaves = 14f, SlipsOff = 19.3f, GivesUp = 7f, Pace = 1.3f, Slowly = 0.95f, StandsDown = 6f, ListensFor = 24f, ShowsFor = 26f, BetweenShows = 50f, Rests = 120f, LampBeside = 0.7f, StandsOff = 1.5f, StakeHigh = 0.95f, LanternHigh = 1.05f, HouseRoom = 0.6f, TheirRoom = 0.6f, Draught = 0.13f, Long = 4.6f, SitsAwhile = 60f;
    public const string Listens = "listening for the last boat", Shows = "showing him a second lamp", GoesDown = "gone down to his canoe";

    public readonly HomeVillageAlive alive;
    public readonly LastBoatWater water;
    public readonly LastBoat rule;
    public readonly Vector2 lampAt, stands;
    public readonly Vector2? showsAt;
    readonly LivePerson neth, zer, up;
    readonly List<LiveStay> nethsDay, zersDay;
    double zerFor = double.NaN, homeFor = double.NaN, upFor = double.NaN;
    Vector2? upAs;
    LiveStay comes;
    float lampGone = float.PositiveInfinity;
    float leaves = float.NaN;

    public bool CameInEarly { get; private set; }

    LastBoatHome(HomeVillageAlive alive, LastBoatWater water, LastBoatSaid said, bool his)
    {
        (this.alive, this.water) = (alive, water);
        rule = new LastBoat(water) { said = said };
        var side = new Vector2(water.home.Seaward.y, -water.home.Seaward.x);
        lampAt = water.home.near + side * LampBeside;
        stands = water.home.near - water.home.Seaward * StandsOff - side * LampBeside;
        showsAt = ShowsFrom(side);
        neth = alive.life.people.Find(p => p.index == HomeCast.Neth);
        zer = alive.life.people.Find(p => p.index == HomeCast.Zer);
        up = new LivePerson { index = zer.index, name = zer.name, row = zer.row, frame = zer.frame };
        nethsDay = new List<LiveStay>(neth.stays);
        zersDay = new List<LiveStay>(zer.stays);
        if (LastBoat.Due(said, alive.day) || said.Out && said.day == alive.day) GoesOut(alive.SecondsAt(his || said.Out ? Leaves : SlipsOff));
        else if (said.Out)
        {
            alive.life.Instead(neth, new List<LiveStay>());
            StaysOut();
        }
    }

    public static LastBoatHome Of(HomeVillageAlive alive, LastBoatSaid said, LastBoatWater water = null, bool his = true)
    {
        water ??= WaterOf(alive.plan);
        return water == null ? null : new LastBoatHome(alive, water, said, his);
    }

    public static LastBoatWater WaterOf(HomeVillagePlan plan) => WaterOf(plan, IslandPlan.Home(plan.site.seed));

    public static LastBoatWater WaterOf(HomeVillagePlan plan, IslandPlan island)
    {
        if (island.Grown is not { } g) return null;
        var moved = plan.site.middle - HomeVillageLaid.Site(island).middle;
        var houses = plan.huts.ConvertAll(h => (h.at - moved, Mathf.Max(h.wide, h.deep) * 0.6f));
        if (LeadingMarks.AtHome(island, houses) is not { } place) return null;
        return new LastBoatWater(new LeadingLine(place.line.near + moved, place.line.far + moved), g.gap + moved, p => island.Height(p - moved), p => plan.huts.Exists(h => h.Outside(p) < 0f), PalmsBy(island, place.line.near, moved));
    }

    public const float PalmsWithin = 130f;

    static List<BoatPalm> PalmsBy(IslandPlan island, Vector2 near, Vector2 moved)
    {
        var palms = new List<BoatPalm>();
        foreach (var p in PalmGroves.Place(island, island.seed))
            if ((island.centre + p.Foot - near).magnitude < PalmsWithin) palms.Add(new BoatPalm(island.centre + p.Foot + moved, p.LeanWay * p.lean, p.at.y, p.height, p.crown));
        return palms;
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
        leaves = t;
    }

    public bool MayBeLate(float t) => !CameInEarly && neth.StayAt(t) == null;

    public void NotTonight(double world, float t, double? taken)
    {
        if (float.IsNaN(leaves) || rule.said.evening != LastEvening.Not && rule.said.day == alive.day) return;
        float late = alive.SecondsAt(LastBoat.Latest);
        if (taken == null && t <= late) return;
        CameInEarly = true;
        float known = taken is { } since ? Mathf.Clamp(t - (float)(world - since), alive.SecondsAt(WhoseEvening.Dusk), t) : late;
        if (known < leaves) alive.life.Instead(neth, new List<LiveStay>(nethsDay));
        else Homeward(neth, nethsDay, water.landing, known + LastBoat.StepsOut, Vector2.zero, SitsAwhile);
        leaves = float.NaN;
    }

    public void Step(double world, float t)
    {
        var said = rule.said;
        if (said.evening is LastEvening.Not || said.evening == LastEvening.Over && said.day != alive.day && said.day + 1 != alive.day) return;
        if (zerFor != said.since)
        {
            zerFor = said.since;
            float began = t - (float)(world - said.since);
            if (said.day == alive.day && began >= 0f)
            {
                float there = ComesDown(began);
                if (said.listens <= 0f) said.listens = there - began;
            }
        }
        upAs = said.Out ? Up(world) is { } stay ? HomeVillageAlive.PlaceAt(stay, (float)(world - said.since)) : null : upAs;
        if (said.does != BoatDoes.Ashore || homeFor == said.doing) return;
        homeFor = said.doing;
        float landed = t - (float)(world - said.doing);
        if (landed >= 0f) WalkHome(landed);
        else lampGone = 0f;
    }

    float ComesDown(float t)
    {
        var from = Where(zer, zersDay, t);
        float leaves = t + StandsDown;
        var down = Walks(from, stands, leaves, Pace);
        comes = Walks(from, stands, StandsDown, Pace);
        var stays = Until(zersDay, leaves);
        stays.Add(down);
        stays.Add(Stay(Listening(), down.to, 24f * alive.secondsAnHour));
        alive.life.Instead(zer, stays);
        return down.to;
    }

    void StaysOut()
    {
        var stays = new List<LiveStay>();
        float till = alive.SecondsAt(GivesUp);
        stays.Add(Stay(Listening(), 0f, till));
        var back = Walks(stands, Where(zer, zersDay, till + 60f), till, Slowly);
        stays.Add(back);
        foreach (var s in zersDay)
            if (s.to > back.to + 1f && (s.from >= back.to || !s.Walks)) stays.Add(s.from >= back.to ? s : Stay(s.post, back.to, s.to));
        alive.life.Instead(zer, stays);
    }

    LivePost Listening() => Post(stands, water.home.Seaward, Listens, "a hand to the ear", "shading the eyes", "hailing");

    LiveStay Up(double world)
    {
        var said = rule.said;
        if (showsAt is not { } high || !said.Out || said.listens <= 0f || world >= said.until) return null;
        if (up.stays.Count == 0 || upFor != said.since)
        {
            upFor = said.since;
            up.stays.Clear();
            if (comes != null) up.stays.Add(comes);
            var shows = Post(high, water.home.Seaward, Shows, "holding a lamp");
            float next = said.listens + ListensFor, till = 24f * alive.secondsAnHour;
            for (int k = 0; next < till; k++)
            {
                var climbs = Straight(stands, high, next, Slowly);
                var back = Straight(high, stands, climbs.to + ShowsFor, Slowly);
                up.stays.Add(climbs);
                up.stays.Add(Stay(shows, climbs.to, back.from));
                up.stays.Add(back);
                next = back.to + (k < 1 ? BetweenShows : Rests);
            }
        }
        return up.StayAt((float)(world - said.since));
    }

    public LastBoatHome Follows(LastBoatHome before)
    {
        if (before != null) comes = before.comes;
        return this;
    }

    bool ByTheWater(double world) => rule.said.listens > 0f && world - rule.said.since >= rule.said.listens;

    public LiveNow Zers(double world, LiveNow n)
    {
        float since = (float)(world - rule.said.since);
        var stay = Up(world);
        if (!n.seen || stay == null && !(n.walks && rule.said.Out && ByTheWater(world))) return n;
        stay ??= new LiveStay { from = rule.said.listens, to = float.PositiveInfinity, post = Listening() };
        if (stay.Walks) return alive.life.Now(up, since);
        var act = VillageLife.ActFor(stay.post.acts[0], stay.post.posture);
        return new LiveNow { seen = act != null, at = stay.post.at, turn = Mathf.Atan2(stay.post.heading.x, stay.post.heading.y) * Mathf.Rad2Deg, act = act, actTime = since - stay.from, share = 1f, stay = stay };
    }

    void WalkHome(float landed)
    {
        float leaves = landed + LastBoat.StepsOut;
        Homeward(neth, nethsDay, water.landing, leaves, Vector2.zero);
        var stay = zer.stays.Find(s => s.from <= landed && s.to > landed);
        lampGone = leaves + 1f;
        if (stay == null || (HomeVillageAlive.PlaceAt(stay, landed) - stands).magnitude > 45f) return;
        var at = upAs is { } there ? there : HomeVillageAlive.PlaceAt(stay, leaves < stay.to ? leaves : stay.to - 0.01f);
        if (upAs != null)
        {
            var stays = Until(zer.stays, landed);
            stays.Add(Stay(Post(at, water.home.Seaward, Listens, "a hand to the ear"), landed, leaves));
            alive.life.Instead(zer, stays);
        }
        Homeward(zer, zersDay, at, leaves, water.home.Seaward * -TheirRoom);
    }

    void Homeward(LivePerson one, List<LiveStay> day, Vector2 from, float leaves, Vector2 off, float after = 90f)
    {
        var stays = Until(one.stays, one == neth ? 0f : leaves);
        if (one == neth) stays.Add(Stay(Post(water.landing, -water.home.Seaward, "stepping out of his canoe", "getting the breath back", "hands on the hips"), leaves - LastBoat.StepsOut, leaves));
        var next = day.Find(s => !s.Walks && s.to > leaves + after);
        var walk = Walks(from + off, next != null ? HomeVillageAlive.Foot(next.post) : alive.DoorOf(one.index), leaves, Slowly);
        stays.Add(walk);
        if (next != null && next.to > walk.to)
        {
            stays.Add(Stay(next.post, walk.to, next.to));
            stays.AddRange(day.FindAll(s => s.from >= next.to));
        }
        alive.life.Instead(one, stays);
    }

    public bool LampStands(double world, float t) => ByTheWater(world) && t < lampGone && (rule.said.evening != LastEvening.Over || lampGone < float.PositiveInfinity);

    public Vector3 LampAt => On(lampAt) + Vector3.up * StakeHigh;

    public Vector3? Lantern(double world) => Up(world) is { Walks: false } s ? s.post.at + Vector3.up * LanternHigh : null;

    public void Lamps(double world, float t, List<BoatLamp> into)
    {
        if (LampStands(world, t)) into.Add(new BoatLamp { at = lampAt, high = LampAt.y });
        if (Lantern(world) is { } l) into.Add(new BoatLamp { at = new Vector2(l.x, l.z), high = l.y, shows = true });
    }

    public KitRecipe Canoe()
    {
        var r = KitRecipe.Made("plain", "the last boat", Long, 1f);
        HomeParts.Canoe(r, Vector3.zero, 0f, Long, alive.plan.site.seed, null);
        return r;
    }

    public const int HisThwart = 1;
    public const float PoleThick = 0.03f;
    static readonly Vector3 inTheHand = PaddlingHands.PoleHeldAt + new Vector3(0f, PaddleStroke.Floor - 0.12f, PaddleStroke.Thwart(Long, HisThwart)), inTheBow = new(0f, 0.42f, 1.9f);
    const float HeldAhead = 0.62f, BowAhead = 2.02f;

    public struct Riding
    {
        public Vector3 at;
        public Quaternion turn;

        public Vector3 On(float right, float up, float ahead) => at + turn * new Vector3(right, up, ahead);
    }

    public Riding Rides(double world, float sea, float level, PaddleStroke.Answer? eased = null)
    {
        var said = rule.said;
        var at = said.At(world);
        var answers = eased ?? LastBoatSigns.Answers(said, world);
        float facing = said.Facing(world) * Mathf.Rad2Deg;
        var lies = new Vector3(at.x, Mathf.Max(sea, level + water.height(at) + Draught) - Draught, at.y);
        return new Riding { at = lies + Quaternion.Euler(0f, facing, 0f) * Vector3.forward * answers.ahead, turn = Quaternion.Euler(answers.pitch, facing + answers.yaw, answers.roll) };
    }

    public Vector3 HisLamp(double world, Riding canoe) => canoe.On(LastBoatSigns.Swing(rule.said, world), LastBoatSigns.Lifted(rule.said, world), Mathf.Lerp(HeldAhead, BowAhead, LastBoatSigns.OnTheBow(rule.said, world)));

    public Vector3 PolesFoot(double world, Riding canoe)
    {
        var foot = Vector3.Lerp(inTheHand, inTheBow, LastBoatSigns.OnTheBow(rule.said, world));
        return canoe.On(foot.x, foot.y, foot.z);
    }

    public LiveNow Seated(double world, Riding canoe)
    {
        float stroke = LastBoatSigns.StrokeTime(rule.said, world);
        bool paddles = !float.IsNaN(stroke);
        var act = PersonActs.Of(paddles ? PaddlingHands.Paddling : PaddlingHands.LightUp);
        var post = new LivePost { at = canoe.On(0f, PaddleStroke.Floor, PaddleStroke.Thwart(Long, HisThwart)), posture = Posture.Seat, seat = PaddleStroke.Seat, place = "his canoe", acts = new[] { act.name }, speaks = false };
        return new LiveNow { seen = true, at = post.at, turn = rule.said.Facing(world) * Mathf.Rad2Deg, tipped = canoe.turn, seat = post.seat, act = act, actTime = paddles ? Mathf.Repeat(stroke, PaddleStroke.Loop) : (float)(world % 600.0), share = 1f, stay = new LiveStay { from = 0f, to = float.PositiveInfinity, post = post } };
    }

    public bool Near(Vector2 at) => (at - water.home.near).magnitude < LastBoat.NoticesWithin || (at - alive.middle).magnitude < LastBoat.NoticesWithin * 0.5f;

    public double Dawn(double world, float t) => world + (24f * alive.secondsAnHour - t) + alive.SecondsAt(LastBoat.Daybreak);
}
