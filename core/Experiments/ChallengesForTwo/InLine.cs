using UnityEngine;

// In line: from the raft one sees a stone on the beach and, over the dune, the tall mark a friend carries. When the two stand in line the way through the reef lies under them; let go the rope and find out.
public sealed class InLine : Challenge
{
    const float StartZ = -34f, ReefZ = -15f, StoneZ = 1f, PoleZ = 17f, GapX = 3f, GapWide = 1.05f, Pace0 = 2.6f, Deck = 0.4f;

    Vector3 raft = new Vector3(0f, 0f, StartZ);
    Vector3 pole = new Vector3(-6f, 0f, PoleZ);
    bool planted, sails, held;
    float struck = -9f, sway;
    int tries;

    public InLine()
    {
        Starts(0, 0f, StartZ, 0f);
        two[0].at.y = Deck;
        Starts(1, -6.6f, PoleZ - 0.6f, 0.6f);
    }

    public override float Restful(int who) => who == 0 ? 0.03f : -0.1f;
    static float Line(float z) => GapX * (z - StartZ) / (ReefZ - StartZ);
    public static float Stone => Line(StoneZ);
    public static float Right => Line(PoleZ);

    public override float Ground(float x, float z)
    {
        float beach = Mathf.Lerp(-3f, 0.4f, Mathf.SmoothStep(0f, 1f, (z + 10f) / 9f)), dune = 3.3f * Mathf.SmoothStep(0f, 1f, (z - 4f) / 4f) * Mathf.SmoothStep(0f, 1f, (14.5f - z) / 3.5f);
        return beach + dune * (0.9f + 0.1f * Mathf.Sin(x * 0.4f)) + Hill(x, z, 6f, 42f, 26f, 11f);
    }

    protected override float Floor(int who, Vector3 at) => Mathf.Abs(at.x - raft.x) < 1.5f && Mathf.Abs(at.z - raft.z) < 1.8f ? Deck : float.NegativeInfinity;
    public override float Along => sails ? 0.5f + 0.5f * Mathf.Clamp01((raft.z - StartZ) / (-6f - StartZ)) : planted ? 0.4f : 0.3f * Mathf.Clamp01(1f - Mathf.Abs(pole.x - Right) / 14f);
    float Aim(float z) => Stone + (Stone - pole.x) / (StoneZ - PoleZ) * (z - StoneZ);

