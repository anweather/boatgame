using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The castle town's people in the sailing world (#1824; CastleAlive), drawn as the villages' are (VillagePeople) with bodies and moves of its own files (Resources/CastleFolk), only while the town stands on its raised isle: whoever is near is asked where they are, everybody else once in a while. The guards' helmets and the archers' quivers are put on here, an arrow flies as its archer looses, and the day is laid again when a bridge has gone up or come down. The sheep, dogs and hens live (CastleHerd).
public sealed class CastlePeople : VillagePeople
{
    public const float AsksWithin = 175f, AsksEvery = 0.6f, GearTo = 60f;

    public ICastleStands town;
    public CastleBridgesInPlay bridges;

    public sealed class Read
    {
        public Task<PeopleRead> looks;
        public (List<CastlePerson> folk, List<CastleBeast> beasts)? kept;
    }

    Read read;

    float[] asked;
    bool[] near;
    IReadOnlyList<CastleAlive.Shut> shut = new CastleAlive.Shut[0];
    float hour;
    double world;
    readonly List<(int person, CastleTownInWorld.Moves arrow)> arrows = new();

    public CastleAlive Alive { get; private set; }

    public float Seconds { get; private set; }

    public static CastlePeople Begin(ICastleStands town, CastleBridgesInPlay bridges, VillagePeople looks, Read read)
    {
        var go = new GameObject("The castle town's people");
        go.SetActive(false);
        var made = go.AddComponent<CastlePeople>();
        made.Like(looks);
        (made.town, made.bridges, made.read) = (town, bridges, read);
        made.rows = Resources.Load<TextAsset>(CastleCast.Folder + "/people");
        made.bodies = Resources.Load<TextAsset>(CastleCast.Folder + "/bodies");
        made.parts = new TextAsset("");
        made.crowd = Resources.LoadAll<TextAsset>(CastleCast.Folder + "/Far");
        made.whole = Resources.LoadAll<TextAsset>(CastleCast.Folder + "/Near");
        read.kept ??= CastleKept.Read(Resources.Load<TextAsset>(CastleCast.Folder + "/" + CastleKept.File).bytes);
        go.SetActive(true);
        return made;
    }

    protected override bool Wanted => town != null;

    protected override bool IsHome => false;

    protected override bool Weathers => false;

    protected override bool Talks => false;

    protected override bool Away => false;

    protected override bool KeepsAnimals => true;

    protected override bool GetsWet => true;

    protected override Vector2 Middle => town.Isle.centre;

    protected override int Stamp => bridges != null ? bridges.Version : 0;

    protected override Task<PeopleRead> Files() => read.looks ??= ReadOnce();

    protected override IEnumerable<PersonAct> Acts
    {
        get
        {
            var all = new List<PersonAct>(PersonActs.All);
            foreach (var a in ActsAtArms.Rows()) all.Add(PersonActs.Of(a.name));
            return all;
        }
    }

    protected override void Dawns(double world, float hour)
    {
        (this.world, this.hour) = (world, hour);
        shut = bridges != null ? bridges.ShutToday(world, WalkedTime.Clock(hour) * SecondsAnHour) : new CastleAlive.Shut[0];
    }

    static float SecondsAnHour => (float)(PeopleSettings.Default.daySeconds / 24.0);

    protected override LiveVillage Living(int seed, PeopleRows people, IReadOnlyDictionary<string, PersonFrame> frames, int day, DaySky sky, System.Func<Vector2, string> names, HomeStormDue due)
    {
        var plan = town.Isle.Plan;
        return new CastleAlive(seed, read.kept.Value.folk, Middle, people, frames, SecondsAnHour, day, VillageSky.Of(seed, World.Of(Middle), day, TalkSettings.Default, Pace.Settings, BehindNow, ShiftNow), CastleGates.Spans(plan), shut);
    }

