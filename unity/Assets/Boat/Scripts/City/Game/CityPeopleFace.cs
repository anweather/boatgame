using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The city's people for its scene (C57, from K33's crowd): the town made from the city's plan and island on a worker (TalkTowns.From and Land), its folk and crowd, each game day prepared on a worker as it begins (the crowd shows the last frame's people meanwhile), and each frame the nearest out of doors as CityFigures at the sky's hour of the game's world time, so every machine shows the same people at the same places with nothing sent; each figure's height, build, skin and cloth from its person by the seed; End lets the crowd go (C68: a city in the sailing world let go with its island), and a crowd still being made for a city let go is never shown.
public sealed class CityPeopleFace : ICityPeople
{
    public const int Salt = 900;

    CityCrowd crowd;
    Task making, dayMaking;
    int dayReady = int.MinValue, generation;
    string said = "not made";
    readonly List<CrowdFigure> seen = new();
    readonly List<CityFigure> last = new();

    public bool Ready => crowd != null && dayReady != int.MinValue;

    public string Said => said;

    public int Day => dayReady;

    volatile DaySky sky;
    public DaySky SkyNow => sky;
    readonly WeatherOnFolk weather = new();
    const float WorksAhead = 0.8f, FirstOut = 6f, LastOut = 21f, HoursApart = 0.5f, HourMoved = 0.05f;

    static int? SkySeed => CityWardrobe.On && SkyInScene.Handed.Here ? SkyInScene.Handed.Seed : null;

    static DaySky SkyOf(int? seed, Vector2 at, int day, float hourShift) => seed is { } own ? TalkTowns.SkyOf(own, at, day, new TalkSettings(), null, hourShift) : null;

    static float ShiftNow => SkyInScene.Handed.HourShift;
    float dayShift;

    public (float rain, float wind, float degrees) Weather => CityWardrobe.On ? weather.At(centre) : default;
    public Vector2 Wind => weather.Wind;

    readonly RainWatch watch;
    RainOver rain = RainOver.None;
    double settledFor = double.NaN;

    public CityPeopleFace() => watch = new RainWatch(weather);

    System.Func<IReadOnlyList<(Vector2 at, Vector2 facing)>, RainFound> covers;
    volatile RainFound dry;
    volatile RainFound shower;
    Task settling;
    volatile UnderCover under;

    public void Covers(System.Func<IReadOnlyList<(Vector2 at, Vector2 facing)>, RainFound> found) => covers = found;

    public RainFound Rained(out double from, out double until)
    {
        (from, until) = (rain.from, rain.until);
        return shower;
    }

    void Showers(double world)
    {
        if (!CityWardrobe.On || covers == null) return;
        rain = watch.At(centre, world);
        bool rains = rain.Any && rain.from != settledFor;
        if (settling is { IsCompleted: false } || dry != null && !rains) return;
        if (rains) settledFor = rain.from;
        var (c, over, from, mine, find) = (crowd, sky, rain.from, generation, covers);
        settling = LowWork.Run(() =>
        {
            var found = dry ?? find(UnderCover.Stalls(c));
            if (mine != generation) return;
            dry = found;
            if (!rains) return;
            var kept = found.Where(UnderCover.Kept(c, c.Everyone(DayAt(from), HourAt(from), over)));
            var settled = UnderCover.Settle(c, found.spots, from, (p, w) => c.Of(p, DayAt(w), HourAt(w), over));
            if (mine == generation) (under, shower) = (settled, kept);
        });
        settling.ContinueWith(t =>
        {
            if (t.Exception == null) return;
            said = "the rain failed: " + t.Exception.InnerException?.Message;
            covers = null;
        });
    }

    CityFigure Rained(CrowdFigure f, double world)
    {
        var stage = under?.Now(ref f, world, rain.until) ?? RainStage.None;
        var one = Figure(crowd, f);
        (one.under, one.dashes) = (stage == RainStage.Waits, stage == RainStage.Runs);
        one.covers = one.pose == CityPose.Keeping && shower?.Before(one.at) is { } cloth && StallCloth.Moves(cloth.Share(world, rain.from, rain.until));
        return one;
    }

