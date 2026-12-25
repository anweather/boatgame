using System.Collections.Generic;
using UnityEngine;

// The talks of the village as one machine shows them (#1567), from nothing but what the host sent (TalkSent): who has stopped (LivePause: a walker slows to a stand and goes on after), turned to the player, does what with body and face while a line is out and between lines, how loud their mouth is by the murmur's own beats, whose voice is to begin, and the words for the one player they are said to; somebody waved at from further off stops, turns and hails back, and goes on; somebody who nods to a look or calls a warning without being talked to does it where they are and in the middle of what they do. Somebody at a work that cannot stop (a pot, fish on the fire, the loom, anything done sitting) keeps their hands at it the whole talk and turns only the head, looking up with a nod (Nods), while fruit, a broom or a hammer waits; somebody laden stands with their load, their feet together; a sleeper hums and sleeps on. Somebody a raft leaves with (LiveVillage.KeepsTheClock) stops for nobody: on their way or afloat they go on and answer over the shoulder. Who asks something from their own hand, or pays for it, holds the hand out open while the talk lasts, whatever they were at.
public sealed class TalkShown
{
    public const float TurnRate = 200f, Changes = 0.45f, GlanceLeast = 1.7f, WayShare = 0.45f, LooksThere = 0.8f, HailsFor = 2.2f, NodsAfter = 0.5f, NodsFor = 1.1f, NodsDeep = 0.45f;
    public const string HoldingOut = "holding it out";
    const int Phases = 24;

    public sealed class Spoken
    {
        public int person, to;
        public TalkLine line;
        public List<MurmurBeat> beats;
        public List<VoiceBeat> mouth;
        public float from, seconds;
        public bool read;
        public Vector2? toward;
        public SpecialMoment moment;
        public bool shows;
    }

    public sealed class Voiced
    {
        public int person;
        public HumLine hum;
        public float from;
    }

    sealed class One
    {
        public readonly LivePause pause = new(), glance = new();
        public int to = -1;
        public Spoken said, before;
        public PersonAct act, was, kept;
        public float keptFrom;
        public bool chosen, offers;
        public string wanted;
        public float actFrom, wasFrom, wantedFrom, changed = -100f, turned = float.NaN;
    }

    public readonly LiveVillage alive;
    public System.Func<int, float, float> Held = (_, t) => t;
    readonly PersonActing acting;
    readonly HumMouth[] mouths;
    readonly One[] all;
    readonly List<Voiced> begins = new();
    readonly Dictionary<PersonAct, float> together = new();

    public TalkShown(LiveVillage alive, PersonActing acting)
    {
        this.alive = alive;
        this.acting = acting;
        all = new One[alive.life.people.Count];
        mouths = new HumMouth[all.Length];
        for (int i = 0; i < all.Length; i++)
        {
            all[i] = new One();
            mouths[i] = TalkHum.MouthOf(alive.Folk.people[i], alive.life.people[i].row);
        }
    }

    public System.Func<int, Ask> Asked;

    public bool Offers(int person) => all[person].to >= 0 && (all[person].offers || Pays(person));

    public bool Pays(int person) => all[person].to >= 0 && Asked?.Invoke(person) is { state: AskState.Done };

    public static bool HandsBusy(LiveNow n) => !n.seen || Laden(n.act) || !Upright(n) && Resting(n.act.posture) is not (Posture.Seat or Posture.Floor);

    static Posture Resting(Posture p) => p == Posture.Own ? Posture.Seat : p;

    public HumMouth MouthOf(int person) => mouths[person];

    public bool Talks(int person) => all[person].to >= 0;

    public int TalksTo(int person) => all[person].to;

    public int SpeaksTo(int person, float t) => Speaking(person, t) ? all[person].to >= 0 ? all[person].to : all[person].said.to : -1;

    public bool Speaking(int person, float t) => all[person].to >= 0 || all[person].glance.Open(t) > 0f || all[person].said is { } s && t < s.from + s.seconds + 0.2f;

