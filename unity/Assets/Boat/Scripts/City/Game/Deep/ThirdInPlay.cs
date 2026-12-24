using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The third note in the played world (-the-third-note beside -the-deep; off, and then nothing here is made, loaded, sung or sent, brief 390): a hand closed on nothing under water lies on one's breastbone and hums (ThirdHum), how high goes to the others many times a second, the host decides who is answered (ThirdKeeping) and tells it, and every machine hums the same by the world's own clock (ThirdSung, the ears told by ThirdEar) and shows who it is (ThirdFolk). No key of its own, no mark, no word.
public sealed class ThirdInPlay : MonoBehaviour
{
    public const string Flag = "-the-third-note";
    public const float Hums = 12f, Silent = 1f, TellsNear = 0.5f, TellsFar = 3f, Hears = 90f, TownMadeFrom = 14f, EyeHigh = DeepInWorld.EyeHigh, PaceOver = 0.25f, FistRound = 0.012f;
    public const int Rows = 156;

    public static readonly Vector3 Bone = new(0.03f, -0.37f, -0.08f);

    public static bool On => DeepInWorld.Asked && CommandLine.Has(Flag);

    public static bool BeginsThere => On && CommandLine.BeginsThere(Flag);

    struct Other
    {
        public int hand;
        public float ratio, loud, heard;
        public double since;
    }

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    readonly ThirdHum mine = new();
    readonly Dictionary<int, Other> others = new();
    readonly Dictionary<int, (Vector3 at, float pace)> were = new();
    readonly List<ThirdOne> crew = new();
    DeepInWorld deep;
    ThirdKeeping kept;
    ThirdFolk folk;
    System.Func<float, float> drawn;
    string arrived;
    float nextTell, nextHum;
    bool hummed;

    public ThirdFolk Folk => folk;

    public static ThirdInPlay Begin(DeepInWorld deep, DeepFolkKept people)
    {
        var made = new GameObject("The third note").AddComponent<ThirdInPlay>();
        made.transform.SetParent(deep.transform, false);
        made.deep = deep;
        made.kept = new ThirdKeeping(GameClock.World, Today, made.Night);
        made.folk = new ThirdFolk(people, made.kept);
        return made;
    }

    static int Today => (int)TalkSettings.Default.Day(GameClock.World);

    float Hour => theSky.Here ? theSky.Hour : 12f;

    bool Night => DeepFolk.Night(DeepHours.OfTheClock(Hour));

    void Awake()
    {
        drawn = ratio => kept.Drawn(Shared.Me, ratio);
        Shared.Third.told = text => arrived = text;
        Shared.Third.heard = Heard;
        CarriedElse.Now.Holds(Grip);
        MenuRows.Place(Rows, true, add =>
        {
            if (this == null || LandCrew.Mine is not { } me) return;
            add("The third note: to the child", () => ToTheChild(me, deep.Lies));
            if (Shared.Keeper && theSky.Here) add("The third note: the hour the lamps are fed", () => theSky.ShiftHour(Mathf.Repeat(DeepHearing.TownAt - 0.05f - Hour, 24f)));
        });
    }

    public static void ToTheChild(ILandCrew me, DeepTurned lies) => me.Strand(lies.World(ThirdKeeping.Begins) - Vector3.up * EyeHigh, Faces);

    static float Faces
    {
        get
        {
            var to = DeepTurned.Way(ThirdKeeping.Stations[0] - ThirdKeeping.Begins);
            return Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
        }
    }

    void OnDestroy()
    {
        Shared.Third.told = null;
        Shared.Third.heard = null;
        CarriedElse.Now.Lets(Grip);
        ThirdEar.Now.Silent();
    }

    void Heard(int who, int hand, float ratio, float loud, double since) => others[who] = new Other { hand = hand, ratio = ratio, loud = loud, since = since, heard = GameClock.RealFrameTime };

    static bool Sounds(in Other o) => o.loud > ThirdHum.Heard && GameClock.RealFrameTime - o.heard < Silent;

    void Update()
    {
        using var cost = Cost.Of("ThirdInPlay.Update");
        var cam = Camera.main;
        if (cam == null) return;
        float dt = GameClock.StepAtMost(0.1f);
        var ear = deep.Lies.Own(cam.transform.position);
        Hand(cam, dt);
        Crew(ear, dt);
        if (arrived != null && Shared.Crew && !kept.Read(arrived)) Debug.LogError("THIRD what the host told would not read: " + arrived);
        arrived = null;
        kept.Step(dt, GameClock.World, Today, Night, ThirdKeeping.TownSince(Hour, Pace.HourSeconds), Shared.Keeper, crew);
        Tell();
        Sound(cam, ear);
    }

