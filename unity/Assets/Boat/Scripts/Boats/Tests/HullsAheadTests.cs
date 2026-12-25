// The hulls' sea asked ahead has one owner (R29): HullsAhead holds the step's asking for every hull, reset as each play session begins (SubsystemRegistration, before any scene), and a hull keeps no static state of its own across scenes and play sessions.
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class HullsAheadTests
{
    [Test]
    public void TheStepsAskingIsResetAsEachPlaySessionBegins()
    {
        var reset = typeof(HullsAhead).GetMethod(nameof(HullsAhead.Reset), BindingFlags.Public | BindingFlags.Static);
        var when = reset.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>();
        Assert.IsNotNull(when, "HullsAhead.Reset runs as a play session begins");
        Assert.AreEqual(RuntimeInitializeLoadType.SubsystemRegistration, when.loadType);
        HullsAhead.Reset();
        Assert.IsFalse(HullsAhead.Asked);
        Assert.DoesNotThrow(HullsAhead.Finish);
    }

    [Test]
    public void AHullKeepsNoStaticStateOfItsOwn()
    {
        var kept = typeof(Hull).GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
        Assert.IsEmpty(kept, string.Join(", ", System.Array.ConvertAll(kept, f => f.Name)));
    }
}
