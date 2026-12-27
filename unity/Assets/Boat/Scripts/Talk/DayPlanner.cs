using System.Collections.Generic;
using UnityEngine;

// How a person's day is made (K31): the day is laid in slots of a quarter hour, from the bottom up, in this order: at home; asleep from the city's bedtime to its waking (and through the noon rest where its people sleep then); at work in the city's hours (the old in the morning only; between two spans at home, or resting at work when home is far, even through the city's noon rest; children out playing on the nearest play green or open plot (K33) when it is a short walk and the day is not being made thriftily, else by the house); the household's shopper at the market on its days, a child sent to the well on its days, the old sitting at the market; out at dusk (the inn, or the great building where the city sits there, when it is near enough to sit a while; else by the fire in the street; the inn's company stays until PeopleSettings.innUntilHour, 23:00, when the city's dusk ends sooner, or as late as leaves them their least sleep and the walk home before the city wakes, K39); the inn's own people at work in it from the day's work to the evening's end, or as late as leaves them their least sleep and the walks home and back before the next day's work (C69, the owner: the inn "open all night"); the city's own customs; what their needs ask of them; the night watch for those who keep it; then the weather (rain empties the market and calls the children in, a storm's first sign sends the fishers home, a storm keeps everyone in; where a village works and gathers out of doors, CityDay.outOfDoors, rain empties its fire's round and a storm sends its workers home, #1556); and for the giant's back its still hour, when no one walks; the day ends where it began, so the last quarter hour is spent where midnight finds them. A span that crosses midnight (C111: a nocturnal city's work from 19 to 3, its market at midnight, its sleep by day) is laid on both sides of it, but a day's own errand there (the market, the well, looking for what the trade lacks) is kept off midnight on the side holding more of it, so every day begins where the last ended; and a city that sleeps by day keeps its inn's company no later than its bedtime (nor than leaves them their least sleep before it wakes). The stays are then joined by walks along the streets: a walk to a place set for an hour leaves early to be there on it (from sleep they rise and go, but one who works away from home rises as early as their walk to work, or to the market or the well on their way, needs, K39, with PeopleSettings.leastSleepHours of sleep kept after the night before, and leaves out what the city would have them do before work in that time, the cone's climb to the fire; one who cannot so rise, their sleep too short, goes to bed early enough the night before, missing the evening out), a walk the weather or a sign started leaves at once (in the hour the sign shows; after that it is planned for) and is always walked, a stay too short to reach, or from which they could not be home by bedtime, is not gone to, and no one walks through the giant's hour. A day that walks more than PeopleSettings.mostWalkHours is made again more thriftily, a step at a time until it fits: first no walk home at noon (they rest at work), then no outing farther than the fire in their street (no inn, no sitting at the market for the old, no call at a debtor's door), then no errands (the shopping, the well, the city's customs, looking for what their trade lacks), and last the work done at their own door (the net mended, the loom set up at home). The night watch is kept by the share of its job who live nearest the post (Folk.Watches); one too far to walk home and back within the day, or whose day walks too far even with the work done at their door, sleeps by day at the post.
public static class DayPlanner
{
    public const int Salt = 5101;
    public const int NoNoonHome = 1, NoOutings = 2, NoErrands = 3, DoorWork = 4;
    public const int ApartSalt = 600, LingerSalt = 700;

    public static bool Plays(Folk f, Person p) => p.age == AgeBand.Child && Seeded.Unit(f.town.seed, f.town.place, p.index, Salt + 11) < f.settings.childPlayShare;

    public static bool OutAtTheInn(Folk f, Person p) => Seeded.Unit(f.town.seed, f.town.place, p.index, Salt + 17) < f.settings.innOutShare;

    public static float MostWalkHours(Folk f, Person p)
    {
        if (!WalksFar(f, p)) return f.settings.mostWalkHours;
        float far = f.settings.mostWalkHours * f.settings.farWalkShare;
        return InACrew(p) ? Mathf.Max(far, 2f * WalkHours(f, p.home.at, p.work.at) + f.settings.crewWalkSpareHours) : far;
    }

    static bool InACrew(Person p) => p.home != null && p.work != null && !p.atDoor && p.age != AgeBand.Child && Townsfolk.BigWorks(p.work);

    public static bool WalksFar(Folk f, Person p)
    {
        if (p.home == null) return false;
        if (p.age == AgeBand.Child) return f.town.ground != null && f.PlayPlace(p) is TalkBox b && f.town.ground.greens.Contains(b);
        if (p.work != null && !p.atDoor && Townsfolk.BigWorks(p.work)) return true;
        return InnOfAnEvening(f, p) != null || GreatOfAnEvening(f, p) != null;
    }

    public static TalkSpot GreatOfAnEvening(Folk f, Person p)
    {
        var ps = f.settings;
        if (EveningOf(f, p) != "great" || p.age == AgeBand.Child || p.home == null || Seeded.Unit(f.town.seed, f.town.place, p.index, Salt + 16) >= f.customs.duskShare) return null;
        var great = Townsfolk.WhereOf(f.town, new[] { "great" }, p.home.at);
        return great != null && (great.at - p.home.at).magnitude <= ps.greatWalkMostHours * ps.MetresAnHour && WalkHours(f, p.home.at, great.at) <= ps.greatWalkMostHours ? great : null;
    }

