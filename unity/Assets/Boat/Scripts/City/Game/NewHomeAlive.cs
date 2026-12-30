using System;
using System.Collections.Generic;
using UnityEngine;

// The village's twenty-four on their new island for one day (#1631, D8), from the clock and the deeds alone (VillageRising), so every machine shows the same: asleep in the sand under the sails until their home is whole and in it after; at the work by day, whatever is being raised: a log carried from the stack, the ground dug, the posts hauled up, three on the rafters and the rest below handing up thatch; the old by the fire with cord and basket, the children at the water and the hopping stones; when nothing is rising, each at what they have made there (NewHomePosts, NewHomeLife) or at their own trade; down to the water's edge to see the sun go in the arch; on the way home one of each household lights its lamp, one after another (NewHomeEvening); and all at one fire in the evening, the camp's until half of them have a roof and then the village's own (HomePosts' places round it). They walk round what stands and rather on the worn ways (NewHomeFeet). On the day they land they come up from the water one after another.
public sealed class NewHomeAlive : LiveVillage
{
    public const float Ambles = 1.25f, Lifted = 0.03f, Settles = 1f, SongFrom = 19.9f, WaterTo = 18.1f, ComesApart = 3.5f, WallOff = 0.95f, Climbs = 0.55f, Lights = 5f, Apart = 0.42f;
    public const float FirstRest = 300f, StillArriving = 600f, UnderIt = 12f;
    public const int Half = 12;

    static readonly (float from, float to)[] blocks = { (7.3f, 9.5f), (9.55f, 12.3f), (13.7f, 15.1f), (15.15f, 16.5f) };
    static readonly int[] up = { HomeCast.Kas, HomeCast.Rar, HomeCast.Niloth };
    static readonly List<int> hands = new() { HomeCast.Moralik, HomeCast.Sukir, HomeCast.Zenogok, HomeCast.Viri, HomeCast.Nel, HomeCast.Sano, HomeCast.Nek, HomeCast.Kas, HomeCast.Rar, HomeCast.Niloth };
    static readonly float[] stands = { 24f, -28f, 158f, -156f, 52f, -58f, 180f, 128f, 4f, -126f };

    public readonly NewVillagePlan laid;
    public readonly RisingDeeds deeds;
    public readonly double dawn;
    public readonly Landfall landfall;
    public readonly CameAshore came;
    readonly HomeVillagePlan plan;
    readonly NewHomeFeet feet;
    readonly NewHomeLife life_;
    readonly Vector2 centre;
    readonly Vector2? hops;
    readonly List<CampSleeper>[] mats;

    readonly Lazy<Folk> folk;

    public override Folk Folk => folk.Value;

    public override int Number => NewHomeNumber;

    public override bool SaysWhy => false;

    public override void Tells(float seconds, ref CrewSeen seen)
    {
        var r = VillageRising.At(dawn + seconds, deeds, null, laid.places);
        seen.ashore = r.PeopleAshore > 0;
        seen.firstRoof = r.PeopleHoused > 0;
        seen.lastRoof = r.EveryoneHoused;
        seen.nothingLeft = life_.NothingLeft(r);
    }

    public VillageRising At(float hour) => VillageRising.At(dawn + SecondsAt(hour), deeds, null, laid.places);

    public NewHomeAlive(NewVillagePlan laid, RisingDeeds deeds, double dawn, Vector2 centre, PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, float secondsAnHour, CameAshore came = null, IReadOnlyList<PersonFrame> singers = null, int world = 1, int today = 0, ShelfBook shelf = null)
    {
        this.laid = laid;
        this.deeds = deeds;
        this.dawn = dawn;
        this.centre = centre;
        this.secondsAnHour = secondsAnHour;
        plan = laid.village;
        feet = NewHomeFeet.On(laid);
        life_ = NewHomeLife.On(laid);
        hops = NewHomeStands.HopsAt(plan);
        middle = plan.site.middle + centre;
        hats = Array.ConvertAll(HomeCast.All, h => h.hat);
        mats = new List<CampSleeper>[plan.huts.Count];
        for (int i = 0; i < mats.Length; i++) mats[i] = new List<CampSleeper>();
        foreach (var s in laid.camp.Sleepers()) mats[s.hut].Add(s);
        var cast = HomeCast.Rows(rows);
        var people = new List<LivePerson>();
        for (int i = 0; i < HomeCast.Count; i++)
        {
            people.Add(new LivePerson { index = i, name = HomeCast.All[i].is_, row = cast[i], frame = frames[cast[i].model] });
        }
        this.came = came;
        folk = new Lazy<Folk>(() => new Folk(TalkTowns.NewHome(laid, centre, world)));
        day = today;
        if (came is { Placed: true } && !double.IsInfinity(deeds.FirstLanding)) landfall = new Landfall(plan, laid.camp, came, VillageRising.At(deeds.FirstLanding, deeds, null, laid.places), centre, Way, who => CarryPlan.Guest(who) ? GuestAt(who, false) : FlatOf(Fire(who, false, "hands in the lap").Approach), who => CarryPlan.Guest(who) ? singers?[who - CarryPlan.People] ?? people[HomeCast.Kas].frame : people[who].frame);
        for (int i = 0; i < HomeCast.Count; i++) new Living(this, i, people[i].stays).Live();
        foreach (var (at, mast) in deeds.back) CarryItBack(people, at, mast);
        TheCrewsWall(people, shelf ?? ShelfKept.Now.book?.Invoke());
        NewHomeApart.Lay(people, SecondsAt(23.999f), p => feet.Free(p - centre), p => plan.Ground(p - centre) + Lifted, Lands);
        life = new VillageLife(NewHomeLaid.Seed * 7919 + 1631, people);
    }

