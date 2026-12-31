using System.Collections.Generic;
using UnityEngine;

// A great city's people and things as an ear needs them (-ears; Living, LivingHeard): the crowd's own figures at this moment (CityCrowd), each at the trade or craft they are drawn at, the talk of those who stand, sit, sell and buy near each other, whoever works behind walls heard through them at their door, and the city's own places from its plan by the names the sounds are listed under (LivingDeeds).
public sealed class LivingCity : ILivingPlace
{
    public const float Indoor = 45f, IndoorsEvery = 3f, Knot = 6f, Elbow = 3.2f, ChatsAtWork = 0.4f, Abreast = 2.2f, SpeakShare = 0.4f, AtHomeSpeaks = 0.25f, Turn = 6f;
    public const int Most = 90;

    readonly CityCrowd crowd;
    readonly List<CrowdFigure> seen = new();
    readonly List<LivingThing> things = new();
    readonly List<bool> chats = new();
    readonly List<(Person who, Vector2 at, bool home)> within = new();
    readonly Dictionary<int, HumMouth> mouths = new();
    readonly System.Func<Vector2, float> ground;
    float indoorsAt = float.NaN;
    Vector2 indoorsOf;

    public int day;
    public DaySky sky;

    public string Town { get; }
    public int Seed => crowd.town.seed;
    public int People => crowd.folk.people.Count;
    public Vector3 Middle { get; }
    public float Reach { get; }
    public float Hour { get; set; }
    public float RainWithin { get; set; } = float.PositiveInfinity;
    public bool OwnBeasts => false;
    public IReadOnlyList<LivingThing> Things => things;
    public IReadOnlyList<CrowdFigure> Seen => seen;
    public IReadOnlyList<Person> Workers => crowd.folk.people.FindAll(p => p.work != null);

    public LivingCity(CityCrowd crowd, System.Func<Vector2, float> ground)
    {
        this.crowd = crowd;
        this.ground = ground;
        var town = crowd.town;
        Town = town.CityVoice?.id ?? town.voice;
        var market = town.Spot(TalkSpotKind.Market)?.at ?? town.centre;
        Middle = Up(market, 1f);
        foreach (var s in town.spots)
        {
            var at = Up(s.door == default ? s.at : s.door, 1.2f);
            string what = s.kind switch
            {
                TalkSpotKind.Market => "market", TalkSpotKind.Quay => "quay", TalkSpotKind.Well => "well", TalkSpotKind.Inn => "inn", TalkSpotKind.Great => "great", TalkSpotKind.Field => "field", TalkSpotKind.Yard => "yard", _ => Named(s.building),
            };
            if (what != null) things.Add(new LivingThing(what, at));
        }
        foreach (var h in town.homes) things.Add(new LivingThing("home", Up(h.at, 1.4f)));
        float reach = 0f;
        foreach (var h in town.homes) reach = Mathf.Max(reach, (h.at - market).magnitude);
        Reach = Mathf.Min(reach, 160f);
        things.Add(new LivingThing("face", Up(town.Spot(TalkSpotKind.Great)?.at ?? market, 14f)));
        foreach (var st in town.streets)
            if (st.word == "the bridge" && st.points.Count > 0) things.Add(new LivingThing("bridge", Up(st.points[st.points.Count / 2], 1f)));
    }

    static string Named(string building) => building switch
    {
        "try-works" or "spore mill" or "bakery" or "windmill" or "bath house" => building,
        "forge" or "anvil forge" or "lava forge" => "forge",
        "rope lift house" => "lift",
        _ => building != null && building.Contains("forge") ? "forge" : building != null && building.Contains("mill") ? building.Contains("spore") ? "spore mill" : "windmill" : null,
    };

    Vector3 Up(Vector2 p, float by) => new(p.x, ground(p) + by, p.y);

    readonly Dictionary<int, (Vector2 at, float high)> stood = new();

    public const float WalksOn = 0.4f;

    Vector3 Over(Person who, Vector2 at, float by, bool walks)
    {
        if (!stood.TryGetValue(who.index, out var last) || last.at != at && !(walks && (last.at - at).sqrMagnitude < WalksOn * WalksOn)) stood[who.index] = last = (at, ground(at));
        return new Vector3(at.x, last.high + by, at.y);
    }

    static bool Walks(CrowdPose p) => p is CrowdPose.Walking or CrowdPose.Carrying;

    static bool Talks(CrowdPose p) => p is CrowdPose.Standing or CrowdPose.Sitting or CrowdPose.Buying or CrowdPose.Keeping;

