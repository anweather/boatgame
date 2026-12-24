// The cord between a diving bell and the deck. A hand closed on it is one pull, felt at the other end; pulls that follow each other closely are one word, and what a word means is for the crew to agree: nothing here knows.
public enum CordEnd { Below, Above, Nobody }

public sealed class BellCord
{
    public const float WordEnds = 1.7f, FeltFor = 0.45f;

    public int pulls, run, word;
    public CordEnd from, wordFrom;
    public float since = 99f;
    public int words;

    public void Pull(CordEnd end)
    {
        if (run > 0 && end != from) End();
        from = end;
        run++;
        pulls++;
        since = 0f;
    }

    void End()
    {
        word = run;
        wordFrom = from;
        words++;
        run = 0;
    }

    public void Step(float dt)
    {
        since += dt;
        if (run > 0 && since > WordEnds) End();
    }

    public bool Felt => since < FeltFor;
}
