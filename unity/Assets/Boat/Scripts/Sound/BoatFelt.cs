using UnityEngine;

// What a boat feels, read the same way in the game and in the core (-ears): the sea's height and flow at eight places round her waterline, her roll and pitch, the wind on her sail and what her mast, sheet and steering oar bear; handed to the rules of what is heard (SeaByEar).
public sealed class BoatFelt
{
    public bool here, logs, rigged;
    public Matrix4x4 world = Matrix4x4.identity;
    public float length = 4f, beam = 2.4f, mastForward = 1.4f;
    public Vector3[] places = HullHeard.PlacesOf(4f, 2.4f, 0f);
    public readonly Vector3[] placesNow = new Vector3[HullHeard.Places], flow = new Vector3[HullHeard.Places];
    public readonly float[] depth = new float[HullHeard.Places];
    readonly Vector3[] water = new Vector3[HullHeard.Places];
    public Vector3 through;
    public float roll, pitch, air, angle, set, boom, sheetLoad, mastStrain, mastSign, rudder;
    float angles, flying;

    public const float SheetFull = 40f, FullAngle = 25f;

    public delegate void SeaSampled(Vector3[] at, int n, float[] height, Vector3[] velocity);

    public void Shape(bool ofLogs, float fromBowToStern, float wide, float mastAt, float waterline)
    {
        logs = ofLogs;
        length = fromBowToStern;
        beam = wide;
        mastForward = mastAt;
        places = HullHeard.PlacesOf(length, beam, waterline);
    }

    public void Water(SeaSampled sea, Matrix4x4 at, Vector3 centre, Vector3 velocity, Vector3 turning)
    {
        world = at;
        for (int i = 0; i < places.Length; i++) placesNow[i] = world.MultiplyPoint3x4(places[i]);
        sea(placesNow, placesNow.Length, depth, water);
        Vector3 right = world.MultiplyVector(Vector3.right), up = world.MultiplyVector(Vector3.up), ahead = world.MultiplyVector(Vector3.forward), sum = Vector3.zero;
        for (int i = 0; i < places.Length; i++)
        {
            depth[i] -= placesNow[i].y;
            var past = water[i] - velocity - Vector3.Cross(turning, placesNow[i] - centre);
            flow[i] = new Vector3(Vector3.Dot(past, right), Vector3.Dot(past, up), Vector3.Dot(past, ahead));
            sum += flow[i];
        }
        through = sum * (-1f / places.Length);
        roll = Mathf.Atan2(right.y, up.y) * Mathf.Rad2Deg;
        pitch = Mathf.Asin(Mathf.Clamp(ahead.y, -1f, 1f)) * Mathf.Rad2Deg;
    }

    public void Rig(bool broken, float strain, float strainSign, float rudderAngle)
    {
        rigged = !broken;
        mastStrain = strain;
        mastSign = strainSign;
        rudder = rudderAngle;
        air = set = boom = sheetLoad = angles = flying = 0f;
        angle = 90f;
    }

    public void Cloth(float area, float hoisted, Vector3 apparent, float boomAt, Vector3 push, float attack)
    {
        if (area <= 0f) return;
        set = Mathf.Max(set, hoisted);
        air = Mathf.Max(air, apparent.magnitude);
        boom = boomAt;
        sheetLoad = Mathf.Max(sheetLoad, push.magnitude / (SheetFull * area));
        if (hoisted <= SailHeard.LeastSet) return;
        angles += Mathf.Min(attack, FullAngle) * area;
        flying += area;
        angle = angles / flying;
    }
}
