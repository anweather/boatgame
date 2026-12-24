// The raft of the crew on a river underground: four metres of logs that the water carries by its own drag, six places on her asked for the current each; pushed off rock where a rim meets it, held by sand, pinned where her post meets the roof until hands on it press her down; her mast is taken down by hand or broken by the roof; a rope to a horn of rock holds her; and past the lip of a fall she goes over and comes out below as half a raft. Nobody is hurt.
using UnityEngine;

public sealed class RiverRaft
{
    public const float Half = 1.2f, Long = 2f, Weighs = 900f, Turning = 1650f, MastAt = 1.4f, MastHigh = 4.2f, PostAt = -1.78f, PostHigh = 0.43f, HookHigh = 0.56f, RopeLong = 5.5f, LowersFor = 5f, Presses = 0.11f, Draws = 0.3f, Falling = 9.8f, CushionFrom = 62f, CushionTo = 150f, Cushion = 520f, Heads = 420f, FallsFor = 2.4f;

    public readonly RiverRun run;
    public readonly PassageRock rock;
    public Vector3 at;
    public Vector2 vel;
    public float yaw, spin, dip, lean, mast = 1f, sunk, clock, knocked, scrapes, fallen, falls, whiteHere, washed;
    public bool mastBroken, pinned, grounded, tied, over, half;
    public Vector3 horn;
    public Vector2 knock;
    Vector2 pushes;
    float turns, presses;

    public RiverRaft(RiverRun run, Vector3 at, float yaw)
    {
        this.run = run;
        rock = run.rock;
        this.at = at;
        this.yaw = yaw;
        vel = run.Current(at.x, at.y, at.z);
    }

    public Vector2 Ahead => new(Mathf.Sin(yaw), Mathf.Cos(yaw));

    public Vector3 Out(float x, float y, float z)
    {
        float s = Mathf.Sin(yaw), c = Mathf.Cos(yaw);
        return new Vector3(at.x + c * x + s * z, at.y + y - dip * z + lean * x, at.z - s * x + c * z);
    }

    public Vector3 In(Vector3 p)
    {
        float s = Mathf.Sin(yaw), c = Mathf.Cos(yaw), dx = p.x - at.x, dz = p.z - at.z, x = c * dx - s * dz, z = s * dx + c * dz;
        return new Vector3(x, p.y - at.y + dip * z - lean * x, z);
    }

    public Vector2 VelocityAt(Vector3 p) => new(vel.x + spin * (p.z - at.z), vel.y - spin * (p.x - at.x));

    public void Push(Vector2 force, Vector3 from)
    {
        pushes += force;
        turns += (from.z - at.z) * force.x - (from.x - at.x) * force.y;
    }

    public void Follow(Vector3 to, float toYaw, Vector2 goes, float turning, float dt)
    {
        (at, yaw, vel, spin, clock) = (to, toYaw, goes, turning, clock + dt);
        whiteHere = run.White(at.x, at.y, at.z);
        pushes = Vector2.zero;
        turns = presses = 0f;
    }

    public (Vector2 force, float turn, float press) Asked => (pushes, turns, presses);

    public void Turn(float toYaw, float strong)
    {
        float off = Mathf.Repeat(toYaw - yaw + Mathf.PI, Mathf.PI * 2f) - Mathf.PI;
        turns += Mathf.Clamp(off * 1.6f - spin * 1.4f, -1f, 1f) * strong;
    }

    public void Press(float much) => presses += much;

    public void Lower(float dt, float hands)
    {
        if (mastBroken || mast <= 0f) return;
        mast = Mathf.Max(0f, mast - hands * dt / LowersFor);
    }

    public void Step(float dt)
    {
        while (dt > 0f)
        {
            float part = Mathf.Min(dt, 1f / 60f);
            Part(part);
            dt -= part;
        }
        pushes = Vector2.zero;
        turns = presses = 0f;
    }

    void Part(float dt)
    {
        clock += dt;
        knocked = Mathf.Max(0f, knocked - dt * 2.5f);
        scrapes = Mathf.Max(0f, scrapes - dt * 3f);
        if (falls > 0f)
        {
            Over(dt);
            return;
        }
        sunk = Mathf.MoveTowards(sunk, Mathf.Min(0.2f, presses * Presses), dt * 0.25f);
        Carried(dt);
        if (tied) Held(dt);
        Roof(dt);
        at.x += vel.x * dt;
        at.z += vel.y * dt;
        yaw += spin * dt;
        Met(dt);
        Floats(dt);
        if (!half && run.At(at.x, at.y, at.z, out var here) && run.arms[here.passage].name == BlackRiver.Loud && Mathf.Abs(here.off) < here.half * 1.6f && here.along > run.LongOf(here.passage) - 2.4f)
        {
            falls = FallsFor;
            tied = false;
            fallen = 0f;
        }
    }

