// Where heads turn (the soft part): for each kind of minute (at the helm, a mate aboard, talking, loading, fishing, gathering, building, walking in from the landing, on a hilltop, waiting) the few things a head points at and the share of the minute for each. Written down from what the job asks a player to watch, not measured on anyone; docs/research/what-a-crew-looks-at/README.md gives the table and what the count becomes when it is wrong.
using System.Collections.Generic;
using UnityEngine;

public enum Toward
{
    Ahead, SailUp, Astern, Mate, Land, Round, Person, Task, Boat, Fire, Seaward, Inland, Down, Up,
}

public readonly struct Turn
{
    public readonly Toward toward;
    public readonly float share, pitch, spread;

    public Turn(Toward toward, float share, float pitch = -4f, float spread = 12f)
    {
        this.toward = toward;
        this.share = share;
        this.pitch = pitch;
        this.spread = spread;
    }
}

public static class Eyes
{
    static readonly Turn[] Helm = { new(Toward.Ahead, 0.45f, -2f), new(Toward.SailUp, 0.12f, 14f), new(Toward.Land, 0.2f, -1f), new(Toward.Mate, 0.13f, -8f), new(Toward.Round, 0.1f, 0f, 90f) };
    static readonly Turn[] Aboard = { new(Toward.Ahead, 0.25f, -1f), new(Toward.Land, 0.28f, 0f), new(Toward.Mate, 0.2f, -5f), new(Toward.Round, 0.17f, 2f, 90f), new(Toward.Down, 0.1f, -35f, 60f) };
    static readonly Turn[] Talk = { new(Toward.Person, 0.55f, -3f, 6f), new(Toward.Fire, 0.12f, -8f), new(Toward.Round, 0.23f, -3f, 90f), new(Toward.Mate, 0.1f, -4f) };
    static readonly Turn[] Load = { new(Toward.Down, 0.35f, -30f, 40f), new(Toward.Boat, 0.35f, -8f), new(Toward.Inland, 0.15f, -4f, 25f), new(Toward.Round, 0.15f, -2f, 90f) };
    static readonly Turn[] Fishing = { new(Toward.Seaward, 0.65f, -12f, 14f), new(Toward.Seaward, 0.15f, 3f, 30f), new(Toward.Mate, 0.1f, -4f), new(Toward.Round, 0.1f, -2f, 90f) };
    static readonly Turn[] Gathering = { new(Toward.Task, 0.6f, -18f, 25f), new(Toward.Round, 0.3f, -4f, 90f), new(Toward.Mate, 0.1f, -5f) };
    static readonly Turn[] Building = { new(Toward.Down, 0.55f, -28f, 40f), new(Toward.Seaward, 0.15f, -4f, 30f), new(Toward.Round, 0.2f, -4f, 90f), new(Toward.Mate, 0.1f, -5f) };
    static readonly Turn[] Walking = { new(Toward.Inland, 0.65f, -6f, 14f), new(Toward.Round, 0.2f, -3f, 90f), new(Toward.Down, 0.1f, -25f), new(Toward.Mate, 0.05f, -4f) };
    static readonly Turn[] ComingIn = { new(Toward.Inland, 0.75f, -3f, 10f), new(Toward.Down, 0.1f, -30f), new(Toward.Round, 0.15f, -2f, 60f) };
    static readonly Turn[] Hill = { new(Toward.Land, 0.45f, -6f, 30f), new(Toward.Round, 0.4f, -6f, 180f), new(Toward.Down, 0.15f, -22f, 30f) };
    static readonly Turn[] Waiting = { new(Toward.Fire, 0.35f, -10f), new(Toward.Seaward, 0.25f, 2f, 30f), new(Toward.Mate, 0.15f, -4f), new(Toward.Up, 0.1f, 25f, 60f), new(Toward.Round, 0.15f, -2f, 90f) };

    public static Turn[] Of(Job job) => job switch
    {
        Job.Helm => Helm,
        Job.Aboard => Aboard,
        Job.Talk => Talk,
        Job.Load => Load,
        Job.Fish => Fishing,
        Job.Gather => Gathering,
        Job.Build => Building,
        Job.Walk => Walking,
        Job.ComeIn => ComingIn,
        Job.Hill => Hill,
        _ => Waiting,
    };

    public static float[] Middle()
    {
        var w = new float[View.Wide * View.High];
        float sum = 0f;
        for (int r = 0; r < View.High; r++)
            for (int c = 0; c < View.Wide; c++)
            {
                float x = (c + 0.5f - View.Wide * 0.5f) * View.Degree / 11f, y = (r + 0.5f - View.High * 0.5f) * View.Degree / 8f;
                sum += w[r * View.Wide + c] = Mathf.Exp(-0.5f * (x * x + y * y));
            }
        for (int k = 0; k < w.Length; k++) w[k] /= sum;
        return w;
    }
}

public enum Job
{
    Helm, Aboard, Talk, Load, Fish, Gather, Build, Walk, ComeIn, Hill, Wait,
}
