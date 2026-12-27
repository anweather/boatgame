using UnityEngine;

// The sea in a calm (B65), for looks only: what the calm (Calm.cs, B59) does to the drawn water. Every Step seconds it works out the calm where the view is over the minutes before and after (Samples of them, on a grid fixed to the world's clock): the wind's speed there as the sea feels it, and how glassy the water is. The sea's shader lays that along the wind, the water upwind being where the view will be FrontSpeed m/s later, so a calm spreads across the water from upwind and the wind comes back as dark ruffled water from that side, reaching the view as the wind does. The small waves' slopes go with SlopeVariance (the shader's and SeaFoam's the same); in glass only Stillest of them is left, and the foam the wind makes goes. Nothing floats on any of it (the wave bank is unchanged, D3, D12).
public static class CalmWater
{
    static readonly ISky theSky = SkyInScene.Handed;

    public const int Samples = 64;
    public const float Step = 10f, Earliest = -320f, FrontSpeed = 5f, Stillest = 0.01f;

    static readonly Vector4[] by = new Vector4[Samples], softened = new Vector4[Samples];
    static double gridFrom = double.NaN;
    static long madeFor = long.MinValue;
    static float keep = 1f;
    static readonly CalmShown shown = new(Samples);
    static Vector2 way = Vector2.right;
    public static float held = -1f;

    static readonly int ById = Shader.PropertyToID("_SeaCalmBy"), CalmId = Shader.PropertyToID("_SeaCalm"), WayId = Shader.PropertyToID("_SeaCalmWay");

    public static float Rough(float glass) => Mathf.Max((1f - glass) * (1f - glass), Stillest);

    public static float SlopeVariance(float windSpeed, float rain, float glass) => (0.003f + 0.00512f * windSpeed) * (1f + 0.8f * rain) * Rough(glass);

    public static bool On => shown.On;

    public static Vector2 Way => shown.Way;

    public static float GlassHere => On ? At(Since).y : 0f;

    public static float GlassAhead(float upwind) => On ? At(Since + upwind / FrontSpeed).y : 0f;

    static float Since => double.IsNaN(gridFrom) ? 0f : (float)(GameClock.World - gridFrom);

    static Vector4 At(float since)
    {
        float i = Mathf.Clamp(since / Step, 0f, Samples - 1.001f);
        int k = (int)i;
        return Vector4.Lerp(shown.By[k], shown.By[k + 1], i - k);
    }

    public static void Again()
    {
        madeFor = long.MinValue;
        shown.Forget();
    }

    public static void Publish(Sea sea, float eyeOver)
    {
        double now = GameClock.World;
        long slot = (long)System.Math.Floor(now / Step);
        if (slot != madeFor) using (Cost.Of("CalmWater.Make")) Make(sea, slot);
        shown.Follow(by, slot, way, Application.isPlaying && held < 0f ? GameClock.Step : -1f);
        float high = On ? CalmShown.FromHigh(eyeOver) : 0f;
        if (high > 0f) CalmShown.Soften(shown.By, softened, high * CalmShown.SoftestSeconds / Step);
        Shader.SetGlobalVectorArray(ById, high > 0f ? softened : shown.By);
        Shader.SetGlobalVector(CalmId, new Vector4(Since, 1f / Step, 1f / FrontSpeed, On ? 1f : 0f));
        Shader.SetGlobalVector(WayId, new Vector4(Way.x, Way.y, At(Since).x, high));
    }

    static void Make(Sea sea, long slot)
    {
        madeFor = slot;
        gridFrom = slot * (double)Step + Earliest;
        var sky = theSky.InScene;
        var cam = Camera.main;
        if (held >= 0f && sea != null)
        {
            if (sea.weather.windToward.sqrMagnitude > 1e-6f) way = sea.weather.windToward.normalized;
            float still = SeaWeather.Table(SeaWeather.Speeds, 0f);
            for (int k = 0; k < Samples; k++) by[k] = new Vector4(still, held, 1f - held, 0f);
            return;
        }
        var s = sky != null ? sky.Systems : null;
        if (sky == null || cam == null || s == null || !sky.driveSea || sky.force != null || double.IsNaN(s.weatherTime))
        {
            for (int k = 0; k < Samples; k++) by[k] = new Vector4(Mathf.Max(by[k].x, 1f), 0f, 1f, 0f);
            return;
        }
        var eye = World.Of(new Vector2(cam.transform.position.x, cam.transform.position.z));
        var pace = s.pace;
        float now = 1f - Calm.Regional(sky.seed, eye, s.weatherTime, pace, s.hourShift);
        if (now > 0.05f) keep = Mathf.Clamp01(sky.CalmHere / now);
        var never = pace;
        never[Calm.CalmDays] = 0f;
        s.pace = never;
        var own = WeatherCells.Wind(sky.seed, eye, s);
        s.pace = pace;
        if (own.sqrMagnitude > 0.01f) way = own.normalized;
        else if (sea.weather.windToward.sqrMagnitude > 1e-6f) way = sea.weather.windToward.normalized;
        for (int k = 0; k < Samples; k++)
        {
            double t = gridFrom + k * (double)Step;
            float f = 1f - (1f - Calm.Regional(sky.seed, eye, pace.Weather(t), pace, s.hourShift)) * keep * Shown(sky, t);
            float level = Mathf.Clamp01(1f - f);
            var wind = LandAndSeaBreeze.Blow(own * f, sky.Here.storm, sky.BreezeHere, level);
            float speed = SeaWeather.Table(SeaWeather.Speeds, Sky.FeltStrength(wind, sky.Here, level));
            by[k] = new Vector4(speed, level, f, 0f);
        }
    }

    static float Shown(Sky sky, double t)
    {
        if (sky.breezeStrength <= 0f || sky.breezeToward.sqrMagnitude < 0.01f) return 1f;
        double since = t - sky.breezeUntil;
        return since <= 0.0 ? 0f : Mathf.SmoothStep(0f, 1f, (float)System.Math.Min(since / Sky.BreezeFades, 1.0));
    }
}