    public static float InnUntil(Folk f)
    {
        var c = f.customs;
        var ps = f.settings;
        if (!c.SleepsByDay) return Mathf.Max(c.duskTo, Mathf.Min(ps.innUntilHour, c.wake + 24f - ps.leastSleepHours - ps.innLateHours));
        float After(float h) => c.duskFrom + Mathf.Repeat(h - c.duskFrom, 24f);
        return Mathf.Max(After(c.duskTo), Mathf.Min(After(ps.innUntilHour), Mathf.Min(After(c.sleep), After(c.wake - ps.leastSleepHours - ps.innLateHours))));
    }

    public static bool Regular(Folk f, Person p)
    {
        if (f.customs.duskWhere == "inn" || p.age == AgeBand.Child || p.home == null || f.town.Spot(TalkSpotKind.Inn) is not TalkSpot inn) return false;
        if (p.lodger) return true;
        var ps = f.settings;
        if (p.household < 0 || Seeded.Unit(f.town.seed, f.town.place, p.household, Salt + 18) >= ps.innRegularShare) return false;
        if ((inn.at - p.home.at).magnitude > ps.innWalkMostHours * ps.MetresAnHour || WalkHours(f, p.home.at, inn.at) > ps.innWalkMostHours) return false;
        var great = Townsfolk.WhereOf(f.town, new[] { f.customs.duskWhere }, p.home.at);
        return great == null || (great.at - p.home.at).magnitude > ps.greatWalkMostHours * ps.MetresAnHour || WalkHours(f, p.home.at, great.at) > ps.greatWalkMostHours;
    }

    public static string EveningOf(Folk f, Person p) => Regular(f, p) ? "inn" : f.customs.duskWhere;

    static Vector2 Joins(Stay s) => s.spot != null ? s.spot.at : s.at;

    public static TalkSpot InnOfAnEvening(Folk f, Person p)
    {
        var c = f.customs;
        var ps = f.settings;
        if (EveningOf(f, p) != "inn" || p.age == AgeBand.Child || p.home == null || !p.lodger && Seeded.Unit(f.town.seed, f.town.place, p.index, Salt + 16) >= c.duskShare) return null;
        var inn = Townsfolk.WhereOf(f.town, new[] { "inn" }, p.home.at);
        return inn != null && (inn.at - p.home.at).magnitude <= ps.innWalkMostHours * ps.MetresAnHour && WalkHours(f, p.home.at, inn.at) <= ps.innWalkMostHours ? inn : null;
    }

    struct Want
    {
        public Doing doing;
        public string why, place, good, name;
        public bool reacts, outside;

        public bool Same(Want o) => doing == o.doing && why == o.why && place == o.place && good == o.good && name == o.name && reacts == o.reacts && outside == o.outside;
    }

    sealed class Stay
    {
        public float from, to;
        public Want want;
        public Vector2 at;
        public TalkSpot spot;
    }

    public static PersonDay Make(Folk f, Person p, int day, DaySky sky, Settlement stock)
    {
        PersonDay least = null;
        for (int thrift = 0; thrift <= f.settings.mostThrift; thrift++)
        {
            var d = Make(f, p, day, sky, stock, thrift);
            if (d.WalkHours <= MostWalkHours(f, p)) return WalkedTime.Walked(d);
            if (least == null || d.WalkHours < least.WalkHours - 1e-4f) least = d;
        }
        return WalkedTime.Walked(least);
    }

