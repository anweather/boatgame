using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// A scripted player at home and over the islands (-home-try <file>), ScriptedPlayer's with places named as the village's plan has them: s:<across>,<to sea>[,<up>] from the village's middle, h<hut>:<across>,<to the door>[,<up>] over a hut's floor, d:<across>,<out>[,<up>] from the dock's head, v:<east>,<north>[,<up>] over the valley isle's ground, w:<x>,<y>,<z>. at, go, run and look take such a place; stare keeps the look on one, head looks a way (yaw, pitch); folk says where everybody is and what they do; by <who> <metres> <degrees> stands before one of them and looks at their face; takes <kind> <hand> puts the nearest such thing in a hand; arm, hands, bed, jumps, oars, cast <charm> <place>, under, raft and led (RaftLed), cities (CitiesTried), knock, fly and film are deeds, move keeps going till the next move; homes <people> lists the island homes as far as a village of that people, down <x> <z> raises an island and stands on it, among <NearPeople|HomesPeople|home> says whose folk are meant; trace on <name> writes the feet, the eyes, the head's room and the flight's pace of every frame until trace off.
public sealed class HomeTried : ScriptedPlayer
{
    public const string AtHome = "-home-try";
    public const float Deck = HomeVillageSite.DeckUp, GathersFor = 6f;

    StringBuilder trace;
    string traced;
    float traceFrom;
    bool left, right;
    PlayedPad pad;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void BeginAtHome()
    {
        if (SwitchValue.After(AtHome) is { } file && !IsleTried.Follows(file)) new GameObject("Home tried").AddComponent<HomeTried>().file = file;
    }

    protected override Vector3 Corner => Vector3.zero;

    protected override bool Ready => Sailor.Mine != null && VillagePeople.Home.alive != null && Sailor.VillagePlaces.Count > 0;

    string amongst;

    (LiveVillage alive, float t) Among()
    {
        if (amongst != null)
            foreach (var v in FindObjectsByType<VillagePeople>(FindObjectsSortMode.None))
                if (v.GetType().Name == amongst && v.Here.alive != null) return v.Here;
        return amongst == null ? VillagePeople.Home : default;
    }

    static HomeVillagePlan Plan => HomeVillageLaid.PlanOf(IslandPlan.Home(Islands.Instance.seed));

    static Vector3 Over(Vector2 p, float ground, float up) => new(p.x, ground + up, p.y);

    static Vector3 Place(string words)
    {
        int cut = words.IndexOf(':');
        var n = System.Array.ConvertAll(words.Substring(cut + 1).Split(','), N);
        float up = n.Length > 2 ? n[2] : 0f;
        var plan = Plan;
        switch (words[0])
        {
            case 's':
                var p = plan.site.At(n[0], n[1]);
                return Over(p, plan.Ground(p), up);
            case 'h':
                var hut = plan.huts[int.Parse(words.Substring(1, cut - 1))];
                return Over(hut.World(new Vector2(n[0], n[1])), hut.floor, up);
            case 'd':
                return Over(plan.site.DockHead + plan.site.Side * n[0] + plan.site.toSea * n[1], Deck, up);
            case 'v':
                var isle = IslandPlan.Valley(Islands.Instance.seed);
                var there = isle.centre + new Vector2(n[0], n[1]);
                return Over(there, Mathf.Max(isle.Height(there), 0f), up);
            default:
                return new Vector3(n[0], n[1], n[2]);
        }
    }

    static Vector3 Way(float yaw, float pitch) => Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;

