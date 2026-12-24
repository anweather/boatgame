using UnityEngine;

// The sea's side of the weather here and now (R04): the sky makes the value and says so (Sky.Felt each half second, Sky.Framed each frame), and the sea takes from it its wind and the sea that wind raises (WeatherHere.Felt, the first breeze and the first trip's gust), the waves' memory of the wind (past, through Sky.PastAt), the rain's fall in the wind at the eye (Sky.RainFallHere, which the sky puts in _RainFall) and the first breeze's lines in the log (B35).
public partial class Sea
{
    static readonly float[] BreezeSayAt = { 0f, 30f, 60f, 90f, 100f };

    SeaWeather ownWeather;
    public float SeaBelowByHand { get; set; }
    Sky pastFrom;
    System.Func<double, SeaWeather> pastWeather;
    double breezeSaidFor = double.NaN, breezeNext;
    int breezeSaid;

    void FeelWeather(WeatherHereNow now)
    {
        if (Instance != this) return;
        if (!now.drivesSea)
        {
            shadowedShare = 1f;
            if (weather.seaBelow == SeaBelowByHand) return;
            var byHand = weather;
            byHand.seaBelow = SeaBelowByHand;
            weather = byHand;
            return;
        }
        ownWeather = WeatherHere.Felt(weather, now.wind, now.sky, now.still, now.seed, now.weather, Pace.Settings);
        weather = WeatherHere.Breeze(ownWeather, now.world, now.firstBreeze);
        SayBreeze(ownWeather, weather, now.world, now.firstBreeze);
        shadowedShare = now.Shadowed;
    }

    void FollowWeather(WeatherHereNow now)
    {
        if (Instance != this) return;
        pastFrom = theSky.InScene;
        past = now.drivesSea ? pastWeather ??= PastWeather : null;
        double t = double.IsNaN(now.firstBreeze.gustStrikes) ? double.NegativeInfinity : now.world - now.firstBreeze.gustStrikes;
        bool warned = now.firstBreeze.warns && (t > -SquallSigns.LullFrom - 0.5 || SquallSigns.GustSeen(now.world, now.firstBreeze.Told));
        if (!Application.isPlaying || !now.drivesSea || t < -0.1 && !warned || t > StartingWind.Holds + StartingWind.Rises + 1.0) return;
        var w = weather;
        var felt = WeatherHere.Breeze(ownWeather, now.world, now.firstBreeze);
        w.windStrength = felt.windStrength;
        w.windToward = felt.windToward;
        w.gusts = felt.gusts;
        w.still = felt.still;
        w.seaBelow = felt.seaBelow;
        weather = w;
    }

    static Vector3 RainFallAtEye()
    {
        var cam = Camera.main;
        return Instance != null && cam != null ? Spray.RainFall(Instance.WindAt(cam.transform.position), Instance.weather.windStrength) : Vector3.down * 8f;
    }

    SeaWeather PastWeather(double time) => pastFrom != null ? pastFrom.PastAt(weather, time) : weather;

    void SayBreeze(SeaWeather own, SeaWeather felt, double now, WeatherHere.FirstBreeze breeze)
    {
        if (breeze.strength <= 0f || double.IsNegativeInfinity(breeze.until)) return;
        if (!breeze.until.Equals(breezeSaidFor)) { breezeSaidFor = breeze.until; breezeSaid = 0; breezeNext = now; }
        string what;
        if (double.IsPositiveInfinity(breeze.until))
        {
            if (now < breezeNext) return;
            breezeNext = now + 60.0;
            what = "blowing";
        }
        else
        {
            if (breezeSaid >= BreezeSayAt.Length || now - breeze.until < BreezeSayAt[breezeSaid]) return;
            what = string.Format(System.Globalization.CultureInfo.InvariantCulture, "+{0:0} s after let go", BreezeSayAt[breezeSaid++]);
        }
        Debug.Log(WeatherHere.BreezeLine(what, now, own, felt));
    }
}