    static PersonDay Make(Folk f, Person p, int day, DaySky sky, Settlement stock, int thrift)
    {
        var ps = f.settings;
        var c = f.customs;
        int n = ps.Slots;
        float sh = ps.slotHours;
        var w = new Want[n];
        var result = new PersonDay { who = p, day = day, thrift = thrift };
        var needs = Needs.Of(f, p, sky, stock);
        result.needs.AddRange(needs);
        int house = System.Math.Max(0, p.household);
        float U(int k) => Seeded.Unit(f.town.seed, f.town.place, p.index, Salt + day * 131 + k);
        float Fixed(int k) => Seeded.Unit(f.town.seed, f.town.place, p.index, Salt + k);
        void Paint(float from, float to, Doing doing, string why, string place, bool reacts = false, string good = null, string name = null)
        {
            int a = Mathf.Clamp(Mathf.RoundToInt(from / sh), 0, n), b = Mathf.Clamp(Mathf.RoundToInt(to / sh), 0, n);
            for (int i = a; i < b; i++) w[i] = new Want { doing = doing, why = why, place = place, reacts = reacts, good = good, name = name };
        }
        void PaintAround(float from, float to, Doing doing, string why, string place, bool reacts = false, string good = null, string name = null)
        {
            if (from >= 24f)
            {
                from -= 24f;
                to -= 24f;
            }
            if (to <= 24f)
            {
                Paint(from, to, doing, why, place, reacts, good, name);
                return;
            }
            Paint(from, 24f, doing, why, place, reacts, good, name);
            Paint(0f, to - 24f, doing, why, place, reacts, good, name);
        }
        void PaintApart(float from, float to, Doing doing, string why, string place, string good = null)
        {
            if (from >= 24f)
            {
                from -= 24f;
                to -= 24f;
            }
            if (to > 24f)
            {
                if (24f - from >= to - 24f) to = 24f;
                else
                {
                    from = 0f;
                    to -= 24f;
                }
            }
            Paint(Mathf.Max(from, sh), Mathf.Min(to, 24f - sh), doing, why, place, good: good);
        }
        bool Is(int i, Doing d) => w[i].doing == d;
        float HourOf(int i) => i * sh;

        Paint(0f, 24f, Doing.Home, "home", "home");
        if (c.sleep >= 24f) Paint(c.sleep - 24f, c.wake, Doing.Asleep, "asleep", "home");
        else if (c.SleepsByDay) Paint(c.sleep, c.wake, Doing.Asleep, "asleep", "home");
        else
        {
            Paint(0f, c.wake, Doing.Asleep, "asleep", "home");
            Paint(c.sleep, 24f, Doing.Asleep, "asleep", "home");
        }
        if (c.rest != null) PaintAround(c.rest.from, c.rest.End, c.restSleeps ? Doing.Asleep : Doing.Rest, "rest", "home");
        var calls = f.CallsOf(p);
        bool kept = false, sent = false, bidden = false;
        foreach (var call in calls)
        {
            kept |= call.keeps && call.from < c.duskFrom;
            sent |= call.doing is Doing.Market or Doing.Work;
            bidden |= call.to > c.duskFrom;
        }
        bool works = p.work != null && p.age != AgeBand.Child && !kept;
        bool atDoor = thrift >= DoorWork || p.atDoor;
        string workAt = atDoor ? "home" : "work";
        if (works)
        {
            bool far = !atDoor && (thrift >= NoNoonHome || p.home != null && (p.work.at - p.home.at).magnitude > ps.noonWalkMostHours * ps.MetresAnHour);
            for (int k = 0; k < c.work.Length; k++)
            {
                var span = c.work[k];
                float end = span.End, oldTo = span.Crosses && c.oldWorkTo < span.from ? c.oldWorkTo + 24f : c.oldWorkTo;
                float to = p.age == AgeBand.Old ? Mathf.Min(end, oldTo) : end;
                if (to > span.from) PaintAround(span.from, to, Doing.Work, "work:" + p.trade, workAt);
                if (far && k + 1 < c.work.Length && to >= end)
                {
                    float next = c.work[k + 1].from;
                    PaintAround(end, next < end ? next + 24f : next, Doing.Rest, "rest", "work");
                }
            }
        }
        if (p.age == AgeBand.Child)
        {
            foreach (var span in c.work)
                if (Plays(f, p)) PaintAround(span.from + 1f, span.End, Doing.Play, "play", thrift < NoOutings ? "play" : "outside");
            if (c.fetchesWater && thrift < NoErrands && (day + house) % System.Math.Max(1, ps.wellEveryDays) == 0 && c.work.Length > 0)
            {
                var span = c.work[0];
                float at = span.from + U(12) * Mathf.Max(0f, span.End - span.from - ps.errandHours);
                PaintApart(at, at + ps.errandHours, Doing.Errand, "errand", "well");
            }
        }
        var baseLayer = (Want[])w.Clone();
        bool shopper = IsShopper(f, p);
        float still = c.still ? c.StillFrom(f.town.seed, sh) : float.NaN;
        var hungry = needs.Find(x => x.kind == NeedKind.Hungry);
        if (c.market.Length > 0 && !sent && (shopper && thrift < NoErrands && (day + house) % System.Math.Max(1, ps.shopEveryDays) == 0 || p.age == AgeBand.Old && thrift < NoOutings && Fixed(13) < ps.oldMarketShare))
        {
            var span = c.market[System.Math.Min(c.market.Length - 1, (int)(U(14) * c.market.Length))];
            float hours = shopper ? ps.marketHours : ps.oldMarketHours;
            float at = span.from + U(15) * Mathf.Max(0f, span.End - span.from - hours);
            PaintApart(at, Mathf.Min(span.End, at + hours), Doing.Market, hungry != null ? "hungry" : "market", "market", good: hungry?.good);
        }
        if (works && thrift < NoErrands)
            foreach (var need in needs)
                if (need.kind == NeedKind.Short && c.market.Length > 0 && f.town.Spot(TalkSpotKind.Market) is TalkSpot market && WalkHours(f, p.work.at, market.at) <= ps.duskWalkMostHours)
                {
                    float at = c.market[0].from;
                    PaintApart(at, at + ps.shortSeekHours, Doing.Market, "short", "market", good: need.good);
                    break;
                }
        for (int k = 0; k < calls.Count; k++) Paint(calls[k].from, calls[k].to, calls[k].doing, calls[k].keeps ? "work:" + p.trade : calls[k].why, Called + k);
        bool worried = needs.Exists(x => x.kind == NeedKind.Worried);
        string evening = EveningOf(f, p);
        if (p.age != AgeBand.Child && (p.lodger || Fixed(16) < c.duskShare) && hungry == null && !worried && !bidden)
        {
            var place = Townsfolk.WhereOf(f.town, new[] { evening }, p.home != null ? p.home.at : Vector2.zero);
            float duskWalk = evening == "inn" ? ps.innWalkMostHours : evening == "great" ? ps.greatWalkMostHours : ps.duskWalkMostHours;
            bool near = thrift < NoOutings && place != null && p.home != null && (place.at - p.home.at).magnitude <= duskWalk * ps.MetresAnHour && WalkHours(f, p.home.at, place.at) <= duskWalk;
            bool fromWork = !near && evening == "inn" && thrift < NoOutings && works && !atDoor && place != null && p.home != null && c.work.Length > 0 && p.work != null
                && WalkHours(f, p.work.at, place.at) <= ps.innWorkWalkMostHours && WalkHours(f, place.at, p.home.at) <= ps.innHomeMostHours;
            if (near || fromWork)
            {
                float from = fromWork ? Mathf.Min(c.duskFrom, c.work[c.work.Length - 1].to) : c.duskFrom;
                float until = evening == "inn" ? InnUntil(f) : c.duskTo;
                if (until < from) until += 24f;
                PaintAround(from, until, evening == "great" ? Doing.Great : Doing.Gather, "gather", evening);
                if (evening == "inn" && OutAtTheInn(f, p))
                    for (int i = Mathf.RoundToInt(from / sh); i < Mathf.RoundToInt(until / sh) && i < 2 * n; i++) w[i % n].outside = true;
            }
            else PaintAround(c.duskFrom, c.duskTo < c.duskFrom ? c.duskTo + 24f : c.duskTo, Doing.Gather, "fire", "outside");
        }
        if (works && !atDoor && p.work.kind == TalkSpotKind.Inn && c.work.Length > 0)
        {
            float walk = p.home != null ? WorkHomeHours(f, p) + ps.apartHours : 0f;
            float latest = Mathf.Floor((c.work[0].from + 24f - ps.leastSleepHours - 2f * walk) / sh - 1f) * sh;
            float end = Mathf.Min(c.duskTo, latest);
            if (end > c.work[c.work.Length - 1].to) Paint(c.work[c.work.Length - 1].to, end, Doing.Work, "work:" + p.trade, workAt);
        }
        for (int k = 0; k < c.customs.Length; k++)
        {
            var cu = c.customs[k];
            if (thrift < NoErrands && cu.For(p) && Fixed(20 + k) < cu.share) PaintAround(cu.from, cu.to < cu.from ? cu.to + 24f : cu.to, cu.doing, cu.why, cu.where);
        }
        if (works && !atDoor && p.home != null) RiseForWork(f, p, c, w, System.Array.Exists(w, x => x.doing == Doing.Gather && x.place == "inn") ? ps.innLateHours : ps.lateBedHours);
        var owed = needs.Find(x => x.kind == NeedKind.Owed);
        if (thrift < NoOutings && owed != null && owed.debtor.home != null && p.home != null && WalkHours(f, p.home.at, owed.debtor.home.at) <= ps.duskWalkMostHours) Paint(c.duskFrom, c.duskFrom + ps.visitHours, Doing.Visit, "visit", "debtor", name: owed.debtor.name);
        if (worried && p.age == AgeBand.Child)
            for (int i = 0; i < n; i++)
                if (Is(i, Doing.Play)) w[i] = new Want { doing = Doing.Home, why = "worried", place = "home" };
        for (int k = 0; k < c.watches.Length; k++)
        {
            var wa = c.watches[k];
            if (!f.Watches(p, k)) continue;
            var post = Townsfolk.WhereOf(f.town, wa.where.Split('|'), p.home != null ? p.home.at : Vector2.zero);
            bool lodges = post != null && p.home != null && (WalkHours(f, p.home.at, post.at) * 2f > ps.mostWalkHours || thrift >= DoorWork);
            if (lodges) Paint(0f, 24f, Doing.Rest, "rest", wa.where);
            else Paint(0f, 24f, Doing.Home, "home", "home");
            Paint(wa.sleepFrom, wa.sleepTo, Doing.Asleep, "asleep", lodges ? wa.where : "home");
            if (wa.from > wa.to)
            {
                Paint(wa.from, 24f, Doing.Watch, wa.why, wa.where);
                Paint(0f, wa.to, Doing.Watch, wa.why, wa.where);
            }
            else Paint(wa.from, wa.to, Doing.Watch, wa.why, wa.where);
            baseLayer = (Want[])w.Clone();
            break;
        }
        float danger = sky.FirstDanger();
        for (int i = 0; i < n; i++)
        {
            float h = HourOf(i);
            var sign = sky.At(h);
            bool began = h < 1f || sky.At(h - 1f) != sign;
            bool outdoors = Is(i, Doing.Market) || Is(i, Doing.Play) || Is(i, Doing.Errand) || Is(i, Doing.Gather) && w[i].place == "outside" || c.outOfDoors && Is(i, Doing.Great);
            bool restsOut = c.outOfDoors && Is(i, Doing.Rest) && w[i].place != "home", worksOut = c.outOfDoors && Is(i, Doing.Work);
            if (w[i].outside && (sign == TalkSign.Rain || sign == TalkSign.Storm)) w[i].outside = false;
            if (sign == TalkSign.Rain && outdoors) w[i] = new Want { doing = Doing.Shelter, why = "shelter", place = "home", reacts = began };
            else if (sign == TalkSign.Storm && (outdoors || worksOut || restsOut || Is(i, Doing.Visit))) w[i] = new Want { doing = Doing.Shelter, why = "storm", place = "home", reacts = began };
            else if (p.job == Job.Fisher && h >= danger && (Is(i, Doing.Work) || Is(i, Doing.Market) || restsOut) && p.work != null && p.work.zone == TalkZone.Waterfront) w[i] = new Want { doing = Doing.Shelter, why = "storm", place = "home", reacts = h < danger + 1f };
        }
        if (!float.IsNaN(still))
            for (int i = 0; i < n; i++)
            {
                float h = HourOf(i);
                if (Is(i, Doing.Market) && h >= still - c.packHours && h < still + c.stillHours + c.packHours) w[i] = baseLayer[i];
            }
        if (w[n - 1].place != w[0].place) w[n - 1] = w[0];
        var stays = new List<Stay>();
        for (int i = 0; i < n; i++)
        {
            if (stays.Count > 0 && stays[stays.Count - 1].want.Same(w[i]))
            {
                stays[stays.Count - 1].to = HourOf(i + 1);
                continue;
            }
            var (at, spot) = Resolve(f, p, w[i]);
            stays.Add(new Stay { from = HourOf(i), to = HourOf(i + 1), want = w[i], at = at, spot = spot });
        }
        Schedule(f, p, stays, still, c, sky, result);
        Linger(f, p, day, c, sky, result);
        return result;
    }