    public void Near(Vector3 ear, float metres, List<LivingSoul> into)
    {
        into.Clear();
        var eye = new Vector2(ear.x, ear.z);
        crowd.Seen(day, Hour, eye, metres, seen, sky, null, Most);
        chats.Clear();
        for (int i = 0; i < seen.Count; i++) chats.Add(Chats(i));
        for (int i = 0; i < seen.Count; i++)
        {
            var f = seen[i];
            bool talks = chats[i];
            into.Add(Soul(f.who, f.at, talks, f.pose switch
            {
                CrowdPose.AtWork => f.who.trade, CrowdPose.Crafting => f.thing ?? f.who.trade, CrowdPose.Playing => "playing", CrowdPose.Sitting when f.thing != null => f.thing, CrowdPose.Walking or CrowdPose.Carrying => "walking", _ => "standing",
            }, f.pose, false));
        }
        Indoors(eye);
        foreach (var (who, at, home) in within) into.Add(Soul(who, at, home, home ? "at home" : who.trade, home ? CrowdPose.Indoors : CrowdPose.AtWork, true));
    }

    LivingSoul Soul(Person p, Vector2 at, bool talks, string does, CrowdPose pose, bool indoors) => new()
    {
        id = p.index, at = Over(p, at, 1f, Walks(pose)), does = does, age = p.age == AgeBand.Child ? LivingAge.Child : p.age == AgeBand.Old ? LivingAge.Old : LivingAge.Grown, woman = MouthOf(p).hz > 150f,
        talks = talks, voice = talks ? indoors ? AtHomeSpeaks : SpeakShare : 0f, walks = Walks(pose), crafts = pose is CrowdPose.AtWork or CrowdPose.Crafting, indoors = indoors, sells = !indoors && (pose == CrowdPose.Keeping || pose == CrowdPose.AtWork && Sells(p.trade)),
    };

    static bool Sells(string trade) => trade != null && (trade.Contains("seller") || trade.Contains("stall") || trade is "trader" or "swapper" or "innkeeper");

    bool Chats(int i)
    {
        var f = seen[i];
        if (f.pose is CrowdPose.AtWork or CrowdPose.Crafting) return Sells(f.who.trade) ? Company(i, Knot) : f.who.U(LivingTalk.Salt + 4) < ChatsAtWork && Company(i, Elbow);
        if (f.pose is CrowdPose.Walking or CrowdPose.Carrying) return f.who.U(LivingTalk.Salt + 4) < ChatsAtWork && Company(i, Abreast);
        return Talks(f.pose) && Company(i, Knot);
    }

    bool Company(int i, float within)
    {
        for (int k = 0; k < seen.Count; k++)
            if (k != i && (seen[k].at - seen[i].at).sqrMagnitude < within * within) return true;
        return false;
    }

    void Indoors(Vector2 eye)
    {
        if (Mathf.Abs(Hour - indoorsAt) < IndoorsEvery / 50f && (eye - indoorsOf).sqrMagnitude < 36f) return;
        (indoorsAt, indoorsOf) = (Hour, eye);
        within.Clear();
        foreach (var p in crowd.folk.people)
        {
            bool works = p.work != null && (p.work.at - eye).sqrMagnitude < Indoor * Indoor, lives = p.home != null && p.home.dwellers > 1 && (p.home.at - eye).sqrMagnitude < Indoor * Indoor;
            if (!works && !lives) continue;
            if (crowd.Of(p, day, Hour, sky).pose != CrowdPose.Indoors) continue;
            var doing = crowd.folk.Day(p, day, sky).PartAt(Hour)?.doing;
            if (works && doing == Doing.Work) within.Add((p, p.work.door == default ? p.work.at : p.work.door, false));
            else if (lives && doing is Doing.Home or Doing.Visit) within.Add((p, p.home.at, true));
        }
    }

    public IReadOnlyList<HumLine> Murmurs(int count) => LivingTalk.Murmurs(crowd.folk.people, i => TalkHum.MouthOf(crowd.folk.people[i], null), count);

    public HumMouth MouthOf(Person p)
    {
        if (!mouths.TryGetValue(p.index, out var m)) mouths[p.index] = m = TalkHum.MouthOf(p, null);
        return m;
    }

    readonly LivingTalk talk = new();
    readonly List<LivingTalk.Speaker> speakers = new();
    readonly List<LivingTalk.Said> said = new();

    public void Speaks(Vector3 ear, double clock)
    {
        talk.Step(Speakers(clock, speakers), ear, said);
        foreach (var s in said)
        {
            var at = s.at;
            Hums.Said(s.line, () => at, s.since);
        }
    }

    public List<LivingTalk.Speaker> Speakers(double clock, List<LivingTalk.Speaker> into)
    {
        into.Clear();
        for (int i = 0; i < seen.Count; i++)
        {
            var f = seen[i];
            if (!chats[i]) continue;
            double shifted = clock / Turn + f.who.U(LivingTalk.Salt);
            long beat = (long)System.Math.Floor(shifted);
            into.Add(new LivingTalk.Speaker
            {
                id = f.who.index, at = Over(f.who, f.at, f.pose == CrowdPose.Sitting ? 1.1f : 1.5f, Walks(f.pose)), person = f.who, mouth = MouthOf(f.who), beat = beat, into = (float)(shifted - beat) * Turn,
                speaks = Seeded.Unit(Seed, f.who.index, (int)(beat % 1000003), LivingTalk.Salt + 2) < SpeakShare,
            });
        }
        return into;
    }
}