    void Over(float dt)
    {
        falls -= dt;
        fallen += Falling * 0.75f * dt;
        var way = new Vector2(0.24f, 0.97f);
        vel = Vector2.Lerp(vel, way * 3.4f, dt * 2f);
        at.x += vel.x * dt;
        at.z += vel.y * dt;
        dip = Mathf.MoveTowards(dip, 0.9f, dt * 0.8f);
        at.y -= fallen * dt;
        if (at.y > BlackRiver.Pool - 0.6f && falls > 0f) return;
        falls = 0f;
        half = true;
        over = true;
        mast = 0f;
        dip = 0.2f;
        at = new Vector3(163.4f, BlackRiver.Pool, -36f);
        vel = new Vector2(0.1f, 0.6f);
        spin = 0.5f;
        knocked = 1f;
    }

    void Carried(float dt)
    {
        var sum = pushes;
        float turn = turns;
        whiteHere = 0f;
        for (int k = 0; k < 6; k++)
        {
            float px = k % 2 == 0 ? -0.85f : 0.85f, pz = (k / 2 - 1) * 1.45f;
            var p = Out(px, 0f, pz);
            var water = run.Current(p.x, at.y, p.z);
            var mine = VelocityAt(p);
            var past = water - mine;
            float m = past.magnitude, strong = 30f + 170f * m;
            var force = past * strong;
            whiteHere += run.White(p.x, at.y, p.z) / 6f;
            sum += force / 6f;
            turn += ((p.z - at.z) * force.x - (p.x - at.x) * force.y) / 6f;
        }
        if (run.At(at.x, at.y, at.z, out var here) && Mathf.Abs(here.off) < here.half * 1.3f) sum += here.way * (here.slope * Weighs * 9.8f);
        if (run.arms[here.passage].name == BlackRiver.Main && here.along > CushionFrom && here.along < CushionTo && Mathf.Abs(here.off) < here.half * 1.4f)
        {
            float off = here.off / here.half, keeps = Mathf.Clamp(-off * Mathf.Abs(off) * 3f, -1f, 1f) * Cushion * Mathf.Clamp01(here.speed);
            sum += new Vector2(here.way.y, -here.way.x) * keeps;
            float turned = Mathf.Repeat(Mathf.Atan2(here.way.x, here.way.y) - yaw + Mathf.PI, Mathf.PI * 2f) - Mathf.PI;
            turn += Mathf.Clamp(turned * 1.5f - spin * 1.6f, -1f, 1f) * Heads * Mathf.Clamp01(here.speed);
        }
        sum += new Vector2(Mathf.Sin(clock * 1.7f), Mathf.Cos(clock * 1.3f)) * (whiteHere * 260f);
        turn += whiteHere * 240f * Mathf.Sin(clock * 0.8f + 1f);
        vel += sum * (dt / Weighs);
        spin += turn * dt / Turning;
        spin *= 1f - 0.55f * dt;
    }

    void Held(float dt)
    {
        var bow = Out(0f, 0.3f, PostAt);
        float dx = horn.x - bow.x, dz = horn.z - bow.z, far = Mathf.Sqrt(dx * dx + dz * dz);
        if (far < RopeLong) return;
        var way = new Vector2(dx / far, dz / far);
        float leaving = -Vector2.Dot(VelocityAt(bow), way), pull = Mathf.Clamp((far - RopeLong) * 2600f + leaving * 900f, 0f, 5200f);
        vel += way * (pull * dt / Weighs);
        spin += ((bow.z - at.z) * way.x - (bow.x - at.x) * way.y) * pull * dt / Turning;
    }

