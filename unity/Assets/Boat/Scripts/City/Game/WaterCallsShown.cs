using System.Collections.Generic;
using UnityEngine;

// The calls of a crew mate in the water as this machine has them (#1693, WaterCalls): each machine works them out from what it sees of the swimmer and the nearest boat with somebody aboard, sends nothing, and gives them as everybody's voice is given, a murmur from the mouth that carries as a shout does and the words beside it, which never grow smaller in the picture than can be read (WordsRoom), so they are read at the distance a shout is understood. Only in open water, and only for a boat that is adrift or under way. Put beside the village's people by VillagePeople, whose letters it writes in; it works without them.
public sealed class WaterCallsShown : MonoBehaviour
{
    public const float Looks = 0.25f, Lingers = 1.2f, Carries = 11f;
    const int Voice = 1693;

    [System.NonSerialized] public Material letters;

    sealed class One
    {
        public Person who;
        public HumMouth mouth;
        public TalkShown.Spoken said;
        public float next, since = -1f, adrift, looked = -100f;
        public bool deep;
        public Vector3 at;
    }

    readonly Dictionary<int, One> all = new();
    readonly List<(TalkShown.Spoken said, float shown)> words = new();
    readonly Dictionary<Boat, (Vector3 at, float when, Vector2 going)> went = new();
    WordsShown drawn;
    float nextLook;

    void OnDisable()
    {
        WaterCalls.Calling.Clear();
        drawn?.Dispose();
        drawn = null;
        all.Clear();
    }

    void Update()
    {
        using var cost = Cost.Of("WaterCallsShown.Update");
        if (Crews.Shared.Count < 2 && all.Count == 0) return;
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(Looks);
            Look();
        }
        Draw();
    }

    void Look()
    {
        float now = GameClock.Time;
        foreach (var b in LandFaces.BoatsHere)
        {
            if (b is not Boat boat || LandFaces.Gone(boat) || boat.Stowed) continue;
            var at = boat.transform.position;
            var going = Vector2.zero;
            if (went.TryGetValue(boat, out var was) && now > was.when) going = Vector2.Lerp(was.going, new Vector2(at.x - was.at.x, at.z - was.at.z) / (now - was.when), 0.4f);
            went[boat] = (at, now, going);
        }
        foreach (var c in Crews.Shared)
        {
            if (!Crews.Alive(c) || !c.IsSpawned) continue;
            int who = c.Who;
            if (!c.InWater || Crews.Alive(c.Deck))
            {
                Quiet(who);
                continue;
            }
            Hear(who, c.Eyes, now);
        }
    }

    void Quiet(int who)
    {
        WaterCalls.Calling.Remove(who);
        all.Remove(who);
    }

    void Hear(int who, Vector3 eyes, float now)
    {
        if (!all.TryGetValue(who, out var o)) all[who] = o = Made(who);
        o.at = eyes;
        var boat = Nearest(eyes);
        if (now - o.looked > 1f)
        {
            o.looked = now;
            o.deep = !WashUpPlan.ShallowsNear(WashUp.Seed, new Vector2(eyes.x, eyes.z));
        }
        bool calling = WaterCalls.Calling.Contains(who);
        if (boat == null || !o.deep)
        {
            WaterCalls.Calling.Remove(who);
            o.since = -1f;
            return;
        }
        var seen = Seen(boat, eyes);
        if (!WaterCalls.Calls(calling, WaterCalls.Gap(seen)))
        {
            WaterCalls.Calling.Remove(who);
            o.since = -1f;
            return;
        }
        if (o.since < 0f)
        {
            o.since = now;
            o.next = now + WaterCalls.FirstAfter;
        }
        WaterCalls.Calling.Add(who);
        o.adrift = now - o.since;
        if (now < o.next) return;
        var line = new TalkLine { kind = TalkKind.Greeting, who = o.who, moment = (long)now, words = WaterCalls.Words(WaterCalls.Of(seen), seen) };
        o.next = now + WaterCalls.Next(WashUpPlan.Weariness(o.adrift));
        if (line.words.Length == 0) return;
        var beats = Murmur.Said(line);
        o.said = new TalkShown.Spoken { person = who, line = line, beats = beats, from = now, seconds = Murmur.Seconds(beats), read = true };
        var hum = TalkHum.Of(line, o.mouth);
        hum.carries = Carries;
        Hums.Said(hum, () => o.at);
    }

    static One Made(int who)
    {
        var p = new Person { town = new TalkTown { seed = Voice, place = Voice, voice = "" }, index = who, name = "", trade = "", age = AgeBand.Grown };
        return new One { who = p, mouth = TalkHum.MouthOf(p, null) };
    }

    static Boat Nearest(Vector3 eyes)
    {
        Boat best = null;
        float nearest = WaterCalls.CarriesFor + 20f;
        foreach (var b in LandFaces.BoatsHere)
        {
            if (b is not Boat boat || LandFaces.Gone(boat) || boat.Stowed || boat.Crew.Count == 0 || boat.Afloat.TiedTo != null || boat.Anchor is { Out: > 0f }) continue;
            var d = boat.transform.position - eyes;
            d.y = 0f;
            if (d.magnitude >= nearest) continue;
            nearest = d.magnitude;
            best = boat;
        }
        return best;
    }

    WaterSeen Seen(Boat boat, Vector3 eyes)
    {
        var t = boat.transform;
        var oars = boat.Oars;
        return new WaterSeen
        {
            mate = new Vector2(eyes.x, eyes.z),
            boat = new Vector2(t.position.x, t.position.z),
            forward = new Vector2(t.forward.x, t.forward.z),
            going = went.TryGetValue(boat, out var w) ? w.going : Vector2.zero,
            halfLong = boat.design.length * 0.5f,
            halfWide = boat.design.beam * 0.5f,
            sails = boat.SailOf(0) is { set: > 0.1f },
            oarsPulled = oars != null && Mathf.Abs(oars.port) + Mathf.Abs(oars.starboard) > 0.01f,
            canRow = boat.design.motorPush <= 0f,
        };
    }

    System.Func<int, Vector3?> mouthNow;

    void Draw()
    {
        var cam = Camera.main;
        if (cam == null || letters == null) return;
        words.Clear();
        float now = GameClock.Time;
        var eye = cam.transform.position;
        foreach (var c in Crews.Shared)
        {
            if (!Crews.Alive(c) || !all.TryGetValue(c.Who, out var o)) continue;
            o.at = c.Eyes;
            if (c.IsOwner || o.said == null || (o.at - eye).magnitude > WaterCalls.ReadWithin) continue;
            float left = o.said.from + o.said.seconds + Lingers - now;
            if (left > 0f) words.Add((o.said, Mathf.Clamp01(left / WordsLaid.Fades)));
        }
        if (words.Count == 0 && drawn == null) return;
        drawn ??= new WordsShown(letters);
        drawn.Draw(words, now, mouthNow ??= who => all.TryGetValue(who, out var o) ? o.at : (Vector3?)null, eye, cam.transform.forward);
    }
}