    public Spoken SaidBy(int person) => all[person].said;

    public void Heard(TalkSent s, float t, TalkSettings settings = null)
    {
        if (s.person < 0 || s.person >= all.Length) return;
        var o = all[s.person];
        switch (s.kind)
        {
            case TalkSent.Opens:
                if (o.to == s.to) return;
                o.to = s.to;
                o.chosen = false;
                o.pause.Begin(t);
                return;
            case TalkSent.Ends:
                o.to = -1;
                o.offers = false;
                o.pause.End(s.about == TalkSent.AtOnce || o.said == null ? t : Mathf.Max(t, o.said.from + o.said.seconds + 0.2f));
                return;
            case TalkSent.Stirs:
                begins.Add(new Voiced { person = s.person, from = t, hum = Sleepy(s.person, (int)(s.at % 100003)) });
                return;
        }
        var here = Now(s.person, t, null);
        var line = s.Said(alive.Folk, new Vector2(here.at.x, here.at.z), settings ?? TalkSettings.InPlay, Asked);
        if (s.kind == (int)TalkKind.Ask) o.offers = true;
        if (s.kind is (int)TalkKind.Taken or (int)TalkKind.Refused) o.offers = false;
        if (line == null) return;
        var beats = Murmur.Said(line);
        o.before = o.said;
        o.said = new Spoken { person = s.person, to = s.to, line = line, beats = beats, mouth = TalkHum.Mouthed(beats), from = t, seconds = Murmur.Seconds(beats), read = s.read && line.words.Length > 0, toward = Toward(line, s), moment = SpecialMoments.Of(line.kind), shows = line.kind == TalkKind.Shore };
        bool astray = o.said is { shows: true, toward: { } far } && !Upright(here) && Mathf.Abs(Mathf.DeltaAngle(here.turn + ShowsTheWay.ArmOff(acting, alive.life.people[s.person].frame), Mathf.Atan2(far.x - here.at.x, far.y - here.at.z) * Mathf.Rad2Deg)) > ShowsTheWay.Astray;
        Does(o, astray ? "talking" : ActOf(line.kind), t);
        if (o.to < 0 && line.kind == TalkKind.Greeting)
        {
            if (Upright(here)) Does(o, "hailing", t);
            o.chosen = false;
            o.pause.Begin(t);
            o.pause.End(t + Mathf.Max(HailsFor, o.said.seconds + 0.2f));
        }
        else if (o.to < 0 && line.kind != TalkKind.LeaveTaking && line.kind != TalkKind.Reason || s.to >= KnownHere.Neighbour)
        {
            o.chosen = false;
            o.glance.Begin(t);
            o.glance.End(t + Mathf.Max(GlanceLeast, o.said.seconds + 0.2f));
        }
        if (beats.Count > 0) begins.Add(new Voiced { person = s.person, from = t, hum = TalkHum.Of(line, mouths[s.person]) });
    }

    public void Aside(int person, string words, float t, int to)
    {
        var o = all[person];
        if (o.to >= 0) return;
        var line = new TalkLine { kind = TalkKind.Reason, who = alive.Folk.people[person], words = words, moment = (long)t };
        var beats = Murmur.Said(line);
        o.before = o.said;
        o.said = new Spoken { person = person, to = to, line = line, beats = beats, mouth = TalkHum.Mouthed(beats), from = t, seconds = Murmur.Seconds(beats), read = true };
        if (beats.Count > 0) begins.Add(new Voiced { person = person, from = t, hum = TalkHum.Of(line, mouths[person]) });
    }

    Vector2? Toward(TalkLine line, TalkSent s)
    {
        var town = line.who.town;
        if (line.kind == TalkKind.Way && s.about >= 0 && s.about < town.spots.Count) return town.spots[s.about].at;
        if (line.kind == TalkKind.Shore && KnownHere.Numbered?.Invoke(s.about) is { } told) return town.centre + KnownHere.Way(told);
        if (line.kind == TalkKind.WayFar && s.about >= 0 && s.about < town.neighbours.Count) return town.centre + town.neighbours[s.about].offset;
        return null;
    }

