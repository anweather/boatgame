using System.Globalization;
using UnityEngine;

// A test of a village hut burning with two players (X18; tools/make/net.mjs <folder> 180 local villagefire), on both copies (-net-test-village-fire; NetSession adds it): the host lights the first hut at its doorway, both log that hut's patches each second, and 90 s into the fire the joiner drops its copy and asks for the whole set again.
public class NetVillageFireTest : NetRun
{
    public const float LightsAt = 20f, AsksAgainAfter = 90f;

    double nextLog, litAt = double.NaN;
    int step;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun() => NetSession.RunWhenAsked("-net-test-village-fire", go => go.AddComponent<NetVillageFireTest>());

    void Update()
    {
        using var cost = Cost.Of("NetVillageFireTest.Update");
        var vp = VillagePatches.Instance;
        var v = Village.Instance;
        if (!InSession || vp == null || v == null || v.Huts.Count == 0 || HostAlone) return;
        bool host = Net.IsServer;
        var hut = vp.Nearest(v.Huts[0].Door);
        if (hut == null) return;
        if (GameClock.Time > 8f && Due(ref nextLog, EachSecond))
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET VILLAGE FIRE clock={0:0} {1} {2} hash={3:X16} burning={4} burnt={5} roofGone={6} fire={7:0}",
                ToSecond, Named(host), hut.name, hut.set.Hash(), hut.set.CountOf(i => hut.set.Burning(i)), hut.set.CountOf(i => hut.set.BurntShare(i) >= 1f), hut.roofGone, double.IsNaN(litAt) ? -1.0 : GameClock.Now - litAt));
        }
        if (step == 0 && host && GameClock.Time > LightsAt)
        {
            int lit = vp.Light(v.Huts[0].Door + Vector3.up * 0.3f, 0.8f);
            Debug.Log($"NET VILLAGE FIRE the host lights {hut.name} at its door: {lit} patches");
            step = 1;
            return;
        }
        if (double.IsNaN(litAt) && hut.set.CountOf(i => hut.set.Burning(i)) > 0) litAt = GameClock.Now;
        if (double.IsNaN(litAt)) return;
        if (step <= 1 && !host && GameClock.Now - litAt > AsksAgainAfter)
        {
            PatchPack.Load(hut.set, null);
            vp.AskAgain();
            Debug.Log($"NET VILLAGE FIRE the joiner drops {hut.name}'s patches and asks for the whole set, {AsksAgainAfter:0} s into the fire");
            step = 2;
        }
    }
}
