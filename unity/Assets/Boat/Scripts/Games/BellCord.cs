// The cord between a diving bell and the deck. A hand closed on it is one pull, felt at the other end; pulls that follow each other closely from one end are one word, whatever the other end pulls meanwhile, and what a word means is for the crew to agree: nothing here knows.
public enum CordEnd { Below, Above, Nobody }

public sealed class BellCord
{
    public const float WordEnds = 1.7f, FeltFor = 0.45f;

    public int pulls;
    public CordEnd from;
    public float since = 99f;
    public readonly int[] run = new int[3], word = new int[3], words = new int[3];
    readonly float[] still = new float[3];

    public void Pull(CordEnd end)
    {
        from = end;
        pulls++;
        since = 0f;
        run[(int)end]++;
        still[(int)end] = 0f;
    }

    public void Step(float dt)
    {
        since += dt;
        for (int k = 0; k < 3; k++)
        {
            if (run[k] == 0) continue;
            still[k] += dt;
            if (still[k] <= WordEnds) continue;
            word[k] = run[k];
            words[k]++;
            run[k] = 0;
        }
    }

    public int Run(CordEnd end) => run[(int)end];

    public int Word(CordEnd end) => word[(int)end];

    public int Words(CordEnd end) => words[(int)end];

    public bool Felt => since < FeltFor;
}
