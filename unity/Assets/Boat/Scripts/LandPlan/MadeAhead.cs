using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// Things made on the workers just before the frame takes them, in their order and never more than a few ahead (#1727): what a big island's ground is handed over by, so that no more of it is held at once than those few. Ready says whether the next is made; Take gives it and lets it go.
public sealed class MadeAhead<T>
{
    readonly Queue<Task<T>> making = new();
    readonly Func<int, T> make;
    readonly int count, ahead;
    int asked, taken;

    public MadeAhead(int count, int ahead, Func<int, T> make)
    {
        this.count = count;
        this.ahead = ahead;
        this.make = make;
    }

    public bool Done => taken >= count;

    public bool Ready
    {
        get
        {
            Ask();
            return making.Count > 0 && making.Peek().IsCompleted;
        }
    }

    public T Take()
    {
        Ask();
        taken++;
        var made = making.Dequeue().Result;
        Ask();
        return made;
    }

    void Ask()
    {
        for (; asked < count && making.Count < ahead; asked++)
        {
            int k = asked;
            making.Enqueue(LowWork.Run(() => make(k)));
        }
    }
}