    void TheCrewsWall(List<LivePerson> people, ShelfBook shelf)
    {
        if (shelf == null || double.IsInfinity(deeds.FirstLanding) || ShelfKeeps.OfTheNew(laid) is not { } own) return;
        double whole = ShelfKeeps.WholeAt(At(23.99f)) - dawn;
        if (whole > SecondsAt(23f)) return;
        wallAt = ShelfKeeps.InTheWorld(own, centre);
        ShelfVisits.Lay(ShelfWays.OfTheNew(plan, centre, Way), wallAt, NewHomeLaid.Seed, people, day, secondsAnHour, shelf, (float)whole);
    }

    static readonly int[] bearers = { HomeCast.Moralik, HomeCast.Kas };

    void CarryItBack(List<LivePerson> people, double at, int mast)
    {
        float from = (float)(at - dawn);
        if (from < SecondsAt(1f) || from > SecondsAt(22.6f)) return;
        var sail = laid.camp.sails.Find(s => At(HourAt(from)).Under(s.huts[0]) == At(HourAt(from)).SailOf(mast));
        if (sail == null) return;
        for (int k = 0; k < bearers.Length; k++) new Living(this, bearers[k], people[bearers[k]].stays).Bears(from, sail, k == 0 ? -1f : 1f);
    }

    Vector2 FlatOf(Vector3 p) => new(p.x - centre.x, p.z - centre.y);

    public bool Lives(int who) => came == null || came.here[who];

    bool Lands(int who) => landfall != null && landfall.Has(who);

    double LandedAt(int who) => Lands(who) ? came.handed[who] : deeds.LandedAt(HomeCast.All[who].hut);

    public bool Arriving(int who, double world) => Lands(who) && world < landfall.Until(who);

    Vector2 GuestAt(int who, bool village)
    {
        var fire = village ? plan.site.middle : laid.camp.fire;
        return fire + HomeVillageSite.Compass((village ? plan.site.Facing : laid.camp.facing) + 24f + 62f * (who - CarryPlan.People)) * 4.4f;
    }

    static readonly string[] sit = { "arms round the knees", "leaning back", "arms round the knees" }, sleep = { "asleep on the knees" };

    LiveNow Guest(int who, double world, float t)
    {
        if (landfall == null || !landfall.Has(who) || world < came.handed[who] - 0.05) return default;
        double since = landfall.Until(who);
        if (world < since) return landfall.Now(who, world);
        bool village = AtTheVillage(At(4f)), night = t < SecondsAt(5.6f) || t > SecondsAt(22.2f) + 20f * (who - CarryPlan.People);
        var at = GuestAt(who, village);
        var fire = village ? plan.site.middle : laid.camp.fire;
        var n = AboardAlive.Rests(came.seed, who, Foot(at), Mathf.Atan2(fire.x - at.x, fire.y - at.y) * Mathf.Rad2Deg, Posture.KneesUp, 0f, night && world > since + 40.0 ? sleep : sit, world);
        CrossingFaces.Lay(ref n, who, CrossingPart.FirstEvening);
        return AboardAlive.Upright(n, (float)(world - since), 1.4f);
    }

