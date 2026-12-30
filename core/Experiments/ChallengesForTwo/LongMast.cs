using UnityEngine;

// The long mast: five metres of timber, an end each, through a palm grove to the boat that waits for it. Knock a palm and a coconut comes down on somebody.
public sealed class LongMast : Challenge
{
    const float Long = 5f, Carried = 1.02f, Trunk = 0.24f, Swings = 2.9f, Wave = 17f, Begins = 3f, Goal = 31f, Knock = 0.5f;
    const int Palms = 12;

    readonly Vector3[] ends = { new Vector3(-0.5f, 0.12f, -1.5f), new Vector3(0.4f, 0.12f, 3.4f) };
    readonly int[] holder = { -1, -1 };
    readonly Vector3[] palms = new Vector3[Palms];
    readonly float[] shaken = new float[Palms];
    Vector3 nut, nutGoes;
    bool nutFlies;
    float backs, stuck, best;
    int knocks;

    public LongMast()
    {
        for (int i = 0; i < Palms; i++)
        {
            float z = Begins + 2.1f + (i / 2) * Wave * 0.25f * 1.02f, side = i % 2 == 0 ? 1f : -1f;
            float bend = Way(z) / Swings, gap = side * bend < -0.3f ? 1.55f : 1.25f;
            palms[i] = new Vector3(Way(z) + side * gap, 0f, z + (i % 2) * 0.5f);
            palms[i].y = Ground(palms[i].x, palms[i].z);
            shaken[i] = -9f;
        }
        Starts(0, -1.6f, -1.6f, 1.2f);
        Starts(1, 1.8f, 3.2f, -1.4f);
    }

    static float Way(float z)
    {
        float t = Mathf.Clamp01((z - Begins) / 3f) * Mathf.Clamp01((Goal - 4f - z) / 3f);
        return Swings * t * Mathf.Sin((z - Begins) * 2f * Mathf.PI / Wave);
    }

    public override float Ground(float x, float z) => Mathf.Lerp(-2.2f, 0.25f, Mathf.SmoothStep(0f, 1f, (z + 16f) / 9f)) - 2.6f * Mathf.SmoothStep(0f, 1f, (z - 34f) / 8f) + Hill(x, z, 17f, 14f, 13f, 5f) + Hill(x, z, -17f, 15f, 13f, 4f);

    public override float Along => Mathf.Clamp01((ends[0].z + ends[1].z) / 2f / (Goal - 2f));

    static Vector3 Grip(Body b) => b.at + b.Ahead * 0.35f + new Vector3(0f, Carried, 0f);

    protected override void Rules(float dt)
    {
        for (int who = 0; who < 2; who++)
        {
            Body b = two[who];
            b.pace = 1f;
            if (!b.leftNow && !b.rightNow) continue;
            int mine = holder[0] == who ? 0 : holder[1] == who ? 1 : -1;
            if (mine >= 0)
            {
                Drops(mine);
                continue;
            }
            for (int e = 0; e < 2; e++)
                if (holder[e] < 0 && b.Reaches(ends[e], 1.9f))
                {
                    holder[e] = who;
                    b.leftTook = b.rightTook = true;
                    Heard(Click);
                    break;
                }
        }
        bool both = holder[0] >= 0 && holder[1] >= 0;
        for (int e = 0; e < 2; e++)
        {
            if (holder[e] < 0) continue;
            Body b = two[holder[e]];
            b.pace = both ? 0.72f : 0.22f;
            if (!b.Able)
            {
                Drops(e);
                continue;
            }
            Vector3 g = Grip(b);
            ends[e] = new Vector3(g.x, Mathf.MoveTowards(ends[e].y, g.y, 3f * dt), g.z);
        }
        Vector3 d = ends[1] - ends[0];
        float flat = Mathf.Sqrt(d.x * d.x + d.z * d.z), most = Mathf.Sqrt(Mathf.Max(1f, Long * Long - d.y * d.y));
        Vector3 along = flat > 0.01f ? new Vector3(d.x / flat, 0f, d.z / flat) : new Vector3(0f, 0f, 1f);
        float off = flat - most;
        for (int e = 0; e < 2; e++)
        {
            float share = both ? 0.5f : holder[e] >= 0 ? 0f : holder[1 - e] >= 0 ? 1f : 0.5f;
            Shifts(e, along * ((e == 0 ? 1f : -1f) * off * share));
            if (holder[e] < 0) ends[e].y = Mathf.MoveTowards(ends[e].y, Ground(ends[e].x, ends[e].z) + 0.12f, 3f * dt);
        }
        for (int i = 0; i < Palms; i++) Touches(i, along, most, both);
        Nut(dt);
        if (!both) return;
        Vector3 middle = (ends[0] + ends[1]) * 0.5f;
        if (Mathf.Abs(middle.x) < 1.1f && Mathf.Abs(middle.z - Goal) < 1.1f && Mathf.Abs(along.z) > 0.9f)
        {
            ends[0] = new Vector3(0f, 1.15f, Goal - Long / 2f);
            ends[1] = new Vector3(0f, 1.15f, Goal + Long / 2f);
            holder[0] = holder[1] = -1;
            for (int i = 0; i < 2; i++) two[i].leftTook = two[i].rightTook = false;
            Heard(Thud);
            Ends();
        }
    }

