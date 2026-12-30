using System.Collections.Generic;
using UnityEngine;

// What all the challenges share: two bodies on a ground with solids and a sea at nought, a clock, what was heard, and the friend. A challenge adds its own rule, its own friend's mind and its own things to draw.
public abstract class Challenge
{
    public const float Tick = 1f / 60f;
    public const int Splash = 1, Thud = 2, Ring = 3, Crack = 4, Bark = 5, Yelp = 6, Whoosh = 7, Creak = 8, Click = 9, Hiss = 10;

    public static readonly Color Sand = new Color(0.86f, 0.77f, 0.56f), Rock = new Color(0.45f, 0.43f, 0.41f), Wood = new Color(0.52f, 0.36f, 0.22f), Pale = new Color(0.74f, 0.6f, 0.42f), Leaf = new Color(0.24f, 0.48f, 0.2f), Straw = new Color(0.88f, 0.76f, 0.42f), Hemp = new Color(0.8f, 0.7f, 0.5f), Foam = new Color(0.95f, 0.98f, 1f), Ember = new Color(1f, 0.42f, 0.1f), Dark = new Color(0.12f, 0.1f, 0.1f), Red = new Color(0.86f, 0.3f, 0.2f), Teal = new Color(0.12f, 0.52f, 0.56f), Skin = new Color(0.72f, 0.5f, 0.36f);

    public readonly Body[] two = { new Body(), new Body() };
    public readonly List<Solid> solids = new List<Solid>();
    public readonly List<int> sounds = new List<int>();
    public readonly string[] said = { "", "" };
    public readonly int[] saidTimes = { 0, 0 };
    readonly List<Puff> puffs = new List<Puff>();
    readonly float[] saidAt = { -9f, -9f };
    readonly Friend[] friends = new Friend[2];
    public float clock, doneAt;
    public int slips;
    public bool done;

    public abstract float Ground(float x, float z);
    public abstract float Along { get; }
    protected abstract void Rules(float dt);
    protected abstract void Thinks(int who, Friend f, ref Wish w);
    protected abstract void Things(Shown s, int viewer);
    protected virtual float Floor(int who, Vector3 at) => float.NegativeInfinity;
    protected virtual bool Holds(int who) => false;
    protected virtual void Feels(int who, Wish w) { }
    public virtual Vector4 Darkness => new Vector4(0f, 0f, 0f, 0f);
    public virtual Vector4 Spot => new Vector4(0f, 0f, 0f, 0f);
    public virtual float Drift => 0f;
    public virtual float Restful(int who) => -0.1f;
    public virtual float Swell(float x, float z) => 0f;

    public void Friends(int seed)
    {
        friends[0] = new Friend(seed * 2 + 1);
        friends[1] = new Friend(seed * 2 + 2);
    }

    protected void Starts(int who, float x, float z, float yaw)
    {
        two[who].at = new Vector3(x, 0f, z);
        two[who].at.y = Under(who, new Vector3(x, 50f, z));
        two[who].yaw = yaw;
    }

    protected void Block(float x0, float x1, float y0, float y1, float z0, float z1, Color c, bool drawn = true) =>
        solids.Add(new Solid { least = new Vector3(x0, y0, z0), most = new Vector3(x1, y1, z1), colour = c, drawn = drawn });

    protected void Heard(int sound) => sounds.Add(sound);

    protected void Says(int who, string words, float again = 2.5f)
    {
        if (said[who] == words ? clock - saidAt[who] < again : clock - saidAt[who] < 0.45f) return;
        said[who] = words;
        saidAt[who] = clock;
        saidTimes[who]++;
    }

    protected void Ends()
    {
        if (done) return;
        done = true;
        doneAt = clock;
        Heard(Ring);
    }

