using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of a session ending (B333; tools/make/net.mjs <folder> 70 local leave), on both copies (-net-test-leave; it adds itself): the host launches the village's canoe and hurries the world thirty times for 20 s (ten minutes), then leaves the session; the joiner logs its world's clock each frame from two seconds before to two after, the canoe's step, and then quits by the menu's Quit.
public class NetLeaveTest : MonoBehaviour
{
    public const float HurryFor = 20f, Hurried = 30f;

    int step;
    float at;
    double lastWorld = double.NaN;
    float lastTime;
    float lastSpeed = 1f;
    double worstJump;
    readonly System.Collections.Generic.List<string> frames = new();

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-leave") < 0) return;
        var go = new GameObject("Net leave test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetLeaveTest>();
    }

    static string Canoe() => CanoeYard.Instance != null ? CanoeYard.Instance.Step.ToString().ToLowerInvariant() : "none";

    void Update()
    {
        using var cost = Cost.Of("NetLeaveTest.Update");
        if (Net == null) return;
        if (Net.IsServer) Host();
        else Joiner();
    }

    void Host()
    {
        if (!Net.IsListening || Net.ConnectedClientsIds.Count < 2) return;
        if (step == 0 && GameClock.Time > 14f && CanoeYard.Instance != null)
        {
            var canoe = CanoeYard.Instance.LaunchNow();
            GameClock.AskSpeed("NetLeaveTest", GameClock.Rank.Measurer, Hurried);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LEAVE the host launches the canoe ({0}) and hurries the world {1:0} times at {2:0.0} s of the world's clock", canoe != null ? "launched" : "not launched", Hurried, GameClock.World));
            at = GameClock.Time;
            step = 1;
            return;
        }
        if (step == 1 && GameClock.Time - at > HurryFor)
        {
            GameClock.GiveUpSpeed("NetLeaveTest");
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LEAVE the host leaves the session at {0:0.0} s of the world's clock ({1:0.0} s ahead), the canoe {2}", GameClock.World, GameClock.Ahead, Canoe()));
            step = 2;
            Net.Shutdown();
        }
    }

    void Joiner()
    {
        double world = GameClock.World;
        float time = GameClock.Time;
        bool joined = Shared.Joined;
        if (step == 0 && !joined && sawJoined)
        {
            step = 1;
            at = time;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LEAVE the joiner is alone at {0:0.0} s of its own clock, the world's clock {1:0.0}, the canoe {2}", time, world, Canoe()));
        }
        if (!double.IsNaN(lastWorld))
        {
            double residual = world - lastWorld - (time - lastTime) * lastSpeed;
            frames.Add(string.Format(CultureInfo.InvariantCulture, "{0:0.000} {1:0.000} {2:0.000} {3}", time, world, residual, joined ? "joined" : "alone"));
            if (frames.Count > 300) frames.RemoveAt(0);
            if (step == 1 && System.Math.Abs(residual) > System.Math.Abs(worstJump)) worstJump = residual;
        }
        lastWorld = world;
        lastTime = time;
        lastSpeed = GameClock.Speed;
        if (joined) { sawJoined = true; joinedCanoe = Canoe(); }
        if (step == 1 && time - at > 2f)
        {
            step = 2;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LEAVE the joiner's world jumped {0:0.000} s as the session ended; the canoe {1} before, {2} after", worstJump, joinedCanoe, Canoe()));
            foreach (var f in frames) Debug.Log("NET LEAVE frame " + f);
            frames.Clear();
            var menu = FindAnyObjectByType<PauseMenu>();
            Debug.Log("NET LEAVE the joiner quits by the menu's Quit");
            if (menu != null) menu.QuitNow();
            else Application.Quit();
        }
    }

    bool sawJoined;
    string joinedCanoe = "none";
}
