using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

// The bench's way toward an island (BenchView.arrive), the camera carried at a steady speed; with a sail (-bench-sail) from 15 km, each 250 m said whether the island is drawn as high as its own shape stands (<file>.seen.txt), and the heap before and after with what the island maker, the far view and the birds hold.
public sealed class BenchSail
{
    const string Seen = ".seen", FilmFlag = "-bench-film", FilmRateFlag = "-bench-film-rate", SpeedFlag = "-bench-sail-speed", WeighFlag = "-bench-weigh";
    const float IdleWithin = 60f;
    const double MB = 1048576.0;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    struct Sample { public bool made, far, near; public string detail; public float drawn, want; }

    readonly FrameMeter meter;
    readonly BenchFiles files;
    double settledFrom;
    string heldFrom;

    public BenchSail(FrameMeter meter, BenchFiles files)
    {
        this.meter = meter;
        this.files = files;
        files[Seen].AppendLine("view,off_km,step,far,near,drawn_px,want_px,ok,heap_mb");
    }

    static float Starts(BenchView v, IslandPlan p) => v.past ? BenchViews.From(v) + p.half : BenchViews.From(v);

    static Vector3 Eye(BenchView v, IslandPlan p, float along, float level) => v.past ? BenchViews.SailAt(p, along, level) : BenchViews.ArriveAt(p, along + BenchViews.OffShore(v, p), level);

    static int Seed => SkyInScene.Handed.Here ? SkyInScene.Handed.Seed : 1;

    public IEnumerator Before(BenchView v)
    {
        var p = BenchViews.Arriving(v.arrive, Seed);
        Camera.main.transform.position = Eye(v, p, Starts(v, p), SeaInScene.Handed.Level);
        yield return Idle();
        settledFrom = Settled();
        heldFrom = Held();
    }

    public IEnumerator Arrive(BenchView v)
    {
        int seed = Seed;
        var p = BenchViews.Arriving(v.arrive, seed);
        var cam = Camera.main.transform;
        float level = SeaInScene.Handed.Here ? SeaInScene.Handed.Level : 0f;
        float speed = v.sail ? SwitchValue.Number(SpeedFlag, BenchViews.SailSpeed) : BenchViews.ArriveSpeed;
        float from = Starts(v, p), to = v.past ? -from : BenchViews.To(v);
        float seconds = (from - to) / speed, nextSample = from;
        int samples = 0, wanted = 0;
        var failing = new List<string>();
        double heapFrom = Heap();
        Film(v, seconds);
        float start = GameClock.RealSeconds;
        while (GameClock.RealSeconds - start < seconds)
        {
            float along = from - (GameClock.RealSeconds - start) * speed;
            cam.position = Eye(v, p, along, level);
            if (v.past) cam.rotation = BenchViews.Toward(p, cam.position);
            yield return null;
            if (!v.sail || along > nextSample) continue;
            nextSample -= BenchViews.SailEvery;
            samples++;
            float off = v.past ? new Vector2(cam.position.x - p.centre.x, cam.position.z - p.centre.y).magnitude - p.half : along;
            var s = Look(p, seed, off, cam, level);
            if (s.want >= BenchViews.SailClearly) wanted++;
            bool ok = s.drawn >= BenchViews.SailPixel || s.want < BenchViews.SailClearly || s.made && s.far;
            if (!ok) failing.Add((off / 1000f).ToString("0.00", Inv));
            files[Seen].AppendLine(string.Format(Inv, "{0},{1:0.00},{2},{3},{4},{5:0.00},{6:0.00},{7},{8:0.0}", v.name, off / 1000f, s.detail, s.far ? 1 : 0, s.near ? 1 : 0, s.drawn, s.want, ok ? "ok" : "UNSEEN", Heap()));
        }
        if (!v.sail) yield break;
        string where = failing.Count > 0 ? ": " + string.Join(" ", failing) + " km" : "";
        string path = v.past ? $"past it 0.5 km off its reach, from {from / 1000f:0.#} km before its middle to as far beyond" : $"from {from / 1000f:0.#} to {to / 1000f:0.#} km off its reach";
        files.Add(Seen, $"# {v.name}: {samples} samples each {BenchViews.SailEvery:0} m {path} at {speed:0} m/s, {wanted} where its own shape stands {BenchViews.SailClearly} px over the horizon, {failing.Count} with nothing of it drawn a pixel high{where}; the managed heap {heapFrom:0} MB at the start, {Heap():0} MB at the end");
    }