    HumLine Sleepy(int person, int moment) => new()
    {
        mouth = mouths[person],
        moment = moment,
        notes = new[] { new HumNote(0.1f, 0.34f, -3f, 0.22f, false, false, 'm', '.'), new HumNote(0.5f, 0.55f, -4.5f, 0.16f, false, true, 'm', '.') },
    };

    public List<Voiced> Begun()
    {
        var some = new List<Voiced>(begins);
        begins.Clear();
        return some;
    }

    public static string ActOf(TalkKind kind) => kind switch
    {
        TalkKind.Greeting or TalkKind.LeaveTaking or TalkKind.First => "greeting",
        TalkKind.Nod or TalkKind.Yes => "nodding",
        TalkKind.No => "telling them no",
        TalkKind.Thanks or TalkKind.Done => "thanking",
        TalkKind.Unknown => "shrugging",
        TalkKind.Weather => "pointing up",
        TalkKind.Way or TalkKind.WayFar or TalkKind.Shore => "pointing the way",
        _ => "talking",
    };

    static string Waits(Posture p) => p switch { Posture.Seat => "hands on the knees", Posture.Floor => "hands in the lap", _ => "listening" };

    static bool Upright(LiveNow n) => n.walks || n.act.posture == Posture.Stand || n.act.posture == Posture.Go || n.act.posture == Posture.Own && n.act.movesSeat < 0f;

    public static bool KeepsAt(PersonAct a) => a.atWork && (a.posture is not (Posture.Stand or Posture.Own) || a.posture == Posture.Own && a.movesSeat >= 0f || VillageLife.Does(a) is "stirring a pot" or "weaving at the loom" or "hauling");

    static bool Laden(PersonAct a) => a.posture == Posture.Go && a.thing != PersonThing.None;

    public static TalkMood MoodOf(LiveNow n, bool child, bool wet)
    {
        if (!n.seen) return TalkMood.Away;
        if (wet && n.walks) return TalkMood.Hurrying;
        if (n.Abed || VillageLife.Does(n.act) == "dozing") return TalkMood.Asleep;
        if (child) return TalkMood.Child;
        if (Laden(n.act)) return TalkMood.Laden;
        return KeepsAt(n.act) ? TalkMood.Working : TalkMood.Free;
    }

    void Does(One o, string name, float t)
    {
        o.wanted = name;
        o.wantedFrom = t;
    }

    public float Voice(int person, float t)
    {
        var s = all[person].said;
        return s == null || t > s.from + s.seconds + 0.1f ? 0f : MurmurVoice.Loud(s.mouth, t - s.from);
    }

