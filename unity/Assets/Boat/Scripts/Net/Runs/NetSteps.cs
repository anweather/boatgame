using UnityEngine;

// A two-player run told as numbered steps: each step does its thing, says it in the log and waits its seconds (Next) before the one after.
public abstract class NetSteps : NetRun
{
    protected float stepAt;
    protected int step;
    protected string doing = "waiting for the other";

    protected abstract string Says { get; }

    protected void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        doing = what;
        Debug.Log(Says + what);
    }
}
