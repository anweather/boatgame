using UnityEngine;

// The rope over the yard: one end above, one below. Who is above steps off with a stone in the arms, who is below goes up; somebody has to tie it, or the two change places for ever.
public sealed class CounterRope : Challenge
{
    const float Ledge = 4f, Yard = 7.4f, Edge = 0f, Heavy = 0.7f, RopeZ = -0.9f;

    readonly bool[] holds = new bool[2];
    int stoneWith = -1, tied = -1;
    Vector3 stone = new Vector3(-0.4f, Ledge + 0.25f, 1f);
    float speed;

    public CounterRope()
    {
        Block(-4f, 4f, -1f, Ledge, Edge, 5f, Rock);
        Starts(0, 0.8f, 1.6f, 3.1f);
        two[0].at.y = Ledge;
        Starts(1, 1.2f, -4f, 0f);
    }

    public override float Ground(float x, float z) => Mathf.Lerp(-2.4f, 0.15f, Mathf.SmoothStep(0f, 1f, (z + 16f) / 8f)) + Hill(x, z, 10f, 12f, 12f, 7f) + Hill(x, z, -11f, 12f, 12f, 8f);

    static float Side(int who) => who == 0 ? -0.45f : 0.45f;

    Vector3 End(int who) => holds[who] ? two[who].at + new Vector3(0f, 1.75f, 0f) : tied == who ? new Vector3(Side(who), Ledge + 0.3f, 0.5f) : new Vector3(Side(who), two[who].at.y > 3f ? Ledge + 0.9f : 1.2f, RopeZ + 0.2f);

    public override float Along => two[0].at.y > 3.6f && two[1].at.y > 3.6f ? 1f : tied >= 0 ? 0.7f : two[1].at.y > 3.6f ? 0.5f : 0f;

    protected override bool Holds(int who) => holds[who] && (tied >= 0 || two[who].at.z < Edge - 0.2f) && (tied >= 0 || holds[1 - who]);

