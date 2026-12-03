using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of what a second player does to a boat and to things held (B334; tools/make/net.mjs <folder> 120 local spar), on both copies (-net-test-spar; it adds itself). Both aboard the raft off the village. The host breaks the raft's mast and gives it its spare spar; the joiner takes the spar and lets it go looking at the mast's step, and each logs 5 s later whether its mast stands. Then ten times the host lays a bundle of flax on the deck and both reach for it in the same moment of the shared clock; the joiner lets go 0.6 s later, and 2 s on the host logs who holds it. NET SPAR lines say each.
public class NetSparTest : MonoBehaviour
{
    const double Begin = 24.0, Round = 6.0;
    const int Rounds = 10;

    int step, round = -1, kept;
    Loose bundle;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-spar") < 0) return;
        var go = new GameObject("Net spar test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetSparTest>();
    }

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static Handle Spare(Boat raft)
    {
        foreach (var h in raft.Handles)
            if (h != null && h.grip == Grip.Spar) return h;
        return null;
    }

    void Update()
    {
        using var cost = Cost.Of("NetSparTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        var things = LooseThings.Instance;
        if (Net == null || !Net.IsListening || s == null || raft == null || things == null) return;
        bool host = Net.IsServer;
        if (host && Net.ConnectedClientsIds.Count < 2 && step == 0) return;
        double t = GameClock.Now - Begin;
        if (t < 0) return;
        if (step == 0)
        {
            if (host)
            {
                raft.Afloat.MakeFast(null, 0f);
                raft.Sail.set = 0f;
                raft.Rig.BreakMast();
                raft.Gear.Spare(true);
                Debug.Log("NET SPAR the host breaks the raft's mast and gives it its spare spar");
            }
            step = 1;
            return;
        }
        if (step == 1 && t > 4.0)
        {
            if (!host)
            {
                var spar = Spare(raft);
                s.Board(raft, raft.transform.TransformPoint(new Vector3(0f, 0f, raft.design.mastForward - 0.7f)));
                if (spar != null) s.TestLook(() => spar.transform.position);
                Debug.Log("NET SPAR the joiner " + (spar != null ? "reaches for the spare spar" : "finds no spare spar"));
            }
            step = 2;
            return;
        }
        if (step == 2 && t > 5.5)
        {
            if (!host) s.TestHands(true, false);
            step = 3;
            return;
        }
        if (step == 3 && t > 7.0)
        {
            if (!host)
            {
                s.TestLook(() => raft.Rig.MastFoot);
                s.TestHands(true, false);
                Debug.Log("NET SPAR the joiner holds " + (s.Holding[0] != null ? s.Holding[0].grip.ToString() : "nothing") + " and looks at the mast's step");
            }
            step = 4;
            return;
        }
        if (step == 4 && t > 8.5)
        {
            if (!host)
            {
                var eye = Camera.main.transform;
                var to = raft.Rig.MastFoot - eye.position;
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SPAR the joiner lets go {0:0.00} m from the mast's step, {1:0} degrees off its look, holding {2}, the raft remote {3}", to.magnitude, Vector3.Angle(eye.forward, to), s.Holding[0] != null ? s.Holding[0].grip.ToString() : "nothing", raft.remote));
                s.TestHands(false, false);
            }
            step = 5;
            return;
        }
        if (step == 5 && t > 13.5)
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SPAR {0} 5 s after the step: the mast {1}, a spare {2}", host ? "host" : "joiner", raft.Rig.MastBroken ? "broken" : "stands", raft.Gear.HasSpare ? "aboard" : "gone"));
            s.TestLook(() => null);
            step = 6;
            return;
        }
        if (step == 6 && t > 16.0) Race(t - 16.0, host, s, raft, things);
    }

    void Race(double t, bool host, Sailor s, Boat raft, LooseThings things)
    {
        int r = (int)(t / Round);
        double into = t - r * Round;
        if (r >= Rounds)
        {
            if (host && round < Rounds)
            {
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SPAR the race: the host kept the bundle {0} of {1}", kept, Rounds));
                round = Rounds;
            }
            return;
        }
        if (r != round)
        {
            round = r;
            phase = 0;
        }
        var deck = raft.transform.TransformPoint(new Vector3(0.2f, 0.1f, 0.2f));
        if (phase == 0)
        {
            if (host)
            {
                things.LetGoOfAll();
                if (bundle != null) things.Remove(bundle);
                bundle = things.MakeNew(LooseKind.Flax, deck, raft.transform.rotation);
                things.PutAboard(bundle, raft, raft.transform.InverseTransformPoint(deck), Quaternion.identity);
            }
            phase = 1;
            return;
        }
        if (phase == 1 && into > 1.0)
        {
            Loose seen = null;
            foreach (var x in things.All)
                if (x != null && x.Kind == LooseKind.Flax && x.State == LooseState.Aboard && (seen == null || x.Id > seen.Id)) seen = x;
            if (seen != null) s.TestLook(() => seen.transform.position);
            phase = 2;
            return;
        }
        if (phase == 2 && into > 2.0)
        {
            s.TestHands(true, false);
            phase = 3;
            return;
        }
        if (phase == 3 && into > 2.6)
        {
            if (!host)
            {
                Debug.Log("NET SPAR round " + r + ": the joiner " + (things.InHand(0) != null ? "thinks it holds the bundle" : "holds nothing") + " and lets go");
                s.TestHands(false, false);
            }
            phase = 4;
            return;
        }
        if (phase == 4 && into > 4.6)
        {
            if (host)
            {
                bool mine = bundle != null && bundle.State == LooseState.Held && bundle.Who == Shared.Me && (things.InHand(0) == bundle || things.InHand(1) == bundle);
                if (mine) kept++;
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SPAR round {0}: the bundle {1}", r, bundle == null ? "gone" : bundle.State == LooseState.Held ? "held by player " + bundle.Who + (mine ? ", in the host's hand" : "") : bundle.State.ToString().ToLowerInvariant()));
            }
            s.TestHands(false, false);
            s.TestLook(() => null);
            phase = 5;
        }
    }

    int phase;
}