    public Wish Wants(int who)
    {
        Wish w = new Wish();
        if (done)
        {
            Friend.Looks(ref w, two[who], two[1 - who].Eyes);
            w.left = w.right = clock - doneAt < 2.4f;
            w.jump = w.left && Mathf.Repeat(clock + who * 0.4f, 0.9f) < 0.1f;
            return w;
        }
        Thinks(who, friends[who], ref w);
        return w;
    }

    public void Steps(Wish a, Wish b)
    {
        clock += Tick;
        Moves(0, a);
        Moves(1, b);
        Rules(Tick);
    }

    protected float Under(int who, Vector3 at)
    {
        float y = Mathf.Max(Ground(at.x, at.z), Floor(who, at));
        for (int i = 0; i < solids.Count; i++)
        {
            Solid s = solids[i];
            if (at.x < s.least.x || at.x > s.most.x || at.z < s.least.z || at.z > s.most.z) continue;
            if (s.most.y <= at.y + Body.StepUp && s.most.y > y) y = s.most.y;
        }
        return y;
    }

    protected Vector3 Pushed(Vector3 at)
    {
        for (int i = 0; i < solids.Count; i++)
        {
            Solid s = solids[i];
            if (s.most.y <= at.y + Body.StepUp || s.least.y >= at.y + 1.7f) continue;
            float x = Mathf.Clamp(at.x, s.least.x, s.most.x), z = Mathf.Clamp(at.z, s.least.z, s.most.z), dx = at.x - x, dz = at.z - z, d = Mathf.Sqrt(dx * dx + dz * dz);
            if (d >= Body.Wide) continue;
            if (d > 0.0001f)
            {
                at.x = x + dx / d * Body.Wide;
                at.z = z + dz / d * Body.Wide;
                continue;
            }
            float left = at.x - s.least.x, right = s.most.x - at.x, back = at.z - s.least.z, front = s.most.z - at.z, least = Mathf.Min(Mathf.Min(left, right), Mathf.Min(back, front));
            if (least == left) at.x = s.least.x - Body.Wide;
            else if (least == right) at.x = s.most.x + Body.Wide;
            else if (least == back) at.z = s.least.z - Body.Wide;
            else at.z = s.most.z + Body.Wide;
        }
        return at;
    }

    void Splashes(Vector3 at)
    {
        Heard(Splash);
        Puffs(new Vector3(at.x, 0f, at.z), 1.5f, Foam);
    }

    protected void Puffs(Vector3 at, float wide, Color colour)
    {
        puffs.Add(new Puff { at = at, since = clock, wide = wide, colour = colour });
        if (puffs.Count > 8) puffs.RemoveAt(0);
    }

    void Puffed(Shown s, Puff p)
    {
        float t = (clock - p.since) / 0.9f;
        if (t > 1f) return;
        for (int k = 0; k < 9; k++)
        {
            float a = k * 0.698f + p.since, out0 = p.wide * (0.3f + 0.9f * t) * (0.7f + 0.3f * (k % 3)), high = (3.2f + 0.9f * (k % 3)) * t - 5f * t * t;
            s.Balled(p.at + new Vector3(Mathf.Sin(a) * out0, high * p.wide * 0.6f, Mathf.Cos(a) * out0), 0.34f * p.wide * (1f - 0.75f * t), p.colour);
        }
    }

    static void Built(Shown s, Solid b, int which)
    {
        Vector3 size = b.most - b.least, middle = (b.least + b.most) * 0.5f;
        bool rock = b.colour.r == Rock.r && b.colour.b == Rock.b, timber = b.colour.r == Wood.r && b.colour.b == Wood.b && size.y > 1f;
        if (rock) Crag(s, b, size, middle, which);
        else if (timber) Timber(s, b, size, middle);
        else s.Boxed(middle, size, 0f, b.colour);
    }

