// Runs the EditMode tests through `unity command script eval` (the Pipeline test runner stalls here).
var r = new System.Text.StringBuilder();
int fails = 0;
foreach (var type in new[] { typeof(SeaAndHullTests), typeof(PartsTests), typeof(WeatherTests), typeof(IslandTests), typeof(BirdTests), typeof(FishTests), typeof(VoiceTests), typeof(SaveTests), typeof(SettingsTests), typeof(MarksTests), typeof(PaceTests), typeof(WashUpTests), typeof(FlaxTests), typeof(LoomTests) })
{
    var fixture = System.Activator.CreateInstance(type);
    foreach (var m in type.GetMethods())
    {
        if (m.GetCustomAttributes(typeof(NUnit.Framework.TestAttribute), false).Length == 0) continue;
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
            string name = m.Name + (args.Length > 0 ? "(" + args[0] + ")" : "");
            try { m.Invoke(fixture, args); r.Append("pass " + name + "\n"); }
            catch (System.Reflection.TargetInvocationException e) { fails++; r.Append("FAIL " + name + ": " + e.InnerException.Message.Trim() + "\n"); }
        }
    }
}
r.Append(fails == 0 ? "all passed" : fails + " failed");
return r.ToString();
