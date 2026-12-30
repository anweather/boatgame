using UnityEngine;

// The hot coal: from the fire to the beacon with nothing to carry it in. A hand holds it two breaths, wet sand puts it out; so it goes from hand to hand, and from friend to friend.
public sealed class HotCoal : Challenge
{
    public const float Burns = 0.44f, Cools = 0.135f, Dies = 1.8f;
    const float Beacon = 58f, Tossed = 4.6f, Arc = 3.4f;
    static readonly Vector3 Fire = new Vector3(0f, 0f, -2f);

    readonly float[,] heat = new float[2, 2];
    Vector3 coal, goes;
    int with = -1, hand;
    float lies, aglow = 1f, gave = -9f;
    bool out0 = true;
    int tosses;
    readonly float[] pressed = { -9f, -9f, -9f, -9f };

    public HotCoal()
    {
        Starts(0, -1.3f, -3.4f, 0.3f);
        Starts(1, 1.7f, -4f, -0.4f);
        Block(-3.2f, -1.6f, -1f, 0.9f, 17f, 18.4f, Rock);
        Block(1.4f, 3f, -1f, 0.8f, 26f, 27.2f, Rock);
        Block(-0.8f, 0.7f, -1f, 0.7f, 34f, 35f, Rock);
    }

    static float Path(float z) => 2.2f * Mathf.Sin(z * 0.13f);
    public override float Ground(float x, float z) => Mathf.Lerp(-2.4f, 0.4f, Mathf.SmoothStep(0f, 1f, (x - Path(z) + 13f) / 8f)) + Hill(x, z, 14f, 6f, 10f, 5f) + Hill(x, z, 15f, 28f, 11f, 7f) + 1.3f * Mathf.SmoothStep(0f, 1f, (z - 50f) / 6f);
    public override float Along => out0 ? 0f : Mathf.Clamp01((coal.z - Fire.z) / (Beacon - Fire.z));
    public float Heat(int who, int which) => heat[who, which];

    void Lets()
    {
        if (with < 0) return;
        if (hand == 0) two[with].leftTook = false;
        else two[with].rightTook = false;
        with = -1;
        gave = clock;
        lies = 0f;
    }

    bool Takes(int who, int which)
    {
        Body b = two[who];
        if (heat[who, which] > 0.5f || !b.Able) return false;
        Vector3 from = out0 ? Fire + new Vector3(0f, 0.6f, 0f) : coal;
        Vector3 d = from - (b.at + new Vector3(0f, 1.1f, 0f));
        if (d.magnitude > (out0 ? 1.9f : 1.75f)) return false;
        Lets();
        with = who;
        hand = which;
        if (which == 0) b.leftTook = true;
        else b.rightTook = true;
        if (out0)
        {
            out0 = false;
            aglow = 1f;
        }
        Heard(Click);
        return true;
    }

