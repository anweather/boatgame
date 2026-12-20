using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the game post and the race to the bell with two players (G2, G3; tools/make/net.mjs <folder> 170 local games), on both copies (-net-test-games; it adds itself). At the village's game post at fixed moments of the shared clock (the same on both), both strike (two ribbons), both hold (the count-in's three knocks and the round in play), let go and hold again (three falling knocks, called off). Then at the race stake both strike and hold; on the third knock the joiner runs for the dock's bell and the host walks after it, filming from its own eyes (race-*.png in its film folder, five a second); each strikes the bell on reaching it. Each copy logs the posts' state each half second (NET GAMES) and its steps. With -net-test-games-leave (net.mjs games --leave, B434) the joiner leaves the session while the round at the game post is in play, and the host, still holding, logs the round, the ribbons left on the post and whether the crew may rest the time away.
public class NetGamesTest : MonoBehaviour
{
    double nextLog, tappedAt;
    const int TapFrames = 2;
    float at = -1f, nextShot, shotAt = -1f, struckAt = -1f;
    int step, shots, releaseIn;
    bool raced, struck, met;
    float goneAt = -1f;
    const float SettleAfterLeaving = 2f;
    const double LeaveBy = 52.0;
    static readonly bool Leaves = CommandLine.Has("-net-test-games-leave");

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (!CommandLine.Has("-net-test-games")) return;
        var go = new GameObject("Net games test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetGamesTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetGamesTest.Update");
        var s = Sailor.Mine;
        if (Net == null || !Net.IsListening || s == null || Village.Instance == null || GamePost.All.Count < 2 || DockBell.Instance == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2 && !met) return;
        met = true;
        bool host = Net.IsServer;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            var bell = DockBell.Instance;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET GAMES clock={0:0.0} {1} rung={2} flat={3} tolled={4} | {5}", System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner", bell.Rung, bell.Flat, bell.Tolled, GamePost.Said()));
        }
        if (releaseIn > 0 && --releaseIn == 0)
        {
            s.TestClose(false);
            Say(string.Format(CultureInfo.InvariantCulture, "taps for {0:0.00} s of the clock (a strike is under {1:0.00})", GameClock.Now - tappedAt, GamePost.StrikeWithin));
        }
        if (raced && host && GameClock.Time > nextShot && shots < 400) Shot("race-" + shots.ToString("000", CultureInfo.InvariantCulture));
        var post = GamePost.Of(0);
        var stake = GamePost.Of(1);
        double now = GameClock.Now;
        if (step == 0 && now < 24.0) return;
        double[] when = { 25, host ? 28 : 29, 33, 40, 43, 49, host ? 52 : 52.5, 55, host ? 58 : 59, 62 };
        if (step < when.Length && now < when[step]) return;
        switch (step)
        {
            case 0:
                StandBy(s, post, host);
                Say("stands by the game post");
                break;
            case 1:
                Tap(s);
                Say("strikes the game post");
                break;
            case 2:
                s.TestClose(true);
                Say("holds the game post");
                if (host) Shot("post-two-ribbons");
                break;
            case 3:
                if (Leaves)
                {
                    Leave(s, post, host);
                    return;
                }
                s.TestClose(false);
                Say("lets go: " + post.Phase);
                break;
            case 4:
                s.TestClose(true);
                Say("holds the game post again");
                break;
            case 5:
                s.TestClose(false);
                Say("lets go: " + post.Phase);
                break;
            case 6:
                Tap(s);
                Say("strikes the game post to untie");
                break;
            case 7:
                StandBy(s, stake, host);
                Say("stands by the race stake");
                break;
            case 8:
                Tap(s);
                Say("strikes the race stake");
                break;
            case 9:
                s.TestClose(true);
                Say("holds the race stake");
                break;
            case 10:
                if (stake.Phase != RoundPhase.Playing) return;
                s.TestClose(false);
                raced = true;
                nextShot = GameClock.Time;
                Say("hears the third knock and goes for the bell");
                break;
            case 11:
                Run(s, host);
                return;
            case 12:
                return;
        }
        step++;
    }

    void Leave(Sailor s, GamePost post, bool host)
    {
        if (!host)
        {
            if (post.Phase != RoundPhase.Playing && GameClock.Now < LeaveBy) return;
            Say("leaves the session mid-round: " + post.Phase);
            step = 12;
            Net.Shutdown();
            return;
        }
        if (Net.ConnectedClientsIds.Count > 1 && GameClock.Now < LeaveBy + 4.0) return;
        if (goneAt < 0f) goneAt = GameClock.Time;
        if (GameClock.Time - goneAt < SettleAfterLeaving) return;
        Say(string.Format(CultureInfo.InvariantCulture, "after the joiner left: the round {0}, {1} ribbons on the post, the post {2}", post.Phase, post.Players.Count, GamePost.AnyPlaying ? "still holds the time at its pace" : "lets the crew rest the time away"));
        s.TestClose(false);
        step = 12;
    }

    void Run(Sailor s, bool host)
    {
        var bell = DockBell.Instance.Bell;
        var me = s.transform.position;
        var flat = new Vector3(bell.x - me.x, 0f, bell.z - me.z);
        if (!struck && flat.magnitude < 1.4f)
        {
            s.TestMove(Vector2.zero);
            s.TestRun(false);
            s.TestLook(() => bell);
            struck = true;
            struckAt = GameClock.Time;
            at = GameClock.Time + 0.3f;
            return;
        }
        if (struck)
        {
            if (GameClock.Time > at && at > 0f)
            {
                Tap(s);
                Say("strikes the bell");
                at = -1f;
            }
            if (host && GameClock.Time > struckAt + 8f && raced)
            {
                raced = false;
                var stake = GamePost.Of(1);
                StandBy(s, stake, true);
                var look = stake.Top - Vector3.up * 0.35f;
                s.TestLook(() => look);
                shotAt = GameClock.Time + 1.5f;
            }
            if (host && !raced && shotAt > 0f && GameClock.Time > shotAt)
            {
                Shot("stake-notch");
                shotAt = -1f;
            }
            return;
        }
        var target = bell - flat.normalized * 1.1f;
        target.y = me.y + 1.5f;
        s.TestLook(() => target);
        s.TestMove(new Vector2(0f, 1f));
        s.TestRun(!host);
    }

    void Shot(string name)
    {
        nextShot = GameClock.Time + 0.2f;
        shots++;
        var film = Film();
        if (film != null) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(film, name + ".png"));
    }

    void Tap(Sailor s)
    {
        s.TestClose(true);
        tappedAt = GameClock.Now;
        releaseIn = TapFrames;
    }

    void Say(string what) => Debug.Log("NET GAMES the " + (Net.IsServer ? "host" : "joiner") + " " + what);

    static void StandBy(Sailor s, GamePost p, bool host)
    {
        var across = (p.BarTo - p.BarFrom).normalized;
        var front = Vector3.Cross(across, Vector3.up).normalized;
        var stand = p.Top + front * 1.2f + across * (host ? -0.45f : 0.45f);
        stand.y = p.Top.y - VillageLayout.PostHigh + 0.05f;
        var d = p.Top - stand;
        d.y = 0f;
        s.Strand(stand, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
        s.TestMove(Vector2.zero);
        var look = p.Top - Vector3.up * 0.1f;
        s.TestLook(() => look);
    }

    static string Film()
    {
        var args = CommandLine.Given;
        int i = System.Array.IndexOf(args, "-net-film");
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
