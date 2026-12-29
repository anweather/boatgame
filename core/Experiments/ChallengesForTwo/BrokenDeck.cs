using UnityEngine;

// The broken deck: a loose board over a barrel under the wreck's deck. One stands on its far end, the other jumps down on the near end, and up goes the friend; from above the friend throws the ladder down.
public sealed class BrokenDeck : Challenge
{
    const float Middle = 2f, High = 0.75f, Far = 2.6f, Near = 1.9f, Deck = 3.6f, Edge = 5f, Gives = 0.9f, Least = 3.4f, BoardWide = 0.55f, LadderX = -1.6f;

    float tip = 1f, tips, thrown = -1f;
    bool ladder, flying;
    int flown;

    public BrokenDeck()
    {
        Block(-4f, 3.2f, 3.3f, Deck, Edge, 10f, Wood);
        Block(-4f, 3.2f, -1f, 3.3f, Edge + 0.25f, 10f, new Color(0.4f, 0.28f, 0.18f));
        Block(-1.2f, 1.2f, -1f, 2.1f, -2.2f, -0.35f, Rock);
        Block(-1.5f, 1.3f, -1f, 1.4f, -3.3f, -2.2f, Rock);
        Block(-1.7f, 1.5f, -1f, 0.75f, -4.4f, -3.3f, Rock);
        Starts(0, 2.6f, 0.5f, 0f);
        Starts(1, -2.8f, -4f, 0.4f);
    }

    public override float Ground(float x, float z) => Mathf.Lerp(-2.4f, 0.12f, Mathf.SmoothStep(0f, 1f, (z + 15f) / 9f)) + Hill(x, z, 14f, 22f, 16f, 5f) + Hill(x, z, -16f, 26f, 18f, 6f);

    float Slope => tip > 0f ? tip * (0.05f - High) / Far : -tip * (High - 0.05f) / Near;

    float Board(float z) => High + Slope * (z - Middle);

    bool OnBoard(Vector3 at) => Mathf.Abs(at.x) < BoardWide && at.z > Middle - Near - 0.15f && at.z < Middle + Far + 0.15f;

    protected override float Floor(int who, Vector3 at) => OnBoard(at) && at.y > Board(at.z) - 0.75f ? Board(at.z) : float.NegativeInfinity;

    public override float Along => two[0].at.y > 3.3f && two[1].at.y > 3.3f ? 1f : ladder ? 0.8f : Mathf.Max(two[0].at.y, two[1].at.y) > 3.3f ? 0.6f : 0.05f * Mathf.Min(6, flown);