    void Hand(Camera cam, float dt)
    {
        var s = LandCrew.Mine;
        bool under = s != null && deep.Body != null && deep.Body.Rescue == null && deep.Body.Holds(cam.transform.position) && !deep.Body.Dry, free = s != null && s.HandsEmpty && s.LooseAt == null;
        float up = Mathf.Asin(Mathf.Clamp(cam.transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg;
        bool was = mine.Sounds;
        mine.Step(dt, GameClock.World, s != null && s.HandHeld, s != null && s.Down(0) ? 0 : 1, free, under, up, drawn);
        if (deep.Body != null) deep.Body.hums = mine.Sounds;
        if (mine.Sounds && !was) Debug.Log(string.Format(CultureInfo.InvariantCulture, "THIRD one hums at {0:0.00}: {1}", mine.ratio, kept.Text()));
        if (!Shared.Together || !mine.Sounds && !hummed || mine.Sounds == hummed && !GameClock.Reached(nextHum)) return;
        hummed = mine.Sounds;
        nextHum = GameClock.Next(1f / Hums);
        Shared.Send.ThirdHummed(mine.hand, mine.ratio, mine.Sounds ? mine.loud : 0f, mine.since);
    }

    void Crew(Vector3 ear, float dt)
    {
        crew.Clear();
        if (LandCrew.Mine != null && Near(ear)) Joins(Shared.Me, ear, mine.ratio, mine.loud, mine.since, dt);
        foreach (var c in Crews.Shared)
        {
            if (!Crews.Alive(c) || !c.IsSpawned || c.IsOwner) continue;
            var at = deep.Lies.Own(c.Eyes);
            if (!Near(at)) continue;
            others.TryGetValue(c.Who, out var o);
            Joins(c.Who, at, o.ratio > 0f ? o.ratio : 1f, Sounds(o) ? o.loud : 0f, o.since, dt);
        }
    }

    static bool Near(Vector3 at) => (at - ThirdKeeping.Door).sqrMagnitude < Hears * Hears;

    void Joins(int who, Vector3 at, float ratio, float loud, double since, float dt)
    {
        if (!were.TryGetValue(who, out var was)) was = (at, 9f);
        float pace = was.pace + ((at - was.at).magnitude / Mathf.Max(dt, 1e-3f) - was.pace) * (1f - Mathf.Exp(-dt / PaceOver));
        were[who] = (at, pace);
        crew.Add(new ThirdOne { who = who, at = at, ratio = ratio, loud = loud, since = since, pace = pace });
    }

    void Tell()
    {
        if (!Shared.Together || !Shared.Keeper || !kept.changed && !GameClock.Reached(nextTell)) return;
        if (kept.changed) Debug.Log("THIRD " + kept.Text());
        kept.changed = false;
        nextTell = GameClock.Next(crew.Count > 0 ? TellsNear : TellsFar);
        Shared.Send.ThirdText(kept.Text());
    }

    void Sound(Camera cam, Vector3 ear)
    {
        var v = ThirdEar.Now;
        bool near = Near(ear);
        var right = DeepTurned.Way(cam.transform.right);
        var sung = folk.sung;
        (v.ownRatio, v.ownLoud, v.skull) = (mine.ratio, mine.loud, near ? sung.skull : 0f);
        for (int i = 0; i < ThirdKeeping.Three; i++) v.said[i] = near ? ThirdEar.Of(sung, i, Vector3.Distance(kept.At(i), ear), ThirdEar.Aside(kept.At(i) - ear, right)) : default;
        v.said[ThirdEar.TownThroat] = ThirdEar.OfTown(near ? sung.townHums : 0f);
        int k = ThirdEar.FriendsFrom;
        foreach (var one in crew)
            if (one.who != Shared.Me && k < ThirdEar.Throats) v.said[k++] = ThirdEar.OfFriend(one.ratio, one.loud, Vector3.Distance(one.at, ear), ThirdEar.Aside(one.at - ear, right));
        for (; k < ThirdEar.Throats; k++) (v.said[k].l0, v.said[k].l1, v.said[k].l2) = (0f, 0f, 0f);
        v.townSoon |= near && Hour > TownMadeFrom;
        v.townAt = near && kept.town is { } t ? t : double.MinValue;
    }

    CarriedElse.Grip? Grip(int who, int hand)
    {
        if (who < 0 || who == Shared.Me)
        {
            var cam = Camera.main;
            return mine.Closed && mine.hand == hand && cam != null && LandCrew.Mine is { } me ? OnTheBone(cam.transform.position, me.Yaw, hand) : null;
        }
        if (!others.TryGetValue(who, out var o) || !Sounds(o) || o.hand != hand) return null;
        foreach (var c in Crews.Shared) if (Crews.Alive(c) && c.Who == who) return OnTheBone(c.Eyes, c.LookYaw, hand);
        return null;
    }

    static CarriedElse.Grip OnTheBone(Vector3 eyes, float yaw, int hand)
    {
        var body = Quaternion.Euler(0f, yaw, 0f);
        return new CarriedElse.Grip(eyes + body * new Vector3(hand == 0 ? -Bone.x : Bone.x, Bone.y, Bone.z), body * Vector3.right, FistRound);
    }
}
