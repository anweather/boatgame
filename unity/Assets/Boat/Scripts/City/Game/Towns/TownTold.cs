using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What the talk knows of a kept town (TownTalking), in the town's own metres: whose lines its people have and in whose voice, who each is by the number they stand under, its places and its streets for whoever asks the way, where a hand is held out to a stranger and by whom (nobody named: whoever stands nearest), and what the weather at the sea is where they live; and that town made into the talk's (TalkTown) for where it stands in the world.
public sealed class TownTold
{
    public sealed class One
    {
        public readonly string name, trade;
        public readonly Job job;
        public readonly AgeBand age;

        public One(string name, Job job, string trade, AgeBand age = AgeBand.Grown)
        {
            this.name = name;
            this.job = job;
            this.trade = trade;
            this.age = age;
        }
    }

    public sealed class Edge
    {
        public readonly string name;
        public readonly Vector3 at;
        public readonly int[] who;

        public Edge(string name, Vector3 at, params int[] who)
        {
            this.name = name;
            this.at = at;
            this.who = who;
        }
    }

    public int village, seed;
    public string key, cast, voice, name;
    public One[] people;
    public (TalkSpotKind kind, Vector2 at)[] spots = { };
    public (string name, float half, Vector2[] line)[] streets = { };
    public Edge[] edges = { };
    public Vector3 lookout;
    public float lookoutWithin;
    public string lookoutDeed, liftDeed, fellDeed;
    public TownDay day;
    public System.Func<PlacePerson, bool, int> ids = (p, _) => p.number;
    public System.Func<PlacePerson, PlacePerson> handOut;
    public System.Func<float, SpokenPart> partAt;
    public System.Func<TalkSign, TalkSign> weather = s => s;
    public TalkSettings settings = TalkSettings.InPlay;
    public float waysMeetWithin = 4.2f;

    public static IEnumerable<IReadOnlyList<TownPerson>> Hours(TownTold told, IReadOnlyList<TownPerson>[] kept) => told?.day == null ? kept : told.day.parts.Select((_, i) => told.day.Folk(i, kept, told.ids));

    public TalkTown Town(Vector3 corner, IReadOnlyList<TownPerson> stand)
    {
        var by = new Vector2(corner.x, corner.z);
        var t = new TalkTown { seed = seed, place = 200 + village, name = name, voice = voice, cast = cast, kind = SettlementKind.City, people = people.Length, waysMeetWithin = waysMeetWithin };
        foreach (var (kind, at) in spots) t.spots.Add(new TalkSpot { kind = kind, name = t.CityVoice.Place(TalkSpot.Key(kind)), building = TalkSpot.Key(kind), at = at + by });
        foreach (var (street, half, line) in streets)
        {
            var s = new TalkStreet { name = street, word = "the path", rank = half >= 1.5f ? 0 : 1, half = half };
            s.points.AddRange(line.Select(p => p + by));
            t.streets.Add(s);
        }
        var where = new Dictionary<int, Vector3>();
        foreach (var p in stand) where[ids(p.who, p.Walks)] = p.who.at;
        var middle = Vector2.zero;
        for (int i = 0; i < people.Length; i++)
        {
            var at = (where.TryGetValue(i, out var p) ? new Vector2(p.x, p.z) : Vector2.zero) + by;
            middle += at / people.Length;
            t.homes.Add(new TalkHome { at = at, door = at, quarter = t.NearestStreet(at)?.TalkSaid ?? name, street = t.NearestStreet(at)?.TalkSaid ?? name, dwellers = 1, household = new[] { new TalkMember(people[i].age, people[i].job, people[i].trade, people[i].name) } });
        }
        t.centre = World.Of(middle);
        return t;
    }
}
