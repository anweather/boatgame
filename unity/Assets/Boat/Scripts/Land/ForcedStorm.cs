// The storm the skip point and the scripted run force (Castaway.Storm, B515): the wind of a great storm, level 5.4 in gusts, felt by the sky, the sails and the sound, over the sea the weather's own greatest storm raises at its heart (the core's crossing of #1327: about 9.8 m trough to crest, 148 m long, 1 in 15), built as a sea SeaBelow levels under that wind and a swell SwellHeight high and SwellLength long running down it; before B515 the sea was built at the wind's own level under a 6 m swell 260 m long, 13.7 m and 1 in 9, a sea no storm makes.
using UnityEngine;

public static class ForcedStorm
{
    public const float Wind = 5.4f, Gusts = 1f, SeaBelow = 1f, SwellHeight = 6f, SwellLength = 320f;
    public static readonly Vector2 Toward = new Vector2(-0.6f, -0.8f);

    public static SeaWeather Over(SeaWeather w)
    {
        w.windStrength = Wind;
        w.gusts = Gusts;
        w.seaBelow = SeaBelow;
        w.swellHeight = SwellHeight;
        w.swellLength = SwellLength;
        if (w.windToward.sqrMagnitude < 0.01f) w.windToward = Toward;
        w.swellToward = w.windToward;
        return w;
    }
}
