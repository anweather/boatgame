// Every place's own list may be the first the game asks for (a scene that opens in one town), so making it may not call PlaceList: Unity's Mono makes a class whole at the first call to it, .NET only when a field is read, so running the lists here would show nothing and what they call is read instead.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

public class PlacesBegunFirstTests
{
    const byte Call = 0x28;

    static IEnumerable<Type> Lists() => typeof(MadePlace).Assembly.GetTypes()
        .Where(t => t.GetField("Places", BindingFlags.Public | BindingFlags.Static)?.FieldType == typeof(MadePlace[]));

    static IEnumerable<MethodBase> CalledBy(MethodBase by)
    {
        var code = by.GetMethodBody().GetILAsByteArray();
        for (int k = 0; k + 4 < code.Length; k++)
        {
            if (code[k] != Call) continue;
            MethodBase called = null;
            try
            {
                called = by.Module.ResolveMethod(BitConverter.ToInt32(code, k + 1));
            }
            catch (ArgumentException)
            {
            }
            if (called != null) yield return called;
        }
    }

    [TestCaseSource(nameof(Lists))]
    public void APlacesListIsMadeWithoutTheListOfAll(Type list)
    {
        Assert.That(CalledBy(list.TypeInitializer).Where(m => m.DeclaringType == typeof(PlaceList)).Select(m => m.Name), Is.Empty);
    }

    [Test]
    public void ACallInAPlacesListIsSeen() =>
        Assert.That(CalledBy(typeof(StiltGround).TypeInitializer).Select(m => m.Name), Has.Member(nameof(PlacePeopled.Peopled)));
}