    public LiveNow Now(int who, float t)
    {
        double world = dawn + t;
        if (CarryPlan.Guest(who)) return Guest(who, world, t);
        if (!Lives(who) || Lands(who) && world < came.handed[who] - 0.05) return default;
        if (Arriving(who, world)) return landfall.Now(who, world);
        var n = life.Now(life.people[who], t);
        if (Lands(who) && world < came.handed[who] + StillArriving) CrossingFaces.Lay(ref n, who, CrossingPart.FirstEvening);
        n.wet = Lands(who) && landfall.Wet(who, world);
        if (Lands(who)) landfall.Watches(ref n, world);
        return n;
    }

    public bool RollLies(int hers, float t, out Vector3 at, out Quaternion turn)
    {
        (at, turn) = (default, Quaternion.identity);
        return landfall != null && landfall.RollLies(hers, dawn + t, out at, out turn);
    }

    VillageRising risen;

    VillageRising RisenAt(double world) => risen != null && risen.now == world ? risen : risen = VillageRising.At(world, deeds, null, laid.places);

    public bool Lies(int who, float t, out PersonThing thing, out Vector3 at, out Quaternion turn)
    {
        (thing, at, turn) = (PersonThing.None, default, Quaternion.identity);
        double world = dawn + t;
        return Lands(who) && world >= came.handed[who] - 0.05 && !RisenAt(world).Housed(HomeCast.All[who].hut) && landfall.Lies(who, world, out thing, out at, out turn);
    }

    public Vector3 Flames(float hour)
    {
        var fire = AtTheVillage(At(hour)) ? plan.site.middle : laid.camp.fire;
        return Put(fire, plan.Ground(fire) + FireSung.FlamesUp);
    }

    static bool AtTheVillage(VillageRising r) => r.things[0].Whole && r.PeopleHoused >= Half;

    Vector3 Put(Vector2 p, float high) => new(p.x + centre.x, high, p.y + centre.y);

    Vector3 Foot(Vector2 p) => Put(p, plan.Ground(p));

    static float U(int a, int b) => Seeded.Unit(1631, a, b, 7703);

    static bool Child(int who) => HomeCast.All[who].mother >= 0;

    static bool Old(int who) => who is HomeCast.Ratasen or HomeCast.Riramu or HomeCast.Famer or HomeCast.Neth or HomeCast.Zer;

    LivePost Post(string place, Vector2 at, Vector2 toward, Posture posture, float steady, params string[] acts) => new() { at = Foot(at), heading = (toward - at).sqrMagnitude < 1e-4f ? plan.site.toSea : (toward - at).normalized, posture = posture, steady = steady, acts = acts, place = place, circle = place };

    LivePost Fire(int who, bool village, string first)
    {
        if (village)
        {
            var h = HomePosts.Of(who, HomeWhen.Fire);
            var at = plan.site.At(h.u, h.v);
            var post = new LivePost { at = Put(at, plan.Ground(at) + h.up), heading = HomeVillageSite.Compass(h.turn + plan.site.Facing), seat = h.seat, steady = h.steady, posture = h.posture, acts = h.acts, place = "fire", circle = h.circle, speaks = !h.quiet, teller = h.teller, firstActWith = h.firstActWith };
            if (!h.ring && who is not (HomeCast.Sugon or HomeCast.Vikir)) return post;
            var side = plan.site.middle + HomeVillageSite.Compass(plan.site.Facing + 118f + 17f * (who == HomeCast.Sugon ? 5 : who == HomeCast.Vikir ? -1 : who % 5)) * 3.5f;
            return Post("fire", side, plan.site.middle, Posture.Floor, 0f, "clapping", "leaning back", "hands in the lap", "eating", "chin in hand");
        }
        var camp = laid.camp;
        int n = 0;
        for (int i = 0; i < who; i++) n += Old(i) == Old(who) ? 1 : 0;
        if (Old(who))
        {
            var seat = camp.seats[n / 2];
            var out_ = (seat - camp.fire).normalized;
            var p = seat + new Vector2(out_.y, -out_.x) * (n % 2 == 0 ? 0.42f : -0.42f);
            var post = Post("fire", p, camp.fire, Posture.Seat, 0f, first, "hands on the knees", "nodding", "drinking");
            post.seat = 0.35f;
            post.teller = who == HomeCast.Famer;
            return post;
        }
        bool inner = n < 9;
        float a = inner ? new[] { 28f, 50f, 72f, 136f, 156f, 206f, 226f, 288f, 312f }[n] : 24f + (n - 9) * 34.5f, r = inner ? 2.35f : 3.5f;
        var at_ = camp.fire + HomeVillageSite.Compass(camp.facing + a) * (r + 0.25f * U(who, 1));
        return Post("fire", at_, camp.fire, n % 3 == 1 ? Posture.KneesUp : Posture.Floor, 0f, n % 3 == 1 ? "arms round the knees" : first, "leaning back", "hands in the lap", "eating", "clapping");
    }

