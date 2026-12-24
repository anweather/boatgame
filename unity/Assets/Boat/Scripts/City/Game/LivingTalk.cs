using System.Collections.Generic;
using UnityEngine;

// The small talk of a place's people among themselves (-ears), as plain rules: when somebody has the word (their ring's beat, or their turn in a town's knot of people), a line of their own town's sayings said in their own voice and the town's murmur, never the line just said there, from their own mouth; and now and then a short hum of yes from the nearest who listens. Only the nearest few are given lines; the rest are the bed of talk.
public sealed class LivingTalk
{
    public const float Within = 9f, YesShare = 0.42f, Longest = 5.6f;
    public const int AtOnce = 2, Salt = 22700;

    public struct Speaker
    {
        public int id;
        public Vector3 at;
        public Person person;
        public HumMouth mouth;
        public long beat;
        public float into;
        public bool speaks;
    }

    public struct Said
    {
        public HumLine line;
        public int who;
        public Vector3 at;
        public float since;
    }

    readonly Dictionary<int, long> spoke = new();
    readonly List<int> talking = new();
    string last;

    static readonly Dictionary<string, string[]> words = new();

    public static string[] Words(CityVoice v)
    {
        if (v == null) return new[] { "So it is.", "And the wind?" };
        lock (words)
        {
            if (words.TryGetValue(v.id, out var had)) return had;
            var all = new List<string>(v.sayings ?? new string[0]);
            foreach (var s in v.says ?? new string[0]) all.Add(s.IndexOf(": ") is var i and >= 0 and < 14 ? s.Substring(i + 2) : s);
            all.AddRange(v.greetings ?? new string[0]);
            all.RemoveAll(s => s.Length < 8 || s.Length > 74 || s.IndexOf('{') >= 0);
            return words[v.id] = all.ToArray();
        }
    }

    public void Step(IReadOnlyList<Speaker> near, Vector3 ear, List<Said> into)
    {
        into.Clear();
        talking.Clear();
        for (int i = 0; i < near.Count; i++)
            if (near[i].speaks && (near[i].at - ear).magnitude < Within) talking.Add(i);
        talking.Sort((a, b) => (near[a].at - ear).sqrMagnitude.CompareTo((near[b].at - ear).sqrMagnitude));
        for (int k = 0; k < talking.Count && k < AtOnce; k++)
        {
            var s = near[talking[k]];
            if (spoke.TryGetValue(s.id, out long was) && was == s.beat) continue;
            spoke[s.id] = s.beat;
            if (s.into > 1f) continue;
            var line = Line(s, last, out last);
            into.Add(new Said { line = line, who = s.id, at = s.at, since = s.into });
            Yes(near, s, line, into);
        }
    }

    public static HumLine Line(Speaker s, string not, out string said)
    {
        var all = Words(s.person.CityVoice);
        int pick = (int)(Seeded.Unit(s.person.town.seed, s.id, (int)(s.beat % 1000003), Salt) * all.Length) % all.Length;
        if (all[pick] == not) pick = (pick + 1) % all.Length;
        said = all[pick];
        return TalkHum.Of(new TalkLine { kind = TalkKind.Heard, who = s.person, words = said, moment = s.beat }, s.mouth);
    }

    public static List<HumLine> Murmurs(IReadOnlyList<Person> people, System.Func<int, HumMouth> mouth, int count)
    {
        var all = new List<HumLine>();
        string last = null;
        for (int k = 0; k < count && people.Count > 0; k++)
        {
            int i = (int)(Seeded.Unit(people[0].town.seed, k, Salt + 3) * people.Count) % people.Count;
            all.Add(Line(new Speaker { id = people[i].index, person = people[i], mouth = mouth(i), beat = 700000 + k }, last, out last));
        }
        return all;
    }

    static void Yes(IReadOnlyList<Speaker> near, Speaker s, HumLine line, List<Said> into)
    {
        if (Seeded.Unit(s.person.town.seed, s.id, (int)(s.beat % 1000003), Salt + 1) > YesShare) return;
        int best = -1;
        float least = 3f;
        for (int i = 0; i < near.Count; i++)
        {
            float d = (near[i].at - s.at).magnitude;
            if (near[i].id != s.id && !near[i].speaks && d < least) (best, least) = (i, d);
        }
        if (best < 0) return;
        var by = near[best];
        float at = line.Seconds + 0.15f, long_ = 0.26f, fall = 1.5f;
        var notes = new List<HumNote> { new(at, long_, 0f, 0.34f, true, false, 'm', 'u'), new(at + long_, long_ * 1.2f, -fall, 0.3f, false, true, 'h', 'u') };
        into.Add(new Said { line = new HumLine { notes = notes, mouth = by.mouth, moment = (int)(s.beat % 100003) * 32 + 31 }, who = by.id, at = by.at, since = s.into });
    }

    public static List<Speaker> Of(LivingVillage place, IReadOnlyList<Person> people, List<Speaker> into)
    {
        into.Clear();
        var life = place.village.life;
        for (int i = 0; i < place.Now.Count; i++)
        {
            var n = place.Now[i];
            if (!n.seen || n.stay == null || n.stay.Walks || n.stay.post.circle == null) continue;
            int beat = life.BeatOf(n.stay.post.place, place.Seconds);
            into.Add(new Speaker
            {
                id = life.people[i].index, at = n.at + Vector3.up * (n.act.posture == Posture.Stand ? 1.5f : 1f), person = people[i], mouth = TalkHum.MouthOf(people[i], life.people[i].row),
                beat = beat, into = life.IntoBeat(n.stay.post.place, place.Seconds), speaks = n.speaks,
            });
        }
        return into;
    }

    public static Person[] PeopleOf(LiveVillage village, string town)
    {
        if (village is HomeVillageAlive home) return home.Folk.people.ToArray();
        var where = new TalkTown { seed = village.life.seed, place = 0, name = town, voice = town };
        return village.life.people.ConvertAll(p => new Person { town = where, index = p.index, name = p.name, age = p.row.Age == PersonAge.Child ? AgeBand.Child : p.row.Age == PersonAge.Old ? AgeBand.Old : AgeBand.Grown }).ToArray();
    }
}
