using UnityEngine;

// The air a thing's patches are stepped in (PatchFire, PatchWeather): the rain and the sun as shares from 0 to 1, and the wind as it blows, handed in as the sea's or the weather's own vector in metres a second, so nobody can hand a share of a wind to the drying rule, which reads metres a second (#1721).
public readonly struct PatchAir
{
    public readonly float rain, sun, wind;

    public PatchAir(float rain, float sun, Vector3 wind)
    {
        this.rain = rain;
        this.sun = sun;
        this.wind = wind.magnitude;
    }
}
