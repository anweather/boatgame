// One of the crew on the raft underground, and what two hands do there: they take what is looked at (the pole, the paddle, the lamp, the rope, the mast), and what they hold decides the rest. A pole planted on the bottom or a wall pushes the raft, a paddle strokes in any water, bare hands press the roof up and the raft down, hold a line somebody strung, take the mast down; a rope goes round a horn of rock; the lamp is lit again from the ember. One lies down where the roof is low, steps ashore where there is floor, swims, and climbs aboard again.
using UnityEngine;

public enum RiverHeld { Nothing, Lamp, Pole, Paddle, Rope }

public enum RiverDoes { Nothing, Poles, Fends, Strokes, PressesTheRoof, PushesTheWall, HoldsTheLine, LowersTheMast, BlowsTheEmber, Reaches }

public enum RiverWhere { Aboard, Ashore, Swims }

public sealed class RiverLamp
{
    public const float Hook = 0.95f;
    public bool lit = true, lost;
    public RiverCrew holder;
    public bool hangs = true;
    public Vector3 lies;
    public float blown;

    public Vector3 On(RiverRaft raft) => hangs ? raft.Out(0.95f, 0.36f, 1.75f) : raft.Out(lies.x, 0.17f, lies.z);
}

public sealed class RiverCrew
{
    public const float PoleLong = 4.2f, PoleStrong = 250f, PaddleStrong = 105f, HandStrong = 230f, RoofStrong = 85f, Stroke = 1.7f, Arm = 1.05f, Takes = 2.3f, Ties = 4.2f, Paces = 1.15f, LightsIn = 1.6f, Steers = 260f, WaveHigh = 1.15f;
    public static readonly Vector3 PoleLies = new(-0.98f, 0.12f, 0f), PaddleLies = new(0.98f, 0.12f, -0.6f), RopeLies = new(0f, 0.3f, -1.7f), EmberStands = new(-0.38f, 0.16f, 1.6f), MastStands = new(0f, 0.9f, 1.4f);

    public readonly RiverRaft raft;
    public readonly PassageRock rock;
    public readonly PassageBody body;
    public readonly RiverLamp lamp;
    public RiverWhere where = RiverWhere.Aboard;
    public RiverHeld left, right;
    public RiverDoes does;
    public Vector3 on, tip, hold;
    public float yaw, pitch, high = PassageBody.Tall, beat, roof = 9f, reached;
    public bool polesFree = true, paddleFree = true, ropeFree = true, seesHorn;
    public int taken;
    bool wasLeft, wasRight, fell, onLine;

    public RiverCrew(RiverRaft raft, RiverLamp lamp, Vector3 on)
    {
        this.raft = raft;
        this.lamp = lamp;
        this.on = on;
        rock = raft.rock;
        body = new PassageBody(rock, raft.Out(on.x, 0.04f, on.z));
    }

    public bool Has(RiverHeld what) => left == what || right == what;

    public Vector3 Feet => where == RiverWhere.Aboard ? raft.Out(on.x, 0.04f, on.z) : body.at;

    public Vector3 Eye => where == RiverWhere.Aboard ? Feet + Vector3.up * (high - PassageBody.EyeUnder) : new Vector3(body.at.x, body.Eye, body.at.z);

    public Vector3 Looks => new(Mathf.Sin(yaw) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Cos(yaw) * Mathf.Cos(pitch));

    public Vector3 LampAt()
    {
        if (lamp.holder == null) return lamp.On(raft);
        var h = lamp.holder;
        float side = h.left == RiverHeld.Lamp ? -0.3f : 0.3f, c = Mathf.Cos(h.yaw), s = Mathf.Sin(h.yaw), up = h.high > 1.2f ? 0.02f : -0.06f;
        return h.Eye + new Vector3(side * c + 0.42f * s, up, 0.42f * c - side * s);
    }

