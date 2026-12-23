using System.Collections.Generic;
using UnityEngine;

// A city's doors through the day (C62, the owner: "We need doors on the houses that opens if you interact and it's unlocked"): each entered building's door, a home's (the households at one door together), a shop's, the inn's, a works' or a store's, and whether at an hour it stands open, shut or locked, read from its people's days, never stepped and never rolled: a home is unlocked while one of its people is in and awake (at home, sheltering, resting, at a craft at the door), locked when all are out or asleep, and opened for a moment by each of its people passing through it; a shop or a works stands open while one who works there is at work in it, else is locked; the inn the same but never locked, shut with its cord out when no one works in it (C69, the owner: "Open all night"); a store is always locked (a store spot, or a building the caller says is one: the bone city's oil store is laid as a works). How a locked door shows from the street: barred outside with a rib when nobody is in, its latch cord drawn in when they sleep inside, the cord hanging out when it is unlocked.
public enum DoorState { Open, Shut, Locked }

public enum DoorKeeping { Home, Shop, Inn, Works, Store }

public enum LockSign { CordOut, CordIn, Bar }

public sealed class CityDoor
{
    public DoorKeeping keeping;
    public Vector2 door;
    public string building;
    public TalkSpot spot;
    public readonly List<TalkHome> homes = new();
    public readonly List<Person> people = new();
    public bool poor;
}

public readonly struct DoorNow
{
    public readonly DoorState state;
    public readonly LockSign sign;

    public DoorNow(DoorState state, LockSign sign)
    {
        this.state = state;
        this.sign = sign;
    }

    public bool Locked => state == DoorState.Locked;

    public override string ToString() => state == DoorState.Locked ? $"locked ({(sign == LockSign.Bar ? "barred" : "cord in")})" : state == DoorState.Open ? "open" : "shut";
}

public sealed class CityDoors
{
    public const float PassHours = 1f / 60f, HomeSlackMetres = 0.5f;

    public readonly Folk folk;
    public readonly List<CityDoor> doors = new();

    public CityDoors(Folk folk, System.Predicate<string> hasLeaf = null, System.Predicate<string> store = null)
    {
        this.folk = folk;
        var town = folk.town;
        var byDoor = new Dictionary<(int, int), CityDoor>();
        foreach (var h in town.homes)
        {
            var key = (Mathf.RoundToInt(h.door.x * 10f), Mathf.RoundToInt(h.door.y * 10f));
            if (!byDoor.TryGetValue(key, out var d))
            {
                byDoor[key] = d = new CityDoor { keeping = DoorKeeping.Home, door = h.door, building = h.poor ? "poor house" : "house", poor = h.poor };
                doors.Add(d);
            }
            d.homes.Add(h);
        }
        var homeDoor = new Dictionary<TalkHome, CityDoor>();
        foreach (var d in doors)
            foreach (var h in d.homes) homeDoor[h] = d;
        var bySpot = new Dictionary<TalkSpot, CityDoor>();
        foreach (var s in town.spots)
        {
            var keeping = KeepingOf(s);
            if (keeping == null || (hasLeaf != null && !hasLeaf(s.building))) continue;
            if (store != null && store(s.building)) keeping = DoorKeeping.Store;
            var d = new CityDoor { keeping = keeping.Value, door = s.door, building = s.building, spot = s };
            doors.Add(d);
            bySpot[s] = d;
        }
        foreach (var p in folk.people)
        {
            if (p.home != null && homeDoor.TryGetValue(p.home, out var d)) d.people.Add(p);
            if (p.work != null && !p.atDoor && bySpot.TryGetValue(p.work, out var w) && w.keeping != DoorKeeping.Store) w.people.Add(p);
        }
    }

    public static DoorKeeping? KeepingOf(TalkSpot s) => s.kind switch
    {
        TalkSpotKind.Shop => DoorKeeping.Shop,
        TalkSpotKind.Inn => DoorKeeping.Inn,
        TalkSpotKind.Works => DoorKeeping.Works,
        TalkSpotKind.Store => DoorKeeping.Store,
        _ => null,
    };

    public DoorNow At(CityDoor d, int day, float hour, DaySky sky = null)
    {
        if (d.keeping == DoorKeeping.Store) return new DoorNow(DoorState.Locked, LockSign.Bar);
        if (d.keeping != DoorKeeping.Home)
        {
            foreach (var p in d.people)
                if (AtWorkIn(folk.Day(p, day, sky).PartAt(hour), d.spot)) return new DoorNow(DoorState.Open, LockSign.CordOut);
            return d.keeping == DoorKeeping.Inn ? new DoorNow(DoorState.Shut, LockSign.CordOut) : new DoorNow(DoorState.Locked, LockSign.Bar);
        }
        bool awake = false, asleep = false;
        foreach (var p in d.people)
        {
            var pd = folk.Day(p, day, sky);
            if (Passing(pd, p, hour)) return new DoorNow(DoorState.Open, LockSign.CordOut);
            var part = pd.PartAt(hour);
            if (part == null) continue;
            if (AwakeIn(part, p)) awake = true;
            else if (part.doing == Doing.Asleep && InHome(part, p)) asleep = true;
        }
        if (awake) return new DoorNow(DoorState.Shut, LockSign.CordOut);
        return new DoorNow(DoorState.Locked, asleep ? LockSign.CordIn : LockSign.Bar);
    }

    public bool Unlocked(CityDoor d, int day, float hour, DaySky sky = null) => !At(d, day, hour, sky).Locked;

    public bool AnyoneIn(CityDoor d, int day, float hour, DaySky sky = null)
    {
        if (d.keeping == DoorKeeping.Home) return true;
        foreach (var p in folk.people)
        {
            var part = folk.Day(p, day, sky).PartAt(hour);
            if (part != null && part.spot == d.spot && !part.Walking) return true;
        }
        return false;
    }

    public static bool AtWorkIn(DayPart part, TalkSpot spot) => part != null && part.spot == spot && (part.doing == Doing.Work || part.doing == Doing.Rest);

    public bool InHome(DayPart part, Person p) =>
        p.home != null && part.spot == null && !part.Walking && (part.at - p.home.at).magnitude <= folk.settings.homeSpreadMetres + HomeSlackMetres;

    public bool AwakeIn(DayPart part, Person p) => part.doing switch
    {
        Doing.Home or Doing.Shelter or Doing.Rest => InHome(part, p),
        Doing.Work => p.atDoor,
        _ => false,
    };

    public bool Passing(PersonDay pd, Person p, float hour)
    {
        for (int k = 0; k < pd.parts.Count; k++)
        {
            var w = pd.parts[k];
            if (!w.Walking) continue;
            if (w.from > hour + PassHours) break;
            if (k > 0 && Mathf.Abs(WalkedTime.Clock(hour) - WalkedTime.Clock(w.from)) <= PassHours && InHome(pd.parts[k - 1], p)) return true;
            if (k + 1 < pd.parts.Count && Mathf.Abs(WalkedTime.Clock(hour) - WalkedTime.Clock(w.to)) <= PassHours && InHome(pd.parts[k + 1], p)) return true;
        }
        return false;
    }
}