    public LiveNow Now(int person, float t, Vector3? eyes, float dt = 0f)
    {
        var o = all[person];
        var p = alive.life.people[person];
        bool clocks = alive.KeepsTheClock(person);
        var n = alive.life.Now(p, Held(person, clocks ? t : o.pause.Own(t)));
        float glance = o.glance.Open(t), open = Mathf.Max(o.pause.Open(t), n.walks ? 0f : glance), turned = o.pause.Turned(t);
        if (glance > 0f && n.seen && n.walks && turned <= 0f && eyes is { } seen) n.looks = Nods(o, seen, n.at, t);
        if (!n.seen || open <= 0f && turned <= 0f)
        {
            o.turned = float.NaN;
            o.act = o.was = null;
            if (t > o.wantedFrom) o.wanted = null;
            return n;
        }
        if (clocks && (n.stay == null || n.stay.Walks))
        {
            GoesOn(o, ref n, eyes, turned, dt);
            n.speaks = Voice(person, t) > 0f;
            return n;
        }
        if (!o.chosen)
        {
            o.chosen = true;
            o.kept = KeepsAt(n.act) ? n.act : null;
            o.keptFrom = t - n.actTime;
        }
        bool offers = Offers(person);
        bool upright = Upright(n), works = o.kept != null && !offers, laden = Laden(n.act);
        float own = n.turn;
        if (eyes is { } e)
        {
            n.looks = works || laden ? Nods(o, e, n.at, t) : e;
            if (upright && !works)
            {
                var way = new Vector2(e.x - n.at.x, e.z - n.at.z);
                float off = 0f;
                if (o.said?.toward is { } place && t < o.said.from + o.said.seconds)
                {
                    way = Vector2.Lerp(way.normalized, (place - new Vector2(n.at.x, n.at.z)).normalized, o.said.shows ? 1f : WayShare);
                    if (o.said.shows) off = -ShowsTheWay.ArmOff(acting, p.frame);
                }
                Turn(o, ref n, own, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg + off, turned, dt);
            }
            if (o.said is { shows: true, toward: { } shore } && t < o.said.from + o.said.seconds * LooksThere) n.looks = ShowsTheWay.Horizon(n.at, shore);
        }
        else if (!float.IsNaN(o.turned) && !works) n.turn = Mathf.LerpAngle(own, o.turned, turned);
        n.speaks = Voice(person, t) > 0f;
        if (open <= 0f) return n;
        if (works)
        {
            if (n.act == o.kept) return n;
            n.was = n.act;
            n.wasTime = n.actTime;
            n.wasSeat = n.seat;
            n.act = o.kept;
            n.actTime = t - o.keptFrom;
            n.share = open;
            return n;
        }
        if (laden)
        {
            Stands(ref n, open);
            return n;
        }
        var posture = upright ? Posture.Stand : n.act.posture == Posture.Own ? Posture.Seat : n.act.posture;
        if (posture is not (Posture.Stand or Posture.Seat or Posture.Floor)) return n;
        Acts(o, ref n, posture, t, open, offers);
        return n;
    }

    static Vector3 Nods(One o, Vector3 eyes, Vector3 at, float t)
    {
        if (o.said is not { line: { kind: TalkKind.Nod or TalkKind.Greeting } } s) return eyes;
        float u = (t - s.from - NodsAfter) / NodsFor;
        if (u <= 0f || u >= 1f) return eyes;
        return eyes + Vector3.down * ((0.5f - 0.5f * Mathf.Cos(u * 4f * Mathf.PI)) * NodsDeep * new Vector2(eyes.x - at.x, eyes.z - at.z).magnitude);
    }

    static void GoesOn(One o, ref LiveNow n, Vector3? eyes, float turned, float dt)
    {
        if (eyes != null) n.looks = eyes;
        o.act = o.was = null;
        if (!float.IsNaN(o.turned)) Turn(o, ref n, n.turn, n.turn, turned, dt);
    }

    float handUpAt = float.NaN;

    public void HoldsAHandUp(ref LiveNow n, Vector3 eyes)
    {
        var act = VillageLife.ActFor("hailing", Posture.Stand);
        if (act == null) return;
        if (float.IsNaN(handUpAt)) handUpAt = Highest(act);
        n.turn = Mathf.Atan2(eyes.x - n.at.x, eyes.z - n.at.z) * Mathf.Rad2Deg;
        n.looks = eyes;
        n.act = act;
        n.actTime = handUpAt;
        n.share = 1f;
    }

    float Highest(PersonAct act)
    {
        float most = float.NegativeInfinity, at = 0f, seconds = acting.SecondsOf(act);
        var pose = new PersonPose(alive.life.people[0].frame);
        for (int k = 0; k < Phases; k++)
        {
            acting.Lay(pose, act, seconds * k / Phases, 0f);
            float high = Mathf.Max(pose.at[PersonBones.Hand(0)].y, pose.at[PersonBones.Hand(1)].y);
            if (high <= most) continue;
            most = high;
            at = seconds * k / Phases;
        }
        return at;
    }