    public void Step(float dt, BodyAsks asks)
    {
        yaw = asks.yaw;
        pitch = asks.pitch;
        does = RiverDoes.Nothing;
        reached = Mathf.Max(0f, reached - dt * 2f);
        bool pressedLeft = asks.left && !wasLeft, pressedRight = asks.right && !wasRight;
        wasLeft = asks.left;
        wasRight = asks.right;
        if (raft.over && !fell) Thrown();
        if (where == RiverWhere.Aboard) Aboard(dt, asks, pressedLeft, pressedRight);
        else Away(dt, asks, pressedLeft, pressedRight);
        if (does == RiverDoes.Nothing || does == RiverDoes.Reaches) beat = 0f;
        else beat += dt / Stroke;
        Spray();
    }

    void Thrown()
    {
        fell = true;
        left = right = RiverHeld.Nothing;
        if (lamp.holder == this) lamp.holder = null;
        lamp.lit = false;
        lamp.lost = true;
        if (where != RiverWhere.Aboard) return;
        where = RiverWhere.Swims;
        body.at = body.lastAir = body.lastStood = new Vector3(raft.at.x - 1.4f, raft.at.y - 1.6f, raft.at.z + 1.6f);
        body.swims = true;
        body.high = 0.6f;
        body.vel = Vector3.zero;
    }

    void Spray()
    {
        if (!lamp.lit || lamp.holder != null && lamp.holder != this) return;
        var at = LampAt();
        if (raft.whiteHere > 0.4f && raft.run.At(at.x, raft.at.y, at.z, out var here) && raft.run.arms[here.passage].name == "the race" && here.along > 55f && at.y < raft.at.y + WaveHigh) lamp.lit = false;
        float water = rock.WaterAt(at.x, at.y, at.z);
        if (water > PassageRock.Dry && at.y < water) lamp.lit = false;
    }

    float Pulse => 0.5f - 0.5f * Mathf.Cos(beat * Mathf.PI * 2f);

    float Up(Vector3 feet)
    {
        float up = 0.12f;
        while (up < PassageBody.Tall + 0.9f)
        {
            float air = rock.Air(feet.x, feet.y + up, feet.z);
            if (air < 0.012f) return up;
            up += Mathf.Max(air * 0.7f, 0.02f);
        }
        return up;
    }

    void Aboard(float dt, BodyAsks asks, bool pressedLeft, bool pressedRight)
    {
        var feet = Feet;
        roof = Up(feet);
        float wants = Mathf.Clamp(roof - 0.08f, PassageBody.Least, PassageBody.Tall);
        high = Mathf.MoveTowards(high, wants, dt * (wants < high ? 2.8f : 0.9f));
        if (high > roof - 0.03f) high = Mathf.Max(0.3f, roof - 0.03f);
        if (high < 1f)
        {
            Lays(RiverHeld.Pole);
            Lays(RiverHeld.Paddle);
        }
        if (pressedLeft) Presses(true);
        if (pressedRight) Presses(false);
        bool using_ = Uses(dt, asks);
        if (!using_) Walks(dt, asks);
        body.at = Feet;
        body.lastStood = body.lastAir = body.at;
    }

    void Walks(float dt, BodyAsks asks)
    {
        float m = Mathf.Sqrt(asks.ahead * asks.ahead + asks.side * asks.side);
        if (m < 0.05f) return;
        float speed = Paces * Mathf.Lerp(0.3f, 1f, Mathf.Clamp01((high - 0.5f) / 1.1f)) / Mathf.Max(1f, m), turn = yaw - raft.yaw, s = Mathf.Sin(turn), c = Mathf.Cos(turn);
        var to = on + new Vector3((s * asks.ahead + c * asks.side) * speed * dt, 0f, (c * asks.ahead - s * asks.side) * speed * dt);
        bool out_ = Mathf.Abs(to.x) > RiverRaft.Half - 0.15f || Mathf.Abs(to.z) > RiverRaft.Long - 0.15f;
        if (out_ && Ashore(asks)) return;
        on = new Vector3(Mathf.Clamp(to.x, 0.15f - RiverRaft.Half, RiverRaft.Half - 0.15f), 0f, Mathf.Clamp(to.z, 0.15f - RiverRaft.Long, RiverRaft.Long - 0.15f));
    }

