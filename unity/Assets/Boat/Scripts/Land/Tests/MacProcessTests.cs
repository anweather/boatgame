using System;
using System.Diagnostics;
using System.IO;
using NUnit.Framework;

// The Mac's own word on a running program (MacProcess), beside .NET's: when it began, its name, the time it has used, and one started with its words whole.
public class MacProcessTests
{
    static void OnAMacOnly()
    {
        if (UnityEngine.Application.platform != UnityEngine.RuntimePlatform.OSXEditor) Assert.Ignore("the Mac's own library");
    }

    [Test]
    public void ItsRecordIsReadAtItsPlaces()
    {
        var info = new byte[136];
        System.Text.Encoding.UTF8.GetBytes("Boat").CopyTo(info, 48);
        BitConverter.GetBytes(1767225600L).CopyTo(info, 120);
        BitConverter.GetBytes(250000L).CopyTo(info, 128);
        var (began, name) = MacProcess.Read(info);
        Assert.AreEqual("Boat", name);
        Assert.AreEqual(new DateTime(2026, 1, 1, 0, 0, 0, 250, DateTimeKind.Utc), began.ToUniversalTime());
        for (int i = 48; i < 64; i++) info[i] = (byte)'x';
        Assert.AreEqual(new string('x', 16), MacProcess.Read(info).name);
    }

    [Test]
    public void ThisRunIsToldAsDotNetTellsItAndOneThatEndedIsNot()
    {
        OnAMacOnly();
        using var me = Process.GetCurrentProcess();
        Assert.IsTrue(MacProcess.Runs(me.Id, out var began, out string name));
        Assert.Less(Math.Abs((began - me.StartTime).TotalSeconds), 0.05);
        Assert.IsNotEmpty(name);
        double used = MacProcess.ProcessorSeconds;
        me.Refresh();
        Assert.Less(Math.Abs(used - me.TotalProcessorTime.TotalSeconds), 0.5);
        using var brief = Process.Start("/usr/bin/true");
        brief.WaitForExit();
        Assert.IsFalse(MacProcess.Runs(brief.Id, out _, out _));
    }

    [Test]
    public void AnotherIsStartedWithEachWordWhole()
    {
        OnAMacOnly();
        string into = Path.Combine(Path.GetTempPath(), "boat mac process " + Guid.NewGuid().ToString("N"));
        try
        {
            MacProcess.Start("/bin/sh", new[] { "-c", "printf '%s|' \"$@\" > \"$0.part\" && mv \"$0.part\" \"$0\"", into, "a b", "c\"d", "" });
            for (int i = 0; i < 100 && !File.Exists(into); i++) System.Threading.Thread.Sleep(50);
            Assert.AreEqual("a b|c\"d||", File.ReadAllText(into));
            Assert.Throws<InvalidOperationException>(() => MacProcess.Start("/no/such/program", new string[0]));
        }
        finally { File.Delete(into); }
    }
}
