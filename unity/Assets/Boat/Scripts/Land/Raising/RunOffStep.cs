using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// An island that runs with water after rain (#1748, -after-the-rain) in Unity: every high island within SeenWithin has its gullies found once and what runs in them worked out from the world's clock and the weather's past, both off the main thread; one mesh an island, made the first time it runs, is drawn before the island itself or its far shape alike, and not at all while it is dry. The nearest mouths' brown fans are handed to the sea (SeaRunOff), but only those the eye has in its picture and is near enough to tell, for the sea's pixels cost more while there is one, and the loud streams to the ear (RunOffHeard). Its look is a file (Resources/Run off), so a build has its shader.
public sealed class RunOffStep : RaisingStep
{
    sealed class Running
    {
        public IslandPlan plan;
        public RunOffGround ground;
        public RunOffShape shape;
        public RunOffNow now, drawn;
        public WeatherThen then;
        public System.Func<Vector2, double, float> rain;
        public Task making, working;
        public Mesh mesh;
        public MaterialPropertyBlock block;
        public readonly Vector4[] rows = new Vector4[RunOffNow.Rows];
        public readonly Fan[] fans = new Fan[RunOffGround.MostStreams];
        public bool runs, coarse, kept;
        public float nextWork;
    }

    public const float SeenWithin = 9000f, LooksEvery = 3f, WorksEvery = 1f, LeastPeak = 40f, FanHigh = 40f;
    const string Look = "Run off";

    static readonly int RowsId = Shader.PropertyToID("_RunOff"), WindId = Shader.PropertyToID("_RunOffWind"), SpanId = Shader.PropertyToID("_RunOffSpan");

    readonly Dictionary<Vector2, Running> running = new();
    readonly List<IslandPlan> near = new();
    readonly List<Vector2> gone = new();
    readonly List<(float off, Vector2 mouth, Vector2 seaward, Fan fan)> mouths = new();
    readonly Plane[] seen = new Plane[6];
    Material look;
    float nextLook;

    public override bool Taken => AfterTheRain.On;
    public override int RaiseOrder => 58;
    public override int DrawRound => 1;

    public override void Begin(Islands islands) => nextLook = 0f;

    public override void End(Islands islands)
    {
        foreach (var r in running.Values) Let(r);
        running.Clear();
        SeaRunOff.None();
    }

    static void Let(Running r)
    {
        RunOffHeard.Tell(r.plan.centre, null);
        RaisedIsland.Destroy(r.mesh);
        r.mesh = null;
    }

