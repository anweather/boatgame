using System.Collections;
using System.Globalization;
using UnityEngine;

// A scripted player walks from the dock's head to the village's new mast, takes it up, carries it back and lets it go on the raft's mast step (the scripted run's 14, and the two-player gust test).
public sealed class MastFetched
{
    const float EyesOver = 1.2f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    readonly Sailor s;
    readonly Boat boat;
    readonly System.Action<string> said;
    readonly System.Func<bool> stop;
    readonly VillageMast mast = VillageMast.Instance;
    readonly Village village = Village.Instance;
    float walked;
    Vector3 last;

    public MastFetched(Sailor s, Boat boat, System.Action<string> said, System.Func<bool> stop)
    {
        this.s = s;
        this.boat = boat;
        this.said = said;
        this.stop = stop;
    }

    public IEnumerator Fetch()
    {
        if (s == null || boat == null || mast == null || village == null) { said("no new mast to fetch"); yield break; }
        var home = IslandPlan.Home(village.seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
        var landward = new Vector3(home.dockFrom.x, village.deck, home.dockFrom.y) + way * 0.6f;
        float began = GameClock.Time;
        s.TestTake(null, Vector2.zero);
        s.TestClose(false);
        s.Strand(village.DockHead + Vector3.up * 0.05f, Mathf.Atan2(-way.x, -way.z) * Mathf.Rad2Deg);
        yield return null;
        last = s.transform.position;
        yield return Walk(() => landward, 0.6f, false, 60f);
        yield return Walk(() => mast.transform.position, 1.3f, false, 30f);
        if (stop()) yield break;
        s.TestLook(() => mast.transform.position);
        yield return new WaitForSeconds(0.6f);
        s.TestClose(true);
        yield return new WaitForSeconds(0.6f);
        if (!mast.HeldHere) { said(string.Format(Inv, "could not take the new mast up ({0:0.0} m from it)", (mast.transform.position - s.transform.position).magnitude)); yield break; }
        float carriedFrom = walked;
        yield return Walk(() => landward, 0.6f, true, 60f);
        yield return Walk(() => boat.Rig.MastFoot, 3.2f, true, 60f);
        if (stop()) yield break;
        s.TestLookAndHold(() => boat.Rig.MastFoot);
        yield return new WaitForSeconds(0.6f);
        s.TestClose(false);
        yield return new WaitForSeconds(0.5f);
        said(string.Format(Inv, "the new mast fetched from the dock's head: walked {0:0} m to it, carried it {1:0} m back to the raft, {2:0} s in all, {3}",
            carriedFrom, walked - carriedFrom, GameClock.Time - began, mast.Used ? "let go on the mast's step" : s.Carrying != 0 ? "still in hand" : "let go but not stepped"));
    }

    IEnumerator Walk(System.Func<Vector3> to, float within, bool holding, float most)
    {
        if (holding) s.TestLookAndHold(() => to() + Vector3.up * EyesOver);
        else s.TestLook(() => to() + Vector3.up * EyesOver);
        s.TestMove(new Vector2(0f, 1f));
        float from = GameClock.Time;
        while (!stop() && GameClock.Time - from < most)
        {
            var d = to() - s.transform.position;
            d.y = 0f;
            walked += Vector3.ProjectOnPlane(s.transform.position - last, Vector3.up).magnitude;
            last = s.transform.position;
            if (d.magnitude < within) break;
            yield return null;
        }
        s.TestMove(Vector2.zero);
    }
}