    bool Ashore(BodyAsks asks)
    {
        float s = Mathf.Sin(yaw), c = Mathf.Cos(yaw), wx = s * asks.ahead + c * asks.side, wz = c * asks.ahead - s * asks.side, m = Mathf.Max(Mathf.Sqrt(wx * wx + wz * wz), 1e-3f);
        var feet = Feet;
        for (float far = 0.35f; far < 1.15f; far += 0.2f)
        {
            float x = feet.x + wx / m * far, z = feet.z + wz / m * far;
            for (float y = feet.y + 0.75f; y > feet.y - 0.75f; y -= 0.05f)
            {
                if (rock.Air(x, y, z) > 0.03f) continue;
                if (y > feet.y + 0.7f || rock.Air(x, y + 0.9f, z) < 0.25f || rock.Air(x, y + 0.5f, z) < 0.24f) break;
                Leaves(RiverWhere.Ashore, new Vector3(x, y + 0.04f, z));
                return true;
            }
        }
        if (!asks.jump) return false;
        var into = new Vector3(feet.x + wx / m * 0.9f, raft.at.y - 0.55f, feet.z + wz / m * 0.9f);
        if (rock.Air(into.x, into.y, into.z) < 0.3f) return false;
        Leaves(RiverWhere.Swims, into);
        return true;
    }

    void Leaves(RiverWhere to, Vector3 at)
    {
        where = to;
        body.at = body.lastStood = body.lastAir = at;
        body.vel = Vector3.zero;
        body.high = to == RiverWhere.Swims ? 0.6f : Mathf.Min(high, 1.2f);
        body.swims = to == RiverWhere.Swims;
        body.holds = null;
        body.breath = PassageBody.Breath;
        Lays(RiverHeld.Pole);
        Lays(RiverHeld.Paddle);
        if (to == RiverWhere.Swims && lamp.holder == this) lamp.lit = false;
    }

    void Lays(RiverHeld what)
    {
        if (!Has(what)) return;
        if (left == what) left = RiverHeld.Nothing;
        if (right == what) right = RiverHeld.Nothing;
        if (what == RiverHeld.Pole) polesFree = true;
        if (what == RiverHeld.Paddle) paddleFree = true;
        if (what == RiverHeld.Rope) ropeFree = true;
        if (what != RiverHeld.Lamp || lamp.holder != this) return;
        lamp.holder = null;
        lamp.hangs = false;
        lamp.lies = new Vector3(Mathf.Clamp(on.x + 0.3f, -0.8f, 0.8f), 0f, Mathf.Clamp(on.z + 0.35f, -1.6f, 1.6f));
    }

    void Away(float dt, BodyAsks asks, bool pressedLeft, bool pressedRight)
    {
        body.torch = left == RiverHeld.Lamp || right == RiverHeld.Lamp;
        if (pressedLeft) Presses(true);
        if (pressedRight) Presses(false);
        if (Has(RiverHeld.Rope) && (left == RiverHeld.Rope && asks.left || right == RiverHeld.Rope && asks.right)) Hauls(dt);
        body.Step(dt, asks);
        where = body.swims ? RiverWhere.Swims : RiverWhere.Ashore;
        high = body.high;
        if (body.swims)
        {
            var water = raft.run.Current(body.at.x, body.at.y, body.at.z);
            var to = body.at + new Vector3(water.x, 0f, water.y) * dt;
            if (rock.Air(to.x, to.y + 0.3f, to.z) > 0.27f) body.at = to;
        }
        if (raft.half || raft.falls > 0f) return;
        var mine = raft.In(body.at);
        float past = Mathf.Max(Mathf.Abs(mine.x) - RiverRaft.Half, Mathf.Abs(mine.z) - RiverRaft.Long), turn = yaw - raft.yaw, wx = Mathf.Sin(turn) * asks.ahead + Mathf.Cos(turn) * asks.side, wz = Mathf.Cos(turn) * asks.ahead - Mathf.Sin(turn) * asks.side;
        if (past > (body.swims ? 0.75f : 0.55f) || Mathf.Abs(mine.y) > 1.1f || wx * mine.x + wz * mine.z > -0.2f) return;
        where = RiverWhere.Aboard;
        body.swims = false;
        on = new Vector3(Mathf.Clamp(mine.x, -0.95f, 0.95f), 0f, Mathf.Clamp(mine.z, -1.7f, 1.7f));
        high = Mathf.Min(body.high, 1f);
    }

