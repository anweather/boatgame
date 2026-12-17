// A leap of the world to a far place and time finds no fog plan on the frame's own thread (B504): the fog banks round a place never seen are planned on a worker (Fog.Ahead) while the sky keeps the fog it had, where once the sky's fog, its wall's watch and the dock's bell each planned them at once and a friend's game stopped over 1.5 s on arriving in the far run's storm.
using System.Threading;
using NUnit.Framework;
using UnityEngine;

public class FogLeapTests
{
    const int Seed = 504;
    static readonly Vector2 Storm = new(12160f, 21115f), Village = new(159f, 325f);
    const double Arrived = 111500.0;

    static void WaitReady(Fog.Ahead ahead, Vector2 at, double weather, PaceSettings pace, float within)
    {
        for (int tries = 0; !ahead.Ready(Seed, at, weather, pace, within); tries++)
        {
            Assert.That(tries, Is.LessThan(12000), "the worker planned the banks round the place within a minute");
            Thread.Sleep(5);
        }
    }

    [Test]
    public void AskingTheFogAfterALeapPlansNothingOnTheAskingThread()
    {
        var pace = PaceSettings.Default;
        double weather = pace.Weather(Arrived);
        var ahead = new Fog.Ahead();
        Assert.That(Fog.Known(Seed, Storm, weather, pace, Fog.BankSeenFrom), Is.False, "a place and time never seen");
        int before = Fog.PlansFoundOnThisThread;
        Assert.That(ahead.Ready(Seed, Storm, weather, pace, Fog.BankSeenFrom), Is.False);
        Assert.That(ahead.Ready(Seed, Village, weather, pace, 0f), Is.False);
        Assert.That(Fog.PlansFoundOnThisThread, Is.EqualTo(before), "the asking frame planned no fog bank");
        WaitReady(ahead, Storm, weather, pace, Fog.BankSeenFrom);
        WaitReady(ahead, Village, weather, pace, 0f);
        before = Fog.PlansFoundOnThisThread;
        Fog.At(Seed, Storm, weather, pace);
        Fog.Coming(Seed, Storm, weather, pace, Fog.BankSeenFrom);
        Fog.At(Seed, Village, weather, pace);
        Assert.That(Fog.PlansFoundOnThisThread, Is.EqualTo(before), "once ready, the fog there and its coming are found from plans already made");
    }

    [Test]
    public void ReadyWithinTheBanksSeenReachIsReadyForTheFogHere()
    {
        var pace = PaceSettings.Default;
        var ahead = new Fog.Ahead();
        for (int h = 0; h < 6; h++)
        {
            double weather = pace.Weather(Arrived + h * 7200.0);
            var at = Storm + new Vector2(h * 900f, -h * 700f);
            WaitReady(ahead, at, weather, pace, Fog.BankSeenFrom);
            Assert.That(Fog.Known(Seed, at, weather, pace, 0f), Is.True, $"{at} at {weather:0} s");
        }
    }
}
