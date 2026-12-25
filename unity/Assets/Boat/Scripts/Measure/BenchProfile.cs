using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Profiling;

// The bench's profile of a view in a development build (-bench-profile <folder>): so many frames of Unity's profiler into <view>.raw, after the view's measuring, or from its start or so many seconds in with -bench-profile-from.
public sealed class BenchProfile
{
    const string FolderFlag = "-bench-profile", FromFlag = "-bench-profile-from", FramesFlag = "-bench-profile-frames", StacksFlag = "-bench-profile-stacks", AtTheStart = "begin";
    const int MostMemory = 512 * 1024 * 1024;

    readonly string folder = SwitchValue.After(FolderFlag);
    readonly float from = SwitchValue.Number(FromFlag, 0f);

    public bool WhileMeasured { get; } = SwitchValue.After(FromFlag) == AtTheStart || SwitchValue.Number(FromFlag, out _);

    public IEnumerator SomeSecondsIn(string view)
    {
        if (from > 0f) yield return GameClock.WaitReal(from);
        yield return Taken(view);
    }

    public IEnumerator Taken(string view)
    {
        if (folder == null || !Debug.isDebugBuild) yield break;
        Directory.CreateDirectory(folder);
        Profiler.maxUsedMemory = MostMemory;
        Profiler.logFile = Path.Combine(folder, view + ".raw");
        Profiler.enableBinaryLog = true;
        Profiler.enableAllocationCallstacks = SwitchValue.Number(StacksFlag, 1f) > 0f;
        Profiler.enabled = true;
        int frames = (int)SwitchValue.Number(FramesFlag, 300f);
        for (int i = 0; i < frames; i++) yield return null;
        Profiler.enabled = false;
        Profiler.enableBinaryLog = false;
        Profiler.logFile = "";
    }
}