    void Hauls(float dt)
    {
        var bow = raft.Out(0f, 0.3f, RiverRaft.PostAt);
        var to = body.at - bow;
        float far = Mathf.Sqrt(to.x * to.x + to.z * to.z);
        if (far < 0.6f || far > 9f) return;
        does = RiverDoes.Reaches;
        raft.Push(new Vector2(to.x / far, to.z / far) * HandStrong, bow);
    }

    float Aside(Vector3 at, out float far)
    {
        var way = at - Eye;
        far = way.magnitude;
        return far < 1e-3f ? 1f : Vector3.Dot(way, Looks) / far;
    }

    bool Seen(Vector3 lies, float near, ref float best)
    {
        float faces = Aside(raft.Out(lies.x, lies.y, lies.z), out float far);
        if (far > near || faces < 0.9f || faces <= best) return false;
        best = faces;
        return true;
    }

    public RiverHeld Sees()
    {
        float best = 0f;
        var sees = RiverHeld.Nothing;
        if (raft.half) return sees;
        for (float z = -1.5f; z < 1.6f; z += 0.5f) if (polesFree && Seen(new Vector3(PoleLies.x, PoleLies.y, z), Takes, ref best)) sees = RiverHeld.Pole;
        for (float z = -1.2f; z < 0.3f; z += 0.5f) if (paddleFree && Seen(new Vector3(PaddleLies.x, PaddleLies.y, z), Takes, ref best)) sees = RiverHeld.Paddle;
        if (ropeFree && Seen(RopeLies, Takes, ref best)) sees = RiverHeld.Rope;
        if (lamp.holder != null || lamp.lost) return sees;
        float faces = Aside(lamp.On(raft), out float far);
        return far < Takes + 0.2f && faces > 0.9f && faces >= best - 0.02f ? RiverHeld.Lamp : sees;
    }

    public bool SeesHorn(out Vector3 horn)
    {
        horn = Vector3.zero;
        foreach (var landing in BlackRiver.Landings)
        {
            float faces = Aside(landing.horn, out float far);
            if (far > Ties || faces < 0.82f && far > 1.3f) continue;
            horn = landing.horn;
            return true;
        }
        return false;
    }

    void Presses(bool leftHand)
    {
        var held = leftHand ? left : right;
        if (held == RiverHeld.Nothing)
        {
            if (raft.tied && SeesHorn(out _))
            {
                raft.tied = false;
                reached = 1f;
                return;
            }
            var sees = where == RiverWhere.Swims ? RiverHeld.Nothing : Sees();
            if (sees == RiverHeld.Nothing) return;
            reached = 1f;
            taken++;
            if (sees == RiverHeld.Pole || sees == RiverHeld.Paddle)
            {
                if (Has(RiverHeld.Lamp)) Hangs();
                Lays(RiverHeld.Lamp);
                Lays(RiverHeld.Rope);
                Lays(RiverHeld.Pole);
                Lays(RiverHeld.Paddle);
                left = right = sees;
                if (sees == RiverHeld.Pole) polesFree = false;
                else paddleFree = false;
                return;
            }
            if (leftHand) left = sees;
            else right = sees;
            if (sees == RiverHeld.Rope) ropeFree = false;
            if (sees == RiverHeld.Lamp) lamp.holder = this;
            return;
        }
        if (held == RiverHeld.Rope)
        {
            if (SeesHorn(out var horn))
            {
                raft.tied = true;
                raft.horn = horn;
                Lays(RiverHeld.Rope);
                reached = 1f;
            }
            else if (pitch < -0.8f && where == RiverWhere.Aboard) Lays(RiverHeld.Rope);
            return;
        }
        if (where != RiverWhere.Aboard) return;
        if (held == RiverHeld.Lamp)
        {
            float hook = Aside(raft.Out(0.95f, 0.45f, 1.75f), out float far);
            if (hook > 0.92f && far < Takes + 0.2f) Hangs();
            else if (pitch < -0.8f && !SeesTheEmber()) Lays(RiverHeld.Lamp);
            return;
        }
        if (Sees() is var other && (other == RiverHeld.Pole || other == RiverHeld.Paddle || other == RiverHeld.Lamp))
        {
            Lays(held);
            left = right = RiverHeld.Nothing;
            Presses(leftHand);
        }
        else if (pitch < -1.0f && raft.In(Eye + Looks * 1.7f).x is var x && Mathf.Abs(x) < RiverRaft.Half) Lays(held);
    }

