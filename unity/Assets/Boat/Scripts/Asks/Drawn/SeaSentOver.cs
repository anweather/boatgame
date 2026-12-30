using System.Threading.Tasks;
using UnityEngine;

// The sea the board sends crews out over, read once a world on a low worker (#1569; SentSea, -asks-that-send), and what is looked at once a second of the asks that send: on the machine that keeps the world what the crew's chart shows is told to them, on every machine their marks go to its own chart. What each island shows over the sea is asked of whoever knows the shores (KnownHere, -somebody-knows), and waited for while they are laying them; with nobody to know, no ask has a question.
public sealed class SeaSentOver
{
    Task<SentSea> reading;
    bool failed;

    public void Look(int seed, IslandPlan home, CrewAsks asks, double now)
    {
        using var cost = Cost.Of("SeaSentOver.Look");
        if (!SentOut.Here.KnowsTheSea(seed) && !Read(seed, home, asks)) return;
        if (Shared.Keeper) SentOut.Here.Looks(asks, now);
        SentOut.Here.Marks(asks);
    }

    bool Read(int seed, IslandPlan home, CrewAsks asks)
    {
        if (failed) return false;
        if (reading == null)
        {
            var signs = KnownHere.Board.Signs;
            if (signs != null && signs(SentSea.KeyOf(home)) == null) return false;
            reading = LowWork.OutOfSight(() => new SentSea(seed, p => Flax.Stands(p).Count > 0, signs));
        }
        if (!reading.IsCompleted) return false;
        failed = reading.IsFaulted;
        if (failed)
        {
            Debug.LogException(reading.Exception);
            return false;
        }
        SentOut.Here.Knows(reading.Result, asks);
        reading = null;
        Debug.Log("TRADE the sea the board sends crews out over is read");
        return true;
    }
}
