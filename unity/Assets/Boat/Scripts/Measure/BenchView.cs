using UnityEngine;

// One of the bench's views (BenchViews): a place, a clock, an hour and the weather it is drawn in, and what is laid out in it.
public struct BenchView
{
    public string name;
    public double clock;
    public float hour;
    public Vector3 at;
    public float yaw, pitch;
    public bool aboard, torch, castles, ship, sail, past, ownSky, underWay;
    public int fire, holes;
    public bool valley, valleyWake;
    public float valleyFire;
    public float city;
    public bool beside, onForest, named;
    public string place, arrive, cast;
    public ViewWeather weather;
}