    void Shifts(int e, Vector3 by)
    {
        ends[e] += by;
        if (holder[e] >= 0) two[holder[e]].at = Pushed(two[holder[e]].at + by);
    }

    void Drops(int e)
    {
        if (holder[e] < 0) return;
        two[holder[e]].leftTook = two[holder[e]].rightTook = false;
        holder[e] = -1;
        Heard(Thud);
    }

    void Touches(int i, Vector3 along, float most, bool both)
    {
        Vector3 p = palms[i] - ends[0];
        float t = Mathf.Clamp(p.x * along.x + p.z * along.z, 0f, most), dx = ends[0].x + along.x * t - palms[i].x, dz = ends[0].z + along.z * t - palms[i].z, apart = Mathf.Sqrt(dx * dx + dz * dz);
        if (apart < Trunk + 0.1f && apart > 0.001f)
        {
            Vector3 way = new Vector3(dx / apart, 0f, dz / apart);
            float share = t / most, hard = 0f;
            for (int e = 0; e < 2; e++)
                if (holder[e] >= 0)
                {
                    float into = -Vector3.Dot(two[holder[e]].goes, way);
                    hard = Mathf.Max(hard, into * (e == 0 ? 1f - share : share));
                }
            Vector3 push = way * (Trunk + 0.1f - apart);
            Shifts(0, push * Mathf.Min(1.5f, 2f * (1f - share)));
            Shifts(1, push * Mathf.Min(1.5f, 2f * share));
            if (both && hard > Knock && !nutFlies && clock - shaken[i] > 3f)
            {
                shaken[i] = clock;
                nut = palms[i] + new Vector3(0f, 5f, 0f);
                Vector3 d0 = two[0].at - palms[i], d1 = two[1].at - palms[i];
                Vector3 near = d0.magnitude < d1.magnitude ? d0 : d1;
                nutGoes = new Vector3(near.x, 0f, near.z) * (near.magnitude < 3f ? 1f : 0.4f);
                nutFlies = true;
                knocks++;
                Heard(Creak);
            }
        }
        for (int who = 0; who < 2; who++)
        {
            Vector3 b = two[who].at - palms[i];
            float m = Mathf.Sqrt(b.x * b.x + b.z * b.z);
            if (m < Trunk + Body.Wide && m > 0.001f) two[who].at += new Vector3(b.x / m, 0f, b.z / m) * (Trunk + Body.Wide - m);
        }
    }

    void Nut(float dt)
    {
        if (!nutFlies) return;
        nutGoes.y -= Body.Pull * dt;
        nut += nutGoes * dt;
        for (int who = 0; who < 2; who++)
        {
            Vector3 d = nut - (two[who].at + new Vector3(0f, 1.6f, 0f));
            if (d.magnitude > 0.55f || !two[who].Able) continue;
            for (int e = 0; e < 2; e++)
                if (holder[e] == who) Drops(e);
            two[who].Falls(1.3f);
            slips++;
            Heard(Thud);
            nutGoes = new Vector3(d.x * 3f, 3f, d.z * 3f + 1f);
        }
        if (nut.y < Ground(nut.x, nut.z) + 0.13f) nutFlies = false;
    }

