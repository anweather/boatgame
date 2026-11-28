using System.Collections.Generic;
using UnityEngine;

// How a person's day is made (K31): the day is laid in slots of a quarter hour, from the bottom up, in this order: at home; asleep from the city's bedtime to its waking (and through the noon rest where its people sleep then); at work in the city's hours (the old in the morning only; between two spans at home, or resting at work when home is far, even through the city's noon rest; children out playing on the nearest play green or open plot (K33) when it is a short walk and the day is not being made thriftily, else by the house); the household's shopper at the market on its days, a child sent to the well on its days, the old sitting at the market; out at dusk (the inn, or the great building where the city sits there, when it is near enough to sit a while; else by the fire in the street); the city's own customs; what their needs ask of them; the night watch for those who keep it; then the weather (rain empties the market and calls the children in, a storm's first sign sends the fishers home, a storm keeps everyone in); and for the giant's back its still hour, when no one walks; the day ends where it began, so the last quarter hour is spent where midnight finds them. The stays are then joined by walks along the streets: a walk to a place set for an hour leaves early to be there on it (but never out of bed early: from sleep they rise and go), a walk the weather or a sign started leaves at once (in the hour the sign shows; after that it is planned for) and is always walked, a stay too short to reach, or from which they could not be home by bedtime, is not gone to, and no one walks through the giant's hour. A day that walks more than PeopleSettings.mostWalkHours is made again more thriftily, a step at a time until it fits: first no walk home at noon (they rest at work), then no outing farther than the fire in their street (no inn, no sitting at the market for the old, no call at a debtor's door), then no errands (the shopping, the well, the city's customs, looking for what their trade lacks), and last the work done at their own door (the net mended, the loom set up at home). The night watch is kept by the share of its job who live nearest the post (Folk.Watches); one too far to walk home and back within the day, or whose day walks too far even with the work done at their door, sleeps by day at the post.
public static class DayPlanner
{
    public const int Salt = 5101;
    public const int NoNoonHome = 1, NoOutings = 2, NoErrands = 3, DoorWork = 4;

    struct Want
    {
        public Doing doing;
        public string why, place, good, name;
        public bool reacts;

