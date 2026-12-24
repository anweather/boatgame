using System.Collections.Generic;
using UnityEngine;

// The first hand (behind -hand-first): nobody knows that an open hand raised is how one speaks to people, so the first villager a newcomer comes near raises their own and holds it until one is raised back; after that nobody does it for that newcomer again. Whoever has just spoken to the newcomer unasked and was not answered (Spoken, TalkRound.MeetsFirst) does it, else the nearest who is free, keeps doing it while the newcomer is still about, and lets it sink when they walk away. Plain sums, asked by the village and by the page of the first ten minutes.
public sealed class HandFirst
{
    public const string Flag = "-hand-first";
    public const float RaisedWithin = 5f, LetSinkBeyond = 12f;

    public int Holds { get; private set; } = -1;
    public bool Met { get; private set; }

    int spoke = -1;

    public bool Spoken(int by, bool answered)
    {
        if (Met || by < 0) return false;
        (spoke, Holds) = (by, -1);
        Met = answered;
        return true;
    }

    public int Step(IReadOnlyList<Vector2> people, IReadOnlyList<bool> free, Vector2 newcomer, bool answered)
    {
        if (Met) return -1;
        if (Holds >= 0 && (Holds >= people.Count || !free[Holds] || (people[Holds] - newcomer).magnitude > LetSinkBeyond)) Holds = -1;
        if (Holds < 0 && spoke >= 0 && spoke < people.Count && free[spoke] && (people[spoke] - newcomer).magnitude <= LetSinkBeyond) Holds = spoke;
        if (Holds < 0)
        {
            float least = RaisedWithin;
            for (int i = 0; i < people.Count; i++)
            {
                float far = (people[i] - newcomer).magnitude;
                if (!free[i] || far >= least) continue;
                least = far;
                Holds = i;
            }
        }
        if (Holds < 0 || !answered) return Holds;
        Met = true;
        int answeredTo = Holds;
        Holds = -1;
        return answeredTo;
    }
}
