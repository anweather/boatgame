using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of a meteor cast playing together (D41, D19; tools/make/net.mjs <folder> 150 local meteor; at 120 s the ship's part may not start), on both copies (-net-test-meteor; it adds itself). Both aboard the raft. The joiner casts one into the sea 30 m off the raft's bow (a crew member's cast goes to the keeper, who sends it to everyone), then the host lowers the raft's sail and casts one onto her. Each copy logs each cast it hears and each strike it shows, with its ring's heights at three fixed places and ticks (whole-number sums of where and when it landed and on what), so the two copies' NET METEOR ring lines must be the same; and the raft's height when the sea ring passes her. Then the charm shelf (X22): both stand at the home shelf side by side, each takes a meteor charm off it with the right hand (each its own copy, on its own copy of the game), looks at the other and pictures it, and casts it into the sea with the left hand, gathered and let go once full (X28), 16 m apart, the host first and the joiner after, each looking at the other and picturing her gather once it is full, which each must see (CharmHands.GathersSeen); both copies must show all four strikes the same. Then the ship (X26; the user, 2026-12-01: a meteor on a ship tears holes in her): the host lays her at her pier and both board her; the joiner casts one onto her deck amidships, the host one near her port rail; the keeper tears and heats her patches and they go to the joiner as the patches' changes do, so both copies' NET METEOR step lines (the patches' hash, burning and broken every 40th patch step) must be the same, and all six rings.
public class NetMeteorTest : MonoBehaviour
{
    const double Begin = 20.0;
    const float StandApart = 0.45f, StandOff = 1.1f;

    int step, shown, heard;
    long stepLogged = -1;
    Vector3 was;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-meteor") < 0) return;
        var go = new GameObject("Net meteor test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetMeteorTest>();
    }

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    void Update()
    {
        using var cost = Cost.Of("NetMeteorTest.Update");
        var raft = Raft();
        if (Net == null || !Net.IsListening || raft == null) return;
        bool host = Net.IsServer;
        if (host && Net.ConnectedClientsIds.Count < 2 && step == 0) return;
        Report(raft);
        double t = GameClock.Now - Begin;
        if (t < 0) return;
        if (step == 0)
        {
            if (!host)
            {
                var p = raft.transform.position + raft.transform.forward * 30f;
                Meteors.Here.Cast(raft.transform.position, new Vector3(p.x, 0f, p.z));
                Debug.Log("NET METEOR the joiner casts into the sea off the raft's bow");
            }
            step = 1;
            return;
        }
        if (step == 1 && t > 6.0)
        {
            if (host) raft.Sail.set = 0f;
            step = 10;
            return;
        }
        if (step == 10 && t > 14.0)
        {
            was = raft.transform.position;
            step = 2;
            return;
        }
        if (step == 2 && t > 15.0)
        {
            if (host)
            {
                var p = raft.transform.position + (raft.transform.position - was) * 1.833f;
                Meteors.Here.Cast(raft.transform.position, new Vector3(p.x, 0f, p.z));
                Debug.Log("NET METEOR the host casts onto the raft");
            }
            step = 3;
            return;
        }
        if (step == 3 && t > 25.0)
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET METEOR done: {0} casts heard, {1} strikes shown", Meteors.Instance != null ? Meteors.Instance.Heards : 0, shown));
            step = 4;
            return;
        }
        Charms(host, t);
        OnTheShip(host, t);
    }

    void OnTheShip(bool host, double t)
    {
        var s = Sailor.Mine;
        var berth = OwnRafts.Instance;
        if (s == null || berth == null || berth.ship == null) return;
        var ship = berth.ship;
        var ps = PatchesShown.Instance;
        LogPatches(host, ps);
        if (step == 27 && t > 50.0)
        {
            if (host) berth.LayShip();
            step = 30;
            return;
        }
        if (step == 30 && !ship.Stowed && ps != null && t > (host ? 54.0 : 58.0))
        {
            s.Board(ship, ship.transform.TransformPoint(ShipPlan.Helm + new Vector3(host ? -1f : 1f, 0f, 2f)));
            s.TestMove(Vector2.zero);
            step = 31;
            return;
        }
        if (step == 31 && t > 64.0)
        {
            if (!host)
            {
                var aim = ship.transform.TransformPoint(new Vector3(0f, 0f, 3f));
                Meteors.Here.Cast(s.transform.position, new Vector3(aim.x, 0f, aim.z));
                Debug.Log("NET METEOR the joiner casts onto the ship's deck amidships");
            }
            step = 32;
            return;
        }
        if (step == 32 && t > 80.0)
        {
            if (host)
            {
                var aim = ship.transform.TransformPoint(new Vector3(-(HullPlan.HalfWidthAt(ShipPlan.Lines, -4f, ShipPlan.MainDeck) - 0.4f), 0f, -4f));
                Meteors.Here.Cast(s.transform.position, new Vector3(aim.x, 0f, aim.z));
                Debug.Log("NET METEOR the host casts onto the ship near her port rail");
            }
            step = 33;
            return;
        }
        if (step == 33 && t > 100.0)
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET METEOR ship done: {0} strikes shown, {1} burning, {2} broken", shown, ps != null ? ps.Burning : -1, ps != null && ps.Set != null ? ps.Set.CountOf(ps.Set.Broken) : -1));
            step = 34;
        }
    }

    void LogPatches(bool host, PatchesShown ps)
    {
        if (step < 32 || ps == null || ps.Set == null || ps.Set.Steps == stepLogged || ps.Set.Steps % 40 != 0) return;
        stepLogged = ps.Set.Steps;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET METEOR step={0} {1} hash={2:X16} burning={3} broken={4}", ps.Set.Steps, host ? "host" : "joiner", ps.Set.Hash(), ps.Burning, ps.Set.CountOf(ps.Set.Broken)));
    }

    void Charms(bool host, double t)
    {
        var s = Sailor.Mine;
        var shelf = CharmHands.Instance != null ? CharmHands.Instance.Home : null;
        if (s == null || shelf == null) return;
        string who = host ? "host" : "joiner";
        var at = shelf.transform;
        if (step == 4 && t > 27.0)
        {
            var stand = at.TransformPoint(new Vector3(host ? -StandApart : StandApart, 0f, -StandOff));
            s.Strand(stand + Vector3.up * 0.3f, at.eulerAngles.y);
            step = 20;
            return;
        }
        if (step == 20 && t > 30.0)
        {
            var slot = shelf.SlotAt(0);
            s.TestLook(() => slot);
            s.TestHands(false, true);
            step = 21;
            return;
        }
        if (step == 21 && t > 32.0)
        {
            var c = CharmHands.Held(1);
            Debug.Log($"NET METEOR CHARM {who} holds {(c != null ? c.Kind : "nothing")} in the right hand, {CharmHands.Instance.Copies} taken off the shelf here");
            NetSailor other = null;
            foreach (var o in NetSailor.All)
                if (o != null && !o.IsOwner) other = o;
            if (other != null) s.TestLook(() => other.Eyes + Vector3.down * 0.5f);
            s.TestHands(false, true);
            step = 22;
            return;
        }
        if (step == 22 && t > 33.5)
        {
            Picture(who + "-holds-a-charm.png");
            step = 23;
            return;
        }
        if (step == 23 && t > 34.0)
        {
            if (host) Aim(s, at, host);
            else LookAtTheOther(s);
            step = host ? 24 : 230;
            return;
        }
        if (step == 230 && t > 37.4)
        {
            Seen(who, "host");
            step = 231;
            return;
        }
        if (step == 231 && t > 38.0)
        {
            Aim(s, at, host);
            step = 24;
            return;
        }
        if (step == 24 && t > (host ? 36.0 : 40.0))
        {
            s.TestHands(true, true);
            step = 240;
            return;
        }
        if (step == 240 && t > (host ? 37.6 : 41.6))
        {
            s.TestHands(false, true);
            step = 25;
            return;
        }
        if (step == 25 && t > (host ? 38.5 : 42.5))
        {
            var c = CharmHands.Held(1) as SpellCharm;
            Debug.Log($"NET METEOR CHARM {who} cast {(c != null ? c.Casts : -1)} from the charm");
            Picture(who + "-charm-cast.png");
            if (host) LookAtTheOther(s);
            step = host ? 250 : 26;
            return;
        }
        if (step == 250 && t > 41.4)
        {
            Seen(who, "joiner");
            step = 26;
            return;
        }
        if (step == 26 && t > 47.0)
        {
            s.TestHands(false, false);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET METEOR charms done: {0} casts heard, {1} strikes shown", Meteors.Instance != null ? Meteors.Instance.Heards : 0, shown));
            step = 27;
        }
    }

    static void Aim(Sailor s, Transform at, bool host)
    {
        var aim = at.position + at.right * 25f + at.forward * (host ? 4f : 12f);
        s.TestLook(() => new Vector3(aim.x, 0f, aim.z));
        s.TestHands(false, true);
    }

    static void LookAtTheOther(Sailor s)
    {
        NetSailor other = null;
        foreach (var o in NetSailor.All)
            if (o != null && !o.IsOwner) other = o;
        if (other != null) s.TestLook(() => other.Eyes + Vector3.down * 0.4f);
    }

    static void Seen(string who, string other)
    {
        Debug.Log($"NET METEOR CHARM {who} sees {CharmHands.GathersSeen} gather by the {other} ({CharmHands.SeenGathers.Count} gathering now)");
        Picture($"{who}-sees-the-{other}-gather.png");
    }

    static void Picture(string name)
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-net-film");
        if (i < 0 || i + 1 >= args.Length) return;
        System.IO.Directory.CreateDirectory(args[i + 1]);
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(args[i + 1], name));
    }

    void Report(Boat raft)
    {
        var m = Meteors.Instance;
        if (m == null) return;
        if (m.Heards != heard)
        {
            heard = m.Heards;
            Debug.Log($"NET METEOR heard {heard}");
        }
        while (shown < m.Strikes.Count)
        {
            var s = m.Strikes[shown++];
            string ring = s.Wave == null ? "none" : string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", s.Wave.HeightUmAt(s.X + 20, s.Z, s.LandsAt + 36), s.Wave.HeightUmAt(s.X, s.Z - 25, s.LandsAt + 54.5), s.Wave.HeightUmAt(s.X - 12, s.Z + 9, s.LandsAt + 30));
            var local = raft.transform.InverseTransformPoint(new Vector3((float)s.X, raft.transform.position.y, (float)s.Z));
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET METEOR the raft's middle {0:0.00} m across and {1:0.00} m along from it here", local.x, local.z));
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET METEOR ring on {0} at ({1:0.000}, {2:0.000}) tick {3}, heights {4} um", s.On, s.X, s.Z, s.LandsAt, ring));
        }
    }
}