        public bool Same(Want o) => doing == o.doing && why == o.why && place == o.place && good == o.good && name == o.name && reacts == o.reacts;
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
            if (d.WalkHours <= f.settings.mostWalkHours) return d;
            if (least == null || d.WalkHours < least.WalkHours - 1e-4f) least = d;
        }
        return least;
    }

    static PersonDay Make(Folk f, Person p, int day, DaySky sky, Settlement stock, int thrift)
    {
        var ps = f.settings;
        var c = f.customs;
        int n = ps.Slots;
        float sh = ps.slotHours;
        var w = new Want[n];
        var result = new PersonDay { who = p, day = day, thrift = thrift };
        var needs = Needs.Of(f, p, day, sky, stock);
        result.needs.AddRange(needs);
        int house = System.Math.Max(0, p.household);
        float U(int k) => Seeded.Unit(f.town.seed, f.town.place, p.index, Salt + day * 131 + k);
        float Fixed(int k) => Seeded.Unit(f.town.seed, f.town.place, p.index, Salt + k);
        void Paint(float from, float to, Doing doing, string why, string place, bool reacts = false, string good = null, string name = null)
        {
            int a = Mathf.Clamp(Mathf.RoundToInt(from / sh), 0, n), b = Mathf.Clamp(Mathf.RoundToInt(to / sh), 0, n);
            for (int i = a; i < b; i++) w[i] = new Want { doing = doing, why = why, place = place, reacts = reacts, good = good, name = name };
        }
        bool Is(int i, Doing d) => w[i].doing == d;
        float HourOf(int i) => i * sh;

        Paint(0f, 24f, Doing.Home, "home", "home");
        if (c.sleep >= 24f) Paint(c.sleep - 24f, c.wake, Doing.Asleep, "asleep", "home");
        else
        {
            Paint(0f, c.wake, Doing.Asleep, "asleep", "home");
            Paint(c.sleep, 24f, Doing.Asleep, "asleep", "home");
        }
        if (c.rest != null) Paint(c.rest.from, c.rest.to, c.restSleeps ? Doing.Asleep : Doing.Rest, "rest", "home");
        bool works = p.work != null && p.age != AgeBand.Child;
        bool atDoor = thrift >= DoorWork || p.atDoor;
        string workAt = atDoor ? "home" : "work";
        if (works)
        {
            bool far = !atDoor && (thrift >= NoNoonHome || p.home != null && (p.work.at - p.home.at).magnitude > ps.noonWalkMostHours * ps.MetresAnHour);
            for (int k = 0; k < c.work.Length; k++)
            {
                var span = c.work[k];
                float to = p.age == AgeBand.Old ? Mathf.Min(span.to, c.oldWorkTo) : span.to;
                if (to > span.from) Paint(span.from, to, Doing.Work, "work:" + p.trade, workAt);
                if (far && k + 1 < c.work.Length && to >= span.to) Paint(span.to, c.work[k + 1].from, Doing.Rest, "rest", "work");
            }
        }
        if (p.age == AgeBand.Child)
        {
            foreach (var span in c.work)
                if (Fixed(11) < ps.childPlayShare) Paint(span.from + 1f, span.to, Doing.Play, "play", thrift < NoOutings ? "play" : "outside");
            if (thrift < NoErrands && (day + house) % System.Math.Max(1, ps.wellEveryDays) == 0 && c.work.Length > 0)
            {
                var span = c.work[0];
                float at = span.from + U(12) * Mathf.Max(0f, span.to - span.from - ps.errandHours);
                Paint(at, at + ps.errandHours, Doing.Errand, "errand", "well");
            }
        }
        var baseLayer = (Want[])w.Clone();
        bool shopper = IsShopper(f, p);
        float still = c.still ? c.StillFrom(f.town.seed, sh) : float.NaN;
        var hungry = needs.Find(x => x.kind == NeedKind.Hungry);
        if (c.market.Length > 0 && (shopper && thrift < NoErrands && (day + house) % System.Math.Max(1, ps.shopEveryDays) == 0 || p.age == AgeBand.Old && thrift < NoOutings && Fixed(13) < ps.oldMarketShare))
        {
            var span = c.market[System.Math.Min(c.market.Length - 1, (int)(U(14) * c.market.Length))];
            float hours = shopper ? ps.marketHours : ps.oldMarketHours;
            float at = span.from + U(15) * Mathf.Max(0f, span.to - span.from - hours);
            Paint(at, Mathf.Min(span.to, at + hours), Doing.Market, hungry != null ? "hungry" : "market", "market", good: hungry?.good);
        }
        if (works && thrift < NoErrands)
            foreach (var need in needs)
                if (need.kind == NeedKind.Short && c.market.Length > 0 && f.town.Spot(TalkSpotKind.Market) is TalkSpot market && WalkHours(f, p.work.at, market.at) <= ps.duskWalkMostHours)
                {
                    float at = c.market[0].from;
                    Paint(at, at + ps.shortSeekHours, Doing.Market, "short", "market", good: need.good);
                    break;
                }
        bool worried = needs.Exists(x => x.kind == NeedKind.Worried);
        if (p.age != AgeBand.Child && Fixed(16) < c.duskShare && hungry == null && !worried)
        {
            var place = Townsfolk.WhereOf(f.town, new[] { c.duskWhere }, p.home != null ? p.home.at : Vector2.zero);
            bool near = thrift < NoOutings && place != null && p.home != null && (place.at - p.home.at).magnitude <= ps.duskWalkMostHours * ps.MetresAnHour && WalkHours(f, p.home.at, place.at) <= ps.duskWalkMostHours;
            if (near) Paint(c.duskFrom, c.duskTo, c.duskWhere == "great" ? Doing.Great : Doing.Gather, "gather", c.duskWhere);
            else Paint(c.duskFrom, c.duskTo, Doing.Gather, "fire", "outside");
        }
        for (int k = 0; k < c.customs.Length; k++)
        {
            var cu = c.customs[k];
            if (thrift < NoErrands && cu.For(p) && Fixed(20 + k) < cu.share) Paint(cu.from, cu.to, cu.doing, cu.why, cu.where);
        }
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
            bool outdoors = Is(i, Doing.Market) || Is(i, Doing.Play) || Is(i, Doing.Errand) || Is(i, Doing.Gather) && w[i].place == "outside";
            if (sign == TalkSign.Rain && outdoors) w[i] = new Want { doing = Doing.Shelter, why = "shelter", place = "home", reacts = began };
            else if (sign == TalkSign.Storm && (outdoors || Is(i, Doing.Visit))) w[i] = new Want { doing = Doing.Shelter, why = "storm", place = "home", reacts = began };
            else if (p.job == Job.Fisher && h >= danger && (Is(i, Doing.Work) || Is(i, Doing.Market)) && p.work != null && p.work.zone == TalkZone.Waterfront) w[i] = new Want { doing = Doing.Shelter, why = "storm", place = "home", reacts = h < danger + 1f };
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
        Schedule(f, p, stays, still, c, result);
        return result;
    }

    public static float WalkHours(Folk f, Vector2 from, Vector2 to)
    {
        var path = f.routes.Walk(from, to, true);
        var along = TownRoutes.Along(path);
        return along[along.Length - 1] / f.settings.MetresAnHour;
    }

    static float Hours(Folk f, Vector2 from, Vector2 to) => (to - from).sqrMagnitude < 1e-6f ? 0f : WalkHours(f, from, to);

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

    static (Vector2, TalkSpot) Resolve(Folk f, Person p, Want want)
    {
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
                var green = f.town.ground?.PlayNear(home, ps.playMetres);
                if (green == null || WalkHours(f, home, green.at) > ps.playWalkMostHours) goto case "outside";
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
        from = from, to = to, doing = keep ? s.want.doing : doing, why = keep ? s.want.why : "hold", good = s.want.good, name = s.want.name, at = s.at, end = s.at, spot = s.spot, reacts = s.want.reacts,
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

    static void Schedule(Folk f, Person p, List<Stay> stays, float still, CityDay c, PersonDay day)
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
            var path = f.routes.Walk(cur.at, next.at, toHome);
            var along = TownRoutes.Along(path);
            float hours = along[along.Length - 1] / speed;
            float depart = next.want.reacts || cur.want.doing == Doing.Asleep ? Mathf.Max(curFrom, next.from) : Mathf.Max(curFrom, next.from - hours);
            if (!float.IsNaN(still) && depart < still + c.stillHours && depart + hours > still) depart = Mathf.Max(depart, still + c.stillHours);
            if (depart + hours > 24f) depart = Mathf.Max(curFrom, 24f - hours);
            float arrive = Mathf.Min(24f, depart + hours);
            if (!last && !next.want.reacts && arrive > next.to - ps.leastStayHours) continue;
            if (!last && !next.want.reacts && night.want.doing == Doing.Asleep && night.from >= next.to && arrive + Hours(f, next.at, night.at) > night.from + ps.lateBedHours) continue;
            Close(day, cur, curFrom, depart, still, c);
            day.parts.Add(new DayPart
            {
                from = depart, to = arrive, doing = Doing.Walk, toward = next.want.doing, why = next.want.why, good = next.want.good, name = next.want.name,
                at = cur.at, end = next.at, spot = next.spot, path = path, along = along, reacts = next.want.reacts,
            });
            cur = next;
            curFrom = arrive;
        }
        Close(day, cur, curFrom, 24f, still, c);
        Mend(day);
    }

    static void Mend(PersonDay day)
    {
        for (int k = 1; k < day.parts.Count; k++)
            if (day.parts[k].from != day.parts[k - 1].to) day.parts[k].from = day.parts[k - 1].to;
        day.parts.RemoveAll(x => x.to <= x.from + 1e-5f && day.parts.Count > 1);
    }
}