    public override void EveryFrame(Islands islands)
    {
        var eye = Camera.main;
        if (eye == null || IslandWorld.Current.Source is not IRunOffSource source || SkyInScene.Handed is not { Here: true } sky) return;
        var from = eye.transform.position;
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(LooksEvery);
            Around(islands.seed, new Vector2(from.x, from.z), source);
        }
        foreach (var r in running.Values)
        {
            Works(r, sky);
            if (r.runs) Drawn(r, eye, from);
        }
        GeometryUtility.CalculateFrustumPlanes(eye, seen);
        Fans(new Vector2(from.x, from.z), sky);
    }

    void Around(int seed, Vector2 at, IRunOffSource source)
    {
        IslandPlan.Near(seed, at, SeenWithin, near);
        foreach (var r in running.Values) r.kept = false;
        foreach (var plan in near)
        {
            if (plan.outline) continue;
            if (running.TryGetValue(plan.centre, out var had))
            {
                had.kept = true;
                if (!had.coarse || plan.coarse || had.making is { IsCompleted: false } || had.working is { IsCompleted: false }) continue;
                Let(had);
            }
            running[plan.centre] = Found(plan, source);
        }
        gone.Clear();
        foreach (var pair in running)
            if (!pair.Value.kept) gone.Add(pair.Key);
        foreach (var key in gone)
        {
            Let(running[key]);
            running.Remove(key);
        }
    }

    static Running Found(IslandPlan plan, IRunOffSource source)
    {
        var r = new Running { plan = plan, coarse = plan.coarse, kept = true };
        r.making = LowWork.OutOfSight(() =>
        {
            var ground = source.RunOff(plan);
            if (ground.highest < LeastPeak || ground.falls.Count == 0 && ground.streams.Count == 0) return;
            r.ground = ground;
            r.shape = RunOffShape.Of(ground);
            r.now = new RunOffNow(ground, plan.half);
        });
        return r;
    }

    static void Works(Running r, ISky sky)
    {
        if (!r.making.IsCompletedSuccessfully || r.now == null) return;
        if (r.working is { IsCompletedSuccessfully: true })
        {
            r.working = null;
            r.runs = r.now.Falls || r.now.Streams;
            System.Array.Copy(r.now.rows, r.rows, r.rows.Length);
            System.Array.Copy(r.now.fans, r.fans, r.now.fans.Length);
            Told(r);
        }
        if (r.working != null || !GameClock.Reached(r.nextWork)) return;
        r.nextWork = GameClock.Next(WorksEvery);
        if (r.then == null || !r.then.Holds(sky.Seed, Pace.Settings, sky.HourShift))
        {
            r.then = new WeatherThen(sky.Seed, Pace.Settings, sky.HourShift);
            r.rain = r.then.RainRound(r.plan.centre);
            r.now = new RunOffNow(r.ground, r.plan.half);
        }
        double now = GameClock.World;
        r.working = LowWork.OutOfSight(() => r.now.At(now, r.rain));
    }

    static void Told(Running r)
    {
        List<(Vector3[], float)> loud = null;
        for (int k = 0; k < r.ground.streams.Count; k++)
        {
            float rumble = r.rows[RunOffGround.MostFalls + k].w;
            if (rumble <= 0f) continue;
            (loud ??= new List<(Vector3[], float)>()).Add((r.ground.streams[k].at.ConvertAll(p => p + new Vector3(r.plan.centre.x, 0.3f, r.plan.centre.y)).ToArray(), rumble));
        }
        RunOffHeard.Tell(r.plan.centre, loud);
    }

    static Mesh Laid(RunOffShape of)
    {
        var mesh = new Mesh { name = "Run-off", hideFlags = HideFlags.DontSave };
        mesh.SetVertices(of.at);
        mesh.SetNormals(of.outward);
        mesh.SetUVs(0, of.corner);
        mesh.SetUVs(1, of.more);
        mesh.SetTriangles(of.tris, 0);
        mesh.RecalculateBounds();
        var b = mesh.bounds;
        b.Expand(2f * RunOffShape.StripsTo);
        mesh.bounds = b;
        return mesh;
    }

    void Drawn(Running r, Camera eye, Vector3 from)
    {
        if (look == null) look = Resources.Load<Material>(Look);
        if (look == null) return;
        if (r.mesh == null)
        {
            r.mesh = Laid(r.shape);
            r.block = new MaterialPropertyBlock();
        }
        var middle = new Vector3(r.plan.centre.x, 0f, r.plan.centre.y);
        GeometryUtility.CalculateFrustumPlanes(eye, seen);
        var b = r.mesh.bounds;
        b.center += middle;
        if (!GeometryUtility.TestPlanesAABB(seen, b)) return;
        var sea = SeaInScene.Handed;
        var wind = sea.Here ? sea.WindAt(middle) : Vector3.zero;
        r.block.SetVectorArray(RowsId, r.rows);
        r.block.SetVector(WindId, new Vector4(wind.x, wind.z, 0f, (float)(GameClock.Now % 3600.0)));
        r.block.SetFloat(SpanId, 2f * Mathf.Tan(eye.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Max(eye.pixelHeight, 1));
        Graphics.DrawMesh(r.mesh, Matrix4x4.Translate(middle), look, 0, eye, 0, r.block, false, false);
    }

    bool InPicture(Vector2 mouth, float reach) => GeometryUtility.TestPlanesAABB(seen, new Bounds(new Vector3(mouth.x, 0f, mouth.y), new Vector3(4f * reach, 2f * FanHigh, 4f * reach)));

    void Fans(Vector2 at, ISky sky)
    {
        mouths.Clear();
        foreach (var r in running.Values)
        {
            if (r.ground == null) continue;
            for (int k = 0; k < r.ground.streams.Count; k++)
            {
                if (r.fans[k].strength <= 0f) continue;
                var mouth = r.plan.centre + r.ground.streams[k].mouth;
                float off = (mouth - at).magnitude - r.fans[k].reach;
                float plain = RunOff.FanSeen(off);
                if (plain > 0f && InPicture(mouth, r.fans[k].reach)) mouths.Add((off, mouth, r.ground.streams[k].seaward, new Fan(r.fans[k].reach, r.fans[k].strength * plain, r.fans[k].drifted)));
            }
        }
        if (mouths.Count == 0)
        {
            SeaRunOff.None();
            return;
        }
        mouths.Sort((a, b) => a.off.CompareTo(b.off));
        var drift = WeatherCells.Steering(sky.Seed);
        for (int k = 0; k < SeaRunOff.Most; k++)
            if (k < mouths.Count) SeaRunOff.Lay(k, mouths[k].mouth, mouths[k].seaward, mouths[k].fan.reach, mouths[k].fan.strength, drift * mouths[k].fan.drifted);
            else SeaRunOff.Lay(k, Vector2.zero, Vector2.up, 0f, 0f, Vector2.zero);
        SeaRunOff.Shown();
    }
}
