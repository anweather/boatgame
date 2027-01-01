using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

// The sea's memory asks the sky for its past weathers on the engine's workers (SeaPastsAtOnce), where Unity lets nobody read its clock or whether the game runs: asked there the sky gives the same weather, to the bit, as on the main thread, with the hour moved too.
public class PastsOnWorkersTests
{
    [Test]
    public void TheSkyGivesAPastWeatherOnAWorkerAsOnTheMainThread([Values(0f, 6.5f)] float shift)
    {
        var made = new GameObject("Sky of the pasts");
        made.SetActive(false);
        try
        {
            var sky = made.AddComponent<Sky>();
            sky.HourShift = shift;
            sky.PastsToBeAsked();
            var now = new SeaWeather();
            var here = sky.PastAt(now, 40000.0);
            var there = Task.Run(() => sky.PastAt(now, 40000.0)).GetAwaiter().GetResult();
            Assert.That(there, Is.EqualTo(here));
        }
        finally
        {
            Object.DestroyImmediate(made);
        }
    }
}