    static void Turn(One o, ref LiveNow n, float own, float want, float turned, float dt)
    {
        if (float.IsNaN(o.turned)) o.turned = own;
        float left = Mathf.DeltaAngle(o.turned, want);
        o.turned += Mathf.Clamp(left * (1f - Mathf.Exp(-7f * dt)), -TurnRate * dt, TurnRate * dt);
        n.turn = Mathf.LerpAngle(own, o.turned, turned);
    }

    void Acts(One o, ref LiveNow n, Posture posture, float t, float open, bool offers)
    {
        string name = offers ? HoldingOut : o.wanted ?? Waits(posture);
        bool out_ = o.said != null && t <= o.said.from + o.said.seconds + 0.2f, moves = !offers && VillageLife.ActFor(name, posture) is { } asked && t - o.wantedFrom <= acting.SecondsOf(asked);
        if (!moves && !offers) name = out_ ? "talking" : Waits(posture);
        var want = VillageLife.ActFor(name, posture);
        if (want == null) return;
        if (o.act != want || name == o.wanted && moves && o.actFrom < o.wantedFrom)
        {
            if (o.act != null)
            {
                o.was = o.act;
                o.wasFrom = o.actFrom;
                o.changed = t;
            }
            o.act = want;
            o.actFrom = name == o.wanted && moves ? o.wantedFrom : t;
        }
        var before = n.act;
        float beforeTime = n.actTime;
        n.act = o.act;
        n.actTime = t - o.actFrom;
        n.walks = false;
        if (open < 1f || o.was == null || t - o.changed >= Changes)
        {
            n.was = before;
            n.wasTime = beforeTime;
            n.wasSeat = n.seat;
            n.share = open;
            return;
        }
        n.was = o.was;
        n.wasTime = t - o.wasFrom;
        n.wasSeat = n.seat;
        n.share = PersonTurns.Soft((t - o.changed) / Changes);
    }

    void Stands(ref LiveNow n, float open)
    {
        if (!together.TryGetValue(n.act, out float phase))
        {
            float least = float.PositiveInfinity, seconds = acting.SecondsOf(n.act);
            var pose = new PersonPose(alive.life.people[0].frame);
            for (int k = 0; k < Phases; k++)
            {
                acting.Lay(pose, n.act, seconds * k / Phases, n.seat);
                float apart = Mathf.Abs(pose.at[PersonBones.Foot(0)].z - pose.at[PersonBones.Foot(1)].z) + Mathf.Abs(pose.at[PersonBones.Foot(0)].y - pose.at[PersonBones.Foot(1)].y);
                if (apart >= least) continue;
                least = apart;
                phase = k / (float)Phases;
            }
            together[n.act] = phase;
        }
        float cycle = acting.SecondsOf(n.act), now = n.actTime / cycle, nearest = Mathf.Round(now - phase) + phase;
        n.actTime = Mathf.Lerp(now, nearest, open) * cycle;
    }

    static bool Reads(Spoken s, int me, System.Func<int, bool> overhears) => s.to == me || s.to >= KnownHere.Neighbour && overhears != null && overhears(s.person);

    public static float StillRead(Spoken s, float t, bool goesOn)
    {
        float ends = s.from + WordsLaid.Lasts(s.line.words, s.seconds);
        if (goesOn) ends = Mathf.Max(ends, s.from + s.seconds + 2.5f);
        return Mathf.Clamp01((ends - t) / WordsLaid.Fades);
    }

    public IEnumerable<(Spoken said, float shown)> Words(int me, float t, System.Func<int, bool> overhears = null)
    {
        foreach (var o in all)
        {
            if (o.before is { read: true } b && Reads(b, me, overhears) && o.said != null && t - o.said.from < WordsLaid.Fades) yield return (b, 1f - (t - o.said.from) / WordsLaid.Fades);
            if (o.said is not { read: true } s || !Reads(s, me, overhears)) continue;
            float shown = StillRead(s, t, o.to >= 0);
            if (shown > 0f && t >= s.from) yield return (s, shown);
        }
    }
}
