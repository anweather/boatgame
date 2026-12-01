// A sailor struck by a lightning charm's charge (X24, D24): jolted (Jolt), both hands open for a moment and drop what they held; knocked down (Knock: in the water within the bolt's knock-down reach, thrown from a struck mast, or beside its foot), limp, the hands useless and no walking or jumping, until they come to after the knock-down's time (B296's ComesToAfter), or wash up when no boat is near (the washing up's own rule). No number shown: the white flash, the sting and the fall are the sign. Plain C#, built in the core; the sailor reads it each frame.
public sealed class Shocked
{
    public const float DownFor = 30f;

    public float JoltLeft { get; private set; }
    public float DownLeft { get; private set; }
    public int Jolts { get; private set; }
    public int Knocks { get; private set; }

    public bool Down => DownLeft > 0f;
    public bool HandsOpen => Down || JoltLeft > 0f;

    public void Jolt(float seconds)
    {
        JoltLeft = System.Math.Max(JoltLeft, seconds);
        Jolts++;
    }

    public void Knock(float seconds)
    {
        DownLeft = System.Math.Max(DownLeft, seconds);
        Knocks++;
    }

    public bool Step(float dt)
    {
        bool was = Down;
        JoltLeft = System.Math.Max(0f, JoltLeft - dt);
        DownLeft = System.Math.Max(0f, DownLeft - dt);
        return was && !Down;
    }

    public void Up()
    {
        DownLeft = 0f;
        JoltLeft = 0f;
    }
}
