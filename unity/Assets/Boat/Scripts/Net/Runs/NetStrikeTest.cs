using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of players hurting players only when the host lets them (B299; tools/make/net.mjs <folder> 70 local strike), on both copies (-net-test-strike; NetSession adds it): both begin aboard the raft; the host, with the setting off, chops an oar through the joiner's body as its copy shows it (the pole's swing path, PolesHeld.TestSwing) hard enough to knock anyone down; then turns the setting on and chops again. Each copy says the setting and whether the joiner lies knocked down every 2 s; the joiner says each blow it takes.
public class NetStrikeTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-strike", go => go.AddComponent<NetStrikeTest>());
    }

    public const float OffChopAt = 20f, TurnedOnAt = 30f, OnChopAt = 32f, SaysEvery = 2f, ChopSpeed = 12f, JoinerFrom = 16f, JoinerAfterOn = 2f;

    bool offChopped, turnedOn, onChopped, setOff, joinerOff, joinerOn;
    float nextSay, heardOnAt = -1f;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetStrikeTest.Update");
        var s = Sailor.Mine;
        if (Net == null || !Net.IsListening || s == null) return;
        bool host = Net.IsServer;
        float t = GameClock.Time;
        if (host)
        {
            if (!setOff)
            {
                setOff = true;
                Settings.PlayersHurtPlayers = false;
            }
            var joiner = Joiner();
            if (joiner != null && !offChopped && t >= OffChopAt) offChopped = Chop(joiner, "off");
            if (offChopped && !turnedOn && t >= TurnedOnAt)
            {
                turnedOn = true;
                Settings.PlayersHurtPlayers = true;
                Debug.Log("NET STRIKE host turns players hurting players on");
            }
            if (joiner != null && turnedOn && !onChopped && t >= OnChopAt) onChopped = Chop(joiner, "on");
        }
        else
        {
            var theHost = Joiner();
            if (theHost != null && HostRules.HeardFromHost && !joinerOff && !HostRules.PlayersHurtPlayers && t >= JoinerFrom) joinerOff = Chop(theHost, "off", "joiner", "host");
            if (HostRules.PlayersHurtPlayers && heardOnAt < 0f) heardOnAt = t;
            if (theHost != null && joinerOff && !joinerOn && heardOnAt >= 0f && t >= heardOnAt + JoinerAfterOn) joinerOn = Chop(theHost, "on", "joiner", "host");
        }
        if (t < nextSay) return;
        nextSay = t + SaysEvery;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET STRIKE {0} at {1:0.0} s: players hurt players {2}, {3}", host ? "host" : "joiner", t, HostRules.PlayersHurtPlayers ? "on" : "off",
            (host ? "the joiner " + (Joiner() != null ? "here" : "not here") + ", the host " : "") + (s.Knocked.Down ? "knocked down" : "standing")));
    }

    static IShared Joiner()
    {
        foreach (var p in Crews.Shared)
            if (Crews.Alive(p) && !p.IsOwner && p.IsSpawned) return p;
        return null;
    }

    static bool Chop(IShared joiner, string setting, string who = "host", string whom = "joiner")
    {
        var across = Vector3.Cross(Vector3.up, joiner.Eyes - Camera.main.transform.position);
        across.y = 0f;
        across = across.sqrMagnitude > 1e-6f ? across.normalized : Vector3.right;
        var middle = (joiner.Feet + joiner.Eyes) * 0.5f;
        var from = middle - across * 0.6f + Vector3.up * 0.2f;
        var to = middle + across * 0.6f - Vector3.up * 0.2f;
        bool struck = PolesHeld.Here.TestSwing(HeldPole.Oar, from, to, (to - from).normalized * ChopSpeed);
        Debug.Log($"NET STRIKE {who} chops an oar through the {whom} with the setting {setting}: {(struck ? "struck" : "MISSED")}");
        return true;
    }
}