    void Film(BenchView v, float seconds)
    {
        string film = SwitchValue.After(FilmFlag);
        if (film != null && v.sail) meter.Record(Path.Combine(film, v.name), seconds, SwitchValue.Number(FilmRateFlag, 6f));
    }

    public IEnumerator After(BenchView v, bool last)
    {
        yield return Idle();
        files[Seen].AppendLine($"# {v.name}: the managed heap after a full collection {settledFrom:0.0} MB before the sail, {Settled():0.0} MB after it");
        files[Seen].AppendLine($"# {v.name} held before: {heldFrom}");
        files[Seen].AppendLine($"# {v.name} held after: {Held()}");
        if (last && CommandLine.Has(WeighFlag)) Weigh();
        files.Write(Seen);
    }

    static IEnumerator Idle()
    {
        float until = GameClock.RealSeconds + IdleWithin;
        while (GameClock.RealSeconds < until)
        {
            var cam = Camera.main.transform.position;
            if (!(IslandPlan.Source is MadeIslands made) || made.Busy(new Vector2(cam.x, cam.z)) == 0 && IslandPlan.Making == 0 && (Islands.Instance == null || Islands.Instance.Ready)) break;
            yield return null;
        }
        for (int i = 0; i < 30; i++) yield return null;
    }

    static string Held()
    {
        var made = IslandPlan.Source as MadeIslands;
        return $"the island maker: {(made != null ? made.Holding() : "off")}; the far view: {(FarShapes.Instance != null ? FarShapes.Instance.Holding() : "none")}; raised: {(Islands.Instance != null ? Islands.Instance.Built : 0)}; birds: {Colony.Holding()}";
    }

    void Weigh()
    {
        double was = Settled();
        files[Seen].AppendLine($"# weighed at the end: {was:0.0} MB as it is");
        void Less(string what, System.Action letGo)
        {
            letGo();
            double now = Settled();
            files[Seen].AppendLine($"# weighed at the end: {now:0.0} MB with {what} let go ({was - now:0.0} MB)");
            was = now;
        }
        Less("the birds' colonies", Colony.Forget);
        Less("the raised islands", () => Islands.Instance?.DropAll());
        Less("the far shapes", () => FarShapes.Instance?.LetGoAll());
        Less("the island maker's islands", MadeIslands.Stop);
    }

    static double Settled()
    {
        System.GC.Collect();
        System.GC.WaitForPendingFinalizers();
        System.GC.Collect();
        return System.GC.GetTotalMemory(true) / MB;
    }

    static double Heap() => System.GC.GetTotalMemory(false) / MB;

    static Sample Look(IslandPlan asked, int seed, float off, Transform cam, float level)
    {
        var near = new List<IslandPlan>();
        IslandPlan.Near(seed, asked.centre, 10f, near);
        var plan = near.Find(q => (q.centre - asked.centre).sqrMagnitude < 1f) ?? asked;
        var shape = WorldShapes.Now;
        float eye = cam.position.y - level, fov = Camera.main.fieldOfView, rows = Screen.height;
        float Pixels(float high) => ViewSums.PixelsOver(shape, high, off, eye, fov, rows);
        var r = new Sample { made = !plan.outline, detail = plan.outline ? "outline" : plan.coarse ? "coarse" : "whole", near = Islands.Instance != null && Islands.Instance.ShowsNear(plan), far = FarShapes.DrewLast(new IslandSeen(plan), out float top) };
        r.want = Pixels(Mathf.Max(plan.peak, 1f));
        r.drawn = r.near ? r.want : r.far ? Pixels(top) : 0f;
        return r;
    }
}