    protected override Beasts Keeps(LiveVillage village, int day) => new CastleHerd(read.kept.Value.beasts, town.Isle.Plan.ground.High, Middle, village.life.seed, day, village.secondsAnHour);

    protected override void OnLaid(LiveVillage village)
    {
        Alive = (CastleAlive)village;
        (asked, near) = (new float[Alive.cast.Count], new bool[Alive.cast.Count]);
        for (int k = 0; k < asked.Length; k++) asked[k] = -1e9f;
        arrows.Clear();
        foreach (var m in town.Moving)
        {
            if (m.of.part != CastlePart.Flies) continue;
            int whose = -1;
            float least = 4f;
            for (int k = 0; k < Alive.cast.Count; k++)
                if (Alive.cast[k].act == CastleFolk.Loosing && (Alive.cast[k].at - new Vector2(m.of.at.x, m.of.at.z)).magnitude is var off && off < least) (whose, least) = (k, off);
            if (whose >= 0) arrows.Add((whose, m));
        }
    }

    protected override bool May(int person, float t, Vector3 eye)
    {
        if (asked == null) return false;
        if (Mathf.Abs(t - asked[person]) < AsksEvery) return near[person];
        asked[person] = t - AsksEvery * 0.5f * Seeded.Unit(person, 18280);
        return near[person] = Alive.life.PlaceAt(Alive.life.people[person], t) is { } at && (at - eye).sqrMagnitude < AsksWithin * AsksWithin;
    }

    readonly List<float> about = new();
    readonly List<CrowdLevel> levels = new();

    protected override List<CrowdLevel> LevelsOf(IReadOnlyList<float> far)
    {
        about.Clear();
        levels.Clear();
        foreach (float m in far)
            if (m <= CrowdCost.Shown) about.Add(m);
        var some = CrowdCost.Levels(about, Settings.LowDetail);
        for (int k = 0, n = 0; k < far.Count; k++) levels.Add(far[k] <= CrowdCost.Shown ? some[n++] : CrowdLevel.None);
        return levels;
    }

    protected override void Before(LiveVillage village, float t) => Seconds = t;

    protected override void Also(VillageCrowd drawn)
    {
        var cam = Camera.main;
        if (cam == null || Alive == null) return;
        var eye = cam.transform.position;
        for (int k = 0; k < Everyone.Count; k++)
        {
            var n = Everyone[k];
            if (!n.seen || Alive.cast[k].role is not (CastleRole.Guard or CastleRole.Archer) || (n.at - eye).sqrMagnitude > GearTo * GearTo) continue;
            var pose = PoseOf(k, n);
            var worn = Alive.cast[k].role == CastleRole.Guard ? PersonThing.Kettle : PersonThing.Quiver;
            Put(drawn, worn, n, pose);
            if ((n.at - eye).magnitude < ThingsTo) continue;
            if (n.act.thing != PersonThing.None) Put(drawn, n.act.thing, n, pose);
            if (n.act.other != PersonThing.None) Put(drawn, n.act.other, n, pose);
        }
        foreach (var (person, arrow) in arrows)
        {
            var n = Everyone[person];
            var at = n.seen && n.act != null && n.act.name == CastleFolk.Loosing ? CastlePosed.Flies(arrow.of, Mathf.Repeat(n.actTime / ActsAtArms.LoosesEvery, 1f)) : null;
            if (arrow.on == null) continue;
            if (arrow.on.gameObject.activeSelf != at.HasValue) arrow.on.gameObject.SetActive(at.HasValue);
            if (at is { } flown) CastleTownInWorld.Pose(arrow, flown);
        }
    }

    static void Put(VillageCrowd drawn, PersonThing thing, in LiveNow n, PersonPose pose)
    {
        var (at, turn) = ThingsAtArms.Worn(thing) ? ThingsAtArms.At(thing, pose) : PersonThings.At(thing, pose, n.act, n.act.other == thing);
        drawn.Lies(thing, n.at + n.Turned * at, n.Turned * turn, pose.frame.share);
    }
}
