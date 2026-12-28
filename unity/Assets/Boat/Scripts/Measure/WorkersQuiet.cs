using UnityEngine;

// When the game's workers are done with loading the world, so that a timing may begin (BenchRun): told once a second how much processor time the whole game has used so far, it is quiet once that was under Share of all threads for InARow seconds one after the other, or once Most seconds have gone by.
public sealed class WorkersQuiet
{
    public const float Share = 0.45f, Most = 60f;
    public const int InARow = 3;

    readonly int threads;
    double from = double.NaN, at, used;
    int quiet;

    public WorkersQuiet(int threads) => this.threads = threads;

    public float Waited { get; private set; }
    public bool Rested => quiet >= InARow;
    public bool Over => Rested || Waited >= Most;

    public void Told(double now, double processorSeconds)
    {
        if (double.IsNaN(from)) from = now;
        else if (now > at) quiet = (processorSeconds - used) / ((now - at) * threads) < Share ? quiet + 1 : 0;
        (at, used) = (now, processorSeconds);
        Waited = (float)(now - from);
    }

    string Seconds => Mathf.RoundToInt(Waited).ToString();

    public string Said => Rested ? $"# waited {Seconds} s before the first view, until the game's workers were quiet" : $"# waited {Seconds} s before the first view, and the game's workers were still busy";
}