    LivePost Work(int who, VillageRising r, bool through, out HomeHut roof)
    {
        roof = null;
        var on = r.things.Find(t => t.Begun && !t.Whole);
        if (Child(who)) return Play(who, r);
        if (Old(who)) return Sits(who, r);
        int k = hands.IndexOf(who);
        if (on == null || k < 0) return Trade(who, r);
        if (on.kind is RisingKind.Home or RisingKind.CanoeShed)
        {
            var h = plan.huts[on.which];
            int high = Array.IndexOf(up, who);
            if (high >= 0 && through && on.kind == RisingKind.Home)
            {
                roof = h;
                var (seat, facing) = RisingHome.OnTheRafters(h)[high];
                var p = h.World(new Vector2(seat.x, seat.z));
                return new LivePost { at = Put(p, h.floor + seat.y - PersonActing.SeatHigh), heading = HomeVillageSite.Compass(h.doorTo + facing), posture = Posture.Seat, steady = 0.8f, acts = new[] { "twisting cord", "pointing the way", "hands on the knees" }, place = "the roof", circle = "the roof" };
            }
            var at = h.at + HomeVillageSite.Compass(h.doorTo + stands[k]) * (Mathf.Max(h.wide, h.deep) * 0.5f + WallOff + 0.35f * U(who, 3));
            return on.stage switch
            {
                RisingStage.Timber or RisingStage.Ground => k % 3 == 1 ? Post("the home", at, h.at, Posture.Own, 0.8f, "hauling") : k % 3 == 2 ? Post("the home", at, h.at, Posture.Stand, 0.2f, "hands on the hips", "pointing the way", "listening") : Post("the home", at, h.at, Posture.Squat, 0.85f, "digging", "hands on the knees"),
                RisingStage.Posts => k % 3 == 0 ? Post("the home", at, h.at, Posture.Own, 0.8f, "hauling") : k % 3 == 1 ? Post("the home", at, h.at, Posture.Own, 0.8f, "hammering") : Post("the home", at, h.at, Posture.Squat, 0.8f, "digging", "hands on the knees"),
                _ => k % 3 == 1 ? Post("the home", at, h.at, Posture.Own, 0.75f, "hauling") : Post("the home", at, h.at, Posture.Stand, 0.75f, "hanging mats", "hands on the hips", "pointing up"),
            };
        }
        var piece = plan.Piece(on.kind == RisingKind.Commons ? k % 2 == 0 ? HomePieceKind.AskBoard : HomePieceKind.Stall : HomePieceKind.Shelter);
        var by = piece.at + HomeVillageSite.Compass(piece.turn + stands[k]) * (piece.half.magnitude + 0.9f);
        return k % 3 == 0 ? Post("the board", by, piece.at, Posture.Own, 0.8f, "hammering") : k % 3 == 1 ? Post("the board", by, piece.at, Posture.Squat, 0.8f, "digging", "hands on the knees") : Post("the board", by, piece.at, Posture.Stand, 0.3f, "hands on the hips", "pointing the way");
    }