    protected override void Rules(float dt)
    {
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            Vector3 cleat = new Vector3(Side(who), Ledge + 0.4f, 0.7f);
            if (b.rightNow)
            {
                if (holds[who])
                {
                    if (b.at.y > 3.6f && b.at.z > Edge - 0.4f && b.Reaches(cleat, 1.9f)) tied = who;
                    if (b.at.y > 3.6f && b.at.z < Edge + 0.3f) b.at.z = Edge + 0.35f;
                    holds[who] = false;
                    b.rightTook = false;
                    Heard(Click);
                }
                else if (tied != who && b.Reaches(End(who), 2f))
                {
                    holds[who] = true;
                    b.rightTook = true;
                    Heard(Click);
                }
            }
            if (b.leftNow)
            {
                if (stoneWith == who)
                {
                    stoneWith = -1;
                    b.leftTook = false;
                }
                else if (stoneWith < 0 && b.Reaches(stone, 1.9f))
                {
                    stoneWith = who;
                    b.leftTook = true;
                }
            }
            b.pace = stoneWith == who ? 0.6f : 1f;
        }
        if (stoneWith >= 0) stone = two[stoneWith].at + two[stoneWith].Ahead * 0.35f + new Vector3(0f, 0.95f, 0f);
        else
        {
            float floor = stone.z > Edge && stone.y > Ledge - 0.5f ? Ledge + 0.25f : 0.4f;
            stone.y = Mathf.MoveTowards(stone.y, floor, 6f * dt);
        }
        bool hang0 = Holds(0), hang1 = Holds(1);
        if (tied < 0 && holds[0] && holds[1] && (hang0 || hang1))
        {
            float m0 = hang0 ? 1f + (stoneWith == 0 ? Heavy : 0f) : 0f, m1 = hang1 ? 1f + (stoneWith == 1 ? Heavy : 0f) : 0f;
            bool stays0 = !hang0, stays1 = !hang1;
            if (stays0 || stays1)
            {
                int down = hang0 ? 0 : 1;
                speed = Mathf.MoveTowards(speed, down == 0 ? 2f : -2f, 4f * dt);
            }
            else speed = Mathf.Clamp(speed + (m0 - m1) / (m0 + m1) * Body.Pull * 0.7f * dt, -2.8f, 2.8f);
            float least = -9f;
            for (int who = 0; who < 2; who++)
            {
                Body b = two[who];
                float v = who == 0 ? -speed : speed, y = b.at.y + v * dt, ground = Ground(b.at.x, b.at.z);
                if (y < ground) y = ground;
                if (y > Ledge + 0.35f) y = Ledge + 0.35f;
                if (Mathf.Abs(y - b.at.y) < 0.0001f && Mathf.Abs(v) > 0.3f) least = who;
                if (!(b.stands && v < 0f && y <= ground + 0.01f)) b.at.z = Mathf.MoveTowards(b.at.z, RopeZ, 2f * dt);
                b.at.x = Mathf.MoveTowards(b.at.x, Side(who), 2f * dt);
                b.at.y = y;
                b.goes = Vector3.zero;
                b.stands = false;
            }
            if (least >= 0f && Mathf.Abs(speed) > 1.5f)
            {
                Heard(Thud);
                speed = 0f;
            }
        }
        else speed = 0f;
        for (int who = 0; who < 2; who++)
        {
            if (tied < 0 || tied == who || !holds[who]) continue;
            Body b = two[who];
            b.goes = Vector3.zero;
            b.at.x = Mathf.MoveTowards(b.at.x, Side(who), 2f * dt);
            b.at.z = Mathf.MoveTowards(b.at.z, RopeZ, 2f * dt);
            b.at.y = Mathf.Min(Ledge + 0.3f, b.at.y + 1.1f * dt);
            if (b.at.y < Ledge + 0.25f) continue;
            holds[who] = false;
            b.rightTook = false;
            b.at.z = Edge + 0.35f;
        }
        for (int who = 0; who < 2; who++)
        {
            if (two[who].landedAt > -7f) continue;
            slips++;
            Heard(Yelp);
            two[who].Falls(1f);
            holds[who] = false;
            if (stoneWith == who) stoneWith = -1;
        }
        if (two[0].at.y > 3.9f && two[1].at.y > 3.9f && two[0].stands && two[1].stands && tied >= 0) Ends();
    }

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who], other = two[1 - who];
        bool press = Mathf.Repeat(clock, 0.5f) < 0.25f;
        if (Holds(who) && tied < 0)
        {
            Friend.Looks(ref w, b, other.Eyes);
            if (b.at.y > 3.95f && stoneWith != who)
            {
                Says(who, "I am up! Hold on!", 4f);
                w.turn = Friend.Turn(b.yaw, 0f);
                w.look = 0f;
                w.right = press && Mathf.Abs(Friend.Turn(b.yaw, 0f)) < 0.05f;
            }
            return;
        }
        if (tied >= 0)
        {
            if (b.at.y > 3.6f || holds[who]) return;
            if (stoneWith == who) w.left = press;
            Friend.Walks(ref w, b, new Vector3(Side(who), 0f, RopeZ - 0.4f), 0.3f);
            Friend.Looks(ref w, b, End(who));
            w.right = press && b.Reaches(End(who), 1.9f);
            return;
        }
        if (b.at.y > 3.6f)
        {
            if (stoneWith != who && stone.y > 3.6f)
            {
                Friend.Walks(ref w, b, stone + new Vector3(0f, 0f, 0.7f), 0.3f);
                Friend.Looks(ref w, b, stone);
                w.left = press && b.Reaches(stone, 1.7f);
                return;
            }
            if (!holds[who])
            {
                Friend.Walks(ref w, b, new Vector3(Side(who), 0f, 0.55f), 0.2f);
                Friend.Looks(ref w, b, End(who));
                w.right = press && b.Reaches(End(who), 1.9f);
                return;
            }
            if (f.Hears(holds[1 - who] ? 1 : 0, Tick) == 1 || f.Wrong(3))
            {
                Says(who, "Here I go!", 4f);
                w.ahead = 1f;
                w.turn = Friend.Turn(b.yaw, Mathf.PI);
            }
            else Says(who, "Take the rope!", 4f);
            return;
        }
        if (holds[who])
        {
            Friend.Looks(ref w, b, other.Eyes);
            return;
        }
        Friend.Walks(ref w, b, new Vector3(Side(who), 0f, RopeZ - 0.5f), 0.3f);
        Friend.Looks(ref w, b, End(who));
        w.right = press && b.Reaches(End(who), 1.9f);
    }

    protected override void Things(Shown s, int viewer)
    {
        s.Bar(new Vector3(-2.2f, Ledge - 0.5f, 1.4f), new Vector3(-1.6f, Yard + 0.6f, -0.8f), 0.26f, Wood);
        s.Bar(new Vector3(2.2f, Ledge - 0.5f, 1.4f), new Vector3(1.6f, Yard + 0.6f, -0.8f), 0.26f, Wood);
        s.Bar(new Vector3(-2f, Yard, -0.75f), new Vector3(2f, Yard, -0.75f), 0.2f, Pale);
        s.Bar(new Vector3(-0.45f, Yard + 0.12f, -0.75f), new Vector3(0.45f, Yard + 0.12f, -0.75f), 0.06f, Hemp);
        for (int who = 0; who < 2; who++)
        {
            s.Bar(new Vector3(Side(who), Yard + 0.1f, -0.75f), End(who), 0.06f, Hemp);
            s.Balled(End(who), 0.16f, Hemp);
            s.Bar(new Vector3(Side(who) - 0.2f, Ledge + 0.25f, 0.6f), new Vector3(Side(who) + 0.2f, Ledge + 0.25f, 0.6f), 0.1f, Wood);
            s.Bar(new Vector3(Side(who), Ledge, 0.6f), new Vector3(Side(who), Ledge + 0.25f, 0.6f), 0.12f, Wood);
        }
        s.Balled(stone, 0.55f, new Color(0.55f, 0.53f, 0.5f));
        Palm(s, new Vector3(-3.2f, Ledge, 3.6f), 1f, 0f, true);
        Palm(s, new Vector3(6f, 0.1f, -3f), 2.6f, 0f, true);
    }
}