    void Hangs()
    {
        if (left == RiverHeld.Lamp) left = RiverHeld.Nothing;
        if (right == RiverHeld.Lamp) right = RiverHeld.Nothing;
        lamp.holder = null;
        lamp.hangs = true;
        reached = 1f;
    }

    bool SeesTheEmber() => Aside(raft.Out(EmberStands.x, EmberStands.y, EmberStands.z), out float far) > 0.9f && far < Takes;

    static Vector2 Toward(float yaw, BodyAsks asks, bool plain)
    {
        float ahead = asks.ahead, side = asks.side;
        if (plain && ahead * ahead + side * side < 0.02f) ahead = 1f;
        float s = Mathf.Sin(yaw), c = Mathf.Cos(yaw), m = Mathf.Max(1f, Mathf.Sqrt(ahead * ahead + side * side));
        return new Vector2(s * ahead + c * side, c * ahead - s * side) / m;
    }

    bool Uses(float dt, BodyAsks asks)
    {
        bool uses = asks.left || asks.right;
        onLine &= uses;
        lamp.blown = lamp.holder == this && !lamp.lit && uses && SeesTheEmber() ? lamp.blown + dt : 0f;
        if (!uses) return false;
        if (lamp.blown > 0f)
        {
            does = RiverDoes.BlowsTheEmber;
            if (lamp.blown > LightsIn) lamp.lit = true;
            return true;
        }
        var feet = Feet;
        if (Has(RiverHeld.Pole)) return Poles(asks, feet);
        if (Has(RiverHeld.Paddle))
        {
            does = RiverDoes.Strokes;
            var way = Toward(yaw, asks, true);
            tip = feet + new Vector3(Mathf.Sin(yaw) * 0.7f + Mathf.Cos(yaw) * 0.6f, 0f, Mathf.Cos(yaw) * 0.7f - Mathf.Sin(yaw) * 0.6f);
            raft.Push(way * (PaddleStrong * 2f * Pulse), feet);
            raft.Turn(Mathf.Atan2(way.x, way.y), Steers);
            return true;
        }
        int free = (asks.left && left == RiverHeld.Nothing ? 1 : 0) + (asks.right && right == RiverHeld.Nothing ? 1 : 0);
        if (free == 0) return false;
        if (raft.mast > 0f && !raft.mastBroken && Aside(raft.Out(MastStands.x, 1.1f, MastStands.z), out float to) > 0.8f && to < 2f)
        {
            does = RiverDoes.LowersTheMast;
            raft.Lower(dt, free * 0.5f);
            return true;
        }
        return Hands(asks, feet, free);
    }

