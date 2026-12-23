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
    public float roll, pitch, air, angle, set, boom, sheetLoad, mastStrain, rudder;

    public const float SheetFull = 40f, FullAngle = 25f;

    public void Shape(BoatDesign d, float waterline)
    {
        logs = d.awash;
        length = d.length;
        beam = d.beam;
        mastForward = d.mastForward;
        places = HullHeard.PlacesOf(length, beam, waterline);
    }

    public void Water(IWaterSurface sea, Matrix4x4 at, Vector3 centre, Vector3 velocity, Vector3 turning)
    {
        world = at;
        for (int i = 0; i < places.Length; i++) placesNow[i] = world.MultiplyPoint3x4(places[i]);
        sea.SampleMany(placesNow, placesNow.Length, depth, water);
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

    public void Rig(Sail[] sails, bool broken, float strain, float rudderAngle)
    {
        rigged = !broken;
        mastStrain = strain;
        rudder = rudderAngle;
        air = set = boom = sheetLoad = 0f;
        angle = 90f;
        float angles = 0f, flying = 0f;
        if (sails == null) return;
        foreach (var s in sails)
        {
            if (s == null || s.area <= 0f) continue;
            set = Mathf.Max(set, s.set);
            air = Mathf.Max(air, s.ApparentWind.magnitude);
            boom = s.Boom;
            sheetLoad = Mathf.Max(sheetLoad, s.Force.magnitude / (SheetFull * s.area));
            if (s.set <= SailHeard.LeastSet) continue;
            angles += Mathf.Min(s.AngleOfAttack, FullAngle) * s.area;
            flying += s.area;
        }
        if (flying > 0f) angle = angles / flying;
    }
}
