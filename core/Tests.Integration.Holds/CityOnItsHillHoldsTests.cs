// The cliff city tied to its hill (707, -city-on-its-hill) with its own rock, asked as the whole game lays it: its walls, yards and boats hold nobody who was not held without them, and every door that was come to is come to still.
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

[NonParallelizable, Category("Long"), Property("Alone", "gives the game a command line of its own while it runs")]
public class CityOnItsHillHoldsTests
{
    static FieldInfo Given => typeof(CommandLine).GetField("given", BindingFlags.NonPublic | BindingFlags.Static);

    static (HeldWide held, List<(string of, bool comeTo)> doors) City(string place, params string[] more)
    {
        var before = (string[])Given.GetValue(null);
        Given.SetValue(null, before.Where(w => w != HillLooks.Flag).Append(CityRockSwitch.Asked).Concat(more).Distinct().ToArray());
        try
        {
            var a = HeldAsked.Laid(place);
            var w = new HeldWide(a, HeldAsked.Fine);
            return (w, HeldTowns.DoorsOf(a).Select(d => (d.of, d.before.Any(w.whole.ComeTo))).ToList());
        }
        finally { Given.SetValue(null, before); }
    }

    [TestCase("1/cliff"), TestCase("8/cliff")]
    public void ItHoldsNobodyAndEveryDoorIsComeTo(string place)
    {
        var (was, doorsWas) = City(place);
        var (now, doors) = City(place, HillLooks.Flag);
        Assert.That(doors.Count, Is.EqualTo(doorsWas.Count).And.GreaterThan(50));
        TestContext.Out?.WriteLine($"{place}: {doors.Count(d => d.comeTo)} of {doors.Count} doors come to, {doorsWas.Count(d => d.comeTo)} before; held {now.held.Count}, {was.held.Count} before");
        Assert.That(doors.Where((d, k) => !d.comeTo && doorsWas[k].comeTo).Select(d => d.of), Is.Empty);
        Assert.That(now.held.Count, Is.LessThanOrEqualTo(was.held.Count));
        Assert.That(now.through.Count, Is.Zero);
    }
}
