using System;
using UnityEngine;

// The people of a town who make way for whoever comes (#149). A person's way is the clock's, the same on every machine; what they step aside for is this eye's own, laid on top and let go again: from the players near and the people near, who steps to which side and how early, who waits where the way is too narrow for two, who carries a load and calls instead, who only draws the feet in, and what each shows of having seen you (WayNotice). A person kept waiting is that many seconds behind the clock (behind) and walks a little faster until they are not. Only people within Asks of a player are asked, and nothing is allocated in a frame.
public struct WayStood
{
    public Vector3 at;
    public float turn;
    public bool walks;
    public WayWho who;
}

public interface IWayPeople
{
    int Count { get; }
    WayStood At(int i, float t);
}

public struct WayPlayer
{
    public Vector3 at;
    public Vector2 going;
}

public struct WayAside
{
    public bool on, waits;
    public Vector3 at, looks;
    public float turn, behind, steps, stride, feetIn, pace, signSince, signFor;
    public WaySign sign;
}

public sealed class PeopleMakeWay
{
    public const string Flag = "-people-make-way";
    public const float Asks = 12f, SameFloor = 2.2f, PlayerApart = 0.45f, KeepsOff = 0.55f, ArmOff = 0.88f, OpenFrom = 0.9f, ByTheirWay = 0.3f, PeopleApart = 0.46f, Shoulders = 0.6f, WallApart = 0.2f, Tight = 0.6f, Runs = 2.4f, Stands = 0.3f, CatchesUp = 0.45f, Jumps = 0.5f, Strays = 1.4f, Squeezed = 0.31f, NoRoom = 0.13f, WithinWall = 0.05f, Ahead = 6f, Enough = 0.45f, Brakes = 5f, Cares = 8f, OffFloor = 0.5f, LongBehind = 45f, Beside = 2.5f;
    public const int MostBeside = 10;
    public const int Salt = 14907;

    struct One
    {
        public bool on, distant, shut, blind, cuts, arrives, driven, waits, noticed, near, passed, seen;
        public Vector2 off, vel, dodge, basis, at;
        public float behind, steps, stride, turned, feet, waitFrom, goesUntil, sawAt, metAt, leftAt, round, signFrom, signFor, calledAt, heldUp, clear;
        public int met, player, lastThreat, bends;
        public float blocked, bendUntil, squeeze, room;
        public Vector2 chose, wanted;
        public WaySign sign;
        public WayStood clock;
        public Vector3 looks;
            }

    public readonly WayGround ground;
    public readonly WayNotice notice;
    readonly int seed;
    readonly One[] all;
    readonly WayAside[] shown;
    const int Owns = 6;
    readonly float[] own;
    readonly int[] asked, beside, besides;
    readonly float[] byX;
    int many;
    int frame;
    float last = float.NaN;

    public int Asked => many;
    public int Showing { get; private set; }

    public PeopleMakeWay(int seed, int people, WayGround ground)
    {
        this.seed = seed;
        this.ground = ground;
        all = new One[people];
        shown = new WayAside[people];
        asked = new int[people];
        beside = new int[people * MostBeside];
        besides = new int[people];
        byX = new float[people];
        notice = new WayNotice(seed, people);
        own = new float[people * Owns];
        for (int k = 0; k < own.Length; k++) own[k] = Seeded.Unit(seed, k / Owns, k % Owns, Salt);
        Forget();
    }

    public void Forget()
    {
        Array.Clear(all, 0, all.Length);
        Array.Clear(shown, 0, shown.Length);
        for (int i = 0; i < all.Length; i++) all[i].leftAt = all[i].metAt = all[i].calledAt = all[i].signFrom = -1000f;
        notice.Forget();
        many = 0;
    }

    public ref readonly WayAside Of(int i) => ref shown[i];

    public int Met(int i) => all[i].met;

    public string Told(int i) => $"wants {all[i].wanted} chose {all[i].chose} blocked {all[i].blocked:0.0} bends {all[i].bends} squeeze {all[i].squeeze:0.0}";

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static float Dot(Vector2 a, Vector2 b) => a.x * b.x + a.y * b.y;

    static float Long(Vector2 a) => MathF.Sqrt(a.x * a.x + a.y * a.y);

    static Vector2 Most(Vector2 v, float most)
    {
        float l = Long(v);
        return l > most ? v * (most / l) : v;
    }

    static Vector2 Eased(Vector2 by, float dt, float most)
    {
        float l = Long(by);
        return l < 1e-5f ? Vector2.zero : by * (MathF.Min(MathF.Min(most, 0.06f + 2.2f * l), l / dt) / l);
    }