    protected override void Thinks(int who, Friend f, ref Wish w)
    {
        Body b = two[who], other = two[1 - who];
        int mine = holder[0] == who ? 0 : holder[1] == who ? 1 : -1;
        if (mine < 0)
        {
            int want = holder[0] == 1 - who ? 1 : holder[1] == 1 - who ? 0 : (b.at - ends[0]).magnitude < (b.at - ends[1]).magnitude ? 0 : 1;
            if (holder[0] < 0 && holder[1] < 0 && who == 1 && (other.at - ends[want]).magnitude < (b.at - ends[want]).magnitude) want = 1 - want;
            Friend.Walks(ref w, b, ends[want], 1.0f);
            Friend.Looks(ref w, b, ends[want]);
            if (b.Reaches(ends[want], 1.7f)) w.left = w.right = Mathf.Repeat(clock, 0.4f) < 0.2f;
            return;
        }
        w.left = w.right = false;
        if (holder[1 - mine] < 0)
        {
            Friend.Looks(ref w, b, other.Eyes);
            Says(who, "Take the other end!", 5f);
            return;
        }
        int front = ends[0].z > ends[1].z ? 0 : 1;
        float now = Along;
        if (now > best + 0.004f)
        {
            best = now;
            stuck = clock;
        }
        if (clock - stuck > 3.5f && clock > backs)
        {
            backs = clock + 1.4f;
            stuck = clock + 1.4f;
            best = now - 0.05f;
            Says(who, "Back! Back!", 3f);
        }
        bool back = clock < backs;
        float side = f.Wrong((int)(clock / 4f)) ? 1.3f : 1f, sways = (0.1f + f.slow * 0.7f) * Mathf.Sin(clock * 0.8f + f.Own(2) * 6f);
        Vector3 end = ends[mine];
        if (end.z > Goal - 6.5f && !back)
        {
            Friend.Walks(ref w, b, new Vector3(0f, 0f, mine == front ? Goal + 2.9f : Goal - 2.9f), 0.12f, 0.6f);
            return;
        }
        float step = back ? -1.2f : 0.9f, z = end.z + step, bend = Way(end.z);
        Vector3 to = new Vector3(Way(z) * side + sways + 0.18f * Mathf.Sign(bend) * Mathf.Min(1f, Mathf.Abs(bend)), 0f, z);
        Vector3 way = to - end;
        float pace = mine == front ? 0.75f : 0.8f;
        way.y = 0f;
        way = way.normalized * pace;
        w.ahead = Vector3.Dot(way, b.Ahead);
        w.aside = Vector3.Dot(way, b.Aside);
        w.turn = Friend.Turn(b.yaw, Mathf.Atan2(way.x, way.z) + (back ? Mathf.PI : 0f)) * 0.5f;
        if (nutFlies) Says(who, "Look out!", 3f);
        else if (mine == front && Mathf.Abs(Way(z + 1f) - Way(z)) > 0.75f) Says(who, Way(z + 1f) > Way(z) ? "Swing right!" : "Swing left!", 3f);
    }

    protected override void Things(Shown s, int viewer)
    {
        for (int i = 0; i < Palms; i++)
        {
            float t = clock - shaken[i];
            Palm(s, palms[i], i * 2.4f, t < 1.2f ? 0.35f * Mathf.Sin(t * 22f) * (1.2f - t) : 0f, true);
        }
        s.Bar(ends[0], ends[1], 0.2f, Pale);
        for (int i = 0; i < 2; i++) s.Bar(ends[i] + (ends[1 - i] - ends[i]) * 0.02f, ends[i] + (ends[1 - i] - ends[i]) * 0.06f, 0.26f, i == 0 ? Red : Teal);
        if (nutFlies) s.Balled(nut, 0.3f, Wood);
        for (int e = -1; e <= 1; e += 2)
        {
            float z = Goal + e * 1.7f;
            for (int side = -1; side <= 1; side += 2) s.Bar(new Vector3(0.55f * side, -0.2f, z), new Vector3(-0.2f * side, 1.35f, z), 0.12f, Wood);
        }
        Boat.Draws(s, new Vector3(3.2f, 0.35f, Goal + 1f), 0.1f, 0f, 0.06f, 5.5f);
    }
}