    static void RiseForWork(Folk f, Person p, CityDay c, Want[] w, float late)
    {
        var ps = f.settings;
        float sh = ps.slotHours;
        int n = w.Length;
        var homeAt = Resolve(f, p, new Want { doing = Doing.Home, place = "home" }).Item1;
        for (int start = n - 1; start >= 1; start--)
        {
            bool set = w[start].doing == Doing.Work || w[start].doing == Doing.Market || w[start].doing == Doing.Errand;
            if (!set || w[start - 1].doing != Doing.Asleep && w[start - 1].doing != Doing.Home) continue;
            var (at, spot) = Resolve(f, p, w[start]);
            var along = TownRoutes.Along(f.routes.Walk(homeAt, at, false, homeAt, spot != null ? spot.at : at));
            float leave = start * sh - along[along.Length - 1] / ps.MetresAnHour - ps.apartHours;
            int from = Mathf.FloorToInt(leave / sh);
            if (start * sh < 12f)
            {
                float nap = 0f;
                for (int i = Mathf.RoundToInt(12f / sh); i < Mathf.Min(n, Mathf.RoundToInt(c.sleep / sh)); i++)
                    if (w[i].doing == Doing.Asleep) nap += sh;
                float need = Mathf.Max(0f, ps.leastSleepHours - nap);
                if (leave < BedOf(w, sh) + late + need - 24f) EarlyToBed(w, Mathf.FloorToInt((leave + 24f - need - late) / sh));
                float home = BedOf(w, sh) + late;
                from = Mathf.Max(from, Mathf.CeilToInt(Mathf.Max(0f, home + need - 24f) / sh - 1e-4f));
            }
            for (int i = Mathf.Clamp(from, 0, n); i < start; i++)
                if (w[i].doing != Doing.Home) w[i] = new Want { doing = Doing.Home, why = "home", place = "home" };
        }
    }

