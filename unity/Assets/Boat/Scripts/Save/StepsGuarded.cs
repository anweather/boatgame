using System;
using System.Collections;
using System.Collections.Generic;

// A long work done a frame at a time (a coroutine) that cannot stop half way without anybody knowing: a mistake in it, or in a work it waits for, ends it and is handed to whoever began it, where Unity would only write it in the log and leave the game saying it still loads. What it yields goes through as it is. And one whose world is no longer its own (a join gone through while a save still loads) is given up before its next step.
public static class StepsGuarded
{
    public static IEnumerator Of(IEnumerator work, Action<Exception> failed, Func<bool> over, Action givenUp)
    {
        var under = new Stack<IEnumerator>();
        under.Push(work);
        while (under.Count > 0 && !over())
        {
            object given;
            try
            {
                if (!under.Peek().MoveNext())
                {
                    under.Pop();
                    continue;
                }
                given = under.Peek().Current;
            }
            catch (Exception e)
            {
                failed(e);
                yield break;
            }
            if (given is IEnumerator deeper) under.Push(deeper);
            else yield return given;
        }
        if (under.Count > 0) givenUp();
    }
}
