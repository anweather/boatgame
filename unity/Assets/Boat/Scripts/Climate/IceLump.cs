using UnityEngine;

// A piece of ice as it is handled (W24, D57): a block in the hands or a stowed stack, as the body it was when it was cut or stacked (Laid) and how far each open face has worn back since (Worn, metres, kept as a double so a frame's wear, thinner than a float can tell on a stack metres long, is never lost). Its body now is the one less the other, so any steps add up to one sum; what it loses is its meltwater, a kilogram a litre. Rounded is how far its edges have gone from square, which a new stack takes from the blocks it is made of.
public sealed class IceLump
{
    public const float HandSide = 0.3f, StepMinutes = 1f;
    public const double MinutesADay = 1440.0;

    public IceBody Laid { get; private set; }

    public double Worn { get; private set; }

    public float Rounded { get; private set; }

    public IceLump(IceBody laid, double worn = 0.0, float rounded = 0f)
    {
        Laid = laid;
        Worn = System.Math.Max(0.0, worn);
        Rounded = Mathf.Max(0f, rounded);
    }

    public static float HandMass => HandSide * HandSide * HandSide * IceMelt.Density;

    public static IceLump OfMass(float kg, float rounded = 0f) => new IceLump(IceBody.Block(Side(kg)), 0.0, rounded);

    public static float Side(float kg) => Mathf.Pow(Mathf.Max(0f, kg) / IceMelt.Density, 1f / 3f);

    public IceBody Body => Laid.Worn((float)Worn);

    public float Mass => Body.Mass;

    public bool Gone => Body.Gone;

    public void Repack(IceMelt.Packing packing, bool afloat)
    {
        if (packing == Laid.Packing && afloat == Laid.Afloat) return;
        Laid = new IceBody(Body.Size, packing, afloat);
        Worn = 0.0;
    }

    public float Wear(float faceWearADay, double gameDays)
    {
        float before = Mass;
        double wear = System.Math.Max(0.0, faceWearADay * gameDays);
        Worn += wear;
        Rounded += (float)wear;
        return Mathf.Max(0f, before - Mass);
    }

    public float Step(in IceWeather weather, double seconds)
    {
        float litres = 0f;
        double day = seconds / GameDay.Seconds, step = StepMinutes / MinutesADay;
        for (double t = 0.0; t < day && !Gone; t += step)
        {
            double span = System.Math.Min(step, day - t);
            litres += Wear(weather.Later(t + span * 0.5).FaceWear(Laid), span);
        }
        return litres;
    }
}