    bool Poles(BodyAsks asks, Vector3 feet)
    {
        var from = Eye - Vector3.up * 0.35f;
        var looks = Looks;
        float down = Mathf.Min(looks.y, -0.1f);
        for (float far = 0.6f; far < PoleLong; far += 0.1f)
        {
            var p = from + looks * far;
            if (rock.Air(p.x, p.y, p.z) > 0.02f) continue;
            var n = rock.Out(p.x, p.y, p.z, 0.08f);
            float flat = Mathf.Sqrt(n.x * n.x + n.z * n.z);
            if (flat < 0.55f) break;
            tip = p;
            does = RiverDoes.Fends;
            raft.Push(new Vector2(n.x, n.z) / flat * (PoleStrong * 1.25f * (0.35f + 0.65f * Pulse)), feet);
            return true;
        }
        float s = Mathf.Sin(yaw), c = Mathf.Cos(yaw);
        var way = Toward(yaw, asks, true);
        for (float depth = 0.2f; depth < PoleLong - 1.05f; depth += 0.1f)
        {
            var p = new Vector3(feet.x + 1.35f * c - way.x * 0.5f, feet.y - depth, feet.z - 1.35f * s - way.y * 0.5f);
            if (rock.Air(p.x, p.y, p.z) > 0.02f) continue;
            tip = p;
            does = RiverDoes.Poles;
            raft.Push(way * (PoleStrong * 2f * Pulse * 0.8f), feet);
            raft.Turn(Mathf.Atan2(way.x, way.y), Steers * 1.4f);
            return true;
        }
        tip = from + new Vector3(s * 0.8f + c * 0.7f, -PoleLong * 0.75f, c * 0.8f - s * 0.7f);
        does = RiverDoes.Reaches;
        return true;
    }

    bool Hands(BodyAsks asks, Vector3 feet, int free)
    {
        var shoulder = Eye - Vector3.up * 0.12f;
        if (OnTheLine(shoulder, out var line, out var along))
        {
            does = RiverDoes.HoldsTheLine;
            onLine = true;
            hold = line;
            var way = Toward(yaw, asks, false);
            float pull = Vector2.Dot(way, along);
            var mine = raft.VelocityAt(feet);
            var wants = along * (pull * 0.75f);
            var force = (wants - mine) * 2600f + new Vector2(line.x - shoulder.x, line.z - shoulder.z) * 420f;
            float m = force.magnitude, most = 560f + 190f * free;
            raft.Push(m > most ? force * (most / m) : force, feet);
            return true;
        }
        if (roof < high + Arm - 0.2f && high < 1.25f)
        {
            does = RiverDoes.PressesTheRoof;
            hold = feet + new Vector3(Mathf.Sin(yaw) * 0.25f, roof, Mathf.Cos(yaw) * 0.25f);
            raft.Press(free);
            raft.Push(Toward(yaw, asks, false) * (RoofStrong * (0.5f + 0.5f * free) * (0.3f + Pulse)), feet);
            return true;
        }
        for (float far = 0.2f; far < Arm; far += 0.05f)
        {
            var p = shoulder + Looks * far;
            if (rock.Air(p.x, p.y, p.z) > 0.02f) continue;
            if (asks.ahead > 0f && p.y > feet.y + 0.9f) return false;
            var n = rock.Out(p.x, p.y, p.z, 0.08f);
            float flat = Mathf.Max(Mathf.Sqrt(n.x * n.x + n.z * n.z), 0.2f);
            does = RiverDoes.PushesTheWall;
            hold = p;
            raft.Push(new Vector2(n.x, n.z) / flat * HandStrong * free, feet);
            return true;
        }
        return false;
    }

    bool OnTheLine(Vector3 shoulder, out Vector3 at, out Vector2 along)
    {
        var a = BlackRiver.LineFrom;
        var way = BlackRiver.LineTo - a;
        float t = Mathf.Clamp01(Vector3.Dot(shoulder - a, way) / way.sqrMagnitude), flat = Mathf.Sqrt(way.x * way.x + way.z * way.z);
        at = a + way * t;
        along = new Vector2(way.x / flat, way.z / flat);
        return Vector3.Distance(at, shoulder) < (beat > 0f && onLine ? 2.7f : 1.75f);
    }
}