    LivePost Trade(int who, VillageRising r)
    {
        LivePost ByShore(int n, Posture posture, float steady, params string[] acts) => Along(n, 0f, posture, steady, acts);
        LivePost Along(int n, float on, Posture posture, float steady, params string[] acts)
        {
            var s = plan.shore[Mathf.Min(n, plan.shore.Count - 1)];
            return Post("the shore", s.at - s.Across * (1.15f + 0.2f * U(who, 5)) + s.Along * on, s.at + s.Along * on, posture, steady, acts);
        }
        var camp = laid.camp;
        switch (who)
        {
            case HomeCast.Nek when r.Thing(RisingKind.LoomShelter).Whole:
                var loom = plan.Piece(HomePieceKind.Loom);
                return Post("the loom", loom.at + loom.Along * 0.62f, loom.at, Posture.Stand, 0.9f, "weaving at the loom", "hands on the hips");
            case HomeCast.Viri when r.things[0].Whole:
                var stall = plan.Piece(HomePieceKind.Stall);
                return Post("the stall", stall.at - stall.Along * 0.1f, stall.at + stall.Along * 4f, Posture.Stand, 0.4f, "hands on the hips", "shading the eyes", "beckoning");
            case HomeCast.Nel when r.Housed(HomeVillageData.Kept):
                var kept = plan.huts[HomeVillageData.Kept];
                return Post("the taro", kept.at - kept.Front * (kept.deep * 0.5f + 3.6f), kept.at, Posture.Squat, 0.8f, "digging", "hands on the knees");
            case HomeCast.Sukir: return Along(0, -0.7f, Posture.Own, 0.85f, "scraping a hull");
            case HomeCast.Loth: return Along(0, 0.8f, Posture.Stand, 0.4f, "hands on the hips", "pointing the way", "listening");
            case HomeCast.Moralik: return ByShore(1, Posture.Own, 0.7f, "hauling");
            case HomeCast.Zenogok: return ByShore(2, Posture.Squat, 0.7f, "turning fish", "rubbing the hands");
            case HomeCast.Sano: return ByShore(3, Posture.Stand, 0.75f, "hanging fish", "shading the eyes");
            case HomeCast.Rar: return ByShore(4, Posture.Stand, 0.7f, "hanging fish", "hands on the hips");
            case HomeCast.Niloth: return ByShore(5, Posture.Stand, 0.5f, "shading the eyes", "listening");
        }
        var stack = camp.stacks[who % camp.stacks.Count];
        return Post("the camp", stack.at + (stack.at - camp.fire).normalized * 1.25f, stack.at, who % 2 == 0 ? Posture.Stand : Posture.Squat, 0.4f, "hands on the hips", "filling a gourd", "hands on the knees");
    }

    LivePost Sits(int who, VillageRising r)
    {
        bool village = AtTheVillage(r);
        var post = Fire(who, village, who switch { HomeCast.Riramu => "plaiting a basket", HomeCast.Neth => "whittling", HomeCast.Zer => "twisting cord", HomeCast.Famer => "twisting cord", _ => "hands in the lap" });
        post.steady = 0.6f;
        if (village) post.acts = new[] { who switch { HomeCast.Riramu => "plaiting a basket", HomeCast.Neth => "whittling", HomeCast.Zer => "grating a nut", HomeCast.Famer => "twisting cord", _ => "nodding" }, "hands on the knees", "nodding", "drinking" };
        return post;
    }

    LivePost Play(int who, VillageRising r)
    {
        if (hops is { } h && r.PeopleHoused >= Half && who is HomeCast.Pogok or HomeCast.Vikir or HomeCast.Kemu)
        {
            int k = who == HomeCast.Pogok ? 0 : who == HomeCast.Vikir ? -1 : 2;
            var along = HomeVillageSite.Compass(plan.site.Facing + 65f);
            return Post("the hopping stones", h + along * (k == 0 ? -0.1f : -2.5f - 0.7f * k), h, k == 0 ? Posture.Own : Posture.Stand, 0.7f, k == 0 ? "hopping" : "clapping", "clapping", "pointing the way");
        }
        var edge = Water(who, 2.2f);
        return who % 2 == 0 ? Post("the water", edge, edge + Vector2.left * 5f, Posture.Own, 0.7f, "skipping a stone") : Post("the water", edge, edge + Vector2.left * 5f, Posture.Squat, 0.6f, "playing with a canoe", "hands on the knees");
    }

    Vector2 Water(int who, float up_)
    {
        float along = (who * 7 % HomeCast.Count - (HomeCast.Count - 1) * 0.5f) * 1.15f;
        var p = EveningDoorIsle.Landing + new Vector2(24f, along + 9f);
        for (int k = 0; k < 90 && plan.Ground(p) > up_ * 0.5f; k++) p.x -= 0.4f;
        return p + new Vector2(0.5f + 1.6f * U(who, 7), 0f);
    }

    LivePost Sunset(int who)
    {
        var p = Water(who, 1.9f);
        bool sits = who % 3 == 0 && !Child(who);
        return Post("the water", p, EveningDoorIsle.High, sits ? Posture.KneesUp : Posture.Stand, 0.3f, sits ? "arms round the knees" : who % 3 == 1 ? "shading the eyes" : "listening", "leaning back", "hands on the hips", "pointing the way");
    }

    LivePost Asleep(int who)
    {
        int hut = HomeCast.All[who].hut, n = 0;
        for (int i = 0; i < who; i++) n += HomeCast.All[i].hut == hut ? 1 : 0;
        var mat = mats[hut][n];
        return new LivePost { at = Put(mat.at, plan.Ground(mat.at) + 0.05f), heading = HomeVillageSite.Compass(mat.facing), posture = Posture.Lying, steady = 1f, acts = new[] { Child(who) || who % 3 == 0 ? "asleep on the side" : "asleep on the back" }, place = "mat " + who, speaks = false, roofed = true };
    }

