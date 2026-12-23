// #1525's trial piece: a sprint at the oars and the weariness it leaves, the rule Oars would gain. A sprint quickens the stroke from the design's period to SprintPeriod and the station's power (or the rowers' push) by Quicken; weariness fills while sprinting, the whole of it in FillsIn, and empties while rowing steady (EmptiesRowing) or resting (EmptiesResting); until it is empty the crew row at 1 - SpentCut * weariness of their steady power, and a sprint ends by itself when weariness is full (TugOfWar's weary hands, the same shape). It drives the game's own Oars by its base numbers, kept here as they were made.
using System.Reflection;

public sealed class SprintTrial
{
    public const float Quicken = 1.5f, SprintPeriod = 60f / 40f, FillsIn = 90f, EmptiesRowing = 240f, EmptiesResting = 90f, SpentCut = 0.5f;

    static readonly FieldInfo PushAlone = Private("pushAlone"), PowerAlone = Private("powerAlone"), StrokeAlone = Private("strokeAlone"), Phase = Private("time");

    static FieldInfo Private(string name) => typeof(Oars).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance) ?? throw new System.MissingFieldException(nameof(Oars), name);

    readonly Oars oars;
    readonly float push, power, stroke, period;

    public float Weary { get; private set; }
    public bool Sprinting { get; private set; }
    public float Strokes { get; private set; }

    public SprintTrial(Oars oars)
    {
        this.oars = oars;
        push = (float)PushAlone.GetValue(oars);
        power = (float)PowerAlone.GetValue(oars);
        stroke = (float)StrokeAlone.GetValue(oars);
        period = oars.period;
    }

    public bool Ask()
    {
        if (Weary >= 1f) return false;
        Sprinting = true;
        return true;
    }

    public void Ease() => Sprinting = false;

    public float Share => Sprinting ? Quicken : 1f - SpentCut * Weary;

    public float Period => Sprinting ? SprintPeriod : period;

    public void Step(float dt, bool rowing)
    {
        if (Sprinting && rowing)
        {
            Weary = System.Math.Min(1f, Weary + dt / FillsIn);
            if (Weary >= 1f) Sprinting = false;
        }
        else Weary = System.Math.Max(0f, Weary - dt / (rowing ? EmptiesRowing : EmptiesResting));
        float was = oars.period, now = Period;
        if (was != now) Phase.SetValue(oars, (float)Phase.GetValue(oars) * now / was);
        oars.period = now;
        PushAlone.SetValue(oars, push * Share);
        PowerAlone.SetValue(oars, power * Share);
        StrokeAlone.SetValue(oars, stroke * period / now);
        if (rowing) Strokes += dt / now;
    }
}
