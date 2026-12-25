using System.Collections;
using UnityEngine;

// The scripted run's 10: one's own body in the view, each pose a few seconds, looking down and up afoot, running, carrying a log, swimming, hanging on the raft, at her tiller and diving off her; then back on the beach with the raft where she was built.
public sealed class BodyStretch : OwnStretch
{
    readonly Transform cam = Camera.main != null ? Camera.main.transform : null;
    readonly Vector3 up = Vector3.up;
    Vector3 way;

    public BodyStretch(Probe probe) : base(probe, true) { }

    protected override bool Ready => base.Ready && cam != null && c.Begun && !c.Done;

    static float Yaw(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;

    public override IEnumerator Play()
    {
        if (!Ready) yield break;
        way = Vector3.ProjectOnPlane(c.Site - c.Camp, up).normalized;
        probe.Begin("10 the body in the view", Vector3.zero);
        probe.Hurry(2f, 120f);
        foreach (var pose in new[] { Afoot(), CarryingALog(), Swimming(), HangingOnTheRaft(), AtTheTiller() })
            while (pose.MoveNext()) yield return pose.Current;
        probe.Ends();
        s.TestLook(() => null);
        s.TestMove(Vector2.zero);
        s.Strand(c.Camp, s.Yaw);
        c.Place(c.Site + up * 0.15f, Quaternion.LookRotation(way, up));
    }

    IEnumerator Afoot()
    {
        s.Strand(c.Camp, Yaw(way));
        s.TestMove(Vector2.zero);
        s.TestLook(() => cam.position + way * 0.2f - up * 10f);
        yield return new WaitForSeconds(3f);
        s.TestLook(() => cam.position + way * 0.2f + up * 10f);
        yield return new WaitForSeconds(2f);
        s.TestLook(() => cam.position + way * 20f);
        s.TestMove(new Vector2(0f, 1f));
        s.TestRun(true);
        yield return new WaitForSeconds(3f);
        s.TestRun(false);
        s.TestMove(Vector2.zero);
    }

    IEnumerator CarryingALog()
    {
        var log = (Vector3)c.PartPlace(0);
        var toCamp = Vector3.ProjectOnPlane(c.Camp - log, up).normalized;
        var by = log + toCamp * 1.3f;
        s.Strand(new Vector3(by.x, Mathf.Max(log.y, 0f), by.z), Yaw(-toCamp));
        s.TestLook(() => (Vector3)c.PartPlace(0));
        yield return new WaitForSeconds(1f);
        s.TestClose(true);
        yield return new WaitForSeconds(1f);
        var ahead = Vector3.ProjectOnPlane(cam.forward, up).normalized;
        s.TestLookAndHold(() => cam.position + ahead * 0.2f - up * 10f);
        yield return new WaitForSeconds(3f);
        s.TestLook(() => null);
        yield return null;
    }

    IEnumerator Swimming()
    {
        s.Strand(c.Site + way * 25f - up * 1.2f, Yaw(way));
        s.TestLook(() => cam.position + way * 20f);
        s.TestMove(new Vector2(0f, 1f));
        yield return new WaitForSeconds(3f);
        s.TestLook(() => cam.position + way * 10f - up * 10f);
        yield return new WaitForSeconds(3f);
        s.TestLook(() => cam.position + way * 10f + up * 10f);
        yield return new WaitForSeconds(2f);
        s.TestLook(() => cam.position + way * 4f - up * 10f);
        yield return new WaitForSeconds(3f);
        s.TestMove(Vector2.zero);
        s.TestLook(() => null);
    }

    IEnumerator HangingOnTheRaft()
    {
        c.SkipToRaft();
        s.TestLeap(false);
        yield return new WaitForSeconds(2f);
        s.TestHang(false);
        s.TestLookAndHold(() => boat.transform.position + up * 0.4f);
        yield return new WaitForSeconds(3f);
        s.Strand(s.transform.position, s.Yaw);
    }

    IEnumerator AtTheTiller()
    {
        c.SkipToRaft();
        s.TestTake(Grip.Tiller, Vector2.zero);
        s.TestLookAndHold(() => cam.position + boat.transform.forward * 0.2f - up * 10f);
        yield return new WaitForSeconds(2f);
        s.TestLookAndHold(() => cam.position - boat.transform.forward * 10f - boat.transform.right * 4f);
        yield return new WaitForSeconds(2f);
        s.TestLookAndHold(() => cam.position - boat.transform.forward * 10f + boat.transform.right * 4f);
        yield return new WaitForSeconds(2f);
        s.TestTake(null, Vector2.zero);
        s.TestLook(() => null);
        s.TestLeap(true);
        yield return new WaitForSeconds(3f);
    }
}
