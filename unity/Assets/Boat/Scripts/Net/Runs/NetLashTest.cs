using System.Globalization;
using System.Text;
using UnityEngine;

// A test of two boats lashed by a guest (B340; tools/make/net.mjs <folder> 230 local lash), on both copies (-net-test-lash; it adds itself). Both aboard the raft off the village. The host lays the first own raft alongside the raft, both stopped, and gives the raft its spare spar; the joiner takes the spar and lets it go looking at the own raft, so the host is asked to lash them. Every 10 s for a minute each copy logs whether they are lashed, the beams and how far the own raft lies from where it was lashed in the raft's frame; then the host swims Away off her, so the joiner's machine runs the craft, and boards her again, so the host's does (B518), each copy logging after each who runs her and whether the own raft rides on the craft's body; then the host saves, has the beams snap, loads, and each logs again. NET LASH lines say each.
public class NetLashTest : NetRun
{
    const double Begin = 24.0, HandedFrom = 72.0, HandedFor = 20.0, Late = 2 * HandedFor + 5.0;
    const float Away = 3000f, DeepUnder = -5f;

    int step, said;
    Vector3 lashedAt;
    bool seen;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (CommandLine.Has("-net-test-lash")) StartAlone<NetLashTest>("Net lash test");
    }

    static Handle Spare(Boat raft)
    {
        foreach (var h in raft.Handles)
            if (h != null && h.grip == Grip.Spar) return h;
        return null;
    }

    void Update()
    {
        using var cost = Cost.Of("NetLashTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        var own = OwnRafts.Instance != null && OwnRafts.Instance.rafts.Length > 0 ? OwnRafts.Instance.rafts[0] : null;
        if (!InSession || s == null || raft == null || own == null) return;
        bool host = Net.IsServer;
        if (HostAlone && step == 0) return;
        double t = GameClock.Now - Begin;
        if (t < 0) return;
        LashThem(t, host, s, raft, own);
    }

    void LashThem(double t, bool host, Sailor s, Boat raft, Boat own)
    {
        if (step == 0)
        {
            if (host)
            {
                raft.Afloat.MakeFast(null, 0f);
                raft.Sail.set = 0f;
                raft.Gear.Spare(true);
                Alongside(raft, own);
                Debug.Log("NET LASH the host lays the own raft alongside and gives the raft its spare spar");
            }
            step = 1;
            return;
        }
        if (step == 1 && t > 4.0)
        {
            if (!host)
            {
                var spar = Spare(raft);
                s.Board(raft, raft.transform.TransformPoint(new Vector3(raft.design.beam * 0.25f, 0f, -0.5f)));
                if (spar != null) s.TestLook(() => spar.transform.position);
                Debug.Log("NET LASH the joiner " + (spar != null ? "reaches for the spare spar" : "finds no spare spar"));
            }
            step = 2;
            return;
        }
        if (step == 2 && t > 5.5)
        {
            if (!host) s.TestHands(true, false);
            else Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LASH the own raft {0:0.0} m from the raft, the raft at {1:0.0} m/s", (own.transform.position - raft.transform.position).magnitude, raft.Body.linearVelocity.magnitude));
            step = 3;
            return;
        }
        if (step == 3 && t > 7.0)
        {
            if (host) Alongside(raft, own);
            if (!host)
            {
                s.TestLook(() => own.GetComponent<Collider>().bounds.center);
                s.TestHands(true, false);
                Debug.Log("NET LASH the joiner holds " + (s.Holding[0] != null ? s.Holding[0].grip.ToString() : "nothing") + " and looks at the own raft");
            }
            step = 4;
            return;
        }
        if (step == 4 && host && t > 7.8) Alongside(raft, own);
        if (step == 4 && t > 8.5)
        {
            LetGoOfTheSpar(host, s, raft, own);
            return;
        }
        WatchTheLashing(t, host, s, raft, own);
    }

    void LetGoOfTheSpar(bool host, Sailor s, Boat raft, Boat own)
    {
        if (!host)
        {
            var eye = Camera.main.transform;
            var hits = Physics.RaycastAll(eye.position, eye.forward, 8f);
            System.Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance));
            var seen = new StringBuilder();
            foreach (var hit in hits) seen.Append(' ').Append(hit.collider.name).Append('@').Append(hit.distance.ToString("0.0", CultureInfo.InvariantCulture)).Append(hit.collider.GetComponentInParent<Boat>() == own ? "(own)" : hit.collider.GetComponentInParent<Boat>() == raft ? "(raft)" : "");
            var held = s.Holding[0];
            var to = own.transform.position - eye.position;
            int solid = 0, all = 0;
            foreach (var c in own.GetComponentsInChildren<Collider>(true)) { all++; if (c.enabled && c.gameObject.activeInHierarchy) solid++; }
            bool straight = Physics.Raycast(eye.position, to.normalized, out var direct, 8f);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LASH the joiner's eye at {0}, looking {1:0} degrees off the own raft, its colliders {2} of {3} on, stowed {4}, a ray straight at it meets {5}", eye.position, Vector3.Angle(eye.forward, to), solid, all, own.Stowed, straight ? direct.collider.name + "@" + direct.distance.ToString("0.0", CultureInfo.InvariantCulture) : "nothing"));
            Debug.Log("NET LASH the joiner's look meets" + seen + "; the spar's boat " + (held != null && held.GetComponentInParent<Boat>() != null ? held.GetComponentInParent<Boat>().name : "none") + ", aboard " + (s.boat != null ? s.boat.name : "nothing"));
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LASH the joiner lets go of the spar looking at the own raft, {0:0.0} m off, holding {1}", (own.transform.position - eye.position).magnitude, s.Holding[0] != null ? s.Holding[0].grip.ToString() : "nothing"));
            s.TestHands(false, false);
        }
        step = 5;
    }

    void WatchTheLashing(double t, bool host, Sailor s, Boat raft, Boat own)
    {
        if (step == 5 && t > 11.0)
        {
            if (!seen && own.LashedTo == raft)
            {
                seen = true;
                lashedAt = raft.transform.InverseTransformPoint(own.transform.position);
            }
            if (t > 11.0 + said * 10.0)
            {
                Say(host, raft, own, "lashed " + said * 10 + " s");
                said++;
            }
            if (said > 6) step = 20;
            return;
        }
        if (step == 20 && t > HandedFrom)
        {
            if (host) Strand(s, raft);
            step = 21;
            return;
        }
        if (step == 21 && t > HandedFrom + HandedFor)
        {
            Say(host, raft, own, "handed to the joiner");
            if (host)
            {
                s.Board(raft, raft.transform.TransformPoint(new Vector3(-raft.design.beam * 0.25f, 0f, 0.5f)));
                Debug.Log("NET LASH the host boards the raft again");
            }
            step = 22;
            return;
        }
        if (step == 22 && t > HandedFrom + 2 * HandedFor)
        {
            Say(host, raft, own, "handed back");
            step = 6;
            return;
        }
        SnapSaveAndLoad(t, host, raft, own);
    }

    void SnapSaveAndLoad(double t, bool host, Boat raft, Boat own)
    {
        if (step == 6 && host)
        {
            var menu = FindFirstObjectByType<PauseMenu>();
            menu.SaveNow();
            Debug.Log("NET LASH the host saves");
            foreach (var b in raft.Lashing.Beams.ToArray()) if (b.other == own) b.Load = b.strength * 2f;
            step = 7;
            return;
        }
        if (step == 6 && !host && t > 85.0 + Late)
        {
            Say(host, raft, own, "after the beams snapped");
            step = 8;
            return;
        }
        if (step == 7 && t > 85.0 + Late)
        {
            Say(host, raft, own, "after the beams snapped");
            FindFirstObjectByType<PauseMenu>().LoadNow();
            Debug.Log("NET LASH the host loads");
            step = 8;
            return;
        }
        if (step == 8 && t > 100.0 + Late)
        {
            seen = false;
            lashedAt = raft.transform.InverseTransformPoint(own.transform.position);
            Say(host, raft, own, "after the load");
            step = 9;
            return;
        }
        if (step == 9 && t > 110.0 + Late)
        {
            Say(host, raft, own, "10 s after the load");
            step = 10;
        }
    }

    static void Strand(Sailor s, Boat raft)
    {
        var plans = new System.Collections.Generic.List<IslandPlan>();
        var from = raft.transform.position;
        for (int i = 0; i < 24; i++)
        {
            float a = i * Mathf.PI / 12f;
            var at = from + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * Away;
            var xz = new Vector2(at.x, at.z);
            plans.Clear();
            IslandPlan.Near(Village.Instance.seed, xz, 2500f, plans);
            bool deep = true;
            foreach (var p in plans)
                if (p.Shape(xz, out _, out _, out _) > DeepUnder) deep = false;
            if (!deep) continue;
            at.y = SeaInScene.Handed.Level;
            s.Strand(at, 0f);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LASH the host swims {0:0} m off the lashed craft, so the joiner's machine runs her", Away));
            return;
        }
        Debug.Log("NET LASH the host finds no open water to swim off in");
    }

    static void Alongside(Boat raft, Boat own)
    {
        raft.Body.linearVelocity = Vector3.zero;
        raft.Body.angularVelocity = Vector3.zero;
        OwnRafts.Instance.Lay(own, raft.transform.position + raft.transform.right * (raft.design.beam + 1.2f), raft.transform.rotation);
    }

    void Say(bool host, Boat raft, Boat own, string when)
    {
        var off = raft.transform.InverseTransformPoint(own.transform.position);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LASH {0} {1}: lashed {2}, {3} beams, the own raft {4:0.000} m from where it was lashed, {5:0.00} m from the raft's middle, a spare {6}, run {7}, riding {8}, heel {9:0.0} deg",
            Named(host), when, own.LashedTo == raft, raft.Lashing.BeamsTo(own), (off - lashedAt).magnitude, off.magnitude, raft.Gear.HasSpare ? "aboard" : "gone",
            raft.remote ? "elsewhere" : "here", own.Lashing.OnRootsBody ? 1 : 0, Mathf.DeltaAngle(0f, raft.transform.eulerAngles.z)));
    }
}