    IReadOnlyList<Vector2> Way(Vector2 a, Vector2 b) => feet.Way(a, b);

    static float Long(IReadOnlyList<Vector2> line)
    {
        float l = 0f;
        for (int i = 1; i < line.Count; i++) l += (line[i] - line[i - 1]).magnitude;
        return l;
    }

    LivePost Lived(int who, int block, VillageRising r, List<LifeNow> now)
    {
        foreach (var n in now)
            if (!n.Whole && n.Thing.person == who && !Child(who) && !Old(who)) return On(NewHomePosts.Making(n.place));
        foreach (var h in NewHomePosts.All)
            if (h.who == who && (h.blocks & 1 << block) != 0 && now.Exists(n => n.Whole && n.Thing.kind == h.kind)) return On(NewHomePosts.At(life_.Place(h.kind), h));
        return null;
    }

    LivePost On(NewHomePosts.Spot s)
    {
        var p = Post(s.place, s.at, s.at + HomeVillageSite.Compass(s.turn), s.posture, s.steady, s.acts);
        p.at = Put(s.at, plan.Ground(s.at) + s.up);
        p.seat = s.seat;
        p.stool = s.stool;
        return p;
    }

    (Vector2 at, float hour)? LampOf(int who, VillageRising r)
    {
        if (who == NewHomePosts.LightsTheWay && life_.Place(LifeKind.WayLamp) is { } way && life_.Of(r).Exists(n => n.Whole && n.place == way)) return (way.at, NewHomeEvening.WayAt);
        int hut = HomeCast.All[who].hut;
        return NewHomePosts.Lighter(hut) == who && r.Housed(hut) && life_.lamps[hut] is { } lamp ? (lamp, NewHomeEvening.LitAt(hut)) : null;
    }

    LivePost Lighting(Vector2 lamp)
    {
        var way = (plan.site.middle - lamp).normalized;
        for (int k = 0; k < 12; k++)
        {
            var off = HomeVillageSite.Compass(k * 30f) * 0.75f;
            if (!feet.Reached(lamp + off)) continue;
            if (k == 0 || Vector2.Dot(off.normalized, (plan.site.middle - lamp).normalized) > Vector2.Dot(way.normalized, (plan.site.middle - lamp).normalized) || !feet.Reached(lamp + way.normalized * 0.75f)) way = off.normalized;
        }
        return Post("the lamp", lamp + way * 0.75f, lamp, Posture.Stand, 1f, "picking fruit");
    }

    sealed class Living
    {
        readonly NewHomeAlive v;
        readonly int who;
        readonly List<LiveStay> stays;
        Vector2 here;
        float free;

        public Living(NewHomeAlive v, int who, List<LiveStay> stays)
        {
            this.v = v;
            this.who = who;
            this.stays = stays;
        }

        float S(float hour) => v.SecondsAt(hour);

