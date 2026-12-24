// The mate on deck when one goes down alone: a pair of hands that heaves, brakes and sends air by the words pulled on the cord, and pulls back the word heard, so that one below knows. By this mate's own agreement one pull is stop, or air when the bell hangs still; two is down; three is up; four is in toward the wall, or out again. It eases a worn rope of its own accord, asks when nothing is heard for long, and heaves up when nothing answers.
using UnityEngine;

public enum MateDoes { Waits, Lowers, Heaves, SendsAir, Swings, Eases }

public sealed class MateAbove
{
    public const float Turns = 1.6f, AsksAfter = 80f, GivesUp = 14f, LowersAt = 0.4f, EasesAt = 0.55f, EasesBy = 0.7f, WarnsAt = 0.55f, StandsBy = 55f, SwingTakes = 6.5f, AnswersEvery = 0.7f;

    public readonly BellMan me;
    public MateDoes does;
    public float since, silent, wait, swings = 1f, easedFrom;
    public int heard, answers, sent;
    public bool asked, warned, hauls, below;
    float next;

    public MateAbove(BellRound round, int id)
    {
        me = round.Man(id);
        me.at = new Vector3(-1.6f, BellRound.DeckHigh, 8f);
    }

    void Turn(MateDoes to)
    {
        if (does == to) return;
        does = to;
        since = 0f;
        hauls = false;
        wait = Turns;
    }

    void Say(int pulls)
    {
        answers = pulls;
        next = 0.6f;
    }

    void Hears(BellRound r)
    {
        if (r.cord.words == heard) return;
        heard = r.cord.words;
        if (r.cord.wordFrom == CordEnd.Above) return;
        int word = r.cord.word;
        silent = 0f;
        asked = false;
        Say(word > 4 ? 3 : word);
        if (word == 1) Turn(does == MateDoes.Lowers || does == MateDoes.Heaves || does == MateDoes.Swings ? MateDoes.Waits : MateDoes.SendsAir);
        else if (word == 2) Turn(MateDoes.Lowers);
        else if (word == 4)
        {
            swings = -swings;
            Turn(MateDoes.Swings);
        }
        else Turn(MateDoes.Heaves);
    }

    void Hold(BellHold what, float push)
    {
        me.left = what;
        me.right = BellHold.Nothing;
        me.push = push;
    }

    public void Step(BellRound r, float dt)
    {
        below = false;
        foreach (var m in r.crew) if (m.id != me.id && m.place != BellPlace.Deck) below = true;
        if (!below)
        {
            silent = 0f;
            asked = false;
            answers = 0;
            heard = r.cord.words;
            if (r.rope.paid > 0.02f) Turn(MateDoes.Heaves);
            else if (r.barrel.depth > AirBarrel.OnDeck + 0.05f) Turn(MateDoes.SendsAir);
            else Turn(MateDoes.Waits);
            hauls = true;
        }
        else Hears(r);
        since += dt;
        silent += dt;
        next -= dt;
        if (answers > 0 && next <= 0f)
        {
            r.Pulls(me.id);
            answers--;
            next = AnswersEvery;
        }
        Hold(BellHold.Nothing, 0f);
        wait -= dt;
        if (below) Minds(r);
        if (does == MateDoes.Waits && r.rope.paid <= 0.02f && r.barrel.depth > AirBarrel.OnDeck + 0.05f)
        {
            Turn(MateDoes.SendsAir);
            hauls = true;
        }
        if (wait > 0f) return;
        Works(r);
    }

    void Minds(BellRound r)
    {
        if (does != MateDoes.Waits) return;
        if (r.rope.Worn > EasesAt)
        {
            easedFrom = r.rope.paid;
            Turn(MateDoes.Eases);
        }
        else if (!warned && BellSea.Told(r.now) >= WarnsAt)
        {
            warned = true;
            Say(3);
        }
        else if (!asked && silent > AsksAfter)
        {
            asked = true;
            silent = AsksAfter;
            Say(1);
        }
        else if (asked && silent > AsksAfter + GivesUp) Turn(MateDoes.Heaves);
    }

    void Works(BellRound r)
    {
        switch (does)
        {
            case MateDoes.Lowers:
                if (r.slack > 0.35f) Turn(MateDoes.Waits);
                else Hold(r.rope.going < LowersAt ? BellHold.Brake : BellHold.Nothing, 0f);
                break;
            case MateDoes.Heaves:
                Hold(BellHold.Bar, 2f);
                if (r.rope.paid <= 0.02f) Turn(MateDoes.Waits);
                break;
            case MateDoes.Eases:
                Hold(BellHold.Bar, 2f);
                if (easedFrom - r.rope.paid > EasesBy || since > 8f) Turn(MateDoes.Waits);
                break;
            case MateDoes.Swings:
                Hold(BellHold.Brace, -swings);
                if (since > SwingTakes) Turn(MateDoes.Waits);
                break;
            case MateDoes.SendsAir:
                Sends(r);
                break;
        }
    }

    void Sends(BellRound r)
    {
        var b = r.barrel;
        if (!hauls && (b.air < 0.05f || since > StandsBy)) hauls = true;
        if (hauls)
        {
            if (b.state == BarrelIs.Hanging) Hold(BellHold.BarrelLine, -1f);
            if (b.depth > AirBarrel.OnDeck + 0.05f || b.air < AirBarrel.Air - 0.02f) return;
            sent++;
            Turn(MateDoes.Waits);
        }
        else if (b.depth < r.rim + 0.5f) Hold(BellHold.BarrelLine, 1f);
        else if (b.depth > r.rim + 1.2f) Hold(BellHold.BarrelLine, -1f);
    }
}