    static float WorkHomeHours(Folk f, Person p)
    {
        var homeAt = Resolve(f, p, new Want { doing = Doing.Home, place = "home" }).Item1;
        var (at, spot) = Resolve(f, p, new Want { doing = Doing.Work, place = "work" });
        var along = TownRoutes.Along(f.routes.Walk(at, homeAt, false, spot != null ? spot.at : at, homeAt));
        return along[along.Length - 1] / f.settings.MetresAnHour;
    }

    static float BedOf(Want[] w, float sh)
    {
        int n = w.Length, bed = n;
        while (bed > 0 && w[bed - 1].doing == Doing.Asleep) bed--;
        if (bed < n) return bed * sh;
        int first = 0;
        while (first < n && w[first].doing != Doing.Asleep) first++;
        return 24f + first * sh;
    }

    static void EarlyToBed(Want[] w, int from)
    {
        int n = w.Length;
        var asleep = new Want { doing = Doing.Asleep, why = "asleep", place = "home" };
        if (from >= n)
        {
            for (int i = from - n; i < n && w[i].doing == Doing.Home; i++) w[i] = asleep;
            return;
        }
        int last = n;
        while (last > 0 && w[last - 1].doing != Doing.Work && w[last - 1].doing != Doing.Watch) last--;
        for (int i = Mathf.Max(from, last); i < n; i++)
            if (w[i].doing != Doing.Asleep) w[i] = asleep;
        for (int i = 0; i < n && w[i].doing == Doing.Home; i++) w[i] = asleep;
    }

    public static float WalkHours(Folk f, Vector2 from, Vector2 to)
    {
        var path = f.routes.Walk(from, to, true);
        var along = TownRoutes.Along(path);
        return along[along.Length - 1] / f.settings.MetresAnHour;
    }

