using System.Collections;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

// A hurried passage filmed (-passage-film): the world moved to FilmLead of its time before an ordinary weather's first signs, so one is told and passes, then the player sits and looks back over the boat for FilmFor real seconds: <folder>/film/*.jpg, film.csv and film.wav (CityPassage). The pictures are read back and written off the main thread, so the filming does not slow what it films.
public sealed class PassageFilm
{
    const float FilmFor = 120f, FilmLead = 400f, Every = 1f / 15f, Aside = 40f, Astern = 25f, WrittenWithin = 20f;
    const double LooksFor = 8 * 3600.0, LooksEach = 30.0;
    const int Width = 960, Height = 540, Quality = 82;

    readonly Boat boat;
    readonly Autopilot pilot;
    readonly int seed;
    readonly string folder;
    readonly Hurrying h = Hurrying.Instance;
    readonly bool flip = SystemInfo.graphicsUVStartsAtTop;
    int told, written;

    public PassageFilm(Boat boat, Autopilot pilot, int seed, string folder)
    {
        this.boat = boat;
        this.pilot = pilot;
        this.seed = seed;
        this.folder = folder;
    }

    public IEnumerator Play()
    {
        pilot.offWind = CityPassage.RunsOffWind;
        if (!BeforeTheNextWeather())
        {
            CityPassage.Say("FILM FAILED: no ordinary weather's signs within eight hours here");
            yield break;
        }
        yield return MeasurerWait.Real(8f);
        var films = Path.Combine(folder, "film");
        Directory.CreateDirectory(films);
        foreach (var old in Directory.GetFiles(films, "*.jpg")) File.Delete(old);
        yield return PassageCrew.Sit();
        var looked = boat.transform;
        Sailor.Mine.TestLook(() => looked.position + looked.right * Aside - looked.forward * Astern);
        var meter = SoundMeter.Instance;
        if (meter != null) meter.Record(Path.Combine(folder, "film.wav"), FilmFor);
        for (var shots = Shots(films); shots.MoveNext();) yield return shots.Current;
        yield return MeasurerWait.Real(1f);
        Sailor.Mine.TestLook(null);
        yield return PassageCrew.Stand();
    }

    bool BeforeTheNextWeather()
    {
        var at = new Vector2(boat.transform.position.x, boat.transform.position.z);
        double now = GameClock.World, best = double.NaN;
        string name = "";
        var pace = Pace.Settings;
        float shift = SkyInScene.Handed.Here ? SkyInScene.Handed.HourShift : 0f;
        foreach (var kind in WeatherKinds.All)
        {
            if (kind == Storms.Weather) continue;
            float lead = Mathf.Min(kind.Lead(pace), Hurrying.LooksFurthest);
            if (lead <= 0f) continue;
            double arrives = WeatherKinds.Next(kind, seed, at, now + FilmLead + lead, 0f, pace, LooksFor, LooksEach, shift);
            if (double.IsNaN(arrives) || arrives - lead >= best) continue;
            best = arrives - lead;
            name = kind.ToString();
        }
        if (double.IsNaN(best)) return false;
        GameClock.MoveWorldTo(best - FilmLead);
        CityPassage.Say(CityPassage.F("FILM the world moved to {0:0} s, {1:0} s of the world's time before {2}'s first signs at ({3:0}, {4:0})", GameClock.World, FilmLead, name, at.x, at.y));
        return true;
    }

    IEnumerator Shots(string films)
    {
        var full = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32);
        var small = new RenderTexture(Width, Height, 0, RenderTextureFormat.ARGB32);
        var rows = new StringBuilder("shot,real_s,world_s,hour,times,top,told\n");
        float began = GameClock.RealSeconds, nextShot = 0f;
        int shot = 0;
        told = h.Told;
        var endOfFrame = new WaitForEndOfFrame();
        while (GameClock.RealSeconds - began < FilmFor)
        {
            yield return endOfFrame;
            float t = GameClock.RealSeconds - began;
            string toldNow = ToldNow(t);
            if (t < nextShot && toldNow == "") continue;
            nextShot = Mathf.Max(nextShot + Every, t);
            ScreenCapture.CaptureScreenshotIntoRenderTexture(full);
            Graphics.Blit(full, small);
            Write(small, Path.Combine(films, CityPassage.F("{0:0000}.jpg", shot)));
            rows.AppendLine(CityPassage.F("{0},{1:0.000},{2:0.0},{3:0.00},{4:0.00},{5:0.00},{6}", shot, t, GameClock.World, SkyInScene.Handed.Here ? SkyInScene.Handed.Hour : -1f, GameClock.Multiplier, h.Top, toldNow));
            shot++;
        }
        float waitWritten = GameClock.RealSeconds + WrittenWithin;
        while (written < shot && GameClock.RealSeconds < waitWritten) yield return null;
        File.WriteAllText(Path.Combine(folder, "film.csv"), rows.ToString());
        full.Release();
        small.Release();
        Object.Destroy(full);
        Object.Destroy(small);
        CityPassage.Say(CityPassage.F("FILM {0} pictures over {1:0} real s, {2:0.0} a second; told {3} in all", shot, FilmFor, shot / FilmFor, h.Told));
    }

    string ToldNow(float t)
    {
        if (h.Told == told) return "";
        told = h.Told;
        string now = h.LastTold.ToString();
        CityPassage.Say(CityPassage.F("FILM told {0} at {1:0.0} real s into the film, the whole game {2:0.00} times as fast", now, t, GameClock.Multiplier));
        return now;
    }

    void Write(RenderTexture picture, string file) => AsyncGPUReadback.Request(picture, 0, TextureFormat.RGB24, done =>
    {
        if (done.hasError) return;
        var bytes = done.GetData<byte>().ToArray();
        Task.Run(() =>
        {
            if (flip) Upright(bytes);
            File.WriteAllBytes(file, ImageConversion.EncodeArrayToJPG(bytes, GraphicsFormat.R8G8B8_SRGB, Width, Height, 0, Quality));
            Interlocked.Increment(ref written);
        });
    });

    static void Upright(byte[] bytes)
    {
        const int row = Width * 3;
        var swap = new byte[row];
        for (int y = 0; y < Height / 2; y++)
        {
            System.Buffer.BlockCopy(bytes, y * row, swap, 0, row);
            System.Buffer.BlockCopy(bytes, (Height - 1 - y) * row, bytes, y * row, row);
            System.Buffer.BlockCopy(swap, 0, bytes, (Height - 1 - y) * row, row);
        }
    }
}
