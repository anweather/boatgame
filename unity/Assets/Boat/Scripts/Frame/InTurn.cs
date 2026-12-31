using System;

// A place's laying in its turn of the frame (FrameShare): what is laid step by step asks the one budget under its name and is told till when it may go on; where a player stands waiting for the place itself (hurriesMs), it takes that long and asks nobody.
public static class InTurn
{
    public static void Lay(string who, double hurriesMs, Action<double> till)
    {
        double now = GameClock.WorkerSeconds;
        if (hurriesMs > 0.0)
        {
            till(now + hurriesMs * 0.001);
            return;
        }
        if (!FrameShare.Now.Begin(who, GameClock.Frame, now)) return;
        try { till(now + FrameShare.Now.LeftMs(now) * 0.001); }
        finally { FrameShare.Now.End(GameClock.WorkerSeconds); }
    }
}
