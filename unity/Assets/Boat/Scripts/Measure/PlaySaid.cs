using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// What a scripted player can ask of the running game besides walking (ScriptedPlayer): sounds says every sound that plays, the loudest at the ear first; memory <name> weighs what the game holds (BenchMemory, into <file>.memory.txt); beside <kind> <metres> stands before the nearest such loose thing and looks at it, close <left|right|both> <seconds> shuts a hand that long and opens it, thing says where it is now and who has it; lions says whether sea lions live on the island one is at and on which of the next days one comes, sand lays the raft on that island's landing, broken holds a sky half full of heaps, turned <name> <yaw> <pitch> <by> <degrees a second, 0 at once> keeps the 1st, 2nd, 4th, 8th and 30th frame after the look was turned (or, turned steadily, after half a second of it), lion says what the sea lion does and where the raft's oars are.
public sealed class PlaySaid
{
    Loose followed;

    static float N(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    static string F(System.FormattableString s) => s.ToString(CultureInfo.InvariantCulture);

    static IEnumerator Weighed(string view, string file)
    {
        yield return BenchMemory.Weigh(view, file);
        if (CommandLine.Has(BenchHeap.Flag)) BenchHeap.Weigh(view, file);
    }

    public IEnumerator Deed(string[] w, string file, System.Action<string> say)
    {
        switch (w[0])
        {
            case "sounds":
                return Sounding(say);
            case "memory":
                return Weighed(w[1], file);
            case "beside":
                return Beside((LooseKind)System.Enum.Parse(typeof(LooseKind), w[1]), N(w[2]), say);
            case "close":
                return Closes(w[1], N(w[2]));
            case "hold":
                Sailor.Mine.TestHands(w[1] is "left" or "both", w[1] is "right" or "both");
                return Says(say, "HOLDS " + w[1]);
            case "thing":
                return Says(say, followed == null ? "THING none" : F($"THING {followed.Kind} {followed.Id} is {followed.State}, who {followed.Who}, at {followed.transform.position:F2}, up {(followed.transform.rotation * Vector3.forward).y:0.00}"));
            case "lions":
                return Says(say, Lions());
            case "sand":
                return Sand(say);
            case "lion":
                return Says(say, Lion());
            case "broken":
                BenchScene.Weather(ViewWeather.Under(3f, new WeatherCells.Local { humidity = 0.8f, overcast = 0.5f }));
                return Says(say, "BROKEN heaps over half the sky");
            case "turned":
                return Turned(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(file), w[1]), N(w[2]), N(w[3]), N(w[4]), N(w[5]), say);
            default:
                return LitterTold.Deed(w, say) ?? CardTold.Deed(w, say);
        }
    }

    static IEnumerator Says(System.Action<string> say, string words)
    {
        say(words);
        yield break;
    }

    static float Heard(AudioSource a, Vector3 ear)
    {
        float far = (a.transform.position - ear).magnitude;
        float falls = a.rolloffMode == AudioRolloffMode.Custom ? a.GetCustomCurve(AudioSourceCurveType.CustomRolloff).Evaluate(far / a.maxDistance) : a.rolloffMode == AudioRolloffMode.Linear ? Mathf.InverseLerp(a.maxDistance, a.minDistance, far) : Mathf.Min(1f, a.minDistance / Mathf.Max(far, 0.01f));
        return a.volume * Mathf.Lerp(1f, falls, a.spatialBlend);
    }

    static IEnumerator Sounding(System.Action<string> say)
    {
        var ear = Object.FindAnyObjectByType<AudioListener>() is { } l ? l.transform.position : Camera.main.transform.position;
        var most = new Dictionary<string, (float loud, float far)>();
        for (int k = 0; k < 40; k++)
        {
            foreach (var a in Resources.FindObjectsOfTypeAll<AudioSource>())
            {
                if (!a.isPlaying) continue;
                string name = a.name + " / " + (a.clip != null ? a.clip.name : "made as it goes");
                float loud = Heard(a, ear);
                if (!most.TryGetValue(name, out var had) || had.loud < loud) most[name] = (loud, (a.transform.position - ear).magnitude);
            }
            yield return GameClock.WaitReal(0.25f);
        }
        var all = new List<KeyValuePair<string, (float loud, float far)>>(most);
        all.Sort((a, b) => b.Value.loud.CompareTo(a.Value.loud));
        say($"SOUNDS {all.Count} in ten seconds");
        foreach (var s in all.GetRange(0, Mathf.Min(all.Count, 24))) say(F($"SOUND {s.Value.loud:0.000} at {s.Value.far:0} m: {s.Key}"));
    }

    IEnumerator Beside(LooseKind kind, float metres, System.Action<string> say)
    {
        var s = Sailor.Mine;
        float Off(Loose x) => (x.transform.position - s.transform.position).sqrMagnitude;
        followed = null;
        foreach (var x in LooseThings.Instance.All)
            if (x != null && x.Kind == kind && x.State != LooseState.Used && x.gameObject.activeInHierarchy && (followed == null || Off(x) < Off(followed))) followed = x;
        if (followed == null)
        {
            say("THING no " + kind + " lies anywhere");
            yield break;
        }
        var at = followed.transform.position;
        var from = at + new Vector3(0f, 0f, -metres);
        if (Physics.Raycast(from + Vector3.up * 30f, Vector3.down, out var hit, 60f)) from.y = hit.point.y;
        s.Strand(from + Vector3.up * 0.1f, 0f);
        var thing = followed;
        s.TestLook(() => thing != null ? thing.transform.position : at);
        yield return GameClock.WaitReal(1.5f);
        say(F($"THING {kind} {followed.Id} is {followed.State} at {at:F2}"));
    }

