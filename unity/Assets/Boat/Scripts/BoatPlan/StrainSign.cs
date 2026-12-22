// The warning a strained part gives before it breaks (D2: every danger has a sign; B493, B494), the same on every machine: the mast creaks from MastCreakFrom of its strength, loudest at MastCreakFull, and breaks at 1; a lashed beam bends and creaks from BeamSignFrom of its strength, its middle sagging up to BeamSagMost of its length, the sign full as it snaps at 1. The strain travels between machines as a byte (Sent, Heard), fine enough that the creak heard from it is within Step of the runner's.
public static class StrainSign
{
    public const float MastCreakFrom = 0.55f, MastCreakFull = 0.95f;
    public const float BeamSignFrom = 0.5f, BeamSagMost = 0.04f;
    public const float SentMost = 1f;
    public const float Step = SentMost / 255f;

    public static float MastCreak(float strain) => Clamp01((strain - MastCreakFrom) / (MastCreakFull - MastCreakFrom));

    public static float BeamSign(float strain) => Clamp01((strain - BeamSignFrom) / (1f - BeamSignFrom));

    public static float BeamSag(float strain, float length) => BeamSign(strain) * BeamSagMost * length;

    public static byte Sent(float strain) => (byte)System.Math.Round(Clamp01(strain / SentMost) * 255f);

    public static float Heard(byte sent) => sent / 255f * SentMost;

    static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
}