    static void Crag(Shown s, Solid b, Vector3 size, Vector3 middle, int which)
    {
        s.Boxed(middle, new Vector3(size.x - 0.06f, size.y, size.z - 0.06f), 0f, Rock);
        for (int face = 0; face < 4; face++)
        {
            bool alongX = face < 2;
            float run = alongX ? size.x : size.z, side = face % 2 == 0 ? 1f : -1f;
            int many = Mathf.Max(1, Mathf.RoundToInt(run / 1.15f)), rows = Mathf.Max(1, Mathf.RoundToInt(size.y / 1.5f));
            for (int row = 0; row < rows; row++)
                for (int i = 0; i < many; i++)
                {
                    float r = Friend.Share(i + face * 13 + row * 41, which + 3), q = Friend.Share(i + face * 7 + row * 19, which + 23), at = -run / 2f + (i + 0.5f) * run / many, y = b.least.y + (row + 0.5f) * size.y / rows - 0.12f - 0.1f * r, tint = 0.82f + 0.32f * q;
                    Vector3 p = alongX ? new Vector3(middle.x + at, y, middle.z + side * (size.z / 2f - 0.2f)) : new Vector3(middle.x + side * (size.x / 2f - 0.2f), y, middle.z + at);
                    s.Turned(Shown.Box, p, new Vector3(alongX ? run / many * 1.12f : 0.55f, size.y / rows * (0.96f + 0.08f * r), alongX ? 0.55f : run / many * 1.12f), (r - 0.5f) * 0.32f, (q - 0.5f) * 0.12f, (r - 0.5f) * 0.14f, Rock * tint);
                }
        }
    }

    static void Timber(Shown s, Solid b, Vector3 size, Vector3 middle)
    {
        int rows = Mathf.Max(2, Mathf.RoundToInt(size.y / 0.34f)), boards = Mathf.Max(2, Mathf.RoundToInt(Mathf.Min(size.x, size.z) / 0.42f));
        for (int i = 0; i < rows; i++)
        {
            float t = Friend.Share(i, 9), inset = 0.05f * (i % 2);
            s.Boxed(new Vector3(middle.x, b.least.y + (i + 0.5f) * size.y / rows - 0.04f, middle.z), new Vector3(size.x - inset, size.y / rows * 0.96f, size.z - inset), 0f, Wood * (0.8f + 0.3f * t));
        }
        bool longX = size.x > size.z;
        for (int i = 0; i < boards; i++)
        {
            float t = Friend.Share(i, 17), at = (i + 0.5f) / boards - 0.5f;
            Vector3 p = new Vector3(middle.x + (longX ? 0f : at * size.x), b.most.y - 0.03f, middle.z + (longX ? at * size.z : 0f));
            s.Boxed(p, new Vector3(longX ? size.x : size.x / boards * 0.95f, 0.06f, longX ? size.z / boards * 0.95f : size.z), 0f, Pale * (0.72f + 0.25f * t));
        }
    }