        public void Live()
        {
            int hut = HomeCast.All[who].hut;
            double landed = v.LandedAt(who) - v.dawn;
            float end = S(23.999f);
            if (landed >= end || !v.Lives(who)) return;
            var home = v.plan.huts[hut];
            var early = v.At(4f);
            bool comes = landed > -StillArriving;
            if (comes)
            {
                Arrives(hut, (float)landed);
                if (free >= end) return;
            }
            else if (early.Housed(hut)) (here, free) = (home.DoorOut, S(5.7f + 0.8f * U(who, 11)));
            else
            {
                var mat = v.Asleep(who);
                here = Flat(mat.at);
                free = S(5.6f + 0.7f * U(who, 11));
                stays.Add(new LiveStay { from = 0f, to = free, post = mat });
                To(Out(mat));
            }
            var morning = v.At(6.5f);
            Until(v.Fire(who, AtTheVillage(morning), "eating"), S(7.2f + 0.25f * U(who, 13)));
            for (int b = 0; b < blocks.Length; b++)
            {
                var (from, to) = blocks[b];
                if (b == 2) Until(v.Fire(who, AtTheVillage(v.At(12.8f)), "eating"), S(13.5f + 0.2f * U(who, 15)));
                VillageRising begins = v.At(from), ends = v.At(to);
                if (begins.PeopleAshore == 0) continue;
                var on = begins.things.Find(t => t.Begun && !t.Whole);
                bool through = on is { kind: RisingKind.Home, share: >= 0.62f } && ends.Thing(on.kind, on.which) is { Whole: false };
                bool hauls = on is { kind: RisingKind.Home } && !through && (who is HomeCast.Kas or HomeCast.Rar);
                if (hauls) Carries(v.plan.huts[on.which], S(to));
                else
                {
                    HomeHut roof = null;
                    var post = on == null || Old(who) || Child(who) || !hands.Contains(who) ? v.Lived(who, b, begins, v.life_.Of(begins)) : null;
                    post ??= v.Work(who, begins, through, out roof);
                    if (roof != null) OnTheRoof(roof, post, S(to));
                    else Until(post, S(to + Apart * (who * 7 % HomeCast.Count) / HomeCast.Count));
                }
            }
            var evening = v.At(SongFrom);
            var lamp = v.LampOf(who, evening);
            var lights = lamp is { } l ? v.Lighting(l.at) : null;
            float lit = lamp is { } m ? S(m.hour) : 0f;
            if (!Old(who))
            {
                var beach = v.Sunset(who);
                float to = S(WaterTo + 0.3f * U(who, 19));
                if (lights != null) to = Mathf.Min(to, lit - Settles - Long(v.Way(Flat(beach.Approach), Flat(lights.Approach))) / Ambles);
                if (to > free + Long(v.Way(here, Flat(beach.Approach))) / Ambles + Settles * 3f) Until(beach, to);
            }
            else if (lights != null) Until(v.Fire(who, AtTheVillage(evening), "drinking"), lit - Settles - Long(v.Way(Flat(v.Fire(who, AtTheVillage(evening), "drinking").Approach), Flat(lights.Approach))) / Ambles);
            if (lights != null) Until(lights, lit + Lights);
            float bed = Mathf.Max(Bed(), Covered(hut));
            Until(v.Fire(who, AtTheVillage(evening), "drinking"), bed);
            if (v.At(22.5f).Housed(hut)) To(home.DoorOut);
            else Lays(end + 60f);
        }

        public void Bears(float from, CampSail sail, float side)
        {
            var on = stays.Find(s => from >= s.from && from < s.to);
            if (on == null) return;
            here = on.Walks ? Flat(on.path[Mathf.Clamp(Array.FindIndex(on.along, a => a >= (from - on.from) * on.Pace), 0, on.path.Length - 1)]) : Flat(on.post.Approach);
            stays.RemoveAll(s => s.from >= from);
            free = from;
            on.to = from;
            if (on.Walks) (on.path, on.along) = (on.path[..Mathf.Max(2, Array.FindIndex(on.along, a => a >= (from - on.from) * on.Pace) + 1)], on.along[..Mathf.Max(2, Array.FindIndex(on.along, a => a >= (from - on.from) * on.Pace) + 1)]);
            To(sail.at + sail.Front * (sail.deep * 0.5f + 0.7f) + new Vector2(sail.Front.y, -sail.Front.x) * (side * 0.7f));
            var shore = EveningDoorIsle.Landing + new Vector2(-2f, side * 0.7f);
            var line = v.Way(here, shore);
            Walk(line, "a sail on the head, going");
            here = line[line.Count - 1];
            float bed = Mathf.Max(Bed(), free + 5f);
            Until(v.Fire(who, AtTheVillage(v.At(v.HourAt(Mathf.Min(free, S(23.9f))))), "drinking"), bed);
            if (v.At(22.5f).Housed(HomeCast.All[who].hut)) To(v.plan.huts[HomeCast.All[who].hut].DoorOut);
            else Lays(S(23.999f) + 60f);
        }

        void Lays(float until)
        {
            var mat = v.Asleep(who);
            To(Out(mat));
            To(Flat(mat.at));
            if (until > free) stays.Add(new LiveStay { from = free, to = until, post = mat });
            free = Mathf.Max(free, until);
        }

        float Covered(int hut)
        {
            var r = v.At(23.99f);
            int k = r.Under(hut);
            return k < 0 || r.Housed(hut) ? float.NegativeInfinity : (float)(r.sails[k].upAt - v.dawn) + UnderIt * (1f + U(who, 23));
        }

