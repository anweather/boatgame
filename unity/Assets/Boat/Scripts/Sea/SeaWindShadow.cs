using UnityEngine;

// The sea's side of the wind shadow (#1183, WindShadow; -wind-shadow): the hills round the view found as the swell's bend is, the shadow laid by the wind here with the gusts, the wind and the gust at a place under it (none of it on the first breeze, so the first trip is as it was), the waves the wind raises held lower in it, and its numbers handed to the shaders (SeaLee.hlsl). Off, the hills are never looked for, the wind and the waves are as without it, and the sea's shaders have it not compiled in (WindShadow.Keyword).
public partial class Sea
{
    [System.NonSerialized] public bool windShadowOn = WindShadow.Switched;
    readonly WindShadow windShadow = new();
    float shadowedShare = 1f, shareShown = 1f;

    static readonly int LeeId = Shader.PropertyToID("_SeaWindLee"), LeeWayId = Shader.PropertyToID("_SeaWindLeeWay"), LeeHillsId = Shader.PropertyToID("_SeaWindLeeHills");
    readonly Vector4[] leeShown = new Vector4[WindShadow.MostShown * WindShadow.NumbersPerHill];

    bool Shadowed => windShadowOn && windShadow.count > 0;

    void FindWindShadow(int worldSeed, Vector2 view)
    {
        if (windShadowOn)
        {
            using var cost = Cost.Of("Sea.WindShadow");
            windShadow.Gather(worldSeed, view);
            BlowWindShadow(GameClock.Now);
        }
        waves.windShadow = Shadowed ? windShadow : null;
    }

    SeaWeather Drawn => shownKnown ? shown : weather;

    void BlowWindShadow(double now)
    {
        if (Shadowed) windShadow.Blow(Drawn.windToward, Drawn.windStrength, shareShown, now);
    }

    Vector3 ShadowedWind(Vector3 at)
    {
        double now = GameClock.Now;
        if (now != gustsAt) Gusts(now);
        return windShadow.Wind(weather.Wind, windGusts.At(at, weather.gusts), new Vector2(at.x, at.z));
    }

    [System.NonSerialized] bool leeCompiled;

    void PublishWindShadow()
    {
        if (leeCompiled != windShadowOn)
        {
            leeCompiled = windShadowOn;
            if (leeCompiled) Shader.EnableKeyword(WindShadow.Keyword);
            else Shader.DisableKeyword(WindShadow.Keyword);
        }
        Shader.SetGlobalVector(LeeId, windShadow.Shown(Shadowed));
        if (!Shadowed) return;
        windShadow.Pack(leeShown);
        Shader.SetGlobalVector(LeeWayId, windShadow.Way);
        Shader.SetGlobalVectorArray(LeeHillsId, leeShown);
    }
}