    protected override IEnumerator Done(string line, string[] w)
    {
        var s = Sailor.Mine;
        switch (w[0])
        {
            case "at":
                s.Strand(Place(w[1]) + Vector3.up * 0.03f, s.Yaw);
                return Waits(0.1f);
            case "go":
            case "run":
                var to = Place(w[1]);
                return Going(s, new Vector2(to.x, to.z), float.NaN, w[0] == "run", line);
            case "stare":
                var at = Place(w[1]);
                Looks(s, () => at);
                return Waits(0.3f);
            case "head":
                var way = Way(N(w[1]), N(w[2]));
                Looks(s, () => s.view.transform.position + way * 50f);
                return Waits(0.3f);
            case "folk":
                Folk();
                return Waits(0f);
            case "by":
                return By(int.Parse(w[1]), N(w[2]), N(w[3]));
            case "arm":
                s.TestFree(new ArmPoses(PoseOf(w[1]), PoseOf(w[2])));
                return Waits(0.1f);
            case "takes":
                return Takes(s, (LooseKind)System.Enum.Parse(typeof(LooseKind), w[1]), int.Parse(w[2]));
            case "hands":
                (left, right) = (w[1] == "shut", w[2] == "shut");
                s.TestHands(left, right);
                return Waits(0.1f);
            case "bed":
                return Lies(s, int.Parse(w[1]));
            case "oars":
                s.Board(Raft());
                return Rows(s, N(w[1]));
            case "cast":
                return Cast(s, w[1], Place(w[2]));
            case "among":
                amongst = w[1] == "home" ? null : w[1];
                return Waits(0f);
            case "homes":
                HomesOf(w[1]);
                return Waits(0f);
            case "down":
                return Down(s, new Vector2(N(w[1]), N(w[2])));
            default:
                return Told(line, w) ?? RaftLed.Deed(line, w, Say) ?? CitiesTried.Deed(w, Say) ?? base.Done(line, w);
        }
    }

    IEnumerator Told(string line, string[] w)
    {
        var s = Sailor.Mine;
        switch (w[0])
        {
            case "fly":
                s.Fly(w[1] == "on");
                return Waits(0.1f);
            case "pad":
                return (pad ??= PlayedPad.Made(file, Say)).Done(s, w, Raft());
            case "move":
                s.TestRun(w.Length > 3);
                s.TestMove(new Vector2(N(w[1]), N(w[2])));
                return Waits(0f);
            case "knock":
                s.TestKnockDown(KnockedDown.ComesToAfter);
                return Waits(0f);
            case "film":
                return Filmed(w[1], N(w[2]), N(w[3]));
            case "trace":
                Traces(w);
                return Waits(0f);
            case "isles":
                Isles(s, N(w[1]));
                return Waits(0f);
            case "huts":
                Huts();
                return Waits(0f);
            default:
                return null;
        }
    }

    static FreePose PoseOf(string word) => word switch { "above" => FreePose.Above, "ahead" => FreePose.Ahead, "aside" => FreePose.Aside, _ => FreePose.None };

    void Looks(Sailor s, System.Func<Vector3?> where)
    {
        s.TestLook(where);
        s.TestHands(left, right);
    }

    static IEnumerator Waits(float seconds)
    {
        yield return GameClock.WaitReal(seconds);
    }

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    void Folk()
    {
        var (alive, t) = Among();
        if (alive == null)
        {
            Say("no " + amongst + " here");
            return;
        }
        int abed = 0, up = 0, gone = 0;
        foreach (var p in alive.life.people)
        {
            var n = alive.life.Now(p, t);
            if (!n.seen) gone++;
            else if (n.Abed) abed++;
            else up++;
            Say(string.Format(CultureInfo.InvariantCulture, "FOLK {0} {1}: {2} at {3:0.0} {4:0.00} {5:0.0} turned {6:0}, {7}", p.index, p.name, !n.seen ? "gone" : n.Abed ? "abed" : n.walks ? "walking" : "at " + n.stay?.post?.place, n.at.x, n.at.y, n.at.z, n.turn, n.act?.name));
        }
        Say($"FOLK {abed} abed, {up} up, {gone} not to be seen; drawn {Shown()}");
    }

    static string Shown()
    {
        string all = "";
        foreach (var v in FindObjectsByType<VillagePeople>(FindObjectsSortMode.None)) all += $"{v.GetType().Name} {v.shownWhole} whole, {v.shownBaked} baked, {v.shownPlain} plain; ";
        return all;
    }

