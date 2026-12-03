// Runs EditMode tests through `unity command script eval` (the Pipeline test runner stalls here): the classes named in Only (every class with a [Test] method in the Editor's own assembly, Assets/Boat/Editor/Tests, and in each module's test assembly, Boat.<Module>.Tests in its Scripts/<Module>/Tests/ (R26), found by reflection, when List asks for them), a line a test, then a count a class; tests marked [Category("Long")] only when Long is yes. tools/check/tests.mjs fills in the three words and says which classes.
string only = "@@ONLY@@", longToo = "@@LONG@@", list = "@@LIST@@";
var r = new System.Text.StringBuilder();
var counts = new System.Text.StringBuilder();
int fails = 0;
var testAssemblies = new System.Collections.Generic.List<System.Reflection.Assembly>();
bool editorLoaded = false;
foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies())
{
    string an = a.GetName().Name;
    if (an == "Assembly-CSharp-Editor") editorLoaded = true;
    if (an == "Assembly-CSharp-Editor" || (an.StartsWith("Boat.") && an.EndsWith(".Tests"))) testAssemblies.Add(a);
}
if (!editorLoaded) return "FAIL no Assembly-CSharp-Editor loaded\n1 failed";
bool IsLong(System.Reflection.MemberInfo m)
{
    foreach (var c in m.GetCustomAttributes(typeof(NUnit.Framework.CategoryAttribute), true))
        if (((NUnit.Framework.CategoryAttribute)c).Name == "Long") return true;
    return false;
}
var types = new System.Collections.Generic.List<System.Type>();
foreach (var t in System.Linq.Enumerable.SelectMany(testAssemblies, x => x.GetTypes()))
{
    if (!t.IsClass || t.IsAbstract || t.IsGenericTypeDefinition) continue;
    foreach (var m in t.GetMethods())
        if (m.GetCustomAttributes(typeof(NUnit.Framework.TestAttribute), false).Length > 0) { types.Add(t); break; }
}
types.Sort((x, y) => string.CompareOrdinal(x.FullName, y.FullName));
if (list == "yes")
{
    foreach (var t in types) r.Append(t.Name).Append(IsLong(t) ? " long" : "").Append('\n');
    return r.ToString();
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
    foreach (var m in type.GetMethods())
    {
        if (m.GetCustomAttributes(typeof(NUnit.Framework.TestAttribute), false).Length == 0) continue;
        if (longToo != "yes" && (longClass || IsLong(m))) { left++; continue; }
        var ps = m.GetParameters();
        var cases = new System.Collections.Generic.List<object[]>();
        if (ps.Length == 0) cases.Add(new object[0]);
        else
        {
            var values = (NUnit.Framework.ValuesAttribute)ps[0].GetCustomAttributes(typeof(NUnit.Framework.ValuesAttribute), false)[0];
            var data = (object[])typeof(NUnit.Framework.ValuesAttribute).GetField("data", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(values);
            foreach (var v in data) cases.Add(new[] { v });
        }
        foreach (var args in cases)
        {
            ran++;
            string name = m.Name + (args.Length > 0 ? "(" + args[0] + ")" : "");
            try { m.Invoke(fixture, args); r.Append("pass " + name + "\n"); }
            catch (System.Reflection.TargetInvocationException e) when (e.InnerException is NUnit.Framework.SuccessException) { r.Append("pass " + name + "\n"); }
            catch (System.Reflection.TargetInvocationException e) { fails++; failed++; r.Append("FAIL " + type.Name + "." + name + ": " + e.InnerException.Message.Trim() + "\n"); }
        }
    }
    counts.Append("class " + type.Name + ": " + ran + " run" + (failed > 0 ? ", " + failed + " failed" : "") + (left > 0 ? ", " + left + " long left out" : "") + "\n");
}
r.Append(counts);
r.Append(ranClasses + " classes\n");
r.Append(fails == 0 ? "all passed" : fails + " failed");
return r.ToString();
