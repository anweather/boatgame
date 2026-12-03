using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the hands on what they carry ashore with two players (B217; tools/make/net.mjs <folder> 100 local ashore), on both copies (-net-test-ashore-hands; NetSession adds it). Both begin wrecked on the starting island. The joiner takes up, in turn, a log of the raft (both hands), the sandcastle mould by the wreck (the left hand) and the raft's mast (both hands), and with each stands, then walks inland and stops; the host stands 3 m off watching it. Twice a second of the shared clock each copy logs a NET HANDS line: what the joiner carries and how far each holding wrist is from the drawn thing's surface, on its own body (the joiner) or the body it sees (the host); with -net-film the host saves a picture of each.
public class NetAshoreHandsTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-ashore-hands", go => go.AddComponent<NetAshoreHandsTest>());
    }

    const float From = 20f, Each = 12f;

    float stepAt;
    double nextLog;
    int step;
    float watchedAt = -100f;
    readonly System.Collections.Generic.HashSet<string> pictured = new();

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetAshoreHandsTest.Update");
        var cast = Castaway.Instance;
        var s = Sailor.Mine;
        var things = LooseThings.Instance;
        if (Net == null || !Net.IsListening || cast == null || s == null || things == null || !cast.Begun || cast.Waiting) return;
        if (Net.IsServer)
        {
            Host(s, things);
            return;
        }
        if (!Net.IsConnectedClient) return;
        if (GameClock.Now >= nextLog && GameClock.Time > From && s.Robot != null)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            var held = Held(things, LooseThings.Me);
            if (held != null) Log("joiner", Name(held), Gap(held, s.Robot.HandAt(0)), Gap(held, s.Robot.HandAt(1)), OneHand(held));
        }
        if (GameClock.Time >= stepAt) Joiner(cast, s, things);
    }

    void Host(Sailor s, LooseThings things)
    {
        NetSailor o = null;
        foreach (var n in NetSailor.All)
            if (n != null && !n.IsOwner) o = n;
        if (o == null || GameClock.Time < From) return;
        if (GameClock.Time - watchedAt > 1f)
        {
            watchedAt = GameClock.Time;
            var toward = o.Feet - s.transform.position;
            toward.y = 0f;
            if (toward.magnitude > 4.5f || toward.magnitude < 2f)
            {
                var away = o.Feet - (toward.sqrMagnitude > 1e-4f ? toward.normalized : Vector3.forward) * 3f;
                away.y = Ground(away);
                s.Strand(away, Mathf.Atan2(o.Feet.x - away.x, o.Feet.z - away.z) * Mathf.Rad2Deg);
            }
            s.TestLook(() => o.Eyes - Vector3.up * 0.6f);
        }
        var held = Held(things, (int)o.OwnerClientId);
        if (held == null || o.Robot == null) return;
        string name = Name(held);
        if (GameClock.Now >= nextLog)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            Log("host", name, Gap(held, o.Robot.HandAt(0)), Gap(held, o.Robot.HandAt(1)), OneHand(held));
        }
        if (!pictured.Contains(name) && GameClock.Time - held.Taken > 5f)
        {
            pictured.Add(name);
            var film = Film();
            if (film != null) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(film, "host-sees-the-joiner-carry-" + name + ".png"));
            Debug.Log("NET HANDS a picture: host-sees-the-joiner-carry-" + name + (film != null ? "" : " (no film folder)"));
        }
    }

    void Joiner(Castaway cast, Sailor s, LooseThings things)
    {
        if (GameClock.Time < From) return;
        int thing = step / 5, part = step % 5;
        if (thing >= 3)
        {
            if (step == 15) Next(0f, "is done");
            return;
        }
        switch (part)
        {
            case 0:
                if (thing == 1)
                {
                    var mould = things.Find(Moulds.FirstId + Moulds.ByTheWreck) ?? things.Find(Moulds.FirstId);
                    if (mould == null) { Next(Each, "finds no mould"); step += 4; return; }
                    things.TakeInHand(mould, 0);
                    s.TestHands(true, false);
                    Next(2f, "takes up the mould in its left hand");
                    return;
                }
                int index = Part(cast, thing == 0 ? (int)LooseKind.Log : (int)LooseKind.Mast);
                if (index < 0) { Next(Each, "finds no " + (thing == 0 ? "log" : "mast") + " lying"); step += 4; return; }
                var p = (Vector3)cast.PartPlace(index);
                var inland = Flat(cast.Camp - p).normalized;
                var feet = p + inland * 1.5f;
                feet.y = Ground(feet) + 0.05f;
                s.Strand(feet, Yaw(-inland));
                s.TestLook(() => (Vector3)cast.PartPlace(index));
                Next(1f, "stands by the raft's " + (thing == 0 ? "log" : "mast"));
                return;
            case 1:
                if (thing != 1) s.TestClose(true);
                Next(2f, thing != 1 ? "takes it up in both hands" : "stands holding it");
                return;
            case 2:
                {
                    var away = Flat(cast.Camp - s.transform.position).normalized;
                    if (thing != 1) s.TestLookAndHold(() => s.view.transform.position + away * 20f);
                    else s.TestLook(() => s.view.transform.position + away * 20f);
                    s.TestMove(new Vector2(0f, 1f));
                    Next(4f, "walks inland with it");
                }
                return;
            case 3:
                s.TestMove(Vector2.zero);
                Next(2f, "stops");
                return;
            case 4:
                s.TestClose(false);
                s.TestHands(false, false);
                s.TestLook(() => null);
                Next(2f, "lets it go");
                return;
        }
    }

    void Next(float wait, string said)
    {
        stepAt = GameClock.Time + wait;
        step++;
        Debug.Log("NET HANDS the joiner " + said);
    }

    static Loose Held(LooseThings things, int who)
    {
        foreach (var x in things.All)
            if (x != null && x.State == LooseState.Held && x.Who == who) return x;
        return null;
    }

    static string Name(Loose x) => x.Kind.ToString().ToLowerInvariant();

    static bool OneHand(Loose x) => x.OneHanded;

    static string Gap(Loose x, Vector3 wrist) => Off(x.transform, wrist).ToString("0.00", CultureInfo.InvariantCulture);

    static float Off(Transform thing, Vector3 p)
    {
        float best = 99f;
        foreach (var r in thing.GetComponentsInChildren<MeshFilter>())
        {
            if (r.sharedMesh == null) continue;
            var t = r.transform;
            var l = t.InverseTransformPoint(p);
            string n = r.sharedMesh.name;
            Vector3 near;
            if (n.StartsWith("Cylinder"))
            {
                var flat = new Vector2(l.x, l.z);
                if (flat.magnitude > 0.5f) flat = flat.normalized * 0.5f;
                near = new Vector3(flat.x, Mathf.Clamp(l.y, -1f, 1f), flat.y);
            }
            else if (n.StartsWith("Sphere")) near = l.magnitude > 0.5f ? l.normalized * 0.5f : l;
            else near = new Vector3(Mathf.Clamp(l.x, -0.5f, 0.5f), Mathf.Clamp(l.y, -0.5f, 0.5f), Mathf.Clamp(l.z, -0.5f, 0.5f));
            best = Mathf.Min(best, (t.TransformPoint(near) - p).magnitude);
        }
        return best;
    }

    static int Part(Castaway c, int kind)
    {
        for (int i = 0; i < c.PartCount; i++)
            if (c.PartKind(i) == kind && c.PartPlace(i).w == 0f) return i;
        return -1;
    }

    static float Ground(Vector3 p) => Islands.Instance != null ? Islands.Instance.HeightAt(new Vector2(p.x, p.z)) : -100f;

    static float Yaw(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;

    static Vector3 Flat(Vector3 v) => new(v.x, 0f, v.z);

    static void Log(string who, string held, string left, string right, bool oneHand) =>
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDS clock={0:0.0} {1} has the joiner holding {2}: its hands {3} and {4} m from their grips", System.Math.Round(GameClock.Now * 2.0) / 2.0, who, held, left, oneHand ? "-" : right));

    static string Film()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-net-film");
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
