// A two-player test's pictures (-net-film <folder>, net.mjs; R03 moved it out of NetSession): twenty seconds in, the debug panel and the frame times shut and a few pictures of what this machine sees taken by the frame meter.
using System;
using UnityEngine;

public class NetFilmTest : MonoBehaviour
{
    string filmTo;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register() => NetTests.Add<NetFilmTest>("-net-film");

    void Start()
    {
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-net-film");
        filmTo = i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        if (filmTo == null) enabled = false;
    }

    void Update()
    {
        using var cost = Cost.Of("NetFilmTest.Update");
        if (GameClock.Time <= 20f) return;
        var meter = FindFirstObjectByType<FrameMeter>();
        var hud = FindFirstObjectByType<HelmHud>();
        if (hud != null) hud.show = false;
        if (meter != null) { meter.show = false; meter.Record(filmTo, 1.5f, 2f); }
        enabled = false;
    }
}