    static IEnumerator Closes(string hand, float seconds)
    {
        Sailor.Mine.TestHands(hand != "right", hand != "left");
        yield return GameClock.WaitReal(seconds);
        Sailor.Mine.TestHands(false, false);
        yield return GameClock.WaitReal(0.3f);
    }

    static readonly int[] Kept = { 1, 2, 4, 8, 30 };

    static IEnumerator Turned(string path, float yaw, float pitch, float by, float pace, System.Action<string> say)
    {
        var s = Sailor.Mine;
        float now = yaw;
        s.TestLook(() => s.view.transform.position + Quaternion.Euler(pitch, now, 0f) * Vector3.forward * 1000f);
        yield return GameClock.WaitReal(3f);
        var end = new WaitForEndOfFrame();
        var pictures = new RenderTexture[Kept.Length];
        string took = "";
        float began = GameClock.RealSeconds;
        if (pace == 0f) now = yaw + by;
        else
            while (GameClock.RealSeconds - began < 0.5f)
            {
                now = yaw + pace * (GameClock.RealSeconds - began);
                yield return null;
            }
        float from = GameClock.RealSeconds;
        for (int frame = 0, k = 0; k < Kept.Length; frame++)
        {
            if (pace != 0f) now = yaw + pace * (GameClock.RealSeconds - began);
            yield return end;
            if (frame != Kept[k]) continue;
            pictures[k] = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32);
            ScreenCapture.CaptureScreenshotIntoRenderTexture(pictures[k]);
            took += F($" frame {frame} at {(GameClock.RealSeconds - from) * 1000f:0} ms looking {s.view.transform.eulerAngles.y:0.0};");
            k++;
        }
        s.TestLook(null);
        for (int k = 0; k < Kept.Length; k++)
        {
            var read = new Texture2D(pictures[k].width, pictures[k].height, TextureFormat.RGB24, false);
            RenderTexture.active = pictures[k];
            read.ReadPixels(new Rect(0, 0, read.width, read.height), 0, 0);
            RenderTexture.active = null;
            System.IO.File.WriteAllBytes($"{path}-{Kept[k]:00}.png", read.EncodeToPNG());
            Object.Destroy(read);
            Object.Destroy(pictures[k]);
            yield return null;
        }
        say("TURNED" + took);
    }

    static string Lions()
    {
        var at = Sailor.Mine.transform.position;
        if (AshoreAnimals.Instance == null || !AshoreAnimals.Instance.LionsNear(at, out long island, out _, out var centre)) return "LIONS none live here";
        var sky = SkyInScene.Handed;
        float hour = SlowSun.Now.ClockHour(sky.HourAt(GameClock.World, centre));
        long day = (long)System.Math.Round((GameClock.World / Pace.HourSeconds - hour) / 24.0);
        string days = "";
        for (int d = 0; d < 4; d++)
        {
            var (from, till) = SeaLionDays.Hours(AshoreAnimals.WorldSeed, island, day + d);
            days += SeaLionDays.Comes(AshoreAnimals.WorldSeed, island, day + d) ? F($" day {day + d} from {from:0.0} to {till:0.0};") : F($" day {day + d} none;");
        }
        return F($"LIONS live here, the island's middle {centre:F0}, hour {hour:0.0}:{days}");
    }

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static IEnumerator Sand(System.Action<string> say)
    {
        var s = Sailor.Mine;
        if (!AshoreAnimals.Instance.LionsNear(s.transform.position, out _, out var ground, out var centre))
        {
            say("SAND no lions' island here");
            yield break;
        }
        var way = ground.Seaward(ground.landing);
        var at = ground.landing;
        for (int k = 0; k < 200 && ground.Height(at) > -0.1f; k++) at += way * 0.5f;
        var raft = Raft();
        Castaway.Instance.Place(raft, new Vector3(at.x + centre.x, 0.3f, at.y + centre.y), Quaternion.LookRotation(new Vector3(-way.x, 0f, -way.y)));
        yield return GameClock.WaitReal(3f);
        say(F($"SAND the raft lies at {raft.transform.position:F1}, up {raft.OnSand.LiesUp}, ground there {ground.Height(at):0.00}"));
    }

    static string Lion()
    {
        string said = SeaLionKept.Now.text?.Invoke() ?? "";
        string oars = "";
        foreach (var x in LooseThings.Instance.All)
            if (x != null && SeaLionOars.Is(x.Id)) oars += F($" oar {x.Id} {x.State} at {x.transform.position:F1}, pinned {x.Pinned};");
        string does = SeaLionSaid.Read(said.Split('|')[0], out var now) ? F($"{now.does}, {(now.At(GameClock.World) - now.raft).magnitude:0.0} m from the raft, roused {now.roused}, took {now.took}") : "nothing kept";
        return $"LION {does}; {(oars.Length > 0 ? oars : "the oars are on the raft")}";
    }
}