    void Isles(Sailor s, float within)
    {
        var here = new Vector2(s.transform.position.x, s.transform.position.z);
        var near = new List<IslandPlan>();
        IslandPlan.Near(Islands.Instance.seed, here, within, near);
        foreach (var i in near) Say(string.Format(CultureInfo.InvariantCulture, "ISLE {0} at {1:0} {2:0}, {3:0} m round, {4:0} m high, {5:0} m off{6}", i.kind, i.centre.x, i.centre.y, i.radius, i.peak, (i.centre - here).magnitude, i.Broken ? ", broken cliffs" : ""));
    }

    void Huts()
    {
        var plan = Plan;
        foreach (var h in plan.huts) Say(string.Format(CultureInfo.InvariantCulture, "HUT {0} {1}, at s:{2:0.0},{3:0.0} door to {4:0}, foot {5}", h.index, h, plan.site.Local(h.at).x, plan.site.Local(h.at).y, h.doorTo, h.Local(h.stepFoot)));
        foreach (var o in plan.pieces) Say(string.Format(CultureInfo.InvariantCulture, "PIECE {0} s:{1:0.0},{2:0.0}", o.kind, plan.site.Local(o.at).x, plan.site.Local(o.at).y));
        foreach (var o in plan.shore) Say(string.Format(CultureInfo.InvariantCulture, "SHORE {0} s:{1:0.0},{2:0.0}", o.name, plan.site.Local(o.at).x, plan.site.Local(o.at).y));
        foreach (var o in plan.things)
            if (o.kind == ThingKind.SleepingMat) Say(string.Format(CultureInfo.InvariantCulture, "MAT in {0} {1}", o.hut, plan.huts[o.hut].Local(o.at)));
        foreach (var h in plan.huts)
            foreach (var l in LaddersLaid.Near(new Vector3(h.at.x, h.floor, h.at.y))) Say("LADDER from " + l.foot.ToString("F2") + " to " + l.head.ToString("F2"));
        Say("the middle is " + plan.site.middle.ToString("F1") + ", the sea to " + plan.site.Facing.ToString("F0") + ", the dock's head " + plan.site.DockHead.ToString("F1"));
    }

    IEnumerator By(int who, float metres, float degrees)
    {
        var s = Sailor.Mine;
        var (alive, t) = Among();
        if (alive == null)
        {
            Say("no " + amongst + " here");
            yield break;
        }
        LivePerson p = alive.life.people[who];
        var n = alive.life.Now(p, t);
        var face = alive.life.Middle(p, n);
        var way = Quaternion.Euler(0f, n.turn + degrees, 0f) * Vector3.forward;
        s.Strand(new Vector3(face.x, n.at.y + 0.03f, face.z) + way * metres, n.turn + degrees + 180f);
        s.TestLook(() => alive.life.Middle(p, alive.life.Now(p, Among().t)));
        Say(p.name + (n.Abed ? " abed" : "") + " is looked at");
        yield return GameClock.WaitReal(1.5f);
    }

    static IEnumerator Down(Sailor s, Vector2 at)
    {
        s.Fly(true);
        s.Strand(new Vector3(at.x, 90f, at.y), 0f);
        yield return GameClock.WaitReal(12f);
        float ground = Physics.Raycast(new Vector3(at.x, 400f, at.y), Vector3.down, out var hit, 600f) ? hit.point.y : 1f;
        s.Fly(false);
        s.Strand(new Vector3(at.x, ground + 0.1f, at.y), 0f);
        yield return GameClock.WaitReal(1f);
    }

    void HomesOf(string people)
    {
        int seed = Islands.Instance.seed;
        var all = new List<PlacedIsland>(IslandHomes.World(seed).placed);
        all.Sort((a, b) => a.centre.sqrMagnitude.CompareTo(b.centre.sqrMagnitude));
        for (int k = 0; k < Mathf.Min(all.Count, 150); k++)
            if (HomesOn(seed, all[k], people)) return;
    }

    bool HomesOn(int seed, PlacedIsland p, string people)
    {
        bool found = false;
        foreach (var h in IslandHomes.On(seed, p))
        {
            var at = p.centre + h.site.at;
            Say(string.Format(CultureInfo.InvariantCulture, "HOMES {0}, {1} {2}, at {3:0} {4:0}", h.Said, h.people, h.kind, at.x, at.y));
            found |= h.people == people && h.kind == HomesKind.Village;
        }
        return found;
    }

