using System.Threading.Tasks;

// The one kept save being written (#1730): what was gathered on the frame's thread is made into text and put in the store on a worker (LowWork), one at a time; whoever keeps the game asks for the end of it once (Ended), and waits for it before a load or as the game is left (Finish), writing it there and then if no worker has begun it, for as the game is left the workers may be gone. What fails is handed back, never thrown into the game.
public sealed class KeptWriting
{
    Task writing;

    public bool Busy => writing != null;

    public void Begin(ISaveStore store, System.Func<string> text)
    {
        if (Busy) throw new System.InvalidOperationException("the last one is still being written");
        writing = LowWork.Run(() => KeptSaves.Keep(store, text()));
    }

    public bool Ended(out System.Exception failed)
    {
        failed = null;
        if (writing == null || !writing.IsCompleted) return false;
        failed = writing.Exception?.GetBaseException();
        writing = null;
        return true;
    }

    public bool Finish(int milliseconds)
    {
        if (writing == null) return true;
        try { return LowWork.DoneHere(writing) || writing.Wait(milliseconds); }
        catch (System.AggregateException) { return true; }
    }
}