    public IEnumerable<List<CityFigure>> StandingThrough(int day)
    {
        var (own, over) = (crowd, sky);
        for (float hour = FirstOut; own != null && hour <= LastOut; hour += HoursApart)
        {
            var out_ = new List<CityFigure>();
            foreach (var f in own.Everyone(day, hour, over))
                if (f.Shown && f.pose is not (CrowdPose.Walking or CrowdPose.Carrying)) out_.Add(Figure(own, f));
            yield return out_;
        }
    }

    public Folk Folk => crowd?.folk;

    public TownGround Ground => crowd?.town.ground;

    public int DayNow => DayAt(GameClock.World);

    public double World => GameClock.World;
    public float Hour => HourAt(GameClock.World);

    public void Prepare(CityPlan plan, int seed, int key, IReadOnlyList<(Vector2 at, Vector2 facing)> stalls = null, IReadOnlyList<(Vector2 building, Vector2 at, Vector2 front, float width, float depth)> floors = null, IslandShape island = null, Vector2 islandAt = default, SquaresKnown squares = null)
    {
        var drawn = stalls != null ? new List<(Vector2 at, Vector2 facing)>(stalls) : null;
        var rooms = floors != null ? new List<(Vector2 building, Vector2 at, Vector2 front, float width, float depth)>(floors) : null;
        if (making != null || plan == null) return;
        centre = plan.Laid(islandAt);
        var shape = island ?? CityFaces.Islands?.Shape;
        int day = DayAt(GameClock.World);
        int mine = generation;
        var (skies, shift) = (SkySeed, dayShift = ShiftNow);
        prepares = () =>
        {
            var town = TalkTowns.From(seed, key, plan, islandAt);
            if (shape != null) TalkTowns.Land(town, shape);
            if (drawn != null && drawn.Count > 0 && town.ground != null)
            {
                town.ground.stalls.Clear();
                foreach (var (at, facing) in drawn) town.ground.stalls.Add(new TalkThing { at = at, facing = facing });
            }
            SquaresTold.To(town, squares);
            if (rooms != null && town.ground != null) Indoors(town.ground, rooms);
            var folk = new Folk(town);
            LandingWorkTold.To(folk, plan, shape);
            var made = new CityCrowd(folk);
            var over = SkyOf(skies, centre, day, shift);
            made.Day(day, over);
            if (mine != generation) return;
            crowd = made;
            sky = over;
            dayReady = day;
            if (NewSounds.Ears) living = new LivingCity(made, at => shape != null ? Mathf.Max(0f, shape.Height(at, out _, out _)) : 0f) { day = day };
            said = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} people in {1}, the day {2} prepared", folk.people.Count, plan.name, day);
        };
        making = LowWork.Run(prepares);
    }

    System.Action prepares;
    readonly TriedAgain again = new(), dayAgain = new();

    void PreparesAgain()
    {
        if (making is not { IsFaulted: true, Exception: var why }) return;
        said = "failed: " + why.InnerException?.Message;
        if (again.Due(GameClock.RealSeconds, out bool says)) making = LowWork.Run(prepares);
        if (says) Debug.LogException(why);
    }

    bool DayFailed()
    {
        if (dayMaking is not { IsFaulted: true, Exception: var why }) return false;
        bool due = dayAgain.Due(GameClock.RealSeconds, out bool says);
        if (says) Debug.LogException(why);
        return !due;
    }

    LivingCity living;
    bool handed;

    void Hand(int day, float hour)
    {
        if (living == null) return;
        (living.day, living.Hour, living.sky) = (day, hour, sky);
        if (!handed) Living.Laid(living);
        handed = true;
    }

    public void End()
    {
        if (living != null) Living.Gone(living);
        (living, handed) = (null, false);
        generation++;
        making = null;
        dayMaking = null;
        crowd = null;
        dayReady = int.MinValue;
        (under, dry, shower, covers, settledFor, rain) = (null, null, null, null, double.NaN, RainOver.None);
        seen.Clear();
        last.Clear();
        said = "not made";
    }

    public static void Indoors(TownGround g, List<(Vector2 building, Vector2 at, Vector2 front, float width, float depth)> rooms)
    {
        foreach (var (building, at, front, width, depth) in rooms)
        {
            var box = new TalkBox { at = at, front = front, width = width, depth = depth, what = "a room" };
            g.indoors.Add(box);
            foreach (var b in g.buildings)
                if ((b.at - building).sqrMagnitude < 0.25f)
                {
                    b.inside.Add(box);
                    break;
                }
        }
    }

    Vector2 centre;

    int DayAt(double world) => crowd != null ? (int)crowd.folk.talk.Day(world, global::World.Of(centre)) : (int)new TalkSettings().Day(world, global::World.Of(centre));

    public float HourAt(double world)
    {
        var sky = SkyInScene.Handed;
        return sky.Here ? sky.HourAt(world, centre) : new TalkSettings().HourAt(world, global::World.Of(centre));
    }

    bool DayFor(double world, out int day)
    {
        day = DayAt(world);
        if (day == dayReady && Mathf.Abs(dayShift - ShiftNow) < HourMoved)
        {
            dayAgain.Worked();
            return true;
        }
        if (DayFailed()) return false;
        if (dayMaking == null || dayMaking.IsCompleted)
        {
            int want = day;
            var c = crowd;
            int mine = generation;
            var (skies, shift) = (SkySeed, ShiftNow);
            dayMaking = LowWork.Run(() =>
            {
                var over = SkyOf(skies, centre, want, shift);
                c.Day(want, over);
                if (mine != generation) return;
                (sky, dayReady, dayShift) = (over, want, shift);
            });
        }
        return false;
    }

    public int Seen(Vector2 eye, float reach, int most, List<CityFigure> into)
    {
        into.Clear();
        PreparesAgain();
        if (!Ready) return 0;
        double world = GameClock.World;
        if (!DayFor(world, out int day))
        {
            into.AddRange(last);
            return into.Count;
        }
        Hand(day, HourAt(world));
        crowd.Seen(day, HourAt(world), eye, reach, seen, sky, null, most);
        Showers(world);
        foreach (var f in seen) into.Add(Rained(f, world));
        last.Clear();
        last.AddRange(into);
        return into.Count;
    }

    public bool Of(int who, double world, out CityFigure figure)
    {
        figure = default;
        if (!Ready || who < 0 || who >= crowd.folk.people.Count || !DayFor(world, out int day)) return false;
        var f = crowd.Of(crowd.folk.people[who], day, HourAt(world), sky);
        if (!f.Shown) return false;
        figure = Rained(f, world);
        return true;
    }

    static CityFigure Figure(CityCrowd crowd, CrowdFigure f)
    {
        var p = f.who;
        var age = p.age == AgeBand.Child ? CityAge.Child : p.age == AgeBand.Old ? CityAge.Old : CityAge.Grown;
        float u = p.U(Salt), tall = age == CityAge.Child ? Mathf.Lerp(0.95f, 1.35f, u) : age == CityAge.Old ? Mathf.Lerp(1.5f, 1.72f, u) : Mathf.Lerp(1.55f, 1.84f, u);
        return new CityFigure
        {
            who = p.index, trade = p.trade, poor = p.home != null && p.home.poor, at = f.at, heading = f.heading, pace = f.pace, pose = (CityPose)(int)f.pose, thing = f.thing, age = age, tall = tall,
            broad = Mathf.Lerp(0.85f, 1.2f, p.U(Salt + 1)), phase = p.U(Salt + 2), skin = p.U(Salt + 3) < 0.5f ? 0 : 1, cloth = p.U(Salt + 4) < 0.5f ? 0 : 1,
            onBench = f.pose == CrowdPose.Sitting && OnABench(crowd, f.at), cramped = f.pose == CrowdPose.AtWork && !crowd.Free(f.at + f.heading.normalized * WorksAhead),
        };
    }

    static bool OnABench(CityCrowd crowd, Vector2 at)
    {
        var g = crowd.town.ground;
        if (g == null) return false;
        foreach (var b in g.benches)
            if ((b.at - at).sqrMagnitude < 1.2f * 1.2f) return true;
        foreach (var b in g.tableBenches)
            if ((b.at - at).sqrMagnitude < 1.2f * 1.2f) return true;
        return false;
    }
}
