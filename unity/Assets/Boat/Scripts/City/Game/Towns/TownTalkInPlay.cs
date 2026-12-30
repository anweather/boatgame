using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The people of a kept town talking in the played world (-talk, with the town's own switch; without a town nothing here is made): the machine that decides asks a few times a second who a raised hand is meant for, who holds one out and what is said (TownTalking), and tells the others; nobody is spoken with whom one cannot see (Reached); every machine then turns whoever speaks to whoever they speak with (TownFolkShown), hums the line from their mouth and writes it beside their head for the one it is said to.
public sealed class TownTalkInPlay : MonoBehaviour
{
    public const float StepsEvery = 0.2f, SignEvery = 10f, TellsEvery = 3f, Within = 260f, Mouth = 0.86f, SeatedMouth = 0.62f, LongestLate = 30f, SeenWithin = 9f, EyesUp = 1.55f, ShortOf = 0.45f;

    public static bool On => CommandLine.Has(VillageTalk.Flag);

    public static TownTold Told(string key) => key == PeakTold.Told.key ? PeakTold.Told : null;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    TownTold told;
    Folk folk;
    TownTalking talking;
    System.Func<IReadOnlyList<TownFolkShown>> shown;
    System.Func<TalkSign?> held;
    WordsShown words;
    TownStoodOne[] people, reached;
    readonly List<Hearer> hearers = new();
    readonly Queue<TalkSent> arrived = new();
    readonly Dictionary<int, TalkShown.Spoken> said = new();
    readonly Dictionary<int, (int to, bool gives)> turned = new();
    readonly HashSet<int> goes = new();
    readonly Dictionary<int, HumMouth> mouths = new();
    readonly List<(TalkShown.Spoken, float)> written = new();
    readonly List<int> gone = new();
    TownFolkShown last;
    TalkSign sign = TalkSign.Fair;
    Task<TalkSign> reading;
    float next, nextSign, nextTell;

    static SpokenBook Book => SpokenKept.Book;

    public static TownTalkInPlay Begin(Transform town, TownTold told, Folk folk, System.Func<IReadOnlyList<TownFolkShown>> shown, System.Func<TalkSign?> held)
    {
        var go = new GameObject("The town's talk");
        go.transform.SetParent(town, false);
        var talk = go.AddComponent<TownTalkInPlay>();
        (talk.told, talk.folk, talk.shown, talk.held) = (told, folk, shown, held);
        talk.talking = new TownTalking(told, folk, Book);
        talk.people = new TownStoodOne[folk.people.Count];
        talk.reached = new TownStoodOne[folk.people.Count];
        var like = FindObjectsByType<VillagePeople>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (like.Length > 0 && like[0].talkLetters != null) talk.words = new WordsShown(like[0].talkLetters);
        else Debug.LogError("TOWN TALK no letters in the scene: what is said is heard and not read");
        SpokenKept.IsSaved();
        Shared.TalkSaid += talk.Arrived;
        Debug.Log($"TOWN TALK {told.key}: {folk.people.Count} people, {told.day?.parts.Length ?? TownKept.Hours} parts of the day");
        return talk;
    }

    void OnDestroy()
    {
        Shared.TalkSaid -= Arrived;
        if (talking != null && Shared.Keeper && Shared.Together)
            foreach (var s in talking.Open) Send(new TalkSent(s.person, s.to, TalkSent.Ends, TalkSent.AtOnce, false, GameClock.World));
        Hums.TalksTo(this, false);
        words?.Dispose();
    }

    public void Rode()
    {
        if (Shared.Keeper) talking.Did(told.liftDeed, GameClock.World);
    }

    public void Fell()
    {
        if (Shared.Keeper) talking.Did(told.fellDeed, GameClock.World);
    }

    void Arrived((int village, int person, int to, int kind, int about, bool read) s, double at)
    {
        if (s.village == told.village) arrived.Enqueue(new TalkSent(s.person, s.to, s.kind, s.about, s.read, at));
    }

    void Send(TalkSent s) => Shared.Send.Talk(told.village, s.person, s.to, s.kind, s.about, s.read, s.at);

    void Update()
    {
        using var cost = Cost.Of("TownTalkInPlay.Update");
        var eye = Camera.main;
        if (eye == null || shown() is not { Count: > 0 } now) return;
        var eyes = eye.transform.position;
        bool near = (eyes - transform.position - Middle).sqrMagnitude < Within * Within;
        if (!near && turned.Count == 0 && said.Count == 0 && arrived.Count == 0 && !(Shared.Keeper && Shared.Together)) return;
        System.Array.Clear(people, 0, people.Length);
        foreach (var some in now) some.Stands(people);
        if (now[0] != last) Changed(now[0]);
        double world = GameClock.World;
        float t = GameClock.Time;
        if (Shared.Keeper && GameClock.Reached(next))
        {
            next = GameClock.Next(StepsEvery);
            Decide(world, eye.transform.forward);
        }
        while (arrived.Count > 0) Hear(arrived.Dequeue(), world, t);
        Turn(now, eyes, t);
        Hums.TalksTo(this, TalksWith(Shared.Me));
        Write(t, eyes, eye.transform.forward);
    }

    Vector3 Middle => new(told.edges[0].at.x, 0f, told.edges[0].at.z);

    void Changed(TownFolkShown now)
    {
        last = now;
        gone.Clear();
        foreach (int who in turned.Keys)
            if (!people[who].here) gone.Add(who);
        foreach (int who in gone)
        {
            turned.Remove(who);
            said.Remove(who);
        }
    }

    bool TalksWith(int player)
    {
        foreach (var o in turned.Values)
            if (!o.gives && o.to == player) return true;
        return false;
    }

    void Decide(double world, Vector3 looks)
    {
        SpokenKept.TakeLoaded();
        if (arrived.Count == 0) LetsGoOfTheUndecided();
        hearers.Clear();
        if (Crews.Here is { } me) Add(Shared.Me, me.transform.position, looks, me.HandRaised, me.HandHeldOut);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) Add(c.Who, c.Feet, Quaternion.Euler(0f, c.LookYaw, 0f) * Vector3.forward, c.HandRaised, c.HandHeldOut);
        if (BroughtInPlay.Instance != null) BroughtInPlay.Instance.Wanting(told.key == PeakHanging.Key ? FarTown.Peak : FarTown.Hollow, talking.wanting);
        if (hearers.Count == 0 && talking.Open.Count == 0 && talking.Held == null) return;
        Weather(world);
        foreach (var s in talking.Decide(world, Reached(), hearers, sign, transform.position))
        {
            arrived.Enqueue(s);
            if (Shared.Together) Send(s);
        }
        if (talking.Open.Count == 0 || !Shared.Together || !GameClock.Reached(nextTell)) return;
        nextTell = GameClock.Next(TellsEvery);
        foreach (var s in talking.Open) Send(s);
    }

    void LetsGoOfTheUndecided()
    {
        foreach (int who in turned.Keys)
            if (!talking.Opened(who) && talking.Held?.who != who) goes.Add(who);
    }

    TownStoodOne[] Reached()
    {
        System.Array.Copy(people, reached, people.Length);
        foreach (var s in talking.Open) reached[s.person] = people[s.person];
        for (int i = 0; i < reached.Length; i++)
        {
            if (!reached[i].here || turned.ContainsKey(i)) continue;
            bool near = false, seen = false;
            foreach (var h in hearers)
            {
                if (TalkSettings.Apart(h.at, h.high, new Vector2(reached[i].at.x, reached[i].at.z), reached[i].at.y) > SeenWithin) continue;
                near = true;
                seen |= Seen(new Vector3(h.at.x, h.high + EyesUp, h.at.y), MouthAt(i));
            }
            if (near && !seen) reached[i].here = false;
        }
        return reached;
    }

    static bool Seen(Vector3 from, Vector3 to)
    {
        var way = to - from;
        float far = way.magnitude - ShortOf;
        return far <= 0f || !Physics.Raycast(from, way.normalized, far, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    void Weather(double world)
    {
        if (held?.Invoke() is { } so)
        {
            sign = so;
            return;
        }
        if (GameClock.Reached(nextSign) && theSky.Here)
        {
            nextSign = GameClock.Next(SignEvery);
            var (seed, at, settings, pace) = (theSky.Seed, folk.town.centre, told.settings, Pace.Settings);
            float shift = NightWaits.PlansShift(theSky.HourShift);
            reading = Task.Run(() => TalkTowns.SignAt(seed, at, world, settings, pace, shift));
        }
        if (reading is not { IsCompletedSuccessfully: true }) return;
        sign = reading.Result;
        reading = null;
    }

    void Add(int id, Vector3 feet, Vector3 looks, bool raised, bool heldOut)
    {
        if ((feet - transform.position - Middle).sqrMagnitude > Within * Within) return;
        hearers.Add(new Hearer { id = id, at = new Vector2(feet.x, feet.z), high = feet.y, facing = new Vector2(looks.x, looks.z).normalized, waving = raised, handOut = heldOut });
    }

    void Hear(TalkSent s, double world, float t)
    {
        if (s.person < 0 || s.person >= people.Length || !people[s.person].here) return;
        switch (s.kind)
        {
            case TalkSent.Opens or TalkSent.HandOut:
                turned[s.person] = (s.to, s.kind == TalkSent.HandOut);
                goes.Remove(s.person);
                return;
            case TalkSent.HandBack:
                if (turned.TryGetValue(s.person, out var gives) && gives.gives) turned[s.person] = (s.to, false);
                goes.Add(s.person);
                return;
            case TalkSent.Ends:
                goes.Add(s.person);
                return;
        }
        var one = people[s.person];
        var line = s.Said(folk, new Vector2(one.at.x, one.at.z), told.settings);
        if (line == null) return;
        float from = t - (float)System.Math.Max(0.0, System.Math.Min(world - s.at, LongestLate));
        var beats = Murmur.Said(line);
        said[s.person] = new TalkShown.Spoken { person = s.person, to = s.to, line = line, beats = beats, from = from, seconds = Murmur.Seconds(beats), read = s.read && !string.IsNullOrEmpty(line.words) };
        if (!turned.ContainsKey(s.person)) (turned[s.person], _) = ((s.to, false), goes.Add(s.person));
        if (beats.Count == 0) return;
        int who = s.person;
        if (!mouths.TryGetValue(who, out var mouth)) mouths[who] = mouth = TalkHum.MouthOf(folk.people[who], null);
        Hums.Said(TalkHum.Of(line, mouth), () => MouthAt(who), t - from);
    }

    Vector3 MouthAt(int who) => people[who].at + Vector3.up * (people[who].tall * (TownTalking.Upright(people[who].pose) || people[who].walks ? Mouth : SeatedMouth));

    static Vector3? EyesOf(int player, Vector3 mine)
    {
        if (player == Shared.Me) return mine;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && c.Who == player) return c.Eyes;
        return null;
    }

    bool Speaks(int who, float t) => said.TryGetValue(who, out var s) && t < s.from + s.seconds + 0.4f;

    void Turn(IReadOnlyList<TownFolkShown> now, Vector3 mine, float t)
    {
        gone.Clear();
        foreach (var (who, o) in turned)
        {
            if (goes.Contains(who) && !Speaks(who, t) || !people[who].here)
            {
                gone.Add(who);
                continue;
            }
            if (EyesOf(o.to, mine) is not { } eyes) continue;
            var way = eyes - people[who].at;
            foreach (var some in now) some.Turns(who, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, o.gives);
        }
        foreach (int who in gone)
        {
            turned.Remove(who);
            goes.Remove(who);
            foreach (var some in now) some.Turns(who, null, false);
        }
    }

    void Write(float t, Vector3 eyes, Vector3 looks)
    {
        written.Clear();
        gone.Clear();
        foreach (var (who, s) in said)
        {
            float still = TalkShown.StillRead(s, t, turned.ContainsKey(who) && !goes.Contains(who));
            if (still <= 0f) gone.Add(who);
            else if (s.read && s.to == Shared.Me && people[who].here) written.Add((s, still));
        }
        foreach (int who in gone) said.Remove(who);
        words?.Draw(written, t, who => people[who].here ? MouthAt(who) : null, eyes, looks);
    }
}
