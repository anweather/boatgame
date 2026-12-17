// Every core test project's (Tests.props links it, T180): at the end of a run, one line naming the long tests ([Category("Long")]) it left out, by class, so a plain run's count never passes for them; node tools/check/long.mjs runs the ones that name a change.
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Interfaces;

[assembly: LongSkipped.Ran]

[SetUpFixture]
public class LongSkipped
{
    static readonly ConcurrentDictionary<string, bool> ran = new();

    [AttributeUsage(AttributeTargets.Assembly)]
    public sealed class RanAttribute : Attribute, ITestAction
    {
        public ActionTargets Targets => ActionTargets.Test;

        public void BeforeTest(ITest test)
        {
            if (test.Method != null && test.TypeInfo != null) ran[Key(test.TypeInfo.Type, test.Method.Name)] = true;
        }

        public void AfterTest(ITest test)
        {
        }
    }

    static string Key(Type type, string method) => type.FullName + "." + method;

    static bool Long(MemberInfo m) => m.GetCustomAttributes<CategoryAttribute>(true).Any(c => c.Name == "Long");

    static bool IsTest(MethodInfo m) => m.GetCustomAttributes(true).Any(a => a is ITestBuilder || a is ISimpleTestBuilder);

    public static string Said(Assembly assembly, Func<Type, string, bool> wasRun)
    {
        var left = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract)
            .Select(t => (type: t, tests: t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .Where(m => IsTest(m) && (Long(t) || Long(m)) && !wasRun(t, m.Name)).Select(m => m.Name).Distinct().Count()))
            .Where(x => x.tests > 0)
            .OrderBy(x => x.type.Name)
            .ToList();
        if (left.Count == 0) return null;
        return $"long tests not run: {left.Sum(x => x.tests)} in {left.Count} classes ({string.Join(", ", left.Select(x => $"{x.type.Name} {x.tests}"))}); node tools/check/long.mjs runs those that name a change";
    }

    [OneTimeTearDown]
    public void Say()
    {
        var line = Said(typeof(LongSkipped).Assembly, (t, m) => ran.ContainsKey(Key(t, m)));
        if (line != null) Console.Error.WriteLine(line);
    }
}
