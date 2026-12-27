using System;
using System.Collections.Generic;

// Work only the frame's own thread may do (a mesh handed to the card), cut in small steps and done a step at a time before it is needed (#1647): things are put in under a name, taken in the order they came, but one asked for now (First) goes before the rest. Done says whether a thing is whole; nobody shows half of one.
public sealed class TurnsAhead
{
    readonly LinkedList<(string name, Queue<Action> steps)> waiting = new();
    readonly HashSet<string> done = new();

    public int Waiting => waiting.Count;

    public bool Done(string name) => done.Contains(name);

    public bool Knows(string name) => done.Contains(name) || Of(name) != null;

    LinkedListNode<(string name, Queue<Action> steps)> Of(string name)
    {
        for (var at = waiting.First; at != null; at = at.Next)
            if (at.Value.name == name) return at;
        return null;
    }

    public void Put(string name, IEnumerable<Action> steps)
    {
        if (Knows(name)) return;
        waiting.AddLast((name, new Queue<Action>(steps)));
    }

    public void First(string name)
    {
        var at = Of(name);
        if (at == null || at == waiting.First) return;
        waiting.Remove(at);
        waiting.AddFirst(at);
    }

    public bool Step()
    {
        if (waiting.Count == 0) return false;
        var (name, steps) = waiting.First.Value;
        if (steps.Count > 0) steps.Dequeue()();
        if (steps.Count > 0) return true;
        waiting.RemoveFirst();
        done.Add(name);
        return true;
    }

    public void Whole(string name)
    {
        First(name);
        while (Of(name) != null) Step();
    }

    public void Forget(string name)
    {
        done.Remove(name);
        var at = Of(name);
        if (at != null) waiting.Remove(at);
    }

    public void Clear()
    {
        waiting.Clear();
        done.Clear();
    }
}