    static float Hours(Folk f, Vector2 from, Vector2 to) => (to - from).sqrMagnitude < 1e-6f ? 0f : WalkHours(f, from, to);

    public static bool MarketInTheDay(Folk f, Person p, int day) => IsShopper(f, p) && (day + System.Math.Max(0, p.household)) % System.Math.Max(1, f.settings.shopEveryDays) == 0 || f.Day(p, day).needs.Exists(n => n.kind == NeedKind.Short);

    public static bool IsShopper(Folk f, Person p)
    {
        var home = f.HouseholdOf(p);
        Person pick = home.Find(q => q.age == AgeBand.Grown && !q.keeper) ?? home.Find(q => q.age == AgeBand.Grown) ?? home.Find(q => q.age == AgeBand.Old) ?? (home.Count > 0 ? home[0] : p);
        return pick == p;
    }

    static int Hash(string s)
    {
        int h = 17;
        foreach (char ch in s ?? "") h = unchecked(h * 31 + ch);
        return h & 0x7fffffff;
    }

    static Vector2 Offset(Folk f, Person p, string place, float radius)
    {
        int k = Hash(place) % 100000;
        float a = Seeded.Unit(f.town.seed, f.town.place, p.index, Salt + 1000 + k) * Mathf.PI * 2f;
        float r = Mathf.Sqrt(Seeded.Unit(f.town.seed, f.town.place, p.index, Salt + 2000 + k)) * radius;
        return new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
    }

    public const string Called = "called";

    static (Vector2, TalkSpot) Resolve(Folk f, Person p, Want want)
    {
        if (want.place != null && want.place.StartsWith(Called, System.StringComparison.Ordinal) && f.CallsOf(p)[want.place[Called.Length] - '0'] is { } call) return (call.stand, call.spot);
        var ps = f.settings;
        var home = p.home != null ? p.home.at : p.work != null ? p.work.at : Vector2.zero;
        switch (want.place)
        {
            case "home":
                return (home + Offset(f, p, "home", ps.homeSpreadMetres), null);
            case "work":
                return p.work != null ? (p.work.at + Offset(f, p, "work", ps.spotSpreadMetres), p.work) : (home, null);
            case "outside":
                if (f.routes.graph.nodes.Count == 0) return (home, null);
                var toward = f.routes.graph.nodes[f.routes.NodeOf(home)] - home;
                if (toward.magnitude > ps.outsideMetres) toward = toward.normalized * ps.outsideMetres;
                return (home + toward + Offset(f, p, "outside", ps.outsideSpreadMetres), null);
            case "play":
                var green = f.PlayPlace(p);
                if (green == null) goto case "outside";
                float gu = Seeded.Unit(f.town.seed, f.town.place, p.index, Salt + 3001), gv = Seeded.Unit(f.town.seed, f.town.place, p.index, Salt + 3002);
                return (green.Within(gu, gv, ps.playMarginMetres), null);
            case "debtor":
                var d = p.owedBy;
                return d?.home != null ? (d.home.at + Offset(f, p, "debtor", ps.homeSpreadMetres), null) : (home, null);
        }
        var spot = Townsfolk.WhereOf(f.town, want.place.Split('|'), home);
        return spot != null ? (spot.at + Offset(f, p, want.place, ps.spotSpreadMetres), spot) : (home, null);
    }

    static DayPart PartOf(Stay s, float from, float to, Doing doing = Doing.Home, bool keep = true) => new DayPart
    {
        from = from,
        to = to,
        doing = keep ? s.want.doing : doing,
        why = keep ? s.want.why : "hold",
        good = s.want.good,
        name = s.want.name,
        at = s.at,
        end = s.at,
        spot = s.spot,
        reacts = s.want.reacts,
        outside = keep && s.want.outside,
    };

    static void Close(PersonDay day, Stay s, float from, float to, float still, CityDay c)
    {
        if (to <= from + 1e-4f) return;
        if (!float.IsNaN(still))
        {
            float a = still, b = still + c.stillHours;
            if (to > a && from < b)
            {
                if (from < a) day.parts.Add(PartOf(s, from, a));
                day.parts.Add(PartOf(s, Mathf.Max(from, a), Mathf.Min(to, b), Doing.Hold, false));
                if (to > b) day.parts.Add(PartOf(s, b, to));
                return;
            }
        }
        day.parts.Add(PartOf(s, from, to));
    }

    static bool Wet(DaySky sky, float from, float to)
    {
        for (int h = Mathf.FloorToInt(from); h <= Mathf.FloorToInt(Mathf.Min(to, 23.99f)); h++)
        {
            var s = sky.At(h);
            if (s == TalkSign.Rain || DaySky.Danger(s)) return true;
        }
        return false;
    }

    public static float Apart(Folk f, Person p, int day, int walk, int work)
    {
        float u;
        if (work > 0 && p.work != null)
        {
            var (rank, of) = f.WorkRank(p, day);
            u = (rank + Seeded.Unit(f.town.seed, f.town.place, day, Salt + ApartSalt + work)) / of;
        }
        else u = Seeded.Unit(f.town.seed, f.town.place, p.index, Salt + ApartSalt + day * 131 + walk);
        return (u * 2f - 1f) * f.settings.apartHours;
    }