    IEnumerator Lies(Sailor s, int hut)
    {
        foreach (var p in Sailor.VillagePlaces)
        {
            if (p.kind != RestingPlaces.Kind.Bed || p.hut != hut) continue;
            s.Strand(p.at + p.Along * 0.7f, 0f);
            var at = p.at;
            s.TestLook(() => at);
            yield return GameClock.WaitReal(0.6f);
            s.TestLookAndHold(() => at);
            yield return GameClock.WaitReal(0.3f);
            s.TestLook(null);
            Say(s.Lies ? "lies down" : "does NOT lie down");
            if (s.Lies) yield break;
        }
    }

    IEnumerator Takes(Sailor s, LooseKind kind, int hand)
    {
        Loose near = null;
        foreach (var x in LooseThings.Instance.All)
            if (x != null && x.Kind == kind && x.State != LooseState.Used && x.gameObject.activeInHierarchy && (near == null || (x.transform.position - s.transform.position).sqrMagnitude < (near.transform.position - s.transform.position).sqrMagnitude)) near = x;
        if (near == null)
        {
            Say("no " + kind + " lies anywhere");
            yield break;
        }
        var at = near.transform.position;
        Say(kind + " lies at " + at.ToString("F1"));
        Looks(s, () => at);
        yield return GameClock.WaitReal(0.5f);
        (left, right) = (!near.OneHanded || hand == 0, !near.OneHanded || hand == 1);
        s.TestHands(left, right);
        LooseThings.Instance.TakeInHand(near, near.OneHanded ? hand : -1);
    }

    IEnumerator Rows(Sailor s, float seconds)
    {
        yield return GameClock.WaitReal(0.5f);
        Say(s.TestTakeTheOars() ? "has the oars" : "has NO oars");
        s.TestMove(new Vector2(0f, 1f));
        yield return GameClock.WaitReal(seconds);
        s.TestMove(Vector2.zero);
    }

    IEnumerator Cast(Sailor s, string kind, Vector3 at)
    {
        var charm = SpellCharm.InHand(1, kind);
        s.TestLook(() => at);
        yield return GameClock.WaitReal(2f);
        s.TestHands(true, false);
        float from = GameClock.RealSeconds;
        while (charm.Gathered < CharmCasting.GatherSeconds + 0.15f && GameClock.RealSeconds - from < GathersFor) yield return null;
        s.TestHands(false, false);
        Say("the " + kind + " is let go");
    }

    IEnumerator Filmed(string name, float seconds, float rate)
    {
        int count = Mathf.RoundToInt(seconds * rate);
        float from = GameClock.RealSeconds;
        var end = new WaitForEndOfFrame();
        for (int k = 0; k < count; k++)
        {
            while (GameClock.RealSeconds - from < k / rate) yield return null;
            yield return end;
            var picture = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(file), $"{name}-{k:000}.jpg"), picture.EncodeToJPG(92));
            Destroy(picture);
        }
        Say("film " + name);
    }

    void Traces(string[] w)
    {
        if (w[1] == "on")
        {
            trace = new StringBuilder("t,x,y,z,eye,pitch,room,air,pace,ladder\n");
            (traced, traceFrom) = (w[2], GameClock.RealSeconds);
            return;
        }
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(file), traced + ".csv"), trace.ToString());
        trace = null;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("HomeTried.LateUpdate");
        if (trace == null) return;
        var s = Sailor.Mine;
        var at = s.transform.position;
        var eye = s.view.transform;
        trace.AppendFormat(CultureInfo.InvariantCulture, "{0:0.000},{1:0.000},{2:0.000},{3:0.000},{4:0.000},{5:0.0},{6:0.00},{7},{8:0.0},{9}\n", GameClock.RealSeconds - traceFrom, at.x, at.y, at.z, eye.position.y - at.y, eye.eulerAngles.x, Mathf.Min(Overhead.Over(at) - at.y, 9f), s.InAir ? 1 : 0, s.FlightSpeed, s.OnATownLadder ? 1 : 0);
    }
}