    void Moves(int who, Wish w)
    {
        Body b = two[who];
        bool lay = b.lies > 0f;
        b.lies = Mathf.Max(0f, b.lies - Tick);
        if (lay) w = new Wish { turn = w.turn, look = w.look };
        b.Feels(w);
        Feels(who, w);
        if (Holds(who)) return;
        Vector3 to = b.Ahead * Mathf.Clamp(w.ahead, -1f, 1f) + b.Aside * Mathf.Clamp(w.aside, -1f, 1f);
        if (to.magnitude > 1f) to = to.normalized;
        to *= (b.swims ? Body.Swims : Body.Walks) * b.pace;
        float grip = b.stands ? 14f : b.swims ? 5f : 3.5f;
        if (!b.stands && !b.swims && to.magnitude < 0.1f) grip = 0.4f;
        b.goes.x += (to.x - b.goes.x) * Mathf.Min(1f, grip * Tick);
        b.goes.z += (to.z - b.goes.z) * Mathf.Min(1f, grip * Tick);
        if (w.jump && b.stands)
        {
            b.goes.y = Body.Leap;
            b.stands = false;
        }
        bool afloat = b.swims;
        b.goes.y -= Body.Pull * Tick;
        Vector3 at = Pushed(b.at + b.goes * Tick);
        float floor = Under(who, new Vector3(at.x, Mathf.Max(at.y, b.at.y), at.z));
        b.swims = false;
        b.landedAt = 0f;
        if (at.y <= floor || (b.stands && b.goes.y <= 0f && at.y - floor < Body.StepUp))
        {
            if (!b.stands) b.landedAt = b.goes.y;
            if (b.goes.y < -3f && floor < -0.3f) Splashes(at);
            else if (b.goes.y < -5.5f) Puffs(at, 0.8f, Sand);
            at.y = floor;
            b.goes.y = 0f;
            b.stands = true;
        }
        else b.stands = false;
        if (at.y < Body.Afloat && floor < Body.Afloat)
        {
            if (!afloat && b.goes.y < -2f) Splashes(at);
            at.y = Mathf.Max(floor, Mathf.Min(Body.Afloat, at.y + 2.5f * Tick));
            if (at.y < Body.Afloat - 0.6f) at.y = Body.Afloat - 0.6f;
            b.goes.y = 0f;
            b.swims = true;
            b.stands = false;
        }
        b.at = at;
        b.stride += new Vector3(b.goes.x, 0f, b.goes.z).magnitude * Tick;
    }

    public void Shows(Shown s, int viewer)
    {
        s.Clears();
        for (int i = 0; i < solids.Count; i++)
            if (solids[i].drawn) Built(s, solids[i], i);
        Things(s, viewer);
        for (int i = 0; i < puffs.Count; i++) Puffed(s, puffs[i]);
        for (int who = 0; who < 2; who++) People.Draws(s, two[who], who, who == viewer, clock - saidAt[who] < 0.7f && saidTimes[who] > 0, clock);
    }

    protected static float Hill(float x, float z, float cx, float cz, float wide, float high)
    {
        float d = Mathf.Sqrt((x - cx) * (x - cx) + (z - cz) * (z - cz)) / wide;
        return d >= 1f ? 0f : high * (1f - d * d) * (1f - d * d);
    }

    protected static float Shore(float inland, float deep, float high) => Mathf.Lerp(deep, high, Mathf.SmoothStep(0f, 1f, inland));

    protected static void Palm(Shown s, Vector3 foot, float lean, float shake, bool nuts)
    {
        Vector3 top = foot + new Vector3(Mathf.Sin(lean) * 0.9f + shake, 5.2f, Mathf.Cos(lean) * 0.9f), middle = foot + new Vector3(Mathf.Sin(lean) * 0.25f + shake * 0.3f, 2.6f, Mathf.Cos(lean) * 0.25f);
        s.Bar(foot - new Vector3(0f, 0.4f, 0f), middle, 0.36f, Wood);
        s.Bar(middle, top, 0.28f, Wood);
        for (int i = 0; i < 7; i++)
        {
            float a = lean + i * 0.8976f;
            Vector3 way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)), half = top + way * 1.2f + new Vector3(0f, 0.35f, 0f), tip = top + way * 2.5f + new Vector3(0f, -0.7f, 0f);
            Leafed(s, top, half, 0.55f);
            Leafed(s, half, tip, 0.42f);
        }
        if (!nuts) return;
        for (int i = 0; i < 3; i++) s.Balled(top + new Vector3(Mathf.Sin(i * 2.1f) * 0.25f, -0.2f, Mathf.Cos(i * 2.1f) * 0.25f), 0.26f, Pale);
    }

    static void Leafed(Shown s, Vector3 from, Vector3 to, float wide)
    {
        Vector3 y = to - from, x = Vector3.Cross(y, new Vector3(0f, 1f, 0f)).normalized, z = Vector3.Cross(x, y).normalized;
        s.Puts(Shown.Box, (from + to) * 0.5f, x * wide, y, z * 0.05f, Leaf);
    }
}