    static void Schedule(Folk f, Person p, List<Stay> stays, float still, CityDay c, DaySky sky, PersonDay day)
    {
        var ps = f.settings;
        float speed = ps.MetresAnHour;
        var cur = stays[0];
        var night = stays[stays.Count - 1];
        float curFrom = 0f;
        for (int i = 1; i < stays.Count; i++)
        {
            var next = stays[i];
            bool last = i == stays.Count - 1;
            if ((next.at - cur.at).sqrMagnitude < 1e-6f)
            {
                float from = Mathf.Max(curFrom, next.from);
                Close(day, cur, curFrom, from, still, c);
                cur = next;
                curFrom = from;
                continue;
            }
            if (next.to <= curFrom && !last && !next.want.reacts) continue;
            bool toHome = next.want.place == "home" || next.want.place == "debtor";
            var path = f.routes.Walk(cur.at, next.at, toHome, Joins(cur), Joins(next));
            var along = TownRoutes.Along(path);
            float hours = along[along.Length - 1] / speed;
            float apart = Apart(f, p, day.day, i, cur.want.doing == Doing.Work ? 1 : next.want.doing == Doing.Work ? 2 : 0);
            if (Wet(sky, next.from - hours - ps.apartHours, next.from + ps.apartHours + hours)) apart = 0f;
            float depart = next.want.reacts ? Mathf.Max(curFrom, next.from) : cur.want.doing == Doing.Asleep ? Mathf.Max(curFrom, next.from + Mathf.Abs(apart)) : Mathf.Max(curFrom, next.from - hours + apart);
            float atTheEnd = Mathf.Max(curFrom, Mathf.Min(cur.to, next.from) + apart);
            bool fromTheInn = cur.want.doing == Doing.Gather && cur.want.place == "inn";
            if (!next.want.reacts && (cur.want.doing == Doing.Work || fromTheInn) && toHome && (last || atTheEnd + hours <= next.to - ps.leastStayHours)) depart = atTheEnd;
            if (fromTheInn && night.want.doing == Doing.Asleep && depart + hours > night.from + ps.innLateHours) depart = Mathf.Max(curFrom, night.from + ps.innLateHours - hours);
            if (!next.want.reacts && depart <= curFrom + 1e-4f) depart = curFrom + Mathf.Abs(apart);
            if (!float.IsNaN(still) && depart < still + c.stillHours && depart + hours > still) depart = Mathf.Max(depart, still + c.stillHours);
            if (depart + hours > 24f) depart = Mathf.Max(curFrom, 24f - hours);
            float arrive = Mathf.Min(24f, depart + hours);
            if (!last && !next.want.reacts && arrive > next.to - ps.leastStayHours) continue;
            bool toTheInn = next.want.doing == Doing.Gather && next.want.place == "inn";
            float leave = toTheInn ? arrive + ps.leastStayHours : arrive;
            if (!last && !next.want.reacts && night.want.doing == Doing.Asleep && night.from >= next.to && leave + Hours(f, next.at, night.at) > night.from + (toTheInn ? ps.innLateHours : ps.lateBedHours)) continue;
            Close(day, cur, curFrom, depart, still, c);
            day.parts.Add(new DayPart
            {
                from = depart,
                to = arrive,
                doing = Doing.Walk,
                toward = next.want.doing,
                why = next.want.why,
                good = next.want.good,
                name = next.want.name,
                at = cur.at,
                end = next.at,
                spot = next.spot,
                path = path,
                along = along,
                reacts = next.want.reacts,
            });
            cur = next;
            curFrom = arrive;
        }
        Close(day, cur, curFrom, 24f, still, c);
        Mend(day);
    }

    static bool Evening(DayPart p) => p.doing == Doing.Work || p.doing == Doing.Gather || p.doing == Doing.Great || p.doing == Doing.Rest && p.spot != null || p.doing == Doing.Market || p.doing == Doing.Play || p.doing == Doing.Watch || p.doing == Doing.Errand;

    static bool AtHome(Folk f, Person p, DayPart part) => part.spot == null && (part.at - p.home.at).magnitude <= f.settings.homeSpreadMetres + 0.01f;

    public const float Golden = 0.618034f;

    public static float Spread(Folk f, Person p, int day, int k)
    {
        float u = Seeded.Unit(f.town.seed, f.town.place, day, Salt + LingerSalt + k) + p.index * Golden;
        return u - Mathf.Floor(u);
    }

    static float Room(PeopleSettings ps, DayPart home, float most) => Mathf.Min(most, home.Hours - ps.leastStayHours);

    static DayPart Lingering(Vector2 at, TalkSpot spot, float from, float to) => new DayPart
    {
        from = from,
        to = to,
        doing = Doing.Linger,
        why = "rest",
        at = at,
        end = at,
        spot = spot,
    };

    static DayPart WalkPart(Folk f, DayPart like, Vector2 from, Vector2 to, float start, bool toHome)
    {
        var path = f.routes.Walk(from, to, toHome);
        var along = TownRoutes.Along(path);
        return new DayPart
        {
            from = start,
            to = start + along[along.Length - 1] / f.settings.MetresAnHour,
            doing = Doing.Walk,
            toward = like.toward,
            why = like.why,
            at = from,
            end = to,
            path = path,
            along = along,
        };
    }