        void Arrives(int hut, float landed)
        {
            if (v.Lands(who)) (here, free) = (v.landfall.Ends(who), (float)(v.landfall.Until(who) - v.dawn));
            else (here, free) = (EveningDoorIsle.Landing + new Vector2(-3f, (who % 5 - 2) * 1.2f), landed + who * ComesApart);
            bool night = landed < S(5f), village = AtTheVillage(v.At(23.99f));
            float rest = landed + FirstRest;
            if (!night)
            {
                Until(v.Fire(who, village, "hands in the lap"), Mathf.Min(rest, Mathf.Max(Bed(), Covered(hut))));
                return;
            }
            float bed = Mathf.Max(landed < 0f ? Bed() - S(23.999f) : 0f, Covered(hut)), up = S(5.6f + 0.7f * U(who, 11));
            Until(v.Fire(who, village, "hands in the lap"), Mathf.Min(bed, up));
            if (bed > up - 25f) return;
            Lays(up);
            To(Out(v.Asleep(who)));
        }

        float Bed() => S(Child(who) ? 21f + 0.3f * U(who, 21) : Old(who) ? 21.3f + 0.3f * U(who, 21) : 21.8f + 0.6f * U(who, 21));

        Vector2 Out(LivePost mat) => Flat(mat.at) + mat.heading * (NewCamp.SailDeep * 0.5f + 0.6f);

        Vector2 Flat(Vector3 p) => new(p.x - v.centre.x, p.z - v.centre.y);

        void To(Vector2 next)
        {
            if ((next - here).magnitude < 0.4f) return;
            Walk(v.Way(here, next), "walking");
            here = next;
        }

        void Walk(IReadOnlyList<Vector2> line, string going)
        {
            var path = new List<Vector3> { v.Put(line[0], v.plan.Ground(line[0]) + Lifted) };
            for (int i = 1; i < line.Count; i++)
            {
                int parts = Mathf.Max(1, Mathf.CeilToInt((line[i] - line[i - 1]).magnitude / 0.8f));
                for (int k = 1; k <= parts; k++)
                {
                    var p = Vector2.Lerp(line[i - 1], line[i], (float)k / parts);
                    path.Add(v.Put(p, v.plan.Ground(p) + Lifted));
                }
            }
            Along(path, going, Ambles);
        }

        void Along(List<Vector3> path, string going, float pace, bool climbs = false)
        {
            var along = new float[path.Count];
            for (int i = 1; i < along.Length; i++) along[i] = along[i - 1] + (path[i] - path[i - 1]).magnitude;
            if (along[along.Length - 1] < 0.05f) return;
            float to = free + Mathf.Max(0.5f, along[along.Length - 1] / pace);
            stays.Add(new LiveStay { from = free, to = to, path = path.ToArray(), along = along, going = going, climbs = climbs });
            free = to;
        }

        void Until(LivePost post, float to)
        {
            if (to <= free + Settles * 3f) return;
            var foot = Flat(post.Rings ? post.ringAt + new Vector3(post.heading.x, 0f, post.heading.y) * post.ringRadius : post.Approach);
            To(foot);
            if (to <= free + Settles * 3f) return;
            stays.Add(new LiveStay { from = free, to = to, post = post });
            free = to;
            here = foot;
        }

        void OnTheRoof(HomeHut h, LivePost post, float to)
        {
            var (foot, head) = RisingHome.LadderOf(h, p => v.plan.Ground(h.World(p)) - h.floor);
            Vector3 W(Vector3 p)
            {
                var at = h.World(new Vector2(p.x, p.z));
                return v.Put(at, h.floor + p.y);
            }
            Vector3 low = W(foot), high = W(head), sits = post.Approach;
            To(Flat(low));
            if (to <= free + 20f) return;
            var climb = new List<Vector3> { low, Vector3.Lerp(low, high, 0.5f), high, Vector3.Lerp(high, sits, 0.5f), sits };
            Along(climb, "walking", Climbs, true);
            stays.Add(new LiveStay { from = free, to = to - 12f, post = post });
            free = to - 12f;
            climb.Reverse();
            Along(climb, "walking", Climbs, true);
            here = Flat(low);
        }

        void Carries(HomeHut h, float to)
        {
            var camp = v.laid.camp;
            Vector2 stack = camp.timber + (camp.timber - camp.fire).normalized * 1.6f, lays = h.World(new Vector2(h.wide * 0.5f + RisingHome.SticksOut + 2.6f, -h.deep * 0.3f + (who == HomeCast.Kas ? 0.7f : -0.7f)));
            To(stack);
            while (free < to)
            {
                float began = free;
                var line = v.Way(here, here == stack ? lays : stack);
                Walk(line, here == stack ? "carrying a log" : "walking");
                here = here == stack ? lays : stack;
                if (free - began < 1f) return;
            }
        }
    }
}