    void Roof(float dt)
    {
        pinned = false;
        if (mast > 0.35f && !mastBroken)
        {
            for (float up = 0.8f; up < MastHigh * mast; up += 0.35f)
            {
                var top = Out(0f, up, MastAt - (1f - mast) * up);
                if (rock.Air(top.x, top.y, top.z) > 0f) continue;
                mastBroken = true;
                mast = 0f;
                vel *= 0.55f;
                spin += 0.25f;
                Knocked(1f, new Vector2(-Ahead.x, -Ahead.y));
                return;
            }
        }
        var post = Out(0f, PostHigh - sunk, PostAt);
        var bow = Out(0.95f, HookHigh - sunk, 1.75f);
        float least = Mathf.Min(rock.Air(post.x, post.y, post.z), rock.Air(bow.x, bow.y, bow.z));
        if (least > 0f) return;
        pinned = true;
        scrapes = 1f;
        float holds = Mathf.Clamp01(-least * 14f);
        vel *= Mathf.Exp(-dt * (0.6f + 7f * holds));
        spin *= Mathf.Exp(-dt * (0.6f + 7f * holds));
    }

    void Knocked(float hard, Vector2 way)
    {
        if (hard < knocked) return;
        knocked = hard;
        knock = way;
    }

    void Met(float dt)
    {
        grounded = false;
        float touch = 0f;
        for (int k = 0; k < 14; k++)
        {
            float px, pz;
            if (k < 5) (px, pz) = (-Half, -Long + k * Long * 0.5f);
            else if (k < 10) (px, pz) = (Half, -Long + (k - 5) * Long * 0.5f);
            else if (k < 12) (px, pz) = (k == 10 ? -0.45f : 0.45f, Long);
            else (px, pz) = (k == 12 ? -0.45f : 0.45f, -Long);
            var p = Out(px, 0f, pz);
            float low = rock.Air(p.x, at.y - Draws, p.z);
            if (low >= 0.05f) continue;
            var way = rock.Out(p.x, at.y - Draws, p.z, 0.08f);
            float flat = Mathf.Sqrt(way.x * way.x + way.z * way.z), deepIn = 0.05f - low;
            if (way.y > 0.8f)
            {
                touch += 1f;
                if (deepIn > 0.2f && flat > 0.05f)
                {
                    at.x += way.x / flat * deepIn * dt * 1.5f;
                    at.z += way.z / flat * deepIn * dt * 1.5f;
                }
                continue;
            }
            if (flat < 0.1f) continue;
            var n = new Vector2(way.x / flat, way.z / flat);
            float by = Mathf.Min(deepIn, 0.35f) * 0.45f;
            at.x += n.x * by;
            at.z += n.y * by;
            var mine = VelocityAt(p);
            float into = Vector2.Dot(mine, n);
            if (into >= 0f) continue;
            float arm = (p.z - at.z) * n.x - (p.x - at.x) * n.y, mass = 1f / (1f / Weighs + arm * arm / Turning), hit = -into * 1.12f * mass;
            var along = new Vector2(-n.y, n.x);
            float slides = Vector2.Dot(mine, along), rub = Mathf.Clamp(-slides * mass * 0.5f, -hit * 0.3f, hit * 0.3f), armAlong = (p.z - at.z) * along.x - (p.x - at.x) * along.y;
            vel += n * (hit / Weighs) + along * (rub / Weighs);
            spin += (arm * hit + armAlong * rub) / Turning;
            if (-into > 0.18f) Knocked(Mathf.Clamp01(-into / 1.6f), n);
            else scrapes = Mathf.Max(scrapes, Mathf.Clamp01(Mathf.Abs(slides)));
        }
        if (touch <= 0f) return;
        grounded = touch > 1f;
        float slow = Mathf.Exp(-dt * Mathf.Min(touch, 5f) * 0.45f);
        vel *= slow;
        spin *= slow;
        if (vel.magnitude > 0.1f) scrapes = Mathf.Max(scrapes, 0.5f);
    }

    void Floats(float dt)
    {
        float Water(float z)
        {
            var p = Out(0f, 0f, z);
            return run.Level(p.x, at.y, p.z) + run.Wave(p.x, p.z, whiteHere, clock);
        }
        float fore = Water(1.7f), aft = Water(-1.7f), mid = Water(0f);
        if (mid <= PassageRock.Dry || fore <= PassageRock.Dry || aft <= PassageRock.Dry) return;
        float level = (fore + aft + mid) / 3f - sunk, tilt = (aft - fore) / 3.4f;
        at.y += (level - at.y) * (1f - Mathf.Exp(-dt * 5f));
        dip += (tilt + 0.012f * Mathf.Sin(clock * 0.9f) - dip) * (1f - Mathf.Exp(-dt * 4f));
        lean += (0.014f * Mathf.Sin(clock * 0.7f + 1f) + whiteHere * 0.09f * Mathf.Sin(clock * 3.1f) - lean) * (1f - Mathf.Exp(-dt * 4f));
    }
}
