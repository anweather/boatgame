using System;

// The last thing before the speakers with -ears: the whole mix lifted by a fixed gain, so that a storm may be a storm though no single sound can be played over its own full level, and a soft ceiling over it, so that nothing ever breaks up. The mix is held back LookAhead seconds, so a peak that would pass the ceiling is met by a gain already come down, which lets go slowly; the two ears are turned as one, so nothing moves sideways. Under the ceiling nothing is changed but the lift.
public sealed class SoftCeiling
{
    public const float LiftDb = NewSounds.LiftDb, TopDb = -1.5f, LookAhead = 0.004f, LetsGo = 0.25f;

    public static readonly float Lift = (float)Math.Pow(10.0, LiftDb / 20.0), Top = (float)Math.Pow(10.0, TopDb / 20.0);

    readonly int channels, held;
    readonly double letsGo;
    readonly float[] late, least, turned;
    readonly long[] when;
    long now;
    int first, count;
    double eased = 1.0, sum;

    public float Gain { get; private set; } = 1f;

    public SoftCeiling(int rate, int channels)
    {
        this.channels = channels;
        held = Math.Max(1, (int)(LookAhead * rate));
        late = new float[held * channels];
        least = new float[held + 1];
        when = new long[held + 1];
        turned = new float[held];
        Array.Fill(turned, 1f);
        sum = held;
        letsGo = 1.0 - Math.Exp(-1.0 / (LetsGo * rate));
    }

    public void Run(float[] data, int frames)
    {
        for (int f = 0; f < frames; f++)
        {
            int at = (int)(now % held), from = f * channels;
            float peak = 0f;
            for (int c = 0; c < channels; c++) peak = Math.Max(peak, Math.Abs(data[from + c]));
            float gain = Turned(peak * Lift, at);
            for (int c = 0; c < channels; c++)
            {
                float x = data[from + c] * Lift;
                data[from + c] = Math.Clamp(late[at * channels + c] * gain, -Top, Top);
                late[at * channels + c] = x;
            }
            now++;
        }
    }

    float Turned(float peak, int at)
    {
        float wants = peak > Top ? Top / peak : 1f;
        int size = least.Length;
        while (count > 0 && least[(first + count - 1) % size] >= wants) count--;
        least[(first + count) % size] = wants;
        when[(first + count) % size] = now;
        count++;
        while (when[first] < now - held)
        {
            first = (first + 1) % size;
            count--;
        }
        eased = Math.Min(least[first], eased + (1.0 - eased) * letsGo);
        if (eased > 0.99999) eased = 1.0;
        sum += eased - turned[at];
        turned[at] = (float)eased;
        if (at == 0 && eased == 1.0 && Math.Abs(sum - held) < 1e-3) sum = held;
        return Gain = (float)Math.Min(1.0, sum / held);
    }
}
