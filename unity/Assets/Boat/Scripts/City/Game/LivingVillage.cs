using System.Collections.Generic;
using UnityEngine;

// A village's people and things as an ear needs them (-ears; Living, LivingHeard): who stands where and what their hands are at, exactly as they are drawn at this moment (LiveNow), and the place's pot, wells, homes and quay from its own plan; and the small talk between them, a line for whoever a ring's beat has given the word to, in the town's own murmur, with a short hum of yes from somebody beside them.
public sealed class LivingVillage : ILivingPlace
{
    public const float Mouth = 1.35f, Doorstep = 0.8f;

    public readonly LiveVillage village;
    readonly List<LiveNow> now = new();
    readonly List<LivingThing> things;
    readonly System.Func<float, float> rainWithin;
    Person[] people;

    public float Seconds { get; private set; }

    public string Town { get; }
    public int Seed => village.life.seed;
    public Vector3 Middle { get; }
    public float Reach { get; }
    public float Hour => village.HourAt(Seconds);
    public float RainWithin => rainWithin?.Invoke(Hour) ?? float.PositiveInfinity;
    public bool OwnBeasts => VillageAnimals.On && village is HomeVillageAlive;
    public IReadOnlyList<LivingThing> Things => things;
    public IReadOnlyList<LiveNow> Now => now;

    public LivingVillage(LiveVillage village, string town, List<LivingThing> things, float reach, float ground = 0f, System.Func<float, float> rainWithin = null)
    {
        this.village = village;
        this.things = things;
        this.rainWithin = rainWithin;
        Town = town;
        Reach = reach;
        Middle = new Vector3(village.middle.x, ground + 1f, village.middle.y);
    }

    public void Stands(IReadOnlyList<LiveNow> all, float seconds)
    {
        now.Clear();
        now.AddRange(all);
        Seconds = seconds;
    }

    public void Near(Vector3 ear, float metres, List<LivingSoul> into)
    {
        into.Clear();
        var people = village.life.people;
        for (int i = 0; i < now.Count && i < people.Count; i++)
        {
            var n = now[i];
            if (!n.seen || (n.at - ear).sqrMagnitude > metres * metres) continue;
            var row = people[i].row;
            into.Add(new LivingSoul
            {
                id = people[i].index, at = n.at + Vector3.up * 0.9f, does = Doing(n.act), age = row.Age switch { PersonAge.Child => LivingAge.Child, PersonAge.Old => LivingAge.Old, _ => LivingAge.Grown },
                woman = row.woman, talks = n.stay is { Walks: false } && n.stay.post.circle != null, voice = n.speaks ? 1f : 0f, walks = n.walks, crafts = n.act.atWork, into = n.actTime, cycle = n.act.seconds,
            });
        }
    }

    public System.Func<int, bool> busy;
    readonly LivingTalk talk = new();
    readonly List<LivingTalk.Speaker> speakers = new();
    readonly List<LivingTalk.Said> said = new();

    public void Speaks(Vector3 ear, double clock)
    {
        LivingTalk.Of(this, Persons, speakers);
        if (busy != null) speakers.RemoveAll(s => busy(s.id));
        talk.Step(speakers, ear, said);
        foreach (var s in said)
        {
            int who = s.who;
            var at = s.at;
            Hums.Said(s.line, () => who < now.Count && now[who].seen ? now[who].at + Vector3.up * (now[who].act.posture == Posture.Stand ? 1.5f : 1f) : at, s.since);
        }
    }

    public int People => village.life.people.Count;

    public Person[] Persons => people ??= LivingTalk.PeopleOf(village, Town);

    public IReadOnlyList<HumLine> Murmurs(int count) => LivingTalk.Murmurs(Persons, i => TalkHum.MouthOf(Persons[i], village.life.people[i].row), count);

    static string Doing(PersonAct act) => act.posture is Posture.Lying or Posture.Curled ? "asleep" : VillageLife.Does(act);

    public static LivingVillage Of(LiveVillage village) => village switch
    {
        HomeVillageAlive home => Home(home),
        HomesAlive homes => Homes(homes),
        _ => Other(village, 1f),
    };

    public static LivingVillage Home(HomeVillageAlive alive)
    {
        var plan = alive.plan;
        Vector3 At(Vector2 p, float up) => new(p.x, HomeVillageAlive.Ground(plan, p) + up, p.y);
        var things = new List<LivingThing> { new("pot", At(plan.site.middle, 0.5f)) };
        if (plan.Piece(HomePieceKind.CanoeYard) is { name: not null } yard) things.Add(new LivingThing("yard", At(yard.at, 0.8f)));
        foreach (var h in plan.huts)
            if (h.household.People > 0) things.Add(new LivingThing("home", At(h.at, 1f)));
        return new LivingVillage(alive, "home", things, 38f, plan.Ground(plan.site.middle), hour => RainFrom(alive.WetAt, hour));
    }

    public static LivingVillage Homes(HomesAlive alive)
    {
        var laid = alive.laid;
        Vector3 At(Vector2 p, float up) => new(p.x + alive.at.x, (laid.level?.Invoke(p) ?? 1f) + up, p.y + alive.at.y);
        var things = new List<LivingThing> { new("pot", At(laid.middle, 0.5f)), new("well", At(laid.well, 0.5f)) };
        foreach (var h in laid.Homes) things.Add(new LivingThing("home", At(h.at, 1f)));
        return new LivingVillage(alive, "home", things, 45f, laid.level?.Invoke(laid.middle) ?? 1f);
    }

    public static LivingVillage Other(LiveVillage alive, float ground) => new(alive, "home", new List<LivingThing> { new("pot", new Vector3(alive.middle.x, ground + 0.5f, alive.middle.y)) }, 40f, ground);

    public static float RainFrom(System.Func<float, bool> wet, float hour)
    {
        if (wet(hour)) return 0f;
        for (float ahead = 0.1f; ahead < 1f; ahead += 0.1f)
            if (wet((hour + ahead) % 24f)) return ahead;
        return float.PositiveInfinity;
    }
}