    protected override void Rules(float dt)
    {
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            b.leftSore = heat[who, 0] > 0.3f;
            b.rightSore = heat[who, 1] > 0.3f;
            for (int k = 0; k < 2; k++)
            {
                bool now = k == 0 ? b.leftNow : b.rightNow;
                bool mine = with == who && hand == k;
                heat[who, k] = Mathf.Clamp01(heat[who, k] + (mine ? Burns : -Cools) * dt);
                if (now) pressed[who * 2 + k] = clock;
                if (mine && now)
                {
                    Lets();
                    float up = Mathf.Clamp(b.pitch, -0.3f, 0.9f);
                    goes = b.Ahead * (Tossed * Mathf.Cos(up)) + new Vector3(b.goes.x, Arc + 3f * Mathf.Sin(up), b.goes.z);
                    pressed[who * 2 + k] = -9f;
                    tosses++;
                    Heard(Whoosh);
                }
                else if (!mine && clock - pressed[who * 2 + k] < 0.35f && (with != 1 - who || clock - gave > 0.3f) && (with >= 0 || clock - gave > 0.15f || out0) && Takes(who, k)) pressed[who * 2 + k] = -9f;
            }
        }
        if (out0)
        {
            coal = Fire + new Vector3(0f, 0.5f, 0f);
            return;
        }
        if (with >= 0)
        {
            Body b = two[with];
            coal = b.Hand(hand == 1, false) + new Vector3(0f, 0.08f, 0f);
            if (heat[with, hand] >= 1f)
            {
                Says(with, "Ow! Hot! Hot!", 0.6f);
                Heard(Yelp);
                Lets();
                b.goes.y = 3f;
                b.stands = false;
                goes = b.Ahead * 1.2f + new Vector3(0f, 2.4f, 0f);
                slips++;
            }
        }
        else
        {
            goes.y -= Body.Pull * dt;
            Vector3 at = coal + goes * dt;
            float floor = Under(0, new Vector3(at.x, at.y + 0.2f, at.z)) + 0.1f;
            if (at.y <= floor)
            {
                at.y = floor;
                if (goes.y < -1.5f) Heard(Thud);
                goes = new Vector3(goes.x * 0.4f, goes.y < -1.5f ? -goes.y * 0.25f : 0f, goes.z * 0.4f);
                aglow -= dt / Dies;
            }
            coal = at;
            if (floor < 0f || aglow <= 0f)
            {
                out0 = true;
                slips++;
                Heard(Hiss);
                Says(tosses % 2, "It is out!", 1f);
            }
        }
        if ((new Vector3(coal.x, 0f, coal.z) - new Vector3(Path(Beacon), 0f, Beacon)).magnitude < 1.5f) Ends();
    }

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who], other = two[1 - who];
        bool pulse = Mathf.Repeat(clock + who * 0.1f, 0.4f) < 0.2f;
        int cool = heat[who, 0] < heat[who, 1] ? 0 : 1;
        if (out0)
        {
            if (who == 0 ? f.Own(slips) < 0.5f : true)
            {
                Friend.Walks(ref w, b, Fire + new Vector3(1.1f, 0f, 0.4f), 0.2f);
                Friend.Looks(ref w, b, Fire);
                if ((b.at - Fire).magnitude < 1.8f && (other.at - b.at).magnitude < 5f && heat[who, cool] < 0.3f)
                {
                    w.left = pulse && cool == 0;
                    w.right = pulse && cool == 1;
                }
            }
            else Friend.Walks(ref w, b, Fire + new Vector3(-1f, 0f, 2f), 0.5f);
            return;
        }
        if (with == who)
        {
            float mine = heat[who, hand], swap = heat[who, 1 - hand], theirs = Mathf.Min(heat[1 - who, 0], heat[1 - who, 1]), far = (other.at - b.at).magnitude, late = 0.8f - f.slow * Burns + (f.Wrong(tosses) ? 0.25f : 0f);
            float z = b.at.z + 2f;
            Vector3 to = new Vector3(Path(z) + (b.at.x > other.at.x ? 0.7f : -0.7f), 0f, z);
            if (b.at.z > Beacon - 3f) to = new Vector3(Path(Beacon), 0f, Beacon);
            Friend.Walks(ref w, b, Around(to, b.at), 0.2f, far > 4f ? 0.5f : 1f);
            if (mine > 0.45f && theirs < 0.4f && far < 1.7f)
            {
                Says(who, "Take it!", 1.2f);
                return;
            }
            if (mine < late) return;
            if (swap < 0.5f)
            {
                w.left = hand == 1 && pulse;
                w.right = hand == 0 && pulse;
                return;
            }
            Friend.Looks(ref w, b, other.Eyes);
            Says(who, "Catch!", 1.2f);
            if (Mathf.Abs(w.turn) < 0.04f)
            {
                w.left = hand == 0 && pulse;
                w.right = hand == 1 && pulse;
            }
            return;
        }
        if (with < 0)
        {
            Friend.Goes(ref w, b, coal + goes * 0.3f, 0.6f);
            Friend.Looks(ref w, b, coal);
            if ((coal - b.at).magnitude < 1.9f && heat[who, cool] < 0.5f)
            {
                w.left = pulse && cool == 0;
                w.right = pulse && cool == 1;
            }
            return;
        }
        float side = other.at.x > b.at.x ? -1.15f : 1.15f, ahead = other.at.z + 0.55f;
        Friend.Goes(ref w, b, Around(new Vector3(other.at.x + side, 0f, ahead), b.at), 0.15f);
        Friend.Looks(ref w, b, coal);
        if (f.Hears(heat[1 - who, hand] > 0.5f ? 1 : 0, Tick) == 1 && heat[who, cool] < 0.45f && !f.Wrong(tosses + 60))
        {
            w.left = pulse && cool == 0;
            w.right = pulse && cool == 1;
        }
    }

    Vector3 Around(Vector3 to, Vector3 from)
    {
        for (int i = 0; i < solids.Count; i++)
        {
            Vector3 m = (solids[i].least + solids[i].most) * 0.5f;
            if (m.z < from.z - 1f || m.z > from.z + 3.2f || Mathf.Abs(from.x - m.x) > 1.5f) continue;
            to.x = from.x + (from.x > m.x ? 2f : -2f);
            to.z = from.z + 1.2f;
        }
        return to;
    }

    protected override void Things(Shown s, int viewer)
    {
        for (int i = 0; i < 9; i++) s.Balled(Fire + new Vector3(Mathf.Sin(i * 0.7f) * 0.85f, 0.45f, Mathf.Cos(i * 0.7f) * 0.85f), 0.42f, Rock);
        for (int i = 0; i < 5; i++) s.Bar(Fire + new Vector3(Mathf.Sin(i * 1.26f) * 0.6f, 0.4f, Mathf.Cos(i * 1.26f) * 0.6f), Fire + new Vector3(0f, 0.95f, 0f), 0.14f, Dark);
        Vector3 top = new Vector3(Path(Beacon), Ground(Path(Beacon), Beacon), Beacon);
        for (int i = 0; i < 9; i++) s.Bar(top + new Vector3(Mathf.Sin(i * 0.7f) * 1f, 0f, Mathf.Cos(i * 0.7f) * 1f), top + new Vector3(Mathf.Sin(i * 0.7f + 0.5f) * 0.15f, 3f, Mathf.Cos(i * 0.7f + 0.5f) * 0.15f), 0.17f, i % 2 == 0 ? Wood : Pale);
        s.Turned(Shown.Cone, top + new Vector3(0f, 0.6f, 0f), new Vector3(1.6f, 1.6f, 1.6f), 0f, 0f, 0f, Straw);
        Smoke(s, Fire + new Vector3(0f, 1.4f, 0f), 0.6f);
        if (done) Smoke(s, top + new Vector3(0f, 3.4f, 0f), Mathf.Min(2.2f, 0.4f + (clock - doneAt) * 0.7f));
        s.glow = 1f;
        Flames(s, Fire + new Vector3(0f, 0.5f, 0f), 0.8f);
        if (done) Flames(s, top + new Vector3(0f, 1f, 0f), Mathf.Min(3f, 0.6f + (clock - doneAt) * 1.5f));
        if (!out0)
        {
            Vector3 coal = with >= 0 && with == viewer ? People.Seen(two[with], hand == 1, false) + new Vector3(0f, 0.1f, 0f) : this.coal;
            s.Balled(coal, with == viewer && with >= 0 ? 0.13f : 0.2f, Ember * (0.35f + 0.65f * aglow));
            if (aglow > 0.3f) s.Balled(coal + new Vector3(0f, 0.1f + 0.03f * Mathf.Sin(clock * 20f), 0f), 0.06f, new Color(1f, 0.8f, 0.3f));
        }
        for (int who = 0; who < 2; who++)
            for (int k = 0; k < 2; k++)
            {
                if (heat[who, k] < 0.3f) continue;
                s.glow = heat[who, k];
                s.Balled(who == viewer ? People.Seen(two[who], k == 1, false) : two[who].Hand(k == 1, false), who == viewer ? 0.13f : 0.155f, new Color(0.95f, 0.55f - 0.4f * heat[who, k], 0.35f - 0.25f * heat[who, k]));
            }
        s.glow = 0f;
        for (int i = 0; i < 8; i++) Palm(s, new Vector3(Path(i * 8f) + 5.5f + (i % 2) * 1.5f, 0.5f, i * 8f), i * 1.3f, 0f, true);
    }

    void Smoke(Shown s, Vector3 at, float wide)
    {
        for (int i = 0; i < 30; i++)
        {
            float t = Mathf.Repeat(clock * 0.09f + i / 30f, 1f);
            s.Balled(at + new Vector3(Mathf.Sin(i * 2.3f) * 0.3f + t * t * 5f, t * 13f * (0.5f + wide * 0.5f), t * 2f), wide * (0.45f + 2f * t) * Mathf.Min(1f, 6f * (1f - t)), new Color(0.72f, 0.73f, 0.75f));
        }
    }

    void Flames(Shown s, Vector3 at, float high)
    {
        for (int i = 0; i < 6; i++)
        {
            float t = Mathf.Repeat(clock * 1.7f + i * 0.17f, 1f), a = i * 2.1f;
            s.Turned(Shown.Cone, at + new Vector3(Mathf.Sin(a) * 0.3f * high * (1f - t), t * high, Mathf.Cos(a) * 0.3f * high * (1f - t)), new Vector3(0.55f, 0.8f, 0.55f) * (high * (1f - t * 0.75f) * 0.7f), a, 0f, 0f, i % 2 == 0 ? Ember : new Color(1f, 0.75f, 0.2f));
        }
    }
}