    static Vector2 Heads(float turn)
    {
        float a = turn * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(a), Mathf.Cos(a));
    }

    static float Degrees(Vector2 v) => Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg;

    static bool Moves(WayWho w) => (w & (WayWho.Walker | WayWho.Loaded | WayWho.Stander | WayWho.Child)) != 0 && (w & (WayWho.Sitter | WayWho.Worker | WayWho.Fixed)) == 0;

    float U(int i, int k) => own[i * Owns + k];

    float Comfort(int i, WayWho who) => (who & WayWho.Child) != 0 ? 0.92f : 0.94f + 0.14f * U(i, 1);

    float Horizon(int i, bool walks) => (walks ? 1.7f : 1f) + (walks ? 1.1f : 0.5f) * U(i, 2);

    float Delay(int i) => 0.12f + 0.33f * U(i, 3);

    public void Step(IWayPeople folk, Vector3[] clock, float t, float dt, WayPlayer[] players, int count, bool dark = false)
    {
        if (!(dt <= Jumps) || !float.IsNaN(last) && Mathf.Abs(t - last - dt) > Jumps) Forget();
        last = t;
        frame++;
        Ask(clock, players, count, dt);
        if (dt <= 0f) return;
        for (int a = 0; a < many; a++) if (!all[asked[a]].distant) Placed(folk, asked[a], t - dt);
        Neighbours();
        Showing = 0;
        for (int a = 0; a < many; a++)
        {
            ref var s = ref all[asked[a]];
            if (s.sign != WaySign.None && t - s.signFrom > s.signFor) s.sign = WaySign.None;
            if (s.sign is not WaySign.None and not WaySign.Mind) Showing++;
        }
        for (int a = 0; a < many; a++)
        {
            int i = asked[a];
            if (all[i].distant) continue;
            Notices(i, t, players, count, dark);
            if (Moves(all[i].clock.who) || all[i].behind != 0f || all[i].off.x != 0f || all[i].off.y != 0f) Goes(folk, i, t, dt, players, count);
            else Stays(folk, i, t);
            Shown(i, t, dt, players, count);
        }
    }

    void Passing(int i, Vector3 at, float dt)
    {
        ref var s = ref all[i];
        var now = Flat(at);
        s.vel = s.on && dt > 0f ? Most((now - s.at) / dt, 4f) : Vector2.zero;
        s.at = now;
        s.clock.at = at;
        s.on = true;
        s.near = s.noticed = s.passed = s.waits = s.seen = false;
        s.steps = s.blocked = s.bendUntil = s.squeeze = 0f;
        shown[i].on = false;
    }

    void Ask(Vector3[] clock, WayPlayer[] players, int count, float dt)
    {
        many = 0;
        for (int i = 0; i < all.Length; i++)
        {
            ref var s = ref all[i];
            bool seen = clock[i].y > -1e4f, clean = s.behind == 0f && s.off.x == 0f && s.off.y == 0f;
            var at = clock[i];
            float least = float.MaxValue;
            for (int p = 0; p < count && seen; p++)
            {
                float x = players[p].at.x - at.x, z = players[p].at.z - at.z;
                if (MathF.Abs(players[p].at.y - at.y) < SameFloor + 2f) least = MathF.Min(least, x * x + z * z);
                if (clean) continue;
                x = players[p].at.x - s.at.x;
                z = players[p].at.z - s.at.y;
                least = MathF.Min(least, x * x + z * z);
            }
            bool near = least < Asks * Asks;
            bool still = seen && s.on && s.behind < LongBehind && (s.behind != 0f || s.off.x != 0f || s.off.y != 0f || s.stride > 0.02f && !s.clock.walks || s.sign != WaySign.None);
            if (near || still)
            {
                asked[many++] = i;
                s.distant = least > Cares * Cares && clean && s.turned == 0f && (s.stride == 0f || s.clock.walks) && s.sign == WaySign.None && s.feet == 0f && s.round <= 0f;
                if (!s.distant) continue;
                Passing(i, at, dt);
                continue;
            }
            if (!s.on) continue;
            s.on = s.arrives = s.cuts = s.distant = s.near = s.noticed = s.waits = s.passed = false;
            s.off = s.vel = Vector2.zero;
            s.behind = s.steps = s.stride = s.turned = s.feet = s.round = 0f;
            shown[i] = default;
        }
    }

    void Placed(IWayPeople folk, int i, float t)
    {
        ref var s = ref all[i];
        s.clock = folk.At(i, t - s.behind);
        var at = Flat(s.clock.at);
        const float ahead = 0.12f;
        s.basis = (Flat(folk.At(i, t - s.behind + ahead).at) - at) / ahead;
        if (s.arrives || Long(s.basis) > 6f) s.basis = Vector2.zero;
        if (!s.on)
        {
            s.on = true;
            s.off = Vector2.zero;
            s.vel = s.basis;
            s.lastThreat = -1;
            s.steps = s.blocked = s.bendUntil = s.squeeze = 0f;
            s.bends = 0;
        }
        s.at = at + s.off;
        s.clear = ground.Clear(s.at);
        s.room = ground.Clear(at);
        float strayed = Long(s.off);
        s.cuts = s.cuts ? strayed > 0.3f : s.room < NoRoom && strayed > 1.2f;
        s.shut = s.cuts || s.room < NoRoom && strayed < 0.3f;
        s.blind = s.room < NoRoom && !s.shut;
        if (s.clear < 1f) s.room = MathF.Min(s.room, MathF.Min(ground.Clear(at + s.basis * 0.4f), ground.Clear(at + s.basis * 0.8f)));
        if (Mathf.Abs(ground.Floor(at, s.clock.at.y) - s.clock.at.y) > OffFloor || !s.clock.walks && ground.Clear(at) <= 0f) s.clock.who |= WayWho.Fixed;
    }

    void Neighbours()
    {
        for (int a = 0; a < many; a++)
        {
            byX[a] = all[asked[a]].at.x;
            besides[asked[a]] = 0;
        }
        Array.Sort(byX, asked, 0, many);
        for (int a = 0; a < many; a++)
        {
            int i = asked[a];
            for (int b = a + 1; b < many && byX[b] - byX[a] < Beside; b++)
            {
                int j = asked[b];
                var d = all[j].at - all[i].at;
                if (Dot(d, d) > Beside * Beside || MathF.Abs(all[j].clock.at.y - all[i].clock.at.y) > 1.2f) continue;
                Takes(i, j);
                Takes(j, i);
            }
        }
    }

    void Takes(int i, int j)
    {
        int at = i * MostBeside, n = besides[i];
        var here = all[i].at;
        if (n < MostBeside)
        {
            beside[at + n] = j;
            besides[i]++;
            return;
        }
        int farthest = 0;
        float far = -1f;
        for (int k = 0; k < n; k++)
        {
            var d = all[beside[at + k]].at - here;
            if (Dot(d, d) > far) (farthest, far) = (k, Dot(d, d));
        }
        var to = all[j].at - here;
        if (Dot(to, to) < far) beside[at + farthest] = j;
    }

    bool Reaches(in One s, in WayPlayer p) => MathF.Abs(p.at.y - s.clock.at.y) < SameFloor;

    void Notices(int i, float t, WayPlayer[] players, int count, bool dark)
    {
        ref var s = ref all[i];
        int nearest = -1;
        float far = float.MaxValue;
        for (int p = 0; p < count; p++)
        {
            if (!Reaches(s, players[p])) continue;
            float d = Long(Flat(players[p].at) - s.at);
            if (d < far) (nearest, far) = (p, d);
        }
        s.player = nearest;
        if (nearest < 0) return;
        var q = players[nearest];
        var to = Flat(q.at) - s.at;
        var faces = Heads(s.clock.turn + s.turned);
        float speed = Long(q.going), front = far > 1e-3f ? Dot(to, faces) / far : 1f;
        bool sees = front > -0.15f && far < Asks || far < 1.3f + 0.9f * speed;
        if (!sees && far > 3f) s.noticed = false;
        if (sees && !s.noticed)
        {
            s.noticed = true;
            s.sawAt = t;
        }
        s.seen = s.noticed && t - s.sawAt >= Delay(i);
        if (far < 5f && s.seen)
        {
            if (!s.near && t - s.leftAt > 20f) s.met++;
            if (!s.near)
            {
                s.near = true;
                s.metAt = t;
                s.passed = false;
            }
            if (front > 0.35f && far > 1.2f) s.passed = false;
            else if (front < 0f && !s.passed && t - s.metAt > 0.6f) s.passed = true;
        }
        else if (far > 9f && s.near)
        {
            s.near = false;
            s.leftAt = t;
        }
        var who = s.clock.who;
        s.looks = q.at + Vector3.up * 1.5f;
        if (!s.seen || s.sign != WaySign.None || (who & WayWho.Fixed) != 0 && far > 4f) return;
        float closing = far > 1e-3f ? -Dot(q.going - s.vel, to) / far : 0f;
        var comes = (speed > Runs ? WayComes.Running : 0) | (dark ? WayComes.Dark : 0) | (speed < Stands && far < 3f && front > 0.2f ? WayComes.Still : 0) | (s.passed && front < 0.1f ? WayComes.Passed : front > 0.2f ? closing > 0.2f ? WayComes.Ahead : 0 : closing > 0.2f ? WayComes.Behind : 0);
        if ((who & WayWho.Fixed) != 0) who |= WayWho.Stander;
        if ((who & (WayWho.Child | WayWho.Sitter | WayWho.Worker)) == 0 && HasChild(i)) who |= WayWho.WithChild;
        var (sign, seconds) = notice.Pick(i, who, comes, far, s.met, dark, Showing, t);
        if (sign == WaySign.None) return;
        s.sign = sign;
        s.signFrom = t;
        s.signFor = seconds;
        Showing++;
        if (sign == WaySign.Rounds) s.round = speed < 1.2f && Moves(who) ? 2f * MathF.PI * (0.8f + 0.5f * U(i, 5)) : 0f;
    }

    public int ChildOf(int i)
    {
        int best = -1;
        float near = 1f;
        for (int a = 0; a < besides[i]; a++)
        {
            int j = beside[i * MostBeside + a];
            if ((all[j].clock.who & WayWho.Child) == 0 || MathF.Abs(all[j].clock.at.y - all[i].clock.at.y) > 0.6f) continue;
            float d = Long(all[j].at - all[i].at);
            if (d < near) (best, near) = (j, d);
        }
        return best;
    }

    bool HasChild(int i) => ChildOf(i) >= 0;

    void Stays(IWayPeople folk, int i, float t)
    {
        ref var s = ref all[i];
        s.vel = Vector2.zero;
        s.behind = 0f;
        s.clock = folk.At(i, t);
        s.at = Flat(s.clock.at);
        s.off = Vector2.zero;
    }

    static (float when, Vector2 miss) Meets(Vector2 to, Vector2 closing)
    {
        float v2 = Dot(closing, closing), when = v2 < 1e-4f ? 0f : Mathf.Clamp(-Dot(to, closing) / v2, 0f, 6f);
        return (when, to + closing * when);
    }

    void Goes(IWayPeople folk, int i, float t, float dt, WayPlayer[] players, int count)
    {
        ref var s = ref all[i];
        var who = s.clock.who;
        bool loaded = (who & WayWho.Loaded) != 0, walks = s.clock.walks, child = (who & WayWho.Child) != 0;
        float comfort = Comfort(i, who), horizon = Horizon(i, walks), pace = Long(s.basis);
        var origin = Flat(s.clock.at);
        int threat = -1;
        float soonest = float.MaxValue, closest = float.MaxValue;
        var miss = Vector2.zero;
        bool holds = false, hurried = false;
        for (int p = 0; p < count; p++)
        {
            if (!Reaches(s, players[p])) continue;
            Vector2 at = Flat(players[p].at), to = at - s.at, going = players[p].going;
            float far = Long(to);
            closest = MathF.Min(closest, far);
            if (!s.seen && far > 0.9f) continue;
            float sees = horizon + (Long(going) > Runs ? 0.4f : 0f);
            var (when, by) = Meets(to, going - s.basis);
            if (Long(by) < comfort && when < sees && when < soonest) (threat, soonest, miss) = (p, when, by);
            var (whenThere, there) = Meets(at - origin, going - s.basis);
            holds |= Long(there) < comfort + 0.08f && whenThere < sees + 0.3f;
        }
        var ahead = pace > 0.05f ? s.basis / pace : Heads(s.clock.turn);
        var wants = Vector2.zero;
        bool clean = s.behind == 0f && s.off.x == 0f && s.off.y == 0f;
        float catches = s.behind > 0f ? MathF.Min(CatchesUp, 0.06f + s.behind * 0.9f) : s.behind < 0f ? -MathF.Min(CatchesUp, 0.06f - s.behind * 0.9f) : 0f, most = 1.7f, led = s.behind > -Ahead && pace > 0.05f ? MathF.Max(0f, Dot(s.off, ahead)) : 0f, far_ = Long(s.off - ahead * led), keeps = Mathf.Clamp01((Strays - far_) / 0.8f);
        if (threat >= 0)
        {
            var q = players[threat];
            var closing = q.going - s.basis;
            float runs = Long(q.going), speed = Long(closing);
            hurried = runs > Runs || closest < 0.9f;
            var across = speed > 0.15f ? new Vector2(closing.y, -closing.x) / speed : new Vector2(ahead.y, -ahead.x);
            if (s.lastThreat != threat || Dot(s.dodge, s.dodge) < 0.5f) s.dodge = Side(i, across, miss, ahead, walks, comfort, soonest);
            else s.dodge = Dot(across, s.dodge) >= 0f ? across : across * -1f;
            s.lastThreat = threat;
            float apart = -Dot(miss, s.dodge), need = comfort - apart;
            bool still = runs < Stands;
            if (still) s.heldUp += dt;
            if (loaded)
            {
                if (soonest < 2.3f && t - s.calledAt > 5f && Dot(Flat(q.at) - s.at, ahead) > 0f && notice.May(i, WaySign.Mind, 0f, 1.4f, t)) Calls(i, t);
                if (soonest > 0.7f && s.heldUp < 0.9f) need = 0f;
            }
            if (walks && !s.waits && t > s.goesUntil && !Passes(i, s.dodge, need, soonest) && !Passes(i, s.dodge * -1f, comfort + Dot(miss, s.dodge) * -1f, soonest))
            {
                s.waits = true;
                s.waitFrom = t;
            }
            float room = MathF.Max(0f, MathF.Min(need, Room(s.at, s.dodge, need)));
            wants += s.dodge * MathF.Min(runs > Runs ? 2f : walks ? 1.05f : 1.2f, room / MathF.Max(soonest - 0.25f, 0.4f));
            if (runs > Runs) most = 2.4f;
            if (s.waits)
            {
                bool gone = Dot(Flat(q.at) - s.at, ahead) < 0.1f;
                if (gone || still && t - s.waitFrom > 2.2f)
                {
                    s.waits = false;
                    s.goesUntil = t + 3f;
                }
            }
        }
        else
        {
            s.waits = false;
            s.lastThreat = -1;
            s.dodge = Vector2.zero;
            s.heldUp = 0f;
        }
        if (!s.waits) wants += s.basis * ((1f + catches) * keeps);
        var back = s.off * -1f;
        if (walks) back += ahead * led;
        if (holds) back = ahead * Dot(back, ahead) * (walks ? 1f : 0f);
        if (!s.waits) wants += Eased(back, dt, child ? 2f : walks ? 1.2f : 0.9f);
        s.driven = threat >= 0 && far_ > (s.driven ? Strays * 0.6f : Strays) && Dot(s.off, players[threat].going) > 0f;
        if (s.driven) wants = Vector2.zero;
        if (s.round > 0f && s.player >= 0) wants = Rounds(ref s, players[s.player], dt);
        bool looksOut = (walks || closest < 2.6f || Dot(wants, wants) > 1e-4f);
        if (Long(wants) > 0.4f && Long(s.vel) < 0.3f * Long(wants) && !s.waits && closest > 0.9f) s.blocked += dt;
        else s.blocked = MathF.Max(0f, s.blocked - 2f * dt);
        s.squeeze = Mathf.MoveTowards(s.squeeze, s.blocked > 0.25f || t < s.bendUntil ? 1f : 0f, dt * (s.blocked > 0.25f ? 2f : 0.5f));
        if (s.blocked > 0.5f && t > s.bendUntil)
        {
            s.bends = s.bends > 0 ? -1 : s.bends < 0 ? 1 : OpenerSide(i, wants);
            s.bendUntil = t + 2.4f;
            s.blocked = 0f;
        }
        if (t < s.bendUntil && Long(wants) > 0.3f) wants = Turned(wants, s.bends * 1.25f * Mathf.Clamp01((s.bendUntil - t) / 1.2f));
        else if (t > s.bendUntil + 3f) s.bends = 0;
        if (!looksOut) s.chose = wants;
        else if (closest < 1.6f || (frame + i) % 3 == 0 || Dot(wants - s.wanted, wants - s.wanted) > 0.09f)
        {
            s.chose = Chosen(i, wants, players, count);
            s.wanted = wants;
        }
        else if (Dot(s.chose - s.wanted, s.chose - s.wanted) < 1e-6f) s.chose = wants;
        if (s.driven) s.chose = Vector2.zero;
        var goes = s.chose;
        goes = Most(goes, s.round > 0f ? 2.8f : MathF.Max(most, pace * 1.5f));
        bool follows = clean && threat < 0 && !holds && s.round <= 0f && Long(goes - s.basis) < 1e-4f;
        if (follows) s.vel = s.basis;
        else
        {
            s.vel += Most(goes - s.vel, (most > 2f ? 14f : hurried || child ? 9f : 4.5f) * dt);
            s.vel = OffThePlayers(i, Held(i, s.vel, dt, players, count), dt, players, count);
        }
        s.at += s.vel * dt;
        float rate = pace > 0.05f ? Mathf.Clamp(Dot(s.vel, s.basis) / (pace * pace) + 3f * led, 0f, s.behind > -Ahead ? 1f + CatchesUp + led : 1f) * (keeps > 0f ? 1f : 0f) : s.behind > 0f ? 3f : s.behind < 0f ? 0f : 1f, was = s.behind;
        if (s.blind) rate = MathF.Max(rate, 1f);
        s.behind = was + dt * (1f - rate);
        if (was > 0f && s.behind < 0f && led < 0.05f || was < 0f && s.behind > 0f || was == 0f && s.behind < 0f && led < 0.05f) s.behind = 0f;
        var next = folk.At(i, t - s.behind);
        s.arrives = !Moves(next.who) && Long(s.at - Flat(next.at)) > 0.06f;
        if (s.arrives)
        {
            s.behind = was + dt;
            next = folk.At(i, t - s.behind);
        }
        s.off = s.at - Flat(next.at);
        bool easy = follows || threat < 0 && !holds && s.round <= 0f && Long(s.vel - s.basis) < (clean ? 0.02f : 0.12f);
        if (easy && (clean || MathF.Abs(s.behind) < 0.004f && Long(s.off) < 0.005f))
        {
            s.off = Vector2.zero;
            s.behind = 0f;
            s.vel = s.basis;
            s.at = Flat(next.at);
        }
        float along = Dot(s.vel, Heads(s.clock.turn + s.turned)), moved = Long(s.vel) * (along < -0.1f ? -1f : 1f);
        s.steps += moved * dt - (walks ? Long(Flat(next.at) - origin) : 0f);
        s.clock = next;
    }

    static Vector2 Turned(Vector2 v, float by)
    {
        float sin = Mathf.Sin(by), cos = Mathf.Cos(by);
        return new Vector2(v.x * cos + v.y * sin, v.y * cos - v.x * sin);
    }

    int OpenerSide(int i, Vector2 wants)
    {
        float Open(float by)
        {
            var way = Turned(wants, by) / Long(wants);
            float open = MathF.Min(1.2f, Room(all[i].at, way, 1.2f));
            for (int a = 0; a < besides[i]; a++)
            {
                var d = all[beside[i * MostBeside + a]].at - all[i].at;
                float ahead = Dot(d, way);
                if (ahead > 0f && ahead < 1.6f && MathF.Abs(d.x * way.y - d.y * way.x) < 0.6f) open -= 0.5f;
            }
            return open;
        }
        return Open(1.2f) + 0.1f >= Open(-1.2f) ? 1 : -1;
    }

    void Calls(int i, float t)
    {
        ref var s = ref all[i];
        if (s.sign is not WaySign.None and not WaySign.Mind) Showing--;
        s.calledAt = t;
        s.sign = WaySign.Mind;
        s.signFrom = t;
        s.signFor = 1.4f;
        notice.Shows(i, WaySign.Mind, 1.4f, t);
    }

    Vector2 Side(int i, Vector2 across, Vector2 miss, Vector2 ahead, bool walks, float comfort, float when)
    {
        float apart = -Dot(miss, across);
        var right = new Vector2(ahead.y, -ahead.x);
        float Score(Vector2 way, float by)
        {
            float need = MathF.Max(0f, comfort - by), room = MathF.Min(Room(all[i].at, way, need + 0.3f), Room(all[i].at + all[i].basis * MathF.Min(when, 1.6f), way, need + 0.3f));
            float score = need + 3f * MathF.Max(0f, need - room) - (walks ? 0.22f * Dot(way, right) : 0f);
            for (int a = 0; a < besides[i]; a++)
            {
                int j = beside[i * MostBeside + a];
                var d = all[j].at - all[i].at;
                float ahead_ = Dot(d, way);
                if (ahead_ > 0f && ahead_ < need + 0.55f && MathF.Abs(d.x * way.y - d.y * way.x) < 0.45f) score += 0.8f;
            }
            return score;
        }
        return Score(across, apart) <= Score(across * -1f, -apart) ? across : across * -1f;
    }

    float Room(Vector2 from, Vector2 way, float to)
    {
        float open = 0f;
        for (float d = 0.15f; d <= to + 0.149f; d += 0.15f)
        {
            float at = MathF.Min(d, to);
            if (ground.Clear(from + way * at) < WallApart) break;
            open = at;
        }
        return open;
    }

    bool Passes(int i, Vector2 way, float need, float when)
    {
        ref var s = ref all[i];
        need -= Comfort(i, s.clock.who) - Tight;
        return need <= 0f || Room(s.at + s.basis * when, way, need) >= need - 0.02f;
    }

    Vector2 Rounds(ref One s, in WayPlayer p, float dt)
    {
        const float round = 0.95f, runs = 2.3f;
        var out_ = s.at - Flat(p.at);
        float far = Long(out_);
        if (Long(p.going) > 1.6f || far > 4f || far < 0.05f || Long(s.off) > 1.9f)
        {
            s.round = 0f;
            return s.vel * 0.5f;
        }
        out_ /= far;
        if (far > round + 0.35f) return out_ * -runs + p.going * 0.6f + new Vector2(out_.y, -out_.x) * 0.8f;
        s.round = MathF.Max(0f, s.round - runs / far * dt);
        return new Vector2(out_.y, -out_.x) * runs + out_ * ((round - far) * 3f) + p.going;
    }

    static readonly float[] turns = { 0f, 0.42f, -0.42f, 0.9f, -0.9f, 1.5f, -1.5f, 2.3f, -2.3f, 3.14f };
    static readonly float[] sines = Array.ConvertAll(turns, Mathf.Sin), cosines = Array.ConvertAll(turns, Mathf.Cos);

    Vector2 Chosen(int i, Vector2 wants, WayPlayer[] players, int count)
    {
        float least = Cost(i, wants, wants, players, count);
        if (least < 0.02f) return wants;
        ref var s = ref all[i];
        var best = wants;
        void Try(Vector2 v, float more, ref float cost, ref Vector2 to)
        {
            float c = Cost(i, v, wants, players, count, cost - more) + more;
            if (c < cost) (cost, to) = (c, v);
        }
        Try(s.vel, -0.04f, ref least, ref best);
        Try(Vector2.zero, 0f, ref least, ref best);
        float speed = MathF.Max(Long(wants), 0.7f);
        var way = Long(wants) > 0.05f ? wants / Long(wants) : Heads(s.clock.turn);
        for (int k = 0; k < turns.Length; k++)
        {
            if (k == 5 && least < Enough) break;
            var d = new Vector2(way.x * cosines[k] + way.y * sines[k], way.y * cosines[k] - way.x * sines[k]);
            Try(d * speed, k == 0 ? 0f : turns[k] > 0f ? 0.02f : 0.06f, ref least, ref best);
            Try(d * (speed * 0.5f), k == 0 ? 0f : turns[k] > 0f ? 0.02f : 0.06f, ref least, ref best);
        }
        return best;
    }

    float Cost(int i, Vector2 v, Vector2 wants, WayPlayer[] players, int count, float most = float.MaxValue)
    {
        ref var s = ref all[i];
        var off = v - wants;
        float cost = Dot(off, off), moving = Dot(v, v);
        if (moving > 1e-4f && (s.clear < 1f || moving * 0.64f > (s.clear - WallApart) * (s.clear - WallApart)))
        {
            float least = s.shut || s.clear < WithinWall ? -1f : MathF.Min(WallApart, s.blind ? s.clear : MathF.Min(s.clear, s.room));
            for (int k = 0; k < 3; k++)
            {
                float when = k == 0 ? 0.15f : k == 1 ? 0.4f : 0.8f, clear = ground.Clear(s.at + v * when);
                if (clear < least) cost += (least - clear) / WallApart * (k == 0 ? 30f : k == 1 ? 8f : 1.5f);
            }
        }
        if (cost >= most) return cost;
        for (int p = 0; p < count; p++)
        {
            if (!Reaches(s, players[p])) continue;
            var to = Flat(players[p].at) - s.at;
            if (Dot(to, to) > 16f) continue;
            var (when, by) = Meets(to, players[p].going - v);
            if (when > 1.6f) continue;
            float d = Long(by);
            if (d < 0.66f) cost += 14f * (0.66f - d) / (0.35f + when);
        }
        if (cost >= most) return cost;
        float soft = Shoulders - 0.26f * s.squeeze;
        for (int a = 0; a < besides[i]; a++)
        {
            int j = beside[i * MostBeside + a];
            var to = all[j].at - s.at;
            float far2 = Dot(to, to);
            if (far2 > 6.25f) continue;
            var (when, by) = Meets(to, all[j].vel - v);
            if (when > 1.3f) continue;
            float d = Dot(by, by);
            if (d >= soft * soft) continue;
            d = MathF.Sqrt(d);
            cost += 6f * (soft - d) / (0.35f + when);
        }
        return cost;
    }

    static Vector2 Without(Vector2 v, Vector2 way, float most)
    {
        float into = Dot(v, way);
        return into > most ? v - way * (into - most) : v;
    }

    Vector2 Held(int i, Vector2 v, float dt, WayPlayer[] players, int count)
    {
        ref var s = ref all[i];
        for (int a = 0; a < besides[i]; a++)
        {
            int j = beside[i * MostBeside + a];
            var to = all[j].at - s.at;
            float far2 = Dot(to, to);
            if (far2 > 0.5f) continue;
            float far = MathF.Sqrt(far2);
            var way = far > 1e-3f ? to / far : Heads(i * 47f);
            float apart = Mathf.Lerp(PeopleApart, Squeezed, MathF.Max(s.squeeze, all[j].squeeze));
            var held = Without(v, way, far > apart ? (far - apart) * Brakes * 1.4f : MathF.Max(-0.6f, (far - apart) * 6f));
            v += Most(held - v, (far > apart ? 15f : 9f) * dt);
        }
        float keepsOff = s.room > OpenFrom && s.squeeze <= 0f ? ArmOff : KeepsOff;
        for (int p = 0; p < count; p++)
        {
            if (!Reaches(s, players[p])) continue;
            var to = Flat(players[p].at) - s.at;
            float far2 = Dot(to, to);
            if (far2 > 1f) continue;
            float far = MathF.Sqrt(far2);
            var way = far > 1e-3f ? to / far : Heads(s.clock.turn);
            if (far < keepsOff && s.driven) v = Without(v, way, 0f);
            else
            {
                v = Without(v, way, MathF.Max(0f, far - keepsOff) * Brakes);
                if (far < keepsOff) v += Most(Without(v, way, -MathF.Min(1.6f, (keepsOff - far) * 14f)) - v, 14f * dt);
            }
        }
        var next = s.at + v * dt;
        if (s.clear > 1f) return v;
        float least = s.shut ? -1f : s.clear < WithinWall ? s.clear - 1e-3f : MathF.Min(MathF.Min(WallApart, MathF.Max(0.02f, s.clear)), Long(s.off) < ByTheirWay ? ground.Clear(s.at - s.off) : WallApart) - 1e-3f;
        if (ground.Clear(next) >= least) return v;
        if (Long(s.off) < 0.02f && Long(v - s.basis) < 0.2f) return s.basis;
        for (int k = 1; k < 7; k++)
        {
            float by = 0.26f * k;
            Vector2 one = Turned(v, by) * Mathf.Cos(by), other = Turned(v, -by) * Mathf.Cos(by);
            bool first = ground.Clear(s.at + one * dt) >= least, second = ground.Clear(s.at + other * dt) >= least;
            if (first && (!second || Dot(one, s.basis) >= Dot(other, s.basis))) return one;
            if (second) return other;
        }
        return Vector2.zero;
    }

    Vector2 OffThePlayers(int i, Vector2 v, float dt, WayPlayer[] players, int count)
    {
        var off = v;
        for (int p = 0; p < count; p++)
            if (Pressed(i, players[p], out var way)) off = Without(off, way, 0f);
        if (off.x == v.x && off.y == v.y) return v;
        for (int p = 0; p < count; p++)
            if (Pressed(i, players[p], out var way) && Dot(off, way) > 1e-3f) return Vector2.zero;
        return ground.Clear(all[i].at + off * dt) < MathF.Min(WallApart, all[i].clear) - 1e-3f ? Vector2.zero : off;
    }

    bool Pressed(int i, in WayPlayer p, out Vector2 way)
    {
        way = Flat(p.at) - all[i].at;
        float far = Long(way);
        if (far >= KeepsOff || far < 1e-3f || !Reaches(all[i], p)) return false;
        way /= far;
        return true;
    }

    void Shown(int i, float t, float dt, WayPlayer[] players, int count)
    {
        ref var s = ref all[i];
        float speed = Long(s.vel), pace = Long(s.basis), aims = 0f;
        bool walks = s.clock.walks, clean = s.behind == 0f && s.off.x == 0f && s.off.y == 0f && s.round <= 0f;
        if (speed > 0.2f && (walks || s.round > 0f)) aims = Mathf.Clamp(Mathf.DeltaAngle(s.clock.turn, Degrees(s.vel)), s.round > 0f ? -180f : -60f, s.round > 0f ? 180f : 60f) * Mathf.Clamp01((speed - 0.2f) * 2.5f);
        else if (s.player >= 0 && s.seen && (s.waits || Long(s.off) > 0.12f) && Moves(s.clock.who)) aims = Mathf.Clamp(Mathf.DeltaAngle(s.clock.turn, Degrees(Flat(players[s.player].at) - s.at)), -38f, 38f);
        if (walks && pace > 0.05f && Long(s.vel - s.basis) < 0.02f) aims = 0f;
        float ease = 1f - Mathf.Exp(-dt / 0.2f), step = Mathf.DeltaAngle(s.turned, aims) * ease;
        s.turned = Mathf.DeltaAngle(0f, s.turned + Mathf.Clamp(step, -260f * dt, 260f * dt));
        if (aims == 0f && MathF.Abs(s.turned) < 0.2f) s.turned = 0f;
        float strides = Mathf.Clamp01(speed / 0.5f);
        s.stride = clean ? walks ? 1f : 0f : Mathf.MoveTowards(s.stride, strides, dt / 0.22f);
        float feet = 0f;
        if ((s.clock.who & WayWho.Sitter) != 0 && s.player >= 0 && s.seen)
        {
            var to = Flat(players[s.player].at) - s.at;
            float far = Long(to), closing = -Dot(players[s.player].going, to) / MathF.Max(0.1f, far);
            if (far < 1.25f + 0.6f * Mathf.Clamp01(closing) && Dot(to, Heads(s.clock.turn)) > 0.1f) feet = 1f;
        }
        s.feet = Mathf.MoveTowards(s.feet, feet, dt / 0.45f);
        ref var w = ref shown[i];
        w.on = true;
        w.waits = s.waits;
        float floor = ground.Floor(s.at, s.clock.at.y), up = s.off.x == 0f && s.off.y == 0f ? 0f : floor - ground.Floor(Flat(s.clock.at), s.clock.at.y);
        w.at = new Vector3(s.at.x, s.clock.at.y + Mathf.Clamp(up, -0.6f, 0.6f), s.at.y);
        if (!Moves(s.clock.who) && s.off.x == 0f && s.off.y == 0f) w.at = s.clock.at;
        w.turn = s.clock.turn + s.turned;
        w.behind = s.behind;
        w.steps = s.steps;
        w.stride = s.stride;
        w.pace = speed;
        w.feetIn = PersonTurns.Soft(s.feet);
        w.sign = s.sign;
        w.signSince = t - s.signFrom;
        w.signFor = s.signFor;
        w.looks = s.looks;
    }
}
