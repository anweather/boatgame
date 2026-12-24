using System.Collections.Generic;
using UnityEngine;

// The dock's people and a newcomer, as the page asks the game's rule of the first hand (HandFirst): a row of places and whether each is free, handed over as numbers.
public sealed class Greeter
{
    public readonly HandFirst rule;
    readonly List<Vector2> people;
    readonly List<bool> free;

    public Greeter()
    {
        rule = new HandFirst();
        people = new List<Vector2>();
        free = new List<bool>();
    }

    public void Clear()
    {
        people.Clear();
        free.Clear();
    }

    public void Stands(float x, float z, bool isFree)
    {
        people.Add(new Vector2(x, z));
        free.Add(isFree);
    }

    public int Step(float x, float z, bool answered) => rule.Step(people, free, new Vector2(x, z), answered);
}