    protected override void Rules(float dt)
    {
        Body carrier = two[1], looker = two[0];
        if (planted || !held)
        {
            if ((carrier.leftNow || carrier.rightNow) && carrier.Reaches(pole + new Vector3(0f, 1f, 0f), 1.9f) && !sails)
            {
                planted = false;
                held = true;
                carrier.leftTook = carrier.rightTook = true;
                Heard(Click);
            }
        }
        else if (carrier.leftNow || carrier.rightNow)
        {
            held = false;
            planted = true;
            carrier.leftTook = carrier.rightTook = false;
            pole = carrier.at + new Vector3(0f, 0f, 0.5f);
            pole.y = Ground(pole.x, pole.z);
            Heard(Thud);
        }
        if (held)
        {
            carrier.at.z = Mathf.Clamp(carrier.at.z, 14.8f, 20f);
            pole = carrier.at + new Vector3(0f, 0f, 0.5f);
            sway = Mathf.Sin(clock * 2.3f) * 0.03f;
            carrier.pace = 0.6f;
        }
        else
        {
            sway *= 0.95f;
            carrier.pace = 1f;
        }
        Vector3 was = raft;
        if (!sails && looker.at.y > 0f && (looker.leftNow && looker.right || looker.rightNow && looker.left) && clock - struck > 3f)
        {
            sails = true;
            tries++;
            Heard(Click);
        }
        if (sails && !done)
        {
            raft.z += Pace0 * Mathf.Clamp01((raft.z - StartZ) / 3f + 0.3f) * dt;
            raft.x += Mathf.Clamp(Aim(raft.z + 2.5f) - raft.x, -1.3f, 1.3f) * 1.4f * dt;
            if (raft.z > ReefZ - 1.6f && raft.z < ReefZ + 1f && Mathf.Abs(raft.x - GapX) > GapWide)
            {
                sails = false;
                struck = clock;
                slips++;
                Heard(Crack);
                looker.goes = new Vector3(0f, 5f, 5f);
                looker.stands = false;
                looker.at.y += 0.2f;
            }
            if (raft.z > -5.5f) Ends();
        }
        else if (!sails && raft.z > StartZ + 0.05f && !done && clock - struck > 1.5f)
        {
            raft.z = Mathf.MoveTowards(raft.z, StartZ, 5f * dt);
            raft.x = Mathf.MoveTowards(raft.x, 0f, 2f * dt);
        }
        if (looker.at.y > 0.2f && Mathf.Abs(looker.at.x - was.x) < 1.6f && Mathf.Abs(looker.at.z - was.z) < 1.9f) looker.at += raft - was;
        if (looker.swims)
        {
            if (clock - struck > 2.2f && Mathf.Abs(looker.at.z - raft.z) > 2.4f) looker.goes = (raft - looker.at).normalized * 6f;
            if (Mathf.Abs(looker.at.x - raft.x) < 2.6f && Mathf.Abs(looker.at.z - raft.z) < 2.9f)
            {
                looker.at = raft + new Vector3(0f, Deck, 0f);
                looker.swims = false;
                looker.goes = Vector3.zero;
            }
        }
        else if (!sails && !done && looker.stands && looker.at.y < 0.3f && looker.at.y > 0.2f) looker.at = raft + new Vector3(0f, Deck, 0f);
    }

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who], other = two[1 - who];
        if (who == 0)
        {
            if (b.swims) return;
            Friend.Looks(ref w, b, new Vector3((Stone + pole.x) / 2f, 3f, StoneZ));
            if (sails)
            {
                Says(who, "Hold on!", 9f);
                return;
            }
            float slope = pole.x - raft.x, seen = raft.x + slope * (StoneZ - StartZ) / (pole.z - StartZ) - Stone, least = f.Wrong(tries) ? 0.9f : 0.32f;
            int sign = seen > least ? 1 : seen < -least ? 2 : 3;
            if (sign == 3)
            {
                if (planted) w.left = w.right = Mathf.Repeat(clock, 1f) < 0.5f;
                else w.left = w.right = held;
                Says(who, planted ? "Letting go!" : "There! Put it down!", 3f);
                if (!planted && f.Hears(3, Tick) != 3) return;
                return;
            }
            if (Mathf.Abs(seen) < 1.3f && Mathf.Repeat(clock, 1.5f) < 0.65f) return;
            w.left = sign == 1;
            w.right = sign == 2;
            Says(who, sign == 1 ? (Mathf.Abs(seen) < 1.3f ? "A little left." : "Left! My left!") : Mathf.Abs(seen) < 1.3f ? "A little right." : "Right! My right!", 2f);
            return;
        }
        if (sails) return;
        Vector3 sea = new Vector3(raft.x, 3f, raft.z);
        if (!held)
        {
            int again = f.Hears(other.Sign == 1 || other.Sign == 2 ? 1 : 0, Tick);
            if (planted && again == 0) return;
            Friend.Walks(ref w, b, pole, 1.1f);
            Friend.Looks(ref w, b, pole + new Vector3(0f, 1f, 0f));
            w.right = b.Reaches(pole + new Vector3(0f, 1f, 0f), 1.7f) && Mathf.Repeat(clock, 0.5f) < 0.2f;
            return;
        }
        int said = f.Hears(other.Sign, Tick);
        w.turn = Friend.Turn(b.yaw, Mathf.PI);
        if (said == 3)
        {
            w.right = Mathf.Repeat(clock, 1f) < 0.3f;
            return;
        }
        float step = said == 1 ? -1f : said == 2 ? 1f : 0f;
        if (f.Wrong(30 + (int)(clock / 6f)) && clock < 14f)
        {
            step = -step;
            Says(who, "That is left!", 5f);
        }
        if (step == 0f || b.at.x < -10f && step < 0f || b.at.x > 16f && step > 0f) return;
        Friend.Goes(ref w, b, new Vector3(b.at.x + 2f * step, 0f, PoleZ), 0.1f);
    }

    protected override void Things(Shown s, int viewer)
    {
        Vector3 foot = pole + new Vector3(0f, held ? 0.7f : -0.3f, 0f), top = foot + new Vector3(sway * 7f, 7.2f, 0f);
        s.Bar(foot, top, 0.2f, Red);
        s.Turned(Shown.Cone, top - new Vector3(0f, 0.55f, 0f), new Vector3(3.2f, 3.2f, 3.2f), 0f, 0f, 0f, Red);
        s.Turned(Shown.Ball, new Vector3(Stone, 0.7f, StoneZ), new Vector3(1.3f, 4.4f, 1.1f), 0f, 0f, 0f, Foam);
        s.Turned(Shown.Ball, new Vector3(Stone, 0.3f, StoneZ), new Vector3(1.9f, 1.1f, 1.5f), 0f, 0f, 0f, Rock);
        for (int i = 0; i < 26; i++)
        {
            float x = -16f + i * 1.3f;
            if (Mathf.Abs(x - GapX) < GapWide + 0.35f) continue;
            float b = 0.5f + 0.5f * Mathf.Sin(clock * 1.7f + i * 1.9f);
            s.Turned(Shown.Ball, new Vector3(x, -0.25f, ReefZ + 0.5f * Mathf.Sin(i * 2.3f)), new Vector3(1.7f, 0.75f, 1.6f), i, 0f, 0f, Dark);
            s.Turned(Shown.Ball, new Vector3(x + 0.2f, 0.06f, ReefZ - 0.5f + 0.5f * Mathf.Sin(i * 2.3f)), new Vector3(1.5f, 0.2f + 0.3f * b, 0.8f), i, 0f, 0f, Foam);
        }
        for (int i = 0; i < 6; i++) s.Bar(raft + new Vector3(-1.35f + i * 0.54f, Deck - 0.25f, -1.8f), raft + new Vector3(-1.35f + i * 0.54f, Deck - 0.25f, 1.8f), 0.5f, i % 2 == 0 ? Wood : Pale);
        s.Bar(raft + new Vector3(-1.2f, Deck, -1.4f), raft + new Vector3(-1.2f, 4.6f, -1.4f), 0.14f, Wood);
        s.Puts(Shown.Box, raft + new Vector3(-0.3f, 3.6f, -1.4f), new Vector3(1.7f, 0f, 0f), new Vector3(0f, sails ? 1.7f : 0.3f, 0f), new Vector3(0f, 0f, 0.05f), Straw);
        s.Bar(new Vector3(0.9f, -3f, StartZ + 2.6f), new Vector3(0.9f, 0.9f, StartZ + 2.6f), 0.24f, Wood);
        if (!sails && !done) s.Rope(new Vector3(0.9f, 0.7f, StartZ + 2.6f), raft + new Vector3(0.7f, Deck, 1.7f), 0.1f, 0.06f, Hemp);
        for (int i = 0; i < 5; i++) Palm(s, new Vector3(-12f + i * 7f, 1.2f, 25f + 2f * (i % 2)), i * 1.7f, 0f, false);
    }
}
