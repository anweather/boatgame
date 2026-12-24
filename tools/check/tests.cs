// Runs EditMode tests through `unity command script eval` (the Pipeline test runner stalls here): the classes named in Only (every class with a [Test] method in the Editor's own test assembly, Boat.Tests in Assets/Boat/Editor/Tests (R24), and in each module's test assembly, Boat.<Module>.Tests in its Scripts/<Module>/Tests/ (R26), found by reflection, when List asks for them), each class's [OneTimeSetUp] once before its tests and [OneTimeTearDown] once after, [SetUp] and [TearDown] round every test (the tear-downs in a finally, so they run on a failure too, B460), each [TestCase] and [TestCaseSource] case run with its arguments; a line a test, then a count a class; tests marked [Category("Long")] only when Long is yes. tools/check/tests.mjs fills in the three words and says which classes.
string only = "@@ONLY@@", longToo = "@@LONG@@", list = "@@LIST@@";
var r = new System.Text.StringBuilder();
var counts = new System.Text.StringBuilder();
int fails = 0;
var testAssemblies = new System.Collections.Generic.List<System.Reflection.Assembly>();
bool testsLoaded = false;
foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies())
{
    string an = a.GetName().Name;
    if (an == "Boat.Tests") testsLoaded = true;
    if (an.StartsWith("Boat.") && an.EndsWith(".Tests")) testAssemblies.Add(a);
}
if (!testsLoaded) return "FAIL no Boat.Tests loaded\n1 failed";
bool IsLong(System.Reflection.MemberInfo m)
{
    foreach (var c in m.GetCustomAttributes(typeof(NUnit.Framework.CategoryAttribute), true))
        if (((NUnit.Framework.CategoryAttribute)c).Name == "Long") return true;
    return false;
}
bool Has(System.Reflection.MemberInfo m, System.Type attribute) => m.GetCustomAttributes(attribute, true).Length > 0;
bool IsTest(System.Reflection.MethodInfo m) => Has(m, typeof(NUnit.Framework.TestAttribute)) || Has(m, typeof(NUnit.Framework.TestCaseAttribute)) || Has(m, typeof(NUnit.Framework.TestCaseSourceAttribute));
var types = new System.Collections.Generic.List<System.Type>();
foreach (var t in System.Linq.Enumerable.SelectMany(testAssemblies, x => x.GetTypes()))
{
    if (!t.IsClass || t.IsAbstract || t.IsGenericTypeDefinition) continue;
    foreach (var m in t.GetMethods())
        if (IsTest(m)) { types.Add(t); break; }
}
types.Sort((x, y) => string.CompareOrdinal(x.FullName, y.FullName));
if (list == "yes")
{
    foreach (var t in types) r.Append(t.Name).Append(IsLong(t) ? " long" : "").Append('\n');
    return r.ToString();
}
System.Collections.Generic.List<System.Reflection.MethodInfo> Marked(System.Type t, System.Type attribute, bool baseFirst)
{
    var found = new System.Collections.Generic.List<System.Reflection.MethodInfo>();
    foreach (var m in t.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static))
        if (Has(m, attribute) && m.GetParameters().Length == 0) found.Add(m);
    int Depth(System.Type d) { int n = 0; for (var b = d; b != null; b = b.BaseType) n++; return n; }
    found.Sort((x, y) => baseFirst ? Depth(x.DeclaringType).CompareTo(Depth(y.DeclaringType)) : Depth(y.DeclaringType).CompareTo(Depth(x.DeclaringType)));
    return found;
}
object[] ArgsOf(object item)
{
    if (item is NUnit.Framework.TestCaseData data) return data.Arguments;
    if (item is object[] many) return many;
    return new[] { item };
}
System.Collections.Generic.List<object[]> CasesOf(System.Type type, System.Reflection.MethodInfo m, out string problem)
{
    problem = null;
    var cases = new System.Collections.Generic.List<object[]>();
    var ps = m.GetParameters();
    foreach (NUnit.Framework.TestCaseAttribute tc in m.GetCustomAttributes(typeof(NUnit.Framework.TestCaseAttribute), true))
    {
        var given = tc.Arguments ?? new object[0];
        var args = new object[ps.Length];
        for (int i = 0; i < ps.Length; i++)
        {
            object v = i < given.Length ? given[i] : ps[i].DefaultValue;
            if (v != null && !ps[i].ParameterType.IsInstanceOfType(v)) v = System.Convert.ChangeType(v, ps[i].ParameterType, System.Globalization.CultureInfo.InvariantCulture);
            args[i] = v;
        }
        cases.Add(args);
    }
    foreach (NUnit.Framework.TestCaseSourceAttribute src in m.GetCustomAttributes(typeof(NUnit.Framework.TestCaseSourceAttribute), true))
    {
        var from = src.SourceType ?? type;
        const System.Reflection.BindingFlags any = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.FlattenHierarchy;
        object found = null;
        var field = from.GetField(src.SourceName ?? "", any);
        var prop = from.GetProperty(src.SourceName ?? "", any);
        var method = from.GetMethod(src.SourceName ?? "", any, null, System.Type.EmptyTypes, null);
        if (field != null) found = field.GetValue(field.IsStatic ? null : System.Activator.CreateInstance(from));
        else if (prop != null) found = prop.GetValue(prop.GetGetMethod(true).IsStatic ? null : System.Activator.CreateInstance(from));
        else if (method != null) found = method.Invoke(method.IsStatic ? null : System.Activator.CreateInstance(from), null);
        if (!(found is System.Collections.IEnumerable items)) { problem = "its [TestCaseSource(\"" + src.SourceName + "\")] was not found"; return cases; }
        foreach (var item in items) cases.Add(ArgsOf(item));
    }
    if (cases.Count == 0)
    {
        if (ps.Length == 0) cases.Add(new object[0]);
        else
        {
            var values = (NUnit.Framework.ValuesAttribute)ps[0].GetCustomAttributes(typeof(NUnit.Framework.ValuesAttribute), false)[0];
            var data = (object[])typeof(NUnit.Framework.ValuesAttribute).GetField("data", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(values);
            foreach (var v in data) cases.Add(new[] { v });
        }
    }
    return cases;
}
string Why(System.Exception e)
{
    while (e is System.Reflection.TargetInvocationException && e.InnerException != null) e = e.InnerException;
    return e.Message.Trim();
}
bool Passed(System.Exception e)
{
    while (e is System.Reflection.TargetInvocationException && e.InnerException != null) e = e.InnerException;
    return e is NUnit.Framework.SuccessException || e is NUnit.Framework.IgnoreException;
}
string Call(System.Collections.Generic.List<System.Reflection.MethodInfo> ms, object on)
{
    string first = null;
    foreach (var m in ms)
    {
        try { m.Invoke(m.IsStatic ? null : on, null); }
        catch (System.Exception e) { if (first == null) first = m.Name + ": " + Why(e); }
    }
    return first;
}
var wanted = new System.Collections.Generic.HashSet<string>(only.Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries));
int ranClasses = 0;
foreach (var type in types)
{
    if (!wanted.Contains(type.Name)) continue;
    ranClasses++;
    int ran = 0, failed = 0, left = 0;
    bool longClass = IsLong(type);
    var fixture = System.Activator.CreateInstance(type);
    var setUp = Marked(type, typeof(NUnit.Framework.SetUpAttribute), true);
    var tearDown = Marked(type, typeof(NUnit.Framework.TearDownAttribute), false);
    var oneSetUp = Marked(type, typeof(NUnit.Framework.OneTimeSetUpAttribute), true);
    var oneTearDown = Marked(type, typeof(NUnit.Framework.OneTimeTearDownAttribute), false);
    string before = Call(oneSetUp, fixture);
    try
    {
        foreach (var m in type.GetMethods())
        {
            if (!IsTest(m)) continue;
            if (longToo != "yes" && (longClass || IsLong(m))) { left++; continue; }
            var cases = CasesOf(type, m, out string problem);
            if (problem != null) { ran++; fails++; failed++; r.Append("FAIL " + type.Name + "." + m.Name + ": not run, " + problem + "\n"); }
            foreach (var args in cases)
            {
                ran++;
                string name = m.Name + (args.Length > 0 ? "(" + string.Join(", ", System.Linq.Enumerable.Select(args, a => a == null ? "null" : a.ToString())) + ")" : "");
                string why = before == null ? null : "its [OneTimeSetUp] " + before;
                if (why == null)
                {
                    try
                    {
                        why = Call(setUp, fixture);
                        if (why != null) why = "its [SetUp] " + why;
                        else
                        {
                            try { m.Invoke(fixture, args); }
                            catch (System.Exception e) when (!Passed(e)) { why = Why(e); }
                            catch (System.Exception e) { string said = Why(e); if (said.Length > 0) r.Append("left out " + type.Name + "." + name + ": " + said + "\n"); }
                        }
                    }
                    finally
                    {
                        string after = Call(tearDown, fixture);
                        if (after != null && why == null) why = "its [TearDown] " + after;
                    }
                }
                if (why == null) r.Append("pass " + name + "\n");
                else { fails++; failed++; r.Append("FAIL " + type.Name + "." + name + ": " + why + "\n"); }
            }
        }
    }
    finally
    {
        string after = Call(oneTearDown, fixture);
        if (after != null) { fails++; failed++; r.Append("FAIL " + type.Name + ": its [OneTimeTearDown] " + after + "\n"); }
    }
    counts.Append("class " + type.Name + ": " + ran + " run" + (failed > 0 ? ", " + failed + " failed" : "") + (left > 0 ? ", " + left + " long left out" : "") + "\n");
}
r.Append(counts);
r.Append(ranClasses + " classes\n");
r.Append(fails == 0 ? "all passed" : fails + " failed");
return r.ToString();