    static float Until(CityDay c, Person p, float from, float room) => p.age == AgeBand.Child ? Mathf.Min(room, c.duskFrom - from) : room;

    static void Linger(Folk f, Person p, int day, CityDay c, DaySky sky, PersonDay d)
    {
        var ps = f.settings;
        if (c.work.Length == 0 || p.home == null) return;
        float evening = c.work[c.work.Length - 1].to - 1f;
        var parts = d.parts;
        for (int k = parts.Count - 1; k >= 1; k--)
        {
            var at = parts[k];
            var last = parts[k - 1];
            bool lodges = at.doing == Doing.Asleep && at.spot != null && (last.at - at.at).sqrMagnitude < 1e-6f;
            if (at.Walking || last.Walking || !AtHome(f, p, at) && !lodges || at.doing != Doing.Home && at.doing != Doing.Asleep || last.doing == Doing.Linger || !Evening(last) || (last.at - at.at).sqrMagnitude > 1e-6f && !AtHome(f, p, last)) continue;
            float hours = Until(c, p, at.from, Room(ps, at, at.from < evening ? ps.lingerNoonHours : ps.lingerMostHours)) * Spread(f, p, day, 5);
            if (at.doing == Doing.Asleep) hours = Mathf.Min(hours, SleepToSpare(ps, d));
            if (hours < 1f / 60f || Wet(sky, at.from, at.from + hours)) continue;
            parts.Insert(k, Lingering(at.at, lodges ? at.spot : null, at.from, at.from + hours));
            at.from += hours;
        }
        for (int k = parts.Count - 2; k >= 1; k--)
        {
            var w = parts[k];
            var before = parts[k - 1];
            var home = parts[k + 1];
            if (!w.Walking || w.reacts || before.Walking || home.Walking || !Evening(before)) continue;
            if (home.doing != Doing.Home && home.doing != Doing.Asleep || !AtHome(f, p, home)) continue;
            float room = Until(c, p, w.to, Room(ps, home, w.to < evening ? ps.lingerNoonHours : ps.lingerMostHours));
            float U(int salt) => Seeded.Unit(f.town.seed, f.town.place, p.index, Salt + LingerSalt + day * 131 + k * 7 + salt);
            float hours = Mathf.Min(room * Spread(f, p, day, 0), c.sleep + ps.lingerMostHours - w.to);
            if (home.doing == Doing.Asleep) hours = Mathf.Min(hours, SleepToSpare(ps, d));
            if (hours < 1f / 60f || Wet(sky, w.from, w.to + hours + 0.5f)) continue;
            var spot = before.spot;
            bool quay = spot != null && (spot.kind == TalkSpotKind.Quay || before.doing == Doing.Work && spot.zone == TalkZone.Waterfront) && U(1) < ps.lingerQuayShare;
            if (quay || w.Hours < ps.shortWalkHours)
            {
                var stay = Lingering(before.end, spot, w.from, w.from + hours);
                w.from += hours;
                w.to += hours;
                home.from += hours;
                parts.Insert(k, stay);
                continue;
            }
            var bench = U(2) < ps.lingerBenchShare ? BenchNear(f, p.home.at) : null;
            if (bench != null)
            {
                var to = WalkPart(f, w, w.at, bench.at, w.from, false);
                var sit = Lingering(bench.at, null, to.to, to.to + hours);
                var back = WalkPart(f, w, bench.at, home.at, sit.to, true);
                if (back.to - w.to <= room && to.Hours >= ps.shortWalkHours && back.Hours >= ps.shortWalkHours)
                {
                    home.from = back.to;
                    parts.RemoveAt(k);
                    parts.InsertRange(k, new[] { to, sit, back });
                    continue;
                }
            }
            bool outAgain = home.doing == Doing.Home && home.Hours <= ps.shortHomeHours && k + 2 < parts.Count && parts[k + 2].Walking && parts[k + 2].toward != Doing.Home && parts[k + 2].toward != Doing.Asleep;
            if (outAgain)
            {
                parts[k + 1] = Lingering(home.at, null, home.from, home.to);
                continue;
            }
            parts.Insert(k + 1, Lingering(home.at, null, w.to, w.to + hours));
            home.from = w.to + hours;
        }
    }

    static float SleepToSpare(PeopleSettings ps, PersonDay d)
    {
        float asleep = 0f;
        foreach (var part in d.parts)
            if (part.doing == Doing.Asleep) asleep += part.Hours;
        return asleep - ps.leastSleepHours;
    }

    static TalkThing BenchNear(Folk f, Vector2 home)
    {
        var g = f.town.ground;
        if (g == null) return null;
        TalkThing best = null;
        float d = f.settings.lingerBenchMetres;
        foreach (var b in g.benches)
        {
            float e = (b.at - home).magnitude;
            if (e < d)
            {
                d = e;
                best = b;
            }
        }
        return best;
    }

    static void Mend(PersonDay day)
    {
        for (int k = 1; k < day.parts.Count; k++)
            if (day.parts[k].from != day.parts[k - 1].to) day.parts[k].from = day.parts[k - 1].to;
        day.parts.RemoveAll(x => x.to <= x.from + 1e-5f && day.parts.Count > 1);
    }
}
