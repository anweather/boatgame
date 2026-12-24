// What a far place is made from, read from its file on the workers only while somebody is near (the towns of the way up, WayUpInPlay): the first reading is there from the start, whole where the game begins and light elsewhere (its shapes dropped, what one asks of it from afar kept), read whole again once somebody comes near, and made light when everybody has gone.
using System;
using System.Threading.Tasks;

public sealed class ReadWhileNear<T> where T : class
{
    readonly Func<T> open;
    readonly Func<T, T> lighten;
    Task<T> read;
    bool light;

    public ReadWhileNear(Func<T> open, Func<T, T> lighten, bool whole)
    {
        (this.open, this.lighten, light) = (open, lighten, !whole);
        read = LowWork.Run(() => whole ? open() : lighten(open()));
    }

    public T First => Now ?? read.Result;

    public T Now { get; private set; }

    public bool Whole => !light && read == null && Now != null;

    public void Step(bool near)
    {
        if (light && near && read == null) (read, light) = (LowWork.Run(open), false);
        if (read is not { IsCompletedSuccessfully: true }) return;
        (Now, read) = (read.Result, null);
    }

    public void LetGo()
    {
        if (light) return;
        light = true;
        if (Now != null) lighten(Now);
        if (read != null) read = read.ContinueWith(whole => lighten(whole.Result), LowWork.Threads);
    }
}
