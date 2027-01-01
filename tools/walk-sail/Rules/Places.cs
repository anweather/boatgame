using System.Collections.Generic;
using UnityEngine;

// How many she carries in the web game and where they stand: six, whoever is aboard counted, oneself and the game's own people too; which six they are when more got on in the same moment; and room on her deck, so that nobody stands in another, in the mast or before the oar somebody works, and nobody can keep another from the oar. Every page works it out by itself from what it hears of the others, and all come to the same.
public sealed class Places
{
    public const int Carries = 6;
    public const float Squeezes = 0.3f, Yields = 1.6f, SweepPort = -0.4f, SweepStarboard = 0.8f, SweepAhead = -0.2f, Pressed = 0.44f;
    const int Rounds = 4;
    static readonly float[] StandsAt = { -0.75f, 0.65f, 0.75f, 0.65f, -0.75f, -0.05f, 0.75f, 1.35f, -0.75f, 1.35f, 0f, 0.3f, 0f, 0.95f, 0.75f, -0.05f, -0.75f, -0.7f };

    sealed class One
    {
        public int id, turn;
        public Vector2 at;
        public bool works;
    }

    readonly List<One> all = new List<One>();
    public bool oarWorked;

    public void Clears()
    {
        all.Clear();
        oarWorked = false;
    }

    public void Has(int id, int turn, float x, float z, bool works) => all.Add(new One { id = id, turn = turn, at = new Vector2(x, z), works = works });

    public int Aboard => all.Count;

    public bool Full => all.Count >= Carries;

    public int NextTurn()
    {
        int last = 0;
        foreach (var o in all)
            if (o.turn > last) last = o.turn;
        return last + 1;
    }

    public bool Keeps(int id, int turn)
    {
        int before = 0;
        foreach (var o in all)
            if (o.id != id && (o.turn < turn || o.turn == turn && o.id < id)) before++;
        return before < Carries;
    }

    float Room(Vector2 at, int but)
    {
        float least = 9f;
        foreach (var o in all)
            if (o.id != but) least = Mathf.Min(least, (o.at - at).magnitude);
        return least;
    }

    bool StandsInAnEarlier(int id, Vector2 at)
    {
        foreach (var o in all)
            if (o.id < id && (o.at - at).magnitude < Pressed) return true;
        return false;
    }

    public Vector2 Free() => FreeBut(0);

    Vector2 FreeBut(int id)
    {
        var best = new Vector2(StandsAt[0], StandsAt[1]);
        float most = -1f;
        for (int i = 0; i < StandsAt.Length; i += 2)
        {
            var at = new Vector2(StandsAt[i], StandsAt[i + 1]);
            float room = Room(at, id);
            if (room >= Deck.Elbow) return at;
            if (room <= most) continue;
            most = room;
            best = at;
        }
        return best;
    }

    static Vector2 OffTheMast(Vector2 at) => Deck.Walked(at, new Vector2(0f, 0f));

    public static bool BeforeTheOar(Vector2 at) => at.x > SweepPort && at.x < SweepStarboard && at.y < SweepAhead;

    static Vector2 OffTheOar(Vector2 at) => !BeforeTheOar(at) ? at : at.x - SweepPort < SweepAhead - at.y ? new Vector2(SweepPort, at.y) : new Vector2(at.x, SweepAhead);

    Vector2 Apart(int id, Vector2 at, float elbow, bool workersOnly)
    {
        foreach (var o in all)
        {
            if (o.id == id || workersOnly && !o.works) continue;
            var off = at - o.at;
            float far = off.magnitude, wants = o.works ? Mathf.Max(elbow, Deck.Elbow) : elbow;
            if (far >= wants) continue;
            at = far < 0.01f ? o.at + new Vector2(id < o.id ? wants : -wants, 0f) : o.at + off * (wants / far);
        }
        return at;
    }

    public Vector2 Passes(int id, Vector2 at) => OffTheMast(Deck.Kept(Apart(id, at, Squeezes, false)));

    public Vector2 MakesRoom(int id, Vector2 from, bool sits, float dt)
    {
        var to = from;
        for (int i = 0; i < Rounds; i++)
        {
            to = Apart(id, to, Deck.Elbow, sits);
            if (oarWorked) to = OffTheOar(to);
            to = OffTheMast(Deck.Kept(to));
        }
        if (!sits && StandsInAnEarlier(id, to)) to = FreeBut(id);
        var by = to - from;
        float far = by.magnitude, most = Yields * dt;
        return far <= most ? to : from + by * (most / far);
    }
}
