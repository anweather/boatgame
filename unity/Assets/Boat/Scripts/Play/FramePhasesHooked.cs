using System.Text;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;

// The frame phases' hooks in Unity's player loop and the engine's own markers watched (T83, T81): each phase marked on the game's clock's ticks, the sums in FramePhases.cs.
public sealed partial class FramePhases
{
    bool installed;
    readonly PictureRoom room = new();

    public double BroughtIn { get; private set; }

    void Stall()
    {
        Mark(4);
        if (StallMs <= 0.0) return;
        long until = StallUntil(GameClock.Ticks, GameClock.TicksASecond);
        while (GameClock.Ticks < until) { }
        StallCounts();
    }

    static readonly string[] Watched = { "Present", "WaitFor", "Shader", "PipelineState", "Upload", "CreateGPUProgram", "AwakeFromLoad", "GC.Collect", "Readback", "Flush", "Fence", "Residen" };
    readonly System.Collections.Generic.List<(string name, ProfilerRecorder recorder)> markers = new();

    void WatchMarkers()
    {
        if (!UnityEngine.Debug.isDebugBuild) return;
        var all = new System.Collections.Generic.List<ProfilerRecorderHandle>();
        ProfilerRecorderHandle.GetAvailable(all);
        foreach (var h in all)
        {
            var d = ProfilerRecorderHandle.GetDescription(h);
            if (d.UnitType != ProfilerMarkerDataUnit.TimeNanoseconds) continue;
            foreach (var w in Watched)
                if (d.Name.Contains(w)) { markers.Add((d.Name, new ProfilerRecorder(h, 8, ProfilerRecorderOptions.Default | ProfilerRecorderOptions.StartImmediately))); break; }
        }
        UnityEngine.Debug.Log($"FRAME PHASES watching {markers.Count} markers: {string.Join(", ", markers.ConvertAll(m => m.name))}");
    }

    public string Marked
    {
        get
        {
            if (markers.Count == 0) return "";
            var sb = new StringBuilder();
            foreach (var (name, r) in markers)
            {
                if (!r.Valid) continue;
                long most = 0;
                for (int i = 0; i < r.Count; i++) most = System.Math.Max(most, r.GetSample(i).Value);
                if (most >= 500000) sb.Append(sb.Length == 0 ? "|" : ",").Append(name.Replace(' ', '_')).Append(':').Append((most / 1e6).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture));
            }
            return sb.Length > 0 ? sb.Append('|').ToString() : "";
        }
    }

    public void Install(bool forTheLongestAlone = false)
    {
        if (!forTheLongestAlone && !measured)
        {
            measured = true;
            WatchMarkers();
        }
        if (installed) return;
        installed = true;
        FrameShare.Now.Room = room.Left;
        var loop = PlayerLoop.GetCurrentPlayerLoop();
        Hook(ref loop, typeof(Initialization), StartOfFrame);
        Hook(ref loop, typeof(EarlyUpdate), () => Mark(1));
        Hook(ref loop, typeof(FixedUpdate), Step);
        Hook(ref loop, typeof(PreUpdate), () => Mark(3));
        Hook(ref loop, typeof(Update), Stall);
        Hook(ref loop, typeof(PreLateUpdate), () => Mark(5));
        Hook(ref loop, typeof(PostLateUpdate), () => Mark(6));
        HookBefore(ref loop, typeof(PostLateUpdate), typeof(PostLateUpdate.FinishFrameRendering), () => Mark(7));
        HookBefore(ref loop, typeof(PostLateUpdate), typeof(PostLateUpdate.PresentAfterDraw), () => Mark(8));
        HookBefore(ref loop, typeof(PostLateUpdate), typeof(PostLateUpdate.PlayerSendFramePostPresent), () => Mark(9));
        Hook(ref loop, typeof(TimeUpdate), () => Mark(10));
        PlayerLoop.SetPlayerLoop(loop);
    }

    static void Hook(ref PlayerLoopSystem loop, System.Type phase, PlayerLoopSystem.UpdateFunction run)
    {
        var subs = loop.subSystemList;
        for (int i = 0; i < subs.Length; i++)
        {
            if (subs[i].type != phase) continue;
            var inner = subs[i].subSystemList ?? new PlayerLoopSystem[0];
            var more = new PlayerLoopSystem[inner.Length + 1];
            more[0] = new PlayerLoopSystem { type = typeof(FramePhases), updateDelegate = run };
            System.Array.Copy(inner, 0, more, 1, inner.Length);
            subs[i].subSystemList = more;
            return;
        }
    }

    static void HookBefore(ref PlayerLoopSystem loop, System.Type phase, System.Type before, PlayerLoopSystem.UpdateFunction run)
    {
        var subs = loop.subSystemList;
        for (int i = 0; i < subs.Length; i++)
        {
            if (subs[i].type != phase) continue;
            var inner = subs[i].subSystemList ?? new PlayerLoopSystem[0];
            int at = System.Array.FindIndex(inner, s => s.type == before);
            if (at < 0) return;
            var more = new PlayerLoopSystem[inner.Length + 1];
            System.Array.Copy(inner, 0, more, 0, at);
            more[at] = new PlayerLoopSystem { type = typeof(FramePhases), updateDelegate = run };
            System.Array.Copy(inner, at, more, at + 1, inner.Length - at);
            subs[i].subSystemList = more;
            return;
        }
    }

    void Mark(int phase) => MarkAt(phase, GameClock.Ticks);

    void Step() => StepAt(GameClock.Ticks);

    void StartOfFrame()
    {
        FrameStarts(GameClock.Ticks, GameClock.TicksASecond);
        BroughtIn = FrameShare.Now.SpentMs;
        room.Starts(GameClock.WorkerSeconds, Worked, BroughtIn);
    }
}