    protected override void Rules(float dt)
    {
        float pull = 0f;
        for (int i = 0; i < 2; i++)
        {
            Body b = two[i], other = two[1 - i];
            if (!b.stands || !OnBoard(b.at) || b.at.y > Board(b.at.z) + 0.1f) continue;
            float arm = b.at.z - Middle;
            pull += arm;
            if (arm > -0.4f || b.landedAt > -1.5f) continue;
            Heard(Creak);
            tips = -9f;
            float theirs = other.at.z - Middle;
            if (!other.stands || !OnBoard(other.at) || theirs < 0.4f) continue;
            other.goes.y = -b.landedAt * Gives * theirs / -arm;
            other.stands = false;
            other.at.y += 0.1f;
            thrown = clock;
            flying = true;
            flown++;
            Heard(Whoosh);
        }
        if (clock - thrown > 0.35f || thrown < 0f) tips = Mathf.MoveTowards(tips, pull > 0.2f ? 2.5f : pull < -0.2f ? -2.5f : 0.8f, 12f * dt);
        tip = Mathf.Clamp(tip + tips * dt, -1f, 1f);
        if (flying && clock - thrown > 0.5f && (two[0].stands || two[0].swims) && (two[1].stands || two[1].swims))
        {
            flying = false;
            if (two[0].at.y < 3.3f && two[1].at.y < 3.3f)
            {
                slips++;
                Heard(Thud);
                for (int i = 0; i < 2; i++)
                    if (!OnBoard(two[i].at)) two[i].Falls(0.8f);
            }
        }
        Vector3 roll = new Vector3(LadderX, Deck + 0.3f, Edge + 0.3f);
        for (int i = 0; i < 2; i++)
        {
            Body b = two[i];
            if (!ladder && b.at.y > 3.3f && (b.leftNow || b.rightNow) && b.Reaches(roll, 1.7f))
            {
                ladder = true;
                Heard(Click);
            }
            if (ladder && b.at.y < Deck - 0.05f && Mathf.Abs(b.at.x - LadderX) < 0.6f && b.at.z > Edge - 0.8f && b.at.z < Edge + 0.2f && Vector3.Dot(b.goes, new Vector3(0f, 0f, 1f)) > -0.5f && Vector3.Dot(b.Ahead, new Vector3(0f, 0f, 1f)) > 0.4f)
            {
                b.goes.y = 1.9f;
                b.stands = false;
            }
        }
        if (two[0].at.y > 3.5f && two[1].at.y > 3.5f && two[0].stands && two[1].stands) Ends();
    }

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who], other = two[1 - who];
        Vector3 end = new Vector3(0f, 0.1f, Middle + Far - 0.25f);
        if (b.at.y > 3.3f)
        {
            Vector3 roll = new Vector3(LadderX, Deck + 0.3f, Edge + 0.3f);
            if (ladder) Friend.Looks(ref w, b, other.Eyes);
            else if (Friend.Walks(ref w, b, new Vector3(LadderX, 0f, Edge + 0.9f), 0.25f))
            {
                Friend.Looks(ref w, b, roll);
                w.right = b.Reaches(roll, 1.6f) && Mathf.Repeat(clock, 0.5f) < 0.25f;
            }
            return;
        }
        if (ladder || other.at.y > 3.3f)
        {
            if (Mathf.Abs(b.at.x - LadderX) > 0.35f && b.at.z > 1f && Mathf.Abs(b.at.z - 3.8f) > 0.3f && b.at.z < 4.2f) Friend.Walks(ref w, b, new Vector3(b.at.x > 0f ? 1.8f : LadderX, 0f, 3.8f), 0.2f);
            if (b.at.y < 0.6f && b.at.z < 2.5f) Friend.Walks(ref w, b, new Vector3(-1.8f, 0f, 3f), 0.2f);
            else if (Mathf.Abs(b.at.x - LadderX) > 0.3f && b.at.y < 1.5f) Friend.Walks(ref w, b, new Vector3(LadderX, 0f, 3.9f), 0.2f);
            else if (ladder)
            {
                Friend.Goes(ref w, b, new Vector3(LadderX, 0f, Edge + 1f), 0.1f);
                w.turn = Friend.Turn(b.yaw, 0f);
            }
            return;
        }
        bool up = other.at.y > 0.6f && other.at.z < 0f, there = OnBoard(other.at) && other.at.z > Middle;
        bool flies = up || (!there && who == 0);
        if (flies)
        {
            if (!b.stands)
            {
                if (b.goes.y > -4f) w.ahead = b.at.y > 2.4f ? 1f : 0.15f;
                w.turn = Friend.Turn(b.yaw, 0f);
                return;
            }
            if (f.Wrong(flown)) end.z = Middle + 0.9f;
            bool on = Mathf.Abs(b.at.x) < 0.4f && b.at.z > Middle;
            if (!on && b.at.z < end.z - 0.7f) Friend.Walks(ref w, b, new Vector3(1.4f, 0f, end.z - 0.4f), 0.2f);
            else if (Friend.Walks(ref w, b, end, 0.12f))
            {
                w.turn = Friend.Turn(b.yaw, up && clock % 4f < 2f ? 3.14f : 0f);
                if (up) Says(who, "Jump!", 3f);
            }
            return;
        }
        if (b.at.y > 1.9f)
        {
            bool ready = f.Hears(there && other.stands && other.at.z > Middle + 0.7f ? 1 : 0, Tick) == 1;
            Vector3 aim = new Vector3(0f, 0f, 0.42f);
            if (!b.stands) Friend.Goes(ref w, b, aim, 0.08f);
            else if (!ready) Friend.Walks(ref w, b, new Vector3(0f, 0f, -1f), 0.15f);
            else
            {
                Friend.Goes(ref w, b, aim, 0.05f, 0.75f);
                w.turn = Friend.Turn(b.yaw, 0f);
                w.jump = b.at.z > -0.75f && !f.Wrong(flown + 40);
                if (w.jump) Says(who, "Here I come!", 3f);
            }
        }
        else if (b.at.z > -4.3f && b.at.y < 0.6f && b.stands) Friend.Walks(ref w, b, new Vector3(b.at.x > 0f ? 2.4f : -2.4f, 0f, Mathf.Abs(b.at.x) > 2f ? -5.2f : b.at.z), 0.2f);
        else if (Mathf.Abs(b.at.x) > 0.5f && b.at.y < 0.6f && b.stands) Friend.Walks(ref w, b, new Vector3(0f, 0f, -5.4f), 0.4f);
        else
        {
            Friend.Walks(ref w, b, new Vector3(0f, 0f, -1.1f), 0.1f);
            w.jump = b.stands && Mathf.Abs(b.at.x) < 0.9f && (b.at.y > 0.6f || b.at.z > -5.35f) && Mathf.Abs(Friend.Turn(b.yaw, 0f)) < 0.08f;
        }
    }

    protected override void Things(Shown s, int viewer)
    {
        Vector3 a = new Vector3(0f, Board(Middle - Near) - 0.05f, Middle - Near), c = new Vector3(0f, Board(Middle + Far) - 0.05f, Middle + Far);
        Vector3 y = c - a;
        s.Puts(Shown.Box, (a + c) * 0.5f, new Vector3(1f, 0f, 0f), new Vector3(0f, 0.09f, 0f), y, Pale);
        s.Bar(new Vector3(-0.6f, 0.4f, Middle), new Vector3(0.6f, 0.4f, Middle), 0.68f, Wood);
        for (int i = 0; i < 5; i++) s.Bar(new Vector3(-3.6f + i * 1.6f, -1f, Edge + 0.12f), new Vector3(-3.7f + i * 1.65f, Deck + 0.05f + 0.35f * (i % 2), Edge + 0.12f), 0.2f, Wood);
        s.Bar(new Vector3(1f, Deck, 8.5f), new Vector3(2.4f, 10.5f, 9.6f), 0.4f, Wood);
        s.Bar(new Vector3(-0.6f, 8.2f, 8.8f), new Vector3(4.2f, 8.9f, 9.4f), 0.2f, Wood);
        s.Puts(Shown.Box, new Vector3(1.2f, 7.4f, 9.1f), new Vector3(1.6f, 0.2f, 0f), new Vector3(0.2f, 1.5f, 0.3f), new Vector3(0f, 0f, 0.04f), Straw);
        s.Boxed(new Vector3(-2.8f, Deck + 0.3f, 7.4f), new Vector3(1f, 0.6f, 0.7f), 0.3f, new Color(0.62f, 0.4f, 0.18f));
        float lid = done ? Mathf.Min(1f, (clock - doneAt) * 1.5f) : 0f;
        s.Turned(Shown.Box, new Vector3(-2.8f, Deck + 0.62f + 0.35f * lid, 7.4f + 0.35f * lid), new Vector3(1.06f, 0.1f, 0.76f), 0.3f, 1.25f * lid, 0f, Straw);
        if (done) s.Long(Shown.Post, new Vector3(-3.1f, Deck + 0.55f + 0.3f * lid, 7.3f), new Vector3(-2.5f, Deck + 0.55f + 0.3f * lid, 7.45f), 0.3f, Red);
        for (int i = 0; i < 5; i++)
        {
            float x = 4f + i * 1.1f, high = 2.9f - i * 0.45f;
            s.Bar(new Vector3(x, -0.6f, Edge + 0.6f + i * 0.25f), new Vector3(x + 0.2f, high * 0.55f, Edge - 0.1f + i * 0.3f), 0.24f, Wood);
            s.Bar(new Vector3(x + 0.2f, high * 0.55f, Edge - 0.1f + i * 0.3f), new Vector3(x + 0.35f, high, Edge + 0.3f + i * 0.3f), 0.2f, Wood);
        }
        s.Bar(new Vector3(3f, 0.1f, Edge + 0.5f), new Vector3(9.4f, -0.1f, Edge + 1.6f), 0.4f, Wood);
        s.Bar(new Vector3(9.2f, -0.4f, Edge + 1.6f), new Vector3(10.6f, 3.4f, Edge + 1.9f), 0.34f, Wood);
        if (!ladder) s.Bar(new Vector3(LadderX - 0.35f, Deck + 0.2f, Edge + 0.35f), new Vector3(LadderX + 0.35f, Deck + 0.2f, Edge + 0.35f), 0.4f, Hemp);
        else
        {
            for (int side = -1; side <= 1; side += 2) s.Bar(new Vector3(LadderX + 0.3f * side, 0.1f, Edge - 0.12f), new Vector3(LadderX + 0.3f * side, Deck, Edge - 0.05f), 0.05f, Hemp);
            for (int i = 0; i < 10; i++) s.Bar(new Vector3(LadderX - 0.3f, 0.3f + i * 0.35f, Edge - 0.1f), new Vector3(LadderX + 0.3f, 0.3f + i * 0.35f, Edge - 0.1f), 0.06f, Pale);
        }
        Palm(s, new Vector3(6f, 0.1f, 4f), 2f, 0f, true);
        Palm(s, new Vector3(-7f, 0.1f, 2f), 4f, 0f, true);
    }
}
