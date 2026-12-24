using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

// The second half of the two players' doors (CityDoorsTwo; -city-doors-away): one of them, the host or with -city-doors-away-joiner the crew member, leaves the city until it is let go while the other goes on pushing doors, comes back to it laid and its doors made again, and each says how the doors pushed meanwhile stand, for the two to be set side by side.
public sealed class CityDoorsAway
{
    public const string Flag = "-city-doors-away";
    const string JoinerFlag = "-city-doors-away-joiner";
    const float AwayOff = 6000f, PushesFrom = 30f, PushEvery = 6f, BackAfter = 10f, CheckedAfter = 150f, LookAfter = 10f, PastTheDrop = 500f, OffStep = 250f, High = 20f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    readonly CityHomeDoors homes;
    readonly bool crew;
    readonly string me;
    readonly Sailor s = Sailor.Mine;
    readonly Vector3 quay, stood;
    readonly float yaw;

    public CityDoorsAway(CityHomeDoors homes, bool crew)
    {
        this.homes = homes;
        this.crew = crew;
        me = crew ? "the crew member" : "the host";
        var plan = homes.city.Plan;
        quay = homes.city.World(new Vector3(plan.quayEnd.x, 0f, plan.quayEnd.y));
        stood = s != null ? s.transform.position : quay;
        yaw = homes.city.FacingInland;
    }

    public IEnumerator Play(double from)
    {
        double back = from + PushesFrom + CityDoorsTwo.Pushes * PushEvery + BackAfter;
        yield return CityDoorsTwo.Until(from);
        bool goes = CommandLine.Has(JoinerFlag) ? crew : !crew;
        var meanwhile = new List<int>();
        for (var part = goes ? Leave(back) : PushOn(from, meanwhile); part.MoveNext();) yield return part.Current;
        yield return CityDoorsTwo.Until(back + CheckedAfter);
        var shown = CityIndoorsShown.Instance;
        var said = new StringBuilder();
        foreach (int d in !goes ? meanwhile : shown != null ? shown.TakenKept : new List<int>()) said.Append(' ').Append(d).Append(' ').Append(shown != null && shown.Ready ? CityHomeDoors.Now(shown, d) : "none");
        CityDoorsTwo.Say((crew ? "away check the crew member's:" : "away check the host's:") + said);
    }

    IEnumerator Leave(double back)
    {
        var seaward = homes.city.Plan.seaward;
        float off = OffPastTheDrop(quay, new Vector3(seaward.x, 0f, seaward.y).normalized);
        var far = quay + new Vector3(seaward.x, 0f, seaward.y).normalized * off;
        far.y = SeaInScene.Handed.Level + High;
        if (s != null)
        {
            s.Strand(far, yaw);
            s.Fly(true);
        }
        float gone = GameClock.Time;
        bool looked = false;
        while (CitiesInWorld.Instance != null && CitiesInWorld.Instance.Laid != null && GameClock.World < back)
        {
            if (!looked && GameClock.Time - gone > LookAfter)
            {
                looked = true;
                CityDoorsTwo.Say(AwayLook(s));
            }
            yield return null;
        }
        CityDoorsTwo.Say(CityDoorsTwo.F("away: " + me + " {0:0} m from the quay's end, its city {1}", off, CitiesInWorld.Instance != null && CitiesInWorld.Instance.Laid == null ? CityDoorsTwo.F("let go {0:0.0} s after", GameClock.Time - gone) : "STILL laid"));
        yield return CityDoorsTwo.Until(back);
        if (s != null)
        {
            s.Fly(false);
            s.Strand(stood, yaw);
        }
        float wait = GameClock.Time + CityDoorsTwo.ReadyWithin;
        while (GameClock.Time < wait && !CityHomeDoors.Ready)
        {
            if (s != null && !s.Aboard) s.Strand(stood, yaw);
            yield return null;
        }
        var doors = CityIndoorsShown.Instance;
        CityDoorsTwo.Say("back at " + GameClock.World.ToString("0.0", Inv) + " s of the world: " + me + "'s city " + (doors != null && doors.Ready ? "laid with its doors made again, " + doors.KeptTaken + " doors taken as kept" : "NOT laid again"));
    }

    IEnumerator PushOn(double from, List<int> meanwhile)
    {
        var doors = CityIndoorsShown.Instance;
        for (int i = 0; i < CityDoorsTwo.Pushes && doors != null && doors.Ready; i++)
        {
            yield return CityDoorsTwo.Until(from + PushesFrom + i * PushEvery);
            var free = homes.Free(doors);
            if (free.Count == 0)
            {
                CityDoorsTwo.Say("away: FAILED no shut and unlocked home door left");
                break;
            }
            int d = free[0];
            homes.pushed.Add(d);
            meanwhile.Add(d);
            for (var push = CityHomeDoors.Push(doors, d); push.MoveNext();) yield return push.Current;
            CityDoorsTwo.Say(CityDoorsTwo.F("away push {0}: " + me + " pushed {1}, {2}", i, d, CityHomeDoors.Now(doors, d)));
        }
    }

    static float OffPastTheDrop(Vector3 quay, Vector3 seaward)
    {
        var at = new Vector2(quay.x, quay.z);
        RaisedIsland city = null;
        var isles = Islands.Instance;
        if (isles != null)
            foreach (var b in isles.Raised)
                if (city == null || (b.plan.centre - at).sqrMagnitude < (city.plan.centre - at).sqrMagnitude) city = b;
        float off = AwayOff;
        if (city == null) return off;
        var way = new Vector2(seaward.x, seaward.z);
        while ((city.plan.centre - (at + way * off)).magnitude - city.plan.half < Reach.DropBeyond + PastTheDrop) off += OffStep;
        return off;
    }

    static string AwayLook(Sailor s)
    {
        var eye = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
        var body = s != null ? s.transform.position : Vector3.zero;
        var said = new StringBuilder(string.Format(Inv, "away look: the body at ({0:0}, {1:0}), the eye at ({2:0}, {3:0}); raised:", body.x, body.z, eye.x, eye.z));
        var isles = Islands.Instance;
        if (isles != null)
            foreach (var b in isles.Raised)
                said.AppendFormat(Inv, " ({0:0}, {1:0}) half {2:0}, {3:0} m past its edge;", b.plan.centre.x, b.plan.centre.y, b.plan.half, (b.plan.centre - new Vector2(eye.x, eye.z)).magnitude - b.plan.half);
        said.AppendFormat(Inv, " dropped past {0:0} m", Reach.DropBeyond);
        return said.ToString();
    }
}
