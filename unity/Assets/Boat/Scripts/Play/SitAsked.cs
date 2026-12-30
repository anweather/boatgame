using System.Collections.Generic;
using UnityEngine;

// What one of the crew is told at the foot of the picture while a friend sits to let time pass (#1667): somebody on their feet is asked once for each time a friend sits down, for a few seconds, never twice in a minute and not while their hands are full in a blow or they are in the water (it waits until they are free); one who sits sees who is still up and whether they were asked; and those who were sitting are told who got up. It decides which of these shows, about whom and how strongly; the words are SitWords'. One a player, on their own machine, in real seconds.
public sealed class SitAsked
{
    public enum Line { None, SitToo, StillUp, GotUp }

    public struct Mate
    {
        public int id;
        public bool asks, told;
    }

    public const float Stays = 8f, StaysAgain = 4f, Fades = 0.4f, Apart = 60f, StrongWind = 3f, WalksOn = 1f;

    public Line Now { get; private set; }
    public int About { get; private set; } = -1;
    public float Much { get; private set; }
    public bool Told { get; private set; }

    readonly List<int> asked = new(), sat = new();
    float left, sinceAsked = Apart, holds;
    int upWas;

    public static bool Busy(bool inWater, bool climbs, bool falls, bool down, bool holdsLine, float windStrength) =>
        inWater || climbs || falls || down || holdsLine && windStrength >= StrongWind;

    public bool Answered(bool pressed)
    {
        if (!pressed || Now != Line.SitToo || left <= 0f) return false;
        left = 0f;
        holds = WalksOn;
        return true;
    }

    public bool WalkWaits(bool walks, float realSeconds)
    {
        holds = walks ? Mathf.Max(0f, holds - realSeconds) : 0f;
        return holds > 0f;
    }

    public void Step(bool asks, bool busy, IReadOnlyList<Mate> mates, float realSeconds)
    {
        realSeconds = Mathf.Max(0f, realSeconds);
        sinceAsked += realSeconds;
        int gotUp = -1, waits = -1, up = 0;
        for (int i = sat.Count - 1; i >= 0; i--)
            if (!Asks(mates, sat[i]))
            {
                if (Here(mates, sat[i])) gotUp = sat[i];
                Forgets(sat[i]);
                sat.RemoveAt(i);
            }
        for (int k = 0; k < mates.Count; k++)
        {
            var m = mates[k];
            if (!m.asks)
            {
                up += m.told ? 101 : 100;
                continue;
            }
            if (!sat.Contains(m.id)) sat.Add(m.id);
            if (waits < 0 && !asked.Contains(m.id)) waits = m.id;
        }
        if (asks) Sits(gotUp, up);
        else Stands(busy, waits, mates);
        Told = !asks && sat.Count > 0 && waits < 0;
        upWas = asks ? up : 0;
        left = Mathf.Max(0f, left - realSeconds);
        Much = Mathf.MoveTowards(Much, left > 0f ? 1f : 0f, realSeconds / Fades);
        if (Much <= 0f && left <= 0f) Now = Line.None;
    }

    void Sits(int gotUp, int up)
    {
        KnowsAll();
        if (Now == Line.SitToo) left = 0f;
        if (gotUp >= 0) Shows(Line.GotUp, gotUp, StaysAgain);
        else if (up == 0 && Now == Line.StillUp) left = 0f;
        else if (up > 0 && up != upWas && !(Now == Line.GotUp && left > 0f)) Shows(Line.StillUp, -1, upWas == 0 ? Stays : StaysAgain);
    }

    void Stands(bool busy, int waits, IReadOnlyList<Mate> mates)
    {
        if (Now == Line.SitToo && (busy || !Asks(mates, About)) || Now == Line.StillUp || Now == Line.GotUp) left = 0f;
        if (busy || waits < 0 || sinceAsked < Apart) return;
        Shows(Line.SitToo, waits, Stays);
        sinceAsked = 0f;
        KnowsAll();
    }

    void Forgets(int id)
    {
        for (int i = asked.Count - 1; i >= 0; i--)
            if (asked[i] == id) asked.RemoveAt(i);
    }

    void KnowsAll()
    {
        foreach (int id in sat)
            if (!asked.Contains(id)) asked.Add(id);
    }

    void Shows(Line line, int about, float seconds)
    {
        Now = line;
        About = about;
        left = seconds;
    }

    static bool Here(IReadOnlyList<Mate> mates, int id)
    {
        foreach (var m in mates)
            if (m.id == id) return true;
        return false;
    }

    static bool Asks(IReadOnlyList<Mate> mates, int id)
    {
        for (int k = 0; k < mates.Count; k++)
            if (mates[k].id == id) return mates[k].asks;
        return false;
    }
}
